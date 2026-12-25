// YA-CONTEST — GPL-3.0-or-later
// Trama dello scopio Yaesu: 4096 byte che la radio manda al suo schermo (SPI), uguali per FT-710, FTDX10 e FTDX101
// tranne la posizione delle frequenze. Non è documentata da Yaesu. Fonti (solo i dati): wfview (GPL-3) e
// n1mm-scope-bridge di N0RC (GPL-3) per l'FT-710; Yaesu_ACC_Spectrum di MM5AGM (GPL-3) per FTDX101 e FTDX10.
using YaContest.Radio.Icom;

namespace YaContest.Radio.Yaesu;

public enum YaesuScopeLayout { Ft710, Ftdx10, Ftdx101 }

public static class YaesuScopeFrame
{
    public const int Length = 4096, Points = 850;
    /// <summary>La finestra scelta sulla radio occupa 791 punti, col centro sul 425: gli altri stanno fuori dai bordi.</summary>
    const double SpanPoints = 791, CentrePoint = 425;
    static readonly int[] Spans = { 1000, 2000, 5000, 10000, 20000, 50000, 100000, 200000, 500000, 1000000 };

    public static long Be32(byte[] f, int at) => (long)f[at] << 24 | (long)f[at + 1] << 16 | (long)f[at + 2] << 8 | f[at + 3];
    static bool Freq(long hz) => hz is >= 30_000 and <= 480_000_000;

    /// <summary>FTDX10 o FTDX101: il primo ha la frequenza a 3038 e 3042, il secondo a 3068. Null se non si capisce.</summary>
    public static YaesuScopeLayout? Detect(byte[] f)
    {
        if (f.Length < Length) return null;
        if (Freq(Be32(f, 3068))) return YaesuScopeLayout.Ftdx101;
        return Freq(Be32(f, 3038)) && Be32(f, 3038) == Be32(f, 3042) ? YaesuScopeLayout.Ftdx10 : null;
    }

    /// <summary>In trasmissione i dati della finestra non valgono (noto per FT-710 e FTDX10).</summary>
    public static bool Transmitting(byte[] f, YaesuScopeLayout l) => l != YaesuScopeLayout.Ftdx101 && (f[2922] & 0x80) != 0;

    /// <summary>Centro e larghezza della finestra; false se i dati non sono sensati.</summary>
    /// <param name="sure">I dati si confermano da soli: basta una trama (se no ne servono due uguali di fila).</param>
    public static bool Window(byte[] f, YaesuScopeLayout l, out double centre, out int span, out bool sure)
    {
        var (vfo, sp, edge) = l switch { YaesuScopeLayout.Ft710 => (3032, 2932, 3044), YaesuScopeLayout.Ftdx10 => (3038, 3030, 3046), _ => (3068, 3062, 3076) };
        centre = 0; span = 0; sure = false;
        int code = f[sp] & 0x0F; if (code >= Spans.Length) return false;
        span = Spans[code];
        int place = f[sp] >> 6;                                   // 0 Center, 1 Cursor, 2 Fix (FTDX101: 0 e 1 scambiati)
        bool centred = l == YaesuScopeLayout.Ftdx101 ? place == 1 : place == 0;
        if (place == 3) return false;
        long v = Be32(f, vfo), left = Be32(f, edge);
        if (centred) { if (!Freq(v)) return false; centre = v; }
        else { if (!Freq(left)) return false; centre = left + span / 2.0; }
        sure = l == YaesuScopeLayout.Ft710 && centred && f[2952] == 0 && Bcd(f, 2964, 5) == v;
        return true;
    }

    static long Bcd(byte[] f, int at, int n)
    {
        long v = 0;
        for (int i = 0; i < n; i++) { int a = f[at + i] >> 4, b = f[at + i] & 15; if (a > 9 || b > 9) return -1; v = v * 100 + a * 10 + b; }
        return v;
    }

    /// <summary>La riga dello spettro: i byte arrivano invertiti; il primo punto non è spettro.</summary>
    public static IcomScopeLine Line(byte[] f, double centre, int span)
    {
        var b = new byte[Points];
        for (int i = 0; i < Points; i++) b[i] = (byte)(255 - f[i]);
        b[0] = b[1];
        double w = span / SpanPoints;
        return new IcomScopeLine((long)Math.Round(centre - (CentrePoint + 0.5) * w), (long)Math.Round(centre + (Points - CentrePoint - 0.5) * w), false, b);
    }
}

/// <summary>Trova le trame dentro il flusso di byte di un collegamento.</summary>
public interface IYaesuFramer { IEnumerable<byte[]> Feed(byte[] data, int n); void Reset(); }

/// <summary>FT-710 (FT4222): trame una dopo l'altra, ognuna finisce con FF 01 EE 01 ripetuto quattro volte.</summary>
public sealed class YaesuSpiFramer : IYaesuFramer
{
    static readonly byte[] Sync = { 0xFF, 0x01, 0xEE, 0x01 };
    readonly List<byte> _b = new();
    int _seen;                                                    // fin dove si è già cercato

    public void Reset() { _b.Clear(); _seen = 0; }

    public IEnumerable<byte[]> Feed(byte[] data, int n)
    {
        var res = new List<byte[]>();
        for (int i = 0; i < n; i++) _b.Add(data[i]);
        for (int end = Math.Max(16, _seen + 1); end <= _b.Count; end++)
        {
            _seen = end;
            if (!SyncAt(end - 16)) continue;
            if (end >= YaesuScopeFrame.Length) res.Add(_b.GetRange(end - YaesuScopeFrame.Length, YaesuScopeFrame.Length).ToArray());
            _b.RemoveRange(0, end); _seen = 0; end = 15;
        }
        if (_b.Count > 3 * YaesuScopeFrame.Length) { int cut = _b.Count - YaesuScopeFrame.Length; _b.RemoveRange(0, cut); _seen = Math.Max(0, _seen - cut); }
        return res;
    }

    bool SyncAt(int at) { for (int k = 0; k < 16; k++) if (_b[at + k] != Sync[k & 3]) return false; return true; }
}

/// <summary>
/// Adattatore sulla presa ACC della radio (FTDX10, FTDX101): pacchetti «YA» del firmware di MM5AGM (tipo, segnalazioni,
/// lunghezza e numero, poi la trama). I pacchetti «T» sono testo di stato; quelli segnati come tagliati si scartano.
/// </summary>
public sealed class YaesuAccFramer : IYaesuFramer
{
    readonly List<byte> _b = new();
    /// <summary>Ultimo testo di stato della scheda.</summary>
    public string BoardText { get; private set; } = "";

    public void Reset() => _b.Clear();

    public IEnumerable<byte[]> Feed(byte[] data, int n)
    {
        var res = new List<byte[]>();
        for (int i = 0; i < n; i++) _b.Add(data[i]);
        int p = 0;
        while (_b.Count - p >= 8)
        {
            int len = _b[p + 4] | _b[p + 5] << 8;
            if (_b[p] != 0x59 || _b[p + 1] != 0x41 || _b[p + 2] is not (0x46 or 0x54) || len > 8192) { p++; continue; }
            if (_b.Count - p < 8 + len) break;
            var body = _b.GetRange(p + 8, len).ToArray();
            if (_b[p + 2] == 0x54) BoardText = System.Text.Encoding.ASCII.GetString(body).Trim();
            else if (len == YaesuScopeFrame.Length && (_b[p + 3] & 1) == 0) res.Add(body);
            p += 8 + len;
        }
        _b.RemoveRange(0, p);
        return res;
    }
}
