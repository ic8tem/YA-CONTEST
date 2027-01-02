// YA-CONTEST — GPL-3.0-or-later
// Limiti di CW e SSB banda per banda, scelti dall'utente: servono a dedurre il modo di uno spot che non lo dice e a mettere
// la radio in quel modo con un clic. Dove non è chiaro (modi stretti e digitali) non si decide.
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Core.Contest;

public static class BandPlan
{
    /// <summary>CwTo: fin qui è CW; PhoneFrom: da qui è SSB; MixedTo: fin qui in gara si trovano ancora CW e RTTY (uno spot senza
    /// modo non si nasconde); RttyFrom–RttyTo: tratto che in un contest con la RTTY resta incerto anche se cade nella SSB o nel CW.</summary>
    readonly record struct Limits(double CwTo, double PhoneFrom, double MixedTo, double RttyFrom = 0, double RttyTo = 0);

    static readonly Dictionary<string, Limits> Table = new()
    {
        ["160"] = new(1840, 1840, 1843, 1838, 1843),
        ["80"] = new(3570, 3600, 3600),
        ["40"] = new(7040, 7060, 7060),
        ["30"] = new(10150, double.MaxValue, 10150),
        ["20"] = new(14070, 14112, 14150),
        ["17"] = new(18092.99, 18110, 18110),
        ["15"] = new(21070, 21151, 21151),
        ["12"] = new(24914.99, 24930, 24930),
        ["10"] = new(28070, 28300, 28300),
        ["6"] = new(50024.99, 50100, 50100),
    };

    /// <summary>"CW", "PH", "DG" (CW o digitali, non si sa) o "" (fuori banda, dai 4 m in su). <paramref name="rtty"/>: il contest ha la RTTY.</summary>
    public static string ModeAt(double khz, bool rtty)
    {
        var b = Band.FromKHz(khz);
        if (b == null || b.LowKHz >= 70000) return "";
        if (!Table.TryGetValue(b.Name, out var l)) return khz < b.LowKHz + 25 ? "CW" : "DG";
        if (rtty && khz >= l.RttyFrom && khz < l.RttyTo) return "DG";
        return khz >= l.PhoneFrom ? "PH" : khz <= l.CwTo ? "CW" : "DG";
    }

    /// <summary>
    /// Come <see cref="ModeAt"/>, per i modi del contest: dove in gara si trovano anche CW e RTTY uno spot non è mai di un modo che il
    /// contest non ha (RTTY a 7035, CW a 14120), altrimenti la band map lo nasconderebbe e quella frequenza sembrerebbe libera.
    /// </summary>
    public static string ModeAt(double khz, bool cw, bool phone, bool rtty)
    {
        var m = ModeAt(khz, rtty);
        if (m is not ("CW" or "PH") || Band.FromKHz(khz) is not { } b || !Table.TryGetValue(b.Name, out var l)) return m;
        if (m == "CW" && !cw && rtty && khz >= b.LowKHz + 25) return "DG";
        if (m == "PH" && !phone && (cw || rtty) && khz < l.MixedTo) return "DG";
        return m;
    }

    // ------------------------------------------------------------------ da 50 MHz in su

    /// <summary>Segmenti dei beacon (kHz, frequenza vera).</summary>
    static readonly (double Lo, double Hi)[] BeaconSegments = { (144400, 144500), (432400, 432490), (1296800, 1296994) };
    public static bool InBeaconSegment(double khz) => BeaconSegments.Any(b => khz >= b.Lo && khz <= b.Hi);

    /// <summary>Un beacon, per il nominativo (/B, /BCN) o perché sta nel loro segmento: si ascolta, non si lavora.</summary>
    public static bool IsBeacon(string call, double khz) =>
        InBeaconSegment(khz) || call.EndsWith("/B", StringComparison.OrdinalIgnoreCase) || call.EndsWith("/BCN", StringComparison.OrdinalIgnoreCase);

    /// <summary>Bande col confine scelto dall'utente: la parte in banda stretta, dove finisce il CW e comincia la SSB, e dove finisce
    /// (da lì APRS, FM e ripetitori).</summary>
    static readonly Dictionary<string, (double From, double Phone, double To)> Narrow = new()
    {
        ["2"] = (144000, 144150, 144794), ["70cm"] = (432000, 432150, 432500), ["23cm"] = (1296000, 1296150, 1296994),
    };

    /// <summary>Modo da mettere a una frequenza da 50 MHz in su di cui non si sa il modo; null = non si tocca.</summary>
    static Mode? VhfMode(double khz, IReadOnlyCollection<Mode>? contest)
    {
        if (contest is { Count: 1 }) return contest.First();   // Marconi: CW ovunque
        if (Ft8Spots.FrequencySaysFt8(khz) || Ft8Spots.FrequencySaysFt4(khz) || InBeaconSegment(khz)) return null;
        if (Band.FromKHz(khz) is not { } b || !Narrow.TryGetValue(b.Name, out var n) || khz < n.From || khz >= n.To) return null;
        return khz < n.Phone ? Mode.CW : Mode.SSB;
    }

    /// <summary>
    /// Modo in cui mettere la radio andando su uno spot, null = resta com'è: il modo dichiarato dallo spot ("CW", "PH", "RTTY"…; ""
    /// se non lo dice) o quello del tratto di banda se è chiaro (da 50 MHz in su: <see cref="VhfMode"/>). Mai un modo che il contest non prevede
    /// (<paramref name="contest"/> null = nessun contest aperto).
    /// </summary>
    public static Mode? RadioMode(string declared, double khz, IReadOnlyCollection<Mode>? contest, Mode current)
    {
        bool Has(Mode m) => contest == null || contest.Contains(m);
        if (declared.Length == 0)
        {
            if (khz >= 50000) return VhfMode(khz, contest) is { } v && v != current && Has(v) ? v : null;
            if (Ft8Spots.FrequencySaysFt8(khz)) return null;
            declared = ModeAt(khz, contest == null || Has(Mode.RTTY) || Has(Mode.PSK) || Has(Mode.DIGI));
        }
        Mode[] want = declared switch
        {
            "CW" => new[] { Mode.CW },
            "PH" => new[] { Mode.SSB, Mode.FM, Mode.AM },
            "RTTY" => new[] { Mode.RTTY },
            "PSK" => new[] { Mode.PSK },
            "FT8" => new[] { Mode.FT8 },
            "FT4" => new[] { Mode.FT4 },
            _ => Array.Empty<Mode>(),
        };
        if (want.Contains(current)) return null;
        foreach (var m in want) if (Has(m)) return m;
        return null;
    }
}
