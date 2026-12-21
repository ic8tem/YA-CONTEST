using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class RateStatsTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);

    static Qso Q(double minutes, string band = "20", Mode mode = Mode.CW, bool run = true, int pts = 3, int newMults = 0, bool dupe = false)
    {
        var q = new Qso { TimeUtc = T0.AddMinutes(minutes), Band = band, Mode = mode, IsRun = run, Points = pts, IsDupe = dupe, Call = "X" + minutes };
        for (int i = 0; i < newMults; i++) q.NewMults.Add("M" + i);
        return q;
    }

    [Fact]
    public void LastN_usa_il_tempo_dal_piu_vecchio_ad_adesso()
    {
        // un QSO al minuto per 30 minuti; adesso = minuto 30
        var log = Enumerable.Range(0, 30).Select(i => Q(i)).ToList();
        var s = RateStats.Compute(log, T0.AddMinutes(30));
        // ultimi 10: dal minuto 20 al 30 → 10 QSO in 10 minuti = 60/h
        Assert.Equal(10, s.Last10Qsos.Qsos);
        Assert.Equal(60, s.Last10Qsos.PerHour, 3);
        // ultimi 100: ce ne sono 30, dal minuto 0 → 30 in 30 minuti
        Assert.Equal(30, s.Last100Qsos.Qsos);
        Assert.Equal(60, s.Last100Qsos.PerHour, 3);
        // ultimi 10 minuti: (20, 30] → minuti 21..29 = 9 QSO → 54/h
        Assert.Equal(9, s.Last10Min.Qsos);
        Assert.Equal(54, s.Last10Min.PerHour, 3);
        Assert.Equal(30, s.Last60Min.Qsos);
        Assert.Equal(30, s.Last60Min.PerHour, 3);
    }

    [Fact]
    public void Un_solo_QSO_rate_zero()
    {
        var s = RateStats.Compute(new[] { Q(0) }, T0.AddMinutes(5));
        Assert.Equal(0, s.Last10Qsos.PerHour);
        Assert.Equal(1, s.Best60Min.Qsos);
    }

    [Fact]
    public void Migliori_finestre_trovano_il_picco()
    {
        // ora 0: 1 QSO ogni 6 minuti (10); ora 1: un pile-up di 50 QSO in 25 minuti (uno ogni 30 s); poi 1 ogni 10 minuti
        var log = new List<Qso>();
        for (int i = 0; i < 10; i++) log.Add(Q(i * 6));
        for (int i = 0; i < 50; i++) log.Add(Q(70 + i * 0.5));
        for (int i = 0; i < 6; i++) log.Add(Q(130 + i * 10));
        var s = RateStats.Compute(log, T0.AddMinutes(200));
        // 10 minuti migliori: 20 QSO (in 9,5 minuti) → 120/h
        Assert.Equal(20, s.Best10Min.Qsos);
        Assert.Equal(120, s.Best10Min.PerHour, 3);
        Assert.Equal(T0.AddMinutes(70), s.Best10Min.ToUtc!.Value.AddMinutes(-9.5));
        // 60 minuti migliori: tutto il pile-up più i QSO vicini (min 18..24.5+ …): almeno i 50
        Assert.True(s.Best60Min.Qsos >= 50);
        Assert.Equal(s.Best60Min.Qsos, s.Best60Min.PerHour, 3);
    }

    [Fact]
    public void I_doppi_non_contano()
    {
        var log = new[] { Q(1), Q(2, dupe: true), Q(3) };
        var s = RateStats.Compute(log, T0.AddMinutes(10));
        Assert.Equal(2, s.TotalQsos);
        Assert.Equal(6, s.TotalPoints);
        Assert.Equal(2, s.Hours[0].Qsos);
    }

    [Fact]
    public void Ore_per_banda_modo_run_e_cumulati()
    {
        var log = new List<Qso>
        {
            Q(5, "20", Mode.CW, run: true, pts: 3, newMults: 2),
            Q(10, "40", Mode.SSB, run: false, pts: 1, newMults: 1),
            Q(20, "20", Mode.FM, run: true),
            // ora 1 vuota, ora 2
            Q(130, "15", Mode.RTTY, run: false, pts: 2),
        };
        var s = RateStats.Compute(log, T0.AddMinutes(140), scoreAt: t => (long)(t - T0).TotalMinutes);
        Assert.Equal(3, s.Hours.Count);
        var h0 = s.Hours[0];
        Assert.Equal(T0, h0.HourUtc);
        Assert.Equal(0, h0.Index);
        Assert.Equal(3, h0.Qsos);
        Assert.Equal(2, h0.ByBand["20"]);
        Assert.Equal(1, h0.ByBand["40"]);
        Assert.Equal(2, h0.ByMode["SSB"]);   // SSB + FM
        Assert.Equal(1, h0.ByMode["CW"]);
        Assert.Equal(2, h0.Run);
        Assert.Equal(1, h0.SearchPounce);
        Assert.Equal(3, h0.Mults);
        Assert.Equal(7, h0.Points);
        Assert.Equal(60, h0.CumScore);        // punteggio alla fine dell'ora
        Assert.Equal(0, s.Hours[1].Qsos);
        Assert.Equal(3, s.Hours[1].CumQsos);
        Assert.Equal(4, s.Hours[2].CumQsos);
        Assert.Equal(9, s.Hours[2].CumPoints);
        Assert.Equal(140, s.Hours[2].CumScore); // l'ora in corso: punteggio di adesso
    }

    [Fact]
    public void Tabelle_per_banda_e_modo()
    {
        var log = new List<Qso>();
        for (int i = 0; i < 6; i++) log.Add(Q(i * 20, "20", Mode.CW, pts: 3, newMults: i % 2));
        for (int i = 0; i < 4; i++) log.Add(Q(i * 20 + 5, "40", Mode.SSB, pts: 1));
        // adesso = minuto 120: nell'ultima ora (60,120] ci sono 20 m a 80 e 100 → 2; 40 m a 65 → 1
        var s = RateStats.Compute(log, T0.AddMinutes(120));
        Assert.Equal(new[] { "40", "20" }, s.ByBand.Select(b => b.Key));   // ordine delle bande per frequenza
        var b20 = s.ByBand.Single(b => b.Key == "20");
        Assert.Equal(6, b20.Qsos); Assert.Equal(18, b20.Points); Assert.Equal(3, b20.Mults);
        Assert.Equal(60, b20.SharePct, 3);
        Assert.Equal(2, b20.LastHour);
        Assert.Equal(1, s.ByBand.Single(b => b.Key == "40").LastHour);
        Assert.Equal(new[] { "CW", "SSB" }, s.ByMode.Select(m => m.Key));
    }

    [Fact]
    public void Proiezione_con_la_durata_del_contest()
    {
        // contest di 24 ore iniziato a T0; dopo 2 ore 200 QSO, 100 nell'ultima ora → a fine gara 200 + 100 × 22
        var log = new List<Qso>();
        for (int i = 0; i < 200; i++) log.Add(Q(i * 0.6 + 0.1));
        var s = RateStats.Compute(log, T0.AddHours(2), startUtc: T0, durationHours: 24, score: 600);
        var p = s.Projection!;
        Assert.Equal(T0.AddHours(24), p.EndUtc);
        Assert.Equal(22, p.HoursLeft!.Value, 3);
        Assert.Equal(100, p.CurrentRate, 3);
        Assert.Equal(2400, p.QsosAtEnd);
        Assert.Equal(7200, p.ScoreAtEnd);        // 3 punti/QSO a moltiplicatori fermi
        Assert.Equal(100, p.AverageRate, 3);
        Assert.Equal(2400, p.QsosAtEndAverage);
    }

    [Fact]
    public void Proiezione_senza_durata_e_a_contest_finito()
    {
        var log = new[] { Q(0), Q(30) };
        var s = RateStats.Compute(log, T0.AddHours(1));
        Assert.Null(s.Projection!.HoursLeft);
        Assert.Null(s.Projection.QsosAtEnd);
        var fin = RateStats.Compute(log, T0.AddHours(30), startUtc: T0, durationHours: 24);
        Assert.Equal(0, fin.Projection!.HoursLeft);
        Assert.Equal(2, fin.Projection.QsosAtEnd);
        Assert.Equal(24, fin.Projection.ElapsedHours, 3);   // il tempo si ferma alla fine del contest
    }

    [Fact]
    public void Obiettivo_in_QSO_e_in_punti()
    {
        var q = RateStats.Target(false, 1000, 400, 1200, 10);
        Assert.Equal(600, q.Missing);
        Assert.Equal(60, q.NeededRate!.Value, 3);
        Assert.False(q.Reached);
        // punteggio: 3 punti/QSO, mancano 3000 punti → 1000 QSO in 10 ore
        var p = RateStats.Target(true, 4200, 400, 1200, 10);
        Assert.Equal(3000, p.Missing);
        Assert.Equal(1000, p.NeededQsos);
        Assert.Equal(100, p.NeededRate!.Value, 3);
        var done = RateStats.Target(false, 300, 400, 1200, 10);
        Assert.True(done.Reached); Assert.Equal(0, done.NeededRate);
        Assert.Null(RateStats.Target(false, 1000, 400, 1200, null).NeededRate);
    }

    [Fact]
    public void Cumulato_per_ora_trascorsa_per_il_confronto()
    {
        // log dell'anno prima: inizio alle 00 UTC di un altro giorno, 10 QSO nella prima ora e 5 nella terza
        var prevT0 = new DateTime(2025, 11, 29, 0, 0, 0, DateTimeKind.Utc);
        var prev = Enumerable.Range(0, 10).Select(i => new Qso { TimeUtc = prevT0.AddMinutes(i * 5), Points = 2 })
            .Concat(Enumerable.Range(0, 5).Select(i => new Qso { TimeUtc = prevT0.AddMinutes(125 + i), Points = 1 })).ToList();
        var c = RateStats.CumulativeByElapsedHour(prev);
        Assert.Equal(3, c.Count);
        Assert.Equal((0, 10, 20L), c[0]);
        Assert.Equal((1, 10, 20L), c[1]);
        Assert.Equal((2, 15, 25L), c[2]);
        // con la durata del contest la curva arriva fino alla fine
        Assert.Equal(48, RateStats.CumulativeByElapsedHour(prev, null, 48).Count);
    }
}
