// YA-CONTEST — GPL-3.0-or-later
// Pausa in corso accanto all'orologio («Pausa 0:42, valida alle 04:01») e avviso a chi riprende poco prima che valga.
// Il conto è quello di OperatingTimeCalc (minuti senza QSO nel log): qui si decide solo che cosa dire e quando.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Pausa in corso in un contest con un limite di ore e una pausa minima scritta nel regolamento.</summary>
/// <param name="Needed">Serve davvero: senza altre pause le ore ammesse non bastano fino alla fine.</param>
public sealed record PauseNow(DateTime FromUtc, int Minutes, DateTime ValidAtUtc, bool Needed)
{
    /// <summary>Minuti senza QSO dopo i quali il conto compare.</summary>
    public const int ShowMinutes = 10;

    public bool Valid(DateTime nowUtc) => nowUtc >= ValidAtUtc;
    public string Text(DateTime nowUtc) => $"Pausa {TimeReport.Hm(Minutes)}, {(Valid(nowUtc) ? "già valida" : $"valida alle {ValidAtUtc:HH:mm}")}";

    /// <summary>
    /// Null se non c'è niente da dire: nessun limite di ore per la categoria, pausa minima non scritta nel regolamento, fuori dal
    /// periodo di gara, nessun QSO, meno di 10 minuti, pause ammesse già usate tutte, contest che finisce prima che valga.
    /// </summary>
    public static PauseNow? Of(TimeReport r)
    {
        var lim = r.Limits;
        if (!lim.HasHourLimit || !lim.MinOffFromRules || !r.Started || r.Ended || r.OnMinutes == 0) return null;
        if (r.Current is not { } c || c.Minutes < ShowMinutes || lim.MaxOffPeriods is int max && r.CountedOffPeriods >= max) return null;
        var at = c.FromUtc.AddMinutes(lim.MinOffMinutes);
        return at >= r.EndUtc ? null : new PauseNow(c.FromUtc, c.Minutes, at, c.Counted || r.MandatoryOffMinutes > 0);
    }
}

/// <summary>
/// Chi chiama o registra negli ultimi 20 minuti prima che la pausa valga viene avvisato; ripetendo il comando va avanti, e per quella
/// pausa non si chiede più. Chi sta già trasmettendo (chiama e nessuno risponde) non è in pausa: non gli si chiede niente.
/// </summary>
public sealed class PauseGuard
{
    public const int WarnMinutes = 20;
    static readonly TimeSpan Repeat = TimeSpan.FromSeconds(15), Quiet = TimeSpan.FromMinutes(10);
    DateTime _asked, _onAir, _resumed;

    /// <summary>La radio sta trasmettendo.</summary>
    public void OnAir(DateTime nowUtc) => _onAir = nowUtc;
    /// <summary>Esc: si resta in pausa, il comando dopo avvisa di nuovo.</summary>
    public void Stay() => _asked = default;

    /// <summary>Null = si può andare avanti; altrimenti l'avviso da mostrare, e il comando non si esegue.</summary>
    public string? Ask(PauseNow? p, DateTime nowUtc)
    {
        if (p is not { Needed: true } || p.Valid(nowUtc) || nowUtc < p.ValidAtUtc.AddMinutes(-WarnMinutes)) return null;
        if (p.FromUtc == _resumed || nowUtc - _onAir < Quiet) return null;
        if (nowUtc - _asked < Repeat) { _asked = default; _resumed = p.FromUtc; return null; }
        _asked = nowUtc;
        int left = Math.Max(1, (int)Math.Ceiling((p.ValidAtUtc - nowUtc).TotalMinutes));
        return $"Pausa {TimeReport.Hm(p.Minutes)}, valida fra {left} min ({p.ValidAtUtc:HH:mm}): se riprendi adesso la perdi. Ripeti il comando = riprendi, Esc = resti in pausa";
    }
}

/// <summary>Il contest è in corso adesso?</summary>
public static class ContestNow
{
    /// <summary>In corso per il log; col log ancora vuoto, per il calendario o per l'inizio scelto a mano.</summary>
    public static bool Running(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null)
    {
        if (log.Count > 0) return Period(def, category, log, nowUtc, startOverrideUtc) != null;
        if (startOverrideUtc == null && ContestRounds.Any(def)) return ContestRounds.Now(def, nowUtc) != null;
        if (startOverrideUtc is DateTime h && ContestPeriod.ByHandNow(def, category, log, nowUtc, default, h) != null) return true;
        var lim = TimeLimits.For(def, category);
        if (def.IsStationLog || lim.DurationHours <= 0) return false;
        bool In(DateTime start) => nowUtc >= start && nowUtc < start.AddHours(lim.DurationHours);
        if (startOverrideUtc is DateTime o) return In(o);
        for (int back = (int)Math.Ceiling(lim.DurationHours / 24); back >= 0; back--)
        {
            ContestDate d;
            try { d = ContestDates.Next(def, DateOnly.FromDateTime(nowUtc.AddDays(-back))); } catch (ArgumentException) { return false; }
            if (d.Kind is DateKind.Published or DateKind.Computed && lim.StartsOn(d.Start).Any(In)) return true;
        }
        return false;
    }

    /// <summary>Limiti, inizio e QSO della gara di adesso, per contare ore e pause; null se non è in corso. Nei contest a tornate la durata e
    /// i QSO sono quelli della tornata, non di tutto il log.</summary>
    public static (TimeLimits Limits, DateTime Start, IReadOnlyList<Qso> Qsos)? Piece(ContestDefinition def, string category, IReadOnlyList<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null)
    {
        if (Period(def, category, log, nowUtc, startOverrideUtc) is not { } p) return null;
        if (startOverrideUtc == null && ContestRounds.Any(def) && ContestRounds.Split(def, category, log).LastOrDefault(x => x.Start == p.Start) is { Limits: not null } r) return (r.Limits, p.Start, r.Qsos);
        var lim = TimeLimits.For(def, category);
        return (lim, p.Start, lim.PerBand ? ContestRounds.Split(def, category, log, startOverrideUtc)[^1].Qsos : log);
    }

    /// <summary>
    /// Periodo di gara del log se <paramref name="nowUtc"/> ci cade dentro, altrimenti null. I QSO di prova della sera prima non fanno
    /// cominciare il contest: se l'edizione del calendario parte entro 24 ore, non è ancora iniziato.
    /// </summary>
    public static (DateTime Start, DateTime End)? Period(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null)
    {
        if (def.IsStationLog || log.Count == 0) return null;
        if (startOverrideUtc is DateTime h && ContestPeriod.ByHandNow(def, category, log, nowUtc, default, h) is { } now) return now;
        // tornate: quella di adesso, per il calendario o per i QSO fatti, non quella che ne ha di più
        if (startOverrideUtc == null && ContestRounds.Any(def))
            return (ContestRounds.Played(def, log).Select(x => x.Period).LastOrDefault(x => x.Has(nowUtc)) ?? ContestRounds.Now(def, nowUtc)) is { } r ? (r.Start, r.End) : null;
        var lim = TimeLimits.For(def, category);
        if (startOverrideUtc == null && lim.StartTimeOfDay != null)
        {
            ContestDate d = default;
            try { d = ContestDates.Next(def, DateOnly.FromDateTime(nowUtc)); } catch (ArgumentException) { }
            if (d.Kind is DateKind.Published or DateKind.Computed)
            {
                var starts = lim.StartsOn(d.Start);
                if (starts.Count > 0 && starts[0] is var start && start > nowUtc && start - nowUtc <= TimeSpan.FromHours(24)) return null;
            }
        }
        // senza durata o ora d'inizio nella definizione: dal primo QSO, come in Ore di attività (Ctrl+O)
        var p = ContestPeriod.Find(def, category, log, startOverrideUtc);
        var from = p?.Start ?? startOverrideUtc ?? lim.GuessStart(log.Min(q => q.TimeUtc), nowUtc);
        var to = p?.End ?? from.AddHours(lim.DurationHours > 0 ? lim.DurationHours : 24);
        return nowUtc >= from && nowUtc < to ? (from, to) : null;
    }
}
