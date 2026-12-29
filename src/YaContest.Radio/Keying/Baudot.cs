// YA-CONTEST — GPL-3.0-or-later
// Codice Baudot ITA2 (5 bit) per l'RTTY, con le varianti ITA2 e US-TTY dei segni di cifra.
// Ogni carattere: 1 bit di start (space), 5 bit di dati dal meno significativo, 1,5 bit di stop (mark).
using System.Text;

namespace YaContest.Radio.Keying;

public enum BaudotVariant { Ita2, UsTty }

public static class Baudot
{
    public const byte LTRS = 0x1F, FIGS = 0x1B, SPACE = 0x04, CR = 0x08, LF = 0x02, NUL = 0x00;

    // indice = codice a 5 bit; '\0' = nessun carattere stampabile
    const string Letters = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\0MXV\0";
    const string FiguresIta2 = "\03\n- '87\r\u0005" + "4\u0007,\0:(5+)2\06019?\0\0./=\0";
    const string FiguresUs = "\03\n- \u000787\r$4',!:(5\")2#6019?&\0./;\0";

    static string Figures(BaudotVariant v) => v == BaudotVariant.Ita2 ? FiguresIta2 : FiguresUs;

    static bool TryFind(string table, char c, out byte code)
    {
        for (int i = 0; i < 32; i++)
            if (table[i] == c && c != '\0' && i != LTRS && i != FIGS) { code = (byte)i; return true; }
        code = 0; return false;
    }

    /// <summary>
    /// Converte il testo in codici a 5 bit, con i cambi LTRS/FIGS necessari. Con unshiftOnSpace (USOS, di serie nelle
    /// stazioni RTTY) il ricevitore torna in lettere dopo uno spazio: si rimanda FIGS prima delle cifre che seguono.
    /// startInLetters: si presume il ricevitore in lettere (si manda comunque LTRS all'inizio se sendInitialShift).
    /// </summary>
    public static byte[] Encode(string text, BaudotVariant variant = BaudotVariant.Ita2, bool unshiftOnSpace = true, bool sendInitialShift = true)
    {
        var res = new List<byte>();
        bool figs = false;
        if (sendInitialShift) res.Add(LTRS);
        string fig = Figures(variant);
        foreach (char raw in text.ToUpperInvariant().Replace("\r\n", "\n"))
        {
            char c = raw == 'Ø' ? '0' : raw;
            if (c == ' ') { res.Add(SPACE); if (unshiftOnSpace) figs = false; continue; }
            if (c == '\n') { res.Add(CR); res.Add(LF); continue; }
            if (c == '\r') { res.Add(CR); continue; }
            if (TryFind(Letters, c, out var lc))
            {
                if (figs) { res.Add(LTRS); figs = false; }
                res.Add(lc);
            }
            else if (TryFind(fig, c, out var fc))
            {
                if (!figs) { res.Add(FIGS); figs = true; }
                res.Add(fc);
            }
            // caratteri senza equivalente Baudot: saltati
        }
        return res.ToArray();
    }

    /// <summary>Decodifica una sequenza di codici (per le prove e per l'eco del trasmesso).</summary>
    public static string Decode(IEnumerable<byte> codes, BaudotVariant variant = BaudotVariant.Ita2, bool unshiftOnSpace = true)
    {
        var sb = new StringBuilder();
        bool figs = false;
        string fig = Figures(variant);
        foreach (var b in codes)
        {
            int c = b & 0x1F;
            if (c == LTRS) { figs = false; continue; }
            if (c == FIGS) { figs = true; continue; }
            if (c == SPACE) { sb.Append(' '); if (unshiftOnSpace) figs = false; continue; }
            if (c == CR) { continue; }
            if (c == LF) { sb.Append('\n'); continue; }
            char ch = figs ? fig[c] : Letters[c];
            if (ch != '\0' && ch >= ' ') sb.Append(ch);
        }
        return sb.ToString();
    }

    /// <summary>Il carattere si può trasmettere in Baudot?</summary>
    public static bool CanEncode(char c, BaudotVariant variant = BaudotVariant.Ita2)
    {
        c = char.ToUpperInvariant(c);
        return c is ' ' or '\n' or '\r' or 'Ø' || TryFind(Letters, c, out _) || TryFind(Figures(variant), c, out _);
    }

    /// <summary>
    /// Bit sulla linea per un codice: start (false = space), 5 dati dal bit 0, stop (true = mark).
    /// Restituisce i livelli dei 7 intervalli; lo stop dura stopBits volte un bit.
    /// </summary>
    public static bool[] FrameBits(byte code)
    {
        var b = new bool[7];
        b[0] = false;
        for (int i = 0; i < 5; i++) b[1 + i] = ((code >> i) & 1) != 0;
        b[6] = true;
        return b;
    }
}
