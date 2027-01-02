// YA-CONTEST — GPL-3.0-or-later
// Beacon: segmenti VHF/UHF dove non si trasmette e spot del cluster che annunciano un beacon (si ascolta, non si lavora).
using System.Text.RegularExpressions;

namespace YaContest.Core.Contest;

public static class BeaconSpots
{
    /// <summary>Segmenti dei beacon (kHz, frequenza vera).</summary>
    public static IReadOnlyList<(double Lo, double Hi)> Segments { get; } = new[] { (144400.0, 144500.0), (432400.0, 432490.0), (1296800.0, 1296994.0) };
    public static bool InSegment(double khz) => Segments.Any(b => khz >= b.Lo && khz <= b.Hi);

    // «BCN» da solo no: nei commenti è anche Barcellona
    static readonly Regex Word = new(@"\bBEACON\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Uno spot del cluster o dell'RBN è di un beacon: dal nominativo, dal segmento, dal commento o dal tipo dell'RBN.</summary>
    public static bool Is(double khz, string call, string comment, string rbnType = "") =>
        call.EndsWith("/B", StringComparison.OrdinalIgnoreCase) || call.EndsWith("/BCN", StringComparison.OrdinalIgnoreCase) || InSegment(khz)
        || Word.IsMatch(comment) || rbnType.Equals("BEACON", StringComparison.OrdinalIgnoreCase) || rbnType.StartsWith("NCDXF", StringComparison.OrdinalIgnoreCase);
}
