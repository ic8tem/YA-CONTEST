// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using YaContest.App;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using Xunit;

namespace YaContest.Tests;

public class StationBandsTests
{
    static readonly List<string> HfOnly = StationBands.Hf.ToList();
    static List<string> L(params string[] b) => b.ToList();

    [Fact]
    public void I_gruppi_contengono_ogni_banda_una_volta_sola()
    {
        Assert.Equal(Band.All.Select(b => b.Name), StationBands.Groups.SelectMany(g => g.Bands));
        Assert.Equal(new[] { "6", "4" }, StationBands.Groups[1].Bands);
        Assert.Contains("2", StationBands.Groups[2].Bands); Assert.Contains("70cm", StationBands.Groups[2].Bands); Assert.Contains("23cm", StationBands.Groups[2].Bands);
        Assert.Equal(StationBands.Everything.Count, StationBands.Everything.Select(StationBands.Label).Distinct().Count());
        Assert.Equal(StationBands.Everything.Count, StationBands.Hf.Count + StationBands.Vhf.Count);
    }

    [Fact]
    public void La_scelta_vale_per_questo_pc_soltanto()
    {
        var saved = new Dictionary<string, List<string>> { [StationBands.PcKey("pc-hf")] = L("20", "160", "pippo") };
        // come finisce nel file delle impostazioni e ritorna
        saved = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(JsonSerializer.Serialize(saved))!;
        Assert.Equal(L("160", "20"), StationBands.Chosen(saved, "PC-HF"));
        Assert.Null(StationBands.Chosen(saved, "PC-VHF"));   // profilo copiato su un altro PC: si chiede lì
        Assert.Null(StationBands.Chosen(null, "PC-HF"));
        Assert.Null(StationBands.Chosen(new Dictionary<string, List<string>> { ["PC-HF"] = L("pippo") }, "PC-HF"));
    }

    [Theory]
    [InlineData(true, false, false, false, true)]
    [InlineData(true, true, false, false, false)]    // già scelte
    [InlineData(false, false, false, false, false)]  // spenta
    [InlineData(true, false, true, false, false)]    // aperto con un log
    [InlineData(true, false, false, true, false)]    // contest in corso
    public void Si_chiede_solo_la_prima_volta_e_mai_in_gara(bool on, bool chosen, bool file, bool contest, bool ask) =>
        Assert.Equal(ask, StationBands.AskAtStart(on, chosen ? HfOnly : null, file, contest));

    [Fact]
    public void La_proposta_viene_da_log_radio_e_transverter()
    {
        Assert.Equal(StationBands.Everything, StationBands.Propose(Array.Empty<string>(), ""));   // non si sa niente: tutte
        Assert.Equal(HfOnly, StationBands.Propose(new[] { "20" }, ""));
        Assert.Equal(L("2", "70cm", "23cm"), StationBands.Propose(Array.Empty<string>(), "Icom IC-9700"));
        Assert.Equal(HfOnly.Concat(L("6", "2", "70cm")), StationBands.Propose(Array.Empty<string>(), "Icom IC-705"));
        Assert.Equal(HfOnly.Append("6"), StationBands.Propose(Array.Empty<string>(), "Icom IC-7610"));
        Assert.Equal(HfOnly.Concat(L("6", "2")), StationBands.Propose(Array.Empty<string>(), "Yaesu FTDX10", transverterLoMHz: 116));
        Assert.Equal(L("2", "3cm"), StationBands.Propose(new[] { "3cm" }, "", rigKHz: 144300));
        // tabella per banda: valgono i suoi transverter, non le bande dove si va diretti
        var table = new[] { new BandRow { Band = "70cm", Xvtr = true, LoMHz = 404 }, new BandRow { Band = "23cm", Xvtr = true, LoMHz = 1268 }, new BandRow { Band = "6", MaxW = 50 } };
        Assert.Equal(L("70cm", "23cm"), StationBands.FromTable(table)); Assert.Empty(StationBands.FromTable(null));
        Assert.Equal(L("2", "70cm", "23cm"), StationBands.Propose(new[] { "2" }.Concat(StationBands.FromTable(table)), ""));
    }

    [Fact]
    public void Le_bande_dei_log_si_leggono_anche_da_un_log_rovinato()
    {
        var dir = Directory.CreateTempSubdirectory("ya-bande").FullName;
        try
        {
            var def = new YaContest.Core.Contest.ContestDefinition { Id = "PROVA" };
            var s = new ContestSession(def, new StationInfo(), null, Path.Combine(dir, "a.yalog"));
            s.Add(new Qso { Call = "I1AAA", Band = "2", FreqKHz = 144300, TimeUtc = DateTime.UtcNow });
            File.AppendAllText(Path.Combine(dir, "b.yalog"), "{\"Op\":\"add\",\"Q\":{\"Band\":\"40\"\nroba {{{\n{\"Band\":\"999\"}");
            File.WriteAllText(Path.Combine(dir, "vecchio.yalog"), "{\"Band\":\"80\"}"); File.SetLastWriteTimeUtc(Path.Combine(dir, "vecchio.yalog"), DateTime.UtcNow.AddDays(-500));
            Assert.Equal(new[] { "2", "40" }, StationBands.FromLogs(dir, DateTime.UtcNow).OrderBy(x => x));
            Assert.Empty(StationBands.FromLogs(Path.Combine(dir, "non-c-e"), DateTime.UtcNow));
        }
        finally { try { Directory.Delete(dir, true); } catch (IOException) { } }
    }

    [Fact]
    public void Le_bande_non_scelte_si_nascondono_ma_non_quella_della_radio_ne_quelle_a_log()
    {
        var contest = L("80", "40", "20", "2");
        Assert.Equal(contest, StationBands.Visible(contest, null));
        Assert.Equal(L("80", "40", "20"), StationBands.Visible(contest, HfOnly));
        Assert.Equal(contest, StationBands.Visible(contest, HfOnly, current: "2"));
        Assert.Equal(contest, StationBands.Visible(contest, HfOnly, logged: new[] { "2" }));
        // nessuna banda del contest fra quelle scelte: si vedono tutte
        Assert.Equal(L("2", "70cm"), StationBands.Visible(L("2", "70cm"), HfOnly));
        Assert.True(StationBands.IsHidden("2", HfOnly)); Assert.False(StationBands.IsHidden("20", HfOnly));
        Assert.False(StationBands.IsHidden("2", null)); Assert.False(StationBands.IsHidden("", HfOnly));
        Assert.Equal("144 MHz non è fra le bande di questa postazione", StationBands.HiddenText("2"));
    }

    [Fact]
    public void Il_contest_parte_da_una_banda_scelta()
    {
        Assert.Equal("2", StationBands.First(L("6", "2", "70cm"), null));
        Assert.Equal("70cm", StationBands.First(L("6", "2", "70cm"), L("70cm")));
        Assert.Equal("2", StationBands.First(L("6", "2", "70cm"), HfOnly));
        Assert.Equal("40", StationBands.First(L("80", "40"), L("40")));
        Assert.Null(StationBands.First(L(), HfOnly));
    }

    [Fact]
    public void Il_modulo_VHF_serve_solo_con_una_banda_scelta_da_50_MHz_in_su()
    {
        Assert.True(StationBands.WantsVhfModule(L("2", "70cm"), L("20", "2"), "20"));   // contest VHF: subito, dovunque sia la radio
        Assert.False(StationBands.WantsVhfModule(L("80", "40"), StationBands.Everything.ToList(), "2"));   // contest HF
        Assert.False(StationBands.WantsVhfModule(L("2", "70cm"), HfOnly, "2"));
        Assert.False(StationBands.WantsVhfModule(L("2"), null, "2"));   // mai scelte: come prima
        Assert.False(StationBands.WantsVhfModule(L(), L("2"), "2"));
    }

    [Fact]
    public void Nei_contest_con_HF_e_VHF_il_modulo_aspetta_che_si_vada_in_VHF()
    {
        var party = L("80", "40", "20", "6", "2"); var mine = HfOnly.Append("6").ToList();
        Assert.False(StationBands.WantsVhfModule(party, mine, "20"));
        Assert.True(StationBands.WantsVhfModule(party, mine, "6"));
        Assert.False(StationBands.WantsVhfModule(party, mine, "2"));      // non è fra le bande scelte
        Assert.False(StationBands.WantsVhfModule(party, StationBands.Everything.ToList(), "70cm"));   // non è del contest

        // una volta sola: chiuso dall'utente, non torna tornando in VHF
        var g = new VhfModuleGate();
        VhfModuleStep On(string band, string contest = "QP_TX") => g.Next(contest, StationBands.WantsVhfModule(party, mine, band), false, false);
        Assert.Equal(VhfModuleStep.None, On("20")); Assert.Equal(VhfModuleStep.Open, On("6"));
        Assert.Equal(VhfModuleStep.None, On("20")); Assert.Equal(VhfModuleStep.None, On("6"));
        Assert.Equal(VhfModuleStep.Open, On("6", "ARRLFD"));
    }

    [Fact]
    public void Il_modulo_VHF_si_apre_una_volta_per_contest()
    {
        var g = new VhfModuleGate();
        Assert.Equal(VhfModuleStep.None, g.Next("CQWW", false, false, false));
        Assert.Equal(VhfModuleStep.Open, g.Next("IARUVHF", true, false, false));
        Assert.Equal(VhfModuleStep.None, g.Next("IARUVHF", true, false, false));   // chiuso dall'utente: non torna
        Assert.Equal(VhfModuleStep.None, g.Next("CQWW", false, false, false));
        Assert.Equal(VhfModuleStep.Open, g.Next("IARUVHF", true, false, false));   // contest cambiato e ripreso
        // già aperto a mano: una copia sola, e chiudendolo non si riapre
        Assert.Equal(VhfModuleStep.None, g.Next("EDI2", true, true, true));
        Assert.Equal(VhfModuleStep.None, g.Next("EDI2", true, false, false));
    }

    [Fact]
    public void Il_modulo_ancora_in_chiusura_si_aspetta()
    {
        var g = new VhfModuleGate();
        Assert.Equal(VhfModuleStep.Wait, g.Next("A", true, false, true));
        Assert.Equal(VhfModuleStep.Open, g.Next("A", true, false, false));
        for (int i = 0; i < VhfModuleGate.MaxWaits; i++) Assert.Equal(VhfModuleStep.Wait, g.Next("B", true, false, true));
        Assert.Equal(VhfModuleStep.None, g.Next("B", true, false, true));   // resta aperto per conto suo: niente seconda copia
        Assert.Equal(VhfModuleStep.None, g.Next("B", true, false, false));
    }

    [Fact]
    public void Riassunto_delle_bande_e_bande_in_comune()
    {
        Assert.Equal("", StationBands.Summary(null));
        Assert.Equal("tutte", StationBands.Summary(StationBands.Everything.ToList()));
        Assert.Equal("HF, 144, 432 MHz, 10 GHz", StationBands.Summary(HfOnly.Concat(L("3cm", "70cm", "2")).ToList()));
        Assert.Equal("80, 40 m", StationBands.Summary(L("40", "80")));

        var peers = new (string, List<string>?)[] { ("IO", L("2", "20")), ("VHF", L("2", "70cm")), ("VECCHIA", null) };
        var s = StationBands.Shared("IO", L("2", "20"), peers, L("2", "70cm"));
        Assert.Equal("Stesse bande su più postazioni: VHF ha anche 144 MHz", s.Text);
        Assert.Equal(s.Key, StationBands.Shared("IO", L("2", "20"), peers, L()).Key);                        // non dipende dal contest
        Assert.Same(StationBands.SharedBands.None, StationBands.Shared("IO", L("2", "20"), peers, L("20")));   // banda che il contest non usa
        Assert.Same(StationBands.SharedBands.None, StationBands.Shared("IO", L("20"), peers, L()));
        Assert.Same(StationBands.SharedBands.None, StationBands.Shared("IO", null, peers, L()));
    }

    /// <summary>Come viaggia in rete (PeerJson).</summary>
    static readonly JsonSerializerOptions Wire = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull, Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } };

    /// <summary>Lo stato com'era prima di questa versione: una postazione vecchia deve leggere il nuovo, e viceversa.</summary>
    sealed class OldStatus { public string Station { get; set; } = ""; public string Band { get; set; } = ""; public double FreqKHz { get; set; } }

    [Fact]
    public void Le_bande_in_rete_non_disturbano_le_versioni_vecchie()
    {
        var j = JsonSerializer.Serialize(new StationStatus { Station = "VHF", Band = "2", FreqKHz = 144300, Bands = L("2", "70cm") }, Wire);
        Assert.Equal("2", JsonSerializer.Deserialize<OldStatus>(j, Wire)!.Band);
        Assert.Equal(L("2", "70cm"), JsonSerializer.Deserialize<StationStatus>(j, Wire)!.Bands);
        var old = JsonSerializer.Serialize(new OldStatus { Station = "HF", Band = "20" }, Wire);
        var st = JsonSerializer.Deserialize<StationStatus>(old, Wire)!;
        Assert.Null(st.Bands);
        Assert.DoesNotContain("bands", JsonSerializer.Serialize(st, Wire));
        var rows = StationRow.Build("HF", new[] { st, JsonSerializer.Deserialize<StationStatus>(j, Wire)! }, Array.Empty<TxLease>(), Array.Empty<SharedQso>());
        Assert.Equal(new[] { "", "144, 432 MHz" }, rows.Select(r => r.BandsText));
    }
}
