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
        // contest a tornate: conta quella di adesso (o l'ultima fatta), non tutto il log; ore contate per banda: quelle della banda in uso
        var all = ContestRounds.Split(s.Def, RulesCategory(s), s.Log.ToList(), s.StartOverrideUtc);
        var (lim, start, log) = all.LastOrDefault(x => x.Limits.PerBand && x.Qsos.Count > 0 && x.Qsos[0].Band == _w.CurrentBand) is { Limits: not null } mine ? mine : all[^1];
        if (lim.PerBand && log.Count > 0) lim.Bands = new[] { log[0].Band };
        return OperatingTimeCalc.Compute(lim, log, s.Qtcs.Select(q => q.TimeUtc), s.Pauses, nowUtc ?? DateTime.UtcNow, start);
    }

    ((ContestSession?, long, int, int, long, string, int, string) Key, PauseNow? Pause, BandTimes? Band) _times;

    /// <summary>Pausa in corso e tempi sulla banda, per l'orologio e gli avvisi. Il log si rilegge solo quando cambia o a ogni minuto nuovo.</summary>
    internal (PauseNow? Pause, BandTimes? Band) TimesNow(DateTime now)
    {
        if (_w.Session is not { } s || s.Log.Count == 0) return default;
        var cat = RulesCategory(s);
        int tx = _s.MultiOpEnabled ? _s.MultiOpTx : s.Tx;
        var key = (s, s.Score.Generation, s.Log.Count, s.Qtcs.Count, now.Ticks / TimeSpan.TicksPerMinute, cat, tx, _s.MultiOpEnabled ? _s.MultiOpRules : "");
        if (_times.Key.Equals(key)) return (_times.Pause, _times.Band);
        PauseNow? pause = null; BandTimes? band = null;
        try
        {
            if (ContestNow.Piece(s.Def, cat, s.Log.ToList(), now, s.StartOverrideUtc) is { } p)
            {
                // l'inizio è quello dell'edizione: un QSO di prova della sera prima non accorcia il contest
                var r = OperatingTimeCalc.Compute(p.Limits, p.Qsos, s.Qtcs.Select(q => q.TimeUtc), null, now, p.Start);
                pause = PauseNow.Of(r);
                var rules = (_s.MultiOpEnabled && _s.MultiOpRules != AutoRules ? YaContest.Core.MultiOp.InterlockPresets.ByName(_s.MultiOpRules) : null) ?? s.TxRules;
                band = BandTimes.Of(rules, s.Log, tx, now);
            }
        }
        catch (Exception ex) { Diagnostics.Write("Tempi accanto all'orologio", ex); }
        _times = (key, pause, band);
        return (pause, band);
    }

    /// <summary>Banda con sessioni a tempo (CQ Bande Basse) ancora in pausa: fino a quando.</summary>
    internal DateTime? BandPausedUntil(string band, DateTime now) =>
        _w.Session is { } s && s.Def.Rules?.Timing?.BandSessions.FirstOrDefault(b => b.Band == band) is { } r ? BandSessionStatus.Compute(r, s.Log, now).FreeAtUtc : null;

    string _sessionToast = "";

    /// <summary>Bande con sessioni a tempo (CQ Bande Basse, 160 m): conto alla rovescia accanto all'orologio, con avvisi.</summary>
    internal string BandSessionText()
    {
        if (_w.Session is not { } s || s.Def.Rules?.Timing?.BandSessions is not { Count: > 0 } rules) return "";
        var now = DateTime.UtcNow; var parts = new List<string>();
        foreach (var r in rules)
        {
            var st = BandSessionStatus.Compute(r, s.Log, now);
            var txt = st.Text(now);
            if (txt.Length > 0) parts.Add(YaContest.Core.Lang.T(txt));   // insieme all'orologio non si riconoscerebbe
            var stage = st.OpenUntilUtc is { } o ? (o - now).TotalSeconds <= 120 ? "fine" : "aperta" : st.FreeAtUtc != null ? "pausa" : "libera";
            var key = s.FilePath + "|" + r.Band + "|" + stage;
            if (key == _sessionToast) continue;
            bool same = _sessionToast.StartsWith(s.FilePath + "|" + r.Band + "|", StringComparison.Ordinal);
            _sessionToast = key;
            if (!same) continue;   // niente avvisi vecchi all'apertura
            if (stage == "fine") _w.Toast($"{r.Band} m: restano 2 minuti, poi {r.PauseMinutes} di pausa");
            else if (stage == "pausa") _w.Toast($"{r.Band} m: sessione finita, si torna alle {st.FreeAtUtc:HH:mm} UTC");
            else if (stage == "libera") _w.Toast($"{r.Band} m: pausa finita, la banda è di nuovo libera");
        }
        return string.Join("   ", parts);
    }

    string _offToastKey = "";
    int _offToastLevel = int.MaxValue;

    /// <summary>Ogni 30 secondi: un avviso quando le ore di attività scendono sotto 30 e 10 minuti, e quando finiscono.</summary>
    void OffTimeTick()
    {
        AwakeTick(); ClockTick();
        if (!_s.OperatingTimeToasts) return;
        var s = _w.Session;
        if (s == null || s.Log.Count == 0) return;
        TimeReport? r;
        try { r = OffTimeReport(); } catch (Exception ex) { Diagnostics.Write("Ore di attività", ex); return; }
        if (r?.RemainingMinutes is not int rem || r.Ended || !r.Started) return;
        string band = r.Limits.PerBand && r.Limits.Bands.Count == 1 ? " in " + YaContest.Core.Model.AmpBandPolicy.Label(r.Limits.Bands[0]) : "";
        var key = s.FilePath + "|" + r.Limits.CategoryId + band;
        if (key != _offToastKey) { _offToastKey = key; _offToastLevel = rem <= 0 ? 0 : rem <= 10 ? 10 : rem <= 30 ? 30 : int.MaxValue; return; }   // niente avvisi vecchi all'apertura
        int level = rem <= 0 ? 0 : rem <= 10 ? 10 : rem <= 30 ? 30 : int.MaxValue;
        bool lower = level < _offToastLevel;
        _offToastLevel = level;   // se una pausa diventa valida le ore risalgono: l'avviso si riarma
        if (!lower) return;
        _w.Toast(level == 0
            ? $"Ore di attività finite{band} ({r.Limits.MaxOperatingHours:0.#} h): i QSO da adesso rischiano di non contare — Ctrl+O"
            : $"Restano {rem} minuti di attività{band} su {r.Limits.MaxOperatingHours:0.#} ore — Ctrl+O per le pause");
    }

    string _testQsosKey = "";

    /// <summary>All'ora d'inizio, se nel log ci sono QSO di prova, propone una volta sola di archiviarli e ripartire da 001.</summary>
    void TestQsosTick()
    {
        var s = _w.Session;
        if (s == null || s.Log.Count == 0) return;
        try
        {
            if (PreContestQsos.FindAt(s.Def, RulesCategory(s), s.Log, DateTime.UtcNow, s.StartOverrideUtc) is not { } f) return;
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
        _clockAt = Environment.TickCount64;
        _w.Closed += (_, _) => KeepAwake.Set(false);
        if (!_s.ClockCheckNtp) { ClockCheckStatus = "Controllo dell'orologio con NTP spento"; return; }
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            if (!PracticeLog.Held) await CheckClockAsync(false).ConfigureAwait(false);
        });
    }

    long _clockAt;
    bool _clockSilent;   // «ora non controllata» già detto

    /// <summary>L'orologio si ricontrolla ogni ora, e subito al risveglio se il PC ha dormito più di un'ora.</summary>
    void ClockTick()
    {
        if (!_s.ClockCheckNtp || Environment.TickCount64 - _clockAt < 3600_000) return;
        _clockAt = Environment.TickCount64;
        _ = Task.Run(() => CheckClockAsync(false));
    }

    /// <summary>Gara in corso con un log aperto e scrivibile: il PC resta sveglio; finita la gara, o chiuso il log, torna come prima.</summary>
    internal void AwakeTick()
    {
        bool on = false;
        try { on = _s.KeepAwake && _w.Session is { ReadOnly: false } s && ContestNow.Running(s.Def, RulesCategory(s), s.Log, DateTime.UtcNow, s.StartOverrideUtc); }
        catch (Exception ex) { Diagnostics.Write("PC sveglio", ex); }
        KeepAwake.Set(on);
    }

    readonly PeerClock _peerClock = new();
    DateTime _peerClockAt;

    /// <summary>Domanda e risposta con un'altra postazione (ora di qui, di là, di là, di qui): avviso, al massimo ogni ora, se i due orologi non vanno d'accordo.</summary>
    internal void PeerClockSample(string station, DateTime t1, DateTime t2, DateTime t3, DateTime t4) => Ui(() =>
    {
        _peerClock.Add(station, t1, t2, t3, t4);
        if (DateTime.UtcNow - _peerClockAt < TimeSpan.FromHours(1) || _peerClock.Warning(DateTime.UtcNow) is not { } w) return;
        _peerClockAt = DateTime.UtcNow;
        _w.Toast("Attenzione: " + w);
    });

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
            // in portatile senza rete: lo si dice una volta sola, poi di nuovo solo dopo un controllo riuscito
            if (manual) Ui(() => _w.Toast(ClockCheckStatus));
            else if (!_clockSilent) { _clockSilent = true; Ui(() => _w.Toast("Ora del PC non controllata: nessun server risponde (rete assente?). I QSO prendono l'ora del PC: confrontala a mano con un orologio sicuro")); }
            return;
        }
        _clockSilent = false;
        var off = r.Offset.TotalSeconds;
        ClockCheckStatus = $"Orologio controllato con {r.Server} alle {DateTime.UtcNow:HH:mm} UTC: scarto {off:+0.00;-0.00} s";
        if (Math.Abs(off) > 2)
            Ui(() => _w.Toast($"Attenzione: {r.Describe()} (server {r.Server}). Gli orari dei QSO saranno sbagliati: sincronizza l'ora del PC."));
        else if (manual) Ui(() => _w.Toast($"Orologio a posto: scarto {off:+0.00;-0.00} s ({r.Server})"));
    }
}
