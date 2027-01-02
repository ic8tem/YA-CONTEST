// YA-CONTEST — GPL-3.0-or-later
// Giro d'ascolto: l'antenna visita le direzioni scelte e resta su ognuna per i secondi indicati. Dai percorsi a tappe di
// YA-ROT di IC8TEM (GPL-3.0-or-later); qui il tempo non scorre mentre si trasmette o c'è un nominativo nel campo, e il
// giro si mette in pausa se l'antenna viene girata in altro modo. Mentre si chiama CQ l'antenna sta ferma, oppure (a scelta)
// gira ogni tanti CQ.
using System.Globalization;

namespace YaContest.Vhf.Tools;

public readonly record struct TourStep(int Az, int Seconds);

public enum TourState { Stopped, Turning, Listening, Waiting, Paused, PausedByHand, Calling }

/// <summary>Il CQ adesso: in corso (anche nella pausa), quanti finiti, secondi di silenzio dopo l'ultimo, durata della pausa.</summary>
public readonly record struct CqNow(bool On, int Count, double QuietSeconds, double PauseSeconds);

public sealed class ListenTour
{
    public const int NoMoveSeconds = 15;
    public IReadOnlyList<TourStep> Steps { get; private set; } = Array.Empty<TourStep>();
    public int Index { get; private set; }
    public TourState State { get; private set; }
    /// <summary>Secondi che restano sulla tappa.</summary>
    public int Left { get; private set; }
    public bool Running => State is TourState.Turning or TourState.Listening or TourState.Waiting or TourState.Calling;
    /// <summary>Nessuna tappa raggiunta in tutto il giro: il rotore non risponde, o rifiuta tutte le direzioni.</summary>
    public bool Failed { get; private set; }

    double? _last, _rest; int _still, _skipped, _cqBase; bool _moved, _hasAz;

    /// <summary>CQ per ogni direzione; 0 = finché si chiama CQ l'antenna non si muove.</summary>
    public int CqPerStep { get; set; }
    public CqNow Cq { get; set; }
    /// <summary>CQ già fatti in questa direzione.</summary>
    public int CqDone => Math.Clamp(Cq.Count - _cqBase, 0, Math.Max(0, CqPerStep));
    bool CqTurnDue => CqPerStep > 0 && Cq.On && Steps.Count > 1 && Cq.Count - _cqBase >= CqPerStep;
    /// <summary>Il prossimo CQ deve aspettare: l'antenna sta per girare o gira. Se una tappa non si raggiunge non si aspetta più.</summary>
    public bool HoldCq => Running && CqPerStep > 0 && Cq.On && _hasAz && _skipped == 0 && (State == TourState.Turning || CqTurnDue);

    /// <summary>Dice se una direzione è in un settore vietato: quelle tappe si saltano.</summary>
    public Func<int, bool>? Blocked { get; set; }
    /// <summary>Direzioni saltate con l'ultimo cambio di tappa: in un settore vietato, o rifiutate da YA-CONTEST.</summary>
    public IReadOnlyList<int> Jumped => _jumped;
    readonly List<int> _jumped = new();
    /// <summary>In pausa perché l'antenna è stata portata altrove (non perché si è premuto «Pausa»).</summary>
    public bool Moved { get; private set; }

    /// <summary>Tappe scritte come in YA-ROT: «325/60, 0/60, 30/40» (azimut/secondi; senza secondi = 60).</summary>
    public static List<TourStep> Parse(string? text, out bool ok)
    {
        ok = true;
        var l = new List<TourStep>();
        foreach (var part in (text ?? "").Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var p = part.Split('/');
            int sec = 60;
            if (p.Length > 2 || !int.TryParse(p[0].Trim(' ', '°'), NumberStyles.None, CultureInfo.InvariantCulture, out var az) || az > 360
                || p.Length == 2 && !int.TryParse(p[1].Trim(' ', 's'), NumberStyles.None, CultureInfo.InvariantCulture, out sec)) { ok = false; continue; }
            l.Add(new TourStep(az % 360, Math.Clamp(sec, 5, 3600)));
        }
        return l;
    }

    public static string Format(IEnumerable<TourStep> steps) => string.Join(", ", steps.Select(s => $"{s.Az}/{s.Seconds}"));

    /// <summary>Parte dalla prima tappa: restituisce la direzione da comandare (null = nessuna tappa).</summary>
    public int? Start(IReadOnlyList<TourStep> steps)
    {
        Steps = steps; _skipped = 0; Failed = Moved = false;
        if (steps.Count == 0) { State = TourState.Stopped; return null; }
        return Go(0);
    }

    public void Stop() { State = TourState.Stopped; Moved = false; }
    /// <param name="moved">Un altro comando muove o ferma l'antenna.</param>
    public void Pause(bool moved = false) { if (Running) { State = TourState.Paused; Moved = moved; } }
    /// <summary>Riprende dalla tappa dov'era.</summary>
    public int? Resume() => State is TourState.Paused or TourState.PausedByHand && Steps.Count > 0 ? Go(Index) : null;
    public int? Skip() => State != TourState.Stopped && Steps.Count > 0 ? Go((Index + 1) % Steps.Count) : null;

    /// <summary>YA-CONTEST ha rifiutato la tappa (fuori corsa, o la strada passa in un settore vietato): si va alla prossima.</summary>
    public int? Refused(double az)
    {
        if (State != TourState.Turning || Steps[Index].Az != (int)Math.Round(az) % 360) return null;
        int no = Steps[Index].Az;
        var go = Unreached();
        if (!_jumped.Contains(no)) _jumped.Insert(0, no);
        return go;
    }

    int? Unreached()
    {
        if (++_skipped >= Steps.Count) { Failed = true; State = TourState.Stopped; return null; }
        return Go((Index + 1) % Steps.Count);
    }

    /// <summary>La prima tappa permessa da <paramref name="i"/> in poi; null (e giro fermo) se sono tutte vietate.</summary>
    int? Go(int i)
    {
        _jumped.Clear(); Moved = false;
        int n = 0;
        while (Blocked?.Invoke(Steps[i].Az) == true)
        {
            if (!_jumped.Contains(Steps[i].Az)) _jumped.Add(Steps[i].Az);
            if (++n >= Steps.Count) { Failed = true; State = TourState.Stopped; return null; }
            i = (i + 1) % Steps.Count;
        }
        Index = i; State = TourState.Turning; Left = Steps[i].Seconds; _still = 0; _moved = false; _last = _rest = null; _cqBase = Cq.Count;
        return Steps[i].Az;
    }

    /// <summary>Tappa finita. Se non ce n'è un'altra permessa si resta qui e si ricomincia a contare.</summary>
    int? Next()
    {
        for (int k = 1; k < Steps.Count; k++)
            if (Blocked?.Invoke(Steps[(Index + k) % Steps.Count].Az) != true) return Go((Index + 1) % Steps.Count);
        Left = Steps[Index].Seconds; _cqBase = Cq.Count;
        return null;
    }

    void Arrived() { State = TourState.Listening; _cqBase = Cq.Count; }

    /// <summary>
    /// Una volta al secondo. <paramref name="az"/> = posizione del rotore (null = nessun rotore: la direzione è un promemoria e
    /// il tempo parte subito); <paramref name="busy"/> = in trasmissione o nominativo nel campo. Restituisce la nuova
    /// direzione da comandare, oppure null.
    /// </summary>
    public int? Tick(double? az, bool busy)
    {
        if (!Running) return null;
        _hasAz = az != null;
        bool still = Cq.On && CqPerStep <= 0;   // si chiama CQ e il giro col CQ è spento: nessun comando nuovo
        if (State == TourState.Turning)
        {
            // posizione mai vista: promemoria, il tempo parte subito; persa per un momento: non vuol dire arrivata
            if (az is not double a) { if (_last == null || ++_still >= NoMoveSeconds) Arrived(); return null; }
            if (_last is double l && BeamLobe.AngleDiff(a, l) >= 1) { _moved = true; _still = 0; } else _still++;
            _last = a;
            bool there = BeamLobe.AngleDiff(a, Steps[Index].Az) <= 4;
            // ferma da qualche secondo lontano dalla tappa ma dopo essersi mossa: con lo scostamento fra rotori è arrivata lo stesso
            if (there || _moved && _still >= 6) { Arrived(); _rest = a; _skipped = 0; return null; }
            if (_still < NoMoveSeconds || busy || still) return null;   // in trasmissione l'antenna non si muove
            return Unreached();
        }
        if (az is double now)
        {
            if (_rest is double r && BeamLobe.AngleDiff(now, r) > 8) { State = TourState.PausedByHand; Moved = true; return null; }
            _rest ??= now;
        }
        if (Cq.On)
        {   // fatti i CQ di questa direzione si ascolta tutta la pausa, poi si gira
            State = TourState.Calling;
            return CqTurnDue && !busy && Cq.QuietSeconds >= Cq.PauseSeconds ? Next() : null;
        }
        State = busy ? TourState.Waiting : TourState.Listening;
        return busy || --Left > 0 ? null : Next();
    }
}
