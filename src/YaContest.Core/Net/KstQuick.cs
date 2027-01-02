// YA-CONTEST — GPL-3.0-or-later
// Messaggi pronti per la chat ON4KST: un pulsante per riga, «scritta | testo». Nominativo, frequenza della radio, ora e modo si
// mettono da soli. Il pulsante riempie solo la casella: manda l'operatore con Invio.
using System.Globalization;
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

public static class KstQuick
{
    public const int Max = 12;
    public const string Default = "Sked ora | pse sked {FREQ} {MODE} now?\nSked fra 10 | pse sked {FREQ} {MODE} at {TIME+10}?\nTi chiamo | calling you now {FREQ} {MODE}\n"
        + "Chiama tu | ok, you call first\nAspetta | QRX 5 min pse\nNon ti sento | no copy, pse again\nQRV? | QRV {MODE}? my ant to you\nGrazie | tnx QSO 73";

    static readonly Regex Time = new(@"\{TIME(?:\+(\d{1,3}))?\}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Pulsanti scritti nelle impostazioni; senza «|» la scritta è il testo stesso. Nessuna riga = nessun pulsante.</summary>
    public static List<(string Label, string Text)> Parse(string? lines)
    {
        var res = new List<(string, string)>();
        foreach (var l in (lines ?? "").Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0))
        {
            int p = l.IndexOf('|');
            var text = l[(p + 1)..].Trim(); var label = p > 0 ? l[..p].Trim() : text;
            if (text.Length > 0 && res.Count < Max) res.Add((label.Length > 0 ? label : text, text));
        }
        return res;
    }

    /// <summary>Testo pronto da rileggere; null se manca qualcosa che il testo chiede (<paramref name="missing"/> dice che cosa).</summary>
    public static string? Fill(string text, string call, double freqKHz, string mode, DateTime nowUtc, out string missing)
    {
        bool Has(string k) => text.Contains(k, StringComparison.OrdinalIgnoreCase);
        missing = Has("{CALL}") && call.Length == 0 ? "Scegli prima una stazione nell'elenco utenti" : Has("{FREQ}") && freqKHz <= 0 ? "Frequenza della radio sconosciuta: YA-CONTEST non è collegato" : "";
        if (missing.Length > 0) return null;
        mode = mode.ToUpperInvariant() is "USB" or "LSB" ? "SSB" : mode.ToUpperInvariant();
        text = text.Replace("{CALL}", call, StringComparison.OrdinalIgnoreCase).Replace("{MODE}", mode, StringComparison.OrdinalIgnoreCase)
            .Replace("{FREQ}", (freqKHz / 1000).ToString("0.000", CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase);
        text = Time.Replace(text, m => nowUtc.AddMinutes(m.Groups[1].Success ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0).ToString("HHmm", CultureInfo.InvariantCulture));
        return Regex.Replace(text, @"\s+(?=[?,.!]|$)|(?<=\s)\s+", "");
    }
}
