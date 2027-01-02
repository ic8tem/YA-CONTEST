// YA-CONTEST — GPL-3.0-or-later
// Messaggio vocale composto: il file scelto, il nominativo, il progressivo e il locatore detti con le lettere e le cifre
// registrate. Qui si decide quali file servono e in che ordine, e se ne manca uno: un messaggio a metà non si trasmette.
using System.Text.RegularExpressions;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.Audio;

/// <summary>Le 37 registrazioni della voce composta e i nomi dei loro file.</summary>
public static class VoiceLetters
{
    public const string All = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/";
    public static string FileName(char c) => (c == '/' ? "stroke" : char.ToLowerInvariant(c).ToString()) + ".wav";
}

/// <summary>Progressivo detto dal programma: {NR} nel testo del messaggio vocale.</summary>
public static class SpokenNumber
{
    static readonly Regex Rx = new(@"\s*\{NR\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static bool Has(string? text) => text != null && Rx.IsMatch(text);
    /// <summary>Accende o spegne {NR} nel testo del messaggio.</summary>
    public static string Set(string? text, bool on) => on ? (Has(text) ? text! : ((text ?? "").Trim() + " {NR}").Trim()) : Rx.Replace(text ?? "", "").Trim();
    /// <summary>Il numero cifra per cifra, con o senza gli zeri davanti (LZ / NOLZ); "" se non c'è un numero da dire.</summary>
    public static string Text(int nr, bool leadingZeros) => nr <= 0 ? "" : nr.ToString(leadingZeros ? "000" : "0");
    /// <summary>In questo contest, da questa stazione, si manda un progressivo (nell'ARI gli italiani mandano la provincia).</summary>
    public static bool InExchange(ScoringEngine e, Mode m) => e.SentExchange(1, m) != e.SentExchange(2, m);
}

/// <summary>Che cosa c'è da dire: nominativo, numero di quel QSO ("" = nessuno), proprio locatore.</summary>
public sealed record VoiceSay(string Call, string Number = "", string Locator = "");

public sealed class VoicePlan
{
    static readonly Regex Words = new(@"\{(FILE|CALL|NR|LOC)\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    readonly Func<string, string> _dir;
    readonly Func<string, bool> _exists;
    readonly List<string> _missing = new();
    bool _noNumber;
    string _denied = "";

    /// <summary>I file da suonare, nell'ordine; "" = una pausa.</summary>
    public List<string> Files { get; } = new();
    /// <summary>Il messaggio dice il numero o il locatore: i pezzi si uniscono con i bordi smussati. Gli altri restano come sono sempre stati.</summary>
    public bool Soft { get; private set; }

    /// <param name="dir">Cartella delle lettere e delle cifre per il testo da dire.</param>
    public VoicePlan(Func<string, string> dir, Func<string, bool> exists) { _dir = dir; _exists = exists; }

    /// <summary>
    /// Un tasto: di solito il file e poi, se è «composto», il nominativo. Con {NR} o {LOC} nel testo dice anche quelli, nell'ordine
    /// in cui sono scritti, dopo il file; {FILE} e {CALL} servono solo a metterli in un altro posto («{NR} {FILE}»).
    /// </summary>
    /// <param name="number">Falso: il progressivo detto è escluso, il messaggio è quello di sempre.</param>
    public void Message(string wavPath, string? text, bool composed, VoiceSay say, bool number)
    {
        var order = number ? Words.Matches(text ?? "").Select(m => m.Groups[1].Value.ToUpperInvariant()).ToList() : new();
        bool spoken = order.Contains("NR") || order.Contains("LOC");
        if (!spoken) order.Clear();
        if (!order.Contains("FILE")) order.Insert(0, "FILE");
        if (composed && !order.Contains("CALL")) order.Insert(order.IndexOf("FILE") + 1, "CALL");
        Soft |= spoken;
        foreach (var o in order)
            switch (o)
            {
                case "FILE": if (wavPath.Length > 0) Add(wavPath, Path.GetFileName(wavPath)); break;
                case "CALL": if (spoken || AnyLetter(say.Call)) Spell(say.Call); break;   // chi le lettere non le ha mai registrate continua a sentire solo il file
                case "LOC": Spell(say.Locator); break;
                default: if (say.Number.Length == 0) _noNumber = true; else Spell(say.Number); break;
            }
    }

    /// <summary>Un pezzo che non deve andare in aria (la voce di un'altra stazione): il messaggio non parte.</summary>
    public void Deny(string why) { if (_denied.Length == 0) _denied = why; }

    /// <summary>Testo detto lettera per lettera, con una pausa allo spazio; i segni che non si registrano («?») si saltano.</summary>
    public void Spell(string text)
    {
        var t = text.ToUpperInvariant(); var dir = _dir(t);
        foreach (var c in t)
            if (c == ' ') Files.Add("");
            else if (VoiceLetters.All.Contains(c)) Add(Path.Combine(dir, VoiceLetters.FileName(c)), c.ToString());
    }

    bool AnyLetter(string text) { var dir = _dir(text.ToUpperInvariant()); return VoiceLetters.All.Any(c => _exists(Path.Combine(dir, VoiceLetters.FileName(c)))); }

    void Add(string path, string name)
    {
        if (_exists(path)) Files.Add(path); else if (!_missing.Contains(name)) _missing.Add(name);
    }

    /// <summary>Perché il messaggio non può partire; "" se va bene.</summary>
    public string Why(string keys) =>
        _denied.Length > 0 ? _denied
        : _noNumber ? "il messaggio dice il progressivo, ma qui non c'è un numero da mandare"
        : _missing.Count == 1 ? "manca la registrazione di " + _missing[0]
        : _missing.Count > 1 ? "mancano le registrazioni di " + string.Join(", ", _missing.Take(6)) + (_missing.Count > 6 ? "…" : "")
        : Files.All(f => f.Length == 0) ? NoFile(keys) : "";

    public static string NoFile(string keys) => $"nessun file WAV per {keys}";
}
