// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Geo;

/// <summary>Prefisso WPX secondo il regolamento CQ WPX (2026).</summary>
public static class Wpx
{
    static readonly HashSet<string> Ignore = new() { "MM", "M", "A", "E", "J", "P", "AM", "QRP", "QRPP" };

    public static string Prefix(string call)
    {
        call = call.Trim().ToUpperInvariant();
        var parts = call.Split('/', StringSplitOptions.RemoveEmptyEntries).Where(p => !Ignore.Contains(p)).ToList();
        if (parts.Count == 0) return "";
        string basecall = parts[0];
        if (parts.Count >= 2)
        {
            // un designatore portatile diventa il prefisso; se è solo un numero cambia l'area
            var a = parts[0]; var b = parts[1];
            if (b.All(char.IsDigit)) return Of(a, b);
            string port = a.Length <= b.Length ? a : b;
            if (!port.Any(char.IsDigit)) return port + "0";
            return port;
        }
        return Of(basecall, null);
    }

    static string Of(string call, string? newDigit)
    {
        // prefisso = lettere/cifre fino all'ultima cifra del gruppo iniziale (es. N8, WD8, HG19, OE25, LY1000)
        // un nominativo che inizia con una cifra (9A1A, 4X6TT, 2E0ABC, 7K1ABC, 8J20A) ha quella cifra dentro il
        // prefisso: il gruppo di cifre che chiude il prefisso è quello dopo la prima lettera
        int first = 0;
        while (first < call.Length && char.IsDigit(call[first])) first++;
        int lastDigit = -1;
        for (int i = first; i < call.Length; i++)
        {
            if (char.IsDigit(call[i])) lastDigit = i;
            else if (lastDigit >= 0) break;
        }
        if (lastDigit < 0)
            return call.Length >= 2 ? call[..2] + "0" : call + "0";
        var p = call[..(lastDigit + 1)];
        if (newDigit != null)
        {
            int i = p.Length - 1; while (i >= 0 && char.IsDigit(p[i])) i--;
            p = p[..(i + 1)] + newDigit;
        }
        return p;
    }
}
