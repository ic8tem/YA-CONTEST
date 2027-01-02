// YA-CONTEST — GPL-3.0-or-later
// Importazione dei file di macro di N1MM Logger+ (.mc): la lettura è in YaContest.Core/Contest/MacroImportPlan.cs, qui si scrivono i messaggi.
using YaContest.Core.Contest;

namespace YaContest.App;

public static class MacroImport
{
    /// <summary>Legge il file e scrive i messaggi che si capiscono; gli altri restano com'erano, e si dice quali. Restituisce una descrizione.</summary>
    public static string Apply(Settings s, string path)
    {
        var p = MacroImportPlan.Read(path);
        Apply(s, p, Path.GetDirectoryName(path) ?? "", false);
        var no = p.NotUnderstood.Select(k => $"{k.Name} {string.Join(" ", k.Unknown)}").ToList();
        int sp = p.Take(false).Count(k => k.Sp);
        return $"{p.File} → {p.Group} ({p.Take(false).Count(k => !k.Sp)} tasti{(sp > 0 ? $", {sp} diversi in S&P" : "")})" + (no.Count > 0 ? $"; lasciati fuori per i comandi che qui non ci sono: {string.Join(", ", no)}" : "");
    }

    /// <param name="withUnknown">Entrano anche i messaggi con comandi sconosciuti, senza quei comandi.</param>
    public static void Apply(Settings s, MacroImportPlan p, string dir, bool withUnknown)
    {
        foreach (var k in p.Take(withUnknown))
        {
            if (p.Group != "SSB") { s.Macros[k.Key] = k.Text; continue; }
            var v = s.Voice.TryGetValue(k.Key, out var old) ? old : new VoiceMessage();
            v.Label = k.Label;
            if (k.Wav.Length > 0) v.WavPath = FindWav(s, dir, k.Wav) ?? Path.Combine(AppServices.VoiceDir, k.Wav);
            v.Composed = k.Original.Contains('!');
            v.Text = MacroActions.SetLog(v.Text, MacroActions.HasLog(k.Original));
            s.Voice[k.Key] = v;
        }
        foreach (var k in p.SameAsRun) if (p.Group == "SSB") s.Voice.Remove(k); else s.Macros.Remove(k);
    }

    /// <summary>{OPERATOR}\file.wav: si cerca vicino al .mc, nella cartella Wav di N1MM (anche in quella dell'operatore) e fra i nostri messaggi vocali.</summary>
    public static string? FindWav(Settings s, string dir, string file)
    {
        var wav = Path.Combine(dir, "..", "Wav"); var call = s.Station.Call.Replace('/', '-');
        return new[] { Path.Combine(dir, call, file), Path.Combine(dir, file), Path.Combine(wav, call, file), Path.Combine(wav, file), Path.Combine(AppServices.VoiceDir, file) }
            .Where(File.Exists).Select(Path.GetFullPath).FirstOrDefault();
    }
}
