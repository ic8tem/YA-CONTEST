using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

/// <summary>Ore di attività e pause (OperatingTimeCalc) con le definizioni vere dei contest.</summary>
public class OperatingTimeTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));

    // sabato 30 maggio 2026 (CQ WPX CW), giorno 0 = sabato
    static readonly DateTime Sat = new(2026, 5, 30, 0, 0, 0, DateTimeKind.Utc);
    static DateTime T(int day, int h, int m) => Sat.AddDays(day).AddHours(h).AddMinutes(m);
    static Qso Q(DateTime t, string band = "20", int radio = 1, Mode mode = Mode.CW) => new() { TimeUtc = t, Band = band, Call = "X" + t.Ticks % 100000, Mode = mode, Radio = radio };

    /// <summary>Un QSO al minuto da <paramref name="from"/> a <paramref name="to"/> (escluso).</summary>
    static IEnumerable<Qso> Every(DateTime from, DateTime to, int stepMin = 1, string band = "20", int radio = 1)
    {
        for (var t = from; t < to; t = t.AddMinutes(stepMin)) yield return Q(t, band, radio);
    }

    [Fact]
    public void Wpx_singolo_operatore_36_su_48_con_pause()
    {
        var lim = TimeLimits.For(Def("CQWPXCW"), "SINGLE-OP ALL HIGH CW");
        Assert.Equal(36, lim.MaxOperatingHours);
        Assert.Equal(60, lim.MinOffMinutes);
        Assert.Equal(new TimeSpan(0, 0, 0), lim.StartTimeOfDay);
        // sabato 00:00–20:00 (20 h), pausa 8 h, domenica 04:00–14:00 (10 h): 30 h usate
        var log = Every(T(0, 0, 0), T(0, 20, 0), 2).Concat(Every(T(1, 4, 0), T(1, 14, 0), 2)).ToList();
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(1, 14, 0));
        Assert.Equal(T(0, 0, 0), r.StartUtc);
        Assert.Equal(30 * 60 - 1, r.OnMinutes);          // dall'ultimo QSO (13:58) a 14:00: un minuto di pausa in corso, troppo corta = attività
        Assert.Equal(1, r.CountedOffPeriods);
        Assert.Equal(6 * 60 + 1, r.RemainingMinutes);
        Assert.Equal(T(1, 20, 1), r.StopAtIfContinuousUtc);   // 14:00 + 6:01
        Assert.Equal(10 * 60 - 6 * 60 - 1, r.MandatoryOffMinutes);   // mancano 10 ore alla fine
        Assert.Empty(r.Warnings);
        Assert.NotNull(r.Current);
        Assert.False(r.Current!.Counted);
    }

    [Fact]
    public void Wpx_ore_superate_dice_da_quando_e_quanti_QSO()
    {
        var lim = TimeLimits.For(Def("CQWPXCW"), "SINGLE-OP ALL HIGH CW");
        var log = Every(T(0, 0, 0), T(1, 14, 0), 10).ToList();   // un QSO ogni 10 minuti per 38 ore: nessuna pausa valida
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(2, 1, 0));
        Assert.True(r.Ended);
        Assert.True(r.Exhausted);
        Assert.Equal(T(1, 12, 0), r.LimitReachedAtUtc);
        Assert.Equal(12, r.QsosAfterLimit);                  // 12:00 … 13:50
        Assert.Contains(r.Warnings, w => w.StartsWith("Superate le ore"));
    }

    [Fact]
    public void Pausa_esattamente_uguale_alla_minima()
    {
        var lim = TimeLimits.For(Def("CQWPXCW"), "SINGLE-OP ALL HIGH CW");
        // 12:00 → 13:00: solo 59 minuti senza QSO, non vale; 12:00 → 13:01: 60 minuti, vale
        var a = OperatingTimeCalc.Compute(lim, new[] { Q(T(0, 12, 0)), Q(T(0, 13, 0)) }, null, null, T(0, 13, 1));
        Assert.Equal(0, a.CountedOffPeriods);
        Assert.Equal(61, a.OnMinutes);
        Assert.Contains(a.OffPeriods, p => p.Kind == "pausa" && !p.Counted && p.Minutes == 59);
        var b = OperatingTimeCalc.Compute(lim, new[] { Q(T(0, 12, 0)), Q(T(0, 13, 1)) }, null, null, T(0, 13, 2));
        Assert.Equal(1, b.CountedOffPeriods);
        Assert.Equal(2, b.OnMinutes);
        // i secondi non contano: conta il minuto del QSO
        var c = OperatingTimeCalc.Compute(lim, new[] { Q(T(0, 12, 0).AddSeconds(5)), Q(T(0, 13, 1).AddSeconds(50)) }, null, null, T(0, 13, 2));
        Assert.Equal(1, c.CountedOffPeriods);
    }

    [Fact]
    public void Iota_12_ore_su_24()
    {
        var def = Def("IOTA");
        var lim = TimeLimits.For(def, "SOU-HP-12H");
        Assert.Equal(12, lim.MaxOperatingHours);
        Assert.Equal(new TimeSpan(12, 0, 0), lim.StartTimeOfDay);   // dal testo «12:00–12:00Z»
        var log = Every(T(0, 12, 30), T(0, 18, 30), 3).Concat(Every(T(1, 4, 0), T(1, 10, 0), 3)).ToList();
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(1, 12, 0));
        Assert.Equal(T(0, 12, 0), r.StartUtc);
        Assert.True(r.Ended);
        Assert.Equal(12 * 60 - 4, r.OnMinutes);   // i due tratti da 6 ore finiscono col QSO del minuto 18:27 e 09:57
        Assert.Equal(0, r.RemainingMinutes!.Value - 4);
        Assert.Empty(r.Warnings);
        // la categoria 24 ore non ha limiti
        Assert.False(TimeLimits.For(def, "SOU-HP-24H").HasHourLimit);
    }

    [Fact]
    public void Naqp_10_su_12_pausa_di_31_minuti_fra_due_QSO()
    {
        var lim = TimeLimits.For(Def("NAQPCW"), "SINGLE-OP LOW CW NON-ASSISTED");
        Assert.Equal(10, lim.MaxOperatingHours);
        Assert.Equal(30, lim.MinOffMinutes);
        Assert.Equal(new TimeSpan(18, 0, 0), lim.StartTimeOfDay);
        var log = new List<Qso> { Q(T(0, 18, 0)), Q(T(0, 18, 30)), Q(T(0, 19, 1)) };   // 29 e 30 minuti liberi
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(0, 19, 2));
        Assert.Equal(1, r.CountedOffPeriods);
        Assert.Equal(32, r.OnMinutes);   // 18:00–18:30 (31 minuti) + 19:01
        Assert.Contains(r.Warnings, w => w.Contains("1 pausa più corta di 30 minuti"));
    }

    [Fact]
    public void Wae_36_su_48_e_QTC_sono_attivita()
    {
        var def = Def("WAECW");
        var lim = TimeLimits.For(def, "SINGLE-OP ALL LOW CW");
        Assert.Equal(36, lim.MaxOperatingHours);
        Assert.False(TimeLimits.For(def, "MULTI-OP ALL CW").HasHourLimit);   // il multi non eredita le 36 ore
        var log = new List<Qso> { Q(T(0, 10, 0)), Q(T(0, 12, 0)) };
        var noQtc = OperatingTimeCalc.Compute(lim, log, null, null, T(0, 12, 1));
        Assert.Equal(1, noQtc.CountedOffPeriods);
        // un QTC alle 11:00 spezza la pausa in due tratti di 59 minuti: niente pausa valida
        var qtc = OperatingTimeCalc.Compute(lim, log, new[] { T(0, 11, 0) }, null, T(0, 12, 1));
        Assert.Equal(0, qtc.CountedOffPeriods);
        Assert.Equal(121, qtc.OnMinutes);
    }

    [Fact]
    public void Cq_ww_singolo_operatore_senza_limiti_classic_24()
    {
        var def = Def("CQWWCW");
        var so = TimeLimits.For(def, "SINGLE-OP ALL HIGH CW NON-ASSISTED");
        Assert.False(so.HasHourLimit);
        var log = Every(T(0, 0, 0), T(1, 23, 59), 5).ToList();
        var r = OperatingTimeCalc.Compute(so, log, null, null, T(2, 0, 0));
        Assert.Null(r.RemainingMinutes);
        Assert.Empty(r.Warnings);
        var classic = TimeLimits.For(def, "OVL-CLASSIC");
        Assert.Equal(24, classic.MaxOperatingHours);
    }

    [Fact]
    public void Rtty_roundup_valgono_solo_le_due_pause_piu_lunghe()
    {
        var lim = TimeLimits.For(Def("ARRLRTTY"), "SINGLE-OP ALL LOW RTTY NON-ASSISTED");
        Assert.Equal(2, lim.MaxOffPeriods);
        var start = T(0, 18, 0);
        var log = new List<Qso> { Q(start), Q(start.AddMinutes(41)), Q(start.AddMinutes(102)), Q(start.AddMinutes(183)), Q(start.AddMinutes(184)) };
        // buchi liberi: 40, 60, 80 minuti → valgono 60 e 80, quello da 40 conta come attività
        var r = OperatingTimeCalc.Compute(lim, log, null, null, start.AddMinutes(185));
        Assert.Equal(2, r.CountedOffPeriods);
        Assert.Equal(185 - 60 - 80, r.OnMinutes);
        Assert.Equal(0, r.OffPeriodsLeft);
        Assert.Contains(r.Warnings, w => w.Contains("ne sono ammesse 2"));
    }

    [Fact]
    public void Vhf_sei_ore_al_massimo_due_periodi()
    {
        var lim = TimeLimits.For(Def("IARUR1VHF"), "6H");
        Assert.Equal(2, lim.MaxOperatingPeriods);
        var log = Every(T(0, 14, 0), T(0, 16, 0), 5).Concat(Every(T(0, 19, 0), T(0, 20, 0), 5)).Concat(Every(T(1, 6, 0), T(1, 7, 0), 5)).ToList();
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(1, 14, 0));
        // contano le prime 6 ore dal primo QSO: vale solo la prima pausa, quella della notte è attività e il mattino dopo è oltre
        Assert.Equal(2, r.OnPeriods.Count);
        Assert.Equal(12, r.QsosAfterLimit);
        Assert.Contains(r.Warnings, w => w.Contains("vale solo la prima"));
        Assert.Contains(r.Warnings, w => w.Contains("valgono 0 punti"));
    }

    [Fact]
    public void Stew_perry_minuti_di_calendario()
    {
        var lim = TimeLimits.For(Def("STEWPERRY"), "SINGLE-OP HIGH");
        Assert.True(lim.CalendarMinutes);
        Assert.Equal(new TimeSpan(15, 0, 0), lim.StartTimeOfDay);
        // primo QSO alle 15:10: i 10 minuti prima contano come attività
        var r = OperatingTimeCalc.Compute(lim, new[] { Q(T(0, 15, 10)) }, null, null, T(0, 15, 11));
        Assert.Equal(11, r.OnMinutes);
    }

    [Fact]
    public void Pause_dichiarate_valide_corte_e_con_QSO_dentro()
    {
        var lim = TimeLimits.For(Def("CQWPXCW"), "SINGLE-OP ALL HIGH CW");
        var log = new List<Qso> { Q(T(0, 10, 0)), Q(T(0, 12, 0)), Q(T(0, 12, 30)), Q(T(0, 13, 0)), Q(T(0, 14, 10)) };
        var pauses = new List<DeclaredPause>
        {
            new() { Id = 1, StartUtc = T(0, 10, 1), EndUtc = T(0, 11, 59) },    // valida
            new() { Id = 2, StartUtc = T(0, 12, 1), EndUtc = T(0, 12, 29) },    // troppo corta
            new() { Id = 3, StartUtc = T(0, 12, 50), EndUtc = T(0, 14, 0) },   // QSO delle 13:00 dentro
            new() { Id = 4, StartUtc = T(0, 14, 11) },                          // in corso
        };
        var r = OperatingTimeCalc.Compute(lim, log, null, pauses, T(0, 14, 40));
        Assert.True(r.Pauses[0].Valid);
        Assert.False(r.Pauses[1].Valid);
        Assert.Contains("Troppo corta", r.Pauses[1].Message);
        Assert.Equal(1, r.Pauses[2].QsosInside);
        Assert.Contains(r.Warnings, w => w.Contains("QSO durante la pausa"));
        Assert.False(r.Pauses[3].Valid);
        Assert.Contains("15:11", r.Pauses[3].Message);   // valida dopo 60 minuti senza QSO dalle 14:11
        var later = OperatingTimeCalc.Compute(lim, log, null, pauses, T(0, 15, 20));
        Assert.True(later.Pauses[3].Valid);
        Assert.True(later.Current!.Counted);
    }

    [Fact]
    public void Multi_two_cambi_di_banda_per_trasmettitore()
    {
        var lim = TimeLimits.For(Def("CQWWCW"), "MULTI-OP TWO ALL HIGH CW");
        Assert.Equal(8, lim.MaxBandChangesPerHour);
        Assert.True(lim.PerTransmitter);
        var log = new List<Qso>();
        string[] bands = { "20", "40" };
        for (int i = 0; i < 10; i++) log.Add(Q(T(0, 10, i * 5), bands[i % 2], radio: 1));   // 9 cambi in un'ora
        for (int i = 0; i < 4; i++) log.Add(Q(T(0, 10, i * 5 + 1), i % 2 == 0 ? "15" : "10", radio: 2));
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(0, 10, 50));
        var tx1 = r.Transmitters.Single(t => t.Radio == 1);
        var tx2 = r.Transmitters.Single(t => t.Radio == 2);
        Assert.Equal(9, tx1.ChangesThisHour);
        Assert.Equal(1, tx1.HoursOverChangeLimit);
        Assert.Equal(3, tx2.ChangesThisHour);
        Assert.Contains(r.Warnings, w => w.StartsWith("Trasmettitore 1"));
    }

    [Fact]
    public void Regola_dei_dieci_minuti_quando_si_puo_cambiare()
    {
        var lim = TimeLimits.For(Def("IARUHF"), "MULTI-OP ONE HIGH ASSISTED ALL MIXED");
        Assert.True(lim.TenMinuteRule);
        Assert.True(lim.TenMinuteIncludesMode);
        var log = new List<Qso> { Q(T(0, 12, 0), "20"), Q(T(0, 12, 4), "20", mode: Mode.SSB), Q(T(0, 12, 12), "15") };
        var r = OperatingTimeCalc.Compute(lim, log, null, null, T(0, 12, 15));
        var tx = Assert.Single(r.Transmitters);
        Assert.Equal(1, tx.TenMinuteViolations);   // il cambio di modo alle 12:04 è prima dei 10 minuti
        Assert.Equal("15", tx.Band);
        Assert.Equal(T(0, 12, 22), tx.FreeChangeAtUtc);
    }

    [Fact]
    public void Inizio_del_contest_stimato()
    {
        var lim = TimeLimits.For(Def("CQWPXCW"), "SINGLE-OP ALL HIGH CW");
        Assert.Equal(T(0, 0, 0), lim.GuessStart(T(0, 0, 3), T(0, 1, 0)));
        Assert.Equal(T(0, 0, 0), lim.GuessStart(T(0, 23, 0), T(1, 1, 0)));
        Assert.Equal(T(0, 0, 0), lim.GuessStart(T(-1, 23, 55), T(0, 1, 0)));   // orologio un po' avanti: non è il giorno prima
        Assert.Equal(T(0, 0, 0), lim.GuessStart(null, T(-1, 22, 30)));           // log vuoto poco prima dell'inizio
        Assert.Equal(new TimeSpan(14, 0, 0), TimeLimits.StartFromWhen("primo fine settimana completo del mese, sabato 14:00 – domenica 13:59 UTC. 2027"));
        Assert.Equal(new TimeSpan(18, 0, 0), TimeLimits.StartFromWhen("2° weekend completo di gennaio, 1800Z"));
    }

    [Fact]
    public void Verifica_del_regolamento_usa_il_calcolo_a_minuti()
    {
        var def = Def("CQWPXCW");
        var eng = new ScoringEngine(def, new StationInfo { Call = "IC8TEM", Locator = "JN70" }, null);
        var log = Every(T(0, 0, 0), T(1, 14, 0), 10).ToList();
        var msgs = RulesChecker.Check(eng, log, "SINGLE-OP ALL HIGH CW", T(2, 0, 0));
        Assert.True(msgs.Any(m => m.StartsWith("Attività: 37:51 ore su 36")), string.Join("\n", msgs));
        Assert.Contains(msgs, m => m.StartsWith("Superate le ore"));
    }

    // ------------------------------------------------------------------ NTP

    /// <summary>Risposta registrata di un server NTP (stratum 2, versione 4, modo server); tempi scelti per un PC indietro di 1,5 s.</summary>
    static byte[] RecordedResponse(DateTime t2, DateTime t3)
    {
        var hex = "240203e8000000a6000005b2c0a8010a" + "eda2f7b10f5c28f6" + new string('0', 16) + new string('0', 16) + new string('0', 16);
        var p = Convert.FromHexString(hex);
        NtpClock.WriteTimestamp(p, 32, t2);
        NtpClock.WriteTimestamp(p, 40, t3);
        return p;
    }

    [Fact]
    public void Ntp_scarto_dal_pacchetto()
    {
        var t1 = new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc);
        var t4 = t1.AddMilliseconds(40);
        // il server riceve dopo 20 ms di viaggio e risponde subito, con l'ora vera 1,5 s avanti a quella del PC
        var t2 = t1.AddMilliseconds(1520);
        var r = NtpClock.Parse(RecordedResponse(t2, t2.AddMilliseconds(0)), t1, t4, "pool.ntp.org");
        Assert.NotNull(r);
        Assert.Equal(2, r!.Stratum);
        Assert.InRange(r.Offset.TotalMilliseconds, 1499, 1501);
        Assert.InRange(r.RoundTrip.TotalMilliseconds, 39, 41);
        Assert.Contains("indietro di 1.5 s", r.Describe().Replace(',', '.'));
    }

    [Fact]
    public void Ntp_pacchetto_byte_per_byte()
    {
        // pacchetto di risposta scritto byte per byte come da RFC 4330 (dal container l'UDP 123 è chiuso, non si può registrare dal vivo):
        // 24 = LI 0, VN 4, modo 4 (server); stratum 1; poll 3; precision −24; root delay/dispersion; refid «GPS\0»;
        // reference = 0; originate = 0; receive = 21/12/2026 23:07:06,120; transmit = 23:07:06,1205
        var p = Convert.FromHexString("240103e8" + "00000000" + "00000001" + "47505300" + new string('0', 16) + new string('0', 16)
            + "eed42f9a1eb851eb" + "eed42f9a1ed91687");
        Assert.Equal(48, p.Length);
        var t2 = NtpClock.ReadTimestamp(p, 32);
        Assert.InRange((t2 - new DateTime(2026, 12, 21, 23, 7, 6, 120, DateTimeKind.Utc)).TotalMilliseconds, -0.01, 0.01);
        // il PC ha mandato la domanda 10 ms prima secondo il suo orologio, che va 2 s avanti
        var t1 = t2.AddSeconds(2).AddMilliseconds(-10);
        var r = NtpClock.Parse(p, t1, t1.AddMilliseconds(21));
        Assert.NotNull(r);
        Assert.Equal(1, r!.Stratum);
        Assert.InRange(r.Offset.TotalMilliseconds, -2001, -1999);
        Assert.Contains("avanti di 2.0 s", r.Describe().Replace(',', '.'));
    }

    [Fact]
    public void Ntp_risposte_non_valide()
    {
        var t = DateTime.UtcNow;
        Assert.Null(NtpClock.Parse(new byte[20], t, t));
        var kod = RecordedResponse(t, t); kod[1] = 0;   // stratum 0 = kiss of death
        Assert.Null(NtpClock.Parse(kod, t, t));
        var client = RecordedResponse(t, t); client[0] = 0x23;   // modo client
        Assert.Null(NtpClock.Parse(client, t, t));
        // la domanda: versione 4, modo client, tempo di partenza nel campo transmit
        var req = NtpClock.BuildRequest(t);
        Assert.Equal(0x23, req[0]);
        Assert.InRange((NtpClock.ReadTimestamp(req, 40) - t).TotalMilliseconds, -1, 1);
    }
}
