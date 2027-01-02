using YaContest.Core.Contest;
using Xunit;

namespace YaContest.Tests;

/// <summary>Giro del cursore con Tab, Maiusc+Tab, Spazio e Invio: nominativo, RST tx, RST rx, numero, locatore.</summary>
public class EntryFocusTests
{
    static readonly bool[] Vhf = { true, false, false };      // RST rx già scritto, numero, locatore

    static string Tour(bool back, bool every, bool[] f)
    {
        int p = EntryFocus.Call; var s = "0";
        for (int i = 0; i < f.Length + 2; i++) { p = EntryFocus.Next(p, f, back, every); s += p; if (p == 0) break; }
        return s;
    }

    [Fact] public void Tab_passa_per_tutti_i_campi_e_torna_al_nominativo() => Assert.Equal("012340", Tour(false, true, Vhf));
    [Fact] public void Maiusc_Tab_torna_indietro_per_tutti() => Assert.Equal("043210", Tour(true, true, Vhf));
    [Fact] public void Invio_ed_ESM_saltano_i_rapporti_gia_scritti() => Assert.Equal("0340", Tour(false, false, Vhf));
    [Fact] public void Un_rapporto_vuoto_non_si_salta() => Assert.Equal("02340", Tour(false, false, new[] { false, false, false }));
    [Fact] public void Dal_rapporto_inviato_si_va_avanti_anche_veloce() => Assert.Equal(3, EntryFocus.Next(EntryFocus.SentRst, Vhf, false, false));
    [Fact] public void Solo_il_rapporto_da_ricevere() => Assert.Equal("0120", Tour(false, true, new[] { true }));
    [Fact] public void Senza_campi_da_ricevere() => Assert.Equal("010", Tour(false, true, System.Array.Empty<bool>()));

    [Theory]
    [InlineData(true, "59", 1, 2)] [InlineData(true, "599", 1, 2)] [InlineData(true, "59S", 1, 2)]
    [InlineData(true, "", 0, 0)] [InlineData(true, null, 0, 0)] [InlineData(false, "JN54AA", 0, 6)]
    public void Nel_rapporto_e_scelta_la_seconda_cifra(bool rst, string? text, int a, int b) => Assert.Equal((a, b), EntryFocus.Selection(rst, text));
}
