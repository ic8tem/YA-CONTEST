// YA-CONTEST — GPL-3.0-or-later
// L'IC-7610 riceve solo da 30 kHz a 60 MHz (HF e 6 m): sopra serve il transverter della radio, e il panadapter
// mostra la frequenza vera (IF + oscillatore) solo se il transverter impostato porta la banda dentro la copertura.
// Senza, una scala «144 MHz» sarebbe falsa: al suo posto un avviso.
using YaContest.Core.Model;
using YaContest.Sdr;

namespace YaContest.Panadapter;

public static class Ic7610Range
{
    /// <summary>Copertura in ricezione dell'IC-7610 (kHz).</summary>
    public const double MinKHz = 30, MaxKHz = 60000;

    /// <summary>Nome della banda per i messaggi: "2 m", "70cm", "6 m"; fuori dalle bande la frequenza in MHz.</summary>
    public static string BandLabel(double rfKHz)
    {
        var b = Band.FromKHz(rfKHz);
        if (b == null) return (rfKHz / 1000).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture) + " MHz";
        return b.Name.All(char.IsDigit) ? b.Name + " m" : b.Name;
    }

    /// <summary>
    /// Avviso per il panadapter dell'IC-7610 sulla frequenza vera <paramref name="rfKHz"/> con il transverter della radio
    /// <paramref name="rigXvtr"/>; null se la scala è vera. Regola: sopra i 6 m (da 60 MHz in su) il transverter è
    /// obbligatorio e la sua IF deve cadere nella copertura della radio; con il transverter acceso vale lo stesso anche
    /// in basso (IF fuori copertura = scala sbagliata).
    /// </summary>
    public static string? Warning(double rfKHz, Transverter rigXvtr)
    {
        if (rfKHz <= 0) return null;   // radio non ancora letta
        if (!rigXvtr.Enabled)
            return rfKHz > MaxKHz ? $"IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda {BandLabel(rfKHz)}" : null;
        double ifKHz = rigXvtr.ToIf(rfKHz * 1000) / 1000;
        if (ifKHz >= MinKHz && ifKHz <= MaxKHz) return null;
        var lo = (rigXvtr.LoHz / 1e6).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
        if (rfKHz > MaxKHz)
            return $"IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda {BandLabel(rfKHz)} — " +
                   $"con l'oscillatore di {lo} MHz la IF sarebbe {(ifKHz / 1000).ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)} MHz, fuori dalla copertura della radio";
        return $"IC-7610: il transverter (oscillatore {lo} MHz) non serve sulla banda {BandLabel(rfKHz)} — spegnilo in Impostazioni › Radio › Transverter";
    }

    /// <summary>Centro dell'I/Q dell'IC-7610 (Hz sulla sua frequenza, cioè la IF del transverter) per la frequenza vera della radio.</summary>
    public static double CenterHz(double rfKHz, Transverter rigXvtr, double offsetHz) => rigXvtr.ToIf(rfKHz * 1000) + offsetHz;
}
