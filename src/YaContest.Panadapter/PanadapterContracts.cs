// YA-CONTEST — GPL-3.0-or-later
// Ciò che il panadapter condiviso chiede a chi lo ospita: YA-CONTEST (radio, log e cluster in casa) oppure il modulo
// YA-CONTEST-VHF (radio e log nel principale, raggiunti col collegamento locale).
using Avalonia.Media;

namespace YaContest.Panadapter;

/// <summary>Impostazioni del panadapter (velocità, media, colori, scala, spot, skimmer): stessi nomi nei due programmi.</summary>
public interface IPanadapterSettings
{
    int PanWfRowsPerSec { get; set; }
    int PanAvg { get; set; }
    string PanPalette { get; set; }
    bool PanSpots { get; set; }
    double PanFloorDb { get; set; }
    double PanRangeDb { get; set; }
    bool PanAutoFloor { get; set; }
    /// <summary>Larghezza mostrata (Hz) intorno alla frequenza della radio; 0 = tutta la banda ricevuta.</summary>
    double PanSpanHz { get; set; }
    /// <summary>Skimmer CW sull'I/Q.</summary>
    bool SkimmerOn { get; set; }
    /// <summary>Skimmer RTTY sull'I/Q.</summary>
    bool RttySkimmerOn { get; set; }
    /// <summary>Skimmer CW sperimentale dallo scopio della radio (senza I/Q).</summary>
    bool ScopeSkimmerOn { get; set; }
    void Save();
}

/// <summary>
/// Un'etichetta sopra lo spettro: spot del cluster, frequenza annunciata nella chat ON4KST (Kst) o nominativo dello
/// skimmer (Source "skim"/"beacon"). Status come la band map: "doppio", "molt.", "molt.2", "nuovo", "beacon", "non collegabile".
/// </summary>
public sealed record PanLabel(double FreqKHz, string Call, string Spotter, string Comment, DateTime Time, string Status, bool Kst, string Source, string Text, object? Tag = null)
{
    public const string Skimmer = "skim", Beacon = "beacon", ClusterBeacon = "bcn";
    /// <summary>Ingombro in SSB (kHz) visto sullo spettro; 0 = non è un segno SSB.</summary>
    public double WidthKHz { get; init; }
    public bool IsBeacon => Source is Beacon or ClusterBeacon;
    public bool IsSkimmer => Source is Skimmer or Beacon;
}

/// <summary>Chi ospita il panadapter: frequenze, transverter, spot e azioni (QSY, split, clic sugli spot).</summary>
public interface IPanadapterHost
{
    /// <summary>Nome della sorgente per titoli e messaggi ("SDRplay", "IC-7610").</summary>
    string SourceName { get; }
    /// <summary>Testo finché non arrivano dati.</summary>
    string WaitText { get; }
    /// <summary>Avviso che sostituisce la scala (es. IC-7610 sopra i 50 MHz senza transverter): null = tutto a posto.</summary>
    string? ScaleWarning { get; }
    /// <summary>Il centro dello spettro segue la radio a ogni QSY (IC-7610): la cascata scorre di lato.</summary>
    bool CenterFollowsRig { get; }
    /// <summary>Centro della sorgente adesso: una riga in coda può portare ancora quello di prima del QSY (null = non si sa).</summary>
    double? SourceCenterHz => null;
    /// <summary>Lo spettro è quello dello scopio della radio, non I/Q: c'è solo lo skimmer CW sperimentale.</summary>
    bool FromScope { get; }
    /// <summary>Frequenza vera della radio (kHz).</summary>
    double RigKHz { get; }
    /// <summary>Frequenza vera di trasmissione in split (kHz), null senza split.</summary>
    double? SplitTxKHz { get; }
    /// <summary>Frequenza vera (kHz) di un punto dello spettro (Hz sulla IF della sorgente I/Q).</summary>
    double IfToRfKHz(double ifHz);
    /// <summary>Frequenza sulla IF della sorgente I/Q (Hz) per una frequenza vera (kHz).</summary>
    double RfToIfHz(double rfKHz);
    /// <summary>Etichette fra due frequenze vere (kHz).</summary>
    IReadOnlyList<PanLabel> Labels(double loKHz, double hiKHz);
    void GoToLabel(PanLabel l);
    /// <summary>Fetta da ingrandire con lo spettro fine (Hz rispetto al centro della sorgente); larghezza 0 = nessuna. Senza I/Q non fa niente.</summary>
    void SetZoom(double offsetHz, double spanHz);
    void SetFrequency(double rfKHz);
    void SetSplitTx(double rfKHz);
    void SplitOff();
    /// <summary>Stato dello skimmer per la barra ("" se spento).</summary>
    string SkimmerStatus { get; }
    /// <summary>Skimmer acceso/spento dalla barra; <paramref name="cw"/> = è stato toccato proprio lo skimmer CW.</summary>
    void SkimmerChanged(bool cw);
    /// <summary>Velocità della cascata cambiata dalla barra.</summary>
    void ApplySettings();
    /// <summary>Apre le impostazioni che risolvono <see cref="ScaleWarning"/> (transverter della radio).</summary>
    void OpenSettingsForWarning();
}

/// <summary>Colori fissi del panadapter (gli altri dalle risorse del tema, se ci sono).</summary>
public static class PanColors
{
    public static readonly IBrush Beacon = new SolidColorBrush(Color.Parse("#FFC857"));
    public static readonly IBrush Skimmer = new SolidColorBrush(Color.Parse("#64B5F6"));
    public static readonly IBrush Kst = new SolidColorBrush(Color.Parse("#C77DFF"));
    public static readonly IBrush Split = new SolidColorBrush(Color.Parse("#FF3B3B"));
    public static readonly IBrush Warning = new SolidColorBrush(Color.Parse("#FFB74D"));
}

/// <summary>Caratteri del panadapter: YA-CONTEST mette i suoi (scelti in Impostazioni › Caratteri).</summary>
public static class PanadapterFonts
{
    public static Func<FontFamily> Mono { get; set; } = () => new FontFamily("Cascadia Mono, Consolas, DejaVu Sans Mono, monospace");
    public static Func<FontFamily> Sans { get; set; } = () => FontFamily.Default;
}
