// YA-CONTEST — GPL-3.0-or-later
// Climatologia dei condotti ITU-R P.453 ripresa da LIVETROPOVHF di IC8TEM (https://github.com/ic8tem/LIVETROPOVHF,
// GPL-3.0), file Forecast/P453.cs della versione 1.8.3. Qui solo la lettura dei file e solo gli spessori (le altre mappe
// non entrano nell'indice). I dati sono © ITU e non si ridistribuiscono: se l'utente li ha scaricati con LIVETROPOVHF
// (cartella Dati/P453) si usano quelli, altrimenti il calcolo B dei condotti potenziali resta spento, come là.
using System.Globalization;

namespace YaContest.Vhf.Tropo;

/// <summary>Spessore climatologico (m) dei condotti al suolo ed elevati in un punto.</summary>
internal readonly record struct DuctClimate(bool Ok, double SThick, double EThick);

internal static class P453
{
    const int Rows = 121, Cols = 241;   // griglia 1,5°: righe da 90°N a 90°S, colonne da 0° verso est fino a 360°
    static volatile float[][] _maps = Array.Empty<float[]>();
    static string _folder = "";

    /// <summary>Legge S_THICK e E_THICK dalla cartella (null o senza file = climatologia spenta); rilegge solo se la cartella cambia.</summary>
    public static void Use(string? folder)
    {
        folder ??= "";
        if (folder == _folder && (_maps.Length == 2 || folder.Length == 0)) return;
        _folder = folder;
        try
        {
            var files = Directory.Exists(folder) ? Directory.GetFiles(folder) : Array.Empty<string>();
            var m = new[] { "S_THICK", "E_THICK" }.Select(n => files.FirstOrDefault(f =>
                Path.GetExtension(f).Equals(".txt", StringComparison.OrdinalIgnoreCase) &&
                Path.GetFileNameWithoutExtension(f).ToUpperInvariant().Replace("THICKNESS", "THICK") == n)).Where(f => f != null).Select(f => Read(f!)).ToArray();
            _maps = m.Length == 2 && m.All(x => x.Length == Rows * Cols) ? m : Array.Empty<float[]>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException) { _maps = Array.Empty<float[]>(); }
    }

    static float[] Read(string f) => File.ReadAllText(f).Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
        .Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();

    static double Bilinear(float[] m, double lat, double lon)
    {
        double r = (90 - Math.Max(-90, Math.Min(90, lat))) / 1.5;
        double c = (((lon % 360) + 360) % 360) / 1.5;
        int r0 = Math.Min(Rows - 2, (int)r), c0 = Math.Min(Cols - 2, (int)c);
        double tr = r - r0, tc = c - c0;
        return m[r0 * Cols + c0] * (1 - tr) * (1 - tc) + m[r0 * Cols + c0 + 1] * (1 - tr) * tc
             + m[(r0 + 1) * Cols + c0] * tr * (1 - tc) + m[(r0 + 1) * Cols + c0 + 1] * tr * tc;
    }

    public static DuctClimate At(double lat, double lon)
    {
        var m = _maps;
        return m.Length < 2 || double.IsNaN(lat) || double.IsNaN(lon) ? default : new DuctClimate(true, Bilinear(m[0], lat, lon), Bilinear(m[1], lat, lon));
    }
}
