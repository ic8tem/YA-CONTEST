// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;

namespace YaContest.Core.Model;

/// <summary>Lettura dei campi della finestra «Modifica QSO»: null = non si capisce, la finestra deve restare aperta.</summary>
public static class QsoEdit
{
    static readonly string[] Full = { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd HHmm", "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy HH:mm", "d/M/yyyy H:mm:ss", "d/M/yyyy H:mm" };
    static readonly string[] Hour = { "HH:mm:ss", "HH:mm", "H:mm", "HHmm" };

    /// <summary>Gli stessi dati scritti dall'operatore: il numero nel log e quello che calcola il programma (punti, doppi, paese) non contano.</summary>
    public static bool Same(Qso a, Qso b) =>
        a.TimeUtc == b.TimeUtc && a.FreqKHz == b.FreqKHz && a.Band == b.Band && a.Mode == b.Mode && a.Call == b.Call && a.SentRst == b.SentRst && a.SentExch == b.SentExch
        && a.RcvdRst == b.RcvdRst && a.RcvdExch.SequenceEqual(b.RcvdExch) && a.RcvdAs == b.RcvdAs && a.MyRefs == b.MyRefs && a.SentNr == b.SentNr && a.Operator == b.Operator && a.Radio == b.Radio && a.IsRun == b.IsRun
        && a.Comment == b.Comment && a.Station == b.Station && a.XQso == b.XQso && a.NoCat == b.NoCat && a.TxForbidden == b.TxForbidden && a.LocUnconfirmed == b.LocUnconfirmed;

    /// <summary>
    /// Prima di salvare una correzione: il QSO nel log è ancora quello che si è aperto? Con più postazioni può averlo corretto o
    /// cancellato un'altra. Null = si può salvare, altrimenti perché no.
    /// </summary>
    public static string? Conflict(Qso opened, Qso? now) =>
        now == null ? "Questo QSO nel log non c'è più: intanto è stato cancellato, da qui o da un'altra postazione. La correzione non è stata salvata. Premi Annulla."
        : Same(opened, now) ? null
        : "Intanto un'altra postazione ha corretto questo QSO: la tua correzione non è stata salvata, per non cancellare la sua. Premi Annulla e riapri il QSO per vedere com'è adesso.";

    /// <summary>Rapporto di serie del modo: 59 in fonia, 599 negli altri.</summary>
    public static string DefaultRst(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";

    /// <summary>Rapporto dopo un cambio di modo: quello di serie segue il modo nuovo (599 → 59), uno scritto apposta (57, -12) resta.</summary>
    public static string RstForMode(string? rst, Mode from, Mode to) => (rst ?? "").Trim() is var r && r == DefaultRst(from) ? DefaultRst(to) : rst ?? "";

    /// <summary>Lo stesso nello scambio inviato, dove il rapporto è la prima parola («599 15» → «59 15»).</summary>
    public static string SentForMode(string? sent, Mode from, Mode to)
    {
        var p = (sent ?? "").Split(' ');
        p[0] = RstForMode(p[0], from, to);
        return string.Join(" ", p);
    }

    /// <summary>Data e ora UTC; con la sola ora resta la data di prima.</summary>
    public static DateTime? Time(string? text, DateTime old)
    {
        var t = (text ?? "").Trim();
        const DateTimeStyles st = DateTimeStyles.AllowInnerWhite | DateTimeStyles.NoCurrentDateDefault;
        if (DateTime.TryParseExact(t, Full, CultureInfo.InvariantCulture, st, out var d)) return DateTime.SpecifyKind(d, DateTimeKind.Utc);
        if (DateTime.TryParseExact(t, Hour, CultureInfo.InvariantCulture, st, out var h)) return DateTime.SpecifyKind(old.Date + h.TimeOfDay, DateTimeKind.Utc);
        return null;
    }

    /// <summary>
    /// Frequenza in kHz e banda. «14.025» è in MHz: si accetta se così cade in una banda (prima quelle del contest). Vuota o 0 =
    /// frequenza non nota, resta la banda di prima.
    /// </summary>
    public static (double KHz, string Band)? Freq(string? text, string oldBand, IReadOnlyCollection<string> contestBands)
    {
        var t = (text ?? "").Trim().Replace(',', '.');
        if (t.Length == 0) return (0, oldBand);
        if (!double.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v)) return null;
        if (v == 0) return (0, oldBand);
        var c = new[] { v, Math.Round(v * 1000, 3) }.Select(k => (KHz: k, Band.FromKHz(k)?.Name)).Where(x => x.Name != null).ToList();
        if (c.Count == 0) return null;
        var hit = c.FirstOrDefault(x => contestBands.Contains(x.Name!, StringComparer.OrdinalIgnoreCase));
        if (hit.Name == null) hit = c[0];
        return (hit.KHz, hit.Name!);
    }
}
