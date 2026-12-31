// YA-CONTEST — GPL-3.0-or-later
// Aperture di banda in HF ricavate dagli spot: chi, dal mio continente, sente stazioni di quali continenti.
using YaContest.Core.Model;

namespace YaContest.Core.Net;

public enum OpeningState { Closed, Weak, Open }

public sealed class BandOpenings
{
    public static readonly string[] Bands = { "160", "80", "40", "20", "15", "10" };
    public static readonly string[] Continents = { "EU", "AF", "AS", "OC", "NA", "SA" };
    /// <summary>Stazioni diverse in <see cref="Window"/> per dire che la banda è aperta.</summary>
    public const int OpenFrom = 5;
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(10), History = TimeSpan.FromHours(3), Slot = TimeSpan.FromMinutes(15);

    readonly List<(DateTime Utc, string Band, string Cont, string Call)> _heard = new();
    DateTime _pruned;

    /// <summary>Uno spot: conta solo se chi ascolta è del mio continente.</summary>
    public void Add(double freqKHz, string call, string callContinent, string spotterContinent, string myContinent, DateTime utc)
    {
        if (callContinent.Length == 0 || spotterContinent != myContinent) return;
        var b = Band.FromKHz(freqKHz)?.Name;
        if (b == null || Array.IndexOf(Bands, b) < 0 || Array.IndexOf(Continents, callContinent) < 0) return;
        _heard.Add((utc, b, callContinent, call));
        if (utc - _pruned > TimeSpan.FromMinutes(1)) { _pruned = utc; _heard.RemoveAll(h => utc - h.Utc > History); }
    }

    public int Count(string band, string cont, DateTime now) => Between(band, cont, now - Window, now);
    int Between(string band, string cont, DateTime from, DateTime to) =>
        _heard.Where(h => h.Band == band && h.Cont == cont && h.Utc > from && h.Utc <= to).Select(h => h.Call).Distinct().Count();

    public static OpeningState StateOf(int count) => count >= OpenFrom ? OpeningState.Open : count > 0 ? OpeningState.Weak : OpeningState.Closed;

    /// <summary>Stazioni diverse per quarto d'ora nelle ultime 3 ore, dalla più vecchia.</summary>
    public int[] Trend(string band, string cont, DateTime now)
    {
        int n = (int)(History / Slot); var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = Between(band, cont, now - Slot * (n - i), now - Slot * (n - i - 1));
        return a;
    }

    public bool Any => _heard.Count > 0;
}
