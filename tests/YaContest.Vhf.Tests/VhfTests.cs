using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using Xunit;
using YaContest.Vhf;
using YaContest.Vhf.Air;
using YaContest.Vhf.Dem;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf.Tests;

public class KstTests
{
    [Fact]
    public void Righe_del_protocollo()
    {
        var u = KstProtocol.Parse("UA0|2|9A2AA|Ivan|JN75AA|0|");
        Assert.Equal(KstFrameKind.UserList, u.Kind); Assert.Equal("9A2AA", u.User!.Call); Assert.Equal("JN75AA", u.User.Locator); Assert.False(u.User.Away);
        var c = KstProtocol.Parse("CH|2|1766275200|S51A|Joze|0|(IC8TEM) sked 144.370 cw?|IC8TEM|");
        Assert.Equal(KstFrameKind.Chat, c.Kind); Assert.Equal("S51A", c.Chat!.Call); Assert.Equal("IC8TEM", c.Chat.To); Assert.True(c.Chat.Direct);
        Assert.Contains("sked 144.370", c.Chat.Text);
        var all = KstProtocol.Parse("CH|2|1766275200|S51A|Joze|0|cq cq|0|");
        Assert.False(all.Chat!.Direct);
        Assert.Equal(KstFrameKind.KeepAlive, KstProtocol.Parse("CK").Kind);
        Assert.Equal(114, KstProtocol.Parse("LOGSTAT|114|").Status);
        Assert.Equal("UR6", "UR6"); Assert.Equal("OK1XX", KstProtocol.Parse("UR6|2|ok1xx|").Call);
    }

    [Fact]
    public void Messaggi_senza_barre()
    {
        Assert.Equal("MSG|2|0|a/b|0|", KstProtocol.Message(2, "a|b"));
        Assert.Equal("MSG|2|0|/cq S51A ciao|0|", KstProtocol.DirectMessage(2, "s51a", "ciao"));
        Assert.StartsWith("LOGINC|IC8TEM|x|2|YA|", KstProtocol.Login("ic8tem", "x", 2, "YA"));
        Assert.Equal(2, KstProtocol.RoomForBand("2")); Assert.Equal(1, KstProtocol.RoomForBand("6")); Assert.Equal(3, KstProtocol.RoomForBand("23cm"));
    }
}

public class AirTests
{
    [Fact]
    public void AirScout_andata_e_ritorno()
    {
        var b = AirScoutProtocol.SetPath("KST", "2", "IC8TEM", "JN70DS", "9A2AA", "JN75AA");
        var s = Encoding.ASCII.GetString(b, 0, b.Length - 1);
        Assert.Equal("ASSETPATH: \"KST\" \"AS\" \"1440000,IC8TEM,JN70DS,9A2AA,JN75AA\"", s);
        Assert.True(b[^1] >= 0x80);
        var reply = AirScoutProtocol.Build("ASNEAREST", "AS", "KST", "2026-12-20 22:10:00Z,IC8TEM,JN70DS,9A2AA,JN75AA,2,AZA123,M,12.5,100,1.2,RYR9,H,80,50,9.5");
        var n = AirScoutProtocol.ParseNearest(reply)!;
        Assert.Equal("9A2AA", n.DxCall); Assert.Equal(2, n.Planes.Count);
        Assert.Equal(100, n.Planes[0].Potential); Assert.Equal(9.5, n.Planes[1].Minutes);
        Assert.Null(AirScoutProtocol.ParseNearest(reply, "ALTRO"));
    }

    [Fact]
    public void Feed_VRS_e_URL()
    {
        var xml = "<?xml version=\"1.0\"?><VRSWebServerServerSettings><URL>https://example.org/VirtualRadar/AircraftList.json?ldv=%LASTDV%&amp;fSBnd=%MINLAT%</URL><Username>u</Username><Password>p</Password><UseGeoAlt>false</UseGeoAlt></VRSWebServerServerSettings>";
        var f = VrsFeed.Parse(xml)!;
        Assert.Equal("u", f.User); Assert.False(f.UseGeoAlt);
        var url = f.RequestUrl(40, 12, 45.5, 17);
        Assert.Equal("https://example.org/VirtualRadar/AircraftList.json?fSBnd=40&fNBnd=45.5&fWBnd=12&fEBnd=17", url);
        Assert.Equal("https://example.org", f.SafeHost);
    }

    [Fact]
    public void Formati_degli_aerei()
    {
        var v2 = AircraftParsers.ParseV2("{\"ac\":[{\"hex\":\"4ca1\",\"flight\":\"RYR1 \",\"lat\":42,\"lon\":15,\"alt_baro\":36000,\"gs\":450,\"track\":90},{\"hex\":\"x\",\"lat\":42,\"lon\":15,\"alt_baro\":\"ground\"}]}", DateTime.UtcNow);
        var a = Assert.Single(v2);
        Assert.Equal("RYR1", a.Flight); Assert.Equal(10972.8, a.AltM, 1); Assert.Equal(231.5, a.SpeedMs, 1);
        var os = AircraftParsers.ParseOpenSky("{\"states\":[[\"4ca1\",\"RYR1 \",\"IE\",1766275200,1766275200,15.0,42.0,11000.0,false,230.0,90.0,0,null,11100.0,null,false,0]]}");
        Assert.Equal(11100, Assert.Single(os).AltM);
        var vrs = AircraftParsers.ParseVrs("{\"acList\":[{\"Icao\":\"4CA1\",\"Call\":\"RYR1\",\"Lat\":42,\"Long\":15,\"Alt\":36000,\"GAlt\":36500,\"Spd\":450,\"Trak\":90,\"PosTime\":1766275200000}]}");
        Assert.Equal(36500 * 0.3048, Assert.Single(vrs).AltM, 1);
    }

    [Fact]
    public void Geometria_e_finestra()
    {
        var me = Geo.FromLocator("JN70DS"); var dx = Geo.FromLocator("JN75AA");
        var mid = Geo.Destination(me, Geo.Bearing(me, dx), Geo.Km(me, dx) / 2);
        var (cross, along) = Geo.Track(me, dx, mid);
        Assert.True(Math.Abs(cross) < 0.5); Assert.Equal(Geo.Km(me, dx) / 2, along, 0);
        Assert.InRange(Geo.Horizon(10000), 400, 420);
        // aereo che attraversa il percorso a metà, perpendicolare, a 11 km: finestra entro pochi minuti
        var brg = Geo.Bearing(me, dx);
        var start = Geo.Destination(mid, brg + 90, 30);
        var plane = new Aircraft("x", "TEST1", "", start.Lat, start.Lon, 11000, 230, (brg + 270) % 360, DateTime.UtcNow);
        var w = Assert.Single(Scatter.Windows(me, dx, new[] { plane }, DateTime.UtcNow));
        Assert.True(w.CrossKm < 3); Assert.InRange(w.Seconds, 150, 260);
        // aereo basso e lento: scartato
        Assert.Empty(Scatter.Windows(me, dx, new[] { plane with { AltM = 500 } }, DateTime.UtcNow));
        Assert.Contains("TEST1", Scatter.KstText(w, "144"));

        // terreno: sempre coperto = nessuna finestra; coperto fino a metà = comincia da lì; coperto nel mezzo = due finestre
        var now = plane.SeenUtc;
        List<ScatterWindow> Los(Func<double, bool> clear)
        {
            var from = new GeoPoint(plane.Lat, plane.Lon);
            return Scatter.Windows(me, dx, new[] { plane }, now, new ScatterOptions { LineOfSight = (_, pos, _) => clear(Geo.Km(from, pos) * 1000 / plane.SpeedMs) });
        }
        Assert.Empty(Los(_ => false));
        var full = Assert.Single(Los(_ => true));
        double a = (full.StartUtc - now).TotalSeconds, len = full.Seconds;
        Assert.True(len > 60);
        var half = Assert.Single(Los(s => s >= a + len / 2));
        Assert.InRange((half.StartUtc - now).TotalSeconds, a + len / 2 - 1, a + len / 2 + 11);
        var two = Los(s => s < a + len / 3 || s > a + 2 * len / 3);
        Assert.Equal(2, two.Count);
        Assert.True(two[0].EndUtc < two[1].StartUtc);
    }
}

public class DemTests
{
    /// <summary>GeoTIFF minimo come quelli Copernicus: float32, una tessera, DEFLATE, predittore 3.</summary>
    internal static byte[] Tiff(int n, Func<int, int, float> h, int rows = -1)
    {
        var raw = new byte[n * n * 4];
        for (int r = 0; r < n; r++)
        {
            var row = new byte[n * 4];
            for (int c = 0; c < n; c++) BinaryPrimitives.WriteSingleLittleEndian(row.AsSpan(c * 4), h(r, c));
            // piani di byte (prima il più significativo), poi differenze orizzontali
            var planes = new byte[n * 4];
            for (int c = 0; c < n; c++) for (int b = 0; b < 4; b++) planes[(4 - b - 1) * n + c] = row[c * 4 + b];
            for (int i = planes.Length - 1; i > 0; i--) planes[i] = (byte)(planes[i] - planes[i - 1]);
            planes.CopyTo(raw, r * n * 4);
        }
        var ms = new MemoryStream(); using (var z = new ZLibStream(ms, CompressionLevel.Fastest, true)) z.Write(raw, 0, rows < 0 ? raw.Length : rows * n * 4);
        var data = ms.ToArray();
        var o = new MemoryStream(); var w = new BinaryWriter(o);
        w.Write((byte)'I'); w.Write((byte)'I'); w.Write((ushort)42); w.Write(8u);
        var tags = new List<(ushort Tag, ushort Type, uint Count, uint Val)>();
        int ntags = 13, ifdSize = 2 + ntags * 12 + 4;
        uint extra = (uint)(8 + ifdSize), scaleOff = extra, tieOff = scaleOff + 24, dataOff = tieOff + 48;
        tags.Add((256, 4, 1, (uint)n)); tags.Add((257, 4, 1, (uint)n)); tags.Add((258, 3, 1, 32)); tags.Add((259, 3, 1, 8));
        tags.Add((317, 3, 1, 3)); tags.Add((322, 4, 1, (uint)n)); tags.Add((323, 4, 1, (uint)n)); tags.Add((324, 4, 1, dataOff));
        tags.Add((325, 4, 1, (uint)data.Length)); tags.Add((339, 3, 1, 3)); tags.Add((277, 3, 1, 1));
        tags.Add((33550, 12, 3, scaleOff)); tags.Add((33922, 12, 6, tieOff));
        w.Write((ushort)ntags);
        foreach (var t in tags.OrderBy(t => t.Tag)) { w.Write(t.Tag); w.Write(t.Type); w.Write(t.Count); w.Write(t.Val); }
        w.Write(0u);
        double step = 1.0 / n;
        w.Write(step); w.Write(step); w.Write(0.0);
        w.Write(0.0); w.Write(0.0); w.Write(0.0); w.Write(14.0); w.Write(42.0); w.Write(0.0);
        w.Write(data);
        return o.ToArray();
    }

    [Fact]
    public void Tessera_GeoTIFF_con_predittore()
    {
        var t = DemTile.FromGeoTiff(Tiff(64, (r, c) => 100 + r * 10 + c));
        Assert.Equal(64, t.Width);
        Assert.Equal(100, t.At(42.0 - 0.5 / 64, 14.0 + 0.5 / 64));            // angolo nord-ovest
        Assert.Equal(100 + 63 * 10 + 63, t.At(41.0 + 0.5 / 64, 15.0 - 0.5 / 64));
        var p = Path.Combine(Path.GetTempPath(), "dem-test-" + Guid.NewGuid() + ".q16");
        t.Save(p); var u = DemTile.Load(p)!; File.Delete(p);
        Assert.Equal(t.At(41.5, 14.5), u.At(41.5, 14.5));
    }

    /// <summary>Zona 41N 14E con una fascia alta 3000 m nel mezzo.</summary>
    internal static DemTile Wall() => DemTile.FromGeoTiff(Tiff(120, (r, c) => c is > 55 and < 65 ? 3000 : 0));

    [Fact]
    public void Linea_di_vista_su_un_monte()
    {
        var dir = Path.Combine(Path.GetTempPath(), "dem-los-" + Guid.NewGuid());
        var dem = new CopernicusDem(dir);
        // un "monte" di 3000 m in una fascia a metà della tessera
        Wall().Save(Path.Combine(dir, CopernicusDem.TileName(41, 14, false) + ".q16"));
        var st = new GeoPoint(41.5, 14.05);
        Assert.False(dem.LineOfSight(st, 10, new GeoPoint(41.5, 14.95), 1000));   // aereo basso dietro il monte
        Assert.True(dem.LineOfSight(st, 10, new GeoPoint(41.5, 14.95), 12000));   // aereo alto
        Assert.True(dem.LineOfSight(st, 10, new GeoPoint(41.5, 14.3), 1000));     // davanti al monte
        // l'orizzonte a 360° dice le stesse cose: chiuso verso il monte, aperto dalle altre parti
        var s = dem.Station(st, 10);
        Assert.InRange(s.Horizon[90], 4, 6); Assert.InRange(s.Horizon[270], -0.5, 0);
        Assert.False(s.Sees(new GeoPoint(41.5, 14.95), 1000, 4.0 / 3)); Assert.True(s.Sees(new GeoPoint(41.5, 14.95), 12000, 4.0 / 3));
        Assert.True(s.Sees(new GeoPoint(41.5, 13), 5000, 4.0 / 3));
        Directory.Delete(dir, true);
        Assert.Equal("Copernicus_DSM_COG_30_S05_00_W003_00_DEM", CopernicusDem.TileName(-5, -3, false));
    }
}

public class LinkTests
{
    [Fact]
    public void Lavorati_per_banda()
    {
        var l = new MainLink(1);
        l.Handle("{\"t\":\"hello\",\"myCall\":\"IC8TEM\",\"myLoc\":\"JN70DS\",\"band\":\"2\",\"qsos\":[{\"call\":\"9A2AA/P\",\"loc\":\"JN75AA\",\"band\":\"2\"}]}");
        Assert.True(l.Worked("9A2AA")); Assert.False(l.Worked("9A2AA", "70cm"));
        l.Handle("{\"t\":\"qso\",\"call\":\"S51A\",\"loc\":\"JN76AA\",\"band\":\"70cm\"}");
        l.Handle("{\"t\":\"band\",\"band\":\"70cm\"}");
        Assert.True(l.Worked("S51A")); Assert.False(l.Worked("9A2AA"));
        Assert.Equal("9A2AA", MainLink.Base("9A/9A2AA/P"));
    }
}

/// <summary>Righe vere del server ON4KST (telnet 23000), dai casi di prova di NBMODES-IC8TEM.</summary>
public class KstTelnetTests
{
    static readonly DateTime Now = new(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Messaggi()
    {
        var m = KstTelnetParser.ParseMessage("1056 IC8TEM  Costy> 105515 -3 10.6 1488 &  CQ DM5KM JO43      DL", Now)!;
        Assert.Equal("IC8TEM", m.Call); Assert.Equal("Costy", m.Name); Assert.False(m.Direct);
        Assert.StartsWith("105515", m.Text); Assert.Equal(10, m.TimeUtc.Hour); Assert.Equal(56, m.TimeUtc.Minute);
        var d = KstTelnetParser.ParseMessage("1056Z DM5KM Klaus> (IC8TEM) pse sked 50.280 now", Now)!;
        Assert.Equal("DM5KM", d.Call); Assert.Equal("IC8TEM", d.To); Assert.True(d.Direct); Assert.EndsWith("pse sked 50.280 now", d.Text);
        Assert.Equal("hello", KstTelnetParser.ParseMessage("IK7XYZ: hello", Now)!.Text);
        Assert.Equal("IK7XYZ", KstTelnetParser.ParseMessage("1421 IK7XYZ Ciao a tutti", Now)!.Call);
        Assert.True(KstTelnetParser.IsPrompt("1056 IC8TEM  50/70 MHz chat>"));
        Assert.False(KstTelnetParser.IsPrompt("1056 IC8TEM  Costy> 50280:"));
        Assert.Null(KstTelnetParser.ParseMessage("50/70 MHz.............1", Now));
        Assert.Null(KstTelnetParser.ParseMessage("Your choice           :", Now));
    }

    [Fact]
    public void Utenti()
    {
        var u = KstTelnetParser.ParseUser("(G4RGK)          IO91NO Dave")!;
        Assert.Equal("G4RGK", u.Call); Assert.Equal("IO91NO", u.Locator); Assert.Equal("Dave", u.Name); Assert.True(u.Away);
        Assert.False(KstTelnetParser.ParseUser("PA2RU            JO32LT René")!.Away);
        Assert.Null(KstTelnetParser.ParseUser("1056 IC8TEM  Costy> JN70 test"));
    }
}
