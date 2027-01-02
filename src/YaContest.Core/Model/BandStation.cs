// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Model;

/// <summary>
/// Stazione su una banda, per l'intestazione del file EDI di quella banda: 300 W e 9 elementi a 144, 50 W e 21 elementi a 432. Un dato
/// vuoto (o 0) vale quello unico della stazione. Non è il limite di potenza di un transverter: quello protegge l'apparato.
/// </summary>
public sealed class BandStation
{
    public double PowerW { get; set; }
    public string Antenna { get; set; } = "";
    /// <summary>Altezza dell'antenna dal suolo, in metri.</summary>
    public double HeightM { get; set; }
    public string Radio { get; set; } = "";

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsEmpty => PowerW <= 0 && Antenna.Trim().Length == 0 && HeightM <= 0 && Radio.Trim().Length == 0;

    /// <summary>Riga di una banda nella tabella; null se non c'è o è vuota.</summary>
    public static BandStation? Of(IReadOnlyDictionary<string, BandStation>? table, string band) =>
        table?.FirstOrDefault(kv => kv.Key.Equals(band, StringComparison.OrdinalIgnoreCase)).Value is { IsEmpty: false } b ? b : null;
}
