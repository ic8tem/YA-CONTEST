// YA-CONTEST — GPL-3.0-or-later
// Protocollo della "rete locale" dell'ACOM 2000A (amplificatore a valvole, porta RS-232 del telecomando RCU).
// Fonte: "ACOM2000A Local Network Control — Serial Communication Protocol, Command Reference, and Memory Allocation
// Specification" (PDF distribuito in jmeloranta/acom2000). Fatti verificati anche in jmeloranta/acom2000 (lib.c) e
// dh1tw/acom2000 (acom2000.go: accensione con DTR+RTS per 3 s, spegnimento con "0"): quei due repository non hanno
// licenza, quindi da loro sono presi solo fatti di protocollo, nessuna riga di codice.
//
// Riassunto: 1200 baud 8N1. Trama = [destinatario][mittente][comando][dati…][NUL]; con i messaggi automatici
// disattivati (N1/N2) il terminatore è CR. Indirizzi: 0x41 'A' amplificatore 1, 0x71 'q' PC 1, 0xFF a tutti.
// I numeri viaggiano a nibble: 0x0…0xF = '0'…'?' (0x30…0x3F). I messaggi che iniziano con 0x80…0xAF sono di un
// byte solo (barre di potenza del pannello). Niente somma di controllo.
using System.Text;

namespace YaContest.Radio.Amplifier;

/// <summary>Un messaggio della rete ACOM 2000A: destinatario, mittente e testo (comando + dati), oppure un byte singolo.</summary>
public readonly record struct Acom2000AMessage(byte To, byte From, string Body, byte SingleByte = 0)
{
    public bool IsSingleByte => SingleByte != 0;
}

public static class Acom2000AProtocol
{
    public const byte Amplifier = 0x41, Computer = 0x71, Broadcast = 0xFF;
    public const int Baud = 1200;

    /// <summary>Trama da spedire: destinatario, mittente, testo e NUL.</summary>
    public static byte[] Frame(string body, byte to = Amplifier, byte from = Computer)
    {
        var o = new byte[body.Length + 3];
        o[0] = to; o[1] = from;
        Encoding.ASCII.GetBytes(body, 0, body.Length, o, 2);
        o[^1] = 0;
        return o;
    }

    public static byte[] Operate() => Frame("O");
    public static byte[] Standby() => Frame("S");
    public static byte[] PowerOff() => Frame("0");
    /// <summary>Chi c'è in rete: richiesta a tutti dell'indirizzo ("L").</summary>
    public static byte[] Identify() => Frame("L", Broadcast);
    /// <summary>Segmento, antenna e banda correnti (risposta W1).</summary>
    public static byte[] QuerySegment() => Frame("W7");
    /// <summary>Avvia una sessione di misura di due grandezze (lettere della tabella "Muv").</summary>
    public static byte[] Measure(char u, char v) => Frame("M" + u + v);
    public static byte[] EndMeasure() => Frame("MM");

    /// <summary>Nibble ASCII: '0'…'?' → 0…15, altrimenti −1.</summary>
    public static int Nibble(char c) => c is >= '0' and <= '?' ? c - '0' : -1;
    /// <summary>Byte da due nibble ASCII, −1 se non validi o mancanti.</summary>
    public static int Byte(string s, int i) => i + 1 < s.Length && Nibble(s[i]) >= 0 && Nibble(s[i + 1]) >= 0 ? Nibble(s[i]) * 16 + Nibble(s[i + 1]) : -1;
    /// <summary>Codifica a nibble ASCII (es. 0x7CB3 → "7&lt;;3").</summary>
    public static string EncodeHex(int value, int nibbles)
    {
        var sb = new StringBuilder(nibbles);
        for (int i = nibbles - 1; i >= 0; i--) sb.Append((char)('0' + ((value >> (4 * i)) & 0xF)));
        return sb.ToString();
    }

    /// <summary>Numero di byte (1 o 2) di una grandezza di misura; 0 se la lettera non è nella tabella.</summary>
    public static int MeasureBytes(char code) => code switch
    {
        'e' or 'h' or 'k' or 'z' => 2,
        'b' or 'f' or 'i' or 'j' or 'l' or 'm' or 'n' or 'o' or 'p' or 'q' or 'r' or 's' or 't' or 'w' or 'x' or 'y' => 1,
        _ => 0,
    };

    /// <summary>Valore fisico di una misura (formule della tabella "Muv"); null se non calcolabile.</summary>
    public static double? MeasureValue(char code, int xx, int yy = 0) => code switch
    {
        'b' => xx / 2.0,                    // polarizzazione, V
        'e' => xx * yy * 0.16,              // potenza DC in ingresso, W
        'f' => xx * xx / 512.0,             // pilotaggio, W
        'h' => (xx * 256 + yy) * 2.0,       // frequenza, kHz
        'i' => xx * xx / 16.0,              // diretta, W
        'j' => xx / 16.0,                   // tensione di filamento, V
        'k' => xx == 0 || yy == 0 ? null : 10 * Math.Log10((double)xx * xx / ((double)yy * yy) * 32), // guadagno, dB
        'l' => xx * 16.0,                   // alta tensione, V
        'm' => xx / 16.0,                   // corrente di filamento valvola anteriore, A
        'n' => xx / 16.0,                   // corrente di filamento valvola posteriore, A
        'o' => xx / 10.0,                   // corrente di griglia controllo, mA
        'p' => xx * 10.0,                   // corrente anodica, mA
        'q' => xx,                          // corrente di griglia schermo, mA
        'r' => xx * 10.0 / 8.0,             // tensione di rete, V
        's' => xx * 12.0,                   // tensione RF anodica, V
        't' => xx * xx / 100.0,             // riflessa, W
        'w' => xx * 2.0,                    // tensione di griglia schermo, V
        'x' => (xx - 136) * 2.0,            // temperatura aria valvola anteriore, °C
        'y' => (xx - 136) * 2.0,            // temperatura aria valvola posteriore, °C
        'z' => 2.5 * xx - yy == 0 ? null : (2.5 * xx + yy) / (2.5 * xx - yy), // ROS
        _ => null,
    };

    /// <summary>Misure contenute in un testo di risposta: una o più lettere seguite dai loro byte a nibble.</summary>
    public static List<(char Code, double Value)> ParseMeasurements(string body)
    {
        var r = new List<(char, double)>();
        int i = 0;
        while (i < body.Length)
        {
            char c = body[i];
            int n = MeasureBytes(c);
            if (n == 0) break;
            int xx = Byte(body, i + 1);
            if (xx < 0) break;
            int yy = 0;
            if (n == 2) { yy = Byte(body, i + 3); if (yy < 0) break; }
            if (MeasureValue(c, xx, yy) is { } v) r.Add((c, v));
            i += 1 + 2 * n;
        }
        return r;
    }
}

/// <summary>Spezza il flusso della rete 2000A in messaggi (terminatore NUL o CR; byte 0x80…0xAF iniziali = messaggio singolo).</summary>
public sealed class Acom2000ADecoder
{
    readonly List<byte> _buf = new();
    public void Reset() => _buf.Clear();

    public List<Acom2000AMessage> Push(ReadOnlySpan<byte> chunk)
    {
        var o = new List<Acom2000AMessage>();
        foreach (var b in chunk)
        {
            if (_buf.Count == 0)
            {
                if (b is >= 0x80 and <= 0xAF) { o.Add(new Acom2000AMessage(0, 0, "", b)); continue; }
                if (b is 0x00 or 0x0D) continue;   // terminatori vuoti
            }
            if (b is 0x00 or 0x0D)
            {
                if (_buf.Count >= 2)
                {
                    var body = new StringBuilder(_buf.Count - 2);
                    for (int i = 2; i < _buf.Count; i++) body.Append((char)_buf[i]);
                    o.Add(new Acom2000AMessage(_buf[0], _buf[1], body.ToString()));
                }
                _buf.Clear();
                continue;
            }
            _buf.Add(b);
            if (_buf.Count > 255) _buf.Clear();   // trama impossibile: si ricomincia
        }
        return o;
    }
}
