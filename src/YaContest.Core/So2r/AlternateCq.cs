// YA-CONTEST — GPL-3.0-or-later
// SO2R: CQ alternato. Mentre su una radio si ascolta chi risponde, sull'altra si chiama.
namespace YaContest.Core.So2r;

/// <summary>Che cosa fa il CQ alternato quando in una delle due righe si scrive un nominativo.</summary>
public enum CqOnQso
{
    /// <summary>Tutt'e due i CQ aspettano; finito il QSO riprendono da soli.</summary>
    Wait,
    /// <summary>L'altra radio continua a chiamare fra un messaggio e l'altro del QSO.</summary>
    Continue,
    /// <summary>Si ferma tutto, e riparte solo con F1 (come il CQ automatico con una radio).</summary>
    Stop,
}

/// <summary>
/// Decide quando e su quale radio parte il prossimo CQ; non trasmette. Con una radio sola accesa è il CQ automatico di sempre.
/// Chi lo usa chiama <see cref="Due"/> a intervalli brevi. Dal solo thread dell'interfaccia.
/// </summary>
public sealed class AlternateCq
{
    readonly bool[] _on = new bool[3];
    readonly DateTime[] _next = new DateTime[3];
    DateTime _free;

    /// <summary>Ascolto fra due CQ sulla stessa radio.</summary>
    public TimeSpan Pause { get; set; } = TimeSpan.FromSeconds(2.5);
    /// <summary>Stacco fra la fine di una trasmissione e il CQ sull'altra radio (relè, orecchio).</summary>
    public TimeSpan Gap { get; set; } = TimeSpan.FromSeconds(0.3);
    public CqOnQso OnQso { get; set; }

    public bool IsOn(int radio) => _on[radio];
    public bool Any => _on[1] || _on[2];
    public bool Alternating => _on[1] && _on[2];

    /// <summary>F1 su questa radio: entra nel giro.</summary>
    public void Start(int radio) { if (!_on[radio]) { _on[radio] = true; _next[radio] = default; } }
    /// <summary>Questa radio esce dal giro: spostata, passata in S&amp;P, CQ che non parte.</summary>
    public void Stop(int radio) => _on[radio] = false;
    /// <summary>Esc.</summary>
    public void Stop() => _on[1] = _on[2] = false;

    /// <summary>È finito un messaggio, di qualunque tipo: su quella radio adesso si ascolta (dopo un TU qualcuno può chiamare).</summary>
    /// <param name="cut">Un CQ interrotto dal QSO dell'altra radio: nessuno l'ha sentito, si rifà appena si può.</param>
    public void Ended(int radio, DateTime now, bool cut = false)
    {
        _free = now + Gap;
        _next[radio] = cut ? _free : now + Pause;
    }

    /// <summary>Radio su cui chiamare CQ adesso; 0 = nessuna.</summary>
    /// <param name="onAir">Una delle due radio trasmette, o un messaggio aspetta il turno.</param>
    /// <param name="writing">In quella riga c'è scritto qualcosa.</param>
    public int Due(DateTime now, bool onAir, Func<int, bool> writing)
    {
        if (!Any) return 0;
        bool w1 = writing(1), w2 = writing(2);
        if (w1 || w2)
        {
            if (OnQso == CqOnQso.Stop) { Stop(); return 0; }
            if (OnQso == CqOnQso.Wait) return 0;
        }
        if (onAir || now < _free) return 0;
        bool a = _on[1] && !w1 && now >= _next[1], b = _on[2] && !w2 && now >= _next[2];
        return a && b ? _next[1] <= _next[2] ? 1 : 2 : a ? 1 : b ? 2 : 0;   // tocca a chi tace da più tempo
    }
}
