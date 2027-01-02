// YA-CONTEST — GPL-3.0-or-later
// Risultato della verifica dei condotti per le prossime 24 ore: zona della stazione e paesi entro 1000 km, banda per
// banda, e le parole con cui si mostra. Il conto è in DuctCheck.cs; qui non si scarica niente.
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tropo;

/// <summary>Un paese: direzione, distanza e giudizio per ogni banda.</summary>
internal sealed record DuctRow(TropoTarget Target, double Az, double Km, IReadOnlyDictionary<string, DuctPeriod> Bands);

/// <summary>Climate = false se qualche strato è stimato senza la climatologia ITU-R P.453. Antenna = quota sul mare (m); AntennaFromModel = dal suolo del modello e non dal terreno vero.</summary>
internal sealed record DuctReport(DateTime CheckedUtc, DateTime RunUtc, string Source, double Antenna, bool AntennaFromModel, bool Climate,
    IReadOnlyList<string> Bands, IReadOnlyDictionary<string, DuctPeriod> Zone, IReadOnlyList<DuctRow> Rows)
{
    public const int Hours = 24;
    /// <summary>Oltre, la griglia propria non arriva più in tutte le direzioni.</summary>
    public const double MaxKm = 1000;

    /// <summary>Bande da verificare: quelle del contest da 50 MHz in su, dalla più bassa; senza contest VHF 144, 432 e 1296.</summary>
    public static List<string> BandsFor(IEnumerable<string> contest)
    {
        var l = contest.Where(b => DuctCheck.Mhz(b) > 0).Distinct().OrderBy(DuctCheck.Mhz).ToList();
        return l.Count > 0 ? l : new List<string> { "2", "70cm", "23cm" };
    }

    /// <summary><paramref name="ground"/> = quota del terreno alla stazione (null = non si sa: vale il suolo del modello).</summary>
    public static DuctReport Build(OwnForecast.Snapshot s, GeoPoint me, IReadOnlyList<string> bands, double? ground, double antennaAgl, DateTime nowUtc, CancellationToken ct)
    {
        var when = Enumerable.Range(0, s.Times.Length).Where(t => s.Times[t] >= nowUtc.AddMinutes(-90) && s.Times[t] <= nowUtc.AddHours(Hours)).ToList();
        double ant = ground is double g ? g + antennaAgl : double.NaN;
        Func<double, double, DuctCell?> At(int t) => (la, lo) => OwnForecast.Cell(s, t, la, lo);
        DuctPeriod Over(Func<int, DuctNow> one) { ct.ThrowIfCancellationRequested(); return DuctCheck.Period(when.Select(one).ToList()); }
        var zone = bands.ToDictionary(b => b, b => Over(t => DuctCheck.Zone(At(t), me, s.Step, DuctCheck.Mhz(b), ant, antennaAgl, s.Times[t])));
        var rows = new List<DuctRow>();
        foreach (var x in TropoOutlook.Targets)
        {
            var p = new GeoPoint(x.Lat, x.Lon); double km = Geo.Km(me, p), az = Geo.Bearing(me, p);
            if (km is < 80 or > MaxKm) continue;
            rows.Add(new DuctRow(x, az, km, bands.ToDictionary(b => b, b => Over(t => DuctCheck.Path(At(t), me, az, km, DuctCheck.Mhz(b), ant, antennaAgl, s.Times[t])))));
        }
        double shown = !double.IsNaN(ant) ? ant : when.Select(t => OwnForecast.Cell(s, t, me.Lat, me.Lon)).FirstOrDefault(c => c != null) is { } home ? home.Elev + antennaAgl : double.NaN;
        return new DuctReport(nowUtc, s.RunUtc, s.Source, shown, double.IsNaN(ant), !when.Any(t => s.Ducts[t].Cast<DuctCell?>().Any(c => c != null && c.Ducts.Any(d => d.Guess))), bands, zone, rows);
    }

    /// <summary>Righe da mostrare per una banda: prima i probabili, poi i possibili, per ora e per distanza.</summary>
    public List<DuctRow> Open(string band) => Rows.Where(r => r.Bands[band].Best.Verdict >= DuctVerdict.Possible)
        .OrderByDescending(r => r.Bands[band].Best.Verdict).ThenBy(r => r.Bands[band].From).ThenBy(r => r.Km).ToList();
    public List<DuctRow> With(string band, DuctVerdict v) => Rows.Where(r => r.Bands[band].Best.Verdict == v).OrderBy(r => r.Az).ToList();
}

/// <summary>Le parole della verifica.</summary>
internal static class DuctText
{
    public static string Verdict(DuctVerdict v) => v switch { DuctVerdict.Likely => "probabile", DuctVerdict.Possible => "possibile", DuctVerdict.No => "no", _ => "dati insufficienti" };

    public static string Why(DuctReason r) => r switch
    {
        DuctReason.NoProfiles => "mancano i profili del modello in quella zona",
        DuctReason.NoDuct => "nessuno strato che faccia da condotto",
        DuctReason.TooShort => "il condotto si ferma troppo presto",
        DuctReason.TooHigh => "il condotto è troppo lontano dalla quota dell'antenna",
        DuctReason.Partial => "il condotto copre solo una parte della tratta",
        DuctReason.AntennaOut => "antenna fuori dal condotto: il segnale entra a fatica",
        DuctReason.FarOut => "il corrispondente resta fuori dal condotto",
        DuctReason.Weak => "vento, mare caldo o temporali possono romperlo",
        DuctReason.ThinForBand => "strato sottile per questa banda",
        DuctReason.NoClimate => "strato stimato senza la climatologia ITU-R P.453",
        _ => "",
    };

    /// <summary>Quote del condotto sul mare, arrotondate a 10 m.</summary>
    public static string Height(DuctNow n) => double.IsNaN(n.Base) ? "–" : $"{Math.Round(n.Base / 10) * 10:0}–{Math.Round(n.Top / 10) * 10:0} m";

    public static string Antenna(DuctNow n) => double.IsNaN(n.Gap) ? "–" : n.Gap == 0 ? "dentro" : n.Gap > 0 ? $"sotto di {n.Gap:0} m" : $"sopra di {-n.Gap:0} m";

    /// <summary>Ore in cui vale, UTC; col giorno quando non è oggi.</summary>
    public static string When(DuctPeriod p, DateTime nowUtc)
    {
        if (p.All.Count == 0) return "–";
        string H(DateTime t) => (t.Date == nowUtc.Date ? "" : t.ToString("ddd ")) + t.ToString("HH");
        return p.From == p.To ? H(p.From) + "Z" : $"{H(p.From)}–{H(p.To)}Z";
    }
}
