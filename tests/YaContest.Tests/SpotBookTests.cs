// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;
using Xunit.Abstractions;

public class SpotBookTests
{
    readonly ITestOutputHelper _out;
    public SpotBookTests(ITestOutputHelper o) => _out = o;

    sealed record S(string Call, double KHz, DateTime Time, SpotSource Source = SpotSource.Rbn, string Mode = "CW");
    static readonly DateTime T = new(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    static readonly double[] Low = { 3500, 7000, 14000, 21000, 28000 };
    static SpotBook<S> Book() => new(x => x.Call, x => new(x.KHz, x.Mode, x.Time, x.Source), (x, f) => x with { KHz = f });
    static string Call(int i) => $"{"DL,OK,F,G,K,W,UA,JA,SP,EA".Split(',')[i % 10]}{i / 10 % 10}{(char)('A' + i / 100 % 26)}{(char)('A' + i / 2600 % 26)}X";

    [Fact]   // prima ne restavano 400 in tutto: il moltiplicatore raro sui 15 m spariva
    public void FiveThousandSpots_NoneLost_AndFast()
    {
        var b = Book();
        b.Add(new("VK9XX", 21018.3, T), true);
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 5000; i++) b.Add(new(Call(i), Low[i % 5] + 1 + i * 0.37 % 68, T.AddSeconds(i * 0.3)), true);
        Assert.Equal(5001, b.Count);
        Assert.Contains(b.Items, x => x.Call == "VK9XX");
        long first = sw.ElapsedMilliseconds; sw.Restart();
        // le stesse stazioni rispottate, metà spostate di 5 kHz: un posto solo, l'ultimo
        for (int i = 0; i < 5000; i++) b.Add(new(Call(i), Low[i % 5] + 1 + i * 0.37 % 60 + (i % 2) * 5, T.AddMinutes(26)), true);
        Assert.Equal(5001, b.Count);
        Assert.All(b.Items.Where(x => x.Call != "VK9XX"), x => Assert.Equal(T.AddMinutes(26), x.Time));
        _out.WriteLine($"5000 spot nuovi {first} ms, 5000 rispottati {sw.ElapsedMilliseconds} ms");
        sw.Restart();
        for (int k = 0; k < 100; k++) BandGaps.Free(b.Items.Where(x => Band.FromKHz(x.KHz)?.Name == "20").Select(x => x.KHz), 14000, 14350, 0.5);
        _out.WriteLine($"spazi liberi dei 20 m con 5000 spot: {sw.ElapsedMilliseconds / 100.0} ms");
        Assert.Equal(1, b.Sweep(T.AddMinutes(30), _ => TimeSpan.FromMinutes(30)));   // VK9XX ha mezz'ora giusta
        Assert.True(first < 5000, first + " ms");
    }

    [Fact]
    public void Sweep_ByAge_PeopleAndAutomatic_OnceAMinute()
    {
        var b = Book();
        b.Add(new("DL1ABC", 14012, T, SpotSource.Cluster), true); b.Add(new("OK2XYZ", 14013, T), true); b.Add(new("F5AB", 14014, T.AddMinutes(6), SpotSource.Skimmer), true);
        TimeSpan Keep(S s) => SpotAge.Keep(s.Source, 60, 10);
        Assert.Equal(0, b.Sweep(T.AddMinutes(9.5), Keep));
        Assert.Equal(0, b.Sweep(T.AddMinutes(10.2), Keep));   // passata da meno di un minuto
        Assert.Equal(1, b.Sweep(T.AddMinutes(10.5), Keep));
        Assert.Equal(new[] { "DL1ABC", "F5AB" }, b.Items.Select(x => x.Call));
        b.Sweep(T.AddMinutes(60), Keep);
        Assert.Empty(b.Items);
    }

    [Theory]
    [InlineData(SpotSource.Cluster, 30, 10, 30)]
    [InlineData(SpotSource.Kst, 30, 10, 30)]
    [InlineData(SpotSource.Rbn, 30, 10, 10)]
    [InlineData(SpotSource.Skimmer, 30, 10, 10)]
    [InlineData(SpotSource.Rbn, 30, 0, 5)]
    [InlineData(SpotSource.Cluster, 999, 30, 240)]
    public void Keep_Limits(SpotSource src, int people, int auto, int minutes) => Assert.Equal(minutes, SpotAge.Keep(src, people, auto).TotalMinutes);

    [Fact]
    public void WithoutOnePlace_OnlyTheSameFrequencyIsReplaced()
    {
        var b = Book();
        b.Add(new("P29XX", 14012, T, SpotSource.Cluster), false); b.Add(new("P29XX", 14027, T.AddMinutes(1), SpotSource.Cluster), false); b.Add(new("P29XX", 14012.5, T.AddMinutes(2), SpotSource.Cluster), false);
        Assert.Equal(new[] { 14027, 14012.5 }, b.Items.Select(x => x.KHz));
    }

    [Fact]
    public void Memo_ComputesOnlyWhatIsNeeded()
    {
        var m = new SpotMemo<S, int, string>(); int n = 0;
        string Make(S s) { n++; return s.Call; }
        var spots = Enumerable.Range(0, 1000).Select(i => new S(Call(i), 14000 + i * 0.07, T)).ToList();
        void All(int state, double sec) { foreach (var s in spots) Assert.Equal(s.Call, m.Get(s, state, T.AddSeconds(sec), Make)); }
        All(1, 0); Assert.Equal(1000, n);
        All(1, 10); Assert.Equal(1000, n);                     // niente di cambiato
        m.Forget(s => s.Call == spots[5].Call); All(1, 11); Assert.Equal(1001, n);
        All(2, 12); Assert.Equal(2001, n);                     // QSO nuovo nel log: tutto
        All(2, 45); Assert.Equal(3001, n);                     // dopo mezzo minuto comunque
        // l'ultimo risultato resta a disposizione anche quando è da rifare
        Assert.True(m.TryLast(spots[7], 2, T.AddSeconds(46), out var v, out var fresh)); Assert.True(fresh); Assert.Equal(spots[7].Call, v);
        Assert.True(m.TryLast(spots[7], 3, T.AddSeconds(46), out v, out fresh)); Assert.False(fresh); Assert.Equal(spots[7].Call, v);
        m.Clear(); Assert.False(m.TryLast(spots[7], 3, T.AddSeconds(46), out _, out _));
        Assert.Equal(3001, n);
    }

    [Fact]   // l'indice per nominativo regge anche dopo le cancellazioni
    public void RemoveThenAdd_StillOnePlace()
    {
        var b = Book();
        b.Add(new("P29XX", 14012, T), true); b.Add(new("DL1ABC", 14020, T), true); b.Add(new("P29XX", 21012, T), true);
        Assert.Equal(1, b.RemoveAll(x => x.Call == "DL1ABC"));
        b.Add(new("P29XX", 14027, T.AddMinutes(1)), true);
        Assert.Equal(new[] { 21012.0, 14027 }, b.Items.Select(x => x.KHz));
        b.Add(new("DL1ABC", 14021, T), true); b.Add(new("DL1ABC", 14030, T.AddMinutes(1)), true);
        Assert.Equal(3, b.Count);
    }

    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    [Fact]   // il costo vero: lo stato di tutti gli spot della banda su un log grande
    public void BandOfSpots_AgainstABigLog()
    {
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", "CQWWCW.json")));
        var eng = new ScoringEngine(def, new StationInfo { Call = "IK8ABC" }, CtyDat.Load(Path.Combine(Root(), "data", "cty.dat")));
        var log = Enumerable.Range(0, 3000).Select(i => new Qso { Id = i + 1, Call = Call(i), FreqKHz = Low[i % 5] + 20, Band = Band.FromKHz(Low[i % 5] + 20)!.Name, Mode = Mode.CW, TimeUtc = T.AddSeconds(i), RcvdExch = new[] { "599", "14" } }).ToList();
        eng.Score(log);
        var spots = Enumerable.Range(0, 1000).Select(i => new S(Call(i * 5 + 2), 14000 + i * 0.07, T)).ToList();
        var m = new SpotMemo<S, int, bool>();
        bool Dupe(S s) => eng.Evaluate(new Qso { Call = s.Call, FreqKHz = s.KHz, Band = "20", Mode = Mode.CW, TimeUtc = T.AddHours(1), RcvdExch = new[] { "", "" } }, log).IsDupe;
        foreach (var s in spots.Take(50)) m.Get(s, 0, T, Dupe);   // avviamento
        var sw = Stopwatch.StartNew();
        int dupes = spots.Count(s => m.Get(s, 1, T, Dupe));
        double all = sw.Elapsed.TotalMilliseconds; sw.Restart();
        Assert.Equal(dupes, spots.Count(s => m.Get(s, 1, T, Dupe)));
        _out.WriteLine($"1000 spot in banda, 3000 QSO: tutti {all:0.0} ms, già calcolati {sw.Elapsed.TotalMilliseconds:0.00} ms");
        Assert.Equal(spots.Count(s => log.Any(q => q.Call == s.Call && q.Band == "20")), dupes);
    }
}
