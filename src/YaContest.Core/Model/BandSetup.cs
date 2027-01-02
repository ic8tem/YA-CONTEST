// YA-CONTEST — GPL-3.0-or-later
// La stazione banda per banda: radio diretta o dietro un transverter, amplificatore sì o no, potenza massima, tempi del PTT e
// preamplificatore sul palo. Una banda senza riga lavora come sempre: radio diretta, amplificatore e tempi generali.
using System.Text.Json.Serialization;

namespace YaContest.Core.Model;

public sealed class BandRow
{
    public string Band { get; set; } = "";
    /// <summary>La radio lavora sulla frequenza intermedia: RF = IF + oscillatore (<see cref="Inverted"/>: RF = oscillatore − IF).</summary>
    public bool Xvtr { get; set; }
    public double LoMHz { get; set; }
    public bool Inverted { get; set; }
    /// <summary>Su questa banda l'amplificatore non c'è: vale come una banda esclusa.</summary>
    public bool NoAmp { get; set; }
    /// <summary>Potenza massima della radio su questa banda (W), da ricordare all'operatore; 0 = non scritta.</summary>
    public double MaxW { get; set; }
    /// <summary>Ritardo e coda del PTT su questa banda (ms); null = quelli generali.</summary>
    public int? LeadMs { get; set; }
    public int? TailMs { get; set; }
    /// <summary>Preamplificatore sul palo: il ritardo del PTT non scende sotto il minimo scelto.</summary>
    public bool Preamp { get; set; }

    [JsonIgnore] public bool IsDefault => !Xvtr && !NoAmp && MaxW <= 0 && LeadMs == null && TailMs == null && !Preamp;

    public double ToRf(double ifKHz) => !Xvtr ? ifKHz : Inverted ? LoMHz * 1000 - ifKHz : ifKHz + LoMHz * 1000;
    public double ToIf(double rfKHz) => !Xvtr ? rfKHz : Inverted ? LoMHz * 1000 - rfKHz : rfKHz - LoMHz * 1000;
    /// <summary>Con la radio su questa IF si è davvero su questa banda.</summary>
    public bool Fits(double ifKHz) => Model.Band.FromKHz(ToRf(ifKHz))?.Name is { } n && n.Equals(Band, StringComparison.OrdinalIgnoreCase);
}

public static class BandSetup
{
    public static BandRow? Row(IEnumerable<BandRow>? rows, string band) => rows?.FirstOrDefault(r => r.Band.Equals(band, StringComparison.OrdinalIgnoreCase));
    /// <summary>La riga della banda, se ci si arriva con un transverter.</summary>
    public static BandRow? Xvtr(IEnumerable<BandRow>? rows, string band) => Row(rows, band) is { Xvtr: true } r ? r : null;

    /// <summary>Frequenza che una radio può dare a un transverter: dentro una banda dei radioamatori o poco fuori, mai più di 10 MHz (144–148 MHz su 28–32).</summary>
    public static bool Possible(double ifKHz) => ifKHz > 0 && Band.All.Any(b => ifKHz >= Math.Max(b.LowKHz * 0.93, b.LowKHz - 10_000) && ifKHz <= Math.Min(b.HighKHz * 1.08, b.HighKHz + 10_000));

    /// <summary>Si va su questa frequenza vera con la radio già sulla sua IF (due transverter con la stessa, o 28 MHz diretti e 144 dal transverter): la radio non annuncerà niente. Mai, senza transverter.</summary>
    public static bool Silent(IEnumerable<BandRow>? rows, double rigKHz, double rfKHz) =>
        rows != null && rows.Any(r => r.Xvtr) && Math.Abs(rigKHz - (Xvtr(rows, Band.FromKHz(rfKHz)?.Name ?? "")?.ToIf(rfKHz) ?? rfKHz)) < 0.001;

    /// <summary>Perché con questa riga non si può lavorare su <paramref name="rfKHz"/> (oscillatore sbagliato), o null.</summary>
    public static string? Problem(BandRow? row, double rfKHz)
    {
        if (row is not { Xvtr: true }) return null;
        string F(double khz) => (khz / 1000).ToString("0.###", Lang.Culture);
        if (row.LoMHz <= 0) return $"{AmpBandPolicy.Label(row.Band)}: manca l'oscillatore del transverter";
        double i = row.ToIf(rfKHz);
        return Possible(i) ? null : $"{AmpBandPolicy.Label(row.Band)}: con l'oscillatore a {F(row.LoMHz * 1000)} MHz la radio andrebbe a {F(i)} MHz";
    }

    /// <summary>
    /// Banda vera con la radio a questa frequenza. Vale quella di adesso finché torna; poi la banda diretta, se il contest la prevede o se
    /// nessun transverter porta a una banda del contest; poi un transverter. Null = non si capisce: resta quella di adesso.
    /// </summary>
    public static string? Resolve(IReadOnlyCollection<BandRow> rows, double ifKHz, string now, IReadOnlyCollection<string>? contestBands)
    {
        var direct = Band.FromKHz(ifKHz)?.Name;
        if (direct != null && Xvtr(rows, direct) != null) direct = null;   // lì ci si arriva solo col transverter
        if (Xvtr(rows, now) is { } r ? r.Fits(ifKHz) : direct != null && direct.Equals(now, StringComparison.OrdinalIgnoreCase)) return now;
        var fit = rows.Where(x => x.Xvtr && x.Fits(ifKHz)).ToList();
        bool In(string b) => contestBands is { Count: > 0 } && contestBands.Contains(b, StringComparer.OrdinalIgnoreCase);
        var best = fit.FirstOrDefault(x => In(x.Band)) ?? fit.FirstOrDefault();
        if (direct != null && (best == null || In(direct) || !In(best.Band))) return direct;
        return best?.Band ?? direct;
    }

    /// <summary>Frequenza data da un altro programma (WSJT-X) che può non sapere del transverter: se è la IF della banda di adesso si torna alla frequenza vera.</summary>
    public static double Real(IEnumerable<BandRow>? rows, string now, double khz) =>
        Xvtr(rows, now) is { } r && Band.FromKHz(khz)?.Name != r.Band && r.Fits(khz) ? r.ToRf(khz) : khz;

    /// <summary>
    /// Come <see cref="Real"/>, ma senza CAT: la banda di adesso non la aggiorna nessuno e può essere di ieri. Una banda dove si arriva col transverter è già la frequenza
    /// vera (la radio lì non ci va); per il resto decidono la frequenza e il contest: 28,074 sono i 10 metri, o i 144 in un contest solo VHF.
    /// </summary>
    public static double RealNoCat(IReadOnlyCollection<BandRow> rows, double khz, IReadOnlyCollection<string>? contestBands) =>
        Band.FromKHz(khz)?.Name is { } d && Xvtr(rows, d) != null ? khz
        : Resolve(rows, khz, "", contestBands) is { } b && Xvtr(rows, b) is { } r && r.Fits(khz) ? r.ToRf(khz) : khz;

    /// <summary>La banda salvata l'altra volta, alla prima lettura della radio: vale solo se il contest la prevede (28,025 nel CQ WW sono i 10 metri anche se ieri si lavoravano i 144).</summary>
    public static string Remembered(string saved, IReadOnlyCollection<string>? contestBands) =>
        contestBands is { Count: > 0 } && !contestBands.Contains(saved, StringComparer.OrdinalIgnoreCase) ? "" : saved;

    /// <summary>Ritardo e coda del PTT su una banda: quelli della riga o quelli generali; col preamplificatore sul palo il ritardo non scende sotto <paramref name="preampMin"/>.</summary>
    public static (int Lead, int Tail) Ptt(IEnumerable<BandRow>? rows, string band, int lead, int tail, int preampMin)
    {
        var r = Row(rows, band);
        int l = Math.Clamp(r?.LeadMs ?? lead, 0, 1000), t = Math.Clamp(r?.TailMs ?? tail, 0, 2000);
        return (r?.Preamp == true ? Math.Max(l, Math.Clamp(preampMin, 0, 1000)) : l, t);
    }

    /// <summary>Il minimo da rispettare anche dove comanda un altro ritardo (RTTY, voce): quello del preamplificatore o della riga, 0 se la banda non ne ha.</summary>
    public static int Floor(IEnumerable<BandRow>? rows, string band, int preampMin) =>
        Row(rows, band) is { } r && (r.Preamp || r.LeadMs != null) ? Ptt(rows, band, 0, 0, preampMin).Lead : 0;

    /// <summary>
    /// Il transverter unico di prima diventa la riga della sua banda: quella a cui porta partendo dalla IF più bassa (116 → 144 da 28,
    /// 1152 → 1296 da 144). Null = non si capisce quale sia.
    /// </summary>
    public static BandRow? Convert(double loMHz, bool inverted)
    {
        if (loMHz <= 0) return null;
        BandRow? best = null; double low = double.MaxValue;
        foreach (var b in Band.All.Where(b => b.LowKHz >= 50_000))
        {
            var r = new BandRow { Band = b.Name, Xvtr = true, LoMHz = loMHz, Inverted = inverted };
            double x = r.ToIf(b.LowKHz), y = r.ToIf(b.HighKHz), a = Math.Min(x, y), z = Math.Max(x, y);
            foreach (var i in Band.All.Where(i => i.LowKHz is >= 14_000 and < 2_000_000 && i.LowKHz < b.LowKHz))
                if (a < i.HighKHz && z > i.LowKHz && i.LowKHz < low) { best = r; low = i.LowKHz; }
        }
        return best;
    }
}
