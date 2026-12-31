using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>Verifica dopo il contest: lettura dei log, incrocio, pagine senza dati privati.</summary>
public class LogCheckTests
{
    static readonly string Data = FindData();
    static string FindData() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!; return Path.Combine(d, "data"); }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Data, "cty.dat"));
    static readonly List<ContestDefinition> Defs = ContestDefinition.LoadFolder(Path.Combine(Data, "contests")).ToList();

    static string Cab(string call, string qsos, string extra = "") =>
        $"START-OF-LOG: 3.0\nCONTEST: CQ-WW-CW\nCALLSIGN: {call}\nCATEGORY-OPERATOR: SINGLE-OP\nNAME: Pippo Segreto\nEMAIL: pippo@example.com\nGRID-LOCATOR: JN70CN\n{extra}{qsos}END-OF-LOG:\n";
    static string Q(string t, string me, string z, string he, string hz, int f = 14025) => $"QSO: {f} CW 2026-11-28 {t} {me} 599 {z} {he} 599 {hz}\n";

    static List<StationResult> Check(CheckOptions? o, params string[] logs)
    {
        var l = logs.Select(x => LogFolder.FromCabrillo(x)).ToList();
        return CrossCheck.Run(LogFolder.Detect(l[0], Defs)!, Cty, l, o);
    }
    static QsoVerdict V(List<StationResult> r, string call, string worked) => r.Single(x => x.Log.Call == call).Qsos.Single(q => q.Qso.Call == worked).Verdict;

    [Fact]
    public void Ogni_tipo_di_errore_si_riconosce()
    {
        var a = Cab("IC8TEM", Q("0001", "IC8TEM", "15", "K1ABC", "05") + Q("0002", "IC8TEM", "15", "DL1XYX", "14") + Q("0003", "IC8TEM", "15", "G3AAA", "15")
            + Q("0004", "IC8TEM", "15", "F5BBB", "14") + Q("0005", "IC8TEM", "15", "JA1ZZZ", "25") + Q("0006", "IC8TEM", "15", "OH2CC", "15"));
        var r = Check(null, a, Cab("K1ABC", Q("0002", "K1ABC", "05", "IC8TEM", "15")), Cab("DL1XYZ", Q("0002", "DL1XYZ", "14", "IC8TEM", "15")), Cab("G3AAA", Q("0003", "G3AAA", "14", "IC8TEM", "15")),
            Cab("F5BBB", Q("0004", "F5BBB", "14", "K1ABC", "05")), Cab("OH2CC", Q("0045", "OH2CC", "15", "IC8TEM", "15")));
        Assert.Equal(QsoVerdict.Good, V(r, "IC8TEM", "K1ABC"));
        Assert.Equal(QsoVerdict.BadCall, V(r, "IC8TEM", "DL1XYX"));
        Assert.Equal(QsoVerdict.BadExchange, V(r, "IC8TEM", "G3AAA"));
        Assert.Equal(QsoVerdict.NotInLog, V(r, "IC8TEM", "F5BBB"));
        Assert.Equal(QsoVerdict.Unverified, V(r, "IC8TEM", "JA1ZZZ"));
        Assert.Equal(QsoVerdict.TimeOff, V(r, "IC8TEM", "OH2CC"));
        // chi è stato copiato male non perde niente
        Assert.Equal(QsoVerdict.Good, V(r, "DL1XYZ", "IC8TEM"));
        Assert.Equal(1, r.Single(x => x.Log.Call == "DL1XYZ").MiscopiedAs["DL1XYX"]);
        var me = r.Single(x => x.Log.Call == "IC8TEM");
        Assert.Equal(3, me.Removed); Assert.Equal(3, me.Final.Qsos); Assert.True(me.FinalScore < me.Raw.Score);
    }

    [Fact]
    public void Penalita_e_orario_del_contest()
    {
        var a = Cab("IC8TEM", Q("0001", "IC8TEM", "15", "K1ABC", "05") + Q("0002", "IC8TEM", "15", "K1DEF", "05") + Q("0003", "IC8TEM", "15", "W1GHI", "05"));
        var b = Cab("K1DEF", Q("0002", "K1DEF", "05", "K1ABC", "05"));
        long Score(CheckOptions o) => Check(o, a, b).Single(x => x.Log.Call == "IC8TEM").FinalScore;
        var st = new DateTime(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
        Assert.True(Score(new CheckOptions { Penalty = 1 }) < Score(new CheckOptions()));
        var r = Check(new CheckOptions { StartUtc = st.AddMinutes(5), EndUtc = st.AddDays(2) }, a, b);
        Assert.All(r.Single(x => x.Log.Call == "IC8TEM").Qsos, q => Assert.Equal(QsoVerdict.NotAllowed, q.Verdict));
    }

    [Fact]
    public void Le_pagine_non_hanno_dati_privati_e_i_rapporti_stanno_a_parte()
    {
        var dir = Directory.CreateTempSubdirectory("yastat").FullName;
        try
        {
            var src = Path.Combine(dir, "log"); Directory.CreateDirectory(src);
            File.WriteAllText(Path.Combine(src, "a.log"), Cab("IC8TEM", Q("0001", "IC8TEM", "15", "K1ABC", "05") + Q("0002", "IC8TEM", "15", "K1DEF", "05")));
            File.WriteAllText(Path.Combine(src, "b.log"), Cab("K1DEF", Q("0002", "K1DEF", "05", "K1ABC", "05")));
            File.WriteAllText(Path.Combine(src, "vecchio.log"), Cab("G3OLD", Q("0002", "G3OLD", "14", "K1ABC", "05")).Replace("2026-11-28", "2024-11-23"));
            File.WriteAllText(Path.Combine(src, "note.txt"), "appunti qualunque");
            var r = StatsRun.Go(src, Path.Combine(dir, "out"), Defs, Cty, null, new CheckOptions(), new SiteOptions { DataDir = Data });
            Assert.Equal(2, r.Results.Count);
            Assert.Contains(r.Problems, p => p.Contains("G3OLD"));
            var all = string.Join("\n", Directory.GetFiles(r.SiteDir).Select(File.ReadAllText));
            Assert.DoesNotContain("Segreto", all); Assert.DoesNotContain("example.com", all); Assert.DoesNotContain("JN70CN", all); Assert.Contains("JN70", all);
            Assert.Equal(2, Directory.GetFiles(r.ReportsDir, "*.txt").Length);
            Assert.DoesNotContain("rapporti-privati", all);
            // un nome cattivo non diventa codice nella pagina
            Assert.DoesNotContain("<script>alert", StatsSiteText("<script>alert(1)</script>"));
        }
        finally { Directory.Delete(dir, true); }
    }

    static string StatsSiteText(string cat)
    {
        var d = Directory.CreateTempSubdirectory("yastat").FullName;
        try
        {
            var l = LogFolder.FromCabrillo(Cab("IC8TEM", Q("0001", "IC8TEM", "15", "K1ABC", "05"), "CATEGORY: " + cat + "\n")); var def = LogFolder.Detect(l, Defs)!;
            return File.ReadAllText(StatsSite.WriteSingle(d, def, Cty, CrossCheck.Run(def, Cty, new[] { l })[0], new SiteOptions { DataDir = Data })).ToLowerInvariant();
        }
        finally { Directory.Delete(d, true); }
    }

    [Theory]
    [InlineData("W3LPL", "W3")] [InlineData("K1ABC/7", "W7")] [InlineData("IK8XYZ", "I8")] [InlineData("LU1DX", "LU-D")] [InlineData("JA7QQ", "JA7")]
    public void Area_di_chiamata_dal_nominativo(string call, string area)
    {
        var a = CallAreas.Load(Path.Combine(Data, "maps", "callarea.csv")); var c = Cty.Lookup(call)!.Entity.MainPrefix;
        Assert.Equal(area, CallAreas.Of(call, a.Where(x => x.Country == c).ToList())?.Label);
    }

    [Fact]
    public void Isole_con_minimo_e_massimo_scambiati_e_a_cavallo_dei_180_gradi()
    {
        var io = YaContest.Core.Data.Iota.Parse("""[{"refno":"OC-900","name":"Prova","dxcc_num":"1","latitude_max":"-10.75","latitude_min":"-10.00","longitude_max":"179.0","longitude_min":"-179.0"}]""");
        var c = StatsSite.IotaCenter(io.Get("OC-900")!)!.Value;
        Assert.Equal(-10.375, c.Lat, 3); Assert.Equal(180, Math.Abs(c.Lon), 3);
    }

    [Fact]
    public void Scambio_diverso_dagli_altri_QSO_e_nominativo_quasi_uguale()
    {
        var def = Defs.Single(d => d.Id == LogFolder.Detect(LogFolder.FromCabrillo(Cab("IC8TEM", Q("0001", "IC8TEM", "15", "K1ABC", "05"))), Defs)!.Id);
        var l = LogFolder.FromCabrillo(Cab("IC8TEM", Q("0001", "IC8TEM", "15", "K5ZD", "05", 7010) + Q("0002", "IC8TEM", "15", "K5ZD", "05") + Q("0003", "IC8TEM", "15", "K5ZD", "04", 21010) + Q("0004", "IC8TEM", "15", "K5ZE", "05")));
        var e = new ScoringEngine(def, l.Me, Cty); e.Score(l.Qsos);
        var r = RiskyQsos.Find(e, l.Qsos, _ => false);
        Assert.Contains("negli altri QSO 05", r.Single(x => x.Q.Band == "15").ReasonText);
        Assert.DoesNotContain("negli altri", r.Single(x => x.Q.Band == "40").ReasonText);
        Assert.Contains("simile a K5ZD", r.Single(x => x.Q.Call == "K5ZE").ReasonText);
    }
}

public class Kg4Tests
{
    [Theory]
    [InlineData("KG4W", "K")]
    [InlineData("KG4IGC", "K")]
    [InlineData("KG4IGC/P", "K")]
    [InlineData("KG4AB", "KG4")]
    [InlineData("W1AW/KG4", "KG4")]
    [InlineData("KG4/IC8TEM", "KG4")]
    public void KG4_e_Guantanamo_solo_con_due_lettere(string call, string prefix)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "data", "cty.dat"))) d = d.Parent;
        var cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(d!.FullName, "data", "cty.dat"));
        Assert.Equal(prefix, cty.Lookup(call)!.Entity.MainPrefix);
    }
}
