// YA-CONTEST — GPL-3.0-or-later
// Controllo dei messaggi a inizio contest: che cosa manca o non funzionerebbe nelle macro CW, RTTY e SSB. Solo avvisi.
using System.Text.RegularExpressions;

namespace YaContest.Core.Contest;

public enum MacroProblem { None, CqEmpty, CqNoCall, ExchangeEmpty, ExchangeMissing, UnknownCommand, FileMissing, LettersMissing, NumberNotSent }

public static class MacroCheck
{
    static readonly HashSet<string> Known = new(StringComparer.Ordinal)
        { "{EXCH}", "{MYCALL}", "{CALL}", "{NR}", "{LOC}", "{SPOT}", "{WIPE}", "{LOG}", "{CR}", "{N}" };
    static readonly Regex Command = new(@"\{[^{}]*\}?", RegexOptions.Compiled);

    static string Body(string? t) => Command.Replace(t ?? "", "").Trim();
    static bool HasCall(string t, string myCall) =>
        t.Contains('*') || t.Contains("{MYCALL}") || myCall.Length > 0 && t.Contains(myCall, StringComparison.OrdinalIgnoreCase);

    /// <summary>Un messaggio CW o RTTY. <paramref name="exchange"/> = scambio che si manda in questo contest.</summary>
    /// <param name="key">Da 1 a 12: F1 è il CQ, F2 lo scambio.</param>
    public static MacroProblem Text(int key, string? text, string myCall, string exchange)
    {
        var t = text ?? "";
        if (Command.Matches(t).Any(m => !Known.Contains(m.Value))) return MacroProblem.UnknownCommand;
        if (key == 1) return t.Trim().Length == 0 ? MacroProblem.CqEmpty : HasCall(t, myCall) ? MacroProblem.None : MacroProblem.CqNoCall;
        if (key != 2 || exchange.Trim().Length == 0) return MacroProblem.None;
        if (t.Trim().Length == 0) return MacroProblem.ExchangeEmpty;
        // scambio scritto a mano («5NN 15»): si accetta, non si può sapere se è giusto
        return t.Contains("{EXCH}") || t.Contains('#') || t.Contains("{NR}") || t.Contains("{LOC}") || Body(t).Any(char.IsDigit) ? MacroProblem.None : MacroProblem.ExchangeMissing;
    }

    /// <summary>Un messaggio vocale: l'unica cosa che può mancare è il file scelto.</summary>
    public static MacroProblem Voice(string wavPath, Func<string, bool> exists) =>
        wavPath.Trim().Length > 0 && !exists(wavPath) ? MacroProblem.FileMissing : MacroProblem.None;

    /// <summary>Un messaggio vocale che dice nominativo, progressivo o locatore: servono le registrazioni di lettere e cifre.</summary>
    /// <param name="number">Il contest manda un progressivo.</param>
    /// <param name="has">La lettera, la cifra o la barra è registrata.</param>
    public static MacroProblem Spoken(string? text, bool composed, bool number, Func<char, bool> has)
    {
        bool nr = Audio.SpokenNumber.Has(text), loc = text?.Contains("{LOC}", StringComparison.OrdinalIgnoreCase) == true;
        if (nr && !number) return MacroProblem.NumberNotSent;
        var need = loc || composed && (nr || Audio.VoiceLetters.All.Any(has)) ? Audio.VoiceLetters.All : nr ? "0123456789" : "";
        return need.All(has) ? MacroProblem.None : MacroProblem.LettersMissing;
    }
}
