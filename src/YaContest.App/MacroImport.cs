// YA-CONTEST — GPL-3.0-or-later
// Importazione dei file di macro di N1MM Logger+ (.mc).
using System.Text.RegularExpressions;
using YaContest.Core.Contest;

namespace YaContest.App;

public static class MacroImport
{
    /// <summary>Legge il file e scrive le macro del gruppo giusto (CW, RTTY o SSB). Restituisce una descrizione.</summary>
    public static string Apply(Settings s, string path)
    {
        var lines = File.ReadAllLines(path, System.Text.Encoding.Latin1);
        var keys = Parse(lines);
        var name = Path.GetFileName(path);
        bool wav = keys.Values.Any(v => v.text.Contains(".wav", StringComparison.OrdinalIgnoreCase));
        string group = wav || name.Contains("SSB", StringComparison.OrdinalIgnoreCase) ? "SSB"
            : name.Contains("Digi", StringComparison.OrdinalIgnoreCase) || name.Contains("RTTY", StringComparison.OrdinalIgnoreCase) || keys.Values.Any(v => v.text.Contains("{TX}")) ? "RTTY" : "CW";
        var dir = Path.GetDirectoryName(path) ?? "";
        foreach (var (k, (label, text)) in keys)
        {
            if (group == "SSB")
            {
                var v = s.Voice.TryGetValue($"F{k}", out var old) ? old : new VoiceMessage();
                v.Label = label;
                var m = Regex.Match(text, @"([^\\/{}]+\.wav)", RegexOptions.IgnoreCase);
                if (m.Success)
                {
                    // {OPERATOR}\file.wav: si cerca il file vicino al .mc, nella cartella dell'operatore o in quella dei messaggi vocali
                    var file = m.Groups[1].Value;
                    var cands = new[] { Path.Combine(dir, s.Station.Call, file), Path.Combine(dir, file), Path.Combine(AppServices.VoiceDir, file) };
                    v.WavPath = cands.FirstOrDefault(File.Exists) ?? Path.Combine(AppServices.VoiceDir, file);
                }
                v.Composed = text.Contains('!');
                v.Text = MacroActions.SetLog(v.Text, MacroActions.HasLog(text));
                s.Voice[$"F{k}"] = v;
            }
            else s.Macros[$"{group}.F{k}"] = Convert(text);
        }
        return $"{name} → {group} ({keys.Count} tasti)";
    }

    /// <summary>Righe "F1 Etichetta,Testo" della prima sezione (RUN); le macro S&amp;P vengono dopo e non si usano.</summary>
    static Dictionary<int, (string label, string text)> Parse(string[] lines)
    {
        var d = new Dictionary<int, (string, string)>();
        foreach (var raw in lines)
        {
            var l = raw.TrimEnd();
            if (l.StartsWith("#"))
            {
                if (d.Count > 0 && Regex.IsMatch(l, @"S&&?P", RegexOptions.IgnoreCase)) break;
                continue;
            }
            var m = Regex.Match(l, @"^F(\d{1,2})\s+([^,]*),(.*)$");
            if (!m.Success) continue;
            int k = int.Parse(m.Groups[1].Value);
            if (k < 1 || k > 12 || d.ContainsKey(k)) continue;
            d[k] = (m.Groups[2].Value.Replace("&&", "&").Trim(), m.Groups[3].Value.Trim());
        }
        return d;
    }

    /// <summary>Variabili N1MM → YA-CONTEST.</summary>
    public static string Convert(string t)
    {
        t = Regex.Replace(t, @"\{LOGTHENPOP\}", "{LOG}", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"\{(TX|RX|ENTER|END|CLEARRIT|F\d+)\}", " ", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"\{SENTRST(CUT)?\}", "599", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"\{(EXCH|MYCALL|CALL|WIPE|LOC|LOG)\}", m => "{" + m.Groups[1].Value.ToUpperInvariant() + "}", RegexOptions.IgnoreCase);
        t = Regex.Replace(t, @"\{NR\}|#", "{NR}");
        t = t.Replace("<<", "").Replace(">>", "").Replace("<", "").Replace(">", "");   // prosegni e testi opzionali di N1MM
        t = Regex.Replace(t, @"\{(?!(EXCH|MYCALL|CALL|WIPE|LOC|LOG|NR|SPOT)\})[A-Z0-9_]+\}", "", RegexOptions.IgnoreCase);              // altre variabili non gestite
        return Regex.Replace(t, @"\s+", " ").Trim();
    }
}
