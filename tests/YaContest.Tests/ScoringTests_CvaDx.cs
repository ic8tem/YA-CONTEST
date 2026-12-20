// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>CVA DX Contest (Concurso Verde e Amarelo, CRAEC): data/contests/CVADXCW.json e CVADXSSB.json, elenco data/lists/cva_states.csv.
/// Regolamento ufficiale 67ª edizione (https://cvadx.org/regulamento/ e PDF inglese v1.1), verificato il 2026-12-20; punteggi calcolati a mano.</summary>
public class ScoringTests_CvaDx
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void CvaDx_DefinitionsComplete()
    {
        foreach (var (id, m) in new[] { ("CVADXCW", "CW"), ("CVADXSSB", "SSB") })
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.Equal(new[] { m }, d.Modes);
            Assert.Equal("band", d.Dupe);
            Assert.Equal(6, d.Bands.Count);
            Assert.Contains("verificato sul regolamento ufficiale il 2026-12-20", d.RulesVersion);
            Assert.StartsWith("https://cvadx.org/", d.RulesUrl);
        }
    }

    // IK8ABC (EU): Brasile 4 punti (altro continente), Europa 3, Italia 2; moltiplicatori per banda: stati PY + paesi.
    [Fact] public void CvaDx_ItalianStation()
    {
        foreach (var (id, m, rst) in new[] { ("CVADXCW", Mode.CW, "599"), ("CVADXSSB", Mode.SSB, "59") })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC" }, Cty);
            Assert.Equal(rst + " EU", e.SentExchange(1, m));
            var r = e.Score(new[] {
                Q("PY2NA", "20", m, rst, "SP"),    // 4, SP + PY
                Q("PY1ZV", "20", m, rst, "RJ"),    // 4, RJ
                Q("DL1ABC", "20", m, rst, "EU"),   // 3, DL
                Q("I4XYZ", "20", m, rst, "EU"),    // 2, I (il proprio paese conta)
                Q("K1AR", "20", m, rst, "NA"),     // 4, K
                Q("PY2NA", "40", m, rst, "SP"),    // 4, SP + PY su 40
                Q("PY2NA", "20", m, rst, "SP") }); // doppio
            Assert.Equal(1, r.Dupes);
            Assert.Equal(21, r.Points);
            Assert.Equal(8, r.Mults);   // 20: SP RJ + PY DL I K; 40: SP + PY
            Assert.Equal(168, r.Score);
        }
    }

    // PY2ABC (SP): Brasile 2, Sud America 3, altri continenti 4; MIL non è uno stato.
    [Fact] public void CvaDx_BrazilianStation()
    {
        var e = new ScoringEngine(Def("CVADXSSB"), new StationInfo { Call = "PY2ABC", Section = "SP" }, Cty);
        Assert.Equal("59 SP", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("PY1ZV", "20", Mode.SSB, "59", "RJ"),    // 2, RJ + PY
            Q("LU1ABC", "20", Mode.SSB, "59", "SA"),   // 3, LU
            Q("IK8ABC", "20", Mode.SSB, "59", "EU"),   // 4, I
            Q("PY5XX", "20", Mode.SSB, "59", "MIL"),   // 2, nessuno stato, PY già lavorato
            Q("W1AW", "15", Mode.SSB, "59", "MIL") }); // 4, K su 15
        Assert.Equal(15, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(75, r.Score);
    }

    // Stazione militare non brasiliana: "MIL" in Club e numero socio → scambio RST + MIL.
    [Fact] public void CvaDx_MilitarySent()
    {
        var e = new ScoringEngine(Def("CVADXCW"), new StationInfo { Call = "IK8ABC", MemberNr = "MIL" }, Cty);
        Assert.Equal("599 MIL", e.SentExchange(1, Mode.CW));
    }
}
