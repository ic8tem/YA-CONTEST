// YA-CONTEST — GPL-3.0-or-later
// Tabella per banda: transverter giusto cambiando banda, IF impossibile, amplificatore sulla banda vera, tempi del PTT e preamplificatore sul palo.
using YaContest.App;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class BandSetupTests
{
    static BandRow X(string band, double lo, bool inv = false) => new() { Band = band, Xvtr = true, LoMHz = lo, Inverted = inv };
    static readonly BandRow[] Rows = { X("2", 116), X("3cm", 9936), new() { Band = "70cm", LeadMs = 80, TailMs = 120 } };
    static readonly string[] Vhf = { "2", "70cm", "3cm" };

    [Theory]
    [InlineData(28300, "2", "2")]            // già sui 144: resta lì
    [InlineData(28300, "10", "10")]          // scelti i 10 metri diretti: resta lì
    [InlineData(28300, "20", "10")]          // arrivato girando la manopola: banda diretta
    [InlineData(14250, "2", "20")]           // dai 144 la radio va sui 20 metri: diretta
    [InlineData(432200, "70cm", "70cm")]
    [InlineData(432200, "3cm", "3cm")]       // 10368,2 MHz con IF 432
    [InlineData(432200, "2", "70cm")]
    public void La_banda_vera_dalla_frequenza_della_radio(double ifKHz, string now, string want) => Assert.Equal(want, BandSetup.Resolve(Rows, ifKHz, now, null));

    [Fact]
    public void In_un_contest_VHF_i_28_MHz_sono_i_144_col_transverter()
    {
        Assert.Equal("2", BandSetup.Resolve(Rows, 28300, "", Vhf));
        Assert.Equal("70cm", BandSetup.Resolve(Rows, 432200, "", Vhf));
        Assert.Equal("10", BandSetup.Resolve(Rows, 28300, "", new[] { "10", "20" }));
        Assert.Null(BandSetup.Resolve(Rows, 5000, "2", null));   // fuori da tutto: resta quella di adesso
        Assert.Equal("2", BandSetup.Resolve(new[] { X("2", 116), X("10", 5) }, 28300, "", null));
    }

    [Fact]
    public void Frequenze_avanti_e_indietro()
    {
        Assert.Equal(28300, Rows[0].ToIf(144300), 3); Assert.Equal(144300, Rows[0].ToRf(28300), 3);
        Assert.Equal(432200, Rows[1].ToIf(10368200), 3);
        var inv = X("2", 172.3, true); Assert.Equal(28000, inv.ToIf(144300), 3); Assert.Equal(144300, inv.ToRf(28000), 3);
        Assert.Equal(7050, new BandRow { Band = "40" }.ToIf(7050));
    }

    [Theory]
    [InlineData("2", 116, 144300, true)]
    [InlineData("2", 116, 147900, true)]      // 31,9 MHz: fuori dai 10 metri ma le radio ci vanno
    [InlineData("70cm", 116, 432200, false)]  // oscillatore dei 144: la radio andrebbe a 316 MHz
    [InlineData("23cm", 116, 1296200, false)] // la radio andrebbe a 1180 MHz: troppo fuori dai 23 cm
    [InlineData("23cm", 1152, 1296200, true)]
    [InlineData("6", 116, 50150, false)]      // IF negativa
    [InlineData("2", 0, 144300, false)]       // oscillatore mancante
    public void IF_impossibile_si_dice_e_non_si_trasmette(string band, double lo, double rf, bool ok) => Assert.Equal(ok, BandSetup.Problem(X(band, lo), rf) == null);

    [Fact]
    public void Banda_diretta_mai_un_problema() { Assert.Null(BandSetup.Problem(null, 50150)); Assert.Null(BandSetup.Problem(Rows[2], 432200)); }

    [Theory]
    [InlineData(116, false, "2")]
    [InlineData(404, false, "70cm")]
    [InlineData(22, false, "6")]
    [InlineData(42, false, "4")]
    [InlineData(1268, false, "23cm")]
    [InlineData(1152, false, "23cm")]
    [InlineData(9936, false, "3cm")]
    [InlineData(10224, false, "3cm")]
    [InlineData(24048, false, "1.2cm")]
    [InlineData(172.3, true, "2")]
    [InlineData(600, false, null)]
    [InlineData(0, false, null)]
    public void Il_transverter_unico_di_prima_diventa_la_riga_della_sua_banda(double lo, bool inv, string? band)
    {
        var r = BandSetup.Convert(lo, inv);
        Assert.Equal(band, r?.Band);
        if (r != null) { Assert.Equal((lo, inv, true, false), (r.LoMHz, r.Inverted, r.Xvtr, r.NoAmp)); Assert.Equal((50, 30), BandSetup.Ptt(new[] { r }, r.Band, 50, 30, 200)); }
    }

    [Fact]
    public void WSJTX_senza_transverter_impostato_finisce_sulla_banda_vera()
    {
        Assert.Equal(144174, BandSetup.Real(Rows, "2", 28174), 3);
        Assert.Equal(144174, BandSetup.Real(Rows, "2", 144174), 3);   // lo spostamento l'ha già messo lui
        Assert.Equal(28074, BandSetup.Real(Rows, "10", 28074), 3);
        Assert.Equal(14074, BandSetup.Real(Rows, "2", 14074), 3);
        Assert.Equal(28074, BandSetup.Real(null, "2", 28074), 3);
    }

    [Fact]
    public void Tempi_del_PTT_per_banda()
    {
        var rows = new[] { new BandRow { Band = "70cm", LeadMs = 80, TailMs = 120 }, new BandRow { Band = "2", Preamp = true, LeadMs = 60 }, new BandRow { Band = "6", Preamp = true, LeadMs = 300 } };
        // chi non tocca niente tiene i valori di oggi su ogni banda
        foreach (var b in Band.All) { Assert.Equal((50, 30), BandSetup.Ptt(new List<BandRow>(), b.Name, 50, 30, 200)); Assert.Equal((50, 30), BandSetup.Ptt(null, b.Name, 50, 30, 200)); Assert.Equal(0, BandSetup.Floor(null, b.Name, 200)); }
        Assert.Equal((80, 120), BandSetup.Ptt(rows, "70cm", 50, 30, 200));
        Assert.Equal((200, 30), BandSetup.Ptt(rows, "2", 50, 30, 200));     // 60 ms scritti: troppo pochi per i relè
        Assert.Equal((300, 30), BandSetup.Ptt(rows, "6", 50, 30, 200));
        Assert.Equal((50, 30), BandSetup.Ptt(rows, "20", 50, 30, 200));
        Assert.Equal((80, 200, 300, 0), (BandSetup.Floor(rows, "70cm", 200), BandSetup.Floor(rows, "2", 200), BandSetup.Floor(rows, "6", 200), BandSetup.Floor(rows, "20", 200)));
    }

    [Fact]
    public void Una_riga_uguale_a_niente_non_si_salva()
    {
        Assert.True(new BandRow { Band = "20" }.IsDefault);
        foreach (var r in new[] { X("2", 116), new BandRow { NoAmp = true }, new BandRow { MaxW = 5 }, new BandRow { LeadMs = 0 }, new BandRow { TailMs = 10 }, new BandRow { Preamp = true } }) Assert.False(r.IsDefault);
    }

    sealed class Amp : IAmpTarget
    {
        public double KHz; public bool Connected => true; public bool? Operate { get; set; } = true; public bool Transmitting => false; public string Band => ""; public string Fault => "";
        public Task SetOperate(bool on) { Operate = on; return Task.CompletedTask; }
        public void FollowKHz(double khz) => KHz = khz;
        public void SetTransmitting(bool tx) { }
    }

    [Fact]
    public void Lamplificatore_segue_la_banda_vera_mai_la_IF()
    {
        var a = new Amp(); var excluded = Rows.Append(new BandRow { Band = "6", NoAmp = true }).Where(r => r.NoAmp).Select(r => r.Band).ToList();
        var g = new AmpBandGuard(a, () => new AmpBandOptions { AmpType = "acom", Excluded = excluded }, () => null, _ => { });
        g.OnFrequency(14200); Assert.Equal(14200, a.KHz); Assert.True(a.Operate);
        g.OnFrequency(BandSetup.Row(Rows, "2")!.ToRf(28300));   // radio a 28,3 MHz, si lavora a 144: un ampli HF non va in 10 metri
        Assert.Equal(14200, a.KHz); Assert.False(a.Operate);
        a.Operate = true;
        g.OnFrequency(50150); Assert.Equal(14200, a.KHz); Assert.False(a.Operate);   // «ampli» tolto dalla riga dei 6 m
    }
}
