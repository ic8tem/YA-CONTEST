// YA-CONTEST — GPL-3.0-or-later
// «Cerca nel log»: più parole insieme (tutte devono tornare): nominativo, banda, modo, ora, numero. «dl 20 cw 14:» = i tedeschi in CW
// sui 20 metri fra le 14:00 e le 14:59. Si guarda soltanto: il log, il punteggio e le esportazioni non sanno niente della ricerca.
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class LogSearch
{
    sealed record Word(string Text, string? Band, Mode? Mode, int Nr, bool OnlyNr, int From, int To);   // From–To: minuti del giorno, -1 = non è un'ora

    readonly List<Word> _words;
    readonly Func<Qso, string> _serial;

    public bool Empty => _words.Count == 0;

    /// <param name="bands">Bande che si possono scrivere da sole («20», «20m», «2m», «70cm»): quelle del contest e del log.</param>
    /// <param name="serialOf">Progressivo ricevuto del QSO, "" se il contest non ce l'ha. Chiamata solo se uno dei campi ricevuti è quel numero.</param>
    public LogSearch(string? text, IEnumerable<string> bands, Func<Qso, string>? serialOf = null)
    {
        _serial = serialOf ?? (_ => "");
        var b = bands.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        _words = (text ?? "").Trim().ToUpperInvariant().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select(w => Parse(w, b)).ToList();
    }

    static Word Parse(string w, List<string> bands)
    {
        static int Number(string s) => s.Length is > 0 and <= 6 && s.All(c => c is >= '0' and <= '9') ? int.Parse(s, CultureInfo.InvariantCulture) : -1;
        if ((w[0] == '#' ? w[1..] : w.StartsWith("NR", StringComparison.Ordinal) ? w[2..] : "") is { Length: > 0 } after && Number(after) is >= 0 and var only) return new(w, null, null, only, true, -1, -1);
        if (w.IndexOf(':') is > 0 and var k && Number(w[..k]) is >= 0 and <= 23 and var h && w[(k + 1)..] is { Length: <= 2 } m && (m.Length == 0 || Number(m) is >= 0 and var mm && mm <= (m.Length == 1 ? 5 : 59)))
            return m.Length switch   // «14:» tutta l'ora, «14:0» dalle 14:00 alle 14:09, «14:05» quel minuto
            {
                0 => new(w, null, null, -1, false, h * 60, h * 60 + 59),
                1 => new(w, null, null, -1, false, h * 60 + Number(m) * 10, h * 60 + Number(m) * 10 + 9),
                _ => new(w, null, null, -1, false, h * 60 + Number(m), h * 60 + Number(m)),
            };
        // la banda vince sul numero e sul nominativo: il numero 20 si cerca con #20
        var band = bands.FirstOrDefault(x => w.Equals(x, StringComparison.OrdinalIgnoreCase) || char.IsDigit(x[^1]) && w.Equals(x + "M", StringComparison.OrdinalIgnoreCase));
        if (band != null) return new(w, band, null, -1, false, -1, -1);
        int n = Number(w);
        if (n >= 0) return w.Length == 4 && n / 100 <= 23 && n % 100 <= 59 ? new(w, null, null, n, false, n / 100 * 60 + n % 100, n / 100 * 60 + n % 100) : new(w, null, null, n, false, -1, -1);
        Mode? mode = !char.IsDigit(w[0]) && Enum.TryParse<Mode>(w, out var v) ? v : null;
        return new(w, null, mode, -1, false, -1, -1);
    }

    public bool Match(Qso q)
    {
        foreach (var w in _words) if (!Is(w, q.Call, q.Band, q.Mode, q.TimeUtc, q)) return false;
        return true;
    }

    /// <summary>Le righe dei QTC: stazione, nominativo e numero del QSO che portano.</summary>
    public bool Match(Qtc t)
    {
        foreach (var w in _words)
            if (!Is(w, QtcRules.OtherOf(t), t.Band, t.Mode, t.TimeUtc, null) && !(w.Band == null && !w.OnlyNr && t.QsoCall.Contains(w.Text, StringComparison.OrdinalIgnoreCase)) && !(w.Nr >= 0 && SameNr(t.QsoNr, w.Nr))) return false;
        return true;
    }

    static bool SameNr(string? s, int nr) => int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n == nr;

    bool Is(Word w, string call, string band, Mode mode, DateTime utc, Qso? q)
    {
        if (w.Band != null) return band.Equals(w.Band, StringComparison.OrdinalIgnoreCase);
        if (w.From >= 0 && utc.Hour * 60 + utc.Minute is var at && at >= w.From && at <= w.To) return true;
        if (w.Nr >= 0 && q != null && (q.SentNr == w.Nr || q.RcvdExch.Any(x => SameNr(x, w.Nr)) && SameNr(_serial(q), w.Nr))) return true;
        if (w.OnlyNr || w.From >= 0 && w.Nr < 0) return false;
        return w.Mode == mode || call.Contains(w.Text, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Il progressivo ricevuto («» se quella stazione non lo manda): una zona o una potenza uguale al numero cercato non conta.</summary>
    public static Func<Qso, string> SerialOf(ScoringEngine e) => q =>
    {
        var f = e.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++) if (f[i].Kind == "serial") return q.RcvdExch[i];
        return "";
    };
}
