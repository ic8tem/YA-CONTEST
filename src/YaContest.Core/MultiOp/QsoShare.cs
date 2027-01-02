// YA-CONTEST — GPL-3.0-or-later
// QSO arrivati dalle altre postazioni riportati nel log locale, e log locale riallineato quando si riaccende il collegamento.
using System.Collections.Concurrent;
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>
/// Tiene il log locale uguale a quello condiviso (<see cref="QtcShare"/> fa lo stesso coi QTC). Il log locale si tocca solo con le
/// funzioni date; tutti i metodi vanno chiamati sul thread di quel log (l'interfaccia).
/// </summary>
public sealed class QsoShare
{
    readonly PeerLog _shared;
    readonly Func<IReadOnlyList<Qso>> _local;
    readonly Action<Qso> _add, _update;
    readonly Action<long> _delete, _forgetUndo;
    readonly Func<bool>? _current;
    readonly Func<long, bool>? _deletedHere;
    readonly Action<IReadOnlyList<Qso>>? _addMany;

    /// <param name="add">Aggiunge il QSO al log locale e gli dà l'Id.</param>
    /// <param name="forgetUndo">Il QSO con questo Id torna con un numero nuovo: l'annulla non deve più toccarlo.</param>
    /// <param name="current">Falso da quando si è aperto un altro log: i QSO ancora in coda non si scrivono più (entrano riaprendo questo).</param>
    /// <param name="deletedHere">Vero se il QSO con questo Id è stato cancellato in questo log.</param>
    /// <param name="addMany">Come <paramref name="add"/> per molti QSO insieme, con una sola scrittura su disco e un solo calcolo del punteggio.</param>
    public QsoShare(PeerLog shared, Func<IReadOnlyList<Qso>> local, Action<Qso> add, Action<Qso> update, Action<long> delete, Action<long> forgetUndo, Func<bool>? current = null, Func<long, bool>? deletedHere = null, Action<IReadOnlyList<Qso>>? addMany = null)
    { _shared = shared; _local = local; _add = add; _update = update; _delete = delete; _forgetUndo = forgetUndo; _current = current; _deletedHere = deletedHere; _addMany = addMany; }

    /// <summary>
    /// Prima di accendere il collegamento. I QSO ricevuti che non erano ancora entrati nel log (programma chiuso di colpo, log
    /// sostituito) ci entrano adesso: la rete non li rimanda. Poi quelli del log che la rete non conosce si registrano.
    /// Quelli cancellati qui a collegamento spento restano fuori da questo log e agli altri non si tolgono: un CLEARLOG fatto su un
    /// PC scollegato svuoterebbe tutti. Tornano solo se un altro li corregge.
    /// Un QSO che non si riesce a scrivere non ferma gli altri né il collegamento: si riprova la prossima volta.
    /// </summary>
    /// <returns>Il primo errore di scrittura, o null.</returns>
    public Exception? Start()
    {
        Exception? failed = null;
        var todo = new ConcurrentQueue<string>();
        foreach (var r in _shared.Snapshot())
        {
            if (_shared.LocalIdOf(r.Gid) is long id)
            {
                var q = Find(id);
                if (q == null && !r.Deleted && r.Qso != null && _deletedHere?.Invoke(id) == true && !_shared.IsPending(r.Gid)
                    && !_local().Any(x => PeerLog.SameQso(x, r.Qso) && _shared.GidOf(x.Id) == null)) continue;   // non c'è nemmeno con un altro numero (importato di nuovo)
                // legame con un QSO che non c'è, o col numero passato a un altro (log sostituito con una copia)
                if (q == null || r.Qso != null && q.Call != r.Qso.Call && q.TimeUtc != r.Qso.TimeUtc) _shared.Unbind(r.Gid);
            }
            if (!r.Deleted && _shared.LocalIdOf(r.Gid) == null || _shared.IsPending(r.Gid)) todo.Enqueue(r.Gid);
        }
        while (!todo.IsEmpty) { var ex = Remote(todo, TimeSpan.MaxValue, _shared.Wait); failed ??= ex; }
        foreach (var q in _local().ToList())
            if (_shared.GidOf(q.Id) == null) _shared.RecordLocal(PeerChangeKind.Added, q, q.Id, found: true);
        return failed;
    }

    const int MaxTogether = 1000;

    /// <summary>
    /// QSO condivisi cambiati, presi dalla coda: quelli nuovi entrano nel log tutti insieme, gli altri uno per volta finché dura
    /// <paramref name="budget"/>; poi si lascia respirare la finestra e si riprende (la coda non è vuota). Un QSO che non si riesce a scrivere non ferma gli altri.
    /// </summary>
    /// <param name="notDone">Riceve quelli non entrati nel log.</param>
    /// <returns>Il primo errore di scrittura, o null.</returns>
    public Exception? Remote(ConcurrentQueue<string> queue, TimeSpan budget, Action<string>? notDone = null)
    {
        Exception? failed = null;
        var t = System.Diagnostics.Stopwatch.StartNew();
        var fresh = new Dictionary<string, SharedQso>(StringComparer.Ordinal);
        while (fresh.Count < MaxTogether && t.Elapsed < budget && queue.TryDequeue(out var gid))
        {
            if (fresh.ContainsKey(gid)) continue;   // cambiato ancora mentre era in coda: più sotto si guarda com'è adesso
            if (_addMany != null && _shared.LocalIdOf(gid) == null && _shared.Get(gid) is { Deleted: false, Qso: { } q } r && Twin(q) == null) { fresh[gid] = r; continue; }
            try { Remote(gid); } catch (Exception ex) { failed ??= ex; notDone?.Invoke(gid); }
        }
        if (fresh.Count == 0 || _current?.Invoke() == false) return failed;
        if (fresh.Count == 1)   // uno solo, il caso di tutti i giorni: il punteggio si aggiorna senza rileggere tutto il log
        {
            var gid = fresh.Keys.First();
            try { Remote(gid); } catch (Exception ex) { failed ??= ex; notDone?.Invoke(gid); }
            return failed;
        }
        bool written = false;
        try { _addMany!(fresh.Values.Select(r => r.Qso!).ToList()); written = true; }
        catch (Exception ex) { failed ??= ex; }
        // come per uno solo: non scritti su disco possono essere comunque nel log in memoria, e vanno legati lo stesso
        var here = new HashSet<Qso>(_local(), ReferenceEqualityComparer.Instance);
        foreach (var (gid, r) in fresh)
        {
            if (here.Contains(r.Qso!)) _shared.Bind(gid, r.Qso!.Id);
            if (!written) { notDone?.Invoke(gid); continue; }
            _shared.Settle(gid, r);
            if (_shared.IsPending(gid)) queue.Enqueue(gid);   // intanto la rete ne ha portata una versione nuova
        }
        return failed;
    }

    /// <summary>Lo stesso QSO già nel log ma senza legame, o col legame a un identificativo unito a un altro.</summary>
    Qso? Twin(Qso q) => _local().FirstOrDefault(x => PeerLog.SameQso(x, q) && (_shared.GidOf(x.Id) is not { } g || _shared.Get(g) is { Deleted: true }));

    Qso? Find(long id) => _local().FirstOrDefault(x => x.Id == id);

    /// <summary>È cambiato il QSO condiviso <paramref name="gid"/>: il log locale prende la sua versione di adesso. Falso se quel log non è più aperto.</summary>
    public bool Remote(string gid)
    {
        if (_current?.Invoke() == false) return false;
        // si guarda lo stato di adesso e non quello del messaggio: nel frattempo il QSO può essere cambiato ancora
        if (_shared.Get(gid) is not { } r) return true;
        var local = _shared.LocalIdOf(gid); var here = local is long l ? Find(l) : null;
        if (r.Deleted || r.Qso is not { } q) { if (here != null) _delete(here.Id); }
        else
        {
            if (here == null && Twin(q) is { } twin)
            { here = twin; _shared.Bind(gid, twin.Id); }
            if (here != null) { q.Id = here.Id; if (!QsoEdit.Same(here, q)) { q.Extra = here.Extra; _update(q); } }
            else
            {
                if (local is long was) _forgetUndo(was);   // tornato dopo una cancellazione: prende un numero nuovo
                // non scritto su disco può essere comunque nel log in memoria: va legato lo stesso, o partirebbe come un QSO nuovo
                try { _add(q); } finally { if (ReferenceEquals(Find(q.Id), q)) _shared.Bind(gid, q.Id); }
            }
        }
        _shared.Settle(gid, r);
        return true;
    }
}
