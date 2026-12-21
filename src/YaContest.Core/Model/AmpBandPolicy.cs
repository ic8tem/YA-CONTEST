// YA-CONTEST — GPL-3.0-or-later
// Bande su cui l'amplificatore può lavorare: (1) bande coperte dal modello ∩ (2) bande non escluse dall'operatore.
// Le bande del contest aperto NON bloccano mai: al più un avviso, se l'operatore lo vuole (fuori contest si lavora
// anche per i diplomi, WARC e 60 m compresi). Le tabelle vengono dai manuali e dai protocolli dei costruttori.
namespace YaContest.Core.Model;

public enum AmpBandVerdict { Allowed, NotCovered, Excluded, UnknownBand }

public static class AmpBandPolicy
{
    static readonly string[] HfWarc6 = { "160", "80", "60", "40", "30", "20", "17", "15", "12", "10", "6" };

    /// <summary>
    /// Bande coperte per tipo d'amplificatore (chiavi come Settings.AmpType). ACOM S e SPE: i 4 m solo su 500S e 1.3K,
    /// che il programma non distingue, quindi esclusi. ACOM 2000A: 160–10 m senza 60 e 6 m. PowerGenius XL: i 60 m non
    /// sono selezionabili con BCD/PTB (con CAT/Flex da verificare), quindi esclusi. Italab: 7 filtri, i 60 m sul filtro dei 40
    /// (a discrezione dell'operatore usarli).
    /// </summary>
    public static readonly Dictionary<string, string[]> Covered = new()
    {
        ["italab"] = HfWarc6,
        ["acom"] = HfWarc6,
        ["acom2000a"] = new[] { "160", "80", "40", "30", "20", "17", "15", "12", "10" },
        ["spe"] = HfWarc6,
        ["kpa500"] = HfWarc6,
        ["kpa1500"] = HfWarc6,
        ["pgxl"] = new[] { "160", "80", "40", "30", "20", "17", "15", "12", "10", "6" },
    };

    public static IReadOnlyList<string> CoveredBands(string ampType) => Covered.TryGetValue(ampType, out var b) ? b : Array.Empty<string>();

    public static AmpBandVerdict Evaluate(string ampType, string band, IEnumerable<string> excluded)
    {
        if (string.IsNullOrEmpty(band)) return AmpBandVerdict.UnknownBand;
        if (!CoveredBands(ampType).Contains(band, StringComparer.OrdinalIgnoreCase)) return AmpBandVerdict.NotCovered;
        if (excluded.Contains(band, StringComparer.OrdinalIgnoreCase)) return AmpBandVerdict.Excluded;
        return AmpBandVerdict.Allowed;
    }

    public static AmpBandVerdict EvaluateKHz(string ampType, double khz, IEnumerable<string> excluded) =>
        Evaluate(ampType, Band.FromKHz(khz)?.Name ?? "", excluded);

    /// <summary>Avviso facoltativo: la banda non è fra quelle del contest aperto (mai un blocco).</summary>
    public static bool OutsideContest(string band, IReadOnlyCollection<string>? contestBands) =>
        contestBands is { Count: > 0 } && band.Length > 0 && !contestBands.Contains(band, StringComparer.OrdinalIgnoreCase);

    public static string Label(string band) => band.EndsWith("m") ? band : band + " m";

    public static string Reason(AmpBandVerdict v, string band) => v switch
    {
        AmpBandVerdict.NotCovered => $"l'amplificatore non copre i {Label(band)}",
        AmpBandVerdict.Excluded => $"{Label(band)} esclusi per l'amplificatore (Impostazioni › Radio)",
        AmpBandVerdict.UnknownBand => "frequenza fuori dalle bande radioamatoriali",
        _ => "",
    };
}
