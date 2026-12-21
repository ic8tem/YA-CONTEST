// YA-CONTEST — GPL-3.0-or-later
// Pezzi del panadapter senza interfaccia (si provano nei test): tavolozze della cascata e disposizione delle
// etichette degli spot sopra lo spettro senza sovrapposizioni.
namespace YaContest.Sdr;

public static class WaterfallPalette
{
    /// <summary>Nomi delle tavolozze, nell'ordine in cui si offrono all'operatore.</summary>
    public static readonly string[] Names = { "classica", "fuoco", "grigi", "fosforo", "arcobaleno" };

    /// <summary>256 colori ARGB (0xFFRRGGBB) dal più debole al più forte; nome sconosciuto = "classica".</summary>
    public static int[] Build(string? name)
    {
        var p = new int[256];
        for (int i = 0; i < 256; i++)
        {
            double t = i / 255.0, r, g, b;
            switch ((name ?? "").ToLowerInvariant())
            {
                case "fuoco":       // nero → rosso → arancio → giallo → bianco
                    r = 3 * t; g = 3 * t - 1; b = 3 * t - 2; break;
                case "grigi":
                    r = g = b = t; break;
                case "fosforo":     // verde dei vecchi schermi
                    r = Math.Max(0, 2 * t - 1) * 0.7; g = 1.4 * t; b = Math.Max(0, 2 * t - 1) * 0.5; break;
                case "arcobaleno":  // nero → blu → ciano → verde → giallo → rosso → bianco
                    if (t < 0.15) { r = 0; g = 0; b = t / 0.15; }
                    else if (t < 0.35) { r = 0; g = (t - 0.15) / 0.2; b = 1; }
                    else if (t < 0.55) { r = 0; g = 1; b = 1 - (t - 0.35) / 0.2; }
                    else if (t < 0.75) { r = (t - 0.55) / 0.2; g = 1; b = 0; }
                    else if (t < 0.9) { r = 1; g = 1 - (t - 0.75) / 0.15; b = 0; }
                    else { r = 1; g = b = (t - 0.9) / 0.1; }   // i più forti diventano bianchi
                    break;
                default:            // classica: nero → blu → azzurro → giallo → bianco
                    r = 3 * t - 1.5; g = 2 * t - 0.5; b = Math.Clamp(t < 0.5 ? 2 * t : 2 - 2 * t, 0, 1) + Math.Clamp(3 * t - 2, 0, 1); break;
            }
            static uint C(double v) => (uint)Math.Round(Math.Clamp(v, 0, 1) * 255);
            p[i] = unchecked((int)(0xFF000000 | (C(r) << 16) | (C(g) << 8) | C(b)));
        }
        return p;
    }

    /// <summary>Luminosità (0–255) di un colore ARGB, per i test.</summary>
    public static double Luma(int argb) => 0.299 * ((argb >> 16) & 0xFF) + 0.587 * ((argb >> 8) & 0xFF) + 0.114 * (argb & 0xFF);
}

public static class SpectrumLabels
{
    /// <summary>
    /// Etichette in righe sopra lo spettro: ciascuna (centro x, larghezza) va centrata sulla sua frequenza (dentro
    /// 0…<paramref name="width"/>) e nella prima riga dove non tocca la precedente. Restituisce per ogni etichetta
    /// (riga, sinistra); riga −1 = non c'è posto (troppe vicine).
    /// </summary>
    public static (int Row, double Left)[] Place(IReadOnlyList<(double X, double W)> labels, double width, int maxRows, double gap = 4)
    {
        var res = new (int, double)[labels.Count];
        var lastRight = Enumerable.Repeat(double.NegativeInfinity, Math.Max(0, maxRows)).ToArray();
        foreach (var i in Enumerable.Range(0, labels.Count).OrderBy(i => labels[i].X))
        {
            var (x, w) = labels[i];
            double left = Math.Clamp(x - w / 2, 0, Math.Max(0, width - w));
            res[i] = (-1, left);
            for (int r = 0; r < lastRight.Length; r++)
            {
                if (left < lastRight[r] + gap) continue;
                res[i] = (r, left); lastRight[r] = left + w; break;
            }
        }
        return res;
    }
}
