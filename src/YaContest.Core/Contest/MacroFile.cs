// YA-CONTEST — GPL-3.0-or-later
// Tasti F1–F12: la serie di RUN, quella facoltativa di S&P e i file di macro di N1MM che le contengono tutte e due.
using System.Text.RegularExpressions;

namespace YaContest.Core.Contest;

public static class MacroSeries
{
    /// <summary>Davanti al nome del tasto («SP.CW.F2», «SP.F2» in fonia): la versione per S&amp;P.</summary>
    public const string Sp = "SP.";

    /// <summary>La macro in uso: in S&amp;P la sua versione, se c'è; altrimenti quella di RUN.</summary>
    public static string Key(string key, bool run, Func<string, bool> has) => !run && has(Sp + key) ? Sp + key : key;

    /// <summary>In S&amp;P il tasto F1 chiama CQ (e mette in RUN), a meno che la sua versione S&amp;P non dica altro («QRL?»).</summary>
    public static bool F1CallsCq(bool run, string? spText) => run || string.IsNullOrWhiteSpace(spText) || Regex.IsMatch(spText!, @"\bCQ\b", RegexOptions.IgnoreCase);

    /// <summary>In fonia i tasti si passano come numeri: da 101 a 112 sono quelli di S&amp;P.</summary>
    public const int SpVoice = 100;
    public static string VoiceName(int k) => k > SpVoice ? $"{Sp}F{k - SpVoice}" : $"F{k}";
    /// <summary>«F5+F2», per i messaggi a schermo.</summary>
    public static string KeyNames(IEnumerable<int> keys) => string.Join("+", keys.Select(k => $"F{k % SpVoice}"));
}

/// <summary>File .mc di N1MM Logger+: righe «F1 Etichetta,Testo», prima la sezione RUN e poi quella S&amp;P.</summary>
public static class MacroFile
{
    static readonly Regex KeyRx = new(@"^F(\d{1,2})\s+([^,]*),(.*)$", RegexOptions.Compiled), SpRx = new(@"S&&?P|POUNCE", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static (Dictionary<int, (string Label, string Text)> Run, Dictionary<int, (string Label, string Text)> Sp) Parse(IEnumerable<string> lines)
    {
        Dictionary<int, (string, string)> run = new(), sp = new();
        var d = run;
        foreach (var raw in lines)
        {
            var l = raw.TrimEnd();
            if (l.StartsWith('#')) { if (run.Count > 0 && SpRx.IsMatch(l)) d = sp; continue; }
            if (KeyRx.Match(l) is not { Success: true } m) continue;
            int k = int.Parse(m.Groups[1].Value);
            if (k is < 1 or > 12) continue;
            if (k == 1 && d == run && run.ContainsKey(1)) d = sp;   // senza titoli: 24 righe, le seconde dodici sono S&P
            d.TryAdd(k, (m.Groups[2].Value.Replace("&&", "&").Trim(), m.Groups[3].Value.Trim()));
        }
        return (run, sp);
    }
}
