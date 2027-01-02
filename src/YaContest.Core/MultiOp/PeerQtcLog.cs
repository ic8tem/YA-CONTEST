// YA-CONTEST — GPL-3.0-or-later
// QTC del WAE condivisi fra le postazioni, come i QSO: ognuno ha un identificativo unico in rete, vince l'ultima modifica
// e una cancellazione resta come «lapide». Viaggiano in messaggi a parte (qtc, qtcsync), che le versioni vecchie ignorano.
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>Un QTC del log condiviso (vedi <see cref="SharedQso"/>).</summary>
public sealed class SharedQtc
{
    public string Gid { get; set; } = "";
    public string Editor { get; set; } = "";
    public long Rev { get; set; }
    public bool Deleted { get; set; }
    public Qtc? Qtc { get; set; }

    internal bool IsNewerThan(SharedQtc o) => Rev != o.Rev ? Rev > o.Rev : string.CompareOrdinal(Editor, o.Editor) > 0;
}

/// <summary>QTC condivisi, indicizzati per Gid, con la corrispondenza Gid ↔ Id del QTC nel log locale. Thread-safe.</summary>
public sealed class PeerQtcLog
{
    readonly object _lock = new();
    readonly Dictionary<string, SharedQtc> _byGid = new(StringComparer.Ordinal);
    readonly Dictionary<long, string> _gidOfLocal = new();
    readonly Dictionary<string, long> _localOfGid = new(StringComparer.Ordinal);
    /// <summary>Cambiati dalla rete e non ancora riportati nel log locale: il confronto non deve rimandare in giro la versione vecchia.</summary>
    readonly HashSet<string> _pending = new(StringComparer.Ordinal);
    /// <summary>Cancellati da questo log a collegamento spento: agli altri non si tolgono.</summary>
    readonly HashSet<string> _leftOut = new(StringComparer.Ordinal);
    readonly string _station;
    long _lastRev;

    public PeerQtcLog(string station) => _station = station;

    public int Count { get { lock (_lock) return _byGid.Values.Count(r => !r.Deleted); } }
    public long? LocalIdOf(string gid) { lock (_lock) return _localOfGid.TryGetValue(gid, out var l) ? l : null; }
    public string? GidOf(long localId) { lock (_lock) return _gidOfLocal.TryGetValue(localId, out var g) ? g : null; }
    public SharedQtc? Get(string gid) { lock (_lock) return _byGid.TryGetValue(gid, out var r) ? PeerJson.Clone(r) : null; }
    public List<SharedQtc> Snapshot() { lock (_lock) return _byGid.Values.Select(PeerJson.Clone).ToList(); }

    public void Bind(string gid, long localId)
    {
        lock (_lock)
        {
            if (_gidOfLocal.TryGetValue(localId, out var g)) _localOfGid.Remove(g);
            if (_localOfGid.TryGetValue(gid, out var l)) _gidOfLocal.Remove(l);
            _gidOfLocal[localId] = gid; _localOfGid[gid] = localId;
        }
    }

    public void Unbind(string gid) { lock (_lock) { _leftOut.Remove(gid); if (_localOfGid.Remove(gid, out var l)) _gidOfLocal.Remove(l); } }

    internal void LeaveOut(string gid) { lock (_lock) { _leftOut.Add(gid); _pending.Remove(gid); } }
    internal bool IsLeftOut(string gid) { lock (_lock) return _leftOut.Contains(gid); }

    /// <summary>Applica un record arrivato dalla rete («vince l'ultima»); vero se era più recente di quello che c'era.</summary>
    public bool Apply(SharedQtc incoming)
    {
        if (string.IsNullOrEmpty(incoming?.Gid) || incoming.Qtc == null && !incoming.Deleted) return false;
        lock (_lock)
        {
            if (_byGid.TryGetValue(incoming.Gid, out var old) && !incoming.IsNewerThan(old)) return false;
            _byGid[incoming.Gid] = PeerJson.Clone(incoming);
            _lastRev = Math.Max(_lastRev, incoming.Rev);
            _pending.Add(incoming.Gid);
            return true;
        }
    }

    /// <summary>Il log locale sta prendendo la versione attuale di questo QTC.</summary>
    internal void Settle(string gid) { lock (_lock) _pending.Remove(gid); }

    internal static bool Equal(Qtc a, Qtc b) => a.TimeUtc == b.TimeUtc && a.Band == b.Band && a.Mode == b.Mode && a.FreqKHz == b.FreqKHz && a.Sent == b.Sent &&
        a.ReceiverCall == b.ReceiverCall && a.SenderCall == b.SenderCall && a.Group == b.Group && a.QsoTime == b.QsoTime && a.QsoCall == b.QsoCall && a.QsoNr == b.QsoNr;

    /// <summary>Confronta il log locale con quello condiviso e registra le differenze (nuovi, corretti, cancellati): sono i record da mandare.</summary>
    public List<SharedQtc> Diff(IReadOnlyList<Qtc> local)
    {
        var res = new List<SharedQtc>();
        lock (_lock)
        {
            SharedQtc Put(string gid, Qtc? q)
            {
                _lastRev = Math.Max(DateTime.UtcNow.Ticks, _lastRev + 1);
                var r = new SharedQtc { Gid = gid, Editor = _station, Rev = _lastRev, Deleted = q == null, Qtc = q == null ? null : PeerJson.Clone(q) };
                _byGid[gid] = r; res.Add(PeerJson.Clone(r));
                return r;
            }
            var ids = new HashSet<long>();
            foreach (var q in local)
            {
                ids.Add(q.Id);
                if (!_gidOfLocal.TryGetValue(q.Id, out var gid))
                {
                    gid = PeerLog.MakeGid(_station, q.Id, q.TimeUtc);
                    _gidOfLocal[q.Id] = gid; _localOfGid[gid] = q.Id;
                }
                _leftOut.Remove(gid);   // rimesso con l'annulla
                if (_pending.Contains(gid)) continue;
                if (!_byGid.TryGetValue(gid, out var r) || r.Deleted || r.Qtc == null || !Equal(r.Qtc, q)) Put(gid, q);
            }
            foreach (var (id, gid) in _gidOfLocal.Where(k => !ids.Contains(k.Key) && !_pending.Contains(k.Value) && !_leftOut.Contains(k.Value)).Select(k => (k.Key, k.Value)).ToList())
            {
                _gidOfLocal.Remove(id); _localOfGid.Remove(gid);
                if (_byGid.TryGetValue(gid, out var r) && !r.Deleted) Put(gid, null);
            }
        }
        return res;
    }

    internal (List<SharedQtc> Records, Dictionary<string, long> Local) Image() { lock (_lock) return (_byGid.Values.Select(PeerJson.Clone).ToList(), new(_localOfGid)); }

    internal void Load(List<SharedQtc>? records, Dictionary<string, long>? local)
    {
        foreach (var r in records ?? new()) Apply(r);
        foreach (var kv in local ?? new()) Bind(kv.Key, kv.Value);
    }
}

/// <summary>
/// Tiene allineati i QTC del log locale e quelli delle altre postazioni. Il log locale si tocca solo con le funzioni date;
/// tutti i metodi vanno chiamati sul thread di quel log (l'interfaccia).
/// </summary>
public sealed class QtcShare
{
    readonly PeerLink _link;
    readonly Func<IReadOnlyList<Qtc>> _local;
    readonly Action<Qtc> _add, _update;
    readonly Action<long> _delete;
    readonly Func<long, bool>? _deletedHere;
    bool _applying;

    /// <param name="add">Aggiunge il QTC al log locale e gli dà l'Id.</param>
    /// <param name="deletedHere">Vero se il QTC con questo Id è stato cancellato in questo log.</param>
    public QtcShare(PeerLink link, Func<IReadOnlyList<Qtc>> local, Action<Qtc> add, Action<Qtc> update, Action<long> delete, Func<long, bool>? deletedHere = null)
    { _link = link; _local = local; _add = add; _update = update; _delete = delete; _deletedHere = deletedHere; }

    PeerQtcLog Shared => _link.Log.Qtcs;

    /// <summary>
    /// Prima di accendere il collegamento. Un QTC condiviso che manca nel log locale (log sostituito o ripreso da una copia)
    /// si rimette: non si cancella mai agli altri quello che qui non c'è. Se invece è stato cancellato in questo log resta fuori, ma solo da qui.
    /// Un QTC che non si riesce a scrivere non ferma gli altri né il collegamento.
    /// </summary>
    /// <returns>Il primo errore di scrittura, o null.</returns>
    public Exception? Start()
    {
        Exception? failed = null;
        foreach (var r in Shared.Snapshot())
            if (Shared.LocalIdOf(r.Gid) is long id)
            {
                var q = _local().FirstOrDefault(x => x.Id == id);
                if (q == null && !r.Deleted && _deletedHere?.Invoke(id) == true && Twin(r.Qtc!) == null) Shared.LeaveOut(r.Gid);
                else if (q == null || r.Qtc != null && q.QsoCall != r.Qtc.QsoCall && q.TimeUtc != r.Qtc.TimeUtc) Shared.Unbind(r.Gid);   // o il numero è passato a un altro
            }
        foreach (var r in Shared.Snapshot())
            if (!Shared.IsLeftOut(r.Gid))
                try { Remote(r.Gid); } catch (Exception ex) { failed ??= ex; }
        LocalChanged();
        return failed;
    }

    /// <summary>Lo stesso QTC già nel log ma senza legame.</summary>
    Qtc? Twin(Qtc q) => _local().FirstOrDefault(x => Shared.GidOf(x.Id) == null && QtcRules.NotYetIn(new[] { x }, new[] { q }).Count == 0);

    /// <summary>Il log locale è cambiato (QTC salvati, corretti, cancellati, importati, annullati): le differenze vanno in rete.</summary>
    public void LocalChanged()
    {
        if (_applying) return;
        foreach (var r in Shared.Diff(_local())) _link.PublishQtc(r);
    }

    /// <summary>È cambiato il QTC condiviso <paramref name="gid"/>: il log locale si adegua. Restituisce il QTC, se c'è ancora.</summary>
    public Qtc? Remote(string gid)
    {
        Shared.Settle(gid);
        if (Shared.IsLeftOut(gid)) Shared.Unbind(gid);   // cancellato qui a collegamento spento, ma un altro lo ha corretto
        if (Shared.Get(gid) is not { } r) return null;
        long? local = Shared.LocalIdOf(gid);
        if (!r.Deleted && local != null && _local().All(x => x.Id != local)) { LocalChanged(); return null; }   // cancellato qui nel frattempo
        _applying = true;
        try
        {
            if (r.Deleted)
            {
                Shared.Unbind(gid);
                if (local is long del) _delete(del);
                return null;
            }
            var q = r.Qtc!;
            if (local is long id) { q.Id = id; var here = _local().First(x => x.Id == id); if (!PeerQtcLog.Equal(here, q)) { q.Extra = here.Extra; _update(q); } }
            // lo stesso QTC già nel log ma senza legame (file della condivisione perso): si lega, non si raddoppia
            else if (Twin(q) is { } twin) Shared.Bind(gid, twin.Id);
            else { try { _add(q); } finally { if (_local().Any(x => ReferenceEquals(x, q))) Shared.Bind(gid, q.Id); } }   // anche se è solo in memoria, o partirebbe come nuovo
            return q;
        }
        finally { _applying = false; }
    }
}
