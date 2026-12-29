// Da IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusato dall'autore in YA-CONTEST (GPL-3.0)
// Origine: src/IpTrxCtrl/Rig/Panadapter.cs e Rig/IcomLan.cs (IP-TRX-CTRL 0.5.x): righe dello scopio Icom (CI-V 27 00)
// separate dal flusso CI-V di rete (Hamlib le prenderebbe per risposte ai suoi comandi) e trasformate in righe dello
// spettro; profili delle radio da Rig/IcomRadioProfiles.cs (solo dati: indirizzi CI-V, modelli Hamlib, livello massimo
// dello scopio, presi da fonti pubbliche come indicato in quel file).
// SPDX-License-Identifier: GPL-3.0-or-later
namespace YaContest.Radio.Icom;

/// <summary>Una riga dello scopio: livelli 0..255 da StartHz a EndHz (vuota se la radio è «fuori campo»).</summary>
public sealed record IcomScopeLine(long StartHz, long EndHz, bool OutOfRange, byte[] Bins);

/// <summary>Profilo di rete di una radio Icom (e Kenwood KNS): dati di fatto da IP-TRX-CTRL.</summary>
public sealed record IcomRadioProfile(string Key, byte CivAddr, int HamlibModel, int ScopeAmpMax, int MaxWatts, string Bands);

public static class IcomRadioProfiles
{
    public static readonly IcomRadioProfile IC9700 = new("IC-9700", 0xA2, 3081, 160, 100, "144/430/1200 MHz");
    public static readonly IcomRadioProfile IC7610 = new("IC-7610", 0x98, 3078, 200, 100, "HF+50 MHz");
    public static readonly IcomRadioProfile IC7760 = new("IC-7760", 0xB2, 3092, 200, 200, "HF+50 MHz");
    public static readonly IcomRadioProfile IC7300MK2 = new("IC-7300MK2", 0xB6, 3094, 160, 100, "HF+50/70 MHz");
    public static readonly IcomRadioProfile IC705 = new("IC-705", 0xA4, 3085, 160, 10, "HF/50/144/430 MHz");
    // IC-905: sopra i 10 GHz le frequenze dello scopio hanno 6 byte (vedi IcomScopeParser.Feed)
    public static readonly IcomRadioProfile IC905 = new("IC-905", 0xAC, 3090, 160, 10, "144 MHz - 10 GHz");
    public static readonly IcomRadioProfile[] All = { IC9700, IC7610, IC7760, IC7300MK2, IC705, IC905 };
    /// <summary>Solo USB: lo scopio arriva dalla porta seriale (dati da wfview, GPL-3).</summary>
    public static readonly IcomRadioProfile IC7300 = new("IC-7300", 0x94, 3073, 160, 100, "HF+50/70 MHz");
    public static readonly IcomRadioProfile IC785x = new("IC-7850/7851", 0x8E, 3075, 200, 200, "HF+50 MHz");
    public static readonly IcomRadioProfile ICR8600 = new("IC-R8600", 0x96, 3079, 160, 0, "solo ricezione");
    static readonly IcomRadioProfile[] UsbOnly = { IC7300, IC785x, ICR8600 };

    /// <summary>Radio con lo scopio via USB, dal modello Hamlib scelto nelle impostazioni.</summary>
    public static IcomRadioProfile? ByHamlib(int model) => All.Concat(UsbOnly).FirstOrDefault(p => p.HamlibModel == model && p.ScopeAmpMax > 0);

    static string Norm(string s) => new string(s.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();

    /// <summary>Dal nome con cui la radio si presenta in rete: prima il nome esatto (IC-7300MK2 prima di IC-7300), poi l'inizio.</summary>
    public static IcomRadioProfile? ByRadioName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        string n = Norm(name);
        return All.FirstOrDefault(p => Norm(p.Key) == n) ?? All.OrderByDescending(p => p.Key.Length).FirstOrDefault(p => n.StartsWith(Norm(p.Key), StringComparison.Ordinal));
    }

    /// <summary>94h è l'IC-7300: in rete può essere solo un IC-7300MK2 (l'IC-7300 non ha la presa LAN).</summary>
    public static IcomRadioProfile? ByCiv(byte addr) => addr == 0x94 ? IC7300MK2 : addr == 0 ? null : All.FirstOrDefault(p => p.CivAddr == addr);

    public static IcomRadioProfile? Detect(string? name, byte civ) => ByRadioName(name) ?? ByCiv(civ);
}

/// <summary>
/// Scopio delle radio Icom dal flusso CI-V: separa le righe 27 00 dal resto e le ricompone (via USB arrivano in 11
/// divisioni, in rete tutte insieme). Senza stato condiviso: una istanza per collegamento.
/// </summary>
public sealed class IcomScopeParser
{
    long _lo, _hi;
    bool _out;
    readonly List<byte> _wave = new();
    int _lastSeq;

    /// <summary>Indirizzo CI-V della radio (le righe di altre radio sul bus si ignorano); 0 = qualsiasi.</summary>
    public byte RadioAddr { get; set; }
    /// <summary>Livello massimo dello scopio: 160 (IC-9700, IC-705, IC-7300MK2), 200 (IC-7610, IC-7760); cresce se arriva di più.</summary>
    public int AmpMax { get; set; } = 160;
    public DateTime LastLineUtc { get; private set; } = DateTime.MinValue;

    /// <summary>Comandi CI-V per accendere lo scopio e mandare i dati della cascata (27 10 01, 27 11 01).</summary>
    public static byte[][] EnableCommands(byte radio, bool on = true) => new[]
    {
        new byte[] { 0xFE, 0xFE, radio, 0xE0, 0x27, 0x10, (byte)(on ? 1 : 0), 0xFD },
        new byte[] { 0xFE, 0xFE, radio, 0xE0, 0x27, 0x11, (byte)(on ? 1 : 0), 0xFD },
    };

    /// <summary>
    /// Divide un pezzo del flusso CI-V: le righe dello scopio (FE FE dst src 27 00 … FD) tornano in <paramref name="scope"/>,
    /// il resto (risposte per Hamlib) è il valore di ritorno, nello stesso ordine.
    /// </summary>
    public static byte[] Split(byte[] data, List<byte[]> scope)
    {
        var rest = new List<byte>(data.Length);
        int i = 0;
        while (i < data.Length)
        {
            int end = Array.IndexOf(data, (byte)0xFD, i);
            int stop = end < 0 ? data.Length : end + 1;
            var f = data.AsSpan(i, stop - i);
            int s0 = 0;
            while (s0 < f.Length && f[s0] == 0xFE) s0++;
            bool isScope = end >= 0 && s0 >= 2 && f.Length >= s0 + 4 && f[s0 + 2] == 0x27 && f[s0 + 3] == 0x00;
            if (isScope) scope.Add(f.ToArray());
            else rest.AddRange(f.ToArray());
            i = stop;
        }
        return rest.ToArray();
    }

    static int Bcd(byte b) => (b >> 4) * 10 + (b & 0x0F);

    /// <summary>Frequenza Icom: 5 byte BCD, cifre meno significative per prime.</summary>
    static long BcdFreq(List<byte> f, int o, int len)
    {
        long v = 0, mul = 1;
        for (int i = 0; i < len; i++) { v += Bcd(f[o + i]) * mul; mul *= 100; }
        return v;
    }

    /// <summary>
    /// Un frame 27 00 (con o senza FD finale). FE FE [a] [da] 27 00 [principale/secondario] [divisione] [divisioni] …: la
    /// prima divisione porta modo (centro o fisso), le due frequenze e «fuori campo»; le successive i livelli. Restituisce
    /// la riga completa quando arriva l'ultima divisione, altrimenti null.
    /// </summary>
    public IcomScopeLine? Feed(byte[] frame)
    {
        var f = new List<byte>(frame);
        if (f.Count > 0 && f[^1] == 0xFD) f.RemoveAt(f.Count - 1);
        while (f.Count > 2 && f[0] == 0xFE && f[1] == 0xFE && f[2] == 0xFE) f.RemoveAt(0);
        if (f.Count < 9 || f[4] != 0x27 || f[5] != 0x00) return null;
        if (RadioAddr != 0 && f[3] != RadioAddr) return null;
        if (f[6] != 0x00) return null;                       // solo lo scopio principale
        int seq = Bcd(f[7]), max = Bcd(f[8]);
        int p = 9;
        if (seq == 1)
        {
            int fl = f.Count - 7 is 16 or 491 ? 6 : 5;   // IC-905 oltre i 10 GHz
            if (f.Count < p + 2 + 2 * fl) return null;
            bool fixedMode = f[p] == 0x01;
            long a = BcdFreq(f, p + 1, fl), b = BcdFreq(f, p + 1 + fl, fl);
            _out = f[p + 1 + 2 * fl] == 0x01;
            if (fixedMode) { _lo = a; _hi = b; }
            else { _lo = a - b; _hi = a + b; }   // centro e metà dell'ampiezza
            p += 2 + 2 * fl;
            _wave.Clear();
        }
        else if (seq != _lastSeq + 1) { _wave.Clear(); _lastSeq = 0; return null; }
        _lastSeq = seq;
        for (int i = p; i < f.Count; i++) _wave.Add(f[i]);
        if (seq < max) return null;
        _lastSeq = 0;
        if (_hi <= _lo) return null;
        foreach (byte w in _wave) if (w > AmpMax) AmpMax = w;
        var bins = new byte[_wave.Count];
        for (int i = 0; i < bins.Length; i++) bins[i] = (byte)Math.Clamp(_wave[i] * 255 / Math.Max(1, AmpMax), 0, 255);
        LastLineUtc = DateTime.UtcNow;
        return new IcomScopeLine(_lo, _hi, _out, _out ? Array.Empty<byte>() : bins);
    }
}
