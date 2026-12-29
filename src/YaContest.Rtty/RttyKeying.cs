// YA-CONTEST — GPL-3.0-or-later
// Manipolazione RTTY (ITA2, 45,45 Bd, 1 bit di start, 5 di dati, 1,5 di stop) di un testo ripetuto, per l'SDR simulato e
// le prove dello skimmer: dice se a un certo istante c'è il mark o lo space.
namespace YaContest.Rtty;

public sealed class RttyKeying
{
    const string Ltrs = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\0MXV\0", Figs = "\x00" + "3\n- '87\r$4\a,!:(5\")2#6019?&\0./;\0";
    readonly List<bool> _bits = new();   // passi di mezzo bit
    public double PeriodSec { get; }
    readonly double _step;

    public RttyKeying(string text, double baud = 45.45, int idleChars = 12)
    {
        _step = 0.5 / baud;
        bool figs = false;
        for (int k = 0; k < idleChars; k++) Put(31);
        foreach (var ch in ("\r\n" + text + " \r\n").ToUpperInvariant())
        {
            int l = ch == '\0' ? -1 : Ltrs.IndexOf(ch), f = ch == '\0' ? -1 : Figs.IndexOf(ch);
            if (l >= 0 && (!figs || l == f)) { Put(l); if (ch == ' ') figs = false; }
            else if (l >= 0) { Put(31); figs = false; Put(l); }
            else if (f >= 0) { if (!figs) { Put(27); figs = true; } Put(f); }
        }
        PeriodSec = _bits.Count * _step;
    }

    void Put(int code)
    {
        void Bit(bool m, int halves) { for (int k = 0; k < halves; k++) _bits.Add(m); }
        Bit(false, 2); for (int b = 0; b < 5; b++) Bit((code >> b & 1) == 1, 2); Bit(true, 3);
    }

    /// <summary>Vero = mark, all'istante <paramref name="sec"/>.</summary>
    public bool Mark(double sec) => _bits[(int)(Math.Max(0, sec) % PeriodSec / _step) % _bits.Count];
}
