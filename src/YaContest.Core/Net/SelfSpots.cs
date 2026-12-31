// YA-CONTEST — GPL-3.0-or-later
// «Ti hanno spottato»: riconosce fra gli spot quelli che riguardano la propria stazione, anche con la frequenza o il
// nominativo sbagliati (chi ti cerca lì non ti trova, o ti registra col nominativo sbagliato).
using YaContest.Core.Model;

namespace YaContest.Core.Net;

public enum SelfSpotKind { None, Good, WrongFreq, WrongCall }

/// <param name="MyFreqKHz">Frequenza su cui si stava chiamando (la più vicina nel tempo).</param>
public sealed record SelfSpotHit(SelfSpotKind Kind, Spot Spot, double MyFreqKHz);

public sealed class SelfSpots
{
    static readonly TimeSpan Memory = TimeSpan.FromMinutes(15);
    readonly List<(DateTime From, DateTime To, double KHz)> _runs = new();

    /// <summary>Si è in RUN su questa frequenza (da chiamare ogni secondo circa).</summary>
    public void NoteRun(double kHz, DateTime utc)
    {
        if (kHz <= 0) return;
        if (_runs.Count > 0 && Math.Abs(_runs[^1].KHz - kHz) < 0.25 && utc - _runs[^1].To < TimeSpan.FromMinutes(2)) _runs[^1] = (_runs[^1].From, utc, _runs[^1].KHz);
        else _runs.Add((utc, utc, kHz));
        _runs.RemoveAll(r => utc - r.To > Memory);
    }

    /// <summary>Scarto ammesso: gli spot a mano in fonia arrotondano, gli skimmer CW no.</summary>
    static double Tolerance(Mode m) => m is Mode.CW ? 0.6 : m is Mode.SSB or Mode.AM or Mode.FM ? 1.6 : 2.6;   // RTTY: mark, centro o frequenza del VFO

    public SelfSpotHit Check(Spot s, string myCall, Mode mode, DateTime utc)
    {
        var none = new SelfSpotHit(SelfSpotKind.None, s, 0);
        var me = Bare(myCall); if (me.Length < 3 || Bare(s.Spotter.Split('-')[0]) == me) return none;   // autospot
        double tol = Tolerance(mode);
        // tratti in cui si chiamava CQ da poco (chi spotta lo fa entro qualche minuto), non in altre bande
        var band = Band.FromKHz(s.FreqKHz)?.Name;
        var runs = _runs.Where(r => utc - r.To <= Memory && r.To - r.From >= TimeSpan.FromSeconds(5) && Band.FromKHz(r.KHz)?.Name == band).ToList();
        if (Bare(s.Call) == me)
        {
            if (runs.Count == 0) return new(SelfSpotKind.Good, s, 0);   // spottati in S&P: niente con cui confrontare
            var near = runs.OrderBy(r => Math.Abs(r.KHz - s.FreqKHz)).First();
            return Math.Abs(near.KHz - s.FreqKHz) <= tol ? new(SelfSpotKind.Good, s, near.KHz) : new(SelfSpotKind.WrongFreq, s, runs[^1].KHz);
        }
        // nominativo quasi uguale sulla frequenza dove si sta chiamando adesso
        if (runs.Count > 0 && utc - runs[^1].To < TimeSpan.FromMinutes(2) && Math.Abs(runs[^1].KHz - s.FreqKHz) <= tol && CallDistance.Of(Bare(s.Call), me) <= (me.Length >= 5 ? 2 : 1))
            return new(SelfSpotKind.WrongCall, s, runs[^1].KHz);
        return none;
    }

    /// <summary>Nominativo senza /P, /QRP, prefisso di paese.</summary>
    static string Bare(string c) => Export.EdiChecker.BaseCall(c);
}

/// <summary>Distanza fra nominativi: lettere cambiate, mancanti, in più o due vicine scambiate.</summary>
public static class CallDistance
{
    public static int Of(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) d[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
            {
                int c = a[i - 1] == b[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + c);
                if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1]) d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + 1);
            }
        return d[a.Length, b.Length];
    }
}
