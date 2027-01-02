// YA-CONTEST — GPL-3.0-or-later
// Stazioni viste in casa e dette alle altre postazioni: quelle segnate nella band map e quelle sentite dagli skimmer di questo PC.
// Il cluster resta di ogni PC: qui entra solo quello che nasce su questo PC, mai uno spot arrivato dal cluster, dall'RBN, dalla chat o da
// un'altra postazione. Uno skimmer ne fa centinaia al minuto: ne parte solo un po', e la rete resta libera per QSO e permesso di trasmettere.
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>Una stazione vista da una postazione.</summary>
public sealed record HomeSpot
{
    public string Call { get; init; } = "";
    public double FreqKHz { get; init; }
    /// <summary>Come nella band map: "CW", "PH", "RTTY"…, "" = non si sa.</summary>
    public string Mode { get; init; } = "";
    /// <summary>Sentita da uno skimmer; falso = segnata dall'operatore.</summary>
    public bool Heard { get; init; }
    public string Comment { get; init; } = "";
    /// <summary>Quanti secondi fa, e non a che ora: gli orologi dei PC non sono uguali.</summary>
    public int Age { get; init; }
    /// <summary>La postazione che l'ha vista: lo scrive la principale, dal collegamento da cui arriva.</summary>
    public string By { get; init; } = "";

    public const int MaxAge = 3600;

    /// <summary>È scritta come si deve (arriva anche da altri PC).</summary>
    public static bool IsValid(HomeSpot? s) =>
        s is { Call.Length: >= 3 and <= 20, Mode.Length: <= 6, Comment.Length: <= 80, Age: >= 0 and <= MaxAge, By: not null }
        && s.Call.All(c => c is >= 'A' and <= 'Z' or >= '0' and <= '9' or '/') && s.Call.Any(char.IsLetter) && !s.Comment.Any(char.IsControl)
        && Band.FromKHz(s.FreqKHz) != null;

    internal string Key => $"{(Heard ? "s" : "m")}|{Call}|{Band.FromKHz(FreqKHz)?.Name}|{Mode}";
}

/// <summary>Il messaggio «spots».</summary>
public sealed class HomeSpotsBody { public List<HomeSpot> Spots { get; set; } = new(); }

/// <summary>Tanti al minuto e non di più, con una piccola scorta per quando arrivano insieme.</summary>
public sealed class SpotBudget
{
    readonly double _perSec, _max;
    double _left;
    DateTime? _at;
    public SpotBudget(int perMinute, int atOnce) { _perSec = perMinute / 60.0; _left = _max = atOnce; }

    /// <summary>Quanti ne passano di <paramref name="want"/>.</summary>
    public int Take(int want, DateTime nowUtc)
    {
        if (_at is { } t && nowUtc > t) _left = Math.Min(_max, _left + (nowUtc - t).TotalSeconds * _perSec);
        _at = nowUtc;
        int n = Math.Clamp((int)_left, 0, Math.Max(0, want));
        _left -= n;
        return n;
    }
}

/// <summary>Quelle che aspettano di partire. Solo sul thread dell'interfaccia.</summary>
public sealed class HomeSpotBox
{
    /// <summary>Sentite dagli skimmer: al massimo tante al minuto da ogni postazione (circa 200 byte al secondo), e tante per messaggio.</summary>
    public const int PerMinute = 120, PerMessage = 20, MaxWaiting = 200;
    /// <summary>La stessa stazione sulla stessa frequenza si ridice dopo tanto: meno della durata più corta degli spot (5 minuti), così altrove non sparisce.</summary>
    public static readonly TimeSpan Again = TimeSpan.FromMinutes(3);
    /// <summary>Spostata di poco (portante che scivola), o segnata di nuovo: non prima di tanto.</summary>
    public static readonly TimeSpan Soon = TimeSpan.FromSeconds(30);
    /// <summary>Un messaggio ogni tanto, e non uno per stazione.</summary>
    public static readonly TimeSpan Every = TimeSpan.FromSeconds(2);
    public const double SameKHz = 0.3;

    readonly Dictionary<string, (double KHz, DateTime At)> _told = new(StringComparer.Ordinal);
    readonly Dictionary<string, (HomeSpot Spot, DateTime At)> _waiting = new(StringComparer.Ordinal);
    readonly SpotBudget _budget = new(PerMinute, PerMessage);
    DateTime _last;

    public int Waiting => _waiting.Count;
    public void Clear() { _waiting.Clear(); _told.Clear(); }

    /// <summary>Vista adesso su questo PC. Falso = già detta da poco, o non è da dire.</summary>
    public bool Offer(HomeSpot s, DateTime now)
    {
        if (!HomeSpot.IsValid(s)) return false;
        var key = s.Key;
        if (_told.TryGetValue(key, out var p) && now >= p.At && now - p.At < (s.Heard && Math.Abs(p.KHz - s.FreqKHz) < SameKHz ? Again : Soon)) return false;
        if (!_waiting.ContainsKey(key) && _waiting.Count >= MaxWaiting)
            _waiting.Remove(_waiting.OrderByDescending(x => x.Value.Spot.Heard).ThenBy(x => x.Value.At).First().Key);   // prima le sentite, dalla più vecchia
        _waiting[key] = (s, now);
        return true;
    }

    /// <summary>Quelle da mandare adesso: prima le segnate dall'operatore, che passano sempre, poi le sentite, dalle più fresche, finché c'è posto.</summary>
    public List<HomeSpot> Take(DateTime now)
    {
        foreach (var k in _waiting.Where(x => now - x.Value.At > Again).Select(x => x.Key).ToList()) _waiting.Remove(k);
        if (_told.Count > 2000) foreach (var k in _told.Where(x => now - x.Value.At > Again).Select(x => x.Key).ToList()) _told.Remove(k);
        if (_waiting.Count == 0 || now >= _last && now - _last < Every) return new();
        _last = now;
        var go = _waiting.Where(x => !x.Value.Spot.Heard).OrderBy(x => x.Value.At).Take(PerMessage).ToList();
        var heard = _waiting.Where(x => x.Value.Spot.Heard).OrderByDescending(x => x.Value.At).Take(PerMessage - go.Count).ToList();
        go.AddRange(heard.Take(_budget.Take(heard.Count, now)));
        foreach (var x in go) { _waiting.Remove(x.Key); _told[x.Key] = (x.Value.Spot.FreqKHz, now); }
        return go.Select(x => x.Value.Spot with { Age = (int)Math.Clamp((now - x.Value.At).TotalSeconds, 0, HomeSpot.MaxAge) }).ToList();
    }
}

/// <summary>Uno spot che c'è già nella band map. <see cref="Kept"/>: nato qui o ricevuto dal cluster di questo PC, non da un'altra postazione né un segno tenue.</summary>
public readonly record struct SpotHere(string Call, double FreqKHz, DateTime Time, bool Kept);

public static class HomeSpots
{
    /// <summary>La stessa stazione è già nella band map lì vicino, vista da poco da questo PC: quella resta, l'altra non serve.</summary>
    public static bool AlreadyHere(IEnumerable<SpotHere> here, HomeSpot s, DateTime now) =>
        here.Any(x => x.Kept && x.Call == s.Call && Math.Abs(x.FreqKHz - s.FreqKHz) < Contest.OneSpot.SameKHz && now - x.Time < HomeSpotBox.Again);
}
