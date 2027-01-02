// YA-CONTEST — GPL-3.0-or-later
// QSO arrivati dalle altre postazioni riportati nel log locale, e log locale riallineato quando si riaccende il collegamento.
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

    /// <param name="add">Aggiunge il QSO al log locale e gli dà l'Id.</param>
    /// <param name="forgetUndo">Il QSO con questo Id torna con un numero nuovo: l'annulla non deve più toccarlo.</param>
    /// <param name="current">Falso da quando si è aperto un altro log: i QSO ancora in coda non si scrivono più (entrano riaprendo questo).</param>
    /// <param name="deletedHere">Vero se il QSO con questo Id è stato cancellato in questo log.</param>
    public QsoShare(PeerLog shared, Func<IReadOnlyList<Qso>> local, Action<Qso> add, Action<Qso> update, Action<long> delete, Action<long> forgetUndo, Func<bool>? current = null, Func<long, bool>? deletedHere = null)
    { _shared = shared; _local = local; _add = add; _update = update; _delete = delete; _forgetUndo = forgetUndo; _current = current; _deletedHere = deletedHere; }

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
            if (!r.Deleted && _shared.LocalIdOf(r.Gid) == null || _shared.IsPending(r.Gid))
                try { Remote(r.Gid); } catch (Exception ex) { _shared.Wait(r.Gid); failed ??= ex; }
        }
        foreach (var q in _local().ToList())
            if (_shared.GidOf(q.Id) == null) _shared.RecordLocal(PeerChangeKind.Added, q, q.Id, found: true);
        return failed;
    }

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
            // già nel log ma senza legame, o col legame a un identificativo unito a questo
            if (here == null && _local().FirstOrDefault(x => PeerLog.SameQso(x, q) && (_shared.GidOf(x.Id) is not { } g || _shared.Get(g) is { Deleted: true })) is { } twin)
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
