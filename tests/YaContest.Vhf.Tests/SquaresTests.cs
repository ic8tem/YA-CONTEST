// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Vhf.Tools;

public class SquaresTests
{
    static string Csv() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "db", "vhf.csv"))) d = Path.GetDirectoryName(d)!; return File.ReadAllText(Path.Combine(d, "data", "db", "vhf.csv"), System.Text.Encoding.Latin1); }

    [Fact]
    public void Quadratini_piu_popolati_entro_750_km_da_JN70()
    {
        var l = PopularSquares.Around(PopularSquares.Count(Csv()), "JN70CN", 750);
        Assert.NotEmpty(l); Assert.All(l, s => Assert.InRange(s.Km, 5, 750)); Assert.Equal(l.OrderByDescending(s => s.Count).Select(s => s.Count), l.Select(s => s.Count));
        Assert.DoesNotContain(l, s => s.Loc.StartsWith("JO"));   // il nord della Germania è oltre
        var ts = l.First(s => s.Loc == "JN65TF"); Assert.Equal("Poreč", ts.City); Assert.InRange(ts.Az, 335, 360);
        // i quadratini affollati che IC8TEM si aspetta di vedere da Napoli
        foreach (var q in new[] { "JN61GU", "JN35TA", "JN45NK", "JN54OL" }) { var f = PopularSquares.ByField(l).First(g => g.Name == q[..4]); Assert.Contains(f.Squares.Take(12), x => x.Loc == q); }
        // e quelli degli altri paesi
        foreach (var f in new[] { "JN76", "JN86", "JN95", "KN04", "JN66", "JN75" }) Assert.Contains(PopularSquares.ByField(l).Take(20), g => g.Name == f);
    }

    [Fact]
    public void Direzioni_e_nomi_dentro_il_lobo()
    {
        var l = PopularSquares.Around(PopularSquares.Count(Csv()), "JN70CN", 750);
        var d = PopularSquares.Directions(l, 30);
        Assert.InRange(d.Count, 4, 8); Assert.Equal(d.OrderBy(x => x), d);
        for (int i = 0; i < d.Count; i++) { Assert.NotEmpty(PopularSquares.InBeam(l, d[i], 30)); Assert.True((d[(i + 1) % d.Count] - d[i] + 360) % 360 >= 30); }
        var b = PopularSquares.InBeam(l, 320, 30); Assert.Equal(b.Count, b.Select(s => s.Name).Distinct().Count()); Assert.Equal(b.OrderByDescending(s => s.Total).Select(s => s.Name), b.Select(s => s.Name));
        Assert.Contains(b[0].Squares[0].Loc + " " + b[0].Squares[0].Count, PopularSquares.Text(b));
        Assert.Empty(PopularSquares.Directions(new List<SquareInfo>(), 30));
    }

    [Fact]
    public void Conta_ogni_nominativo_una_volta_per_posto()
    {
        var c = PopularSquares.Count("\"\";\"JN65TF\"\n\"IV3AAA\";\"JN65TF\"\n\"IV3AAA\";\"JN65TF\"\n\"IV3BBB\";\"JN65TF\"\n\"IV3BBB\";\"JN66AA\"\n\"S51XX\";\"JN65\"\n\"S52X\";\"ZZ99ZZ\"\n");
        Assert.Equal(2, c["JN65TF"]); Assert.Equal(1, c["JN66AA"]); Assert.Equal(2, c.Count);
    }

    [Fact]
    public void Citta()
    {
        Assert.InRange(Cities.All.Count, 250, 450); Assert.Equal(Cities.All.Count, Cities.All.Select(c => c.Name).Distinct().Count());
        Assert.Equal("Milano", Cities.Near(45.5, 9.1)); Assert.Equal("Novi Sad", Cities.Near(45.3, 19.8)); Assert.Equal("", Cities.Near(39.5, 12.5));
    }
}
