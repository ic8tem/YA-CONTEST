// YA-CONTEST — GPL-3.0-or-later
// Frequenza su cui si chiama CQ, per banda: serve a capire se la radio se n'è andata (RUN → S&P) e a tornarci (Ctrl+Q).
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class CqMove
{
    /// <summary>Spostamento (kHz) oltre il quale non si è più sulla frequenza del CQ: 1 kHz in fonia, 300 Hz negli altri modi.</summary>
    public static double LimitKHz(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? 1.0 : 0.3;
    public static bool Moved(double cqKHz, double nowKHz, Mode m) => Beyond(cqKHz, nowKHz, LimitKHz(m));
    internal static bool Beyond(double a, double b, double limit) => a > 0 && b > 0 && Math.Abs(a - b) > limit + 1e-6;
}

/// <summary>Dove si è chiamato CQ: in split la trasmissione e l'ascolto sono diversi.</summary>
public sealed record CqPlace(string Band, double TxKHz, double RxKHz, Mode Mode);

public sealed class CqMemory
{
    readonly Dictionary<string, CqPlace> _byBand = new(StringComparer.OrdinalIgnoreCase);
    CqPlace? _last;

    /// <summary>Il CQ in corso; null dopo averlo lasciato o se si è messo RUN a mano senza ancora chiamare.</summary>
    public CqPlace? Active { get; private set; }

    /// <summary>F1: si chiama qui.</summary>
    public void Note(string band, double txKHz, double rxKHz, Mode mode) => Active = _last = _byBand[band] = new CqPlace(band, txKHz, rxKHz, mode);

    public CqPlace? On(string? band) => band != null && _byBand.TryGetValue(band, out var p) ? p : null;

    /// <summary>Dove tornare da questa banda: il suo CQ, altrimenti l'ultimo fatto.</summary>
    public CqPlace? Return(string band) => On(band) ?? _last;

    public void Back(CqPlace p) => Active = _last = p;
    public void Leave() => Active = null;
    public void Clear() { _byBand.Clear(); _last = Active = null; }

    /// <summary>
    /// La radio ha lasciato il CQ in corso. Lo split acceso o spento e l'ascolto spostato in split non contano: basta che una delle
    /// due frequenze sia rimasta. <paramref name="wide"/>: soglia da fonia anche in CW (IF a 12 kHz: la radio passa in AM).
    /// </summary>
    public bool Left(double txKHz, double rxKHz, Mode mode, bool wide = false)
    {
        if (Active is not { } a) return false;
        double lim = wide ? 1.0 : CqMove.LimitKHz(mode);
        return CqMove.Beyond(a.TxKHz, txKHz, lim) && CqMove.Beyond(a.TxKHz, rxKHz, lim) && CqMove.Beyond(a.RxKHz, rxKHz, lim);
    }
}

/// <summary>QSO completo e non registrato nei campi: il primo clic su un altro spot avvisa, il secondo sullo stesso, entro pochi secondi, va.</summary>
public sealed class LeaveGuard
{
    public static readonly TimeSpan Window = TimeSpan.FromSeconds(5);
    string _target = "";
    DateTime _at;

    public bool MayGo(bool pending, string target, DateTime now)
    {
        bool again = _target.Length > 0 && _target == target && now - _at <= Window;
        _target = pending && !again ? target : ""; _at = now;
        return !pending || again;
    }
}
