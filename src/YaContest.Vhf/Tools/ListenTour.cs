// YA-CONTEST — GPL-3.0-or-later
// Giro d'ascolto: l'antenna visita le direzioni scelte e resta su ognuna per i secondi indicati. Dai percorsi a tappe di
// YA-ROT di IC8TEM (GPL-3.0-or-later); qui il tempo non scorre mentre si trasmette o c'è un nominativo nel campo, e il
// giro si mette in pausa se l'antenna viene girata in altro modo.
using System.Globalization;

namespace YaContest.Vhf.Tools;

public readonly record struct TourStep(int Az, int Seconds);

public enum TourState { Stopped, Turning, Listening, Waiting, Paused, PausedByHand }

public sealed class ListenTour
{
    public const int NoMoveSeconds = 15;
    public IReadOnlyList<TourStep> Steps { get; private set; } = Array.Empty<TourStep>();
    public int Index { get; private set; }
    public TourState State { get; private set; }
    /// <summary>Secondi che restano sulla tappa.</summary>
    public int Left { get; private set; }
    public bool Running => State is TourState.Turning or TourState.Listening or TourState.Waiting;
    /// <summary>Nessuna tappa raggiunta in tutto il giro: il rotore non risponde, o rifiuta tutte le direzioni.</summary>
    public bool Failed { get; private set; }

    double? _last, _rest; int _still, _skipped; bool _moved;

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
        Steps = steps; _skipped = 0; Failed = false;
        if (steps.Count == 0) { State = TourState.Stopped; return null; }
        return Go(0);
    }

    public void Stop() => State = TourState.Stopped;
    public void Pause() { if (Running) State = TourState.Paused; }
    /// <summary>Riprende dalla tappa dov'era.</summary>
    public int? Resume() => State is TourState.Paused or TourState.PausedByHand && Steps.Count > 0 ? Go(Index) : null;
    public int? Skip() => State != TourState.Stopped && Steps.Count > 0 ? Go((Index + 1) % Steps.Count) : null;

    int Go(int i)
    {
        Index = i; State = TourState.Turning; Left = Steps[i].Seconds; _still = 0; _moved = false; _last = _rest = null;
        return Steps[i].Az;
    }

    /// <summary>
    /// Una volta al secondo. <paramref name="az"/> = posizione del rotore (null = nessun rotore: la direzione è un promemoria e
    /// il tempo parte subito); <paramref name="busy"/> = in trasmissione o nominativo nel campo. Restituisce la nuova
    /// direzione da comandare, oppure null.
    /// </summary>
    public int? Tick(double? az, bool busy)
    {
        if (!Running) return null;
        if (State == TourState.Turning)
        {
            // posizione mai vista: promemoria, il tempo parte subito; persa per un momento: non vuol dire arrivata
            if (az is not double a) { if (_last == null || ++_still >= NoMoveSeconds) State = TourState.Listening; return null; }
            if (_last is double l && BeamLobe.AngleDiff(a, l) >= 1) { _moved = true; _still = 0; } else _still++;
            _last = a;
            bool there = BeamLobe.AngleDiff(a, Steps[Index].Az) <= 4;
            // ferma da qualche secondo lontano dalla tappa ma dopo essersi mossa: con lo scostamento fra rotori è arrivata lo stesso
            if (there || _moved && _still >= 6) { State = TourState.Listening; _rest = a; _skipped = 0; return null; }
            if (_still < NoMoveSeconds || busy) return null;   // in trasmissione l'antenna non si muove
            if (++_skipped >= Steps.Count) { Failed = true; State = TourState.Stopped; return null; }
            return Go((Index + 1) % Steps.Count);
        }
        if (az is double now)
        {
            if (_rest is double r && BeamLobe.AngleDiff(now, r) > 8) { State = TourState.PausedByHand; return null; }
            _rest ??= now;
        }
        State = busy ? TourState.Waiting : TourState.Listening;
        if (busy || --Left > 0) return null;
        if (Steps.Count == 1) { Left = Steps[0].Seconds; return null; }
        return Go((Index + 1) % Steps.Count);
    }
}
