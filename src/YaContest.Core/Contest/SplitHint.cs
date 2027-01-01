// YA-CONTEST — GPL-3.0-or-later
// «UP 2», «UP 1-3», «5 UP», «DN 2», «QSX 14205», «QSX UP» nel commento di uno spot: dove ascolta la stazione.
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Frequenza (kHz) su cui chiamare e scritta breve per la band map («UP 2», «QSX 14205»).</summary>
public sealed record SplitHint(double TxKHz, string Label)
{
    const RegexOptions Opt = RegexOptions.Compiled | RegexOptions.CultureInvariant;
    const string Word = @"(?<![A-Z0-9])(UP|DN|DWN|DOWN)";
    // «QSX 14205.5», «UP 14205», «QSX 14.205»
    static readonly Regex Absolute = new(@"(?<![A-Z0-9])(?:QSX|UP|DN|DWN|DOWN)\s*:?\s*(?:(\d{4,6}(?:[.,]\d{1,2})?)|(\d{1,3}[.,]\d{3}))(?![0-9A-Z])", Opt);
    // «QSX 205» su 14195: 14205
    static readonly Regex Short = new(@"(?<![A-Z0-9])QSX\s*:?\s*(\d{3})(?![0-9A-Z.,])", Opt);
    // «UP 2», «UP2», «UP 1-3», «UP 5/10», «UP 2 KHZ»; non «UP2L» (nominativo)
    static readonly Regex After = new(Word + @"(\s*\+?\s*)(\d{1,2}(?:[.,]\d)?)(?:\s?[-/]\s?(\d{1,2}(?:[.,]\d)?))?(?:\s?K(?:HZ|C)?)?(?![A-Z0-9])", Opt);
    // «5 UP»; non «ZONE 5 UP» né «EU-5 UP»
    static readonly Regex Before = new(@"(?<![A-Z0-9.,+\-/#])(?<!(?:ZONE|CQ|CQZ|ITU|NR|Z)\s)(\d{1,2}(?:[.,]\d)?)\s?(?:K(?:HZ|C)?\s)?(UP|DN|DWN|DOWN)(?![A-Z0-9])", Opt);
    static readonly Regex Signed = new(@"(?<![A-Z0-9])QSX\s*([+-])\s*(\d{1,2}(?:[.,]\d)?)(?![A-Z0-9])", Opt);
    // «UP» da solo; non «PILE UP»
    static readonly Regex Bare = new(@"(?<!(?:PILE|SPEED)[\s\-]?)" + Word + @"(?![A-Z0-9])", Opt);

    /// <summary>
    /// Legge il commento dello spot a <paramref name="khz"/>; null se non dice dove chiamare. Di un tratto («UP 1-3») vale l'inizio.
    /// «UP» senza numero: 1 kHz in CW e digitale, 5 kHz in fonia. La frequenza deve restare nella stessa banda.
    /// </summary>
    public static SplitHint? Parse(string? comment, double khz, bool phone)
    {
        var c = (comment ?? "").ToUpperInvariant();
        if (c.Length < 2 || Band.FromKHz(khz) is not { } band) return null;

        if (Absolute.Match(c) is { Success: true } a)
        {
            double f = a.Groups[1].Success ? Num(a.Groups[1].Value) : Math.Round(Num(a.Groups[2].Value) * 1000, 1);
            if (At(f, $"QSX {f.ToString("0.##", CultureInfo.InvariantCulture)}") is { } h) return h;
        }
        if (Short.Match(c) is { Success: true } s)
        {
            double f = Math.Floor(khz / 1000) * 1000 + Num(s.Groups[1].Value);
            if (At(f, $"QSX {f:0}") is { } h) return h;
        }
        if (Signed.Match(c) is { Success: true } g && Offset(g.Groups[1].Value == "+", g.Groups[2].Value, "") is { } hs) return hs;
        // «DN45» attaccato e con due cifre è un locatore
        if (After.Match(c) is { Success: true } m && !(m.Groups[1].Value == "DN" && m.Groups[2].Length == 0 && m.Groups[3].Length == 2)
            && Offset(m.Groups[1].Value == "UP", m.Groups[3].Value, m.Groups[4].Value) is { } ha) return ha;
        if (Before.Match(c) is { Success: true } b && Num(b.Groups[1].Value) <= 10 && Offset(b.Groups[2].Value == "UP", b.Groups[1].Value, "") is { } hb) return hb;
        if (Bare.Match(c) is { Success: true } w)
        {
            bool up = w.Groups[1].Value == "UP"; double d = phone ? 5 : 1;
            return At(khz + (up ? d : -d), up ? "UP" : "DN");
        }
        return null;

        SplitHint? At(double f, string label) => Band.FromKHz(f)?.Name == band.Name && Math.Abs(f - khz) >= 0.1 ? new(Math.Round(f, 2), label) : null;
        SplitHint? Offset(bool up, string n, string to)
        {
            double d = Num(n);
            return d <= 0 || d > 50 ? null : At(khz + (up ? d : -d), (up ? "UP " : "DN ") + n.Replace(',', '.') + (to.Length > 0 ? "-" + to.Replace(',', '.') : ""));
        }
    }

    static double Num(string s) => double.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture);
}

/// <summary>Dove ascoltano le stazioni spottate con «UP»: lo spot dopo (RBN, skimmer) di solito non lo ripete, perciò si ricorda.</summary>
public sealed class SplitHints
{
    public const double SameKHz = 1;
    public static readonly TimeSpan Keep = TimeSpan.FromMinutes(30);
    readonly Dictionary<string, (SplitHint Hint, double KHz, DateTime Time)> _by = new(StringComparer.OrdinalIgnoreCase);
    static string Key(string call, double khz) => call.Trim() + "|" + Band.FromKHz(khz)?.Name;

    /// <summary>Si cambia banda e la trasmissione in split non è già su quella nuova: lo split di prima non serve più.</summary>
    public static bool BandLeft(double fromKHz, double toKHz, double? splitTxKHz) =>
        Band.FromKHz(fromKHz) is { } a && Band.FromKHz(toKHz) is { } b && a.Name != b.Name && !(splitTxKHz is { } tx && Band.FromKHz(tx)?.Name == b.Name);

    public void Note(string call, double khz, string? comment, bool phone, DateTime now)
    {
        if (SplitHint.Parse(comment, khz, phone) is not { } h) return;
        if (_by.Count > 2000) foreach (var k in _by.Where(x => now - x.Value.Time > Keep).Select(x => x.Key).ToList()) _by.Remove(k);
        _by[Key(call, khz)] = (h, khz, now);
    }

    /// <summary>L'indicazione letta nell'ultima mezz'ora per la stazione su questa frequenza, null se non c'è o si è spostata.</summary>
    public SplitHint? For(string call, double khz, DateTime now) =>
        _by.TryGetValue(Key(call, khz), out var v) && Math.Abs(v.KHz - khz) <= SameKHz && now - v.Time < Keep ? v.Hint : null;
}
