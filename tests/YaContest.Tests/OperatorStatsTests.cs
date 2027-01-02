// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>Tabella per operatore (OperatorStats): i totali tornano col punteggio, le ore con OperatingTimeCalc.</summary>
public class OperatorStatsTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
    static ScoringEngine Ww() => new(Def("CQWWCW"), new StationInfo { Call = "IK8ABC", Locator = "JN70CN" }, Cty);

    // CQ WW CW 2026: sabato 28 novembre
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    const string Multi = "MULTI-OP ALL HIGH CW";
    static long _id;

    static Qso Q(double min, string op, string call = "DL1ABC", string band = "20", string zone = "14", int radio = 1) => new()
    { Id = ++_id, TimeUtc = T0.AddMinutes(min), Operator = op, Call = call, Band = band, Mode = Mode.CW, RcvdExch = new[] { "599", zone }, Radio = radio };

    static OperatorRow Of(OperatorStats s, string op) => s.Rows.Single(r => r.Operator == op);

    /// <summary>Tre operatori e qualche QSO senza, con doppi e un X-QSO.</summary>
    static List<Qso> Big(int n)
    {
        var calls = new[] { ("DL", "14"), ("K", "05"), ("JA", "25"), ("F", "14"), ("PY", "11"), ("I", "15"), ("OH", "15"), ("ZS", "38") };
        var bands = new[] { "160", "80", "40", "20", "15", "10" };
        var ops = new[] { "IK8AAA", "ik8bbb ", "IK8CCC", "" };
        var l = new List<Qso>();
        for (int i = 0; i < n; i++)
        {
            var (p, z) = calls[i % calls.Length];
            l.Add(Q(i * 0.5, ops[i / 40 % ops.Length], $"{p}{i % 10}{(char)('A' + i / 10 % 26)}{(char)('A' + i / 260 % 26)}X", bands[i / 7 % bands.Length], z));
        }
        l.Add(Q(n * 0.5, "IK8AAA", l[0].Call, l[0].Band, "14"));
        var x = Q(n * 0.5 + 1, "IK8CCC", "W1AW", "20", "05"); x.XQso = true; l.Add(x);
        return l;
    }

    static void TornaCol(ScoreResult r, OperatorStats s)
    {
        foreach (var t in new[] { (s.Total.Qsos, s.Total.Points, s.Total.Mults), (s.Rows.Sum(x => x.Qsos), s.Rows.Sum(x => x.Points), s.Rows.Sum(x => x.Mults)) })
        {
            Assert.Equal(r.Qsos, t.Item1);
            Assert.Equal(r.Points, t.Item2);
            Assert.Equal(r.MultsById.Values.Sum(), t.Item3);
        }
    }

    [Fact]
    public void I_totali_sono_quelli_del_contest_anche_dopo_una_correzione()
    {
        var e = Ww(); var log = Big(600);
        var r = e.Score(log);
        Assert.True(r.Dupes > 0);
        var s = OperatorStats.Of(e, log, Multi);
        TornaCol(r, s);
        Assert.Equal(4, s.Rows.Count);
        Assert.Equal("", s.Rows[^1].Operator);              // senza operatore: in fondo
        Assert.Equal("non indicato", s.Rows[^1].Name);
        Assert.Empty(s.Notes(r, false));                    // nel CQ WW i moltiplicatori valgono uno

        log[3].Operator = "IK8CCC"; log.RemoveRange(10, 25); log.RemoveAt(0);
        TornaCol(e.Score(log), OperatorStats.Of(e, log, Multi));
    }

    [Fact]
    public void Il_moltiplicatore_e_di_chi_lo_ha_fatto_per_primo_in_ordine_di_tempo()
    {
        var e = Ww();
        // il QSO di IK8BBB arriva dopo dalla rete, ma è di prima
        var log = new List<Qso> { Q(10, "IK8AAA", "DL1ABC"), Q(5, "IK8BBB", "DL2XYZ") };
        e.Score(log);
        var s = OperatorStats.Of(e, log, Multi);
        Assert.Equal(0, Of(s, "IK8AAA").Mults);
        Assert.Equal(2, Of(s, "IK8BBB").Mults);              // zona e paese
        // tolto quello, il moltiplicatore passa all'altro
        log.RemoveAt(1); e.Score(log);
        s = OperatorStats.Of(e, log, Multi);
        Assert.Equal(2, s.Total.Mults);
        Assert.False(s.Any);                                 // un operatore solo: niente tabella
        Assert.Equal("", s.Text());
    }

    [Fact]
    public void Doppi_e_X_QSO_non_contano_ma_sono_attivita()
    {
        var e = Ww();
        var log = new List<Qso> { Q(0, "IK8AAA"), Q(4, "IK8BBB"), Q(9, "IK8BBB", "K1AR", zone: "05") };
        e.Score(log);
        var b = Of(OperatorStats.Of(e, log, Multi), "IK8BBB");
        Assert.Equal(1, b.Qsos);                             // DL1ABC era già nel log
        Assert.Equal(3, b.Points);
        Assert.Equal(1, b.Best60Min.Qsos);
        Assert.Equal(6, b.OnMinutes);                        // dal minuto 4 al 9
    }

    [Fact]
    public void Due_operatori_insieme_contano_ognuno_le_sue_ore_e_la_stazione_una_volta()
    {
        var log = new List<Qso>();
        for (int i = 0; i < 60; i++) { log.Add(Q(i, "IK8AAA", "DL" + i, "20")); log.Add(Q(i, "IK8BBB", "F" + i, "40", radio: 2)); }
        for (int i = 0; i < 20; i++) log.Add(Q(120 + i, "IK8AAA", "G" + i));   // ripresa dopo un'ora
        var s = OperatorStats.Compute(log, 30);
        Assert.Equal(80, Of(s, "IK8AAA").OnMinutes);
        Assert.Equal(60, Of(s, "IK8BBB").OnMinutes);
        Assert.Equal(80, s.Total.OnMinutes);
        Assert.Equal(60, Of(s, "IK8AAA").Best60Min.PerHour, 3);
        Assert.Equal(60, Of(s, "IK8AAA").Best10Min.PerHour, 3);
        Assert.Equal(120, s.Total.Best60Min.PerHour, 3);     // il totale è il rate della stazione
        Assert.Equal(new[] { "IK8AAA", "IK8BBB" }, s.Rows.Select(r => r.Operator));
    }

    [Theory]
    [InlineData("CQWWCW", Multi)]
    [InlineData("CQWPXCW", Multi)]
    public void Le_ore_sono_quelle_di_OperatingTimeCalc(string id, string category)
    {
        var lim = TimeLimits.For(Def(id), category);
        var rnd = new Random(7);
        for (int k = 0; k < 20; k++)
        {
            var log = new List<Qso>(); double m = rnd.Next(0, 200);
            while (m < 2800) { log.Add(Q(m, "IK8AAA")); m += rnd.Next(12) == 0 ? rnd.Next(20, 90) : rnd.NextDouble() * 5; }
            var rep = OperatingTimeCalc.Compute(lim, log, null, null, T0.AddDays(30), T0);
            Assert.Equal(rep.OnMinutes, OperatingTimeCalc.ActiveMinutes(log.Select(q => q.TimeUtc), OperatingTimeCalc.MinOff(lim), (T0, T0.AddHours(48))));
        }
    }

    [Fact]
    public void Pausa_al_minuto_e_ore_dal_primo_QSO()
    {
        int On(int gap, int off) => OperatingTimeCalc.ActiveMinutes(new[] { T0.AddSeconds(50), T0.AddMinutes(gap).AddSeconds(5) }, off);
        Assert.Equal(61, On(60, 60));                        // 59 minuti liberi: non è una pausa
        Assert.Equal(2, On(61, 60));
        Assert.Equal(1, On(0, 60));
        Assert.Equal(0, OperatingTimeCalc.ActiveMinutes(Array.Empty<DateTime>(), 30));
        Assert.Equal(60, OperatingTimeCalc.MinOff(new TimeLimits { MinOffMinutes = 60 }));
        Assert.Equal(59, OperatingTimeCalc.MinOff(new TimeLimits { MinOffMinutes = 60, CountFirst = true }));
    }

    [Fact]
    public void I_QSO_di_prova_della_sera_prima_non_sono_ore()
    {
        var e = Ww();
        var log = new List<Qso> { Q(-300, "IK8AAA", "I2XYZ", zone: "15"), Q(-290, "IK8AAA", "I3XYZ", zone: "15") };
        for (int i = 0; i < 10; i++) { log.Add(Q(i, "IK8AAA", $"DL{i}ABC")); log.Add(Q(i, "IK8BBB", $"F{i}ABC", "40")); }
        var r = e.Score(log);
        var s = OperatorStats.Of(e, log, Multi);
        Assert.Equal(10, Of(s, "IK8AAA").OnMinutes);
        TornaCol(r, s);                                      // i QSO invece restano tutti nel conto, come nel punteggio
    }

    [Fact]
    public void Ognuno_col_suo_nominativo_divide_per_titolare_del_QSO()
    {
        var e = new ScoringEngine(Def("IAC"), new StationInfo { Call = "IC8AAA", Locator = "JN70CN" }, Cty)
        { Group = new OperatorGroup("IC8AAA", "JN70CN", new[] { ("IC8BBB", "", (IEnumerable<string>)new[] { "IC8BB" }) }) };
        var log = new List<Qso> { Q(0, ""), Q(1, "IC8BBB"), Q(2, "IC8BB", "F1ABC") };
        var s = OperatorStats.Of(e, log, "");
        Assert.Equal(2, Of(s, "IC8BBB").Qsos);               // anche col nominativo di prima della correzione
        Assert.Equal(1, Of(s, "IC8AAA").Qsos);               // senza operatore è del titolare
        Assert.Contains("il totale è solo la somma", Assert.Single(s.Notes(new ScoreResult { Mults = 99 }, true)));
    }

    [Fact]
    public void Le_note_dicono_perche_il_totale_e_diverso()
    {
        var q = Q(0, "IK8AAA"); q.NewMults.Add("Paese DL");
        var s = OperatorStats.Compute(new[] { q, Q(1, "?") }, 30);
        Assert.Equal("", s.Rows[^1].Operator);               // «?»: arrivato dalla rete senza dire chi
        Assert.Empty(s.Notes(new ScoreResult { Mults = 1 }, false));
        var n = s.Notes(new ScoreResult { Mults = 4, Qtcs = 10 }, false);
        Assert.Equal(2, n.Count);
        Assert.Contains("valgono 4,", n[0]);
        Assert.Contains("QTC", n[1]);
        Assert.Contains("almeno 30 minuti", s.HoursNote);
    }

    [Fact]
    public void Testo_del_riepilogo()
    {
        var s = OperatorStats.Compute(new[] { Q(0, "IK8AAA/QRP"), Q(1, "IK8AAA/QRP", "F1ABC"), Q(2, "") }, 30);
        var l = s.Text().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(x => x.TrimEnd('\r')).ToList();
        Assert.Equal(4, l.Count);
        Assert.Single(l.Select(x => x.Length).Distinct());   // colonne allineate
        Assert.StartsWith("Operatore ", l[0]);
        Assert.StartsWith("IK8AAA/QRP ", l[1]);
        Assert.StartsWith("non indicato ", l[2]);
        Assert.StartsWith("Totale ", l[3]);
        Assert.Contains("0:03", l[3]);
    }

    [Fact]
    public void Log_vuoto_e_log_grande()
    {
        Assert.False(OperatorStats.Of(Ww(), new List<Qso>(), Multi).Any);
        var e = Ww(); var log = Big(5000); var r = e.Score(log);
        OperatorStats.Of(e, log, Multi);
        var t = System.Diagnostics.Stopwatch.StartNew();
        var s = OperatorStats.Of(e, log, Multi);
        Assert.True(t.ElapsedMilliseconds < 1000, $"{t.ElapsedMilliseconds} ms");
        TornaCol(r, s);
    }
}
