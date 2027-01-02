// YA-CONTEST — GPL-3.0-or-later
// Finestra «Mappa tropo»: colori, riquadro, clic, parole della verifica, impostazioni.
using Avalonia;
using Xunit;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tools;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tests;

public class TropoMapTests
{
    static readonly DateTime T = new(2027, 1, 3, 9, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Colori_solo_dove_c_e_un_miglioramento()
    {
        Assert.Null(TropoMapView.Shade(double.NaN));
        Assert.Null(TropoMapView.Shade(0.4));
        Assert.Equal(((byte)0x82, (byte)0x00, (byte)0xDC), TropoMapView.Shade(1));
        Assert.Equal(((byte)0xFA, (byte)0x3C, (byte)0x3C), TropoMapView.Shade(8));
    }

    [Fact]
    public void Riquadro_con_le_proporzioni_giuste()
    {
        var a = new OwnForecast.Box(31, 50, 3, 27);
        var r = TropoMapView.Fit(new Size(1000, 400), a);
        Assert.Equal(400, r.Height, 6);
        Assert.Equal(400 * 24 * Math.Cos(40.5 * Math.PI / 180) / 19, r.Width, 6);
        Assert.Equal(500, r.Center.X, 6);
        r = TropoMapView.Fit(new Size(300, 900), a);
        Assert.Equal(300, r.Width, 6);
        Assert.Equal(450, r.Center.Y, 6);
    }

    [Fact]
    public void Clic_sul_nome_sulla_linea_e_nel_vuoto()
    {
        var home = new Point(100, 100);
        var p = new[] { ("IT9", new Point(100, 300)), ("SV", new Point(300, 100)) };
        Assert.Equal("IT9", TropoMapView.Hit(p, home, new Point(110, 285)));     // vicino al nome
        Assert.Equal("SV", TropoMapView.Hit(p, home, new Point(200, 105)));      // sulla linea
        Assert.Equal("", TropoMapView.Hit(p, home, new Point(200, 200)));        // da nessuna parte: torna la zona
        Assert.Equal("", TropoMapView.Hit(p, home, new Point(103, 104)));        // sulla stazione
        Assert.Equal("", TropoMapView.Hit(Array.Empty<(string, Point)>(), home, home));
    }

    [Fact]
    public void Parole_della_verifica()
    {
        DuctPeriod P(DuctVerdict v, DuctReason w, double b = 20, double t = 210, double gap = 0, int to = 12)
        {
            var n = new DuctNow(T, v, w, b, t, gap, 341); return new DuctPeriod(n, T, T.AddHours(to), new[] { n });
        }
        var yes = P(DuctVerdict.Likely, DuctReason.None); var no = P(DuctVerdict.No, DuctReason.NoDuct, double.NaN, double.NaN, double.NaN);
        var all = new Dictionary<string, DuctPeriod> { ["2"] = yes, ["70cm"] = yes, ["23cm"] = no };
        var row = new DuctRow(TropoOutlook.Targets.First(x => x.Prefix == "IT9"), 182.2, 341, all);
        var r = new DuctReport(T, T.AddHours(-9), "NOMADS", 105, false, true, new[] { "2", "70cm", "23cm" }, all, new[] { row });
        Assert.Equal("IT9 Sicilia, 182°, 341 km: condotto probabile fra 20 e 210 m sul mare · l'antenna è dentro · 09–21Z · 144, 432 MHz", DuctText.Row(row, r, "2", T));
        Assert.Equal("IT9 Sicilia, 182°, 341 km: nessun condotto a 1296 MHz: nessuno strato che faccia da condotto", DuctText.Row(row, r, "23cm", T));
        all["2"] = P(DuctVerdict.Possible, DuctReason.AntennaOut, 310, 560, 205, 18);
        Assert.Contains("possibile fra 310 e 560 m sul mare · l'antenna è sotto di 205 m · 09–", DuctText.Row(row, r, "2", T));
        Assert.EndsWith("antenna fuori dal condotto: il segnale entra a fatica", DuctText.Row(row, r, "2", T));
        all["2"] = P(DuctVerdict.NoData, DuctReason.NoProfiles, double.NaN, double.NaN, double.NaN);
        Assert.Equal("Zona della stazione: dati insufficienti: mancano i profili del modello in quella zona", DuctText.Zone(r, "2", T));
        Assert.Single(r.Open("70cm"));
        Assert.Empty(r.Open("2"));
    }

    [Fact]
    public void La_previsione_propria_diventa_la_base_una_volta_sola()
    {
        Assert.Equal("propria", VhfSettings.Parse("{}").TropoSource);
        var old = VhfSettings.Parse("{\"TropoSource\":\"media\",\"TropoDownload\":false}");      // file di una versione di prima
        Assert.Equal(("propria", false), (old.TropoSource, old.TropoDownload));                   // il no agli scaricamenti resta
        Assert.Equal("hepburn", VhfSettings.Parse("{\"TropoSource\":\"hepburn\"}").TropoSource);  // scelta a mano: non si tocca
        Assert.Equal("media", VhfSettings.Parse("{\"TropoSource\":\"media\",\"TropoOwnBase\":true}").TropoSource);
    }

    [Fact]
    public void Frequenza_piu_vicina_per_i_colori()
    {
        Assert.Equal(new[] { 0, 0, 1, 2, 3, 4 }, new[] { "6", "4", "2", "70cm", "23cm", "3cm" }.Select(b => OwnForecast.FreqIndex(DuctCheck.Mhz(b))));
        Assert.Equal(OwnForecast.FreqMHz, OwnForecast.Freqs[OwnForecast.Main]);
    }
}
