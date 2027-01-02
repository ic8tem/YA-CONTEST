// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Tests;

/// <summary>Contest a tornate (ogni banda o stagione col suo orario), scadenze con l'ora del regolamento, 6 ore di seguito.</summary>
public class ContestRoundsTests
{
    internal static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    internal static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
    static DateTime U(int y, int m, int d, int h, int min = 0) => new(y, m, d, h, min, 0, DateTimeKind.Utc);
    static long _id;
    static Qso Q(DateTime t, string band, Mode m = Mode.SSB) => new() { Id = ++_id, TimeUtc = t, Band = band, Mode = m, Call = "IK" + _id % 10 + "ABC" };

    [Theory]
    [InlineData("2", 1, 3, 9, 14)]
    [InlineData("70cm", 2, 6, 9, 14)]
    [InlineData("23cm", 2, 7, 9, 15)]
    [InlineData("6mm", 2, 7, 9, 15)]
    public void Romagna_OrarioDiOgniBanda(string band, int month, int day, int from, int to)
    {
        var def = Def("ROMAGNAVHF");
        var q = Q(U(2027, month, day, from, 30), band);
        Assert.Equal((U(2027, month, day, from), U(2027, month, day, to)), ContestPeriod.Find(def, "", new[] { q }));
        // alle 14:04 la gara è finita, ma il periodo è sempre quello: chi dà 0 ai QSO dopo la fine lo sa
        var late = Q(U(2027, month, day, to, 4), band);
        Assert.Equal((U(2027, month, day, from), U(2027, month, day, to)), ContestPeriod.ForQso(def, "", new[] { q, late }, late));
        Assert.Null(ContestRounds.For(def, late));
        Assert.Null(ContestPeriod.ForQso(def, "", new[] { q }, Q(U(2027, month, day, from).AddDays(3), band)));   // altro giorno: non si sa
    }

    [Fact] public void Romagna_InCorso_E_Scadenza()
    {
        var def = Def("ROMAGNAVHF"); var none = Array.Empty<Qso>();
        Assert.True(ContestPeriod.Running(def, "", none, U(2027, 1, 3, 13, 59), TimeSpan.Zero));
        Assert.NotEqual(true, ContestPeriod.Running(def, "", none, U(2027, 1, 3, 14, 0), TimeSpan.Zero));
        Assert.Equal(U(2027, 1, 3, 9), ContestRounds.Now(def, U(2027, 1, 3, 10))!.Start);
        // log con le due tornate: il 20 gennaio la scadenza è quella di gennaio, a marzo quella di febbraio
        var log = new[] { Q(U(2027, 1, 3, 10), "2"), Q(U(2027, 2, 6, 10), "70cm") };
        Assert.Equal(U(2027, 1, 3, 14), ContestPeriod.LastEnded(def, "", log, U(2027, 1, 20, 0))!.Value.End);
        Assert.Equal(U(2027, 2, 6, 14), ContestPeriod.LastEnded(def, "", log, U(2027, 3, 1, 0))!.Value.End);
        Assert.Null(ContestPeriod.LastEnded(def, "", log, U(2027, 1, 3, 12)));
    }

    [Fact] public void Orari_CheCambianoColMese()
    {
        Assert.Equal(U(2027, 1, 5, 18), ContestPeriod.Find(Def("IAC"), "2IT", new[] { Q(U(2027, 1, 5, 19), "2") })!.Value.Start);
        Assert.Equal(U(2027, 4, 6, 17), ContestPeriod.Find(Def("IAC"), "2IT", new[] { Q(U(2027, 4, 6, 19), "2") })!.Value.Start);
        var sez = Def("SEZVUSHF");
        Assert.Equal((U(2027, 3, 21, 9), U(2027, 3, 21, 15)), ContestPeriod.Find(sez, "1A", new[] { Q(U(2027, 3, 21, 9, 1), "2") }));
        Assert.Equal((U(2027, 4, 11, 8), U(2027, 4, 11, 12)), ContestPeriod.Find(sez, "2A", new[] { Q(U(2027, 4, 11, 9, 1), "70cm") }));
        Assert.Equal(U(2027, 8, 8, 6), ContestPeriod.Find(Def("ALPEADRIA"), "VHF-A", new[] { Q(U(2027, 8, 8, 9), "2") })!.Value.Start);
        Assert.Equal(U(2027, 6, 20, 7), ContestPeriod.Find(Def("ALPEADRIA"), "UHF-A", new[] { Q(U(2027, 6, 20, 9), "70cm") })!.Value.Start);
        // del Veneto si sanno solo le date 2026 e 2027 (con orari diversi a 432): nel 2028 l'orario resta ignoto
        Assert.Equal((U(2026, 5, 9, 11), U(2026, 5, 9, 16)), ContestPeriod.Find(Def("VENETOVU"), "", new[] { Q(U(2026, 5, 9, 12), "70cm") }));
        Assert.Equal((U(2027, 5, 8, 12), U(2027, 5, 8, 16)), ContestPeriod.Find(Def("VENETOVU"), "", new[] { Q(U(2027, 5, 8, 12), "70cm") }));
        Assert.Null(ContestPeriod.Find(Def("VENETOVU"), "", new[] { Q(U(2028, 5, 7, 8), "2") }));
    }

    [Fact] public void TrofeoAri_NomeDellaGara()
    {
        var def = Def("TROFEOARIVHF");
        Assert.Equal("Contest Lario", ContestRounds.LastStarted(def, "2", U(2027, 5, 2, 9))!.Round.Name);
        Assert.Equal("Contest Canavese", ContestRounds.LastStarted(def, "23cm", U(2027, 6, 5, 15))!.Round.Name);
        Assert.Equal("", ContestRounds.LastStarted(def, "2", U(2027, 6, 5, 15))!.Round.Name);   // il Canavese è da 1,3 GHz in su
        Assert.Equal("Marconi Memorial 144 MHz CW", ContestRounds.LastStarted(def, "2", U(2027, 11, 7, 13, 59))!.Round.Name);
    }

    /// <summary>Una chiave scritta due volte nello stesso oggetto (succede unendo due rami) fa sparire la prima senza errori.</summary>
    [Fact] public void Definizioni_SenzaChiaviRipetute()
    {
        static void Look(System.Text.Json.JsonElement e, string at)
        {
            if (e.ValueKind == System.Text.Json.JsonValueKind.Array) foreach (var x in e.EnumerateArray()) Look(x, at);
            if (e.ValueKind != System.Text.Json.JsonValueKind.Object) return;
            var p = e.EnumerateObject().ToList();
            Assert.True(p.Select(x => x.Name).Distinct().Count() == p.Count, at + ": " + string.Join(", ", p.GroupBy(x => x.Name).Where(g => g.Count() > 1).Select(g => g.Key)));
            foreach (var x in p) Look(x.Value, at);
        }
        foreach (var f in Directory.GetFiles(Path.Combine(Root(), "data", "contests"), "*.json"))
            using (var d = System.Text.Json.JsonDocument.Parse(File.ReadAllText(f))) Look(d.RootElement, Path.GetFileName(f));
    }

    /// <summary>Le tornate di tutte le definizioni si leggono e hanno bande del contest, ore e durate sensate.</summary>
    [Fact] public void Tornate_Coerenti()
    {
        int n = 0;
        foreach (var f in Directory.GetFiles(Path.Combine(Root(), "data", "contests"), "*.json"))
        {
            var d = ContestDefinition.FromJson(File.ReadAllText(f));
            foreach (var r in ContestRounds.Of(d))
            {
                n++;
                Assert.InRange(r.DurationHours, 0.5, 48); Assert.InRange(TimeSpan.Parse(r.StartTimeUtc).TotalHours, 0, 23.99);
                Assert.All(r.Bands, b => Assert.Contains(b, d.Bands));
                Assert.All(r.Dates, x => Assert.True(DateOnly.TryParseExact(x, "yyyy-MM-dd", out _), x));
                Assert.All(r.Months, m => Assert.InRange(m, 1, 12));
                if (r.Weekday != null) Assert.True(Enum.TryParse<DayOfWeek>(r.Weekday, out _), r.Weekday);
            }
            foreach (var c in d.Rules?.Categories ?? new())
            {
                Assert.All(c.Bands, b => Assert.Contains(b, d.Bands));
                Assert.All(c.EdiSections.Keys, b => Assert.Contains(b, d.Bands));
            }
        }
        Assert.True(n > 20, n.ToString());
    }

    [Theory]
    [InlineData("IARUR1VHF", 2027, 9, 5, 14, 2027, 9, 8, 23, 59)]     // mercoledì 23:59 UTC, non le 13:59
    [InlineData("ZRSSEPT", 2027, 9, 5, 14, 2027, 9, 8, 23, 59)]
    [InlineData("RSGBUKAC", 2027, 1, 5, 22, 2027, 1, 12, 23, 59)]
    [InlineData("TROFEOARIVHF", 2027, 3, 7, 14, 2027, 3, 10, 21, 59)]  // 23:59 ora italiana, la più prudente (estiva)
    [InlineData("IAC", 2027, 1, 5, 22, 2027, 1, 8, 21, 59)]           // «tre giorni»: esatti
    [InlineData("OKOMDXSSB", 2027, 4, 11, 12, 2027, 4, 18, 23, 59)]   // «APRIL 19, 2026, 2359 UTC», non le 11:59
    [InlineData("PORTUGALDAY", 2027, 6, 13, 12, 2027, 6, 30, 22, 59)] // 30 giugno, 23:59 portoghesi
    [InlineData("EUHFC", 2027, 8, 8, 0, 2027, 8, 9, 23, 59)]          // «Monday 23.59 UTC»
    public void Scadenza_AllOraDelRegolamento(string id, int y, int m, int d, int h, int y2, int m2, int d2, int h2, int min2) =>
        Assert.Equal(U(y2, m2, d2, h2, min2), ContestPeriod.Deadline(Def(id), U(y, m, d, h)));

    /// <summary>Calendario e scadenze 2027 di contest.ari.it: inizio, fine e, dove non è la scadenza del regolamento, ultimo giorno del robot.</summary>
    [Theory]
    [InlineData("TROFEOARIVHF", "2", "03-06 14", 24, null)] [InlineData("TROFEOARIVHF", "2", "05-01 14", 24, null)] [InlineData("TROFEOARIVHF", "23cm", "06-05 14", 24, null)]
    [InlineData("TROFEOARIVHF", "2", "07-03 14", 24, null)] [InlineData("TROFEOARIVHF", "2", "09-04 14", 24, null)] [InlineData("TROFEOARIVHF", "70cm", "10-02 14", 24, null)] [InlineData("MARCONIVHF", "2", "11-06 14", 24, null)]
    [InlineData("TROFEOARI50", "6", "01-02 08", 6, null)] [InlineData("TROFEOARI50", "6", "05-30 08", 6, null)] [InlineData("TROFEOARI50", "6", "07-11 08", 6, null)] [InlineData("TROFEOARI50", "6", "10-17 08", 6, null)]
    [InlineData("ROMAGNAVHF", "2", "01-03 09", 5, "01-13")] [InlineData("PILEUPVHF", "2", "01-17 10", 1, "01-27")] [InlineData("PILEUPUHF", "70cm", "01-17 11", 1, "01-27")] [InlineData("LOMBARDIA", "2", "02-21 09", 5, "03-03")]
    [InlineData("SEZVUSHF", "2", "03-21 09", 6, "03-31")] [InlineData("SEZVUSHF", "70cm", "04-11 08", 4, "04-21")] [InlineData("VENETOVU", "70cm", "05-08 12", 4, "05-18")] [InlineData("VENETOVU", "2", "05-09 07", 4, "05-19")]
    [InlineData("MQC144", "2", "06-13 08", 6, "06-23")] [InlineData("ALPEADRIA", "70cm", "06-20 07", 8, "06-30")] [InlineData("APULIAQRP", "2", "07-18 07", 6, null)] [InlineData("CIOCIARIAFD", "2", "07-25 07", 5, null)]
    [InlineData("ALPEADRIA", "2", "08-08 06", 8, "08-18")] [InlineData("VECCHIACCHI", "2", "12-04 14", 8, "12-14")] [InlineData("VECCHIACCHI", "3cm", "12-05 08", 4, "12-15")]
    public void CalendarioAri2027(string id, string band, string start, double hours, string? robot)
    {
        var s = DateTime.SpecifyKind(DateTime.ParseExact("2027-" + start, "yyyy-MM-dd HH", null), DateTimeKind.Utc); var def = Def(id);
        var p = ContestPeriod.ForQso(def, "", Array.Empty<Qso>(), Q(s.AddMinutes(10), band));
        Assert.Equal((s, s.AddHours(hours)), p);
        Assert.Equal(robot, ContestPeriod.RobotDeadline(def, s)?.ToString("MM-dd"));
        // la scadenza mostrata non è mai dopo quella del robot
        if (robot != null) Assert.True(ContestPeriod.Deadline(def, p!.Value.End) < DateTime.ParseExact("2027-" + robot, "yyyy-MM-dd", null).AddDays(1));
    }

    [Fact] public void Marconi59_SeiOreDiSeguito()
    {
        var def = Def("MARCONIVHF"); var lim = TimeLimits.For(def, "59");
        Assert.True(lim.Consecutive);
        // un QSO alle 14:00, tre ore di pausa, poi dalle 17: alle 20 le ore sono finite, la pausa non si scala
        var log = new[] { Q(U(2027, 11, 6, 14), "2", Mode.CW), Q(U(2027, 11, 6, 17), "2", Mode.CW), Q(U(2027, 11, 6, 20, 30), "2", Mode.CW) };
        var rep = OperatingTimeCalc.Compute(lim, log, null, null, U(2027, 11, 6, 20, 30), U(2027, 11, 6, 14));
        Assert.Equal(1, rep.QsosAfterLimit);
        Assert.False(TimeLimits.For(Def("IARUR1VHF"), "6H").Consecutive);
    }

    [Fact] public void OreDiCategoria_LungheQuantoLaTornata_NonSonoUnLimite()
    {
        var def = Def("ROMAGNAVHF");
        Assert.False(TimeLimits.For(def, "144F", ContestRounds.LastStarted(def, "2", U(2027, 1, 3, 10))!.Round).HasHourLimit);
        Assert.False(TimeLimits.For(def, "1296F", ContestRounds.LastStarted(def, "23cm", U(2027, 2, 7, 10))!.Round).HasHourLimit);
    }

    [Theory] [InlineData(100, "QRO", 1)] [InlineData(5, "QRP", 2)] public void Mqc_RaddoppioQrp(double watt, string sent, int factor)
    {
        var e = new ScoringEngine(Def("MQC144"), new StationInfo { Call = "IC8TST", Locator = "JN70CN", PowerW = watt }, null);
        Assert.EndsWith(sent, e.SentExchange(1, Mode.SSB));
        Qso M(string cls) => new() { Id = ++_id, TimeUtc = U(2027, 6, 1, 8), Band = "2", Mode = Mode.SSB, Call = "IK1AB" + cls[2], RcvdRst = "59", RcvdExch = new[] { "59", "001", "JN61HU", cls } };
        var l = new[] { M("QRO"), M("QRP") }; e.Score(l);
        int km = ScoringEngine.AriKm("JN70CN", "JN61HU");
        Assert.Equal(new[] { km * factor, km * 2 }, l.Select(q => q.Points));
    }

    [Fact] public void Iaru_BandeMillimetriche_E_Fm()
    {
        var e = new ScoringEngine(Def("IARUR1VHF"), new StationInfo { Call = "IC8TST", Locator = "JN70CN" }, null);
        Assert.Contains("6mm", e.Def.Bands); Assert.Contains("1.2mm", e.Def.Bands);
        Qso F(string band, Mode m) => new() { Call = "IK8ABC", Band = band, Mode = m, RcvdExch = new[] { "59", "001", "JN70GR" } };
        Assert.NotNull(e.ForbiddenReason(F("6", Mode.FM))); Assert.NotNull(e.ForbiddenReason(F("4", Mode.FM)));
        Assert.Null(e.ForbiddenReason(F("2", Mode.FM))); Assert.Null(e.ForbiddenReason(F("3cm", Mode.FM))); Assert.Null(e.ForbiddenReason(F("6", Mode.CW)));
    }

    [Fact] public void LocatoreDi8Caratteri_StessiKmDi6()
    {
        foreach (var id in new[] { "ROMAGNAVHF", "IARUR1VHF" })
        {
            int P(string my, string his)
            {
                var e = new ScoringEngine(Def(id), new StationInfo { Call = "IC8TST", Locator = my }, null);
                var q = new Qso { Id = 1, TimeUtc = U(2027, 1, 3, 10), Band = "2", Mode = Mode.SSB, Call = "IK1ABC", RcvdRst = "59", RcvdExch = new[] { "59", "001", his } };
                e.Score(new[] { q });
                Assert.DoesNotContain("JN70CN00", e.SentExchange(1, Mode.SSB));
                return q.Points;
            }
            Assert.Equal(P("JN70CN", "JN61HU"), P("JN70CN00", "JN61HU99"));
        }
    }
}
