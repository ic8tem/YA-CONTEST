// YA-CONTEST — GPL-3.0-or-later
// Invio dei QSO a QLog: scrittura diretta in qlog.db oppure UDP (WSJT-X Logged ADIF). Vedi Core/Export/QLogExport.cs.
// Le correzioni e le cancellazioni fatte in YA-CONTEST NON arrivano a QLog (si scrive solo, mai UPDATE o DELETE).
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class AppServices
{
    QLogSender? _qlog;
    string _qlogKey = "";
    string _qlogLastError = "";
    readonly SemaphoreSlim _qlogGate = new(1, 1);

    bool QLogActive => _s.QLog is { Enabled: true };

    QLogSender QLogSenderNow()
    {
        var s = _s.QLog ??= new QLogSettings();
        var key = $"{s.Method}|{s.DbPath}|{s.UdpTarget}|{s.AllowNewerSchema}";
        if (_qlog == null || key != _qlogKey)
        {
            Safe(() => _qlog?.Dispose());
            _qlog = new QLogSender(s);   // nuova copia di sicurezza alla prima scrittura dopo un cambio di file
            _qlogKey = key;
        }
        return _qlog;
    }

    QLogDxcc? QLogDxccOf(string call)
    {
        try
        {
            var m = _w.Cty?.Lookup(call);
            return m == null ? null : new QLogDxcc(DxccNumber(call), m.Entity.Name, m.Continent, m.CqZone, m.ItuZone);
        }
        catch { return null; }
    }

    AdifOptions QLogAdifOptions() => new() { ContestId = ContestNameForUdp(), ProgramVersion = Version, StationLog = _w.Session?.Def.IsStationLog == true, StationOf = _w.Session?.AdifOptions(Version).StationOf };

    /// <summary>Invio in sottofondo; gli errori si mostrano una volta (finché non cambia il messaggio o non si torna a scrivere).</summary>
    async Task<QLogResult?> SendToQLogAsync(IReadOnlyList<Qso> qsos, bool quiet)
    {
        if (qsos.Count == 0 || PracticeRefused()) return null;
        var sender = QLogSenderNow();
        var o = QLogAdifOptions();
        // QLog tiene QSO di più nominativi: in un gruppo ognuno va col suo. I dati si fissano adesso: fra poco può operare un altro
        var s = _w.Session; bool group = s?.Engine.Group != null;
        var own = _s.Station.Copy(); var me = qsos.ToDictionary(q => q, q => group ? s!.Engine.OperatorOf(q) : "");
        var st = me.Values.Distinct().ToDictionary(c => c, c => group ? StationOf(s!, c) : own);
        if (group) o.StationOf = q => (st[me[q]].Call, st[me[q]].Locator);
        var dxcc = st.ToDictionary(x => x.Key, x => DxccNumber(x.Value.Call));
        await _qlogGate.WaitAsync();
        try
        {
            var r = await Task.Run(() => sender.Send(qsos, q => (st[me[q]], dxcc[me[q]]), o, QLogDxccOf, group));
            _qlogLastError = "";
            return r;
        }
        catch (Exception ex)
        {
            var msg = ex is QLogException ? ex.Message : "QLog: " + ErrorText.Of(ex);
            Diagnostics.Write("QLog", ex);
            if (!quiet || msg != _qlogLastError) Ui(() => _w.Toast(msg));
            _qlogLastError = msg;
            return null;
        }
        finally { _qlogGate.Release(); }
    }

    void QLogOnQsoLogged(Qso q)
    {
        if (!QLogActive || q.IsDupe || _w.Session == null) return;
        _ = SendToQLogAsync(new[] { q }, quiet: true);
    }

    /// <summary>File › Invia tutto il log a QLog: i QSO già presenti in QLog si saltano (stesso nominativo, banda, modo e minuto).</summary>
    public async Task SendLogToQLogAsync()
    {
        var s = _w.Session;
        if (PracticeRefused()) return;
        if (s == null || s.Log.Count == 0) { _w.Toast("Nessun QSO da inviare"); return; }
        if (!await Trial.MaySend(_w, _s, "QLog")) return;
        _s.QLog ??= new QLogSettings();
        List<Qso> log;
        lock (s.Log) log = s.Log.Where(q => !q.IsDupe).OrderBy(q => q.TimeUtc).ToList();
        _w.Toast($"QLog: invio di {log.Count} QSO…");
        var r = await SendToQLogAsync(log, quiet: false);
        if (r is not { } x) return;
        _w.Toast(QLogSenderNow().Direct
            ? $"QLog: {x.Added} QSO scritti, {x.Skipped} già presenti" + (x.BackupPath != null ? $" (copia di sicurezza: {Path.GetFileName(x.BackupPath)})" : "") + ". In QLog aggiorna la vista del log (cambia filtro o riavvia)."
            : $"QLog: {x.Added} QSO inviati via UDP (QLog scarta da sé quelli che ha già)");
    }
}
