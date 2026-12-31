// YA-CONTEST — GPL-3.0-or-later
// Sessioni a tempo su una banda (CQ Bande Basse Italia, «10 e 10» sui 160 m): al massimo tanti minuti dal primo QSO, poi una
// pausa vera. La sessione finisce anche al primo QSO su un'altra banda.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class BandSession
{
    public string Band { get; set; } = "";
    /// <summary>Minuti al massimo dal primo QSO (10: primo QSO alle 18:33, ultimo entro le 18:42).</summary>
    public int MaxMinutes { get; set; } = 10;
    /// <summary>Minuti di pausa dopo l'ultimo QSO della sessione.</summary>
    public int PauseMinutes { get; set; } = 10;
}

public sealed class BandSessionStatus
{
    public string Band { get; init; } = "";
    /// <summary>Sessione aperta: si può lavorare fino a quest'ora (esclusa).</summary>
    public DateTime? OpenUntilUtc { get; init; }
    /// <summary>Pausa in corso: si torna sulla banda da quest'ora.</summary>
    public DateTime? FreeAtUtc { get; init; }
    public List<Qso> Violations { get; init; } = new();

    public static BandSessionStatus Compute(BandSession rule, IEnumerable<Qso> log, DateTime nowUtc)
    {
        // il log inviato ha solo i minuti: si conta come il log checker
        static DateTime Min(DateTime t) => new(t.Ticks - t.Ticks % TimeSpan.TicksPerMinute, DateTimeKind.Utc);
        DateTime? start = null, last = null; bool open = false; var bad = new List<Qso>();
        foreach (var q in log.Where(q => !q.XQso).OrderBy(q => q.TimeUtc))
        {
            if (!q.Band.Equals(rule.Band, StringComparison.OrdinalIgnoreCase)) { open = false; continue; }
            var t = Min(q.TimeUtc);
            if (open && t < start!.Value.AddMinutes(rule.MaxMinutes)) { last = t; continue; }
            if (last is { } l && t < l.AddMinutes(rule.PauseMinutes)) { bad.Add(q); open = false; continue; }
            start = last = t; open = true;
        }
        if (last == null) return new() { Band = rule.Band, Violations = bad };
        var end = start!.Value.AddMinutes(rule.MaxMinutes);
        if (open && nowUtc < end) return new() { Band = rule.Band, OpenUntilUtc = end, Violations = bad };
        // un minuto in più: ultimo QSO alle 18:42, si riprende alle 18:53 come nell'esempio del regolamento
        var free = last.Value.AddMinutes(rule.PauseMinutes + 1);
        return new() { Band = rule.Band, FreeAtUtc = nowUtc < free ? free : null, Violations = bad };
    }

    /// <summary>Riga breve per la barra del titolo; vuota se non c'è nulla da sapere.</summary>
    public string Text(DateTime nowUtc) =>
        OpenUntilUtc is { } o ? $"{Band} m: fino alle {o.AddMinutes(-1):HH:mm} ({Left(o, nowUtc)})"
        : FreeAtUtc is { } f ? $"{Band} m: pausa fino alle {f:HH:mm} ({Left(f, nowUtc)})" : "";

    static string Left(DateTime to, DateTime now) { var s = Math.Max(0, (int)(to - now).TotalSeconds); return $"{s / 60}:{s % 60:00}"; }
}
