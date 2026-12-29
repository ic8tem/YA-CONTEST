// YA-CONTEST — GPL-3.0-or-later
// Derivato da PC Controller 1K di IC8TEM (BandSource.cs, classe BandMap), riusato con il permesso dell'autore.
// Bande radioamatoriali e corrispondenza con le posizioni del filtro dell'amplificatore Italab (B0..B6).
using System.Globalization;

namespace YaContest.Radio.Amplifier;

/// <summary>
/// Bande radioamatoriali e posizioni dell'amplificatore Italab. Le posizioni sono 7:
/// 0=160, 1=80, 2=40, 3=30/20, 4=17/15, 5=12/10, 6=6 m (comando "B&lt;n&gt;", risposta "B&lt;n&gt;").
/// </summary>
public static class ItalabBands
{
    /// <summary>Nomi delle 7 posizioni dell'amplificatore (indice = codice del comando B&lt;n&gt;).</summary>
    public static readonly string[] PositionNames = { "160", "80", "40", "30/20", "17/15", "12/10", "6" };

    public const int PositionCount = 7;

    /// <summary>
    /// Bande radioamatoriali con limiti larghi (tutte le Regioni IARU più un po' di margine), in Hz,
    /// come nel programma originale. I nomi coincidono con quelli dei log di YA-CONTEST ("160", "20", "6"…).
    /// </summary>
    public static readonly (string Name, long LoHz, long HiHz)[] HamBands =
    {
        ("160", 1_700_000, 2_100_000),
        ("80",  3_400_000, 4_100_000),
        ("60",  5_000_000, 5_500_000),
        ("40",  6_900_000, 7_400_000),
        ("30", 10_000_000, 10_200_000),
        ("20", 13_900_000, 14_400_000),
        ("17", 18_000_000, 18_200_000),
        ("15", 20_900_000, 21_500_000),
        ("12", 24_800_000, 25_000_000),
        ("10", 27_900_000, 29_800_000),
        ("6",  49_000_000, 54_500_000),
    };

    /// <summary>Tabella predefinita banda radioamatoriale → posizione dell'amplificatore; i 60 m usano il filtro dei 40.</summary>
    public static int[] DefaultMap() => new[] { 0, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6 };

    /// <summary>Indice in <see cref="HamBands"/> della frequenza (Hz), -1 se fuori banda.</summary>
    public static int HamBandIndexHz(long hz)
    {
        for (int i = 0; i < HamBands.Length; i++)
            if (hz >= HamBands[i].LoHz && hz <= HamBands[i].HiHz) return i;
        return -1;
    }

    /// <summary>Indice in <see cref="HamBands"/> della frequenza in kHz, -1 se fuori banda.</summary>
    public static int HamBandIndexKHz(double kHz) =>
        double.IsNaN(kHz) || kHz <= 0 ? -1 : HamBandIndexHz((long)Math.Round(kHz * 1000));

    /// <summary>Indice in <see cref="HamBands"/> dal nome della banda ("20", "20m", "20 M"), -1 se non è una banda HF/6 m.</summary>
    public static int HamBandIndexName(string? band)
    {
        if (string.IsNullOrWhiteSpace(band)) return -1;
        var s = band.Trim().ToLowerInvariant().Replace(" ", "");
        if (s.EndsWith("m")) s = s[..^1];
        for (int i = 0; i < HamBands.Length; i++)
            if (HamBands[i].Name == s) return i;
        return -1;
    }

    /// <summary>Posizione dell'amplificatore (0..6) per la frequenza in kHz; -1 = fuori banda o banda da non commutare.</summary>
    public static int PositionForKHz(double kHz, IReadOnlyList<int>? map = null) => Lookup(HamBandIndexKHz(kHz), map);

    /// <summary>Posizione dell'amplificatore (0..6) per il nome della banda; -1 = sconosciuta o da non commutare.</summary>
    public static int PositionForBand(string? band, IReadOnlyList<int>? map = null) => Lookup(HamBandIndexName(band), map);

    static int Lookup(int ham, IReadOnlyList<int>? map)
    {
        if (ham < 0) return -1;
        map ??= DefaultMap();
        if (ham >= map.Count) return -1;
        int p = map[ham];
        return p is >= 0 and < PositionCount ? p : -1;
    }

    /// <summary>Nome della posizione ("30/20"), "?" se non valida.</summary>
    public static string PositionName(int position) =>
        position is >= 0 and < PositionCount ? PositionNames[position] : "?";

    /// <summary>Controlla una tabella banda→posizione (11 valori da -1 a 6); restituisce quella predefinita se non valida.</summary>
    public static int[] ValidMap(IReadOnlyList<int>? map)
    {
        if (map == null || map.Count != HamBands.Length || map.Any(p => p < -1 || p >= PositionCount)) return DefaultMap();
        return map.ToArray();
    }

    /// <summary>14 074 000 Hz → "14,074 MHz" (formato italiano come nel programma originale).</summary>
    public static string MHz(long hz) =>
        (hz / 1e6).ToString("0.000", CultureInfo.InvariantCulture).Replace('.', ',') + " MHz";
}
