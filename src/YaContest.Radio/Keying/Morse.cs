// YA-CONTEST — GPL-3.0-or-later
// Codice Morse e tempi degli elementi. Velocità secondo la parola PARIS (50 unità): unità = 1200 / wpm ms.
// Peso (weight) 50 = standard: aumenta la durata dei segni e riduce della stessa quantità lo spazio che li segue,
// quindi la velocità resta quella impostata. Farnsworth: caratteri alla velocità piena, spazi tra caratteri e parole
// allungati per una velocità media più bassa (formula ARRL: ta = (60·c − 37,2·s)/(s·c) s, spazio carattere = 3·ta/19,
// spazio parola = 7·ta/19).
using System.Text;

namespace YaContest.Radio.Keying;

public static class Morse
{
    static readonly Dictionary<char, string> Table = new()
    {
        ['A'] = ".-", ['B'] = "-...", ['C'] = "-.-.", ['D'] = "-..", ['E'] = ".", ['F'] = "..-.", ['G'] = "--.", ['H'] = "....",
        ['I'] = "..", ['J'] = ".---", ['K'] = "-.-", ['L'] = ".-..", ['M'] = "--", ['N'] = "-.", ['O'] = "---", ['P'] = ".--.",
        ['Q'] = "--.-", ['R'] = ".-.", ['S'] = "...", ['T'] = "-", ['U'] = "..-", ['V'] = "...-", ['W'] = ".--", ['X'] = "-..-",
        ['Y'] = "-.--", ['Z'] = "--..",
        ['0'] = "-----", ['1'] = ".----", ['2'] = "..---", ['3'] = "...--", ['4'] = "....-", ['5'] = ".....", ['6'] = "-....",
        ['7'] = "--...", ['8'] = "---..", ['9'] = "----.", ['Ø'] = "-----",
        ['.'] = ".-.-.-", [','] = "--..--", ['?'] = "..--..", ['/'] = "-..-.", ['='] = "-...-", ['+'] = ".-.-.", ['-'] = "-....-",
        ['('] = "-.--.", [')'] = "-.--.-", ['\''] = ".----.", [':'] = "---...", [';'] = "-.-.-.", ['"'] = ".-..-.", ['@'] = ".--.-.",
        ['!'] = "-.-.--", ['&'] = ".-...", ['_'] = "..--.-", ['$'] = "...-..-",
        // prosegni a un carattere, come nei keyer K1EL e in N1MM
        ['<'] = ".-.-.",   // AR
        ['>'] = "...-.-",  // SK
        ['*'] = "...-.-",  // SK
    };

    public static bool TryGet(char c, out string code) => Table.TryGetValue(char.ToUpperInvariant(c), out code!);

    /// <summary>Unità in ms per una velocità in parole al minuto (PARIS).</summary>
    public static double UnitMs(double wpm) => 1200.0 / wpm;

    /// <summary>
    /// Divide il testo in simboli: caratteri singoli, spazi e prosegni scritti come [AR], [SK], [BT], [KN] (lettere fuse
    /// senza spazio). I caratteri sconosciuti si saltano.
    /// </summary>
    public static IEnumerable<string> Tokens(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '[')
            {
                int e = text.IndexOf(']', i + 1);
                if (e > i + 1) { yield return text.Substring(i + 1, e - i - 1).ToUpperInvariant(); i = e; continue; }
            }
            if (char.IsWhiteSpace(c)) { yield return " "; continue; }
            if (TryGet(c, out _)) yield return char.ToUpperInvariant(c).ToString();
        }
    }

    /// <summary>Codice punto/linea di un simbolo (anche prosegno fuso), null se sconosciuto.</summary>
    public static string? Code(string token)
    {
        if (token.Length == 1) return TryGet(token[0], out var c) ? c : null;
        var sb = new StringBuilder();
        foreach (var ch in token) { if (!TryGet(ch, out var c)) return null; sb.Append(c); }
        return sb.ToString();
    }
}

/// <summary>Un elemento della sequenza da trasmettere: tasto giù o su per una durata.</summary>
public readonly record struct KeyElement(bool KeyDown, double Ms);

public sealed class CwTiming
{
    public double Wpm { get; }
    public int Weight { get; }
    public double FarnsworthWpm { get; }

    public CwTiming(double wpm, int weight = 50, double farnsworthWpm = 0)
    {
        if (wpm < 5 || wpm > 99) throw new ArgumentOutOfRangeException(nameof(wpm), "velocità tra 5 e 99 WPM");
        Wpm = wpm; Weight = Math.Clamp(weight, 25, 75); FarnsworthWpm = farnsworthWpm > 0 && farnsworthWpm < wpm ? farnsworthWpm : 0;
    }

    public double UnitMs => Morse.UnitMs(Wpm);
    double Delta => UnitMs * (Weight - 50) / 50.0;
    public double DitMs => UnitMs + Delta;
    public double DahMs => 3 * UnitMs + Delta;
    public double ElementSpaceMs => UnitMs - Delta;

    public double CharSpaceMs
    {
        get
        {
            if (FarnsworthWpm <= 0) return 3 * UnitMs - Delta;
            double ta = (60.0 * Wpm - 37.2 * FarnsworthWpm) / (FarnsworthWpm * Wpm) * 1000.0;
            return 3 * ta / 19 - Delta;
        }
    }

    public double WordSpaceMs
    {
        get
        {
            if (FarnsworthWpm <= 0) return 7 * UnitMs - Delta;
            double ta = (60.0 * Wpm - 37.2 * FarnsworthWpm) / (FarnsworthWpm * Wpm) * 1000.0;
            return 7 * ta / 19 - Delta;
        }
    }

    /// <summary>
    /// Sequenza completa del testo. Ogni carattere è seguito dallo spazio tra caratteri; uno spazio nel testo porta lo
    /// spazio a quello tra parole. Con trailingWordSpace la sequenza termina con uno spazio di parola (per misure PARIS).
    /// </summary>
    public List<KeyElement> Build(string text, bool trailingWordSpace = false)
    {
        var list = new List<KeyElement>();
        foreach (var tok in Morse.Tokens(text))
        {
            if (tok == " ")
            {
                if (list.Count > 0 && !list[^1].KeyDown) list[^1] = new KeyElement(false, Math.Max(list[^1].Ms, WordSpaceMs));
                continue;
            }
            var code = Morse.Code(tok);
            if (code == null) continue;
            for (int i = 0; i < code.Length; i++)
            {
                list.Add(new KeyElement(true, code[i] == '.' ? DitMs : DahMs));
                list.Add(new KeyElement(false, i == code.Length - 1 ? CharSpaceMs : ElementSpaceMs));
            }
        }
        if (trailingWordSpace && list.Count > 0 && !list[^1].KeyDown) list[^1] = new KeyElement(false, Math.Max(list[^1].Ms, WordSpaceMs));
        // l'ultimo spazio dopo il messaggio non serve se non richiesto
        if (!trailingWordSpace && list.Count > 0 && !list[^1].KeyDown) list[^1] = new KeyElement(false, CharSpaceMs);
        return list;
    }

    /// <summary>Durata totale in unità (per le prove: "PARIS " = 50).</summary>
    public double Units(IEnumerable<KeyElement> els) => els.Sum(e => e.Ms) / UnitMs;
}
