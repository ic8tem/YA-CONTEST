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

/// <summary>Dove deve andare in aria un messaggio che aspetta il suo turno (<paramref name="TxKHz"/> = frequenza di trasmissione, anche in split).</summary>
public readonly record struct TxPlace(string Band, double TxKHz, Mode Mode)
{
    public const string MovedText = "Frequenza cambiata: messaggio tolto dall'attesa";

    /// <summary>La radio è andata altrove: il messaggio partirebbe sopra un'altra stazione. <paramref name="wide"/>: soglia da fonia (IF a 12 kHz).</summary>
    public bool Left(TxPlace now, bool wide = false) =>
        now.Mode != Mode || !string.Equals(now.Band, Band, StringComparison.OrdinalIgnoreCase) || CqMove.Beyond(TxKHz, now.TxKHz, wide ? 1.0 : CqMove.LimitKHz(Mode));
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

/// <summary>
/// Dove la stazione nel campo è stata trovata in S&amp;P: se si gira il VFO senza averla ancora chiamata, il campo si svuota (una
/// registrazione sulla frequenza di un altro è un QSO sbagliato). Scritta in RUN, o dopo un cambio di banda, non si segue più.
/// </summary>
public sealed class EntryPlace
{
    /// <summary>Appena scelto uno spot può arrivare ancora una lettura della frequenza di prima.</summary>
    public static readonly TimeSpan Settle = TimeSpan.FromSeconds(1.5);

    string _band = "", _sentTo = "";
    DateTime _at;
    public string Call { get; private set; } = "";
    /// <summary>Frequenza della stazione; 0 = non si segue.</summary>
    public double KHz { get; private set; }
    public Mode Mode { get; private set; }

    /// <summary>Il nominativo nel campo è cambiato: vale la frequenza di adesso (chi sta scrivendo sta ascoltando lui).</summary>
    public void Typed(string call, double khz, string band, Mode mode, bool run, DateTime now)
    {
        if (call == Call) return;
        if (!EntryLine.SameStation(_sentTo, call)) _sentTo = "";
        Call = call; KHz = run || call.Length == 0 ? 0 : khz; _band = band; Mode = mode; _at = now;
    }

    /// <summary>Gli si è trasmesso qualcosa. Vero se è la prima volta.</summary>
    public bool Sent(string call) { bool first = !EntryLine.SameStation(_sentTo, call); _sentTo = call; return first; }
    /// <summary>Il messaggio non è partito: non ha sentito niente.</summary>
    public void NotSent() => _sentTo = "";

    /// <summary>
    /// La radio si è spostata da questa stazione, mai chiamata. <paramref name="wide"/>: soglia da fonia (IF a 12 kHz); vale anche dopo
    /// un cambio di modo, perché molte radio mostrano allora una frequenza diversa di quanto è alta la nota.
    /// </summary>
    public bool Left(double khz, string band, Mode mode, bool wide = false)
    {
        if (KHz > 0 && band != _band) KHz = 0;   // cambio di banda voluto: la stazione si porta dietro
        return KHz > 0 && _sentTo.Length == 0 && CqMove.Beyond(KHz, khz, wide || mode != Mode ? Math.Max(1.0, CqMove.LimitKHz(mode)) : CqMove.LimitKHz(mode));
    }

    /// <summary>Quanto aspettare ancora prima di credere allo spostamento.</summary>
    public TimeSpan Wait(DateTime now) => _at + Settle - now;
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
