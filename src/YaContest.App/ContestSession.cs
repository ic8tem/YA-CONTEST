// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.App;

/// <summary>
/// Un contest aperto: definizione, motore punteggi e log.
/// Il log è un file JSONL in sola aggiunta (ogni inserimento, modifica o cancellazione è una riga):
/// se il PC si spegne si perde al massimo il QSO in corso.
/// </summary>
public sealed class ContestSession
{
    public ContestDefinition Def { get; }
    public ScoringEngine Engine { get; }
    public StationInfo Me { get; }
    public List<Qso> Log { get; } = new();
    public List<Qtc> Qtcs { get; } = new();
    /// <summary>Pause dichiarate dall'operatore (finestra «Ore di attività e pause»), salvate nel log.</summary>
    public List<DeclaredPause> Pauses { get; } = new();
    /// <summary>Inizio del contest scelto dall'operatore; null = stimato dal regolamento e dal primo QSO.</summary>
    public DateTime? StartOverrideUtc { get; private set; }
    public string FilePath { get; private set; }
    /// <summary>Il file ha cambiato nome mentre il log è aperto: si continua a scrivere in quello.</summary>
    public void MovedTo(string file) => FilePath = file;
    public ScoreResult Score { get; private set; } = new();
    /// <summary>Un passo dell'annulla: cosa fare, su quale QSO o QTC, com'era prima. Ids: i QTC di una serie salvata insieme.</summary>
    sealed record Step(string Op, long Id, string Json = "") { public List<long> Ids { get; } = new(); public List<long> Qtcs { get; } = new(); }   // Qtcs: entrati con un'importazione
    readonly List<Step> _undo = new();
    bool _remote;
    long _nextId = 1, _nextQtcId = 1;
    readonly HashSet<long> _gone = new(), _goneQtc = new();
    /// <summary>Il QSO con questo numero è stato cancellato in questo file: non manca perché il log è stato sostituito con una copia.</summary>
    public bool WasDeleted(long id) => _gone.Contains(id);
    /// <summary>Come <see cref="WasDeleted"/>, per i QTC.</summary>
    public bool WasQtcDeleted(long id) => _goneQtc.Contains(id);

    void Track(Rec r)
    {
        switch (r.Op)
        {
            case "add": if (r.Q != null) _gone.Remove(r.Q.Id); break;   // tornato con l'annulla
            case "del": _gone.Add(r.Id); break;
            case "qtc": if (r.T != null) _goneQtc.Remove(r.T.Id); break;
            case "qtcdel": _goneQtc.Add(r.Id); break;
        }
    }

    public event Action? Changed;

    /// <summary>Il log è aperto in scrittura da un'altra copia del programma: qui si legge e basta, ogni modifica è rifiutata.</summary>
    public bool ReadOnly { get; }
    /// <summary>Qualcuno ha provato a modificare un log in sola lettura.</summary>
    public event Action? WriteRefused;
    bool Refuse() { if (ReadOnly) WriteRefused?.Invoke(); return ReadOnly; }

    public ContestSession(ContestDefinition def, StationInfo me, CtyDat? cty, string filePath, bool readOnly = false)
    {
        Def = def; Me = me; FilePath = filePath; ReadOnly = readOnly;
        Engine = new ScoringEngine(def, me, cty);
        var t = System.Diagnostics.Stopwatch.StartNew();
        if (File.Exists(filePath)) Replay();
        Engine.OwnRefs = Header?.MyRefs; SetGroup();
        FillMissingSent();
        Rescore();
        Diagnostics.Trace(LogTopic.Contest, "Log", $"aperto {def.Id}, {Path.GetFileName(filePath)}: {Log.Count} QSO, {Qtcs.Count} QTC in {t.ElapsedMilliseconds} ms");
    }

    /// <summary>Apre il log col blocco <paramref name="taken"/> appena preso. Se non si riesce il blocco si rilascia, così riprovando non
    /// risulta «aperto in un'altra copia»; resta quello del log già aperto (<paramref name="inUse"/>), se è lo stesso.</summary>
    /// <param name="useHeader">Da dare se <see cref="ReadHeader"/> non ha trovato i dati: se nel log invece ci sono, li mette in uso e il log
    /// si rilegge con quelli, così nominativo e zona non restano quelli di un altro log.</param>
    public static ContestSession Open(ContestDefinition def, StationInfo me, CtyDat? cty, string file, bool readOnly, LogLock? taken, LogLock? inUse, Action<ContestHeader>? useHeader = null)
    {
        try
        {
            var s = new ContestSession(def, me, cty, file, readOnly);
            if (useHeader == null || s.Header is not { } h) return s;
            useHeader(h);
            return new(def, me, cty, file, readOnly);
        }
        catch { if (!ReferenceEquals(taken, inUse)) taken?.Dispose(); throw; }
    }

    /// <summary>Solo lettura veloce, senza punteggio: per sapere cosa c'è in un log che non si apre (promemoria d'invio).</summary>
    public static ContestSession Peek(ContestDefinition def, string file, bool readOnly = true) => new(def, file, readOnly);
    ContestSession(ContestDefinition def, string file, bool readOnly)
    {
        Def = def; Me = new StationInfo(); FilePath = file; ReadOnly = readOnly; Engine = new ScoringEngine(def, Me, null);
        if (File.Exists(file)) Replay();
    }

    /// <summary>
    /// QSO senza lo scambio inviato (log importati da altri programmi, es. ADIF di QARTest senza STX): si ricompone
    /// col regolamento del contest — RST del modo, progressivo (per banda se il regolamento lo vuole, in ordine di tempo) e
    /// gli altri campi della stazione — così si vede nel log e finisce nelle esportazioni.
    /// </summary>
    public int FillMissingSent()
    {
        int n = 0;
        bool serial = Def.Sent.Values.Any(l => l.Contains("serial"));
        bool perBand = SerialPerBand;
        var counters = new Dictionary<string, int>();
        foreach (var q in Log.OrderBy(q => q.TimeUtc))
        {
            var key = (Engine.Group == null ? "" : Engine.OperatorOf(q) + "|") + (perBand ? q.Band : "");
            int last = counters.GetValueOrDefault(key);
            if (q.SentNr > 0) { counters[key] = Math.Max(last, q.SentNr); }
            if (q.SentExch.Length > 0) continue;
            if (serial && q.SentNr <= 0) { q.SentNr = last + 1; counters[key] = q.SentNr; }
            var se = Engine.SentExchange(q.SentNr, q.Mode);
            if (q.SentRst.Length > 0)
            {
                // l'RST inviato registrato vale più di quello di serie del modo
                var parts = se.Split(' ').ToList();
                if (parts.Count > 0 && parts[0] is "59" or "599") parts[0] = q.SentRst;
                se = string.Join(" ", parts);
            }
            else q.SentRst = q.Mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
            q.SentExch = se; n++;
        }
        return n;
    }

    sealed class Rec
    {
        public string Op { get; set; } = ""; public Qso? Q { get; set; } public Qtc? T { get; set; } public long Id { get; set; }
        public DeclaredPause? P { get; set; } public DateTime? S { get; set; }
        /// <summary>«sent»: servizio (lotw, qrz) e chiavi dei QSO inviati.</summary>
        public string? V { get; set; } public List<string>? K { get; set; }
        /// <summary>«head»: contest e dati di base del log; vale l'ultimo.</summary>
        public string? C { get; set; } public ContestHeader? H { get; set; }
        /// <summary>«todo»: tutto l'elenco dei QSO da finire; vale l'ultimo.</summary>
        public List<UnfinishedQso>? U { get; set; }
        /// <summary>«cty»: tutti i paesi corretti di questo log; vale l'ultimo.</summary>
        public List<LogCountry>? Y { get; set; }
    }
    static readonly JsonSerializerOptions J = new() { IncludeFields = false };

    void Replay()
    {
        // leggere non deve mai fermare chi sta scrivendo (la prima copia del programma, il multi-operatore)
        using var fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var rd = new StreamReader(fs);
        while (rd.ReadLine() is { } line)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            Rec? r;
            try { r = JsonSerializer.Deserialize<Rec>(line, J); } catch { continue; }   // riga troncata da un crash: si salta
            if (r == null) continue;
            Track(r);
            switch (r.Op)
            {
                case "add" when r.Q != null: Log.Add(r.Q); _nextId = Math.Max(_nextId, r.Q.Id + 1); break;
                case "upd" when r.Q != null: var i = Log.FindIndex(x => x.Id == r.Q.Id); if (i >= 0) Log[i] = r.Q; break;
                case "del": Log.RemoveAll(x => x.Id == r.Id); break;
                case "qtc" when r.T != null: Qtcs.Add(r.T); _nextQtcId = Math.Max(_nextQtcId, r.T.Id + 1); break;
                case "qtcdel": Qtcs.RemoveAll(x => x.Id == r.Id); break;
                case "pause" when r.P != null: Pauses.RemoveAll(x => x.Id == r.P.Id); Pauses.Add(r.P); break;
                case "pausedel": Pauses.RemoveAll(x => x.Id == r.Id); break;
                case "start": StartOverrideUtc = r.S; break;
                case "head" when r.H != null: Header = r.H; break;
                case "sent" when r.V != null && r.K != null: Sent(r.V).UnionWith(r.K); break;
                case "submitted": SubmittedUtc = r.S; break;
                case "todo" when r.U != null: Unfinished = r.U; break;
                case "cty" when r.Y != null: Countries.Load(r.Y); break;
            }
        }
    }

    // ------------------------------------------------------------------ paesi corretti a mano, uguali su tutte le postazioni
    /// <summary>Solo nei log fatti in multi-operatore; negli altri è vuoto e valgono le eccezioni dell'operatore. Le versioni di prima saltano questa riga.</summary>
    public LogCountries Countries { get; } = new();
    bool _countriesToWrite;

    /// <summary>Scrive nel log i paesi corretti. Se il file non c'è ancora si scrivono col primo QSO.</summary>
    public void SaveCountries()
    {
        if (ReadOnly) return;
        _countriesToWrite = true;
        if (File.Exists(FilePath)) Append(Array.Empty<Rec>());
    }

    // ------------------------------------------------------------------ dati di base del log (nominativo, locatore, categoria…)
    /// <summary>Dati scritti nel log; null nei log fatti prima che ci fossero.</summary>
    public ContestHeader? Header { get; private set; }
    Rec? _headToWrite;

    /// <summary>Scrive i dati nel log, se sono cambiati. Se il file non c'è ancora si scrivono col primo QSO.</summary>
    public void SaveHeader(ContestHeader h)
    {
        // dati uguali ma non ancora sul disco (la scrittura di prima non è riuscita): si riprova
        if (ReadOnly || _headToWrite == null && Header != null && JsonSerializer.Serialize(Header) == JsonSerializer.Serialize(h)) return;
        KeepRefs(h.MyRefs);
        bool first = Header == null, rules = first || RulesOf(Header!) != RulesOf(h); Header = h.Clone(); Engine.OwnRefs = Header.MyRefs; SetGroup();
        if (rules) Rescore();   // categoria o sezione cambiano le ore che contano: anche nei log vecchi, aperti senza dati
        _headToWrite = new Rec { Op = "head", C = Def.Id, H = Header };
        if (!File.Exists(FilePath)) return;
        var when = File.GetLastWriteTimeUtc(FilePath);
        Append(Array.Empty<Rec>());
        if (first) try { File.SetLastWriteTimeUtc(FilePath, when); } catch (Exception) { }   // vecchio log solo aperto: resta la data dell'ultimo QSO
    }

    static string RulesOf(ContestHeader h) => JsonSerializer.Serialize(new { h.Category, h.EdiSection, h.EdiSections, h.Group, h.MyRefs });

    /// <summary>Log «Attivazione»: cambiando parco i QSO già fatti tengono scritte le referenze di prima. Se erano vuote prendono quelle nuove.</summary>
    void KeepRefs(string? now)
    {
        if (!Activation.Is(Def) || Header?.MyRefs is not { Length: > 0 } was || was == now) return;
        var l = Log.Where(q => q.MyRefs == null).ToList(); if (l.Count == 0) return;
        foreach (var q in l) q.MyRefs = was;
        try { Append(l.Select(q => new Rec { Op = "upd", Q = q }).ToList()); }
        catch { foreach (var q in l) q.MyRefs = null; throw; }
    }

    /// <summary>Crea subito il file di un log nuovo, coi suoi dati.</summary>
    public static void Create(string file, string contestId, ContestHeader h)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        using var fs = new FileStream(file, FileMode.CreateNew, FileAccess.Write);
        using var w = new StreamWriter(fs);
        w.WriteLine(JsonSerializer.Serialize(new Rec { Op = "head", C = contestId, H = h }, J));
    }

    /// <summary>Contest e dati scritti in un file di log; null se non ci sono.</summary>
    public static (string Contest, ContestHeader Header)? ReadHeader(string? file)
    {
        if (string.IsNullOrEmpty(file) || !File.Exists(file)) return null;
        (string, ContestHeader)? res = null;
        try
        {
            // condiviso come in Replay: se si apre il log si devono leggere anche i suoi dati
            using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var rd = new StreamReader(fs);
            while (rd.ReadLine() is { } line)
            {
                if (!line.StartsWith("{\"Op\":\"head\"", StringComparison.Ordinal)) continue;
                try { if (JsonSerializer.Deserialize<Rec>(line, J) is { H: not null } r) res = (r.C ?? "", r.H); } catch (JsonException) { }
            }
        }
        catch (IOException ex) { Diagnostics.Write("Dati del log", ex); return null; }   // letto a metà: i dati possono non essere gli ultimi
        return res;
    }

    // ------------------------------------------------------------------ trasmettitore dei QSO fatti qui (senza rete fra più PC)
    (string Category, InterlockRules Rules)? _txRules;
    /// <summary>Regole di trasmissione della categoria scritta nel log.</summary>
    public InterlockRules TxRules
    {
        get
        {
            var c = Header?.Category ?? "";
            if (_txRules?.Category != c) _txRules = (c, InterlockDefinition.For(Def, c));
            return _txRules!.Value.Rules;
        }
    }

    int _tx;
    /// <summary>1 = run (TX1), 2 = mult (TX2); sempre 1 dove la categoria ha un segnale solo. Riaprendo il log si riprende dall'ultimo QSO.</summary>
    public int Tx
    {
        get => !TxRules.LogsTransmitter ? 1 : _tx > 0 ? _tx : Log.Count > 0 && Log[^1].Radio == 2 ? 2 : 1;
        set => _tx = value;
    }

    // ------------------------------------------------------------------ QSO già inviati a LoTW e QRZ
    readonly Dictionary<string, HashSet<string>> _sent = new();
    HashSet<string> Sent(string service) { if (!_sent.TryGetValue(service, out var h)) _sent[service] = h = new(); return h; }
    /// <summary>La chiave cambia se si corregge nominativo, ora, banda o modo: il QSO torna da inviare.
    /// In un gruppo conta anche chi l'ha fatto: due operatori possono fare la stessa stazione nello stesso minuto.</summary>
    string SentKey(Qso q) => $"{q.Call}|{q.TimeUtc:yyyyMMddHHmm}|{q.Band}|{q.Mode}" + (Engine.Group is { } g && Engine.OperatorOf(q) is var op && op != g.Owner ? "|" + op : "");
    public bool IsSent(string service, Qso q) => _sent.TryGetValue(service, out var h) && h.Contains(SentKey(q));
    public void MarkSent(string service, IEnumerable<Qso> qsos)
    {
        if (Refuse()) return;
        var h = Sent(service);
        var k = qsos.Select(SentKey).Where(h.Add).ToList();
        if (k.Count > 0) Append(new Rec { Op = "sent", V = service, K = k });
    }

    /// <summary>Quando l'operatore ha detto di aver mandato il log all'organizzatore; null = non ancora. Le versioni di prima saltano questa riga.</summary>
    public DateTime? SubmittedUtc { get; private set; }
    public void MarkSubmitted(DateTime? whenUtc)
    {
        if (Refuse()) return;
        Append(new Rec { Op = "submitted", S = whenUtc });
        SubmittedUtc = whenUtc;
    }

    /// <summary>QSO lasciati a metà (da 50 MHz in su), il più recente davanti. Le versioni di prima saltano questa riga.</summary>
    public List<UnfinishedQso> Unfinished { get; private set; } = new();
    public void SaveUnfinished(List<UnfinishedQso> list)
    {
        if (Refuse()) return;
        Append(new Rec { Op = "todo", U = list });   // se il disco rifiuta, l'elenco resta quello di prima
        Unfinished = list;
    }

    /// <summary>I QSO fatti dopo la fine della gara valgono 0 (dove la fine è certa). Spento: punti come prima.</summary>
    public static bool LateCountsZero { get => ContestEnd.LateCountsZero; set => ContestEnd.LateCountsZero = value; }
    /// <summary>Fine della gara di questo log; null se non è certa.</summary>
    public ContestEnd? End { get; private set; }
    (string Cat, DateTime? Start)? _endKey;

    void SetEnd()
    {
        var key = (Header?.Category ?? "", StartOverrideUtc);
        if (_endKey != key) { _endKey = key; End = ContestEnd.For(Def, key.Item1, StartOverrideUtc); }
        Engine.End = LateCountsZero ? End : null;
    }

    /// <summary>La regola «ognuno col suo nominativo», se vale per questo log (IAC, non per le stazioni di sezione).</summary>
    public OwnCallRule? OwnCalls => YaContest.Core.Contest.OwnCalls.For(Def, Header?.Call is { Length: > 0 } c ? c : Me.Call);

    /// <summary>È cambiato l'elenco degli operatori sconosciuti in <see cref="Header"/>: va tenuto uguale anche nei dati del contest.</summary>
    public event Action? OperatorsChanged;

    /// <summary>
    /// Gli operatori di questo log. Di chi è un QSO lo dice il QSO stesso, e questo è l'unico posto in cui lo si confronta con l'elenco: chi
    /// non c'è ci entra come sconosciuto coi suoi QSO, e ne esce quando non ne ha più. Un log di uno solo diventa di un gruppo soltanto se
    /// <paramref name="entering"/> porta un altro operatore: i log di prima, con l'operatore scritto per sola informazione, restano com'erano.
    /// </summary>
    void SetGroup(IReadOnlyCollection<Qso>? entering = null)
    {
        if (OwnCalls == null) { Engine.Group = null; return; }
        var h = Header ?? new ContestHeader { Call = Me.Call, Locator = Me.Locator };
        OperatorGroup? Make() => h.Group.Count == 0 ? null : new(h.Call, h.Locator, h.Group.Select(g => (g.Call, g.Locator, (IEnumerable<string>)g.Was)), h.Group.Where(g => g.Unknown).Select(g => g.Call));
        bool changed = h.Group.RemoveAll(g => g.Unknown && !Log.Any(q => q.Operator.Trim().Equals(g.Call, StringComparison.OrdinalIgnoreCase))) > 0;
        var known = Make() ?? new OperatorGroup(h.Call, h.Locator, Array.Empty<(string, string, IEnumerable<string>)>());
        foreach (var op in (h.Group.Count > 0 ? Log : entering ?? Array.Empty<Qso>()).Where(q => !known.Lists(q)).Select(known.Of).Distinct().ToList())
        { h.Group.Add(new GroupOperator { Call = op, Unknown = true }); changed = true; }
        Engine.Group = Make();
        if (!changed) return;
        Header = h;
        if (!ReadOnly) _headToWrite = new Rec { Op = "head", C = Def.Id, H = h };   // va sul disco col prossimo QSO
        OperatorsChanged?.Invoke();
    }

    /// <summary>QSO che entrano nel log, o che cambiano operatore.</summary>
    void Meet(IReadOnlyCollection<Qso> qsos)
    {
        if (OwnCalls == null) return;
        // da un'altra postazione senza dire chi l'ha fatto: non si può indovinare
        if (_remote) foreach (var q in qsos) if (q.Operator.Trim().Length == 0) q.Operator = "?";
        if (qsos.Any(q => Engine.Group is { } g ? !g.Lists(q) : q.Operator.Trim() is { Length: > 0 } o && !o.Equals(OwnerCall, StringComparison.OrdinalIgnoreCase))) SetGroup(qsos);
    }

    /// <summary>QSO corretti o tolti: l'elenco si rifà solo se un operatore manca, o se uno sconosciuto è rimasto senza QSO.</summary>
    void Settle()
    {
        if (Engine.Group is { } g && Header is { } h && (Log.Any(q => !g.Lists(q)) || h.Group.Any(x => x.Unknown && !Log.Any(q => g.Of(q).Equals(x.Call, StringComparison.OrdinalIgnoreCase))))) SetGroup();
    }

    /// <summary>I QSO arrivati in questo log da un'altra postazione (<paramref name="foreign"/>: numero del log): se sono di operatori non dichiarati entrano nell'elenco.</summary>
    public void MeetRemote(Func<long, bool> foreign)
    {
        if (OwnCalls == null) return;
        var was = Engine.Group; Meet(Log.Where(q => q.Operator.Trim().Length > 0 && foreign(q.Id)).ToList());
        if (!ReferenceEquals(was, Engine.Group)) { Rescore(); Append(Array.Empty<Rec>()); }
    }

    string OwnerCall => Header?.Call is { Length: > 0 } c ? c : Me.Call;

    /// <summary>Prima di mandarli in rete: scrive il titolare nei QSO fatti qui senza operatore, che da un'altra parte non si saprebbe di chi sono.</summary>
    public List<Qso> SignForNetwork(Func<long, bool> foreign) => OwnCalls == null ? new() : Rewrite(q => q.Operator.Trim().Length == 0 && !foreign(q.Id) ? OwnerCall : null);

    /// <summary>Gli operatori di questo log, il titolare per primo.</summary>
    public IReadOnlyList<string> Operators => Engine.Group?.Calls ?? new[] { OwnerCall.ToUpperInvariant() };

    /// <summary>Di chi è un QSO, per confrontare il log con un file da importare; null dove il nominativo è uno solo.</summary>
    public Func<Qso, string>? OperatorKey()
    {
        if (OwnCalls == null) return null;
        if (Engine.Group is { } g) return g.Of;
        var here = Log.Select(q => q.Operator.Trim()).Append("").ToHashSet(StringComparer.OrdinalIgnoreCase);   // log di uno solo: i suoi, qualunque operatore ci sia scritto
        return q => here.Contains(q.Operator.Trim()) ? OwnerCall : q.Operator.Trim();
    }

    /// <summary>Nominativi corretti (vecchio → nuovo): i QSO di quell'operatore cambiano nominativo, tutti insieme, e quelli di un altro no.
    /// Poi vanno scritti i dati del log con l'elenco nuovo. Restituisce i QSO cambiati.</summary>
    public List<Qso> Reassign(IReadOnlyDictionary<string, string> to)
    {
        if (OwnCalls == null || to.Count == 0) return new();
        var l = Rewrite(q => to.TryGetValue(Engine.Group?.Of(q) ?? q.Operator.Trim().ToUpperInvariant(), out var n) ? n : null);
        var todo = Unfinished.Where(u => u.Operator.Length > 0 && to.ContainsKey(u.Operator)).ToList();
        foreach (var u in todo) u.Operator = to[u.Operator];
        if (todo.Count > 0) SaveUnfinished(Unfinished.ToList());
        return l;
    }

    List<Qso> Rewrite(Func<Qso, string?> op)
    {
        if (ReadOnly) return new();
        var l = Log.Select(q => (Q: q, New: op(q), q.Operator, q.Station)).Where(x => x.New != null && x.New != x.Operator).ToList();
        if (l.Count == 0) return new();
        foreach (var (q, n, was, st) in l) { q.Operator = n!; if (st.Length > 0 && st.Equals(was, StringComparison.OrdinalIgnoreCase)) q.Station = n!; }
        try { Append(l.Select(x => new Rec { Op = "upd", Q = x.Q }).ToList()); }
        catch { foreach (var (q, _, was, st) in l) { q.Operator = was; q.Station = st; } throw; }
        return l.Select(x => x.Q).ToList();
    }

    /// <summary>I QSO di chi opera adesso: tutti, se il log è di uno solo.</summary>
    public IReadOnlyList<Qso> Mine => Engine.Group == null ? Log : Log.Where(Engine.IsMine).ToList();

    /// <summary>I QSO di un operatore (tutti, se il log è uno solo).</summary>
    public List<Qso> LogOf(string op) => Engine.Group == null ? Log.ToList() : Log.Where(q => Engine.OperatorOf(q).Equals(op, StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>Opzioni ADIF di questo log: nel log di stazione niente nome di contest né scambio.</summary>
    public YaContest.Core.Export.AdifOptions AdifOptions(string version) => new()
    {
        ContestId = Activation.Is(Def) ? "" : Def.Cabrillo, ProgramVersion = version, StationLog = Def.IsStationLog, OwnRefs = Activation.Is(Def) ? Header?.MyRefs : null,
        StationOf = Engine.Group is { } g ? q => (Engine.OperatorOf(q), g.LocatorOf(Engine.OperatorOf(q))) : null,
    };

    /// <summary>Copia i QSO di un contest in questo log di stazione; quelli già presenti (stesso nominativo, minuto, banda e modo) si saltano.
    /// Da un log di gruppo si copiano solo quelli fatti col nominativo di questo log: da qui escono tutti sotto quello.
    /// Restituisce quanti ne ha aggiunti.</summary>
    public int CopyFromContest(ContestSession from)
    {
        if (Refuse()) return 0;
        var known = Log.Select(SentKey).ToHashSet();
        var add = new List<Qso>(); var src = new List<Qso>();
        foreach (var q in YaContest.Core.Contest.OwnCalls.Share(from.Engine, from.Log.Where(q => q.Counts), Me.Call).Qsos.OrderBy(q => q.TimeUtc))
        {
            if (!known.Add(SentKey(q))) continue;
            var loc = q.RcvdExch.FirstOrDefault(x => x.Length >= 4 && Locator.IsValid(x)) ?? "";
            var rst = q.RcvdRst.Length > 0 ? q.RcvdRst : "";
            src.Add(q);
            add.Add(new Qso
            {
                TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, Call = q.Call, SentRst = q.SentRst, SentExch = q.SentRst, RcvdRst = rst,
                RcvdExch = new[] { rst, "", "", loc }, Operator = q.Operator, Station = q.Station, MyRefs = q.MyRefs,
                Comment = YaContest.Core.Export.AdifReader.ContestNote(from.Def.Name, q.SentExch, string.Join(" ", q.RcvdExch), q.Comment),
            });
        }
        AddRange(add);
        foreach (var s in new[] { "lotw", "qrz" }) MarkSent(s, src.Where(q => from.IsSent(s, q)));   // già inviati dal contest: non si rimandano
        return add.Count;
    }

    bool _tailChecked;

    void Append(Rec r) => Append(new[] { r });

    /// <summary>Scrive i record nel diario e forza il disco una volta sola, alla fine: un QSO del contest è subito al sicuro,
    /// un'importazione di migliaia di QSO non costa minuti.</summary>
    void Append(IReadOnlyCollection<Rec> recs)
    {
        foreach (var r in recs) Track(r);
        bool cty = _countriesToWrite;
        if (cty) { recs = recs.Prepend(new Rec { Op = "cty", Y = Countries.All }).ToList(); _countriesToWrite = false; }
        var head = _headToWrite;
        if (head != null) recs = recs.Prepend(head).ToList();
        if (recs.Count == 0) return;
        var t = System.Diagnostics.Stopwatch.StartNew();
        try { AppendToDisk(recs); }
        catch (Exception ex) { Diagnostics.Trace(LogTopic.Contest, "Log", "SCRITTURA NON RIUSCITA: " + ex.Message); _countriesToWrite |= cty; throw; }
        if (ReferenceEquals(head, _headToWrite)) _headToWrite = null;   // solo adesso è davvero nel log
        if (Diagnostics.On(LogTopic.Contest))
        {
            var r = recs.Last();
            Diagnostics.Trace(LogTopic.Contest, "Log", $"{(recs.Count > 1 ? recs.Count + " righe, ultima: " : "")}{r.Op}{(r.Q is { } q ? $" {q.Call} {q.Band} {q.Mode} {q.FreqKHz:0.0} kHz" : "")} su disco in {t.ElapsedMilliseconds} ms");
        }
    }

    void AppendToDisk(IReadOnlyCollection<Rec> recs)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        if (!_tailChecked)
        {
            // dopo un crash l'ultima riga può essere troncata senza a capo: si chiude, così il prossimo record resta leggibile
            try
            {
                if (File.Exists(FilePath) && new FileInfo(FilePath).Length > 0)
                {
                    using var rd = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    rd.Seek(-1, SeekOrigin.End);
                    if (rd.ReadByte() != '\n') { rd.Dispose(); File.AppendAllText(FilePath, "\n"); }
                }
                _tailChecked = true;   // col file occupato da un altro programma si ricontrolla alla prossima scrittura
            }
            catch (Exception ex) { Diagnostics.Write("Journal", ex); }
        }
        using var fs = new FileStream(FilePath, FileMode.Append, FileAccess.Write, FileShare.Read);
        using var w = new StreamWriter(fs);
        foreach (var r in recs) w.WriteLine(JsonSerializer.Serialize(r, J));
        w.Flush(); fs.Flush(true);
    }

    void Push(Step s) { if (!_remote) _undo.Add(s); }

    /// <summary>Modifica arrivata da un'altra postazione: entra nel log ma non nell'annulla di questa.</summary>
    public void FromNetwork(Action change)
    {
        _remote = true;
        try { change(); } finally { _remote = false; }
    }

    /// <summary>Il QSO qui non c'è più con questo numero (cancellato da un'altra postazione, o tornato con un numero nuovo): non si può più annullare niente su di lui.</summary>
    public void ForgetUndo(long id) { _undo.RemoveAll(s => s.Id == id && !s.Op.StartsWith("qtc", StringComparison.Ordinal)); LeaveMany(id); }

    /// <summary>Nella correzione di molti QSO questo non si annulla più: l'ha toccato un'altra postazione.</summary>
    void LeaveMany(long id) => _undo.RemoveAll(s => s.Op == "updmany" && s.Ids.Remove(id) && s.Ids.Count == 0);

    public Qso Add(Qso q)
    {
        if (Refuse()) return q;
        q.Id = _nextId++;
        if (!_remote && Activation.Is(Def) && Header?.MyRefs is { Length: > 0 } refs) q.MyRefs ??= refs;
        Log.Add(q); Meet(new[] { q });
        Append(new Rec { Op = "add", Q = q });
        Push(new("del", q.Id));
        RescoreAppended();
        return q;
    }

    /// <summary>Aggiunge molti QSO (importazione) scrivendo il diario e ricalcolando il punteggio una volta sola.</summary>
    public void AddRange(IEnumerable<Qso> qsos) => Import(qsos, Array.Empty<Qtc>());

    /// <summary>Importazione: QSO e QTC entrano insieme, e un solo Annulla li toglie tutti.</summary>
    public void Import(IEnumerable<Qso> qsos, IEnumerable<Qtc> qtcs)
    {
        if (Refuse()) return;
        var recs = new List<Rec>();
        var step = new Step("delmany", 0);
        foreach (var q in qsos)
        {
            q.Id = _nextId++;
            Log.Add(q); step.Ids.Add(q.Id);
            recs.Add(new Rec { Op = "add", Q = q });
        }
        Meet(recs.Select(r => r.Q!).ToList());
        foreach (var t in qtcs) { t.Id = _nextQtcId++; t.QsoId = 0; Qtcs.Add(t); step.Qtcs.Add(t.Id); recs.Add(new Rec { Op = "qtc", T = t }); }
        Append(recs);
        if (recs.Count > 0) Push(step);   // un'importazione si annulla tutta insieme
        Rescore();
    }

    public void Update(Qso q)
    {
        var i = Log.FindIndex(x => x.Id == q.Id);
        if (i < 0 || Refuse()) return;
        // corretto da un'altra postazione: le modifiche fatte qui prima non si annullano più, cancellerebbero la sua
        if (_remote) { _undo.RemoveAll(s => s.Op == "upd" && s.Id == q.Id); LeaveMany(q.Id); }
        Push(new("upd", q.Id, JsonSerializer.Serialize(Log[i], J)));
        bool other = q.Operator != Log[i].Operator;
        var recs = new List<Rec> { new() { Op = "upd", Q = q } };
        if (_remote) recs.AddRange(KeepQtcs(Log[i], q));
        Log[i] = q; if (other) { Meet(new[] { q }); Settle(); }
        Append(recs);
        Rescore();
    }

    /// <summary>Un collega ha corretto ora o nominativo di un QSO: i QTC già mandati, che qui lo ritrovano solo da quelli, si legano al suo numero di questo log.</summary>
    List<Rec> KeepQtcs(Qso was, Qso now)
    {
        var res = new List<Rec>();
        if (was.TimeUtc == now.TimeUtc && was.Call == now.Call) return res;
        var l = Qtcs.Where(x => x.Sent && x.QsoId == 0 && x.QsoCall.Trim().Equals(was.Call, StringComparison.OrdinalIgnoreCase)).ToList();
        if (l.Count == 0) return res;
        var link = new QtcLink(Log);
        foreach (var t in l.Where(x => link.QsoOf(x)?.Id == was.Id))
        {
            var c = JsonSerializer.Deserialize<Qtc>(JsonSerializer.Serialize(t, J), J)!; c.QsoId = was.Id;
            Qtcs[Qtcs.IndexOf(t)] = c;
            res.Add(new Rec { Op = "qtcdel", Id = c.Id }); res.Add(new Rec { Op = "qtc", T = c });
        }
        return res;
    }

    sealed record Many(List<Qso> Q, List<Qtc> T);

    /// <summary>
    /// Molti QSO corretti insieme: una scrittura sola nel log, un punteggio solo e un solo Annulla per tutti. I QTC già mandati con
    /// questi QSO restano legati anche se cambia l'ora. Se la scrittura non riesce non cambia niente (eccezione).
    /// </summary>
    /// <returns>I QSO corretti davvero, da mandare alle altre postazioni.</returns>
    public IReadOnlyList<Qso> UpdateMany(IReadOnlyCollection<Qso> qsos)
    {
        if (Refuse()) return Array.Empty<Qso>();
        var at = Places();
        var now = new Many(qsos.Where(q => at.ContainsKey(q.Id)).ToList(), new());
        if (now.Q.Count == 0) return now.Q;
        var was = new Many(now.Q.Select(q => Log[at[q.Id]]).ToList(), new());
        var moved = now.Q.Where(q => q.TimeUtc != Log[at[q.Id]].TimeUtc).ToDictionary(q => q.Id);
        if (moved.Count > 0 && Qtcs.Any(x => x.Sent))
        {
            var link = new QtcLink(Log);
            foreach (var t in Qtcs.Where(x => x.Sent))
            {
                if (link.QsoOf(t) is not { } o || !moved.TryGetValue(o.Id, out var n)) continue;
                var c = JsonSerializer.Deserialize<Qtc>(JsonSerializer.Serialize(t, J), J)!;
                c.QsoId = o.Id; c.QsoUtc = n.TimeUtc;   // ora e numero mandati (QsoTime, QsoNr) restano quelli
                was.T.Add(t); now.T.Add(c);
            }
        }
        var step = new Step("updmany", 0, JsonSerializer.Serialize(was, J));
        step.Ids.AddRange(now.Q.Select(q => q.Id)); step.Qtcs.AddRange(now.T.Select(t => t.Id));
        Swap(was, now);
        Push(step);
        Rescore();
        return now.Q;
    }

    Dictionary<long, int> Places() { var d = new Dictionary<long, int>(Log.Count); for (int i = 0; i < Log.Count; i++) d[Log[i].Id] = i; return d; }

    /// <summary>Mette <paramref name="to"/> al posto di <paramref name="from"/> nel log e sul disco, in una volta; se il disco rifiuta resta tutto com'era.</summary>
    void Swap(Many from, Many to)
    {
        void Put(Many m)
        {
            var at = Places();
            foreach (var q in m.Q) Log[at[q.Id]] = q;
            foreach (var t in m.T) Qtcs[Qtcs.FindIndex(x => x.Id == t.Id)] = t;
        }
        bool other = from.Q.Zip(to.Q).Any(x => x.First.Operator != x.Second.Operator);
        Put(to);
        try
        {
            if (other) { Meet(to.Q); Settle(); }
            Append(to.Q.Select(q => new Rec { Op = "upd", Q = q }).Concat(to.T.SelectMany(t => new[] { new Rec { Op = "qtcdel", Id = t.Id }, new Rec { Op = "qtc", T = t } })).ToList());
        }
        catch { Put(from); if (other) Settle(); throw; }
    }

    public void Delete(long id)
    {
        var q = Log.FirstOrDefault(x => x.Id == id);
        if (q == null || Refuse()) return;
        if (_remote) ForgetUndo(id);
        Push(new("add", id, JsonSerializer.Serialize(q, J)));
        Log.Remove(q); if (Header?.Group.Any(g => g.Unknown) == true) Settle();
        Append(new Rec { Op = "del", Id = id });
        Rescore();
    }

    /// <summary>Aggiunge un QTC; quelli della stessa serie salvati di seguito si annullano insieme.</summary>
    public void AddQtc(Qtc t)
    {
        if (Refuse()) return;
        t.Id = _nextQtcId++; if (_remote) t.QsoId = 0;   // il numero del QSO è quello dell'altro PC
        Qtcs.Add(t);
        Append(new Rec { Op = "qtc", T = t });
        var series = $"{t.Group}|{t.SenderCall}|{t.ReceiverCall}";
        if (!_remote && !(_undo.Count > 0 && _undo[^1] is { Op: "qtcdel" } top && top.Json == series)) Push(new("qtcdel", 0, series));
        if (!_remote) _undo[^1].Ids.Add(t.Id);
        RescoreAppended();
    }

    void ReplaceQtc(int i, Qtc t)
    {
        Qtcs[i] = t;
        Append(new[] { new Rec { Op = "qtcdel", Id = t.Id }, new Rec { Op = "qtc", T = t } });
    }

    public void UpdateQtc(Qtc t)
    {
        if (Refuse()) return;
        int i = Qtcs.FindIndex(x => x.Id == t.Id); if (i < 0) return;
        if (_remote) { _undo.RemoveAll(s => s.Op == "qtcupd" && s.Id == t.Id); foreach (var s in _undo) if (s.Op == "updmany") s.Qtcs.Remove(t.Id); t.QsoId = Qtcs[i].QsoId; }
        Push(new("qtcupd", t.Id, JsonSerializer.Serialize(Qtcs[i], J)));
        ReplaceQtc(i, t);
        Rescore();
    }

    public void DeleteQtc(long id)
    {
        if (Refuse()) return;
        var t = Qtcs.FirstOrDefault(x => x.Id == id); if (t == null) return;
        if (_remote)
        {
            foreach (var s in _undo) (s.Op is "delmany" or "updmany" ? s.Qtcs : s.Ids).Remove(id);
            _undo.RemoveAll(s => s.Op == "qtcdel" && s.Ids.Count == 0 || s.Op is "qtcupd" or "qtcadd" && s.Id == id);
        }
        Push(new("qtcadd", id, JsonSerializer.Serialize(t, J)));
        Qtcs.Remove(t);
        Append(new Rec { Op = "qtcdel", Id = id });
        Rescore();
    }

    // ------------------------------------------------------------------ pause dichiarate e inizio del contest

    /// <summary>Aggiunge o modifica una pausa dichiarata (Id 0 = nuova).</summary>
    public DeclaredPause SavePause(DeclaredPause p)
    {
        if (Refuse()) return p;
        if (p.Id == 0) p.Id = Pauses.Count == 0 ? 1 : Pauses.Max(x => x.Id) + 1;
        Pauses.RemoveAll(x => x.Id == p.Id);
        Pauses.Add(p);
        Append(new Rec { Op = "pause", P = p });
        return p;
    }

    public void DeletePause(long id)
    {
        if (Refuse()) return;
        if (Pauses.RemoveAll(x => x.Id == id) > 0) Append(new Rec { Op = "pausedel", Id = id });
    }

    /// <summary>Pausa dichiarata ancora aperta (senza fine), se c'è.</summary>
    public DeclaredPause? OpenPause => Pauses.Where(p => p.EndUtc == null).OrderByDescending(p => p.StartUtc).FirstOrDefault();

    public void SetStartOverride(DateTime? startUtc)
    {
        if (Refuse()) return;
        StartOverrideUtc = startUtc;
        Append(new Rec { Op = "start", S = startUtc });
        Rescore();   // con l'inizio cambiano la fine (i QSO dopo valgono 0) e le ore che contano
    }

    /// <summary>
    /// Archivia i QSO (e QTC) fatti prima dell'inizio: copia completa del log in un file «.prova-…», poi si tolgono dal log.
    /// Restituisce i QSO tolti e il file della copia; se la copia non riesce il log non si tocca (eccezione).
    /// </summary>
    public (List<Qso> Removed, string Copy) ArchiveBefore(DateTime startUtc)
    {
        if (Refuse()) return (new List<Qso>(), "");
        var old = Log.Where(q => q.TimeUtc < startUtc).ToList();
        var oldQtc = Qtcs.Where(t => t.TimeUtc < startUtc).ToList();
        if (old.Count == 0 && oldQtc.Count == 0) return (old, "");
        var copy = Path.Combine(Path.GetDirectoryName(FilePath)!, Path.GetFileNameWithoutExtension(FilePath) + $".prova-{DateTime.UtcNow:yyyyMMdd-HHmmss}.yalog");
        File.Copy(FilePath, copy, false);
        Append(old.Select(q => new Rec { Op = "del", Id = q.Id }).Concat(oldQtc.Select(t => new Rec { Op = "qtcdel", Id = t.Id })).ToList());
        Log.RemoveAll(old.Contains);
        Qtcs.RemoveAll(oldQtc.Contains);
        _undo.Clear();   // annullare una modifica a un QSO archiviato non avrebbe senso
        Rescore();
        return (old, copy);
    }

    /// <summary>Cosa ha annullato l'ultimo Undo (es. "inserimento di DL1ABC"), per il messaggio all'operatore.</summary>
    public string LastUndo { get; private set; } = "";

    /// <summary>Il QSO toccato dall'ultimo Undo, da mandare alle altre postazioni: tolto dal log, o rimesso com'era. Null se erano QTC.</summary>
    public (bool Removed, Qso Q)? Undone { get; private set; }

    /// <summary>I QSO tolti annullando un'importazione.</summary>
    public IReadOnlyList<Qso> UndoneMany { get; private set; } = Array.Empty<Qso>();
    /// <summary>I QSO tornati com'erano annullando una correzione di molti insieme.</summary>
    public IReadOnlyList<Qso> UndoneUpdated { get; private set; } = Array.Empty<Qso>();

    /// <summary>Annulla l'ultima modifica fatta al log da questa postazione.</summary>
    public bool Undo()
    {
        if (_undo.Count == 0 || Refuse()) return false;
        var step = _undo[^1]; _undo.RemoveAt(_undo.Count - 1);
        var (op, sid, data) = step;
        Undone = null; UndoneMany = UndoneUpdated = Array.Empty<Qso>();
        switch (op)
        {
            case "updmany":
                var back = JsonSerializer.Deserialize<Many>(data, J)!; var at = Places();
                back.Q.RemoveAll(x => !step.Ids.Contains(x.Id) || !at.ContainsKey(x.Id));
                var backIds = back.Q.Select(x => x.Id).ToHashSet();
                // il legame del QTC torna indietro col suo QSO; se quello l'ha corretto un collega, resta dov'è
                back.T.RemoveAll(x => !step.Qtcs.Contains(x.Id) || Qtcs.FirstOrDefault(n => n.Id == x.Id) is not { } n1 || !backIds.Contains(n1.QsoId));
                var here = new Many(back.Q.Select(x => Log[at[x.Id]]).ToList(), back.T.Select(x => Qtcs.First(n => n.Id == x.Id)).ToList());
                try { Swap(here, back); } catch { _undo.Add(step); throw; }
                UndoneUpdated = back.Q; LastUndo = $"correzione di {back.Q.Count} QSO"; break;
            case "delmany":
                var ids = step.Ids.ToHashSet(); UndoneMany = Log.Where(x => ids.Contains(x.Id)).ToList();
                var goneT = Qtcs.Where(x => step.Qtcs.Contains(x.Id)).ToList(); Qtcs.RemoveAll(goneT.Contains);
                Log.RemoveAll(x => ids.Contains(x.Id));
                Append(UndoneMany.Select(x => new Rec { Op = "del", Id = x.Id }).Concat(goneT.Select(x => new Rec { Op = "qtcdel", Id = x.Id })).ToList());
                LastUndo = $"importazione di {UndoneMany.Count} QSO" + (goneT.Count > 0 ? $" e {goneT.Count} QTC" : ""); break;
            case "del":
                if (Log.FirstOrDefault(x => x.Id == sid) is { } gone) { Log.Remove(gone); Undone = (true, gone); }
                Append(new Rec { Op = "del", Id = sid }); LastUndo = "inserimento di " + (Undone?.Q.Call ?? "QSO"); break;
            case "upd": var old = JsonSerializer.Deserialize<Qso>(data, J)!; var i = Log.FindIndex(x => x.Id == old.Id); if (i >= 0) Log[i] = old; Append(new Rec { Op = "upd", Q = old }); Undone = (false, old); LastUndo = "modifica di " + old.Call; break;
            case "add": var q = JsonSerializer.Deserialize<Qso>(data, J)!; Log.Add(q); Append(new Rec { Op = "add", Q = q }); Undone = (false, q); LastUndo = "cancellazione di " + q.Call; break;
            case "qtcdel":
                var set = Qtcs.Where(x => step.Ids.Contains(x.Id)).ToList();
                Qtcs.RemoveAll(set.Contains);
                Append(set.Select(x => new Rec { Op = "qtcdel", Id = x.Id }).ToList());
                LastUndo = set.Count == 1 ? "inserimento del QTC " + set[0].QsoCall : $"serie QTC {data.Split('|')[0]} ({set.Count} QTC)"; break;
            case "qtcupd": var ot = JsonSerializer.Deserialize<Qtc>(data, J)!; int k = Qtcs.FindIndex(x => x.Id == ot.Id); if (k >= 0) ReplaceQtc(k, ot); LastUndo = "modifica del QTC " + ot.QsoCall; break;
            case "qtcadd":
                var dt = JsonSerializer.Deserialize<Qtc>(data, J)!; 
                Qtcs.Add(dt); Append(new Rec { Op = "qtc", T = dt }); LastUndo = "cancellazione del QTC " + dt.QsoCall; break;
        }
        Settle();
        Rescore();
        return true;
    }

    /// <summary>Dopo QSO aggiunti in coda o QTC: il motore aggiorna il calcolo precedente invece di rileggere tutto il log
    /// (a 5000+ QSO il ricalcolo completo a ogni QSO pesa sui PC vecchi); se non si può, ricalcola tutto.</summary>
    void RescoreAppended()
    {
        SetEnd();
        Engine.BestClockHours = RulesChecker.BestClockHours(Def, Header?.Category);   // le ore contate (Hours) cambiano solo con Rescore
        Score = Engine.ScoreAppended(Log, Qtcs) ?? Engine.Score(Log, Qtcs);
        Changed?.Invoke();
    }

    public void Rescore()
    {
        SetEnd();
        Engine.BestClockHours = RulesChecker.BestClockHours(Def, Header?.Category);
        Engine.Hours = CountedHours.For(Def, Header?.Category, Header?.EdiSection, Header?.EdiSections, StartOverrideUtc);
        Score = Engine.Score(Log, Qtcs);
        Changed?.Invoke();
    }

    (long Gen, int Count, int Qtcs, long Score, string Cat, DateTime? Start)? _ovlKey;
    OverlayScoreResult? _ovl;

    /// <summary>Punteggio dell'overlay con limite di ore dichiarato nella categoria (Classic), o null; ricalcolato solo
    /// quando cambia il log o la categoria.</summary>
    public OverlayScoreResult? OverlayScore(string cabrilloCategory)
    {
        if (YaContest.Core.Contest.OverlayScore.DeclaredHourOverlay(Def, cabrilloCategory) == null) { _ovlKey = null; _ovl = null; return null; }
        var key = (Score.Generation, Log.Count, Qtcs.Count, Score.Score, cabrilloCategory, StartOverrideUtc);
        if (_ovlKey == key) return _ovl;
        try { _ovl = YaContest.Core.Contest.OverlayScore.Compute(Engine, Log, cabrilloCategory, Qtcs, StartOverrideUtc); }
        catch (Exception ex) { Diagnostics.Write("Overlay", ex); _ovl = null; }
        _ovlKey = key;
        return _ovl;
    }

    (long Gen, int Count, int Qtcs, string Cat, DateTime? Start)? _hoursKey;
    AllowedHours? _hours;

    /// <summary>Punteggio delle sole ore ammesse in HF, null se non sono superate. Si rifà solo quando cambia il log, e i QSO aggiunti in coda
    /// dopo il limite non fanno ricontare quelli prima.</summary>
    public AllowedHours? AllowedHoursScore(string cabrilloCategory)
    {
        var key = (Score.Generation, Log.Count, Qtcs.Count, cabrilloCategory, StartOverrideUtc);
        if (_hoursKey == key) return _hours;
        var last = _hoursKey is { } k && k.Gen == key.Generation && k.Cat == key.cabrilloCategory && k.Start == key.StartOverrideUtc ? _hours : null;
        try { _hours = AllowedHours.Compute(Engine.Group == null ? Engine : Engine.Alone(Me), LogOf(Me.Call), Qtcs, cabrilloCategory, StartOverrideUtc, last); }
        catch (Exception ex) { Diagnostics.Write("Ore ammesse", ex); _hours = null; }
        _hoursKey = key;
        return _hours;
    }

    /// <summary>Il prossimo progressivo: da 001 su ogni banda o unico, secondo il regolamento (ContestDefinition.IsSerialPerBand).</summary>
    /// <remarks>Dove ognuno usa il suo nominativo, ogni operatore ha i suoi numeri.</remarks>
    public int NextSerial(string band) => YaContest.Core.Contest.SerialNumbers.Next(Engine.Group == null ? Log : Log.Where(Engine.IsMine), band, SerialPerBand);
    /// <summary>Progressivi separati per banda nella categoria di questo log (CQ WPX: sì per M/2 e M/M).</summary>
    public bool SerialPerBand => Def.IsSerialPerBandIn(Header?.Category);

    /// <summary>Prima di svuotare il log: una copia accanto all'originale, riletta per contare che i QSO ci siano tutti. Eccezione se non riesce.</summary>
    public string CopyBeforeClear() => CheckedCopy("svuotato");

    /// <summary>Prima di un'importazione: la stessa copia; vuoto se il log non ha ancora niente. Eccezione se non riesce.</summary>
    public string CopyBeforeImport() => Log.Count + Qtcs.Count == 0 ? "" : CheckedCopy("prima-importazione");

    string CheckedCopy(string tag)
    {
        var dir = Path.GetDirectoryName(Path.GetFullPath(FilePath))!;
        // senza il file del multi-operatore: riaprendola i QSO devono tornare, non sparire di nuovo perché in rete risultano cancellati
        LogBackup.Copy(FilePath, dir, tag, DateTime.UtcNow, share: false);
        var copy = LogBackup.Copies(FilePath, dir, tag).FirstOrDefault() ?? throw new IOException("il log non è su disco");
        var c = new ContestSession(Def, Me, null, copy, readOnly: true);
        if (c.Log.Count != Log.Count) throw new IOException($"nella copia ci sono {c.Log.Count} QSO su {Log.Count}");
        return c.Qtcs.Count == Qtcs.Count ? copy : throw new IOException($"nella copia ci sono {c.Qtcs.Count} QTC su {Qtcs.Count}");
    }

    /// <summary>CLEARLOG: toglie tutti i QSO e i QTC. Prima va fatta la copia (<see cref="CopyBeforeClear"/>).</summary>
    /// <param name="deleted">Chiamata a ogni QSO tolto, per dirlo alle altre postazioni; i QTC li segue già chi ascolta <see cref="Changed"/>.</param>
    public void Clear(Action<Qso> deleted)
    {
        if (Refuse()) return;
        foreach (var q in Log.ToList()) { Delete(q.Id); deleted(q); }
        foreach (var t in Qtcs.ToList()) DeleteQtc(t.Id);
    }

    /// <summary>Copia di sicurezza del log in una cartella (anche sincronizzata nel cloud). Restituisce null se è riuscita, altrimenti l'errore.</summary>
    public Exception? Backup(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder)) return new DirectoryNotFoundException("nessuna cartella scelta");
        if (!File.Exists(FilePath)) return new FileNotFoundException("il log non è ancora su disco: non ha QSO");
        try
        {
            Directory.CreateDirectory(folder);
            File.Copy(FilePath, Path.Combine(folder, Path.GetFileName(FilePath)), true);
            return null;
        }
        catch (Exception ex) { Diagnostics.Write("Backup", ex); return ex; }
    }
}
