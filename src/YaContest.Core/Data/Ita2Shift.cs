// YA-CONTEST — GPL-3.0-or-later
// RTTY: parole ricevute nel registro sbagliato (cambio LTRS/FIGS perso, USOS non allineato…).
// In ITA2 lettere e cifre condividono i codici: la riga alta della tastiera è quella delle cifre
// (Q=1 W=2 E=3 R=4 T=5 Y=6 U=7 I=8 O=9 P=0), quindi 599 perso in lettere diventa «TOO» e il seriale 101 «QPQ».
// Tabella delle figure: quella US-TTY usata da MMTTY e dai contest.
namespace YaContest.Core.Data;

public static class Ita2Shift
{
    const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    // figura dello stesso codice di ogni lettera (S = campanello: nessun carattere stampabile, resta S)
    const string Figures = "-?:$3!&#8'().,9014S57;2/6\"";

    /// <summary>Le dieci lettere della riga alta, che in FIGS sono le cifre.</summary>
    public const string TopRow = "QWERTYUIOP";

    /// <summary>Lettera della riga alta → cifra (Q→1 … P→0); altro carattere → se stesso.</summary>
    public static char DigitOf(char c) { int i = TopRow.IndexOf(char.ToUpperInvariant(c)); return i < 0 ? c : (char)('0' + (i + 1) % 10); }

    /// <summary>Tutta la parola in figure (ogni lettera con la sua figura; cifre e segni restano).</summary>
    public static string ToFigures(string w)
    {
        var a = w.ToUpperInvariant().ToCharArray();
        for (int i = 0; i < a.Length; i++) { int k = Letters.IndexOf(a[i]); if (k >= 0) a[i] = Figures[k]; }
        return new string(a);
    }

    /// <summary>Tutta la parola in lettere (ogni cifra o segno con la sua lettera; le lettere restano).</summary>
    public static string ToLetters(string w)
    {
        var a = w.ToUpperInvariant().ToCharArray();
        for (int i = 0; i < a.Length; i++)
        {
            if (Letters.IndexOf(a[i]) >= 0) continue;
            int k = Figures.IndexOf(a[i]);
            if (k >= 0 && Figures[k] != 'S') a[i] = Letters[k];
        }
        return new string(a);
    }

    /// <summary>
    /// Tasto destro sul testo ricevuto: se la parola ha lettere va in figure, altrimenti in lettere
    /// (es. «QPQ» → «101», «1Q3» → «113», «8:8530.» → «ICITEM»).
    /// </summary>
    public static string Toggle(string w) => w.Any(char.IsLetter) ? ToFigures(w) : ToLetters(w);

    /// <summary>Parola fatta solo di cifre e lettere della riga alta, con almeno una lettera: un numero arrivato in lettere.</summary>
    public static bool LooksLikeLostFigures(string w) =>
        w.Length > 0 && w.Any(char.IsLetter) && w.All(c => char.IsDigit(c) || TopRow.IndexOf(char.ToUpperInvariant(c)) >= 0);

    /// <summary>Tipi di campo dello scambio che sono numeri.</summary>
    public static bool IsNumericKind(string kind) => kind is "rst" or "serial" or "cqzone" or "ituzone" or "number" or "year" or "power";

    /// <summary>
    /// Copia in un campo dello scambio: se il campo è numerico e la parola sembra un numero arrivato in lettere,
    /// la converte, ma solo se il risultato è plausibile per quel campo (RST 5x9 o 5x, zona CQ 1–40, ITU 1–90…).
    /// Nei campi alfabetici (provincia, stato, sezione…) e nel nominativo non cambia nulla.
    /// </summary>
    public static string ForField(string word, string kind)
    {
        if (!IsNumericKind(kind) || !LooksLikeLostFigures(word)) return word;
        var d = new string(word.Select(DigitOf).ToArray());
        return Plausible(d, kind) ? d : word;
    }

    static bool Plausible(string d, string kind)
    {
        if (d.Length == 0 || !d.All(char.IsDigit)) return false;
        int v = int.Parse(d.Length > 6 ? d[..6] : d);
        return kind switch
        {
            "rst" => d.Length is 2 or 3 && d[0] is >= '1' and <= '5' && d[1] is >= '1' and <= '9' && (d.Length == 2 || d[2] is >= '1' and <= '9'),
            "cqzone" => d.Length <= 2 && v is >= 1 and <= 40,
            "ituzone" => d.Length <= 2 && v is >= 1 and <= 90,
            "serial" => d.Length <= 5,
            "year" => d.Length is 2 or 4,
            _ => d.Length <= 6,
        };
    }
}
