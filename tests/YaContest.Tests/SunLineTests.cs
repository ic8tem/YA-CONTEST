// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Geo;
using Xunit;

namespace YaContest.Tests;

public class SunLineTests
{
    static DateTime U(int y, int m, int d, int h, int min = 0) => new(y, m, d, h, min, 0, DateTimeKind.Utc);
    static readonly DateTime Spring = U(2027, 3, 20, 20, 25), Summer = U(2027, 6, 21, 14, 11), Autumn = U(2027, 9, 23, 6, 2), Winter = U(2027, 12, 22, 2, 42);

    [Fact]   // istanti di equinozi e solstizi del 2027: il Sole è sull'equatore, o sui tropici
    public void Equinozi_e_solstizi()
    {
        Assert.InRange(SunLine.SubSolar(Spring).Lat, -0.03, 0.03);
        Assert.InRange(SunLine.SubSolar(Autumn).Lat, -0.03, 0.03);
        Assert.InRange(SunLine.SubSolar(Summer).Lat, 23.42, 23.45);
        Assert.InRange(SunLine.SubSolar(Winter).Lat, -23.45, -23.42);
    }

    [Theory]   // equazione del tempo: ai primi di novembre il Sole passa 16 minuti prima del mezzogiorno medio, a metà febbraio 14 dopo
    [InlineData(11, 3, -4.11)]
    [InlineData(2, 11, 3.55)]
    public void A_mezzogiorno_UTC_il_Sole_e_vicino_a_Greenwich(int month, int day, double lon) =>
        Assert.InRange(SunLine.SubSolar(U(2027, month, day, 12)).Lon, lon - 0.06, lon + 0.06);

    [Fact]
    public void Un_ora_dopo_il_Sole_e_15_gradi_piu_a_ovest()
    {
        double a = SunLine.SubSolar(U(2027, 5, 1, 23)).Lon, b = SunLine.SubSolar(U(2027, 5, 2, 0)).Lon;
        Assert.InRange(a, -180, 180); Assert.InRange(b, -180, 180);
        Assert.InRange((a - b + 360) % 360, 14.98, 15.02);
    }

    [Fact]   // al polo il Sole è alto quanto la sua declinazione, a qualunque ora
    public void Poli()
    {
        foreach (var lon in new[] { -180.0, 0, 77 })
        {
            Assert.Equal(SunLine.SubSolar(Summer).Lat, SunLine.Elevation(Summer, 90, lon), 6);
            Assert.Equal(-SunLine.SubSolar(Summer).Lat, SunLine.Elevation(Summer, -90, lon), 6);
        }
        Assert.False(Dark(Summer, SunLine.Sunset, 0, 89.9)); Assert.True(Dark(Summer, SunLine.Dark, 0, -89.9));
        Assert.True(Dark(Winter, SunLine.Dark, 0, 89.9)); Assert.False(Dark(Winter, SunLine.Sunset, 0, -89.9));
        // all'equinozio il Sole sfiora l'orizzonte: con la rifrazione è giorno a tutti e due i poli
        Assert.False(Dark(Spring, SunLine.Sunset, 0, 89.9)); Assert.False(Dark(Spring, SunLine.Sunset, 0, -89.9));
    }

    public static IEnumerable<object[]> Moments() =>
        from t in new[] { Spring, Summer, Autumn, Winter, U(2027, 1, 2, 0), U(2027, 1, 2, 6), U(2027, 1, 2, 12), U(2027, 8, 14, 18, 30) }
        from d in new[] { SunLine.Sunset, SunLine.Dark } select new object[] { t, d };

    [Theory, MemberData(nameof(Moments))]   // la parte colorata è proprio quella dove il Sole è sotto
    public void Il_buio_disegnato_e_quello_calcolato(DateTime t, double depth)
    {
        for (double lon = -179; lon < 180; lon += 7)
            for (double lat = -88; lat < 90; lat += 4)
            {
                double e = SunLine.Elevation(t, lat, lon) + depth;
                if (Math.Abs(e) > 1) Assert.True(Dark(t, depth, lon, lat) == e < 0, $"{t:u} {depth} {lon} {lat}: {e:0.00}");
            }
        foreach (var p in SunLine.Night(t, depth).SelectMany(x => x)) { Assert.InRange(p.Lon, -180, 180); Assert.InRange(p.Lat, -90, 90); }
    }

    [Theory, MemberData(nameof(Moments))]
    public void La_linea_sta_alla_profondita_chiesta(DateTime t, double depth)
    {
        var l = SunLine.Line(t, depth);
        Assert.All(l, p => Assert.Equal(-depth, SunLine.Elevation(t, p.Lat, p.Lon), 5));
        Assert.Equal(l[0].Lat, l[^1].Lat, 6);
    }

    static bool Dark(DateTime t, double depth, double lon, double lat) => SunLine.Night(t, depth).Any(p => Inside(p, lon, lat));
    static bool Inside(List<(double Lon, double Lat)> p, double x, double y)
    {
        bool r = false;
        for (int i = 0, j = p.Count - 1; i < p.Count; j = i++)
            if (p[i].Lat > y != p[j].Lat > y && x < (p[j].Lon - p[i].Lon) * (y - p[i].Lat) / (p[j].Lat - p[i].Lat) + p[i].Lon) r = !r;
        return r;
    }
}
