// YA-CONTEST — GPL-3.0-or-later
// Manipolazione Morse nel tempo (per le prove dello skimmer e per l'SDR finto): testo → intervalli di tasto giù.
namespace YaContest.Rtty.Cw;

/// <summary>
/// Testo in Morse con temporizzazione standard (punto 1, linea 3, pause 1/3/7 unità, unità = 1,2/WPM s), ripetuto
/// all'infinito con <see cref="PauseSec"/> di silenzio tra un giro e l'altro. <see cref="Envelope"/> dà l'inviluppo
/// (0…1) con fronti a coseno di 5 ms, come una radio vera (niente click).
/// </summary>
public sealed class MorseKeying
{
    readonly List<(double On, double Off)> _marks = new();
    public double Wpm { get; }
    public double PauseSec { get; }
    /// <summary>Durata di un giro (testo + pausa), secondi.</summary>
    public double PeriodSec { get; }
    const double Ramp = 0.005;

    public MorseKeying(string text, double wpm, double pauseSec = 1.5)
    {
        Wpm = wpm; PauseSec = pauseSec;
        double unit = 1.2 / wpm, t = 0;
        foreach (var word in MorseCode.ToSymbols(text).Split(" / "))
        {
            foreach (var ch in word.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                foreach (var e in ch)
                {
                    double len = (e == '-' ? 3 : 1) * unit;
                    _marks.Add((t, t + len));
                    t += len + unit;
                }
                t += 2 * unit;            // 3 unità tra i caratteri (1 già contata)
            }
            t += 4 * unit;                // 7 tra le parole
        }
        PeriodSec = t + pauseSec;
    }

    /// <summary>Inviluppo (0…1) al tempo <paramref name="sec"/>; <paramref name="startSec"/> = quando parte il primo giro.</summary>
    public double Envelope(double sec, double startSec = 0)
    {
        double t = sec - startSec;
        if (t < 0) return 0;
        t %= PeriodSec;
        // ricerca binaria dell'ultimo segno iniziato
        int lo = 0, hi = _marks.Count - 1, idx = -1;
        while (lo <= hi) { int m = (lo + hi) / 2; if (_marks[m].On <= t) { idx = m; lo = m + 1; } else hi = m - 1; }
        if (idx < 0) return 0;
        var (on, off) = _marks[idx];
        if (t >= off) return 0;
        double a = t - on, b = off - t;
        if (a < Ramp) return 0.5 - 0.5 * Math.Cos(Math.PI * a / Ramp);
        if (b < Ramp) return 0.5 - 0.5 * Math.Cos(Math.PI * b / Ramp);
        return 1;
    }
}
