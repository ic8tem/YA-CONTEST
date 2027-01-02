// YA-CONTEST — GPL-3.0-or-later
// QSO che arrivano da WSJT-X: ammissione al contest, «570007 JO22DB», operatore, modo vero e propagazione nell'ADIF; EME senza limiti di distanza.
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class WsjtxContestTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ScoringEngine E(string id) => new(ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json"))), new StationInfo { Call = "IK8ABC", Locator = "JN70CN" }, Cty);
    static readonly DateTime T = new(2027, 1, 3, 11, 0, 0, DateTimeKind.Utc);
    static WsjtxQsoLogged M(string mode, double mhz, string call = "DL1ABC") => new("WSJT-X")
    { TimeOff = T, DxCall = call, DxGrid = "JO62", TxFrequencyHz = (ulong)Math.Round(mhz * 1e6), Mode = mode, ReportSent = "-05", ReportReceived = "-11" };
    static Qso B(ScoringEngine e, WsjtxQsoLogged m, int next = 1, string op = "IK8ABC") => WsjtxContest.Build(m, e, m.TxFrequencyHz / 1000.0, "2", op, _ => next);
    static string? No(string id, string mode, double mhz, DateTime? t = null) { var e = E(id); var m = M(mode, mhz) with { TimeOff = t ?? T }; return WsjtxContest.Refused(e, B(e, m), mode); }

    [Theory]
    [InlineData("ROMAGNAVHF", "FT8", 144.174)]
    [InlineData("ROMAGNAVHF", "MSK144", 144.360)]
    [InlineData("ROMAGNAVHF", "Q65", 1296.1)]
    [InlineData("IAC", "FT8", 144.174)]           // digitali solo a 50 MHz
    [InlineData("CQWWCW", "FT8", 14.074)]
    [InlineData("WWDIGI", "RTTY", 14.085)]
    [InlineData("ARRLRTTY", "Q65", 14.085)]       // «DIGI» generico non passa per RTTY
    [InlineData("WWDIGI", "JT65", 14.076)]
    [InlineData("WFD", "FT8", 14.074)]
    public void Il_contest_non_lo_ammette_e_il_QSO_resta_fuori(string id, string mode, double mhz) => Assert.NotNull(No(id, mode, mhz));

    [Theory]
    [InlineData("IAC", "MSK144", 50.280)]
    [InlineData("WWDIGI", "FT8", 14.074)]
    [InlineData("WWDIGI", "FT4", 14.080)]
    [InlineData("ARRLRTTY", "RTTY", 14.085)]
    [InlineData("ARRLEME", "Q65", 1296.1)]
    [InlineData("RSGBMGM", "JT65", 50.3)]
    [InlineData("OKACTMGM", "Q65", 144.1)]
    [InlineData("STATION", "FT8", 144.174)]
    [InlineData("STATION", "Q65", 144.12)]
    [InlineData("DXPEDITION", "JT65", 14.076)]
    [InlineData("EDRJULI", "FT8", 144.174)]
    public void Il_contest_lo_ammette_e_niente_cambia(string id, string mode, double mhz) => Assert.Null(No(id, mode, mhz));

    [Fact]
    public void Il_divieto_puo_dipendere_dallora()
    {
        Assert.NotNull(No("NAC", "FT8", 144.174, new DateTime(2027, 1, 5, 18, 30, 0, DateTimeKind.Utc)));
        Assert.Null(No("NAC", "FT8", 144.174, new DateTime(2027, 1, 5, 20, 30, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Ogni_contest_senza_modi_digitali_rifiuta_lFT8()
    {
        foreach (var f in Directory.GetFiles(Path.Combine(Root, "data", "contests"), "*.json"))
        {
            var d = ContestDefinition.FromJson(File.ReadAllText(f));
            if (d.Modes.Count == 0 || d.IsStationLog || d.Id is "DX" or "DXPEDITION" || d.Modes.Any(x => x is not ("CW" or "SSB" or "FM" or "AM")) || d.Points.Any(p => p.When.Mode?.Contains("DIG") == true)) continue;
            var e = new ScoringEngine(d, new StationInfo { Call = "IK8ABC", Locator = "JN70CN" }, Cty);
            var band = Band.FromName(d.Bands.Count > 0 ? d.Bands[0] : "20")!;
            var m = M("FT8", band.LowKHz / 1000 + 0.05);
            Assert.True(WsjtxContest.Refused(e, B(e, m), "FT8") != null, d.Id);
        }
    }

    [Fact]
    public void Il_messaggio_dice_perche_e_dove_resta()
    {
        var e = E("ROMAGNAVHF"); var q = B(e, M("FT8", 144.174));
        Assert.Equal("DL1ABC non registrato: qui FT8 non è ammesso (Contest Romagna: solo SSB e CW (FM da 10 GHz)). Il QSO resta nel log di WSJT-X",
            WsjtxContest.RefusedText(q, "FT8", "WSJT-X", WsjtxContest.Refused(e, q, "FT8")!));
    }

    [Theory]
    [InlineData(null, true)]            // senza radio comanda WSJT-X, come prima
    [InlineData(Mode.RTTY, true)]       // radio in DATA
    [InlineData(Mode.FT8, true)]
    [InlineData(Mode.CW, false)]
    [InlineData(Mode.SSB, false)]
    [InlineData(Mode.FM, false)]
    public void Lo_stato_di_WSJTX_non_cambia_il_modo_con_la_radio_in_CW_o_in_fonia(Mode? radio, bool ok) => Assert.Equal(ok, WsjtxContest.MayFollow(radio));

    [Fact]
    public void Rapporto_e_progressivo_attaccati()
    {
        var q = B(E("EDRJULI"), M("FT8", 144.174) with { ExchangeSent = "580012 JN70CN", ExchangeReceived = "570007 JO22DB", DxGrid = "JO22" }, next: 5);
        Assert.Equal(new[] { "57", "7", "JO22DB" }, q.RcvdExch);
        Assert.Equal(("57", "58", 12, "58 012 JN70CN"), (q.RcvdRst, q.SentRst, q.SentNr, q.SentExch));
        Assert.Null(WsjtxContest.Glued("012345")); Assert.Null(WsjtxContest.Glued("57007")); Assert.Equal(("59", 4095), WsjtxContest.Glued("594095"));
    }

    [Fact]
    public void Scambio_normale_come_prima_e_numero_trasmesso_davvero()
    {
        var q = B(E("EDRJULI"), M("FT8", 144.174) with { ExchangeReceived = "-11 014 JO62AB" }, next: 5);
        Assert.Equal(new[] { "-11", "014", "JO62AB" }, q.RcvdExch);
        Assert.Equal((5, "-05 005 JN70CN"), (q.SentNr, q.SentExch));
        q = B(E("EDRJULI"), M("FT8", 144.174) with { ExchangeSent = "-05 009 JN70CN" }, next: 5);
        Assert.Equal((9, "-05 009 JN70CN"), (q.SentNr, q.SentExch));
        Assert.Equal(new[] { "-11", "", "JO62" }, q.RcvdExch);
        q = B(E("RSGBMGM"), M("FT8", 50.313) with { DxGrid = "JO62AB" });
        Assert.Equal(new[] { "-11", "JO62" }, q.RcvdExch);
    }

    [Fact]
    public void Operatore_quello_di_WSJTX_o_quello_di_adesso()
    {
        var e = E("STATION");
        Assert.Equal("IZ8XYZ", B(e, M("FT8", 144.174), op: "IZ8XYZ").Operator);
        Assert.Equal("I2XYZ", B(e, M("FT8", 144.174) with { OperatorCall = "i2xyz" }, op: "IZ8XYZ").Operator);
        Assert.False(ContestStages.OtherLog("", "a.yalog")); Assert.False(ContestStages.OtherLog("A.yalog", "a.yalog")); Assert.True(ContestStages.OtherLog("a.yalog", "b.yalog"));
    }

    [Theory]
    [InlineData("Q65", "<MODE:4>MFSK <SUBMODE:3>Q65 <PROP_MODE:3>EME ")]
    [InlineData("JT65", "<MODE:4>JT65 <PROP_MODE:3>EME ")]
    [InlineData("FT8", "<MODE:3>FT8 <PROP_MODE:3>EME ")]
    public void Modo_vero_e_propagazione_vanno_nellADIF_e_tornano(string mode, string tags)
    {
        var q = B(E("ARRLEME"), M(mode, 144.120) with { AdifPropagationMode = "EME" });
        var me = new StationInfo { Call = "IK8ABC", Locator = "JN70CN" };
        var text = AdifWriter.Write(me, new AdifOptions(), new[] { q });
        Assert.Contains(tags, text);
        var back = AdifReader.Parse(text).Single();
        Assert.Equal((q.Mode, q.DigitalMode, "EME"), (back.Mode, back.DigitalMode, back.PropMode));
        Assert.Contains(tags.Split(" <PROP")[0], LotwUploader.BuildAdif("IK8ABC", new[] { q })); Assert.Contains("<PROP_MODE:3>EME", LotwUploader.BuildAdif("IK8ABC", new[] { q }));
        // nel log resta, e un QSO qualunque non porta campi in più
        var json = System.Text.Json.JsonSerializer.Serialize(q);
        Assert.Equal(q.DigitalMode, System.Text.Json.JsonSerializer.Deserialize<Qso>(json)!.DigitalMode);
        Assert.DoesNotContain("PropMode", System.Text.Json.JsonSerializer.Serialize(new Qso()));
    }

    [Fact]
    public void Digitale_senza_nome_resta_DATA_e_una_propagazione_inventata_non_si_scrive()
    {
        Assert.Equal(("DATA", ""), AdifWriter.AdifMode(new Qso { Mode = Mode.DIGI }));
        Assert.Null(B(E("STATION"), M("FT8", 144.174) with { AdifPropagationMode = "BOH" }).PropMode);
        Assert.Null(AdifReader.Parse("<EOH><CALL:5>I2XYZ<MODE:4>DATA<EOR>").Single().DigitalMode);
    }

    [Fact]
    public void Nei_contest_EME_la_distanza_non_e_un_errore()
    {
        Qso Far(string id) { var e = E(id); return new Qso { Call = "W1ABC", Band = "2", Mode = Mode.CW, FreqKHz = 144_050, RcvdExch = e.FieldsFor("W1ABC").Select(f => f.Kind.StartsWith("locator") ? "FN42" : "1").ToArray() }; }
        Assert.Null(DistancePlausibility.Check(E("ARRLEME"), Far("ARRLEME")));
        Assert.Null(DistancePlausibility.Check(E("OKMOONCONTEST"), Far("OKMOONCONTEST")));
        Assert.NotNull(DistancePlausibility.Check(E("ROMAGNAVHF"), Far("ROMAGNAVHF")));
    }
}
