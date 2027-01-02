// YA-CONTEST — GPL-3.0-or-later
// Difetti della revisione su punti e orari: inizio a mano coi contest a tornate, ore contate per banda, QSO dopo la mezzanotte, log
// vecchio senza dati, confronto dei log con lo stesso punteggio della finestra principale, gara in corso con più serate nel log.
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class TimingReviewTests
{
    static ContestDefinition Def(string id) => ContestRoundsTests.Def(id);
    static DateTime T(string s) => DateTime.SpecifyKind(DateTime.ParseExact(s, "yyyy-MM-dd HH:mm", null), DateTimeKind.Utc);
    static readonly StationInfo Me = new() { Call = "IC8TST", Locator = "JN70CN" };
    static int _n;
    static Qso Q(string t, string band = "2", Mode mode = Mode.SSB) => new() { Id = ++_n, Call = "I" + _n % 10 + "A" + (char)('A' + _n / 10 % 26) + (char)('A' + _n % 26), Band = band, Mode = mode, TimeUtc = T(t), RcvdExch = new[] { "59", "001", "JN61HU" } };
    static (DateTime, DateTime)? P(string id, string t, string band, string start) => ContestPeriod.ForQso(Def(id), "", Array.Empty<Qso>(), Q(t, band), T(start));

    // ------------------------------------------------------------------ 1: inizio a mano

    [Theory]
    // Lazio, inizio a mano alle 08:00 o alle 07:30: i 432 restano 12–15
    [InlineData("LAZIOVHF", "2027-08-01 08:00", "2", "2027-08-01 10:00", "2027-08-01 08:00", "2027-08-01 12:00")]
    [InlineData("LAZIOVHF", "2027-08-01 08:00", "70cm", "2027-08-01 12:30", "2027-08-01 12:00", "2027-08-01 15:00")]
    [InlineData("LAZIOVHF", "2027-08-01 07:30", "2", "2027-08-01 07:40", "2027-08-01 07:30", "2027-08-01 11:30")]
    [InlineData("LAZIOVHF", "2027-08-01 07:30", "70cm", "2027-08-01 14:50", "2027-08-01 12:00", "2027-08-01 15:00")]
    // inizio a mano per la seconda parte: i 144 restano 8–12
    [InlineData("LAZIOVHF", "2027-08-01 12:30", "70cm", "2027-08-01 13:00", "2027-08-01 12:30", "2027-08-01 15:30")]
    [InlineData("LAZIOVHF", "2027-08-01 12:30", "2", "2027-08-01 11:50", "2027-08-01 08:00", "2027-08-01 12:00")]
    // Vecchiacchi: sabato 144 a mano, domenica i 432 sono 8–12
    [InlineData("VECCHIACCHI", "2027-12-04 14:00", "70cm", "2027-12-05 08:30", "2027-12-05 08:00", "2027-12-05 12:00")]
    [InlineData("VECCHIACCHI", "2027-12-04 15:00", "2", "2027-12-04 22:30", "2027-12-04 15:00", "2027-12-04 23:00")]
    // IAC: la serata di gennaio nello stesso log di febbraio
    [InlineData("IAC", "2027-02-02 18:30", "2", "2027-01-05 21:00", "2027-01-05 18:00", "2027-01-05 22:00")]
    [InlineData("IAC", "2027-02-02 18:30", "2", "2027-02-02 22:10", "2027-02-02 18:30", "2027-02-02 22:30")]
    public void Inizio_a_mano_solo_per_la_sua_tornata(string id, string start, string band, string qso, string from, string to)
    {
        Assert.Equal((T(from), T(to)), P(id, qso, band, start));
        var e = ContestEnd.For(Def(id), "", T(start))!;
        Assert.Null(e.EndedBefore(T(to).AddMinutes(-1), band)); Assert.Equal(T(to), e.EndedBefore(T(to).AddMinutes(1), band));
    }

    [Fact]
    public void Inizio_a_mano_i_punti_delle_altre_bande_restano()
    {
        var d = Def("LAZIOVHF");
        var log = new[] { Q("2027-08-01 08:10"), Q("2027-08-01 12:30", "70cm"), Q("2027-08-01 14:30", "70cm"), Q("2027-08-01 15:10", "70cm") };
        new ScoringEngine(d, Me, null) { End = ContestEnd.For(d, "", T("2027-08-01 08:00")) }.Score(log);
        Assert.Equal(new[] { true, true, true, false }, log.Select(q => q.Points > 0));
        // il Trofeo 59: l'inizio a mano di maggio non fa scadere le sei ore di luglio
        var t = Def("TROFEOARIVHF");
        var two = new[] { Q("2027-05-01 15:00"), Q("2027-05-01 20:30"), Q("2027-07-03 15:00"), Q("2027-07-03 17:00"), Q("2027-07-03 23:30") };
        new ScoringEngine(t, Me, null) { Hours = CountedHours.For(t, "", "59", null, T("2027-05-01 14:30")) }.Score(two);
        Assert.Equal(new[] { true, true, true, true, false }, two.Select(q => q.Points > 0));
        // gara in corso la domenica, anche se l'inizio a mano è di sabato
        var v = Def("VECCHIACCHI"); var vl = new List<Qso> { Q("2027-12-04 15:10") };
        Assert.True(ContestPeriod.Running(v, "", vl, T("2027-12-05 09:00"), TimeSpan.Zero, T("2027-12-04 15:00")));
        Assert.True(ContestNow.Running(v, "", vl, T("2027-12-05 09:00"), T("2027-12-04 15:00")));
        Assert.True(ContestPeriod.Running(v, "", vl, T("2027-12-04 22:30"), TimeSpan.Zero, T("2027-12-04 15:00")));
        Assert.False(ContestPeriod.Running(v, "", vl, T("2027-12-04 23:30"), TimeSpan.Zero, T("2027-12-04 15:00")));
        Assert.False(ContestPeriod.Running(v, "", vl, T("2027-12-04 14:30"), TimeSpan.Zero, T("2027-12-04 15:00")));
    }

    [Fact]
    public void Inizio_a_mano_in_un_giorno_che_la_definizione_non_ha()
    {
        // date 2028 del Romagna non scritte: non si sa quanto dura, quindi niente zeri
        Assert.Null(P("ROMAGNAVHF", "2028-01-02 16:00", "2", "2028-01-02 09:00"));
        // Trofeo 50 di venerdì: sei ore da quando ha detto l'operatore
        Assert.Equal((T("2027-05-28 10:00"), T("2027-05-28 16:00")), P("TROFEOARI50", "2027-05-28 11:00", "6", "2027-05-28 10:00"));
        Assert.Null(ContestPeriod.ForQso(Def("ROMAGNAVHF"), "", Array.Empty<Qso>(), Q("2028-01-02 10:00")));
    }

    // ------------------------------------------------------------------ 2: sei ore per banda

    [Fact]
    public void Sei_ore_per_banda_avvisi_e_controllo_come_il_punteggio()
    {
        var d = Def("OKSUBREG1");
        var log = new List<Qso>();
        for (int m = 0; m < 360; m += 20) { log.Add(Q(T("2027-03-06 14:00").AddMinutes(m).ToString("yyyy-MM-dd HH:mm"))); log.Add(Q(T("2027-03-06 20:00").AddMinutes(m).ToString("yyyy-MM-dd HH:mm"), "70cm")); }
        log = log.OrderBy(q => q.TimeUtc).ToList();
        var eng = new ScoringEngine(d, Me, null) { Hours = CountedHours.For(d, "", "6H SO") };
        eng.Score(log); Assert.All(log, q => Assert.True(q.Points > 0));
        var parts = ContestRounds.Split(d, "6H SO", log);
        Assert.Equal(2, parts.Count); Assert.All(parts, p => Assert.Single(p.Qsos.Select(q => q.Band).Distinct()));
        Assert.Equal("70cm", parts[^1].Qsos[0].Band);   // l'ultima è quella dell'ultimo QSO
        foreach (var p in parts) Assert.DoesNotContain(OperatingTimeCalc.Compute(p.Limits, p.Qsos, null, null, T("2027-03-07 14:00"), p.Start).Warnings, w => w.Contains("Superate"));
        Assert.DoesNotContain(RulesChecker.Check(eng, log, "6H SO"), m => m.Contains("Superate"));
        // un'ora di troppo a 144: si dice, e con la banda
        log.Insert(18, Q("2027-03-06 20:30")); eng.Score(log); Assert.Single(log, q => q.Points == 0);
        Assert.Contains(RulesChecker.Check(eng, log, "6H SO"), m => m.StartsWith("2 m: Superate") && m.Contains("(1 QSO)"));
        Assert.Equal(log.Count(q => q.Points == 0), ContestRounds.Split(d, "6H SO", log).Sum(p => OperatingTimeCalc.Compute(p.Limits, p.Qsos, null, null, T("2027-03-07 14:00"), p.Start).QsosAfterLimit));
    }

    // ------------------------------------------------------------------ 3: dopo la mezzanotte

    [Theory]
    [InlineData("IAC", "2", "2027-01-05 22:00", "2027-01-06 00:05", "2027-01-06 09:00")]
    [InlineData("SPAC", "2", "2027-01-05 22:00", "2027-01-06 00:05", "2027-01-06 09:00")]
    [InlineData("RSGBUKAC", "2", "2027-01-05 22:30", "2027-01-06 00:05", "2027-01-06 10:00")]
    [InlineData("VECCHIACCHI", "2", "2027-12-04 22:00", "2027-12-05 00:05", "2027-12-05 09:30")]
    public void Dopo_mezzanotte_la_gara_e_finita_lo_stesso(string id, string band, string end, string late, string late2)
    {
        var e = ContestEnd.For(Def(id), "")!;
        Assert.Equal(T(end), e.EndedBefore(T(end).AddMinutes(30), band));
        Assert.Equal(T(end), e.EndedBefore(T(late), band)); Assert.Equal(T(end), e.EndedBefore(T(late2), band));
        Assert.Null(e.EndedBefore(T(end).AddHours(13), band));                      // più tardi non c'entra più
        Assert.Null(ContestRounds.For(Def(id), Q(late, band)));                     // e non è nella tornata
    }

    [Fact]
    public void Il_giorno_dopo_un_giorno_senza_gara_non_si_sa()
    {
        Assert.Null(ContestEnd.For(Def("IAC"), "")!.EndedBefore(T("2027-01-04 00:05"), "2"));   // notte fra domenica e lunedì
        Assert.Null(ContestPeriod.ForQso(Def("IAC"), "", Array.Empty<Qso>(), Q("2027-01-05 00:05")));
    }

    // ------------------------------------------------------------------ 6: log vecchio senza dati

    [Fact]
    public void Log_senza_dati_le_ore_contate_valgono_appena_si_scrivono()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-rev-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        try
        {
            var path = Path.Combine(dir, "a.yalog");
            var a = new ContestSession(Def("TROFEOARIVHF"), Me.Copy(), null, path);
            foreach (var t in new[] { "2027-05-01 14:10", "2027-05-01 17:00", "2027-05-01 23:30" }) a.Add(Q(t));
            var s = new ContestSession(Def("TROFEOARIVHF"), Me.Copy(), null, path);
            Assert.Null(s.Header); long all = s.Score.Score;
            s.SaveHeader(new ContestHeader { Call = "IC8TST", Locator = "JN70CN", EdiSection = "59" });
            Assert.Equal(0, s.Log[2].Points); Assert.True(s.Score.Score < all);
            Assert.Equal(new ContestSession(Def("TROFEOARIVHF"), Me.Copy(), null, path).Score.Score, s.Score.Score);   // come alla riapertura
            s.SaveHeader(new ContestHeader { Call = "IC8TST", Locator = "JN70CN", EdiSection = "01" }); Assert.Equal(all, s.Score.Score);
            // log senza ancora il file: le ore valgono dal primo QSO
            var n = new ContestSession(Def("TROFEOARIVHF"), Me.Copy(), null, Path.Combine(dir, "b.yalog"));
            n.SaveHeader(new ContestHeader { Call = "IC8TST", Locator = "JN70CN", EdiSection = "59" });
            foreach (var t in new[] { "2027-05-01 14:10", "2027-05-01 17:00", "2027-05-01 23:30" }) n.Add(Q(t));
            Assert.Equal(0, n.Log[2].Points);
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    // ------------------------------------------------------------------ 8: confronto e controllo incrociato

    [Theory]
    [InlineData("IARUR1VHF", "2026-09-06 13:50", "2026-09-06 14:05", "2")]
    [InlineData("CQWWCW", "2026-11-29 23:50", "2026-11-30 00:05", "20")]
    public void Confronto_e_controllo_con_gli_stessi_punti_del_log(string id, string inTime, string late, string band)
    {
        var d = Def(id); string[] ex = id == "CQWWCW" ? new[] { "599", "14" } : new[] { "59", "001", "JN48AA" };
        StationLog L(string call, string other) => new() { Call = call, Me = new StationInfo { Call = call, Locator = "JN70CN" }, Category = "SINGLE-OP ALL HIGH",
            Qsos = { new() { Id = 1, Call = other, Band = band, Mode = Mode.CW, TimeUtc = T(inTime), RcvdExch = ex }, new() { Id = 2, Call = "DL5AAA", Band = band, Mode = Mode.CW, TimeUtc = T(late), RcvdExch = ex } } };
        var cty = Cty;
        long Main(StationLog l) => new ScoringEngine(d, l.Me, cty) { End = ContestEnd.For(d, l.Category) }.Score(l.Qsos).Score;
        var logs = new List<StationLog> { L("IK1AAA", "DL1ABC"), L("DL1ABC", "IK1AAA") }; var want = logs.Select(Main).ToArray();
        Assert.All(want, w => Assert.True(w > 0));
        Assert.Equal(want, LogCompare.Run(d, cty, logs, out _).Select(c => (long)c.Score.Score)); Assert.All(logs, l => Assert.Equal(0, l.Qsos[1].Points));
        CrossCheck.Run(d, cty, logs); Assert.All(logs, l => Assert.Equal(0, l.Qsos[1].Points));
    }

    [Fact]
    public void Motore_di_un_log_con_lo_zero_dopo_la_fine_spento()
    {
        var l = new StationLog { Call = "IK1AAA", Me = Me, Category = "SINGLE-OP ALL HIGH" };
        Assert.NotNull(l.Engine(Def("IARUR1VHF"), null).End); Assert.Null(l.Engine(Def("IARUR1VHF"), null, false).End);
    }

    // ------------------------------------------------------------------ 9: più serate nello stesso log

    [Fact]
    public void Serata_in_corso_anche_se_ne_ha_di_piu_unaltra()
    {
        var d = Def("IAC"); var log = Enumerable.Range(0, 80).Select(i => Q(T("2027-01-05 18:10").AddMinutes(i).ToString("yyyy-MM-dd HH:mm"))).ToList();
        log.AddRange(new[] { Q("2027-02-02 18:05"), Q("2027-02-02 18:20") });
        Assert.True(SetupGuide.ContestRunning(d, "", log, T("2027-02-02 20:30")));      // due ore senza QSO, ma la serata c'è
        Assert.False(SetupGuide.ContestRunning(d, "", log, T("2027-02-02 22:30")));
        Assert.True(SetupGuide.ContestRunning(d, "", log, T("2027-02-02 19:10")));
        Assert.False(SetupGuide.ContestRunning(d, "", new List<Qso>(), T("2027-02-02 20:30")));
    }

    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(ContestRoundsTests.Root(), "data", "cty.dat"));
}
