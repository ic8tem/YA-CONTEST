// YA-CONTEST — GPL-3.0-or-later
// Un file di macro di N1MM letto prima di importarlo: quali tasti si capiscono e quali hanno comandi che qui non ci sono. Un tasto che non
// si capisce non entra da solo: togliendo il comando potrebbe partire un messaggio a metà.
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core.Contest;

/// <param name="Key">Come nelle impostazioni: «CW.F1», «SP.RTTY.F2»; in fonia «F1», «SP.F1».</param>
/// <param name="Text">Il messaggio con le nostre variabili, senza i comandi sconosciuti.</param>
public sealed record MacroKeyPlan(string Key, int Number, bool Sp, string Label, string Original, string Text, IReadOnlyList<string> Unknown)
{
    public string Name => $"F{Number}" + (Sp ? " in S&P" : "");
    /// <summary>Il file WAV scritto nella macro, senza cartella; "" se non c'è.</summary>
    public string Wav => Regex.Match(Original, @"([^\\/{}]+\.wav)", RegexOptions.IgnoreCase).Value.Trim();
}

public sealed class MacroImportPlan
{
    public string File { get; private init; } = "";
    /// <summary>CW, RTTY o SSB.</summary>
    public string Group { get; private init; } = "CW";
    public IReadOnlyList<MacroKeyPlan> Keys { get; private init; } = Array.Empty<MacroKeyPlan>();
    /// <summary>Tasti S&amp;P uguali a quelli di RUN: la versione S&amp;P che c'è adesso si toglie, così seguono il RUN.</summary>
    public IReadOnlyList<string> SameAsRun { get; private init; } = Array.Empty<string>();

    public IEnumerable<MacroKeyPlan> NotUnderstood => Keys.Where(k => k.Unknown.Count > 0);
    public IEnumerable<MacroKeyPlan> Take(bool withUnknown) => Keys.Where(k => withUnknown || k.Unknown.Count == 0);

    /// <summary>Il file si legge anche mentre N1MM lo tiene aperto.</summary>
    public static MacroImportPlan Read(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var rd = new StreamReader(fs, Encoding.Latin1);
        return Parse(path, rd.ReadToEnd().Split('\n'));
    }

    public static MacroImportPlan Parse(string path, IEnumerable<string> lines)
    {
        var (run, sp) = MacroFile.Parse(lines);
        var name = Path.GetFileName(path);
        bool Has(string t) => run.Values.Any(v => v.Text.Contains(t, StringComparison.OrdinalIgnoreCase));
        string group = Has(".wav") || name.Contains("SSB", StringComparison.OrdinalIgnoreCase) ? "SSB"
            : name.Contains("Digi", StringComparison.OrdinalIgnoreCase) || name.Contains("RTTY", StringComparison.OrdinalIgnoreCase) || Has("{TX}") ? "RTTY" : "CW";
        string Key(int k, bool s) => (s ? MacroSeries.Sp : "") + (group == "SSB" ? "" : group + ".") + $"F{k}";
        MacroKeyPlan One(int k, bool s, (string Label, string Text) x)
        {
            var unknown = new List<string>();
            var text = Convert(x.Text, unknown);
            return new(Key(k, s), k, s, x.Label, x.Text, text, unknown);
        }
        var keys = run.OrderBy(x => x.Key).Select(x => One(x.Key, false, x.Value)).ToList(); var same = new List<string>();
        foreach (var (k, x) in sp.OrderBy(x => x.Key))
            if (x.Text.Length > 0 && !(run.TryGetValue(k, out var r) && r.Text == x.Text)) keys.Add(One(k, true, x));
            else if (keys.FirstOrDefault(y => !y.Sp && y.Number == k) is not { Unknown.Count: > 0 }) same.Add(Key(k, true));   // il tasto RUN non entra: nemmeno questo cambia
        return new() { File = name, Group = group, Keys = keys, SameAsRun = same };
    }

    const RegexOptions I = RegexOptions.IgnoreCase;

    /// <summary>Variabili di N1MM → le nostre. Quelle che qui non ci sono si tolgono dal testo e si elencano in <paramref name="unknown"/>.</summary>
    public static string Convert(string t, List<string> unknown)
    {
        t = Regex.Replace(t, @"\{LOGTHENPOP\}", "{LOG}", I);
        t = Regex.Replace(t, @"\{(TX|RX|ENTER|END|CLEARRIT)\}", " ", I);   // qui PTT e fine riga li fa il programma
        t = Regex.Replace(t, @"\{OPERATOR\}(?=[\\/])", "", I);             // cartella dei WAV, non un testo
        t = Regex.Replace(t, @"\{SENTRST(CUT)?\}", "599", I);
        t = Regex.Replace(t, @"\{(EXCH|MYCALL|CALL|WIPE|LOC|LOG|SPOT)\}", m => "{" + m.Groups[1].Value.ToUpperInvariant() + "}", I);
        t = Regex.Replace(t, @"\{NR\}|#", "{NR}", I);
        t = t.Replace("<", "").Replace(">", "");   // prosegni e testi opzionali di N1MM
        t = Regex.Replace(t, @"\{(?!(EXCH|MYCALL|CALL|WIPE|LOC|LOG|NR|SPOT)\})[^{}]*\}?", m => { if (!unknown.Contains(m.Value)) unknown.Add(m.Value); return ""; });
        return Regex.Replace(t, @"\s+", " ").Trim();
    }

    /// <summary>Le righe del riepilogo; Warn = da leggere prima di importare.</summary>
    /// <param name="now">Il testo che c'è adesso su un tasto; null in fonia, dove non si confronta.</param>
    public List<(string Text, bool Warn)> Summary(Func<string, string?>? now = null)
    {
        int run = Keys.Count(k => !k.Sp), sp = Keys.Count - run;
        var l = new List<(string, bool)> { (Keys.Count == 0 ? "Nessun tasto F1–F12: non sembra un file di macro di N1MM." : $"Messaggi {(Group == "SSB" ? "vocali" : Group)}: {run} tasti" + (sp > 0 ? $", e {sp} diversi in S&P" : "") + ".", Keys.Count == 0) };
        if (now != null && Group != "SSB" && Take(false).Count(k => (now(k.Key) ?? "").Trim() != k.Text) is > 0 and var n) l.Add(($"Cambiano {n} messaggi: quelli di adesso si perdono.", false));
        foreach (var k in NotUnderstood) l.Add(($"{k.Name}: comando che qui non c'è, {string.Join(" ", k.Unknown)}. Messaggio: {k.Original}", true));
        return l;
    }
}
