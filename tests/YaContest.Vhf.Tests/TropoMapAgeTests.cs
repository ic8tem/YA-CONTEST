// YA-CONTEST — GPL-3.0-or-later
// Mappe tropo: corsa vera delle mappe prese da LIVETROPOVHF, età dei dati letti dal disco, orizzonte di 72 ore, percorsi
// coperti solo in parte, ora scelta nella tabella. I casi vengono dai siti veri del 2/1/2027.
using System.Net;
using Xunit;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tools;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tests;

public class TropoMapAgeTests
{
    static DateTime U(int d, int h, int m = 0) => new(2027, 1, d, h, m, 0, DateTimeKind.Utc);

    [Fact]
    public void L_ora_dello_scaricamento_non_dice_la_corsa()
    {
        // 2/1/2027 alle 03:33 UTC: F5LEN mostrava ancora la mappa prodotta alle 18:45 del giorno prima (corsa delle 12).
        // Dall'ora del file si leggeva la corsa delle 18, cioè sei ore di errore su ogni mappa.
        Assert.Equal(U(1, 12), TropoSources.EstimateRun("f5len", U(1, 18, 45)));
        Assert.Equal(U(1, 18), TropoSources.EstimateRun("f5len", U(2, 3, 33)));
        // Hepburn esce verso le 17:50: scaricata alle 16:30 è ancora quella di ieri, ma dall'ora del file pareva di oggi
        Assert.Equal(U(2, 12), TropoSources.EstimateRun("hepburn", U(2, 16, 30)));
        Assert.Null(TropoIndex.HepburnRunAt(U(2, 16, 30)));
        Assert.Equal(U(1, 12), TropoIndex.HepburnRunAt(U(2, 15, 59)));
        Assert.Equal(U(2, 12), TropoIndex.HepburnRunAt(U(2, 18, 30)));
        Assert.Equal(U(1, 12), TropoIndex.HepburnRunAt(U(2, 0, 5)));
    }

    [Fact]
    public void L_orizzonte_si_conta_da_adesso()
    {
        var now = U(2, 16); var run = U(1, 12);                                // corsa di 28 ore fa, la più nuova che Hepburn ha alle 16
        Assert.True(TropoIndex.Useful(run.AddHours(96), now, 72));             // prima si fermava a +78 dalla corsa: 50 ore da adesso
        Assert.True(TropoIndex.Useful(now.AddHours(78), now, 72));
        Assert.False(TropoIndex.Useful(run.AddHours(108), now, 72));
        Assert.False(TropoIndex.Useful(run.AddHours(24), now, 72));            // passata da 4 ore
        Assert.True(TropoIndex.Useful(run.AddHours(27), now, 72));
    }

    static (int w, int h, int stride, byte[] px, bool rgba) Empty() => (0, 0, 0, Array.Empty<byte>(), true);

    sealed class Head(Func<string, (long, DateTime)?> f) : HttpMessageHandler
    {
        public readonly List<string> Asked = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage q, CancellationToken ct)
        {
            Asked.Add(q.Method + " " + q.RequestUri);
            if (f(q.RequestUri!.ToString()) is not { } x) throw new HttpRequestException("linea caduta");
            var c = new ByteArrayContent(Array.Empty<byte>()); c.Headers.ContentLength = x.Item1; c.Headers.LastModified = x.Item2;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = c });
        }
    }

    [Fact]
    public async Task Da_LIVETROPOVHF_si_usano_solo_le_mappe_di_cui_si_sa_l_ora()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhf-eta-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            foreach (var h in new[] { 6, 24 }) File.WriteAllBytes(Path.Combine(dir, $"tropo_f5_eu_{h:000}.png"), new byte[10]);
            var made = DateTime.UtcNow.AddHours(-9);
            TropoIndex Idx() => new() { RegionEnabled = r => r.Key == "f5_eu", Calibrations = new() };   // senza taratura le immagini non si leggono: qui conta cosa si chiede
            // il sito ha una mappa diversa, o non risponde, o non si può chiedere: niente
            var other = new Head(_ => (11, made)); using var h1 = new HttpClient(other);
            Assert.Equal((false, false), await Idx().LoadLiveTropoAsync(dir, 72, h1, CancellationToken.None));
            Assert.Equal("HEAD https://tropo.f5len.org/wp-content/tools/Tropo/maps/06.png", Assert.Single(other.Asked));   // una sola intestazione
            using var h2 = new HttpClient(new Head(_ => null));
            Assert.Equal((false, false), await Idx().LoadLiveTropoAsync(dir, 72, h2, CancellationToken.None));
            Assert.Equal((false, false), await Idx().LoadLiveTropoAsync(dir, 72, null!, CancellationToken.None));
            Assert.Equal((false, false), await Idx().LoadLiveTropoAsync(Path.Combine(dir, "manca"), 72, null!, CancellationToken.None));
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void Dati_dal_disco_restano_vecchi_come_sono()
    {
        var idx = new TropoIndex(); var when = DateTime.UtcNow.AddHours(-5.5);
        idx.SetRasters(Array.Empty<TropoRaster>(), when);
        Assert.Equal(when, idx.LastUpdateUtc);                                  // fra mezz'ora si riscaricano, non fra sei ore
    }

    [Fact]
    public void Percorso_coperto_per_meno_di_meta_non_ha_valore()
    {
        var me = new GeoPoint(41, 14); var t = U(3, 9);
        // dati solo nei primi 300 km, indice 6: su 1000 km non è «indice 6 verso quel paese»
        TropoCell C(double known, double km) => TropoOutlook.Along((la, lo) => Geo.Km(me, new GeoPoint(la, lo)) <= known + 1 ? 6 : double.NaN, me, 90, km, t);
        Assert.False(C(300, 1000).HasData);
        Assert.True(double.IsNaN(C(300, 1000).Mean));
        Assert.Equal(0, C(300, 1000).ReachKm);
        Assert.Equal(6, C(600, 1000).Mean, 6);
        Assert.Equal(600, C(600, 1000).ReachKm, 6);
        Assert.False(C(0, 1000).HasData);
        // buco di oltre 100 km in mezzo: «aperto fino a» si ferma prima del buco
        var hole = TropoOutlook.Along((la, lo) => Geo.Km(me, new GeoPoint(la, lo)) is > 210 and < 390 ? double.NaN : 6, me, 90, 1000, t);
        Assert.Equal(200, hole.ReachKm, 6);
        Assert.True(hole.HasData);
    }

    [Fact]
    public void L_ora_scelta_resta_la_stessa_quando_l_elenco_avanza()
    {
        List<DateTime> b = TropoOutlook.Steps(U(3, 12, 10)), c = TropoOutlook.Steps(U(3, 15, 10));
        Assert.Equal(0, VhfTools.KeepStep(null, c));                            // «adesso» resta «adesso»
        Assert.Equal(U(3, 18), b[VhfTools.KeepStep(U(3, 15), b)]);              // 15Z scelta alle 9: alle 12 l'elenco ha 12 e 18
        Assert.Equal(U(4, 9), c[VhfTools.KeepStep(U(4, 9), c)]);
        Assert.Equal(0, VhfTools.KeepStep(U(3, 9), c));                         // passata
        Assert.Equal(0, VhfTools.KeepStep(U(3, 9), new List<DateTime>()));
    }
}
