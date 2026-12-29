// YA-CONTEST — GPL-3.0-or-later
// Ore di attività e pause durante il contest (avvisi quando restano 30 e 10 minuti) e controllo dell'orologio con NTP all'avvio.
using YaContest.Core.Contest;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Categoria per il regolamento: sezione EDI (VHF) più categoria Cabrillo, come in File › Verifica del regolamento.</summary>
    public string RulesCategory(ContestSession s) => (_s.EdiSectionFor(s.Def.Id) + " " + _s.Category).Trim();

    /// <summary>Ore di attività e pause del contest aperto, adesso.</summary>
    public TimeReport? OffTimeReport(DateTime? nowUtc = null)
    {
        var s = _w.Session;
        if (s == null) return null;
        var lim = TimeLimits.For(s.Def, RulesCategory(s));
        return OperatingTimeCalc.Compute(lim, s.Log, s.Qtcs.Select(q => q.TimeUtc), s.Pauses, nowUtc ?? DateTime.UtcNow, s.StartOverrideUtc);
    }

    string _offToastKey = "";
    int _offToastLevel = int.MaxValue;

    /// <summary>Ogni 30 secondi: un avviso quando le ore di attività scendono sotto 30 e 10 minuti, e quando finiscono.</summary>
    void OffTimeTick()
    {
        if (!_s.OperatingTimeToasts) return;
        var s = _w.Session;
        if (s == null || s.Log.Count == 0) return;
        TimeReport? r;
        try { r = OffTimeReport(); } catch (Exception ex) { Diagnostics.Write("Ore di attività", ex); return; }
        if (r?.RemainingMinutes is not int rem || r.Ended || !r.Started) return;
        var key = s.FilePath + "|" + r.Limits.CategoryId;
        if (key != _offToastKey) { _offToastKey = key; _offToastLevel = rem <= 0 ? 0 : rem <= 10 ? 10 : rem <= 30 ? 30 : int.MaxValue; return; }   // niente avvisi vecchi all'apertura
        int level = rem <= 0 ? 0 : rem <= 10 ? 10 : rem <= 30 ? 30 : int.MaxValue;
        bool lower = level < _offToastLevel;
        _offToastLevel = level;   // se una pausa diventa valida le ore risalgono: l'avviso si riarma
        if (!lower) return;
        _w.Toast(level == 0
            ? $"Ore di attività finite ({r.Limits.MaxOperatingHours:0.#} h): i QSO da adesso rischiano di non contare — Ctrl+O"
            : $"Restano {rem} minuti di attività su {r.Limits.MaxOperatingHours:0.#} ore — Ctrl+O per le pause");
    }

    string _testQsosKey = "";

    /// <summary>All'ora d'inizio, se nel log ci sono QSO di prova, propone una volta sola di archiviarli e ripartire da 001.</summary>
    void TestQsosTick()
    {
        var s = _w.Session;
        if (s == null || s.Log.Count == 0) return;
        try
        {
            if (PreContestQsos.Find(TimeLimits.For(s.Def, RulesCategory(s)).StartTimeOfDay, s.Log, DateTime.UtcNow, s.StartOverrideUtc) is not { } f) return;
            var key = $"{s.FilePath}|{f.StartUtc:s}";
            if (key == _testQsosKey) return;
            _testQsosKey = key;
            new TestQsosDialog(f.StartUtc, f.Count, () => ArchiveTestQsos(s, f.StartUtc)).Show(_w);
        }
        catch (Exception ex) { Diagnostics.Write("QSO di prova", ex); }
    }

    void ArchiveTestQsos(ContestSession s, DateTime startUtc)
    {
        if (_w.Session != s) return;
        try
        {
            var (removed, copy) = s.ArchiveBefore(startUtc);
            foreach (var q in removed) OnQsoDeleted(q);
            _w.ClearSerialReservation();
            _w.Toast(removed.Count == 0 ? "Nessun QSO di prova da archiviare" : $"{removed.Count} QSO di prova archiviati in {Path.GetFileName(copy)}");
        }
        catch (Exception ex) { Diagnostics.Write("QSO di prova", ex); _w.Toast("QSO di prova non archiviati: " + ErrorText.Of(ex)); }
    }

    /// <summary>Ultimo controllo dell'orologio (null = non fatto o nessun server ha risposto).</summary>
    public NtpResult? ClockCheck { get; private set; }
    public string ClockCheckStatus { get; private set; } = "Orologio non ancora controllato";

    /// <summary>All'avvio, dopo qualche secondo e senza bloccare nulla: ora del PC confrontata con pool.ntp.org / time.google.com.</summary>
    void ScheduleClockCheck()
    {
        if (!_s.ClockCheckNtp) { ClockCheckStatus = "Controllo dell'orologio con NTP spento"; return; }
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            await CheckClockAsync(false).ConfigureAwait(false);
        });
    }

    /// <summary>Controlla l'orologio; avvisa se lo scarto supera 2 secondi (o sempre, se chiesto a mano).</summary>
    public async Task CheckClockAsync(bool manual)
    {
        NtpResult? r = null;
        try { r = await NtpClock.QueryAsync(null, 2000).ConfigureAwait(false); }
        catch (Exception ex) { Diagnostics.Write("NTP", ex); }
        ClockCheck = r;
        if (r == null)
        {
            ClockCheckStatus = $"Orologio non controllato: nessun server NTP ha risposto ({DateTime.UtcNow:HH:mm} UTC; rete assente o porta UDP 123 chiusa)";
            if (manual) Ui(() => _w.Toast(ClockCheckStatus));
            return;
        }
        var off = r.Offset.TotalSeconds;
        ClockCheckStatus = $"Orologio controllato con {r.Server} alle {DateTime.UtcNow:HH:mm} UTC: scarto {off:+0.00;-0.00} s";
        if (Math.Abs(off) > 2)
            Ui(() => _w.Toast($"Attenzione: {r.Describe()} (server {r.Server}). Gli orari dei QSO saranno sbagliati: sincronizza l'ora di Windows prima del contest."));
        else if (manual) Ui(() => _w.Toast($"Orologio a posto: scarto {off:+0.00;-0.00} s ({r.Server})"));
    }
}
