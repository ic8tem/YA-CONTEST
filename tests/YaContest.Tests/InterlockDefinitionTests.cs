// YA-CONTEST — GPL-3.0-or-later
// Regole di trasmissione multi-operatore ricavate dalle definizioni in data/contests.
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class InterlockDefinitionTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static InterlockRules R(string id, string cat) => InterlockDefinition.For(Def(id), cat);
    const string MS = "MULTI-OP ASSISTED ALL HIGH CW ONE FIXED", M2 = "MULTI-OP ASSISTED ALL HIGH CW TWO FIXED", MM = "MULTI-OP ASSISTED ALL HIGH CW UNLIMITED FIXED";
    static readonly DateTime T0 = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);

    /// <summary>minuti = tempo minimo, cambi = per ora d'orologio, segnali insieme (0 = senza limite), mult ammessa.</summary>
    [Theory]
    [InlineData("CQWWCW", MS, 10, 0, 2, true)]
    [InlineData("CQWWSSB", MS, 10, 0, 2, true)]
    [InlineData("CQWWRTTY", MS, 0, 8, 2, true)]
    [InlineData("CQWPXCW", MS, 0, 10, 1, false)]
    [InlineData("CQWPXRTTY", MS, 0, 10, 1, false)]
    [InlineData("ARRLDXCW", MS, 0, 10, 1, false)]
    [InlineData("ARRLRTTY", MS, 0, 10, 1, false)]
    [InlineData("ARRLDIGI", "MULTI-OP ALL LOW DIGI ONE", 0, 10, 1, false)]
    [InlineData("IARUHF", MS, 10, 0, 1, false)]
    [InlineData("WAECW", MS, 10, 0, 0, true)]
    [InlineData("AADXCW", MS, 10, 0, 2, true)]
    [InlineData("RDXC", MS, 10, 0, 2, true)]
    [InlineData("EUDX", MS, 10, 0, 1, true)]
    [InlineData("CQBBI", MS, 10, 0, 1, false)]
    [InlineData("WWDIGI", MS, 0, 8, 1, false)]
    [InlineData("SPDX", MS, 0, 0, 1, false)]
    [InlineData("IOTA", MS, 0, 0, 2, true)]
    [InlineData("OKDXRTTY", MS, 5, 0, 1, false)]
    [InlineData("ARRL10", MS, 0, 0, 1, false)]
    public void MultiSingle(string id, string cat, int minutes, int changes, int signals, bool mult)
    {
        var r = R(id, cat);
        Assert.Equal(InterlockCategory.MultiSingle, r.Category);
        Assert.Equal((minutes, changes, signals, mult), ((int)r.MinTimeOnBand.TotalMinutes, r.MaxBandChangesPerClockHour, r.MaxSignals, r.MultStationAllowed));
        Assert.Contains(id, r.Source);
    }

    [Theory]
    [InlineData("CQWWCW", 8, 0)]
    [InlineData("CQWPXSSB", 8, 0)]
    [InlineData("ARRLDXCW", 6, 0)]
    [InlineData("ARRLDXSSB", 6, 0)]
    [InlineData("ARRLRTTY", 6, 0)]
    [InlineData("NAQPCW", 0, 10)]
    [InlineData("IARUHF", 0, 0)]
    public void MultiTwo(string id, int changes, int minutes)
    {
        var r = R(id, M2);
        Assert.Equal((InterlockCategory.MultiTwo, 2, changes, minutes), (r.Category, r.MaxSignals, r.MaxBandChangesPerClockHour, (int)r.MinTimeOnBand.TotalMinutes));
    }

    [Fact]
    public void SingleOp_OneSignal_WithoutTheTenMinutes_UnlessTheDefinitionHasThem()
    {
        foreach (var id in new[] { "CQWWCW", "CQWPXCW", "ARRLDXCW", "WAECW", "IARUHF", "SPDX", "IARUR1VHF" })
        {
            var r = R(id, "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE FIXED");
            Assert.Equal((InterlockCategory.MultiSingle, 1, TimeSpan.Zero, 0, false), (r.Category, r.MaxSignals, r.MinTimeOnBand, r.MaxBandChangesPerClockHour, r.MultStationAllowed));
            // due PC: uno alla volta, ma liberi di cambiare banda
            var log = new List<TxLogEntry> { new(T0, "20", 1, false) };
            Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("PC2", "40"), log, Array.Empty<TxLease>(), T0.AddMinutes(1)).Allowed);
            Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("PC2", "40"), log, new[] { new TxLease("PC1", "20", 1, TxRole.Run, T0, T0.AddMinutes(5)) }, T0.AddMinutes(1)).Allowed);
        }
        Assert.Equal(10, R("IGRYRTTY", "SINGLE-OP ALL HIGH RTTY ONE").MinTimeOnBand.TotalMinutes);
        Assert.Equal(10, R("EUHFC", "SINGLE-OP ALL HIGH CW ONE").MaxBandChangesPerClockHour);
    }

    [Fact]
    public void MultiMulti_AndCategoriesWithoutTransmitters_OneSignalPerBand()
    {
        foreach (var (id, cat) in new[] { ("CQWWCW", MM), ("ARRLDXCW", MM), ("IARUR1VHF", "MULTI-OP ALL HIGH MIXED ONE"), ("EARTTY", "MULTI-OP ALL HIGH RTTY ONE") })
        {
            var r = R(id, cat);
            Assert.Equal((InterlockCategory.Unlimited, true), (r.Category, r.OneSignalPerBand));
        }
        // definizione senza categorie (contest aggiunto dall'utente): valgono i trasmettitori scelti, nessun tempo inventato
        var own = InterlockDefinition.For(new ContestDefinition { Id = "MIO", Name = "Mio" }, MS);
        Assert.Equal((1, TimeSpan.Zero), (own.MaxSignals, own.MinTimeOnBand));
        Assert.Equal(InterlockCategory.MultiTwo, InterlockDefinition.For(new ContestDefinition { Id = "MIO" }, M2).Category);
        Assert.Equal(InterlockCategory.Unlimited, InterlockDefinition.For(Def("DXPEDITION"), "SINGLE-OP ALL HIGH").Category);
    }

    [Fact]
    public void Iaru_TenMinutesPerBandAndMode_HqOneSignalPerBandAndMode()
    {
        var r = R("IARUHF", "MULTI-OP ASSISTED ALL HIGH MIXED ONE FIXED");
        var log = new List<TxLogEntry> { new(T0, "20", 1, false, "K1ABC", Mode.CW) };
        var d = InterlockEngine.CanTransmit(r, new TxRequest("RUN", "20", Mode: Mode.SSB), log, Array.Empty<TxLease>(), T0.AddMinutes(5));
        Assert.False(d.Allowed);
        Assert.Equal(T0.AddMinutes(10), d.RetryAtUtc);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("RUN", "20", Mode: Mode.CW), log, Array.Empty<TxLease>(), T0.AddMinutes(5)).Allowed);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("RUN", "20", Mode: Mode.SSB), log, Array.Empty<TxLease>(), T0.AddMinutes(10)).Allowed);
        Assert.Single(InterlockEngine.Audit(r, log.Append(new(T0.AddMinutes(3), "20", 1, false, "K2ABC", Mode.SSB))), v => v.Kind == ViolationKind.TenMinuteRule);

        foreach (var cat in new[] { "MULTI-OP ALL HIGH MIXED UNLIMITED HQ", "MULTI-OP ALL HIGH MIXED ONE HQ", "SINGLE-OP ALL HIGH MIXED ONE HQ" })
        {
            var hq = R("IARUHF", cat);
            var il = new TransmitInterlock(hq, () => log, () => T0);
            Assert.True(il.Request(new TxRequest("A", "20", Mode: Mode.CW)).Allowed);
            Assert.True(il.Request(new TxRequest("B", "20", Mode: Mode.SSB)).Allowed);
            Assert.True(il.Request(new TxRequest("C", "40", Mode: Mode.CW)).Allowed);
            Assert.False(il.Request(new TxRequest("D", "20", Mode: Mode.CW)).Allowed);
            Assert.False(il.Request(new TxRequest("D", "20")).Allowed);   // versione vecchia, modo non noto: si sta larghi
        }
    }

    [Fact]
    public void Wae_RunTenMinutes_ParallelMultStations()
    {
        var r = R("WAECW", MS);
        var log = new List<TxLogEntry> { new(T0, "20", 1, false), new(T0.AddMinutes(1), "15", 2, true) };
        var busy = new[] { new TxLease("RUN", "20", 1, TxRole.Run, T0, T0.AddHours(1)), new TxLease("MULT1", "15", 2, TxRole.Mult, T0, T0.AddHours(1)) };
        var now = T0.AddMinutes(2);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("MULT2", "10", 2, true), log, busy, now).Allowed);    // la mult non ha i 10 minuti, e ne vanno più d'una
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("MULT2", "10", 2, false), log, busy, now).Allowed);
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("MULT2", "15", 2, true), log, busy, now).Allowed);
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("RUN", "40", 1), log, Array.Empty<TxLease>(), now).Allowed);
    }

    /// <summary>La tabella delle note deve restare d'accordo con le definizioni: categorie che esistono, e nessuna stazione mult dimenticata.</summary>
    [Fact]
    public void NoteTable_AgreesWithTheDefinitions()
    {
        foreach (var g in InterlockDefinition.NoteKeys.GroupBy(k => k.Contest))
        {
            var cats = Def(g.Key).Rules!.Categories;
            foreach (var (_, c) in g)
                Assert.True(cats.Any(x => c.EndsWith('*') ? x.Id.StartsWith(c[..^1]) : x.Id == c), $"{g.Key}: la categoria {c} non c'è più");
        }
        foreach (var d in ContestDefinition.LoadFolder(Path.Combine(Root, "data", "contests")))
            foreach (var c in d.Rules?.Categories ?? new())
                if (c.Operator == "MULTI-OP" && c.Transmitter is null or "ONE" && System.Text.RegularExpressions.Regex.IsMatch(c.Notes, "altra banda|altre bande|seconda banda|stazione \"?mult", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                    Assert.True(InterlockDefinition.MultStation(d.Id, c.Id).Allowed || c.Notes.Contains("niente trasmettitore moltiplicatori"), $"{d.Id} {c.Id}: {c.Notes}");
    }

    [Fact]
    public void Presets_MatchTheDefinitions()
    {
        static (InterlockCategory, int, TimeSpan, int, bool, bool, bool, bool, bool) K(InterlockRules r) =>
            (r.Category, r.MaxSignals, r.MinTimeOnBand, r.MaxBandChangesPerClockHour, r.MultStationAllowed, r.MinTimeAppliesToMult, r.SeveralMultStations, r.ModeIsChange, r.SignalPerMode);
        Assert.Equal(K(R("CQWWCW", MS)), K(InterlockPresets.CqWwMultiSingle));
        Assert.Equal(K(R("CQWWRTTY", MS)), K(InterlockPresets.CqWwRttyMultiSingle));
        Assert.Equal(K(R("CQWPXCW", MS)), K(InterlockPresets.CqWpxMultiSingle));
        Assert.Equal(K(R("ARRLDXCW", MS)), K(InterlockPresets.ArrlDxMultiSingle));
        Assert.Equal(K(R("ARRLDXCW", M2)), K(InterlockPresets.ArrlMultiTwo));
        Assert.Equal(K(R("IARUHF", MS)), K(InterlockPresets.IaruHfMultiSingle));
        Assert.Equal(K(R("IARUHF", "HQ")), K(InterlockPresets.IaruHfHq));
        Assert.Equal(K(R("WAECW", MS)), K(InterlockPresets.WaeMultiSingle));
        Assert.Equal(K(R("AADXCW", MS)), K(InterlockPresets.AadxMultiSingle));
        Assert.Equal(K(R("WWDIGI", MS)), K(InterlockPresets.WwDigiMultiOne));
    }

    /// <summary>Finestra «Ore di attività»: run e mult si contano a parte anche dove il limite sono i cambi di banda, e la mult del WAE non ha i 10 minuti.</summary>
    [Fact]
    public void OperatingTime_CountsRunAndMultApart()
    {
        static Qso Q(int min, string band, int tx) => new() { TimeUtc = T0.AddMinutes(min), Band = band, Radio = tx, Mode = Mode.CW, Call = "K1ABC" };
        var mixed = Enumerable.Range(0, 20).Select(i => Q(i, i % 2 == 0 ? "20" : "15", i % 2 + 1)).ToList();   // ognuno fermo sulla sua banda
        var rep = OperatingTimeCalc.Compute(TimeLimits.For(Def("CQWWRTTY"), MS), mixed, Array.Empty<DateTime>(), Array.Empty<DeclaredPause>(), T0.AddMinutes(30), T0);
        Assert.All(rep.Transmitters, t => Assert.Equal((0, 0), (t.ChangesThisHour, t.HoursOverChangeLimit)));
        var wae = new List<Qso> { Q(0, "20", 1), Q(1, "15", 2), Q(3, "10", 2) };
        rep = OperatingTimeCalc.Compute(TimeLimits.For(Def("WAECW"), MS), wae, Array.Empty<DateTime>(), Array.Empty<DeclaredPause>(), T0.AddMinutes(30), T0);
        Assert.All(rep.Transmitters, t => Assert.Equal(0, t.TenMinuteViolations));
    }
}
