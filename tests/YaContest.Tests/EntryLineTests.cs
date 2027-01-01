// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Riga di inserimento: stazione nuova o correzione, campo che manca, RST del log, banda, call history, macro con la velocità.</summary>
public class EntryLineTests
{
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static StationInfo Me() => new() { Call = "IC8TEM", CqZone = 15, ItuZone = 28 };
    static ExchangeField F(string id, string kind, string? list = null, bool opt = false) => new() { Id = id, Kind = kind, List = list, Optional = opt };

    [Theory]
    [InlineData("DL1ABC", "DL1ABC", true)]
    [InlineData("DL1ABC", "dl1abd", true)]      // una lettera
    [InlineData("DL1BAC", "DL1ABC", true)]      // due scambiate
    [InlineData("DL1", "DL1ABC", true)]         // ancora a metà
    [InlineData("DL1?", "DL1ABC", true)]
    [InlineData("DL1ABC", "F/DL1ABC/P", true)]
    [InlineData("K1AR", "K1TO", false)]
    [InlineData("DL1ABC", "OK2XYZ", false)]
    [InlineData("", "DL1ABC", false)]
    public void Correzione_o_altra_stazione(string a, string b, bool same)
    {
        Assert.Equal(same, EntryLine.SameStation(a, b));
        Assert.Equal(same, EntryLine.SameStation(b, a));
    }

    [Fact]
    public void Clic_che_pulisce_la_riga()
    {
        Assert.True(EntryLine.IsOtherStation("DL1ABC", "OK2XYZ"));
        Assert.False(EntryLine.IsOtherStation("DL1ABC", "DL1ABD"));
        Assert.False(EntryLine.IsOtherStation("DL1ABC", "5NN"));    // parola sbagliata: lo scambio non si perde
        Assert.False(EntryLine.IsOtherStation("", "OK2XYZ"));
    }

    [Fact]
    public void Coda_il_nominativo_preso_lo_dice_una_volta()
    {
        var s = new CallStack(); s.Add("K1AX", 14085); s.Add("K1AR", 14085);
        Assert.False(s.Taken("K1AX"));
        Assert.True(s.Remove("K1AX")); Assert.True(s.Taken("K1AX")); Assert.False(s.Taken("K1AX"));
        Assert.Equal("K1AR", s.Next()); Assert.True(s.Taken("K1AR"));
    }

    [Fact]
    public void Campo_che_manca()
    {
        var f = new[] { F("rst", "rst"), F("nr", "serial"), F("name", "text", opt: true), F("sec", "section") };
        Assert.Equal(1, EntryLine.FirstMissing(f, new[] { "599", "", "", "" }));
        Assert.Equal(3, EntryLine.FirstMissing(f, new[] { "599", "12", null, " " }));
        Assert.Equal(-1, EntryLine.FirstMissing(f, new[] { "599", "12", "", "EMA" }));
    }

    [Theory]
    [InlineData("CQWWCW", Mode.CW, "599", "", "5NN 15")]
    [InlineData("CQWWCW", Mode.CW, "579", "", "579 15")]
    [InlineData("CQWWCW", Mode.CW, "579", "TN", "57N 15")]
    [InlineData("CQWWSSB", Mode.SSB, "59", "", "59 15")]
    [InlineData("CQWWSSB", Mode.SSB, "57", "", "57 15")]
    [InlineData("NAQPCW", Mode.CW, "579", "", null)]            // contest senza rapporto: resta com'è
    public void Si_trasmette_il_rapporto_del_log(string id, Mode m, string rst, string cut, string? want)
    {
        var e = new ScoringEngine(Def(id), Me(), SimWorld.Instance.Cty);
        Assert.Equal(want ?? e.SentExchangeCw(7, cut), EntryLine.SentExchange(e, 7, m, rst, cut, true));
    }

    [Theory]
    [InlineData(14025, "20")]
    [InlineData(7305, "40")]      // fuori di poco: la più vicina, non i 20 m
    [InlineData(3498, "80")]
    [InlineData(500000, "15")]    // lontana da tutte: l'ultima buona
    [InlineData(0, "15")]
    public void Banda_con_la_frequenza_fuori(double khz, string want) => Assert.Equal(want, EntryLine.BandFor(khz, "15"));

    static IReadOnlyDictionary<string, string> H(string cols, string row) => CallHistory.Parse("!!Order!!," + cols + "\n" + row).Lookup(row.Split(',')[0])!;

    [Fact]
    public void Call_history_colonne_di_N1MM()
    {
        // ARRL 160: la sezione è nella colonna Sect
        var a = new ScoringEngine(Def("ARRL160"), new StationInfo { Call = "K1ABC", Section = "EMA" }, SimWorld.Instance.Cty).FieldsFor("W1AW");
        Assert.Equal(new[] { "", "CT" }, EntryLine.HistoryValues(H("Call,Sect", "W1AW,ct"), a, SimWorld.Instance.Lists.IsValid));
        // WAG: il DOK è in Exch1
        var w = Def("WAG").Rcvd.Values.First(l => l.Any(f => f.Id == "dok"));
        Assert.Equal("F39", EntryLine.HistoryValues(H("Call,Name,Exch1", "DL1ABC,Hans,F39"), w)[w.FindIndex(f => f.Id == "dok")]);
        // Exch1 per un campo solo, mai nel nome; una sigla fuori elenco non si propone
        var two = new[] { F("name", "text"), F("nr", "text"), F("cat", "text") };
        Assert.Equal(new[] { "ED", "123", "" }, EntryLine.HistoryValues(H("Call,Name,Exch1", "K1ED,Ed,123"), two));
        Assert.Equal(new[] { "" }, EntryLine.HistoryValues(H("Call,Sect", "W1AW,ZZZ"), new[] { F("sec", "section", "arrl_sections") }, SimWorld.Instance.Lists.IsValid));
        Assert.Equal(new[] { "" }, EntryLine.HistoryValues(null, new[] { F("sec", "section") }));
        // QSO party: «TX» della call history non è la contea; NAQP: PQ è una voce dell'elenco scritta in un altro modo
        var tx = SimWorld.Instance.Defs.First(d => d.File == "QP_TX").Def.Rcvd.Values.First(l => l.Any(f => f.Kind == "qth")).Where(f => f.Kind == "qth").ToList();
        Assert.Equal(new[] { "" }, EntryLine.HistoryValues(H("Call,State", "K5TR,TX"), tx, SimWorld.Instance.Lists.IsValid));
        var naqp = SimWorld.Instance.Defs.First(d => d.File == "NAQPCW").Def.Rcvd.Values.First(l => l.Any(f => f.Kind == "qth")).Where(f => f.Kind == "qth").ToList();
        Assert.Equal(new[] { "PQ" }, EntryLine.HistoryValues(H("Call,State", "VE2XX,PQ"), naqp, SimWorld.Instance.Lists.IsValid));
    }

    [Fact]
    public void Zona_della_call_history_prima_di_cty()
    {
        var m = SimWorld.Instance.Cty.Lookup("K6XYZ")!;
        var h = H("Call,CqZone", "K6XYZ,4");
        Assert.Equal(4, EntryLine.ProposedZone("K6XYZ", true, m, h));
        Assert.Equal(m.ItuZone, EntryLine.ProposedZone("K6XYZ", false, m, h));
        Assert.Equal(m.CqZone, EntryLine.ProposedZone("K6XYZ", true, m, H("Call,CqZone", "K6XYZ,77")));
        Assert.Equal(0, EntryLine.ProposedZone("K6XYZ", true, null, null));
    }

    [Fact]
    public void Macro_che_cambia_velocita()
    {
        Assert.Equal(new[] { ("TU ", 0), ("IC8TEM", 4), (" TEST ", 0) }, CwSpeedSteps.Split("TU <<IC8TEM>> TEST "));
        // velocità cambiata a metà messaggio: il pezzo dopo parte da quella nuova
        Assert.Equal(32, CwSpeedSteps.Wpm(28, 4)); Assert.Equal(36, CwSpeedSteps.Wpm(32, 4)); Assert.Equal(60, CwSpeedSteps.Wpm(60, 2));
    }

    [Fact]
    public void Self_spot_in_split_sulla_frequenza_di_trasmissione()
    {
        Assert.Equal("DX 7060.5 IC8TEM CQ", DxCommands.Self(7180, 7060.5, "IC8TEM"));
        Assert.Equal("DX 7180.0 IC8TEM CQ", DxCommands.Self(7180, null, "IC8TEM"));
        Assert.Equal("DX 7180.0 DL1ABC", DxCommands.Spot(7180, "DL1ABC"));
    }

    [Fact]
    public async Task Cluster_caduto_il_comando_non_risulta_inviato()
    {
        using var never = new ClusterClient("127.0.0.1", 1, "IC8TEM");
        Assert.False(await never.SendAsync("DX 14025.0 DL1ABC"));
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        using var cl = new ClusterClient("127.0.0.1", ((IPEndPoint)l.LocalEndpoint).Port, "IC8TEM") { ReconnectDelay = TimeSpan.FromSeconds(30) };
        cl.Start();
        var srv = await l.AcceptTcpClientAsync();
        async Task<bool> Until(bool want) { for (int i = 0; i < 100; i++) { if (await cl.SendAsync("SH/DX") == want) return true; await Task.Delay(50); } return false; }
        Assert.True(await Until(true));
        srv.Dispose(); l.Stop();
        Assert.True(await Until(false));
    }

    [Theory]
    [InlineData(Mode.CW, 14025.3, false)] [InlineData(Mode.CW, 14025.4, true)] [InlineData(Mode.RTTY, 14024.6, true)]
    [InlineData(Mode.SSB, 14026.0, false)] [InlineData(Mode.SSB, 14026.2, true)] [InlineData(Mode.CW, 7025, true)]
    public void Frequenza_del_CQ_lasciata(Mode m, double now, bool moved) => Assert.Equal(moved, CqMove.Moved(14025, now, m));
}
