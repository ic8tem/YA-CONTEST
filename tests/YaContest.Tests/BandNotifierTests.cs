// YA-CONTEST — GPL-3.0-or-later
// La banda vera ad amplificatore e dispositivo SO2R quando la radio non cambia frequenza (due bande con la stessa IF), e le decisioni sulla banda
// alla prima lettura e con WSJT-X senza CAT. Chi non ha transverter non vede niente di diverso.
using Xunit;
using YaContest.App;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class BandNotifierTests
{
    static BandRow X(string band, double lo) => new() { Band = band, Xvtr = true, LoMHz = lo };
    static readonly BandRow[] Rows = { X("2", 116), X("70cm", 404), X("23cm", 1268) };   // tutti con la radio a 28 MHz

    sealed class Amp : IAmpTarget
    {
        public readonly List<string> Log = new(); public bool Confirms = true; public bool Tx;
        public bool Connected => true; public bool? Operate { get; set; } = true; public bool Transmitting => Tx; public string Band => ""; public string Fault => "";
        void Add(string s) { lock (Log) Log.Add(s); }
        public Task SetOperate(bool on) { Add(on ? "OPER" : "STBY"); if (Confirms) Operate = on; return Task.CompletedTask; }
        public void FollowKHz(double khz) => Add("BANDA " + khz);
        public void SetTransmitting(bool tx) { }
        public override string ToString() { lock (Log) return string.Join(",", Log); }
    }

    /// <summary>Amplificatore HF (fuori dai 144 in su deve stare in STBY) e dispositivo SO2R, che scrivono nello stesso registro.</summary>
    static (BandNotifier N, Amp A, AmpBandGuard G, List<string> Toasts) Make(bool confirms = true)
    {
        var a = new Amp { Confirms = confirms }; var toasts = new List<string>();
        var g = new AmpBandGuard(a, () => new AmpBandOptions { AmpType = "acom" }, () => null, _ => { });
        return (new BandNotifier(() => g, (k, _) => { lock (a.Log) a.Log.Add("SO2R " + k); }, () => true, t => { lock (toasts) toasts.Add(t); }) { ConfirmMs = 200 }, a, g, toasts);
    }

    static bool Wait(Func<bool> ok) { var t = Environment.TickCount64; while (Environment.TickCount64 - t < 8000) { if (ok()) return true; Thread.Sleep(10); } return ok(); }

    [Theory]
    [InlineData(28300, 144300, true)]        // dai 10 metri diretti ai 144: la radio resta a 28,300
    [InlineData(28200, 1296200, true)]       // da 432,200 a 1296,200
    [InlineData(28200, 28200, true)]         // e dai 144 ai 10 metri diretti
    [InlineData(28300, 432200, false)]       // la IF cambia: la annuncia la radio
    public void Cambiare_banda_senza_che_la_radio_si_muova(double rig, double rf, bool silent) => Assert.Equal(silent, BandSetup.Silent(Rows, rig, rf));

    [Fact]
    public void Senza_transverter_non_cambia_niente()
    {
        // tabella mai fatta, vuota, o con sole potenze e tempi: nessun avviso in più, qualunque sia la frequenza chiesta
        foreach (var rows in new[] { null, new List<BandRow>(), new List<BandRow> { new() { Band = "2", MaxW = 50, LeadMs = 80, NoAmp = true } } })
            foreach (var b in Band.All) { Assert.False(BandSetup.Silent(rows, b.LowKHz, b.LowKHz)); Assert.Null(BandSetup.Problem(BandSetup.Row(rows, b.Name), b.LowKHz)); }
        // la radio annuncia la banda: amplificatore e dispositivo SO2R subito, nello stesso ordine di prima, anche se lo STBY non è confermato
        var (n, a, _, toasts) = Make(confirms: false);
        n.Tell(14200, false); n.Tell(144300, false); n.Tell(21200, false);
        Assert.Equal("BANDA 14200,SO2R 14200,STBY,SO2R 144300,BANDA 21200,SO2R 21200", a.ToString());
        Assert.False(n.Flush()); Assert.Empty(toasts);
    }

    [Fact]
    public void Lamplificatore_va_in_STBY_anche_se_la_radio_resta_a_28_MHz()
    {
        var (n, a, _, _) = Make();
        n.Tell(28300, true); Assert.True(a.Operate);
        n.Tell(144300, true, silent: true);
        Assert.False(a.Operate); Assert.Equal("BANDA 28300,SO2R 28300,STBY,SO2R 144300", a.ToString());
        n.Tell(28300, true, silent: true);   // e tornando ai 10 metri
        Assert.Contains("BANDA 28300,OPER", a.ToString());
    }

    [Fact]
    public void Il_dispositivo_SO2R_cambia_solo_a_STBY_confermato()
    {
        var (n, a, _, toasts) = Make(confirms: false);
        n.Tell(28300, true); n.Tell(144300, true, silent: true);
        Assert.True(Wait(() => { lock (toasts) return toasts.Count > 0; }));   // antenne e transverter restano dov'erano: col PTT a mano si va sui 10 metri
        Assert.DoesNotContain("SO2R 144300", a.ToString());
        a.Operate = false;
        Assert.True(Wait(() => a.ToString().EndsWith("SO2R 144300"))); Assert.Single(toasts);
        Assert.False(n.Flush());
    }

    [Fact]
    public void Prima_del_PTT_del_programma_il_dispositivo_riceve_la_banda_che_aspettava()
    {
        var (n, a, _, _) = Make(confirms: false); n.ConfirmMs = 60_000;
        n.Tell(144300, true, silent: true); Assert.DoesNotContain("SO2R", a.ToString());
        Assert.True(n.Flush()); Assert.EndsWith("SO2R 144300", a.ToString());
        Thread.Sleep(150); Assert.Single(a.Log.Where(x => x == "SO2R 144300"));
        // ripensandoci prima della conferma vale l'ultima banda
        n.Tell(144300, true, silent: true); n.Tell(28300, true, silent: true); Thread.Sleep(150);
        Assert.Single(a.Log.Where(x => x == "SO2R 144300")); Assert.EndsWith("SO2R 28300", a.ToString());
    }

    [Fact]
    public void Banda_cambiata_in_trasmissione_si_riprende_alla_fine()
    {
        var (n, a, g, _) = Make();
        g.SetTransmitting(true); n.Tell(144300, true, silent: true); Assert.DoesNotContain("STBY", a.ToString());   // mai comandi in trasmissione
        g.SetTransmitting(false); Assert.Contains("STBY", a.ToString()); Assert.False(a.Operate);
        // PTT a mano: lo dice l'amplificatore
        a.Operate = true; a.Log.Clear(); a.Tx = true; n.Tell(432200, true, silent: true); g.OnStateChanged(); Assert.DoesNotContain("STBY", a.ToString());
        a.Tx = false; g.OnStateChanged(); Assert.Contains("STBY", a.ToString());
    }

    [Fact]
    public void RIT_o_split_toccati_in_trasmissione_non_fanno_dimenticare_la_banda()
    {
        var (n, a, g, _) = Make();
        g.SetTransmitting(true); n.Tell(144300, true, silent: true); n.Tell(144300, true); n.Tell(144301, true); Assert.DoesNotContain("STBY", a.ToString());
        g.SetTransmitting(false); Assert.Contains("STBY", a.ToString()); Assert.False(a.Operate);
        // senza una banda in sospeso alla fine non si ridice niente
        a.Operate = true; n.Tell(28300, true); a.Log.Clear(); g.SetTransmitting(true); n.Tell(28310, true); int k = a.Log.Count; g.SetTransmitting(false); Assert.Equal(k, a.Log.Count);
    }

    // ------------------------------------------------------------------ che banda è

    [Fact]
    public void WSJTX_senza_CAT_decide_la_banda_lui_col_contest()
    {
        string[] hf = { "80", "40", "20", "15", "10" }, vhf = { "2", "70cm" };
        Assert.Equal(28074, BandSetup.RealNoCat(Rows, 28074, hf), 3);      // ieri i 144, oggi i 10 metri
        Assert.Equal(28074, BandSetup.RealNoCat(Rows, 28074, null), 3);
        Assert.Equal(144174, BandSetup.RealNoCat(Rows, 28174, vhf), 3);
        Assert.Equal(144174, BandSetup.RealNoCat(new[] { X("2", 116), X("23cm", 1152) }, 144174, new[] { "2", "23cm" }), 3);   // lo spostamento l'ha già messo lui
        Assert.Equal(14074, BandSetup.RealNoCat(Rows, 14074, vhf), 3);
    }

    [Fact]
    public void La_banda_salvata_non_vale_in_un_contest_che_non_la_prevede()
    {
        string[] cqww = { "160", "80", "40", "20", "15", "10" };
        Assert.Equal("10", BandSetup.Resolve(Rows, 28025, BandSetup.Remembered("2", cqww), cqww));
        Assert.Equal("2", BandSetup.Resolve(Rows, 28300, BandSetup.Remembered("2", new[] { "2", "70cm" }), new[] { "2", "70cm" }));
        foreach (var none in new[] { null, Array.Empty<string>() }) Assert.Equal("2", BandSetup.Remembered("2", none));
    }
}
