// YA-CONTEST — GPL-3.0-or-later
// Riflesso da proporre (il più forte fra 2 e 15 minuti) e avviso un minuto prima.
using Xunit;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tests;

public class AsChoiceTests
{
    static readonly DateTime Now = new(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc);
    static readonly GeoPoint Me = Geo.FromLocator("JN70CN"), Dx = Geo.Destination(Me, 90, 500), Mid = Geo.Destination(Me, 90, 250);

    /// <summary>Aereo che passa a metà percorso fra tanti minuti, con la rotta data: più è di traverso, meno resta nella zona forte.</summary>
    static Aircraft At(string name, double minutes, double track)
    {
        var p = Geo.Destination(Mid, (track + 180) % 360, 230 * 60 * minutes / 1000);
        return new("x", name, "B738", p.Lat, p.Lon, 10700, 230, track, Now);
    }
    static List<AsChoice> C(DateTime now, params Aircraft[] planes) => AsChoice.From(Me, Dx, Scatter.Windows(Me, Dx, planes, now), "2", 144);

    [Fact]
    public void Il_piu_forte_non_il_primo()
    {
        var l = C(Now, At("DEBOLE", 4, 180), At("FORTE", 9, 125), At("SUBITO", 1, 125));
        var c = AsChoice.Best(l, Now)!;
        Assert.Equal("FORTE", c.Plane);
        Assert.InRange((c.AtUtc - Now).TotalMinutes, 8.3, 9);          // l'inizio della zona forte, non della finestra
        Assert.InRange(c.Seconds, 45, 75);
        Assert.Equal($"AS {c.AtUtc:HH:mm}z {c.Seconds}s FORTE FL351 144", c.Text);
        Assert.Equal("DEBOLE", AsChoice.Best(C(Now, At("DEBOLE", 4, 180), At("SUBITO", 1, 125)), Now)!.Plane);
        Assert.Null(AsChoice.Best(C(Now, At("SUBITO", 1, 125)), Now));
        Assert.Null(AsChoice.Best(new List<AsChoice>(), Now));
    }

    [Fact]
    public void AirScout_potenziale_poi_grandezza()
    {
        AsNearest N(params AsPlane[] p) => new(default, "IC8TEM", "JN70CN", "9A2AA", "JN75AA", p.ToList());
        var n = N(new("ORA", "S", 5, 100, 0), new("DEBOLE", "S", 90, 50, 3), new("MEDIO", "M", 20, 75, 4), new("GROSSO", "H", 20, 75, 9), new("LONTANO", "S", 20, 90, 16), new("NULLO", "S", 9, 0, 5));
        var c = AsChoice.Best(AsChoice.From(n, Now, "2"), Now)!;
        Assert.Equal(("GROSSO", Now.AddMinutes(9), 0), (c.Plane, c.AtUtc, c.Seconds));
        Assert.Equal("AS 12:09z GROSSO pot 75 144", c.Text);
        Assert.Equal("MEDIO", AsChoice.Best(AsChoice.From(N(new AsPlane("MEDIO", "M", 20, 75, 4)), Now, "2"), Now.AddSeconds(25))!.Plane);   // risposta di 25 s fa
    }

    [Fact]
    public void Avviso_un_minuto_prima_e_fino_alla_fine()
    {
        var a = new AsAlarm(); var planes = new[] { At("DEBOLE", 4, 180), At("FORTE", 9, 125) };
        DateTime? first = null; var last = Now;
        for (var t = Now; t < Now.AddMinutes(12); t = t.AddSeconds(5))
        {
            a.Update("9A2AA|2", C(t, planes), t);
            if (a.Due("9A2AA|2", t) is not { } d) continue;
            first ??= t; last = t;
            Assert.Equal("FORTE", d.Plane);
            Assert.InRange((d.AtUtc - t).TotalSeconds, -75, 60);
        }
        Assert.InRange((first!.Value - Now).TotalMinutes, 7.3, 8);
        Assert.InRange((last - first.Value).TotalSeconds, 95, 135);      // un minuto, più la durata
    }

    [Fact]
    public void La_proposta_vicina_resta_ferma()
    {
        AsChoice X(string p, double min) => new(p, Now.AddMinutes(min), 40, "AS " + p);
        var a = new AsAlarm();
        a.Update("k", new[] { X("A", 3) }, Now); Assert.Equal("A", a.Next!.Plane);
        a.Update("k", new[] { X("B", 10), X("A", 3) }, Now.AddSeconds(30)); Assert.Equal("B", a.Next!.Plane);   // ne arriva uno più forte: cambia
        a.Update("k", new[] { X("A", 3) }, Now.AddSeconds(40)); Assert.Equal("A", a.Next!.Plane);
        a.Update("k", new[] { X("B", 10), X("A", 3.1) }, Now.AddSeconds(70)); Assert.Equal(Now.AddMinutes(3), a.Next!.AtUtc);   // sotto i 2 minuti no; 6 s di differenza non contano
        a.Update("k", new[] { X("B", 10), X("A", 3.5) }, Now.AddSeconds(75)); Assert.Equal(Now.AddMinutes(3.5), a.Next!.AtUtc);
        Assert.Null(a.Due("k", Now.AddSeconds(149))); Assert.NotNull(a.Due("k", Now.AddSeconds(150)));
        a.Close(); Assert.Null(a.Due("k", Now.AddSeconds(160)));
        a.Update("k", new[] { X("B", 10) }, Now.AddSeconds(165)); Assert.Equal("B", a.Next!.Plane);              // A ha virato
        Assert.NotNull(a.Due("k", Now.AddMinutes(9.5)));
        Assert.Null(a.Due("altra", Now.AddMinutes(9.5)));                                                          // scelta un'altra stazione, i suoi aerei non ancora arrivati
        a.Update("altra", Array.Empty<AsChoice>(), Now.AddMinutes(9.5)); Assert.Null(a.Next);                     // stazione cambiata
    }
}
