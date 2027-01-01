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
        var (keys, sp) = MacroFile.Parse(File.ReadAllLines(path, System.Text.Encoding.Latin1));
        var name = Path.GetFileName(path);
        bool wav = keys.Values.Any(v => v.Text.Contains(".wav", StringComparison.OrdinalIgnoreCase));
        string group = wav || name.Contains("SSB", StringComparison.OrdinalIgnoreCase) ? "SSB"
            : name.Contains("Digi", StringComparison.OrdinalIgnoreCase) || name.Contains("RTTY", StringComparison.OrdinalIgnoreCase) || keys.Values.Any(v => v.Text.Contains("{TX}")) ? "RTTY" : "CW";
        var dir = Path.GetDirectoryName(path) ?? "";
        foreach (var (k, m) in keys) Put("", k, m);
        int own = 0;
        foreach (var (k, m) in sp)
        {
            // un tasto S&P uguale a quello di RUN non serve: così resta uguale anche se poi si cambia quello di RUN
            if (keys.TryGetValue(k, out var r) && r.Text == m.Text || m.Text.Length == 0) { s.Macros.Remove($"{MacroSeries.Sp}{group}.F{k}"); if (group == "SSB") s.Voice.Remove($"{MacroSeries.Sp}F{k}"); }
            else { Put(MacroSeries.Sp, k, m); own++; }
        }
        return $"{name} → {group} ({keys.Count} tasti{(own > 0 ? $", {own} diversi in S&P" : "")})";

        void Put(string pre, int k, (string Label, string Text) x)
        {
            if (group != "SSB") { s.Macros[$"{pre}{group}.F{k}"] = Convert(x.Text); return; }
            var v = s.Voice.TryGetValue(pre + $"F{k}", out var old) ? old : new VoiceMessage();
            v.Label = x.Label;
            var m = Regex.Match(x.Text, @"([^\\/{}]+\.wav)", RegexOptions.IgnoreCase);
            if (m.Success)
            {
                // {OPERATOR}\file.wav: si cerca il file vicino al .mc, nella cartella dell'operatore o in quella dei messaggi vocali
                var file = m.Groups[1].Value;
                var cands = new[] { Path.Combine(dir, s.Station.Call, file), Path.Combine(dir, file), Path.Combine(AppServices.VoiceDir, file) };
                v.WavPath = cands.FirstOrDefault(File.Exists) ?? Path.Combine(AppServices.VoiceDir, file);
            }
            v.Composed = x.Text.Contains('!');
            v.Text = MacroActions.SetLog(v.Text, MacroActions.HasLog(x.Text));
            s.Voice[pre + $"F{k}"] = v;
        }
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
