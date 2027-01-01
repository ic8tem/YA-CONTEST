// YA-CONTEST — GPL-3.0-or-later
// WAE: direzione dei QTC (CW/SSB solo DX → EU, RTTY tra continenti diversi), conteggio per stazione, peso dei
// moltiplicatori per banda, aree di chiamata, righe QTC dal testo ricevuto, coda dei QTC da mandare e QTC da rivedere.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

public class WaeQtcTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static ScoringEngine Eng(string id, string me = "IC8TEM") => new(Def(id), new StationInfo { Call = me }, Cty);

    // WAE CW 2026: 8 agosto 00:00 UTC, 48 ore
    static readonly DateTime Start = new(2026, 8, 8, 0, 0, 0, DateTimeKind.Utc);
    static Qso Q(string call, int minute, string nr = "1") => new() { Call = call, Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", nr }, TimeUtc = Start.AddMinutes(minute) };

    static List<Qtc> Rx(string from, string group, DateTime t, params string[] lines) =>
        lines.Select((l, i) =>
        {
            var p = l.Split(' ');
            return new Qtc { Id = i + 1, TimeUtc = t.AddSeconds(i), Band = "20", Mode = Mode.CW, Sent = false, SenderCall = from, ReceiverCall = "IC8TEM",
                             Group = group, QsoTime = p[0], QsoCall = p.Length > 1 ? p[1] : "", QsoNr = p.Length > 2 ? p[2] : "" };
        }).ToList();

    static string[] Lines(int n) => Enumerable.Range(1, n).Select(i => $"10{i % 10}0 DL{i}AA {100 + i}").ToArray();

    [Fact] public void Direzione_cw_e_rtty()
    {
        var cw = Eng("WAECW");
        Assert.Equal((true, false), QtcRules.Allowed(cw, "W1AW"));     // europeo: riceve dai DX
        Assert.Equal((false, false), QtcRules.Allowed(cw, "DL1ABC"));  // EU-EU: niente
        var dx = Eng("WAECW", "W1AW");
        Assert.Equal((false, true), QtcRules.Allowed(dx, "IC8TEM"));   // DX: manda agli europei
        Assert.Equal((false, false), QtcRules.Allowed(dx, "JA1ABC"));  // DX-DX in CW: niente

        var rt = Eng("WAERTTY");
        Assert.Equal((true, true), QtcRules.Allowed(rt, "W1AW"));
        Assert.Equal((false, false), QtcRules.Allowed(rt, "DL1ABC"));
        // regolamento DARC §12: «Only QTC traffic must be performed between different continents»
        Assert.Equal((true, true), QtcRules.Allowed(Eng("WAERTTY", "W1AW"), "JA1ABC"));
        Assert.Equal((false, false), QtcRules.Allowed(Eng("WAERTTY", "W1AW"), "VE3ABC"));
    }

    [Fact] public void Riga_di_inserimento_e_promemoria()
    {
        var e = Eng("WAECW");
        var q = Rx("W1AW", "3/7", Start.AddHours(2), Lines(7));
        Assert.Equal("QTC: 7 ricevuti, 3 ancora possibili", QtcRules.EntryLine(e, q, "W1AW"));
        Assert.Equal("QTC: 0 ricevuti, 10 ancora possibili", QtcRules.EntryLine(e, q, "K3LR"));
        Assert.Equal("", QtcRules.EntryLine(e, q, "DL1ABC"));
        Assert.Equal(3, QtcRules.Remaining(e, q, "W1AW"));
        q.AddRange(Rx("W1AW", "9/3", Start.AddHours(3), Lines(3)));
        Assert.Equal("QTC: 10 ricevuti, nessuno ancora possibile", QtcRules.EntryLine(e, q, "W1AW"));
        Assert.Equal(0, QtcRules.Remaining(e, q, "W1AW"));
        Assert.Equal(0, QtcRules.Remaining(e, q, "DL1ABC"));
        Assert.Equal(1, QtcRules.NextSentSerial(q));
    }

    [Fact] public void Peso_del_moltiplicatore_per_banda()
    {
        var e = Eng("WAECW");
        string L(string band) => e.MultWeightLabel(e.Evaluate(new Qso { Call = "W1AW", Band = band, Mode = Mode.CW, RcvdExch = new[] { "599", "1" } }, new List<Qso>()));
        Assert.Equal("+4 molt.", L("80"));
        Assert.Equal("+3 molt.", L("40"));
        Assert.Equal("+2 molt.", L("20"));
        Assert.Equal("+2 molt.", L("10"));
        // già lavorato sugli 80: niente
        var log = new List<Qso> { new() { Call = "W1XX", Band = "80", Mode = Mode.CW, RcvdExch = new[] { "599", "1" }, TimeUtc = Start } };
        Assert.Equal("", e.MultWeightLabel(e.Evaluate(new Qso { Call = "W1AW", Band = "80", Mode = Mode.CW, RcvdExch = new[] { "599", "2" } }, log)));
        // contest senza pesi per banda: nessuna etichetta
        var cq = Eng("CQWWCW");
        Assert.Equal("", cq.MultWeightLabel(cq.Evaluate(new Qso { Call = "W1AW", Band = "80", Mode = Mode.CW, RcvdExch = new[] { "599", "5" } }, new List<Qso>())));
    }

    [Fact] public void Aree_di_chiamata_per_gli_europei()
    {
        var e = Eng("WAECW");
        double M(params string[] calls) => e.Score(calls.Select((c, i) => Q(c, i)).ToList()).Mults;
        // §6: «W1, K1, KA1 and K3../1 count as W1»: il portatile conta l'area dopo la barra
        Assert.Equal(2, M("W1AW", "K1ABC", "KA1XX", "K3LR/1"));
        Assert.Equal(4, M("K1ABC", "K1ABC/6"));
        Assert.Equal(2, M("VE1AA", "VO1AA", "VY1AA"));      // «VE1, VO1 und VY1 count as VE1»
        Assert.Equal(2, M("JR4ABC", "7M4ABC", "7K4ABC"));   // JA4
        Assert.Equal(4, M("ZL2AA", "ZL6AA"));                // ZL2 e ZL6 diversi
    }

    [Theory]
    [InlineData("1234 DL1ABC 567", "1234", "DL1ABC", "567")]
    [InlineData("1234/DL1ABC/567", "1234", "DL1ABC", "567")]
    [InlineData("  0905 - OK1XX -  12 ", "0905", "OK1XX", "12")]
    [InlineData("905 I/DL1ABC/P 4", "0905", "I/DL1ABC/P", "4")]
    [InlineData("QTC 3/10 1234 dl1abc 567 1235", "1234", "DL1ABC", "567")]
    public void Riga_qtc_dal_testo(string text, string t, string c, string n)
    {
        var l = QtcRules.ParseLine(text);
        Assert.NotNull(l);
        Assert.Equal((t, c, n), l!.Value);
    }

    [Fact] public void Riga_qtc_non_valida_e_intestazione()
    {
        Assert.Null(QtcRules.ParseLine("CQ WAE DE W1AW"));
        Assert.Null(QtcRules.ParseLine("2561 DL1ABC 5"));   // ora non valida
        Assert.Equal((3, 10), QtcRules.ParseHeader("QTC 3/10 3/10"));
        Assert.Null(QtcRules.ParseHeader("1234 DL1ABC 567"));
    }

    [Fact] public void Coda_dei_qtc_da_mandare()
    {
        // da fuori Europa: si passano agli europei i QSO non ancora passati, mai alla stazione stessa, al massimo 10 per stazione
        var e = Eng("WAECW", "W1AW");
        var log = Enumerable.Range(0, 15).Select(i => Q(i == 2 ? "DL1AA" : $"OK{i}XX", i, (100 + i).ToString())).ToList();
        var dup = Q("OK3XX", 30); dup.IsDupe = true; log.Add(dup);
        var b = QtcRules.NextSendBlock(e, log, new List<Qtc>(), "DL1AA");
        Assert.Equal(10, b.Count);
        Assert.DoesNotContain(b, q => q.Call == "DL1AA");
        Assert.DoesNotContain(b, q => q.IsDupe);
        // 7 già mandati a DL1AA: ne restano 3; quelli già passati a chiunque non si ripassano
        var sent = b.Take(7).Select((q, i) => new Qtc { Sent = true, SenderCall = "W1AW", ReceiverCall = i < 7 ? "DL1AA" : "", Group = "1/7",
            QsoCall = q.Call, QsoTime = q.TimeUtc.ToString("HHmm"), QsoNr = q.Exch(1), TimeUtc = Start.AddHours(1) }).ToList();
        var b2 = QtcRules.NextSendBlock(e, log, sent, "DL1AA");
        Assert.Equal(3, b2.Count);
        Assert.DoesNotContain(b2, q => sent.Any(s => s.QsoCall == q.Call));
        Assert.Equal(8, QtcRules.Pending(e, log, sent).Count);   // 15 utili meno i 7 passati
        // un europeo in CW non manda QTC
        Assert.Empty(QtcRules.NextSendBlock(Eng("WAECW"), log, new List<Qtc>(), "W1AW"));
        // testo della macro
        Assert.Equal("QTC 2/3 2/3 0009 OK9XX 109", QtcRules.SendText("2/3", new[] { ("0009", "OK9XX", "109") }));
    }

    [Fact] public void Qtc_da_rivedere()
    {
        var e = Eng("WAECW");
        var log = new List<Qso> { Q("W1AW", 10), Q("K3LR", 20), Q("N2IC", 30) };
        var scp = new HashSet<string> { "DL1AA", "DL2AA", "DL3AA", "DL4AA", "DL5AA", "DL6AA", "DL7AA", "DL8AA", "DL9AA", "DL10AA", "OK1XX" };
        var q = new List<Qtc>();
        q.AddRange(Rx("W1AW", "3/5", Start.AddHours(1), Lines(5)));                       // regolare
        q.AddRange(Rx("K3LR", "2/4", Start.AddHours(2), "1010 DL1AA 101", "1020 DL2AA 102", "1030 DL3AA 103"));   // incompleta
        q.AddRange(Rx("N2IC", "1/2", Start.AddHours(49), "1010 DL1AA 101", "1020 ZZ9ZZZ 7"));   // fuori contest, non in SCP
        q.AddRange(Rx("W1AW", "3/6", Start.AddHours(4), Lines(6)));                       // serie ripetuta e oltre 10
        q.AddRange(Rx("K3LR", "1/1", Start.AddHours(5), "1200 OK1XX 5"));                 // numerazione all'indietro
        q.AddRange(Rx("N2IC", "4/2", Start.AddHours(6), "12 IC8TEM 5", "1300 DL5AA"));    // ora non valida, QSO riportato a me, numero mancante
        q.AddRange(Rx("DL1ABC", "1/1", Start.AddHours(7), "1300 DL5AA 4"));               // EU-EU in CW
        for (int i = 0; i < q.Count; i++) q[i].Id = i + 1;

        var r = RiskyQtcs.Find(e, log, q, c => scp.Contains(c), Start);
        string Why(string call, string group) => r.Single(x => x.Other == call && x.First.Group == group).ReasonText;
        Assert.DoesNotContain(r, x => x.Other == "W1AW" && x.First.TimeUtc == Start.AddHours(1));
        Assert.Contains("incompleta: 3 righe su 4", Why("K3LR", "2/4"));
        var n2 = Why("N2IC", "1/2");
        Assert.Contains("fuori dal contest", n2);
        Assert.Contains("ZZ9ZZZ non in MASTER.SCP", n2);
        Assert.DoesNotContain("DL1AA", n2);
        var rep = r.Single(x => x.Other == "W1AW").ReasonText;
        Assert.Contains("serie 3 di W1AW già ricevuta", rep);
        Assert.Contains("oltre il massimo di 10", rep);
        Assert.Contains("all'indietro", Why("K3LR", "1/1"));
        var bad = Why("N2IC", "4/2");
        Assert.Contains("ora «12» non valida", bad);
        Assert.Contains("IC8TEM è la stazione che riceve", bad);
        Assert.Contains("manca il numero", bad);
        Assert.Contains("solo dalle stazioni extraeuropee", Why("DL1ABC", "1/1"));

        // senza MASTER.SCP il controllo dei nominativi si salta
        Assert.DoesNotContain("MASTER.SCP", RiskyQtcs.Find(e, log, q, null, Start).Single(x => x.Other == "N2IC" && x.First.Group == "1/2").ReasonText);
    }

    [Fact] public void Serie_mandate_numerazione()
    {
        var e = Eng("WAECW", "W1AW");
        Qtc S(string to, string group, int h, string call, string tm) => new() { TimeUtc = Start.AddHours(h), Band = "20", Mode = Mode.CW, Sent = true,
            SenderCall = "W1AW", ReceiverCall = to, Group = group, QsoTime = tm, QsoCall = call, QsoNr = "1" };
        var q = new List<Qtc>
        {
            S("DL1AA", "1/1", 1, "OK1XX", "0100"),
            S("DL2AA", "3/1", 2, "OK2XX", "0110"),      // salta la 2
            S("DL3AA", "3/1", 3, "OK1XX", "0100"),      // 3 ripetuta e QSO già mandato
        };
        for (int i = 0; i < q.Count; i++) q[i].Id = i + 1;
        var r = RiskyQtcs.Find(e, new List<Qso> { Q("DL1AA", 5), Q("OK1XX", 60), Q("OK2XX", 70) }, q, null, Start);
        Assert.Equal(2, r.Count);
        Assert.Contains("numerazione saltata: serie 3 dopo la 1", r[0].ReasonText);
        Assert.Contains("numero di serie 3 già usato", r[1].ReasonText);
        Assert.Contains("già stato mandato come QTC", r[1].ReasonText);
        Assert.Equal(4, QtcRules.NextSentSerial(q));
    }

    // log RTTY di prova nella forma di N1MM (QTC: chi riceve, serie, chi manda)
    const string N1mm = "START-OF-LOG: 3.0\r\nCALLSIGN: IC8TEM\r\nCONTEST: DARC-WAEDC-RTTY\r\n"
        + "QSO:    7041 RY 2026-11-14 0648 IC8TEM        599 0001   DL1AAA        599 0044 \r\n"
        + "QSO:   28080 RY 2026-11-14 1510 IC8TEM        599 0002   W1AAA         599 0101 \r\n"
        + "QTC:   28080 RY 2026-11-14 1511 IC8TEM        35/2       W1AAA         1505 HA3AA         0266\r\n"
        + "QTC:   28080 RY 2026-11-14 1511 IC8TEM        35/2       W1AAA         1507 DM3A          0096\r\n"
        + "QTC:   28080 RY 2026-11-14 1520 W1AAA         1/1        IC8TEM        0648 DL1AAA        0044\r\nEND-OF-LOG:\r\n";

    [Fact]
    public void ImportQtc_DirectionFrequencyAndRoundTrip()
    {
        var log = YaContest.Core.Export.CabrilloReader.Parse(N1mm);
        Assert.Empty(log.Errors); Assert.Equal(3, log.Qtcs.Count);
        Assert.Equal(new[] { false, false, true }, log.Qtcs.Select(t => t.Sent));
        Assert.All(log.Qtcs, t => Assert.Equal("W1AAA", QtcRules.OtherOf(t)));
        Assert.All(log.Qtcs, t => { Assert.Equal("10", t.Band); Assert.Equal(28080, t.FreqKHz); });
        Assert.Equal(5, Eng("WAERTTY").Score(log.Qsos, log.Qtcs).Qsos + log.Qtcs.Count);
        // riscritto e riletto: stessi QTC, quindi niente di nuovo da importare (anche se il numero perde gli zeri)
        var back = YaContest.Core.Export.CabrilloReader.Parse(YaContest.Core.Export.CabrilloWriter.Write(new StationInfo { Call = "IC8TEM" }, new() { Contest = "DARC-WAEDC-RTTY" }, log.Qsos, log.Qtcs));
        Assert.Equal(28080, back.Qtcs[0].FreqKHz);
        foreach (var t in back.Qtcs) t.QsoNr = t.QsoNr.TrimStart('0');
        Assert.Empty(QtcRules.NotYetIn(log.Qtcs, back.Qtcs));
        Assert.Equal(3, QtcRules.NotYetIn(new List<Qtc>(), back.Qtcs).Count);
    }

    [Fact]
    public void SuggestReceiver_PicksLatestAllowedStation()
    {
        var e = Eng("WAERTTY"); var none = new List<Qtc>();
        Qso R(string c, int m) { var q = Q(c, m); q.Mode = Mode.RTTY; return q; }
        // da IC8TEM (Europa) in RTTY: solo verso altri continenti, anche se l'ultimo QSO è europeo
        var log = new List<Qso> { R("DL1AAA", 1), R("W1AAA", 2), R("K1BBB", 3), R("DL2BBB", 4) };
        Assert.Equal("K1BBB", QtcRules.SuggestReceiver(e, log, none, ""));
        Assert.Equal("W1AAA", QtcRules.SuggestReceiver(e, log, none, "w1aaa"));
        Assert.Equal("", QtcRules.SuggestReceiver(e, new List<Qso> { R("DL1AAA", 1), R("DL2BBB", 2) }, none, ""));
        // con K1BBB già 10 QTC: tocca a W1AAA
        var full = Rx("K1BBB", "1/10", Start, Lines(10));
        Assert.Equal("W1AAA", QtcRules.SuggestReceiver(e, log, full, ""));
        // in CW dall'Europa i QTC non si mandano a nessuno
        Assert.Equal("", QtcRules.SuggestReceiver(Eng("WAECW"), log, none, ""));
    }

    [Fact]
    public void SessionQtc_EditDeleteUndoAndReload()
    {
        var file = Path.Combine(Path.GetTempPath(), $"ya-qtc-{Guid.NewGuid():N}.yalog");
        try
        {
            YaContest.App.ContestSession Open() => new(Def("WAERTTY"), new StationInfo { Call = "IC8TEM" }, Cty, file);
            var src = YaContest.Core.Export.CabrilloReader.Parse(N1mm);
            var s = Open(); s.AddRange(src.Qsos); s.AddQtcs(src.Qtcs);
            Assert.Equal(3, s.Score.Qtcs);
            s.UpdateQtc(new Qtc { Id = 1, TimeUtc = s.Qtcs[0].TimeUtc, Band = "10", Mode = Mode.RTTY, SenderCall = "W1AAA", ReceiverCall = "IC8TEM", Group = "35/2", QsoTime = "1505", QsoCall = "HA3XX", QsoNr = "266" });
            s.DeleteQtc(2);
            s = Open();   // il diario riletto dà lo stesso log
            Assert.Equal(new[] { "DL1AAA", "HA3XX" }, s.Qtcs.Select(t => t.QsoCall).OrderBy(x => x));
            s.DeleteQtc(3); Assert.True(s.Undo());
            Assert.Equal(2, s.Score.Qtcs);
            Assert.Equal(2, Open().Qtcs.Count);
        }
        finally { File.Delete(file); }
    }
}
