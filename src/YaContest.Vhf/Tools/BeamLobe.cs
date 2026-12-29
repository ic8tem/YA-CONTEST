// YA-CONTEST — GPL-3.0-or-later
// «Chi è nel mio fascio adesso»: stazioni (utenti ON4KST, spot del cluster con locatore, banche dati dei locatori)
// dentro il lobo dell'antenna, con distanza, punti e stato nel log; quadrati nuovi in quella direzione.
using YaContest.Core.Geo;

namespace YaContest.Vhf.Tools;

/// <summary>Da dove viene la stazione: chat ON4KST (in linea adesso), spot del cluster, banca dati dei locatori.</summary>
public enum BeamSource { Kst = 0, Cluster = 1, Database = 2 }

public sealed record BeamCandidate(string Call, string Locator, BeamSource Source, string Info = "");

public sealed record BeamRow(string Call, string Locator, BeamSource Source, int Km, int Az, double OffDeg, bool WorkedHere,
    IReadOnlyCollection<string> WorkedBands, bool NewSquare, int Points, string Info);

public static class BeamLobe
{
    /// <summary>Differenza tra due azimut (0–180°).</summary>
    public static double AngleDiff(double a, double b) => Math.Abs(((a - b) % 360 + 540) % 360 - 180);

    /// <summary>La direzione <paramref name="az"/> è dentro il lobo (larghezza a −3 dB) puntato a <paramref name="rotorAz"/>.</summary>
    public static bool InLobe(double az, double rotorAz, double beamwidthDeg) => AngleDiff(az, rotorAz) <= beamwidthDeg / 2 + 1e-9;

    /// <summary>Larghezza del fascio per banda (impostazioni), con valori tipici se manca.</summary>
    public static double Beamwidth(IReadOnlyDictionary<string, double> table, string band)
    {
        if (table.TryGetValue(band, out var w) && w > 0) return w;
        return band switch { "6" => 60, "4" => 50, "2" => 30, "1.25m" => 25, "70cm" => 20, "23cm" => 12, "13cm" => 8, _ => 5 };
    }

    /// <summary>
    /// Stazioni nel lobo: una riga per nominativo (vince la fonte più "viva": chat, poi cluster, poi banca dati), entro
    /// <paramref name="maxKm"/>. Punti = km IARU se non è già collegata su questa banda, altrimenti 0.
    /// </summary>
    public static List<BeamRow> Filter(string myLoc, double rotorAz, double beamwidth, IEnumerable<BeamCandidate> candidates,
        Func<string, IReadOnlyCollection<string>> workedBands, string band, ISet<string> workedSquares, double maxKm = 2000)
    {
        var rows = new Dictionary<string, BeamRow>(StringComparer.OrdinalIgnoreCase);
        if (!Locator.IsValid(myLoc)) return new();
        var (mlon, mlat) = Locator.Center(myLoc);
        foreach (var c in candidates)
        {
            if (!Locator.IsValid(c.Locator) || c.Locator.Length < 4) continue;
            var (lon, lat) = Locator.Center(c.Locator);
            var az = Locator.AzimuthDeg(mlat, mlon, lat, lon);
            if (!InLobe(az, rotorAz, beamwidth)) continue;
            var km = Locator.IaruKm(myLoc, c.Locator);
            if (km > maxKm || km < 1) continue;
            var key = MainLink.Base(c.Call);
            if (rows.TryGetValue(key, out var old) && old.Source <= c.Source) continue;
            var wb = workedBands(c.Call);
            bool here = wb.Contains(band, StringComparer.OrdinalIgnoreCase);
            var sq = c.Locator[..4].ToUpperInvariant();
            rows[key] = new BeamRow(c.Call.ToUpperInvariant(), c.Locator.ToUpperInvariant(), c.Source, km, az, AngleDiff(az, rotorAz), here, wb,
                !workedSquares.Contains(sq), here ? 0 : km, c.Info);
        }
        return rows.Values.ToList();
    }

    public static List<BeamRow> Sort(IEnumerable<BeamRow> rows, bool byPoints) => byPoints
        ? rows.OrderBy(r => r.WorkedHere).ThenByDescending(r => r.NewSquare).ThenByDescending(r => r.Points).ThenBy(r => r.Source).ToList()
        : rows.OrderBy(r => r.Km).ToList();

    /// <summary>Quadrati (4 caratteri) nel lobo non ancora collegati su questa banda, dalle righe trovate.</summary>
    public static List<string> NewSquares(IEnumerable<BeamRow> rows) =>
        rows.Where(r => r.NewSquare).Select(r => r.Locator[..4]).Distinct().OrderBy(s => s).ToList();
}
