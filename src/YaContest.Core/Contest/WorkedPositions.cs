// YA-CONTEST — GPL-3.0-or-later
// Stazioni già collegate da tenere sulla band map alla loro frequenza: quella del QSO nel log, oppure quella di uno spot
// arrivato dopo, se la stazione si è spostata. Le posizioni vengono sempre dal log: correggere o cancellare un QSO le aggiorna.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Una stazione collegata e dove si trova: Time = quando la si è vista lì (QSO o spot); Moved = spostata da uno spot.</summary>
public sealed record WorkedPosition(string Call, string Band, Mode Mode, double FreqKHz, DateTime Time, bool Moved);

public sealed class WorkedPositions
{
    /// <summary>Entro questa distanza uno spot parla della stessa frequenza: vale quella del log, più precisa.</summary>
    public const double SamePlaceKHz = 1.0;

    readonly Dictionary<string, (double FreqKHz, DateTime Time)> _moves = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, DateTime> _hidden = new(StringComparer.OrdinalIgnoreCase);

    public static int ModeGroup(Mode m) => m switch { Mode.CW => 0, Mode.SSB or Mode.AM or Mode.FM => 1, _ => 2 };
    static string Key(string call, string band, Mode m) => call.Trim() + "|" + band + "|" + ModeGroup(m);

    /// <summary>Contest o log cambiato: si riparte dalle frequenze del log.</summary>
    public void Clear() { _moves.Clear(); _hidden.Clear(); }

    /// <summary>
    /// Spot di una stazione: conta solo se è di un minuto successivo al QSO (gli spot del cluster hanno solo ore e minuti)
    /// e non è più vecchio dell'ultimo spostamento. Vero se la stazione ha cambiato posto.
    /// </summary>
    public bool Spotted(IReadOnlyList<Qso> log, string call, Mode mode, double freqKHz, DateTime timeUtc, double dialOffsetKHz = 0)
    {
        var band = Model.Band.FromKHz(freqKHz)?.Name;
        if (band == null) return false;
        Qso? last = null;
        foreach (var q in log)
            if (Usable(q) && q.Band == band && string.Equals(q.Call.Trim(), call.Trim(), StringComparison.OrdinalIgnoreCase) && ModeGroup(q.Mode) == ModeGroup(mode)
                && (last == null || q.TimeUtc >= last.TimeUtc)) last = q;
        if (last == null || timeUtc < NextMinute(last.TimeUtc)) return false;
        var key = Key(call, band, mode);
        bool moved = _moves.TryGetValue(key, out var m) && m.Time > last.TimeUtc;
        if (moved && timeUtc < m.Time) return false;
        double now = moved ? m.FreqKHz : last.FreqKHz;
        // stesso posto: la frequenza resta quella che c'è, ma la stazione risulta vista adesso
        bool same = Math.Abs(freqKHz - now) < SamePlaceKHz || dialOffsetKHz != 0 && Math.Abs(freqKHz + dialOffsetKHz - now) < SamePlaceKHz;
        _moves[key] = (same ? now : freqKHz, timeUtc);
        return !same;
    }

    /// <summary>Toglie una stazione dalla vista finché non la si ricollega o non arriva uno spot nuovo.</summary>
    public void Hide(WorkedPosition p) => _hidden[Key(p.Call, p.Band, p.Mode)] = p.Time;

    /// <summary>
    /// Posizioni viste da <paramref name="since"/> in poi, l'ultima per stazione, banda e modo. I QSO in Run non entrano:
    /// lì la frequenza del log è la nostra, non quella di chi ci ha chiamato. Se due stazioni risultano sulla stessa
    /// frequenza resta quella vista per ultima: l'altra se n'è andata.
    /// </summary>
    public List<WorkedPosition> Current(IReadOnlyList<Qso> log, DateTime since)
    {
        var last = new Dictionary<string, Qso>(StringComparer.OrdinalIgnoreCase);
        foreach (var q in log)
        {
            if (!Usable(q)) continue;
            var k = Key(q.Call, q.Band, q.Mode);
            if (!last.TryGetValue(k, out var o) || q.TimeUtc >= o.TimeUtc) last[k] = q;
        }
        var all = new List<WorkedPosition>();
        foreach (var (k, q) in last)
        {
            var p = _moves.TryGetValue(k, out var m) && m.Time > q.TimeUtc
                ? new WorkedPosition(q.Call.Trim().ToUpperInvariant(), q.Band, q.Mode, m.FreqKHz, m.Time, Math.Abs(m.FreqKHz - q.FreqKHz) > 0.001)
                : new WorkedPosition(q.Call.Trim().ToUpperInvariant(), q.Band, q.Mode, q.FreqKHz, q.TimeUtc, false);
            if (p.Time < since || _hidden.TryGetValue(k, out var h) && p.Time <= h) continue;
            all.Add(p);
        }
        var res = new List<WorkedPosition>();
        double prev = double.NegativeInfinity;
        foreach (var p in all.OrderBy(p => p.FreqKHz).ThenByDescending(p => p.Time))
        {
            double near = ModeGroup(p.Mode) == 1 ? 0.3 : 0.1;
            if (res.Count > 0 && p.FreqKHz - prev <= near)
            {
                if (p.Time > res[^1].Time) { res[^1] = p; prev = p.FreqKHz; }
                continue;
            }
            res.Add(p); prev = p.FreqKHz;
        }
        return res;
    }

    /// <summary>Entro questa distanza una voce vista sullo spettro è forse quella della stazione collegata lì.</summary>
    public const double SameVoiceKHz = 0.5;

    /// <summary>La stazione collegata in fonia più vicina a una voce, "" se non ce n'è: può essere lei o un altro arrivato dopo.</summary>
    public static string NearVoice(IEnumerable<WorkedPosition> seen, double freqKHz) =>
        seen.Where(p => ModeGroup(p.Mode) == 1 && Math.Abs(p.FreqKHz - freqKHz) <= SameVoiceKHz + 1e-6).OrderBy(p => Math.Abs(p.FreqKHz - freqKHz)).FirstOrDefault()?.Call ?? "";

    /// <summary>In S&amp;P e con una frequenza vera: il bordo esatto della banda è il segnaposto dei log senza frequenza.</summary>
    static bool Usable(Qso q) => !q.IsRun && !q.XQso && q.Call.Length > 0
        && Model.Band.FromKHz(q.FreqKHz) is { } b && b.Name == q.Band && q.FreqKHz > b.LowKHz;

    static DateTime NextMinute(DateTime t) => new DateTime(t.Ticks - t.Ticks % TimeSpan.TicksPerMinute, t.Kind).AddMinutes(1);
}
