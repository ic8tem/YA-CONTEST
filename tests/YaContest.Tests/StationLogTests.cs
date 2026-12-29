// YA-CONTEST — GPL-3.0-or-later
// Lettura delle righe QTC, log di stazione, invio a LoTW (con un tqsl finto) e QSO già inviati.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;
using YaContest.Tests.Sim;


public class QtcReaderTests
{
    static string Rows(IEnumerable<QtcHit> h) => string.Join(";", h.Select(x => $"{x.Time} {x.Call} {x.Nr}"));

    [Fact] public void Il_modello_c_e() => Assert.True(QtcNet.Available);

    [Theory]
    [InlineData("0000 IC8TEM 999")]
    [InlineData("0000-IC8TEM-999")]
    [InlineData("QTC 1/1 QTC 1/1\n0000-IC8TEM-999\nQSL?? BK DE JA1AAA K")]
    public void Righe_tipiche(string t) { var r = Assert.Single(QtcNet.Find(t)); Assert.Equal(("0000", "IC8TEM", "999", true), (r.Time, r.Call, r.Nr, r.Sure)); }

    [Fact] public void Serie_intera_carattere_per_carattere_senza_righe_ripetute_o_a_meta()
    {
        var rows = new[] { ("0648", "DG6CHI", "00"), ("0649", "DL5JS", "44"), ("0649", "YO9HP", "237"), ("0650", "DK3WW", "21"), ("0652", "9A60CBM", "73"), ("0702", "II1R", "42") };
        var text = "R U QRV BK\n" + QtcRules.SendText("43/6", rows, true).Replace("{CR}", "\n") + "\nQSL?? BK DE IC8TEM K\n";
        var rd = new QtcReader(); var got = new List<QtcHit>(); (int, int)? head = null;
        foreach (var c in text) { var (r, h) = rd.Feed(c.ToString()); got.AddRange(r); head ??= h; }
        Assert.Equal((43, 6), head);
        Assert.Equal(string.Join(";", rows.Select(x => $"{x.Item1} {x.Item2} {x.Item3}")), Rows(got));
        Assert.All(got, g => Assert.True(g.Sure));
    }

    [Theory]
    [InlineData("CQ CQ TEST IC8TEM IC8TEM CQ\n")]
    [InlineData("JA1AAA 599 123 123 JA1AAA\n")]
    [InlineData("RYRYRYRYRY\n")]
    public void Niente_righe_nel_resto_del_contest(string t) { var rd = new QtcReader(); Assert.Empty(rd.Feed(t).Rows); }

    // le barre separano i campi, non fanno un portatile; con un altro separatore il portatile resta
    [Theory]
    [InlineData("0343/IU7WO/7  0344/PY0BK/2149", "0343 IU7WO 7;0344 PY0BK 2149")]
    [InlineData("0635-OK5FUO/4-43  0636-DJ7QA-0017", "0635 OK5FUO/4 43;0636 DJ7QA 0017")]
    [InlineData("2153  DG4TLZ/1  1349", "2153 DG4TLZ/1 1349")]
    [InlineData("599 009 CE8SH 599 004", "")]   // scambi di due stazioni, non un QTC
    public void Separatori(string t, string rows) =>
        Assert.Equal(rows, string.Join(";", QtcRules.ParseLines(t).Select(l => $"{l.Time} {l.Call} {l.Nr}")));

    [Fact] public void Cifre_arrivate_in_lettere_si_rimettono_ma_la_riga_resta_da_controllare()
    {   // PYRO = 0649, QWE = 123: cambio FIGS perso
        var r = Assert.Single(QtcNet.Find("0648-DG6CHI-05\nPYRO DL5JS QWE\n0650-DK3WW-21\n"), x => x.Call == "DL5JS");
        Assert.Equal(("0649", "123", false), (r.Time, r.Nr, r.Sure));
    }

    [Theory]   // casi presi da log veri del WAE RTTY
    [InlineData("0021 DM6DX 014", "0021 BM6DX 014", true)]
    [InlineData("0008 SV2BFN 006", "0018 SV2BFN 006", true)]
    [InlineData("0021 DM6DX 014", "0021 DM6DX 14", true)]
    [InlineData("0649 DL5JS 044", "0649 DL5JSA 044", true)]
    [InlineData("0012 VE3RZ 002", "0012 9A7T 002", false)]
    [InlineData("0021 DL1AA 014", "0025 DL1AB 014", false)]
    public void Stesso_QTC_riletto(string a, string b, bool same)
    {
        static (string, string, string) P(string s) { var p = s.Split(' '); return (p[0], p[1], p[2]); }
        Assert.Equal(same, QtcRules.SameQtc(P(a), P(b))); Assert.Equal(same, QtcRules.SameQtc(P(b), P(a)));
    }

    [Fact] public void Invio_in_RTTY_una_riga_per_QTC_coi_trattini() =>
        Assert.Equal("QTC 1/2 QTC 1/2{CR}0648-DG6CHI-00{CR}0649-DL5JS-44", QtcRules.SendText("1/2", new[] { ("0648", "DG6CHI", "00"), ("0649", "DL5JS", "44") }, true));
}

public class LotwTests
{
    static Qso Q(string call, Mode m = Mode.CW, string band = "20", int min = 0) => new() { Call = call, Mode = m, Band = band, FreqKHz = 14025, TimeUtc = new DateTime(2026, 11, 14, 12, min, 5, DateTimeKind.Utc), RcvdRst = "599", RcvdExch = new[] { "599", "123" }, SentRst = "599", SentExch = "599 001", SentNr = 1 };

    [Fact] public void Adif_con_i_soli_campi_di_LoTW()
    {
        var t = LotwUploader.BuildAdif("ic8xyz", new[] { Q("DL1ABC", Mode.FT4) });
        Assert.Contains("<CALL:6>DL1ABC <QSO_DATE:8>20261114 <TIME_ON:6>120005 <BAND:3>20m <FREQ:6>14.025 <MODE:4>MFSK <SUBMODE:3>FT4 <STATION_CALLSIGN:6>IC8XYZ <EOR>", t);
        Assert.DoesNotContain("SRX", t);
    }

    [Theory]
    [InlineData("Final Status: Success (0)", 0, 0, true)]
    [InlineData("x\nFinal Status: Some QSOs were processed, and some QSOs were ignored because they were already uploaded or out of date range (9)", 9, 9, true)]
    [InlineData("Final Status: No QSOs were processed since all QSOs were already uploaded or out of date range (8)", 8, 8, false)]
    [InlineData("", 11, 11, false)]
    public void Esito(string output, int exit, int code, bool up) { var r = LotwUploader.Parse(exit, output); Assert.Equal((code, up), (r.Code, r.Uploaded)); }

    [Fact] public void Station_location_dal_file_di_TQSL()
    {
        var l = LotwUploader.ParseLocations("<StationDataFile><StationData name=\"Casa &amp; mare\"><CALL>IC8XYZ</CALL><DXCC>248</DXCC></StationData><StationData name=\"DL\"><CALL>dl/ic8xyz</CALL></StationData></StationDataFile>");
        Assert.Equal(new[] { new LotwLocation("Casa & mare", "IC8XYZ"), new LotwLocation("DL", "DL/IC8XYZ") }, l);
    }

    [Fact] public async Task Chiama_tqsl_con_la_location_e_toglie_il_file()
    {
        var dir = Directory.CreateTempSubdirectory("lotw").FullName; bool win = OperatingSystem.IsWindows();
        var exe = Path.Combine(dir, win ? "tqsl.cmd" : "tqsl"); var args = Path.Combine(dir, "args.txt");
        File.WriteAllText(exe, win ? $"@echo %* > \"{args}\"\r\n@echo Final Status: Success ^(0^) 1>&2\r\n@exit /b 0\r\n" : $"#!/bin/sh\necho \"$@\" > '{args}'\necho 'Final Status: Success (0)' >&2\n");
        if (!win) File.SetUnixFileMode(exe, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        var r = await LotwUploader.UploadAsync(exe, "Casa mia", "IC8XYZ", new[] { Q("DL1ABC") });
        Assert.True(r.Uploaded);
        var a = File.ReadAllText(args);
        Assert.Contains("-d -u -a compliant -x -l", a); Assert.Contains("Casa mia", a);
        var file = System.Text.RegularExpressions.Regex.Match(a, @"ya-contest-lotw-\w+\.adi").Value;
        Assert.NotEqual("", file); Assert.False(File.Exists(Path.Combine(Path.GetTempPath(), file)));
        Directory.Delete(dir, true);
    }

    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(SimWorld.Instance.Root, "data", "contests", id + ".json")));

    [Fact] public void Log_di_stazione_mai_doppi_copia_dal_contest_e_QSO_inviati()
    {
        var dir = Directory.CreateTempSubdirectory("stazione").FullName; var me = new StationInfo { Call = "IC8XYZ" };
        var c = new ContestSession(Def("WAECW"), me, null, Path.Combine(dir, "c.yalog"));
        var a = c.Add(Q("DL1ABC")); c.Add(Q("DL1ABC", min: 5)); c.Add(Q("K1ABC", min: 7));   // il secondo è un doppio
        c.MarkSent("lotw", new[] { a });
        var f = Path.Combine(dir, "STATION_log.yalog");
        var s = new ContestSession(Def("STATION"), me, null, f);
        Assert.Equal(2, s.CopyFromContest(c)); Assert.Equal(0, s.CopyFromContest(c));
        var s2 = s.Add(new Qso { Call = "DL1ABC", Band = "20", Mode = Mode.CW, TimeUtc = DateTime.UtcNow, FreqKHz = 14025, SentRst = "599", RcvdRst = "599", RcvdExch = new[] { "599", "HANS", "BERLIN", "JO62QM" } });
        Assert.False(s2.IsDupe); Assert.All(s.Log, q => Assert.False(q.IsDupe));
        s = new ContestSession(Def("STATION"), me, null, f);   // riletto dal disco
        Assert.Equal(3, s.Log.Count);
        Assert.Equal(new[] { true, false, false }, s.Log.Select(q => s.IsSent("lotw", q)));
        Assert.Contains("WAE", s.Log[0].Comment); Assert.Contains("ricevuto 599 123", s.Log[0].Comment);
        // corretto dopo l'invio: di nuovo da inviare
        var fix = System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(s.Log[0]))!; fix.Call = "DL1ABD"; s.Update(fix);
        Assert.False(s.IsSent("lotw", s.Log[0]));
        // ADIF: nome, QTH e locatore, niente contest; e si rilegge uguale
        var t = AdifWriter.Write(me, s.AdifOptions("1"), s.Log);
        Assert.Contains("<NAME:4>HANS <QTH:6>BERLIN <GRIDSQUARE:6>JO62QM", t); Assert.DoesNotContain("CONTEST_ID", t); Assert.DoesNotContain("SRX", t);
        Assert.Equal(new[] { "599", "HANS", "BERLIN", "JO62QM" }, AdifReader.Parse(t, true).Last().RcvdExch);
        Directory.Delete(dir, true);
    }

    [Fact] public void ADIF_di_contest_nel_log_di_stazione()
    {
        var q = Assert.Single(AdifReader.Parse(AdifWriter.Write(new StationInfo { Call = "IC8XYZ" }, new AdifOptions { ContestId = "DARC-WAEDC-CW" }, new[] { Q("DL1ABC") }), true));
        Assert.Equal(new[] { "599", "", "", "" }, q.RcvdExch); Assert.Equal(0, q.SentNr);
        Assert.Equal("DARC-WAEDC-CW · inviato 599 001 · ricevuto 123", q.Comment);
    }
}
