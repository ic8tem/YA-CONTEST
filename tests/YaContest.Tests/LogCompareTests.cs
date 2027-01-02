using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

/// <summary>Confronto fra log, caratteri CW copiati male, dati del replay, skimmer che mi sentono.</summary>
public class LogCompareTests
{
    static readonly string Data = FindData();
    static string FindData() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!; return Path.Combine(d, "data"); }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Data, "cty.dat"));
    static readonly List<ContestDefinition> Defs = ContestDefinition.LoadFolder(Path.Combine(Data, "contests")).ToList();
    static string Cab(string call, params string[] q) => $"START-OF-LOG: 3.0\nCONTEST: CQ-WW-CW\nCALLSIGN: {call}\nNAME: Pippo Segreto\nEMAIL: pippo@example.com\nGRID-LOCATOR: JN70CN\n{string.Concat(q)}END-OF-LOG:\n";
    static string Q(string when, string me, string he, string hz, int f = 14025) => $"QSO: {f} CW {when} {me} 599 15 {he} 599 {hz}\n";

    static string Dir() { var d = Path.Combine(Path.GetTempPath(), "yac_cmp_" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(d); return d; }

    [Fact]
    public void Confronto_moltiplicatori_mancati_e_solo_suoi()
    {
        var a = LogFolder.FromCabrillo(Cab("IC8TEM", Q("2026-11-28 0001", "IC8TEM", "K1ABC", "05"), Q("2026-11-28 0130", "IC8TEM", "JA1ZZZ", "25")));
        var b = LogFolder.FromCabrillo(Cab("IK8XYZ", Q("2026-11-28 0005", "IK8XYZ", "K1ABC", "05"), Q("2026-11-28 0010", "IK8XYZ", "PY2AAA", "11"), Q("2026-11-28 0011", "IK8XYZ", "K1ABC", "05", 7025)));
        var r = LogCompare.Run(LogFolder.Detect(a, Defs)!, Cty, new[] { a, b }, out var t0);
        Assert.Equal(new DateTime(2026, 11, 28, 0, 0, 0), t0);
        Assert.Equal((1, 1), (r[0].OnlyHere, r[1].OnlyHere));
        Assert.Equal(new[] { 1, 2 }, r[0].QsosByHour); Assert.Equal(new[] { 3, 3 }, r[1].QsosByHour);
        Assert.Equal(r[0].Score.Score, r[0].ScoreByHour[^1]); Assert.True(r[0].ScoreByHour[0] < r[0].ScoreByHour[1]);
        Assert.Equal(89, (int)r[0].Breaks.TotalMinutes);
        // Brasile in 20 m e USA in 40 m: K1ABC in 20 m non copre i 40
        Assert.Contains(r[0].Missing, m => m.Mult.EndsWith(" PY") && m.Band == "20" && m.Who.Single().Qso.Call == "PY2AAA");
        Assert.Contains(r[0].Missing, m => m.Mult.EndsWith(" K") && m.Band == "40");
        Assert.DoesNotContain(r[0].Missing, m => m.Mult.EndsWith(" K") && m.Band == "20");
        Assert.Contains(r[1].Missing, m => m.Mult.EndsWith(" JA"));
    }

    /// <summary>Dove i moltiplicatori valgono per banda e modo i digitali contano insieme, come nel punteggio: fatto in PSK non è mancato in RTTY.</summary>
    [Fact]
    public void Confronto_i_digitali_sono_un_modo_solo()
    {
        static string R(string mode, string me, string he) => $"QSO: 14080 {mode} 2026-11-28 0001 {me} 599 001 {he} 599 002\n";
        StationLog L(string call, string q) => LogFolder.FromCabrillo(Cab(call, q).Replace("CQ-WW-CW", "RUS-WW-MM"));
        var def = Defs.Single(d => d.Cabrillo == "RUS-WW-MM");
        var r = LogCompare.Run(def, Cty, new[] { L("IC8TEM", R("PK", "IC8TEM", "DL1ABC")), L("IK8XYZ", R("RY", "IK8XYZ", "DL2ABC") + R("RY", "IK8XYZ", "F5ABC") + R("CW", "IK8XYZ", "DL3ABC")) }, out _);
        Assert.NotEqual(r[0].Qsos[0].Mode, r[1].Qsos[0].Mode);
        Assert.DoesNotContain(r[0].Missing, m => m.Mult.EndsWith(" DL") && m.Band != "20 CW");
        Assert.Contains(r[0].Missing, m => m.Mult.EndsWith(" DL") && m.Band == "20 CW");
        Assert.Contains(r[0].Missing, m => m.Mult.EndsWith(" F") && m.Band == "20 DIGI");
        Assert.DoesNotContain(r[1].Missing, m => m.Mult.EndsWith(" DL"));
    }

    [Fact]
    public void Confronto_dello_stesso_nominativo_in_due_anni()
    {
        var a = LogFolder.FromCabrillo(Cab("IC8TEM", Q("2026-11-28 0001", "IC8TEM", "K1ABC", "05")));
        var b = LogFolder.FromCabrillo(Cab("IC8TEM", Q("2025-11-29 0101", "IC8TEM", "K1ABC", "05")));
        var r = LogCompare.Run(LogFolder.Detect(a, Defs)!, Cty, new[] { a, b }, out _);
        Assert.Equal(new[] { "IC8TEM 2026", "IC8TEM 2025" }, r.Select(x => x.Name));
        Assert.Equal(new[] { 1, 1 }, r[0].QsosByHour); Assert.Equal(new[] { 0, 1 }, r[1].QsosByHour);
    }

    [Fact]
    public void Pagina_del_confronto_senza_dati_privati_e_contest_diversi_rifiutati()
    {
        var d = Dir();
        try
        {
            string F(string n, string t) { var p = Path.Combine(d, n); File.WriteAllText(p, t); return p; }
            var a = F("a.log", Cab("IC8TEM", Q("2026-11-28 0001", "IC8TEM", "K1ABC", "05"))); var b = F("b.log", Cab("IK8XYZ", Q("2026-11-28 0001", "IK8XYZ", "PY2AAA", "11")));
            var o = new SiteOptions { DataDir = Data };
            var r = StatsRun.Compare(new[] { a, b }, d, Defs, Cty, null, o); var html = File.ReadAllText(r.Index);
            Assert.Contains("IK8XYZ", html); Assert.DoesNotContain("Segreto", html); Assert.DoesNotContain("example.com", html); Assert.DoesNotContain("JN70CN", html);
            var c = F("c.log", Cab("IK8ZZZ", Q("2026-11-28 0001", "IK8ZZZ", "K1ABC", "05")).Replace("CQ-WW-CW", "ARRL-DX-CW"));
            Assert.Throws<InvalidDataException>(() => StatsRun.Compare(new[] { a, c }, d, Defs, Cty, null, o));
            Assert.Throws<InvalidDataException>(() => StatsRun.Compare(new[] { a }, d, Defs, Cty, null, o));
        }
        finally { Directory.Delete(d, true); }
    }

    [Theory]
    [InlineData("DL5ABC", "DLHABC", "5>H")]
    [InlineData("K1ABC", "K1AB", "C>-")]
    [InlineData("K1AB", "K1ABE", "->E")]
    [InlineData("K1ABC", "K1ABC", "")]
    [InlineData("K1ABC", "PY2ZZ", "")]    // altro nominativo, non un errore di copia
    [InlineData("14", "25", "")]
    public void Allineamento_dei_caratteri(string sent, string got, string expected) =>
        Assert.Equal(expected, string.Join(" ", CopyErrors.Of(sent, got).Select(e => $"{(e.Sent == '\0' ? '-' : e.Sent)}>{(e.Got == '\0' ? '-' : e.Got)}")));

    [Fact]
    public void Errori_CW_dal_controllo_nel_rapporto_privato()
    {
        var a = LogFolder.FromCabrillo(Cab("IC8TEM", Q("2026-11-28 0002", "IC8TEM", "DL4XYZ", "14")));
        var b = LogFolder.FromCabrillo(Cab("DL5XYZ", Q("2026-11-28 0002", "DL5XYZ", "IC8TEM", "15")));
        var r = CrossCheck.Run(LogFolder.Detect(a, Defs)!, Cty, new[] { a, b });
        var me = r.Single(x => x.Log.Call == "IC8TEM");
        Assert.Equal((new CopyError('5', '4'), 1), Assert.Single(CopyErrors.Count(me.Qsos)));
        Assert.Contains("5 ·····", CrossCheck.Report(me, "CQ WW"));
        Assert.Empty(CopyErrors.Count(r.Single(x => x.Log.Call == "DL5XYZ").Qsos));
    }

    [Fact]
    public void Replay_senza_nominativi()
    {
        var d = Dir();
        try
        {
            var a = LogFolder.FromCabrillo(Cab("IC8TEM", Q("2026-11-28 0001", "IC8TEM", "K1ABC", "05"), Q("2026-11-28 0130", "IC8TEM", "JA1ZZZ", "25")));
            var def = LogFolder.Detect(a, Defs)!; var p = StatsSite.WriteSingle(d, def, Cty, CrossCheck.Run(def, Cty, new[] { a })[0], new SiteOptions { DataDir = Data }); var html = File.ReadAllText(p);
            Assert.Contains("\"rep\":{\"t0\":", html); Assert.Contains("[1,0,", html); Assert.Contains("[90,0,", html); Assert.DoesNotContain("K1ABC", html); Assert.DoesNotContain("JA1ZZZ", html);
        }
        finally { Directory.Delete(d, true); }
    }

    [Fact]
    public void Skimmer_che_mi_sentono()
    {
        var h = new HeardBy(); var now = new DateTime(2026, 12, 31, 12, 0, 0, DateTimeKind.Utc);
        void Add(int minAgo, string sk, string cont, int snr, string band = "20") => h.Add(new HeardSpot(now.AddMinutes(-minAgo), sk, "", cont, band, 14025, snr));
        Add(40, "K3LR", "NA", 30); Add(12, "W3LPL", "NA", 10); Add(5, "W3LPL", "NA", 20); Add(4, "VE6WZ", "NA", 8); Add(3, "K1TTT", "NA", 12); Add(2, "DF7GB", "EU", 25, "40");
        Assert.Equal((3, 12), h.Now("20", "NA", now));            // K3LR è vecchio; di W3LPL vale l'ultimo
        Assert.Equal((0, 0), h.Now("20", "EU", now)); Assert.Equal((1, 25), h.Now("40", "EU", now));
        Assert.Equal("DF7GB", h.Latest(now)[0].Skimmer);
        var t = h.Trend("20", "NA", now); Assert.Equal((12, 3, 0, 1), (t.Length, t[^1], t[^2], t[^3]));
    }
}
