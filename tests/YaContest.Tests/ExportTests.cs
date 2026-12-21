// YA-CONTEST — GPL-3.0-or-later
using System.Text;
using System.Xml.Linq;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class ExportTests
{
    static StationInfo Me() => new()
    {
        Call = "IK0ABC", Locator = "JN61FW", Name = "Mario Rossi", Email = "ik0abc@example.org", Club = "ARI ROMA", CqZone = 15, ItuZone = 28,
        Operators = "IK0ABC", PowerW = 100, Country = "I", Section = "RM",
    };

    static List<Qso> Log() => new()
    {
        new Qso { Id = 1, TimeUtc = new DateTime(2024, 11, 23, 0, 1, 0, DateTimeKind.Utc), FreqKHz = 14025.3, Band = "20", Mode = Mode.CW, Call = "DL1ABC", SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" }, Points = 3 },
        new Qso { Id = 2, TimeUtc = new DateTime(2024, 11, 23, 0, 2, 0, DateTimeKind.Utc), FreqKHz = 7150.1, Band = "40", Mode = Mode.SSB, Call = "W1AW", SentRst = "59", SentExch = "59 15", RcvdRst = "59", RcvdExch = new[] { "59", "5" }, Points = 3, Radio = 2 },
        new Qso { Id = 3, TimeUtc = new DateTime(2024, 11, 23, 0, 3, 0, DateTimeKind.Utc), FreqKHz = 21080, Band = "15", Mode = Mode.RTTY, Call = "JA1ZZZ", SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "25" }, Points = 3 },
    };

    [Fact]
    public void Cabrillo_HeaderQsoLinesAndRoundTrip()
    {
        var o = new CabrilloOptions { Contest = "CQ-WW-CW", ClaimedScore = 1234, Location = "DX", TransmitterId = true, Soapbox = { "Grazie a tutti" } };
        o.Category.Transmitter = "TWO"; o.Category.Operator = "MULTI-OP";
        var txt = CabrilloWriter.Write(Me(), o, Log());
        Assert.StartsWith("START-OF-LOG: 3.0\r\n", txt);
        Assert.Contains("CONTEST: CQ-WW-CW\r\n", txt);
        Assert.Contains("CALLSIGN: IK0ABC\r\n", txt);
        Assert.Contains("CLAIMED-SCORE: 1234\r\n", txt);
        Assert.Contains("LOCATION: DX\r\n", txt);
        Assert.Contains("CATEGORY-TRANSMITTER: TWO\r\n", txt);
        Assert.Contains("GRID-LOCATOR: JN61FW\r\n", txt);
        Assert.EndsWith("END-OF-LOG:\r\n", txt);
        var lines = txt.Split("\r\n").Where(l => l.StartsWith("QSO:")).ToList();
        Assert.Equal(3, lines.Count);
        Assert.Equal("QSO: 14025 CW 2024-11-23 0001 IK0ABC        599 15 DL1ABC        599 14 0", lines[0]);
        Assert.Contains(" PH ", lines[1]); Assert.EndsWith(" 1", lines[1]);
        Assert.Contains(" RY ", lines[2]);

        var back = CabrilloReader.Parse(txt);
        Assert.Equal("IK0ABC", back.Callsign);
        Assert.Equal("CQ-WW-CW", back.Contest);
        Assert.Empty(back.Errors);
        Assert.Equal(3, back.Qsos.Count);
        Assert.Equal("DL1ABC", back.Qsos[0].Call);
        Assert.Equal("20", back.Qsos[0].Band);
        Assert.Equal(new[] { "599", "14" }, back.Qsos[0].RcvdExch);
        Assert.Equal(2, back.Qsos[1].Radio);
        Assert.Equal(Mode.RTTY, back.Qsos[2].Mode);
        Assert.Equal(new DateTime(2024, 11, 23, 0, 3, 0), back.Qsos[2].TimeUtc);
    }

    [Fact]
    public void Cabrillo_QtcLinesAndVhfBand()
    {
        var qtc = new Qtc { TimeUtc = new DateTime(2024, 8, 10, 12, 5, 0, DateTimeKind.Utc), Band = "20", Mode = Mode.CW, ReceiverCall = "IK0ABC", SenderCall = "W1AW", Group = "1/10", QsoTime = "1130", QsoCall = "K1ABC", QsoNr = "123" };
        var vhf = new Qso { TimeUtc = new DateTime(2024, 8, 10, 12, 0, 0, DateTimeKind.Utc), FreqKHz = 144300, Band = "2", Mode = Mode.SSB, Call = "S51ZO", SentExch = "59 001 JN61FW", SentRst = "59", RcvdExch = new[] { "59", "010", "JN76TO" } };
        var txt = CabrilloWriter.Write(Me(), new CabrilloOptions { Contest = "WAE-CW" }, new[] { vhf }, new[] { qtc });
        Assert.Contains("QSO:   144 PH 2024-08-10 1200 IK0ABC        59 001 JN61FW S51ZO         59 010 JN76TO", txt);
        Assert.Contains("QTC: 14000 CW 2024-08-10 1205 IK0ABC        1/10  W1AW          1130 K1ABC         123", txt);
        var back = CabrilloReader.Parse(txt);
        Assert.Single(back.Qtcs);
        Assert.Equal("K1ABC", back.Qtcs[0].QsoCall);
        Assert.Equal("2", back.Qsos[0].Band);
        var exact = CabrilloWriter.Write(Me(), new CabrilloOptions { ExactVhfFrequency = true }, new[] { vhf });
        Assert.Contains("QSO: 144300 PH", exact);
    }

    [Fact]
    public void Adif_WriteReadRoundTrip()
    {
        var log = Log();
        log.Add(new Qso { Id = 4, TimeUtc = new DateTime(2024, 11, 23, 1, 0, 0, DateTimeKind.Utc), FreqKHz = 144174, Band = "2", Mode = Mode.FT4, Call = "S51ZO", SentRst = "-10", RcvdRst = "-12", RcvdExch = new[] { "JN76" }, SentNr = 4 });
        var txt = AdifWriter.Write(Me(), new AdifOptions { ContestId = "CQ-WW-CW" }, log);
        Assert.Contains("<EOH>", txt);
        Assert.Contains("<CALL:6>DL1ABC", txt);
        Assert.Contains("<FREQ:7>14.0253 ", txt);
        Assert.Contains("<BAND:3>20m", txt);
        Assert.Contains("<CONTEST_ID:8>CQ-WW-CW", txt);
        Assert.Contains("<SRX:2>14", txt);
        Assert.Contains("<STX_STRING:6>599 15", txt);
        Assert.Contains("<MODE:4>MFSK <SUBMODE:3>FT4", txt);
        Assert.Contains("<GRIDSQUARE:4>JN76", txt);
        Assert.Contains("<MODE:3>SSB <SUBMODE:3>LSB", txt);
        var back = AdifReader.Parse(txt);
        Assert.Equal(4, back.Count);
        Assert.Equal("DL1ABC", back[0].Call);
        Assert.Equal(14025.3, back[0].FreqKHz, 3);
        Assert.Equal("20", back[0].Band);
        Assert.Equal(new[] { "599", "14" }, back[0].RcvdExch);
        Assert.Equal(Mode.FT4, back[3].Mode);
        Assert.Equal("2", back[3].Band);
        Assert.Equal(new DateTime(2024, 11, 23, 1, 0, 0), back[3].TimeUtc);
    }

    [Fact]
    public void Edi_FormatPerBand()
    {
        var me = Me();
        var log = new List<Qso>
        {
            new() { Id = 1, TimeUtc = new DateTime(1995, 3, 4, 14, 45, 0, DateTimeKind.Utc), Band = "2", Mode = Mode.SSB, Call = "OZ9SIG", SentRst = "59", SentNr = 1, RcvdRst = "59", RcvdExch = new[] { "59", "006", "JO65ER" }, DistanceKm = 6, Points = 6, Country = "OZ" },
            new() { Id = 2, TimeUtc = new DateTime(1995, 3, 4, 16, 26, 0, DateTimeKind.Utc), Band = "2", Mode = Mode.CW, Call = "SM4HFI", SentRst = "53A", SentNr = 15, RcvdRst = "54A", RcvdExch = new[] { "54A", "019", "JP70TO" }, DistanceKm = 573, Points = 573, Country = "SM" },
            new() { Id = 3, TimeUtc = new DateTime(1995, 3, 4, 18, 26, 0, DateTimeKind.Utc), Band = "2", Mode = Mode.SSB, Call = "OZ9SIG", SentRst = "59", SentNr = 26, RcvdRst = "59", RcvdExch = new[] { "59", "006", "JO65ER" }, DistanceKm = 6, Points = 6, IsDupe = true, Country = "OZ" },
            new() { Id = 4, TimeUtc = new DateTime(1995, 3, 4, 15, 0, 0, DateTimeKind.Utc), Band = "70cm", Mode = Mode.SSB, Call = "DL1ABC", SentRst = "59", SentNr = 2, RcvdExch = new[] { "59", "001", "JO62" }, DistanceKm = 600, Points = 600 },
        };
        var o = new EdiOptions { TName = "IARU Region 1 VHF", PSect = "SINGLE", StartDate = new DateTime(1995, 3, 4), EndDate = new DateTime(1995, 3, 5), Remarks = { "Prova" } };
        var all = EdiWriter.WriteAll(me, o, log);
        Assert.Equal(2, all.Count);
        var t = all["2"];
        var lines = t.Split("\r\n");
        Assert.Equal("[REG1TEST;1]", lines[0]);
        Assert.Contains("TDate=19950304;19950305", lines);
        Assert.Contains("PBand=145 MHz", lines);
        Assert.Contains("PWWLo=JN61FW", lines);
        Assert.Contains("CQSOs=2;1", lines);
        Assert.Contains("CQSOP=579", lines);
        Assert.Contains("CWWLs=2;0;1", lines);
        Assert.Contains("CToSc=579", lines);
        Assert.Contains("CODXC=SM4HFI;JP70TO;573", lines);
        Assert.Contains("[Remarks]", lines);
        Assert.Contains("[QSORecords;3]", lines);
        Assert.Contains("950304;1445;OZ9SIG;1;59;001;59;006;;JO65ER;6;;N;N;", lines);
        Assert.Contains("950304;1626;SM4HFI;2;53A;015;54A;019;;JP70TO;573;;N;N;", lines);
        Assert.Contains("950304;1826;OZ9SIG;1;59;026;59;006;;JO65ER;0;;;;D", lines);
        Assert.Contains("PBand=435 MHz", all["70cm"]);
        Assert.True(t.All(c => c < 128));
    }

    [Fact]
    public void Csv_BomSemicolonsAndEscaping()
    {
        var log = Log();
        log[0].Comment = "nota; con \"virgolette\"";
        var bytes = CsvWriter.ToBytes(log);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes.Take(3).ToArray());
        var txt = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        var lines = txt.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(4, lines.Length);
        Assert.StartsWith("Nr;Data;Ora;Frequenza kHz", lines[0]);
        Assert.Contains(";14025,3;", lines[1]);
        Assert.Contains("\"nota; con \"\"virgolette\"\"\"", lines[1]);
        Assert.Contains(";14025.3;", CsvWriter.Write(log, decimalComma: false));
    }

    [Fact]
    public void ScoreXml_DynamicResults()
    {
        var score = new ScoreResult { Qsos = 3, Points = 9, Score = 81 };
        score.ByBand.Add(new BandScore { Band = "20", Mode = "CW", Qsos = 1, Points = 3 });
        score.ByBand.Add(new BandScore { Band = "40", Mode = "SSB", Qsos = 2, Points = 6 });
        score.MultsById["dxcc"] = 9;
        var info = ScoreXmlInfo.From(Me(), "CQ-WW-CW", new ContestCategory { Power = "LOW" });
        var xml = ScoreXml.Build(info, score, new DateTime(2024, 11, 23, 12, 0, 0));
        Assert.StartsWith("<?xml version=\"1.0\"?>", xml);
        var x = XDocument.Parse(xml).Root!;
        Assert.Equal("dynamicresults", x.Name.LocalName);
        Assert.Equal("CQ-WW-CW", x.Element("contest")!.Value);
        Assert.Equal("IK0ABC", x.Element("call")!.Value);
        Assert.Equal("LOW", x.Element("class")!.Attribute("power")!.Value);
        Assert.Equal("SINGLE-OP", x.Element("class")!.Attribute("ops")!.Value);
        Assert.Equal("N/A", x.Element("class")!.Attribute("overlay")!.Value);
        Assert.Equal("15", x.Element("qth")!.Element("cqzone")!.Value);
        Assert.Equal("JN61FW", x.Element("qth")!.Element("grid6")!.Value);
        var bd = x.Element("breakdown")!;
        Assert.Equal("6", bd.Elements("point").Single(e => e.Attribute("band")!.Value == "40" && e.Attribute("mode")!.Value == "PH").Value);
        Assert.Equal("3", bd.Elements("qso").Single(e => e.Attribute("band")!.Value == "total").Value);
        Assert.Equal("81", x.Element("score")!.Value);
        Assert.Equal("2024-11-23 12:00:00", x.Element("timestamp")!.Value);
    }

    // Esempio della specifica di contestonlinescore (https://blog.contestonlinescore.com/online-scoring-xml-specification/), CQ WW SSB, ridotto
    const string CosbSample = """
        <?xml version="1.0"?>
        <dynamicresults>
         <contest>CQ-WW-SSB</contest>
         <call>VA2WA</call>
         <ops>VA2WA</ops>
         <class power="HIGH" assisted = "NON-ASSISTED" transmitter="ONE" ops="SINGLE-OP" bands="ALL" mode="SSB" overlay="N/A"></class>
         <club>Contest Group du Quebec</club>
         <soft>My logger</soft>
         <version>4.38</version>
         <qth><dxcccountry>K</dxcccountry><cqzone>3</cqzone><iaruzone>6</iaruzone><arrlsection>WWA</arrlsection><stprvoth>WA</stprvoth><grid4>CN88</grid4></qth>
         <breakdown>
          <qso band="20" mode="PH">1413</qso>
          <mult band="20" mode="PH" type="zone">36</mult>
          <mult band="20" mode="PH" type="country">118</mult>
          <point band="20" mode="PH">3632</point>
          <qso band="total" mode="ALL">1413</qso>
          <mult band="total" mode="ALL" type="zone">36</mult>
          <mult band="total" mode="ALL" type="country">118</mult>
          <point band="total" mode="ALL">3632</point>
         </breakdown>
         <score>559328</score>
         <timestamp>2018-10-29 13:19:47</timestamp>
        </dynamicresults>
        """;

    [Fact]
    public void ScoreXml_MatchesDocumentedSchema()
    {
        var def = new ContestDefinition
        {
            Id = "CQWWSSB", Cabrillo = "CQ-WW-SSB",
            Mults = { new MultRule { Id = "zone", Source = "cqzone" }, new MultRule { Id = "dxcc", Source = "dxcc" } },
        };
        var score = new ScoreResult { Qsos = 1413, Points = 3632, Score = 559328 };
        var b20 = new BandScore { Band = "20m", Mode = "SSB", Qsos = 1413, Points = 3632 };
        b20.Mults["zone"] = 36; b20.Mults["dxcc"] = 118;
        score.ByBand.Add(b20);
        score.MultsById["zone"] = 36; score.MultsById["dxcc"] = 118;
        var me = new StationInfo { Call = "va2wa", Operators = "", Club = "Contest Group du Quebec", CqZone = 3, ItuZone = 6, Country = "K", Section = "WWA", State = "WA", Locator = "CN88" };
        var cat = new ContestCategory { Operator = "SINGLE-OP", Assisted = "NON-ASSISTED", Band = "ALL", Mode = "SSB", Power = "HIGH", Transmitter = "ONE" };
        var xml = ScoreXml.Build(ScoreXmlInfo.From(me, "CQ-WW-SSB", cat, def, "0.9.1"), score, new DateTime(2018, 10, 29, 13, 19, 47));
        var ours = XDocument.Parse(xml).Root!; var doc = XDocument.Parse(CosbSample.Trim()).Root!;
        // stessi elementi e stessi attributi di categoria della specifica
        foreach (var e in doc.Elements()) Assert.NotNull(ours.Element(e.Name));
        foreach (var a in doc.Element("class")!.Attributes()) Assert.Equal(a.Value, ours.Element("class")!.Attribute(a.Name)!.Value);
        foreach (var e in doc.Element("qth")!.Elements()) Assert.Equal(e.Value, ours.Element("qth")!.Element(e.Name)!.Value);
        // breakdown identico a quello dell'esempio (banda in metri senza "m", modo PH, tipi dei moltiplicatori in minuscolo)
        static string[] Rows(XElement bd) => bd.Elements().Select(e => $"{e.Name}|{e.Attribute("band")!.Value}|{e.Attribute("mode")!.Value}|{e.Attribute("type")?.Value}|{e.Value}").OrderBy(x => x).ToArray();
        Assert.Equal(Rows(doc.Element("breakdown")!), Rows(ours.Element("breakdown")!));
        Assert.Equal("559328", ours.Element("score")!.Value);
        Assert.Equal("2018-10-29 13:19:47", ours.Element("timestamp")!.Value);
        Assert.Equal("YA-CONTEST", ours.Element("soft")!.Value);
        Assert.Equal("0.9.1", ours.Element("version")!.Value);
        Assert.Equal("VA2WA", ours.Element("ops")!.Value);       // senza operatori: il nominativo
        // l'ultima riga del breakdown è il totale (come chiede la specifica: «summary at the end»)
        Assert.Equal("total", ours.Element("breakdown")!.Elements().Last().Attribute("band")!.Value);
    }

    [Fact]
    public void ScoreXml_VhfAndContestSpecificFields()
    {
        var def = new ContestDefinition
        {
            Id = "IARUR1VHF", Cabrillo = "IARU-R1-VHF",
            Mults = { new MultRule { Id = "wwl", Source = "locator4" }, new MultRule { Id = "prov", Source = "rcvd:prov" }, new MultRule { Id = "hq", Source = "rcvd:hq", Label = "HQ" } },
        };
        var score = new ScoreResult { Qsos = 5, Points = 1234, Score = 1234 };
        score.ByBand.Add(new BandScore { Band = "2m", Qsos = 3, Points = 1000 });
        score.ByBand.Add(new BandScore { Band = "70cm", Qsos = 2, Points = 234 });
        score.MultsById["wwl"] = 4; score.MultsById["prov"] = 2; score.MultsById["hq"] = 1;
        var me = new StationInfo { Call = "IK0ABC", Operators = "ik0abc, IZ0XYZ  Mario", Locator = "JN61fw", Province = "RM", Country = "I" };
        var cat = new ContestCategory { Operator = "MULTI-OP", Assisted = "ASSISTED", Band = "432", Mode = "MIXED", Power = "LOW", Transmitter = "ONE", Station = "PORTABLE", Time = "6-HOURS" };
        var x = XDocument.Parse(ScoreXml.Build(ScoreXmlInfo.From(me, "IARU-R1-VHF", cat, def), score)).Root!;
        Assert.Equal("IK0ABC,IZ0XYZ", x.Element("ops")!.Value);   // solo nominativi, separati da virgola
        var c = x.Element("class")!;
        Assert.Equal("ASSISTED", c.Attribute("assisted")!.Value);
        Assert.Equal("0.70M", c.Attribute("bands")!.Value);
        Assert.Equal("PORTABLE", c.Attribute("station")!.Value);
        Assert.Equal("6-HOURS", c.Attribute("time")!.Value);
        Assert.Equal("JN61FW", x.Element("qth")!.Element("grid6")!.Value);
        Assert.Equal("RM", x.Element("qth")!.Element("stprvoth")!.Value);
        var bd = x.Element("breakdown")!;
        Assert.Equal("3", bd.Elements("qso").Single(e => e.Attribute("band")!.Value == "2").Value);
        Assert.Equal("234", bd.Elements("point").Single(e => e.Attribute("band")!.Value == "0.70").Value);
        string T(string type) => bd.Elements("mult").Single(e => e.Attribute("band")!.Value == "total" && e.Attribute("type")!.Value == type).Value;
        Assert.Equal("4", T("gridsquare")); Assert.Equal("2", T("state")); Assert.Equal("1", T("hq"));
        Assert.All(bd.Elements("mult"), e => Assert.Contains(e.Attribute("type")!.Value, ScoreXml.KnownMultTypes));
        // stesso XML con il nome del contest di un altro server
        var other = XDocument.Parse(ScoreXml.WithContest(ScoreXml.Build(ScoreXmlInfo.From(me, "IARU-R1-VHF", cat, def), score), "VHF-REG-1")).Root!;
        Assert.Equal("VHF-REG-1", other.Element("contest")!.Value);
    }

    [Fact]
    public void Cabrillo_IotaReferenceWithDash()
    {
        Assert.Equal("EU-031", YaContest.Core.Export.CabrilloWriter.IotaForm("eu031"));
        Assert.Equal("EU-031", YaContest.Core.Export.CabrilloWriter.IotaForm("EU-031"));
        Assert.Equal("OC-001", YaContest.Core.Export.CabrilloWriter.IotaForm("oc1"));
        Assert.Equal("EU-031", YaContest.Core.Export.CabrilloWriter.IotaForm("eu31"));
        Assert.Equal("599", YaContest.Core.Export.CabrilloWriter.IotaForm("599"));
        var q = new YaContest.Core.Model.Qso { RcvdExch = new[] { "59", "001", "eu031" }, SentExch = "59 001 eu045" };
        Assert.Equal(new[] { "59", "001", "EU-031" }, YaContest.Core.Export.CabrilloWriter.DefaultRcvd(q));
        Assert.Equal(new[] { "59", "001", "EU-045" }, YaContest.Core.Export.CabrilloWriter.DefaultSent(q));
    }
    [Fact]
    public void Cabrillo_PointsColumn_VoltaRtty()
    {
        var q = new Qso { Id = 1, TimeUtc = new DateTime(2021, 5, 8, 13, 19, 0, DateTimeKind.Utc), FreqKHz = 14109, Band = "20", Mode = Mode.RTTY, Call = "M0CHK", SentRst = "599", SentExch = "599 0001 15", RcvdRst = "599", RcvdExch = new[] { "599", "0117", "14" }, Points = 3 };
        var txt = CabrilloWriter.Write(new StationInfo { Call = "IK2LOL" }, new CabrilloOptions { Contest = "A. VOLTA RTTY", PointsColumn = true }, new[] { q });
        Assert.Contains("CONTEST: A. VOLTA RTTY\r\n", txt);
        Assert.Contains("QSO: 14109 RY 2021-05-08 1319 IK2LOL        599 0001 15 M0CHK         599 0117 14 003\r\n", txt);
    }

    [Fact]
    public void Progressivo_ZeriDavanti_E_NumeriAbbreviati()
    {
        Assert.Equal("007", YaContest.Core.Contest.ScoringEngine.PadSerial("7"));
        Assert.Equal("031", YaContest.Core.Contest.ScoringEngine.PadSerial("31"));
        Assert.Equal("102", YaContest.Core.Contest.ScoringEngine.PadSerial("102"));
        Assert.Equal("1234", YaContest.Core.Contest.ScoringEngine.PadSerial("1234"));
        Assert.Equal("109", YaContest.Core.Contest.ScoringEngine.CutNumbers("1TN"));
        Assert.Equal("100", YaContest.Core.Contest.ScoringEngine.CutNumbers("att"));
        Assert.Equal("NM", YaContest.Core.Contest.ScoringEngine.CutNumbers("NM"));   // non è un numero: resta com'è
    }
}
