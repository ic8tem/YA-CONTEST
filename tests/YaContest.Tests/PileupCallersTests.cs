// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;

namespace YaContest.Tests;

public class PileupCallersTests
{
    static readonly DateTime T = new(2026, 12, 25, 12, 0, 0, DateTimeKind.Utc);
    static PileupCaller C(string call, double khz, double snr, double min = 0) => new(call, khz, snr, false, "CW", T.AddMinutes(min));

    [Fact]
    public void Nuovi_e_forti_prima_lavorati_in_fondo_e_solo_chi_chiama()
    {
        var p = new PileupCallers();
        p.Heard(C("DL1ABC", 7026.2, 20), false); p.Heard(C("F5XYZ", 7027.1, 30), false); p.Heard(C("K1ZZ", 7028, 10), false); p.Heard(C("JA1AAA", 7026.8, 12), false);
        p.Heard(C("S51DX", 7027.5, 40), true);      // chiama CQ: non chiama noi
        p.Heard(C("IK1ABC", 7025.1, 40), false);    // sulla frequenza di trasmissione
        p.Heard(C("OE3XYZ", 7060, 40), false);      // troppo lontano
        Assert.Equal(new[] { "K1ZZ", "DL1ABC", "JA1AAA", "F5XYZ" }, p.List(7025, T, c => c.Call == "F5XYZ" ? 9 : c.Call == "K1ZZ" ? 1 : 2).Select(c => c.Call));
    }

    [Fact]
    public void Chi_si_sposta_vale_dov_e_adesso_chi_smette_sparisce_e_cambiando_TX_si_riparte()
    {
        var p = new PileupCallers();
        p.Heard(C("DL1ABC", 7026, 20), false); p.Heard(C("K1ZZ", 7027, 10), false);
        p.Heard(C("DL1ABC", 7028, 15, 3), false);
        var l = p.List(7025, T.AddMinutes(5), _ => 0);
        Assert.Equal(("DL1ABC", 7028.0), (Assert.Single(l).Call, l[0].FreqKHz));
        p.Heard(C("DL1ABC", 7028, 15, 5), true); Assert.Empty(p.List(7025, T.AddMinutes(5), _ => 0));   // adesso chiama CQ
        p.Heard(C("K1ZZ", 7027, 10, 5), false); Assert.Empty(p.List(7022, T.AddMinutes(5), _ => 0));     // TX spostata
    }
}
