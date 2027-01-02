// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using System.Text.Json.Serialization;
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>
/// Un QSO del log condiviso. <see cref="Gid"/> è unico in tutta la rete: "STAZIONE#idlocale-ora" della stazione che lo ha
/// registrato per prima (nei log vecchi senza l'ora), così due istanze non si scontrano mai. Le modifiche si risolvono con "vince l'ultima"
/// (<see cref="Rev"/>, a parità il nome di chi ha modificato); una cancellazione resta come "lapide" (<see cref="Deleted"/>)
/// perché si propaghi anche a chi era scollegato.
/// </summary>
public sealed class SharedQso
{
    public string Gid { get; set; } = "";
    /// <summary>Stazione che ha registrato il QSO.</summary>
    public string Origin { get; set; } = "";
    /// <summary>Stazione che ha fatto l'ultima modifica.</summary>
    public string Editor { get; set; } = "";
    /// <summary>Versione: tick UTC dell'ultima modifica (monotona per stazione).</summary>
    public long Rev { get; set; }
    public bool Deleted { get; set; }
    public Qso? Qso { get; set; }
    /// <summary>Moltiplicatori nuovi secondo chi ha registrato il QSO (Qso.NewMults non si serializza: è di sola lettura).</summary>
    public List<string>? Mults { get; set; }

    /// <summary>
    /// QSO ritrovato in un log senza il suo file della condivisione (ripreso da una copia, file illeggibile): vale la <see cref="Rev"/>
    /// di quel momento. Può essere lo stesso QSO che la rete conosce con un altro <see cref="Gid"/>. Null = QSO registrato normalmente.
    /// </summary>
    public long? Found { get; set; }

    /// <summary>L'altro identificativo che aveva questo stesso QSO prima di essere unito: chi ha ancora quello lo lega a questo.</summary>
    public string? Was { get; set; }

    /// <summary>Ritrovato e non più toccato: non si sa quanto è vecchio, vince la versione della rete.</summary>
    internal bool Stale => Found == Rev;

    internal bool IsNewerThan(SharedQso other) =>
        Rev != other.Rev ? Rev > other.Rev : string.CompareOrdinal(Editor, other.Editor) > 0;

    /// <summary>Copia diretta, senza passare dal JSON: a ogni sincronizzazione si copia tutto il log.</summary>
    internal SharedQso Clone() => new()
    {
        Gid = Gid, Origin = Origin, Editor = Editor, Rev = Rev, Deleted = Deleted, Mults = Mults?.ToList(), Found = Found, Was = Was,
        Qso = Qso == null ? null : PeerJson.CopyQso(Qso, Mults ?? Enumerable.Empty<string>()),
    };
}

/// <summary>Che cosa è cambiato nel log locale per effetto di un messaggio remoto.</summary>
public enum PeerChangeKind { Added, Updated, Deleted }

/// <summary>
/// Cambiamento del log arrivato da un'altra istanza. <see cref="Qso"/> è una copia: l'interfaccia può passarla a
/// ContestSession.Add/Update. Per i QSO nuovi <see cref="LocalId"/> è null: nel log locale li mette <see cref="QsoShare"/>, che
/// li lega anche al loro identificativo.
/// </summary>
public sealed record PeerQsoChange(PeerChangeKind Kind, string Gid, string Origin, string Editor, Qso? Qso, long? LocalId);

/// <summary>
/// Log condiviso, indicizzato per Gid, con la corrispondenza Gid ↔ Id locale del ContestSession. Thread-safe.
/// Si può salvare su file (Save/Load) perché la corrispondenza sopravviva al riavvio del programma.
/// </summary>
public sealed class PeerLog
{
    readonly object _lock = new();
    readonly Dictionary<string, SharedQso> _byGid = new(StringComparer.Ordinal);
    readonly Dictionary<long, string> _gidOfLocal = new();
    readonly Dictionary<string, long> _localOfGid = new(StringComparer.Ordinal);
    /// <summary>Cambiati dalla rete e non ancora riportati nel log locale: si salvano anche loro, così una chiusura di colpo non li perde.</summary>
    readonly HashSet<string> _pending = new(StringComparer.Ordinal);
    long _lastRev;

    /// <summary>Quante volte è cambiata la postazione principale di questo log: serve a capire quale di due è quella buona.</summary>
    public long Term { get; set; }

    /// <summary>La postazione che manda i QTC di questo log (<see cref="QtcTurn"/>); vuoto = non ancora scelta. Si salva: chi diventa principale la sa già.</summary>
    public string QtcSender { get; set; } = "";

    /// <summary>Uguale nelle postazioni che si sono già scambiate i QSO: chi si ricollega non viene più controllato (<see cref="LogCheck"/>).</summary>
    public string LogId { get; set; } = Guid.NewGuid().ToString("N");

    public LogSummary Summary(string call)
    {
        List<DateTime> t;
        lock (_lock) t = _byGid.Values.Where(r => !r.Deleted && r.Qso != null).Select(r => r.Qso!.TimeUtc).ToList();
        return new LogSummary(LogId, call, t.Count, t.Count == 0 ? null : t.Min(), t.Count == 0 ? null : t.Max());
    }

    /// <summary>Nome della stazione locale (prefisso dei Gid dei QSO registrati qui).</summary>
    public string Station { get; }

    /// <summary>QTC del WAE condivisi con le altre postazioni.</summary>
    public PeerQtcLog Qtcs { get; }

    /// <summary>Paesi corretti a mano, uguali per tutti. Non stanno nel file della condivisione: li tiene il log, che li usa anche a rete spenta.</summary>
    public YaContest.Core.Geo.LogCountries Countries { get; set; } = new();

    public PeerLog(string station)
    {
        Station = (station ?? "").Trim().ToUpperInvariant();
        if (Station.Length == 0) throw new ArgumentException("Nome stazione obbligatorio", nameof(station));
        Qtcs = new PeerQtcLog(Station);
    }

    /// <summary>
    /// Identificativo in rete. Oltre al numero locale c'è l'ora del QSO: un PC sostituito, con lo stesso nome e il log vuoto,
    /// riparte dal numero 1 e senza l'ora sovrascriverebbe i QSO fatti col PC di prima. Dall'ora, e non da un numero a caso,
    /// perché lo stesso log riaperto senza il suo file .multiop.json ridia gli stessi identificativi.
    /// </summary>
    public static string MakeGid(string station, long localId, DateTime timeUtc) =>
        $"{station.Trim().ToUpperInvariant()}#{localId}-{timeUtc.Ticks / TimeSpan.TicksPerSecond:X}";

    public int Count { get { lock (_lock) return _byGid.Values.Count(r => !r.Deleted); } }

    long NextRevLocked()
    {
        _lastRev = Math.Max(DateTime.UtcNow.Ticks, _lastRev + 1);
        return _lastRev;
    }

    /// <summary>Lega un Gid all'Id locale del QSO nel ContestSession.</summary>
    public void Bind(string gid, long localId)
    {
        lock (_lock)
        {
            if (_gidOfLocal.TryGetValue(localId, out var oldGid)) _localOfGid.Remove(oldGid);
            if (_localOfGid.TryGetValue(gid, out var oldLocal)) _gidOfLocal.Remove(oldLocal);
            _gidOfLocal[localId] = gid; _localOfGid[gid] = localId;
            if (_byGid.TryGetValue(gid, out var r) && r.Qso != null) r.Qso.Id = localId;
        }
    }

    public void Unbind(string gid) { lock (_lock) if (_localOfGid.Remove(gid, out var l)) _gidOfLocal.Remove(l); }

    public bool IsPending(string gid) { lock (_lock) return _pending.Contains(gid); }
    internal void Wait(string gid) { lock (_lock) _pending.Add(gid); }
    /// <summary>Il log locale ha preso <paramref name="seen"/>; se intanto ne è arrivata una versione nuova resta da fare.</summary>
    internal void Settle(string gid, SharedQso seen) { lock (_lock) if (_byGid.TryGetValue(gid, out var r) && r.Rev == seen.Rev && r.Editor == seen.Editor) _pending.Remove(gid); }

    public string? GidOf(long localId) { lock (_lock) return _gidOfLocal.TryGetValue(localId, out var g) ? g : null; }
    public long? LocalIdOf(string gid) { lock (_lock) return _localOfGid.TryGetValue(gid, out var l) ? l : null; }

    public SharedQso? Get(string gid) { lock (_lock) return _byGid.TryGetValue(gid, out var r) ? r.Clone() : null; }

    /// <summary>Copia di tutti i record (lapidi comprese), per la risincronizzazione.</summary>
    public List<SharedQso> Snapshot() { lock (_lock) return _byGid.Values.Select(r => r.Clone()).ToList(); }

    /// <summary>QSO vivi (copie).</summary>
    public List<Qso> Qsos() { lock (_lock) return _byGid.Values.Where(r => !r.Deleted && r.Qso != null).Select(r => PeerJson.CloneQso(r.Qso!)).ToList(); }

    /// <summary>L'ultimo progressivo mandato, o il numero dei QSO se è più alto; <paramref name="band"/> null = su tutte le bande.</summary>
    public int LastSerial(string? band)
    {
        int nr = 0, n = 0;
        lock (_lock)
            foreach (var r in _byGid.Values)
                if (!r.Deleted && r.Qso is { } q && (band == null || string.Equals(q.Band, band, StringComparison.OrdinalIgnoreCase))) { n++; nr = Math.Max(nr, q.SentNr); }
        return Math.Max(nr, n);
    }

    /// <summary>Vista per l'interlock: ora, banda, trasmettitore, nuovo molt.</summary>
    public IReadOnlyCollection<TxLogEntry> TxEntries()
    {
        lock (_lock) return _byGid.Values.Where(r => !r.Deleted && r.Qso != null).Select(r => TxLogEntry.FromQso(r.Qso!)).ToList();
    }

    /// <summary>
    /// Registra una modifica locale (nuovo QSO, modifica o cancellazione) senza inviarla e restituisce il record.
    /// PeerLink.Publish* la usa e poi invia; chiamarla direttamente serve per caricare nel log condiviso i QSO già presenti
    /// nel log locale prima di attivare il collegamento (verranno inviati alla prima sincronizzazione).
    /// </summary>
    /// <param name="found">QSO già nel log di cui manca il legame con la rete (<see cref="SharedQso.Found"/>).</param>
    public SharedQso RecordLocal(PeerChangeKind kind, Qso? q, long localId, bool found = false)
    {
        lock (_lock)
        {
            string gid = _gidOfLocal.TryGetValue(localId, out var g) ? g : MakeGid(Station, localId, q?.TimeUtc ?? default);
            _byGid.TryGetValue(gid, out var old);
            var rec = new SharedQso
            {
                Gid = gid, Origin = old?.Origin ?? Station, Editor = Station, Rev = NextRevLocked(),
                Deleted = kind == PeerChangeKind.Deleted,
                Qso = kind == PeerChangeKind.Deleted ? (old?.Qso != null ? PeerJson.CloneQso(old.Qso) : null) : PeerJson.CloneQso(q!),
            };
            if (rec.Qso != null) { rec.Qso.Id = localId; rec.Mults = rec.Qso.NewMults.ToList(); }
            rec.Found = found ? rec.Rev : old?.Found; rec.Was = old?.Was;
            _byGid[gid] = rec;
            _gidOfLocal[localId] = gid; _localOfGid[gid] = localId;
            return rec.Clone();
        }
    }

    /// <summary>Stesso QSO: nominativo, secondo, banda e modo. Due numeri mandati diversi dicono che sono due QSO.</summary>
    public static bool SameQso(Qso a, Qso b) =>
        a.TimeUtc.Ticks / TimeSpan.TicksPerSecond == b.TimeUtc.Ticks / TimeSpan.TicksPerSecond && a.Mode == b.Mode
        && string.Equals(a.Call, b.Call, StringComparison.OrdinalIgnoreCase) && string.Equals(a.Band, b.Band, StringComparison.OrdinalIgnoreCase)
        && (a.SentNr == 0 || b.SentNr == 0 || a.SentNr == b.SentNr);

    /// <summary>
    /// Lo stesso QSO con due identificativi, uno dei quali ritrovato: ne resta uno solo, uguale su tutte le postazioni (il primo in
    /// ordine alfabetico), legato al QSO che c'è già nel log; l'altro diventa una lapide.
    /// </summary>
    PeerQsoChange? MergeLocked(SharedQso rec, SharedQso t, List<SharedQso>? changed)
    {
        var (keep, drop) = string.CompareOrdinal(rec.Gid, t.Gid) < 0 ? (rec, t) : (t, rec);
        var content = t.Stale != rec.Stale ? (t.Stale ? rec : t) : rec.IsNewerThan(t) ? rec : t;
        var kept = content.Clone(); kept.Gid = keep.Gid; kept.Was = drop.Gid;
        if (content != keep) kept.Rev = Math.Max(rec.Rev, t.Rev) + 1;
        kept.Found = rec.Found == null || t.Found == null ? null : content.Stale ? kept.Rev : content.Found;
        var tomb = content.Clone(); tomb.Gid = drop.Gid; tomb.Rev = drop.Rev + 1; tomb.Deleted = true; tomb.Found = null; tomb.Was = null;
        long? local = _localOfGid.TryGetValue(t.Gid, out var l) ? l : null;
        foreach (var g in new[] { t.Gid, rec.Gid }) if (_localOfGid.Remove(g, out var id)) _gidOfLocal.Remove(id);
        if (local is long n) { _localOfGid[kept.Gid] = n; _gidOfLocal[n] = kept.Gid; }
        kept.Qso!.Id = local ?? 0;
        _byGid[kept.Gid] = kept; _byGid[tomb.Gid] = tomb;
        _lastRev = Math.Max(_lastRev, Math.Max(kept.Rev, tomb.Rev));
        changed?.Add(kept.Clone()); changed?.Add(tomb.Clone());   // in quest'ordine: chi ha l'altro lo lega, non lo cancella
        bool waiting = _pending.Remove(drop.Gid) | _pending.Contains(kept.Gid);
        if (local != null && !waiting && QsoEdit.Same(kept.Qso, t.Qso!)) return null;
        _pending.Add(kept.Gid);
        return new PeerQsoChange(local != null ? PeerChangeKind.Updated : PeerChangeKind.Added, kept.Gid, kept.Origin, kept.Editor, PeerJson.CloneQso(kept.Qso), local);
    }

    /// <summary>Applica un record remoto ("vince l'ultima"). Null se non cambia niente nel log locale.</summary>
    /// <param name="changed">Riceve i record cambiati qui, da far sapere alle altre postazioni.</param>
    public PeerQsoChange? Apply(SharedQso incoming, List<SharedQso>? changed = null)
    {
        if (incoming == null || string.IsNullOrEmpty(incoming.Gid)) return null;
        lock (_lock)
        {
            _byGid.TryGetValue(incoming.Gid, out var old);
            var rec = incoming.Clone();
            if (old is { Deleted: false } && !rec.Deleted && old.Stale != rec.Stale)
            {
                // stesso QSO, uno dei due ripreso da una copia: resta l'altro, con una versione che vince anche altrove
                if (rec.Stale)
                {
                    if (rec.Rev < old.Rev) return null;
                    _lastRev = Math.Max(_lastRev, old.Rev = rec.Rev + 1);
                    changed?.Add(old.Clone());
                    return null;
                }
                rec.Rev = Math.Max(rec.Rev, old.Rev + 1);
            }
            else if (old != null && !rec.IsNewerThan(old)) return null;
            if (!rec.Deleted && rec.Qso != null && (old == null || old.Deleted)
                && _byGid.Values.FirstOrDefault(x => x.Gid == rec.Was && !x.Deleted && x.Qso != null || (rec.Found ?? x.Found) != null && !x.Deleted && x.Qso != null && x.Gid != rec.Gid && SameQso(x.Qso, rec.Qso!)) is { } twin)
                return MergeLocked(rec, twin, changed);
            _lastRev = Math.Max(_lastRev, rec.Rev);
            long? local = _localOfGid.TryGetValue(rec.Gid, out var l) ? l : null;
            if (rec.Qso != null) rec.Qso.Id = local ?? 0;
            _byGid[rec.Gid] = rec; changed?.Add(rec.Clone());
            bool wasAlive = old != null && !old.Deleted;
            PeerChangeKind kind;
            if (rec.Deleted)
            {
                if (!wasAlive) return null;      // lapide di un QSO mai visto o già cancellato
                kind = PeerChangeKind.Deleted;
            }
            else if (rec.Qso == null) return null;
            else if (wasAlive && local != null && QsoEdit.Same(old!.Qso!, rec.Qso)) return null;   // solo la versione: nel log non cambia niente (o aspetta già di entrarci)
            else kind = wasAlive && local != null ? PeerChangeKind.Updated : PeerChangeKind.Added;
            _pending.Add(rec.Gid);
            return new PeerQsoChange(kind, rec.Gid, rec.Origin, rec.Editor, rec.Qso != null ? PeerJson.CloneQso(rec.Qso) : null, local);
        }
    }

    sealed class FileImage
    {
        public string Station { get; set; } = "";
        public List<SharedQso> Records { get; set; } = new();
        public Dictionary<string, long> Local { get; set; } = new();
        public List<SharedQtc>? Qtcs { get; set; }
        public Dictionary<string, long>? QtcLocal { get; set; }
        public long Term { get; set; }
        public string? LogId { get; set; }
        public string? QtcSender { get; set; }
        public List<string>? Pending { get; set; }
    }

    readonly object _saving = new();

    /// <summary>Salva log condiviso e corrispondenze su file JSON (scrittura atomica). Con migliaia di QSO non è istantaneo: mentre si lavora lo fa <see cref="PeerLogSaver"/>.</summary>
    public void Save(string path) { lock (_saving) SaveNow(path); }

    void SaveNow(string path)
    {
        FileImage img;
        lock (_lock) img = new FileImage { Station = Station, Term = Term, LogId = LogId, QtcSender = QtcSender.Length > 0 ? QtcSender : null, Records = _byGid.Values.Select(r => r.Clone()).ToList(), Local = new(_localOfGid), Pending = _pending.Count > 0 ? _pending.ToList() : null };
        if (Qtcs.Image() is { Records.Count: > 0 } t) { img.Qtcs = t.Records; img.QtcLocal = t.Local; }
        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        var tmp = path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(img, PeerJson.Options));
        if (File.Exists(path)) File.Replace(tmp, path, null); else File.Move(tmp, path);
    }

    /// <summary>Ricarica un file salvato con <see cref="Save"/> (i record si fondono con quelli presenti).</summary>
    public void Load(string path)
    {
        if (!File.Exists(path)) return;
        var img = JsonSerializer.Deserialize<FileImage>(File.ReadAllText(path), PeerJson.Options);
        if (img == null) return;
        lock (_lock)
        {
            foreach (var r in img.Records)
                if (!_byGid.TryGetValue(r.Gid, out var old) || r.IsNewerThan(old)) { _byGid[r.Gid] = r.Clone(); _lastRev = Math.Max(_lastRev, r.Rev); }
            _pending.UnionWith((img.Pending ?? new()).Where(_byGid.ContainsKey));
            foreach (var kv in img.Local) { _localOfGid[kv.Key] = kv.Value; _gidOfLocal[kv.Value] = kv.Key; }
        }
        Term = Math.Max(Term, img.Term); LogId = img.LogId ?? LogId; QtcSender = img.QtcSender ?? QtcSender;
        Qtcs.Load(img.Qtcs, img.QtcLocal);
    }
}

/// <summary>Opzioni JSON comuni del protocollo fra istanze.</summary>
internal static class PeerJson
{
    public static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>Copia senza i dati sconosciuti di una versione più nuova (Extra): in rete i nomi si scrivono in un altro modo, tornerebbero doppi.</summary>
    public static T Clone<T>(T o)
    {
        var c = JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(o, Options), Options)!;
        if ((c as Qso ?? (c as SharedQso)?.Qso) is { } q) q.Extra = null;
        if ((c as Qtc ?? (c as SharedQtc)?.Qtc) is { } t) t.Extra = null;
        return c;
    }

    /// <summary>Copia di un QSO, compresi i moltiplicatori nuovi.</summary>
    public static Qso CloneQso(Qso q) => CopyQso(q, q.NewMults);

    /// <summary>Un campo nuovo di <see cref="Qso"/> va aggiunto anche qui: lo controlla una prova (PeerLoadTests). Extra resta fuori, come in <see cref="Clone{T}"/>.</summary>
    internal static Qso CopyQso(Qso q, IEnumerable<string> newMults)
    {
        var c = new Qso
        {
            Id = q.Id, TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, Call = q.Call, SentRst = q.SentRst, SentExch = q.SentExch, RcvdRst = q.RcvdRst,
            RcvdExch = q.RcvdExch?.ToArray() ?? Array.Empty<string>(), RcvdAs = q.RcvdAs, SentNr = q.SentNr, Operator = q.Operator, Radio = q.Radio, IsRun = q.IsRun, Comment = q.Comment, Station = q.Station,
            XQso = q.XQso, NoCat = q.NoCat, TxForbidden = q.TxForbidden, DigitalMode = q.DigitalMode, PropMode = q.PropMode, MyRefs = q.MyRefs, LocUnconfirmed = q.LocUnconfirmed,
            Points = q.Points, IsDupe = q.IsDupe, Country = q.Country, Continent = q.Continent, CqZone = q.CqZone, ItuZone = q.ItuZone, DistanceKm = q.DistanceKm,
        };
        c.NewMults.AddRange(newMults);
        return c;
    }
}
