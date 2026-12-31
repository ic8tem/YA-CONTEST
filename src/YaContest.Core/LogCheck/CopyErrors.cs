// YA-CONTEST — GPL-3.0-or-later
// Caratteri copiati male in CW, ricavati dall'incrocio dei log: cosa è stato trasmesso e cosa è stato scritto.
using YaContest.Core.Model;

namespace YaContest.Core.LogCheck;

/// <param name="Sent">Carattere trasmesso; '\0' se quello scritto è in più.</param>
/// <param name="Got">Carattere scritto; '\0' se manca.</param>
public readonly record struct CopyError(char Sent, char Got);

public static class CopyErrors
{
    static readonly Dictionary<char, string> Code = new()
    {
        ['A'] = ".-", ['B'] = "-...", ['C'] = "-.-.", ['D'] = "-..", ['E'] = ".", ['F'] = "..-.", ['G'] = "--.", ['H'] = "....", ['I'] = "..", ['J'] = ".---", ['K'] = "-.-", ['L'] = ".-..", ['M'] = "--",
        ['N'] = "-.", ['O'] = "---", ['P'] = ".--.", ['Q'] = "--.-", ['R'] = ".-.", ['S'] = "...", ['T'] = "-", ['U'] = "..-", ['V'] = "...-", ['W'] = ".--", ['X'] = "-..-", ['Y'] = "-.--", ['Z'] = "--..",
        ['0'] = "-----", ['1'] = ".----", ['2'] = "..---", ['3'] = "...--", ['4'] = "....-", ['5'] = ".....", ['6'] = "-....", ['7'] = "--...", ['8'] = "---..", ['9'] = "----.", ['/'] = "-..-.",
    };

    /// <summary>Punti e linee, per la tabella; "" se non è un carattere Morse.</summary>
    public static string Morse(char c) => Code.TryGetValue(c, out var m) ? m.Replace('.', '·').Replace('-', '–') : "";

    /// <summary>
    /// Allinea il trasmesso e lo scritto e dà le differenze. Vuoto se sono troppo diversi (più di 2 caratteri, o più di metà):
    /// lì non si tratta di un carattere copiato male.
    /// </summary>
    public static List<CopyError> Of(string sent, string got)
    {
        var res = new List<CopyError>(); int n = sent.Length, m = got.Length;
        if (n == 0 || m == 0) return res;
        var d = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;
        for (int i = 1; i <= n; i++) for (int j = 1; j <= m; j++) d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (sent[i - 1] == got[j - 1] ? 0 : 1));
        if (d[n, m] > 2 || d[n, m] * 2 > Math.Max(n, m)) return res;
        for (int i = n, j = m; i > 0 || j > 0;)
        {
            if (i > 0 && j > 0 && d[i, j] == d[i - 1, j - 1] + (sent[i - 1] == got[j - 1] ? 0 : 1)) { if (sent[i - 1] != got[j - 1]) res.Add(new(sent[i - 1], got[j - 1])); i--; j--; }
            else if (i > 0 && d[i, j] == d[i - 1, j] + 1) res.Add(new(sent[--i], '\0'));
            else res.Add(new('\0', got[--j]));
        }
        res.Reverse(); return res;
    }

    /// <summary>Errori CW dei QSO controllati, dai più frequenti.</summary>
    public static List<(CopyError E, int N)> Count(IEnumerable<CheckedQso> qsos) =>
        qsos.Where(c => c.Qso.Mode == Mode.CW).SelectMany(c => c.Miscopied).SelectMany(x => Of(x.Sent, x.Got)).GroupBy(e => e).Select(g => (g.Key, g.Count()))
            .OrderByDescending(x => x.Item2).ThenBy(x => x.Key.Sent).ThenBy(x => x.Key.Got).ToList();

    public static string Show(char c) => c == '\0' ? "—" : $"{c} {Morse(c)}".TrimEnd();
}
