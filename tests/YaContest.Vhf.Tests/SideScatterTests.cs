// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using Xunit.Abstractions;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tests;

public class SideScatterTests
{
    readonly ITestOutputHelper _out;
    public SideScatterTests(ITestOutputHelper o) => _out = o;
    static readonly DateTime Now = new(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc);
    static readonly GeoPoint Me = Geo.FromLocator("JN61FV"), Dx = Geo.Destination(Me, 90, 500);
    static Aircraft Plane(GeoPoint p, double track, string type = "B738") => new("x", "TEST1", type, p.Lat, p.Lon, 10700, 230, track, Now);

    [Theory]   // valori della tabella di «Aereoriflessioni VHFESUPERIORI»
    [InlineData(144, 27)]
    [InlineData(432, 33)]
    [InlineData(1296, 30)]
    public void Perdite_fuori_linea(double mhz, double worst)
    {
        var a = SideScatter.Loss(mhz, 20, "")!.Value; var b = SideScatter.Loss(mhz, 45, "")!.Value;
        Assert.Equal((9, 16), ((int)Math.Round(a.Best), (int)Math.Round(b.Best)));
        Assert.Equal(worst, Math.Round(a.Worst));
        Assert.Equal(0, SideScatter.Loss(mhz, 5, "")!.Value.Best);
        Assert.Null(SideScatter.Loss(10368, 20, ""));   // nessun dato: non si inventa
    }

    [Fact]
    public void Zona_forte_pochi_km_non_il_corridoio()
    {
        Assert.Equal(1.7, SideScatter.StrongHalfKm(432, 325, 325), 2); Assert.Equal(5.1, SideScatter.StrongHalfKm(144, 325, 325), 2);
        var start = Geo.Destination(Geo.Destination(Me, 90, 250), 0, 40);
        var w = Assert.Single(Scatter.Windows(Me, Dx, new[] { Plane(start, 180) }, Now));
        int s = SideScatter.StrongSeconds(Me, Dx, w, 144.0);
        Assert.InRange(w.Seconds, 180, 230); Assert.InRange(s, 28, 38);   // ±3,9 km a 230 m/s
        Assert.True(SideScatter.StrongSeconds(Me, Dx, w, 432) < s);
        var far = Geo.Destination(Geo.Destination(Me, 90, 250), 0, 20);
        Assert.Equal(0, SideScatter.StrongSeconds(Me, Dx, Scatter.Windows(Me, Dx, new[] { Plane(far, 90) }, Now)[0], 144));   // nel corridoio, ma parallelo alla linea
    }

    [Fact]
    public void Linea_chiusa_si_passa_dal_varco_e_tutti_e_due_puntano_l_aereo()
    {
        // colline alte 8° tutto intorno a me, tranne un varco verso 60°
        var hor = Enumerable.Range(0, 360).Select(a => a is >= 55 and <= 65 ? 0.3 : 8.0).ToArray();
        var me = new ScatterStation(Me, 50, hor); var dx = ScatterStation.Smooth(Dx, 50);
        var gap = Geo.Destination(Me, 60, 230); var direct = Geo.Destination(Me, 90, 250); var back = Geo.Destination(Me, 60, 60);
        Assert.False(me.Sees(direct, 10700, 4.0 / 3)); Assert.True(me.Sees(gap, 10700, 4.0 / 3));
        var l = SideScatter.Windows(me, dx, new[] { Plane(direct, 90), Plane(gap, 60) with { Flight = "VARCO" }, Plane(gap, 60) with { Flight = "BASSO", AltM = 900 } }, Now, 144);
        var w = Assert.Single(l);
        _out.WriteLine($"{w.Plane.Flight} az {w.MyAz:0}/{w.DxAz:0} piega {w.DeviationDeg:0} -{w.BestLossDb:0}…-{w.WorstLossDb:0} dB {w.Seconds}s");
        Assert.Equal("VARCO", w.Plane.Flight); Assert.InRange(w.MyAz, 55, 65);
        Assert.InRange(w.DxAz, 290, 310);          // verso l'aereo, non verso di me (circa 273°)
        Assert.InRange(w.DeviationDeg, 50, 75); Assert.True(w.WorstLossDb > w.BestLossDb && w.BestLossDb > 0);
        // in linea l'onda non piega quasi: non è un riflesso laterale
        Assert.True(SideScatter.Deviation(ScatterStation.Smooth(Me, 50), dx, direct, 10700) < SideScatter.FromDeg);
        Assert.Empty(SideScatter.Windows(ScatterStation.Smooth(Me, 50), dx, new[] { Plane(direct, 90) }, Now, 144).Where(x => x.Now(Now)));
    }

    [Fact]
    public void Centinaia_di_aerei_non_bloccano_la_finestra()
    {
        var rnd = new Random(1); var a = Enumerable.Range(0, 400).Select(i => Plane(Geo.Destination(Me, rnd.Next(360), rnd.Next(500)), rnd.Next(360))).ToList();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var l = SideScatter.Windows(ScatterStation.Smooth(Me, 100), ScatterStation.Smooth(Dx, 100), a, Now, 432);
        _out.WriteLine($"{l.Count} finestre in {sw.ElapsedMilliseconds} ms"); Assert.NotEmpty(l); Assert.True(sw.ElapsedMilliseconds < 1000);
    }
}
