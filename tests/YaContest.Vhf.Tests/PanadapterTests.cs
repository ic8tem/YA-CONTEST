using System.Text.Json;
using Xunit;
using YaContest.Core.Net;
using YaContest.Panadapter;
using YaContest.Sdr;
using YaContest.Vhf;

namespace YaContest.Vhf.Tests;

/// <summary>Panadapter nel modulo VHF: messaggi del collegamento, regola dell'IC-7610 e etichette.</summary>
public class PanadapterLinkTests
{
    [Fact]
    public void Richiesta_e_risposta_per_l_SDR()
    {
        var claim = VhfLinkMsg.Serialize(new VhfLinkSdrClaim { Source = VhfLinkRig.SourceIc7610 });
        Assert.Equal("sdrclaim", VhfLinkMsg.Kind(claim));
        Assert.Equal("ic7610", VhfLinkMsg.Parse<VhfLinkSdrClaim>(claim)!.Source);

        var grant = VhfLinkMsg.Serialize(new VhfLinkSdrGrant { Ok = false, Source = "sdrplay", Reason = "YA-CONTEST tiene l'SDR" });
        Assert.Equal("sdrgrant", VhfLinkMsg.Kind(grant));
        var g = VhfLinkMsg.Parse<VhfLinkSdrGrant>(grant)!;
        Assert.False(g.Ok); Assert.Equal("sdrplay", g.Source); Assert.Equal("YA-CONTEST tiene l'SDR", g.Reason);

        Assert.Equal("sdrrevoke", VhfLinkMsg.Kind(VhfLinkMsg.Serialize(new VhfLinkSdrRevoke { Reason = "x" })));
        // righe rotte o senza tipo: nessuna eccezione
        Assert.Null(VhfLinkMsg.Kind("{rotto"));
        Assert.Null(VhfLinkMsg.Kind("[1,2]"));
        Assert.Null(VhfLinkMsg.Parse<VhfLinkSdrGrant>("non json"));
        // campi sconosciuti (versioni future) ignorati
        Assert.True(VhfLinkMsg.Parse<VhfLinkSdrGrant>("{\"t\":\"sdrgrant\",\"ok\":true,\"source\":\"sdrplay\",\"futuro\":[1]}")!.Ok);
    }

    [Fact]
    public void Il_modulo_riceve_concessione_revoca_e_stato_della_radio()
    {
        using var link = new MainLink(1);
        VhfLinkSdrGrant? got = null; string? revoked = null; VhfLinkRig? rig = null; int changed = 0;
        link.SdrGrant += g => got = g; link.SdrRevoke += r => revoked = r; link.RigChanged += r => rig = r; link.Changed += () => changed++;

        link.Handle(VhfLinkMsg.Serialize(new VhfLinkSdrGrant { Ok = true, Source = "ic7610" }));
        Assert.True(got!.Ok); Assert.Equal("ic7610", got.Source);
        link.Handle("{\"t\":\"sdrrevoke\",\"reason\":\"YA-CONTEST ha riaperto il panadapter\"}");
        Assert.Equal("YA-CONTEST ha riaperto il panadapter", revoked);

        var r = new VhfLinkRig
        {
            FreqKHz = 144300, TxKHz = 144305, Split = true, Band = "2", Source = "ic7610",
            RigXvtr = new VhfLinkXvtr { On = true, LoMHz = 116 }, SdrXvtr = new VhfLinkXvtr { On = true, LoMHz = 116 }, IcomOffsetHz = 1500, Owner = "vhf",
        };
        link.Handle(VhfLinkMsg.Serialize(r));
        Assert.NotNull(rig);
        Assert.Equal(144305, link.Rig!.TxKHz); Assert.True(link.Rig.RigXvtr.On); Assert.Equal(116, link.Rig.RigXvtr.LoMHz); Assert.Equal("vhf", link.Rig.Owner);
        // i messaggi del panadapter non ridisegnano chat e utenti; un tipo sconosciuto si ignora
        link.Handle("{\"t\":\"tipo-del-futuro\",\"x\":1}");
        Assert.Equal(0, changed);
    }

    [Fact]
    public void Etichette_dal_principale_e_skimmer_verso_il_principale()
    {
        var ps = new VhfLinkPanSpots { Band = "2" };
        ps.Spots.Add(new VhfLinkPanSpot { FreqKHz = 144300, Call = "S51DX", Spotter = "IK3QAR", Status = "molt.", WidthKHz = 2.4, TimeUtc = DateTime.UtcNow });
        ps.Spots.Add(new VhfLinkPanSpot { FreqKHz = 144370, Call = "9A2AA", Spotter = "ON4KST JN95", Kst = true, Text = "QRV 144.370", Status = "nuovo" });
        ps.Spots.Add(new VhfLinkPanSpot { FreqKHz = 144412.5, Call = "IQ8BB/B", Spotter = "SKM JN70MF", Source = "beacon", Status = "beacon" });
        ps.Spots.Add(new VhfLinkPanSpot { FreqKHz = 145500, Call = "IK1ABC", Source = "skim" });
        var line = VhfLinkMsg.Serialize(ps);

        using var link = new MainLink(1);
        int n = 0; link.PanSpotsChanged += () => n++;
        link.Handle(line);
        Assert.Equal(1, n);
        Assert.Equal(4, link.PanSpots.Spots.Count);

        var l = VhfPanadapter.ToLabels(link.PanSpots, 144000, 144500);
        Assert.Equal(3, l.Count);   // 145,500 fuori dalla banda ricevuta
        Assert.Equal("molt.", l.Single(x => x.Call == "S51DX").Status); Assert.Equal(2.4, l.Single(x => x.Call == "S51DX").WidthKHz);
        Assert.True(l.Single(x => x.Call == "9A2AA").Kst);
        Assert.Equal("QRV 144.370", l.Single(x => x.Call == "9A2AA").Text);
        var b = l.Single(x => x.Call == "IQ8BB/B");
        Assert.True(b.IsBeacon); Assert.True(b.IsSkimmer);

        // nominativo dello skimmer del modulo: frequenza vera, beacon, decodifica ripetuta
        var sk = VhfLinkMsg.Serialize(new VhfLinkSkimSpot { Call = "OE3XYZ", Loc = "JN88EF", FreqKHz = 144287.4, Wpm = 30, SnrDb = 18, Repeated = false });
        Assert.Equal("skimspot", VhfLinkMsg.Kind(sk));
        using var d = JsonDocument.Parse(sk);
        var back = VhfLinkMsg.Parse<VhfLinkSkimSpot>(d.RootElement)!;
        Assert.Equal("OE3XYZ", back.Call); Assert.Equal(144287.4, back.FreqKHz); Assert.False(back.Repeated); Assert.False(back.Beacon);
        // clic su un'etichetta e QSY
        Assert.Equal("gospot", VhfLinkMsg.Kind(VhfLinkMsg.Serialize(new VhfLinkGoSpot { Call = "S51DX", FreqKHz = 144300 })));
        Assert.Equal("splittx", VhfLinkMsg.Kind(VhfLinkMsg.Serialize(new VhfLinkFreq { T = "splittx", FreqKHz = 144305 })));
    }
}

public class PanadapterHandshakeTests
{
    [Fact]
    public async Task Prestito_dell_SDR_sul_collegamento_vero()
    {
        int port = 12900 + Random.Shared.Next(0, 90);
        using var server = new VhfLinkServer(() => new VhfLinkHello { MyCall = "IC8TEM" }, port);
        var cmds = new System.Collections.Concurrent.ConcurrentQueue<(string T, JsonElement E)>();
        var dropped = new TaskCompletionSource();
        server.Command += (t, e) => cmds.Enqueue((t, e));
        server.ClientDropped += () => dropped.TrySetResult();
        server.Start();

        var link = new MainLink(port);
        var grant = new TaskCompletionSource<VhfLinkSdrGrant>();
        var revoke = new TaskCompletionSource<string>();
        link.SdrGrant += g => grant.TrySetResult(g);
        link.SdrRevoke += r => revoke.TrySetResult(r);
        Assert.True(await link.ConnectAsync());
        for (int i = 0; i < 50 && server.Clients == 0; i++) await Task.Delay(20);

        // il modulo chiede l'SDR, il principale lo concede, poi lo rivuole
        link.ClaimSdr(VhfLinkRig.SourceSdrplay);
        for (int i = 0; i < 100 && cmds.IsEmpty; i++) await Task.Delay(20);
        Assert.True(cmds.TryDequeue(out var c));
        Assert.Equal("sdrclaim", c.T);
        Assert.Equal("sdrplay", VhfLinkMsg.Parse<VhfLinkSdrClaim>(c.E)!.Source);
        server.Send(new VhfLinkSdrGrant { Ok = true, Source = "sdrplay" });
        var g = await grant.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(g.Ok);
        server.Send(new VhfLinkSdrRevoke { Reason = "di nuovo al principale" });
        Assert.Equal("di nuovo al principale", await revoke.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        link.ReleaseSdr();
        link.Qsy(144300.5);
        for (int i = 0; i < 100 && cmds.Count < 2; i++) await Task.Delay(20);
        Assert.Equal(new[] { "sdrrelease", "qsy" }, cmds.Select(x => x.T).ToArray());
        Assert.Equal(144300.5, cmds.Last().E.GetProperty("freqKHz").GetDouble());

        // modulo chiuso: il principale lo sa (e l'SDR in prestito torna libero)
        link.Dispose();
        await dropped.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(0, server.Clients);
    }
}

public class Ic7610RangeTests
{
    static readonly Transverter Lo116 = new(true, 116e6);

    [Fact]
    public void HF_e_6_m_senza_transverter_vanno_bene()
    {
        Assert.Null(Ic7610Range.Warning(14025, Transverter.None));
        Assert.Null(Ic7610Range.Warning(50150, Transverter.None));
        Assert.Null(Ic7610Range.Warning(0, Transverter.None));   // radio non ancora letta
    }

    [Fact]
    public void Sopra_i_50_MHz_senza_transverter_avviso()
    {
        var w = Ic7610Range.Warning(144300, Transverter.None);
        Assert.Equal("IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda 2 m", w);
        Assert.Contains("banda 4 m", Ic7610Range.Warning(70200, Transverter.None));
        Assert.Contains("banda 70cm", Ic7610Range.Warning(432200, Transverter.None));
        Assert.Contains("banda 23cm", Ic7610Range.Warning(1296200, Transverter.None));
    }

    [Fact]
    public void Con_il_transverter_la_scala_e_vera_e_i_clic_tornano_sulla_IF()
    {
        Assert.Null(Ic7610Range.Warning(144300, Lo116));
        Assert.Equal(28_300_000 + 1500, Ic7610Range.CenterHz(144300, Lo116, 1500));
        // oscillatore sopra: RF = LO − IF
        var inv = new Transverter(true, 172e6, true);
        Assert.Null(Ic7610Range.Warning(144300, inv));
        Assert.Equal(27_700_000, Ic7610Range.CenterHz(144300, inv, 0));
        // il transverter da 2 m non porta i 70 cm nella copertura della radio
        var w = Ic7610Range.Warning(432200, Lo116);
        Assert.StartsWith("IC-7610 sopra i 50 MHz: serve il transverter", w);
        Assert.Contains("banda 70cm", w);
        // transverter acceso in HF: IF negativa, la scala sarebbe falsa
        Assert.Contains("non serve sulla banda 20 m", Ic7610Range.Warning(14025, Lo116));
    }

    [Fact]
    public void Il_motore_del_modulo_usa_il_transverter_della_radio_per_l_IC_7610()
    {
        using var e = new PanadapterEngine();
        var rig = new VhfLinkRig { FreqKHz = 144300, Source = VhfLinkRig.SourceIc7610, RigXvtr = new VhfLinkXvtr { On = true, LoMHz = 116 }, SdrXvtr = new VhfLinkXvtr() };
        e.Follow(rig);   // nessun dispositivo aperto: solo lo stato
        Assert.Null(e.ScaleWarning);
        Assert.Equal(144300, e.IfToRfKHz(28_300_000), 6);   // scala = IF + oscillatore
        Assert.Equal(28_310_000, e.RfToIfHz(144310), 6);     // clic riportato sulla IF
        rig.RigXvtr.On = false;
        e.Follow(rig);
        Assert.Contains("banda 2 m", e.ScaleWarning);
        // SDRplay: la regola dell'IC-7610 non vale, conta il transverter dell'SDR
        rig.Source = VhfLinkRig.SourceSdrplay; rig.SdrXvtr = new VhfLinkXvtr { On = true, LoMHz = 116 };
        e.Follow(rig);
        Assert.Null(e.ScaleWarning);
        Assert.Equal(144300, e.IfToRfKHz(28_300_000), 6);
    }

    [Fact]
    public void Motore_con_SDR_simulato_righe_e_ricentraggio()
    {
        Environment.SetEnvironmentVariable("YA_FAKE_SDR", "1");
        try
        {
            using var e = new PanadapterEngine();
            var rig = new VhfLinkRig { FreqKHz = 144300, Source = VhfLinkRig.SourceSdrplay, SdrXvtr = new VhfLinkXvtr { On = true, LoMHz = 116 }, SdrLoLock = true };
            var rows = 0; double center = 0;
            e.Row += (r, c, rate) => { Interlocked.Increment(ref rows); center = c; };
            Assert.True(e.Open(rig, out var err), err);
            for (int i = 0; i < 40 && Volatile.Read(ref rows) < 2; i++) Thread.Sleep(100);
            Assert.True(rows >= 2);
            Assert.InRange(center, 28_300_000, 28_350_000);   // centro sulla IF, a lato della frequenza
            // QSY di 200 kHz: fuori dalla banda ricevuta (192 kS/s), l'SDR si ricentra
            e.Follow(new VhfLinkRig { FreqKHz = 144500, Source = VhfLinkRig.SourceSdrplay, SdrXvtr = rig.SdrXvtr, SdrLoLock = true });
            int before = Volatile.Read(ref rows);
            for (int i = 0; i < 40 && Volatile.Read(ref rows) < before + 2; i++) Thread.Sleep(100);
            Assert.InRange(center, 28_500_000, 28_550_000);
            e.Close();
            Assert.False(e.Running);
        }
        finally { Environment.SetEnvironmentVariable("YA_FAKE_SDR", null); }
    }
}
