// YA-CONTEST — GPL-3.0-or-later
// Verifica della possibilità di condotti: per la zona della stazione e lungo una direzione, banda per banda, dai profili
// GFS della previsione propria. Le regole vengono da LIVETROPOVHF di IC8TEM (Forecast/Link.cs): strato seguito da una
// cella all'altra, condotto di almeno 40 m, tratta coperta per almeno l'80%, angolo critico (un'antenna entra nel
// condotto se dista al massimo 8500 km · deficit · 10⁻⁶ dallo strato). Qui non c'è il terreno lungo la tratta.
// Se i profili mancano il giudizio è «dati insufficienti»: non si stima niente.
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tropo;

/// <summary>Condotto in una cella: quote sul mare (m), lunghezza d'onda massima (m), deficit (unità M). Weak = al suolo ma rimescolato (vento, strato limite alto, mare caldo) o rotto dalla convezione; Guess = stimato fra due livelli del modello senza climatologia P.453 (può essere gonfiato).</summary>
internal readonly record struct CellDuct(float Base, float Top, float Lambda, float Deficit, bool Surface, bool Weak, bool Guess = false)
{
    public float Depth => Top - Base;
}

/// <summary>Una cella a un istante: quota del suolo del modello e condotti trovati (elenco vuoto = profilo buono, nessun condotto).</summary>
internal sealed record DuctCell(float Elev, CellDuct[] Ducts)
{
    /// <summary>Strati tenuti per cella: i più forti.</summary>
    public const int MaxDucts = 4;

    public static DuctCell? From(ProfileResult? p)
    {
        if (p == null) return null;
        bool seaMix = p.Sea && p.SeaT2 <= -2, windMix = p.Wind10 > 8 || p.Blh > 1500, storm = p.Cape > 1500;
        return new DuctCell((float)p.Elev, p.Layers.Where(l => l.Deficit > 0 && l.LambdaMax > 0).OrderByDescending(l => l.LambdaMax).Take(MaxDucts).Select(l =>
            new CellDuct((float)l.DuctBase, (float)l.DuctTop, (float)l.LambdaMax, (float)l.Deficit, l.Surface,
                storm || l.Surface && windMix || seaMix && (l.Surface || l.DuctBase - p.Elev <= Refractivity.ElevatedBaseM), l.Guess)).ToArray());
    }
}

public enum DuctVerdict { NoData, No, Possible, Likely }

/// <summary>Perché il giudizio non è «probabile».</summary>
public enum DuctReason { None, NoProfiles, NoDuct, TooShort, TooHigh, Partial, AntennaOut, FarOut, Weak, ThinForBand, NoClimate }

/// <summary>Giudizio a un istante. Base/Top = condotto vicino alla stazione (m sul mare); Gap = metri fra antenna e condotto (0 = dentro, positivo = antenna sotto, negativo = sopra).</summary>
public sealed record DuctNow(DateTime Utc, DuctVerdict Verdict, DuctReason Reason, double Base, double Top, double Gap, double ReachKm);

/// <summary>Giudizio di un periodo: il migliore e le ore in cui vale (estremi compresi, istanti del modello).</summary>
public sealed record DuctPeriod(DuctNow Best, DateTime From, DateTime To, IReadOnlyList<DuctNow> All)
{
    /// <summary>Le ore buone comprendono quest'ora (ogni istante vale un'ora e mezza prima e dopo).</summary>
    public bool Includes(DateTime utc) => utc >= From.AddMinutes(-90) && utc <= To.AddMinutes(90);
}

internal static class DuctCheck
{
    public const double StepKm = 50, MinDepthM = 40, LikelyFrac = 0.8, PossibleFrac = 0.4, PossibleKm = 150;
    /// <summary>Copertura dei profili sotto cui non si giudica.</summary>
    public const double MinCover = 0.8;
    /// <summary>Oltre l'angolo critico il segnale entra sempre meno: fino a 200 m resta «possibile», poi il condotto è troppo alto (LIVETROPOVHF: esponenziale su 200 m).</summary>
    public const double SoftGapM = 200;
    /// <summary>Strati di due celle vicine (circa 100 km) ancora lo stesso condotto: si toccano o distano al massimo questo.</summary>
    const double JoinM = 150;
    /// <summary>Altezza dal suolo supposta per il corrispondente.</summary>
    const double FarAntennaM = 10;

    /// <summary>Distacco massimo (m) con cui un raggio orizzontale entra ancora nel condotto: ae·deficit·10⁻⁶, ae = 8500 km.</summary>
    public static double CriticalGap(double deficit) => 8.5 * Math.Max(0, deficit);

    /// <summary>Frequenza di chiamata (MHz) di una banda da 50 MHz in su; 0 se non è una banda VHF.</summary>
    public static double Mhz(string band) => band switch
    {
        "6" => 50.2, "4" => 70.2, "2" => 144.3, "1.25m" => 222.1, "70cm" => 432.2, "23cm" => 1296.2, "13cm" => 2320.2,
        "9cm" => 3400.1, "6cm" => 5760.1, "3cm" => 10368.1, "1.2cm" => 24048.1, "6mm" => 47088.1, "4mm" => 76032.1, _ => 0,
    };

    /// <summary>Quanto il condotto tiene la banda: 1 = intrappola, fra 0 e 1 = condotto «morbido» (λ fino a tre volte λmax), 0 = no.</summary>
    static double Hold(CellDuct d, double lambda) => d.Depth < MinDepthM ? 0 : Math.Clamp((d.Lambda / lambda - 1.0 / 3) / (2.0 / 3), 0, 1);

    static double Gap(double antenna, CellDuct d) => antenna < d.Base ? d.Base - antenna : antenna > d.Top ? d.Top - antenna : 0;
    static double Excess(double antenna, CellDuct d) => Math.Max(0, Math.Abs(Gap(antenna, d)) - CriticalGap(d.Deficit));

    /// <summary>
    /// Una direzione a un istante. <paramref name="cell"/> = cella del punto (null = profilo mancante); <paramref name="antenna"/>
    /// = quota dell'antenna sul mare (NaN = suolo del modello più <paramref name="antennaAgl"/>).
    /// </summary>
    public static DuctNow Path(Func<double, double, DuctCell?> cell, GeoPoint me, double az, double km, double mhz, double antenna, double antennaAgl, DateTime utc)
    {
        double lambda = 299.792458 / mhz;
        int n = Math.Max(1, (int)Math.Ceiling(km / StepKm));
        var c = new DuctCell?[n + 1];
        for (int i = 0; i <= n; i++) { var p = i == 0 ? me : Geo.Destination(me, az, km * i / n); c[i] = cell(p.Lat, p.Lon); }
        if (c[0] is not { } home || c.Count(x => x != null) < MinCover * (n + 1)) return new(utc, DuctVerdict.NoData, DuctReason.NoProfiles, double.NaN, double.NaN, double.NaN, 0);
        double ant = double.IsNaN(antenna) ? home.Elev + antennaAgl : antenna;

        bool any = c.Any(x => x != null && x.Ducts.Any(d => Hold(d, lambda) > 0)), thin = !any && c.Any(x => x is { Ducts.Length: > 0 });
        if (!any) return new(utc, DuctVerdict.No, thin ? DuctReason.ThinForBand : DuctReason.NoDuct, double.NaN, double.NaN, double.NaN, 0);

        // ogni condotto sopra la stazione (o sulla cella dopo) si segue finché resta unito: vale la strada migliore
        DuctNow? best = null; double bestRank = double.NegativeInfinity;
        for (int s = 0; s <= Math.Min(n, (int)(100 / StepKm)); s++)
        {
            if (c[s] == null) continue;
            foreach (var first in c[s]!.Ducts.Where(d => Hold(d, lambda) > 0))
            {
                var run = Follow(c, s, first, lambda);
                int end = s + run.Count - 1;
                double reach = km * end / n, frac = (double)run.Count / (n + 1);
                bool full = run.All(d => Hold(d, lambda) >= 1);
                double weak = (double)run.Count(d => d.Weak) / run.Count, guess = (double)run.Count(d => d.Guess) / run.Count;
                double outMe = Excess(ant, first), outFar = end == n && c[n] != null ? Excess(c[n]!.Elev + FarAntennaM, run[^1]) : 0;
                var (v, why) =
                    reach < PossibleKm && end < n || frac < PossibleFrac ? (DuctVerdict.No, DuctReason.TooShort)
                    : outMe > SoftGapM ? (DuctVerdict.No, DuctReason.TooHigh)
                    : frac < LikelyFrac ? (DuctVerdict.Possible, DuctReason.Partial)
                    : outMe > 0 ? (DuctVerdict.Possible, DuctReason.AntennaOut)
                    : outFar > 0 ? (DuctVerdict.Possible, DuctReason.FarOut)
                    : weak > 0.3 ? (DuctVerdict.Possible, DuctReason.Weak)
                    : !full ? (DuctVerdict.Possible, DuctReason.ThinForBand)
                    : guess > 0.3 ? (DuctVerdict.Possible, DuctReason.NoClimate)
                    : (DuctVerdict.Likely, DuctReason.None);
                double rank = (int)v * 10 + frac - outMe / 1e4;
                if (rank <= bestRank) continue;
                bestRank = rank; best = new(utc, v, why, first.Base, first.Top, Gap(ant, first), reach);
            }
        }
        return best ?? new(utc, DuctVerdict.No, DuctReason.TooShort, double.NaN, double.NaN, double.NaN, 0);   // condotti solo lontano dalla stazione
    }

    /// <summary>Lo stesso condotto da una cella alla successiva; un profilo mancante solo si salta tenendo la quota di prima.</summary>
    static List<CellDuct> Follow(DuctCell?[] c, int start, CellDuct first, double lambda)
    {
        var run = new List<CellDuct> { first };
        for (int i = start + 1; i < c.Length; i++)
        {
            var last = run[^1];
            if (c[i] == null)
            {
                if (i + 1 >= c.Length || c[i + 1] == null) break;
                run.Add(last); continue;
            }
            CellDuct? next = null; double far = double.MaxValue;
            foreach (var d in c[i]!.Ducts)
            {
                if (Hold(d, lambda) <= 0) continue;
                double apart = Math.Max(0, Math.Max(d.Base - last.Top, last.Base - d.Top));
                if (apart > JoinM) continue;
                double key = apart * 10 + Math.Abs(d.Top - last.Top);
                if (key < far) { far = key; next = d; }
            }
            if (next is not { } q) break;
            run.Add(q);
        }
        return run;
    }

    /// <summary>La zona della stazione: la sua cella e le otto intorno (passo di <paramref name="stepDeg"/> gradi).</summary>
    public static DuctNow Zone(Func<double, double, DuctCell?> cell, GeoPoint me, double stepDeg, double mhz, double antenna, double antennaAgl, DateTime utc)
    {
        double lambda = 299.792458 / mhz;
        var home = cell(me.Lat, me.Lon);
        var around = new List<DuctCell?>();
        for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (i != 0 || j != 0) around.Add(cell(me.Lat + i * stepDeg, me.Lon + j * stepDeg));
        int got = around.Count(x => x != null);
        if (home == null || got < 5) return new(utc, DuctVerdict.NoData, DuctReason.NoProfiles, double.NaN, double.NaN, double.NaN, 0);
        double ant = double.IsNaN(antenna) ? home.Elev + antennaAgl : antenna;
        DuctNow? best = null; double bestRank = double.NegativeInfinity;
        foreach (var d in home.Ducts)
        {
            double hold = Hold(d, lambda); if (hold <= 0) continue;
            double out1 = Excess(ant, d), near = (double)around.Count(x => x != null && x.Ducts.Any(q => Hold(q, lambda) > 0 && Math.Max(q.Base - d.Top, d.Base - q.Top) <= JoinM)) / got;
            var (v, why) = out1 > SoftGapM ? (DuctVerdict.No, DuctReason.TooHigh)
                : out1 > 0 ? (DuctVerdict.Possible, DuctReason.AntennaOut)
                : near < 0.5 ? (DuctVerdict.Possible, DuctReason.Partial)
                : d.Weak ? (DuctVerdict.Possible, DuctReason.Weak)
                : hold < 1 ? (DuctVerdict.Possible, DuctReason.ThinForBand)
                : d.Guess ? (DuctVerdict.Possible, DuctReason.NoClimate)
                : (DuctVerdict.Likely, DuctReason.None);
            double rank = (int)v * 10 + near - out1 / 1e4;
            if (rank > bestRank) { bestRank = rank; best = new(utc, v, why, d.Base, d.Top, Gap(ant, d), 0); }
        }
        return best ?? new(utc, DuctVerdict.No, home.Ducts.Length > 0 ? DuctReason.ThinForBand : DuctReason.NoDuct, double.NaN, double.NaN, double.NaN, 0);
    }

    /// <summary>
    /// Mette insieme gli istanti: il giudizio migliore e il primo gruppo di ore di fila in cui vale. «No» solo se ci sono
    /// dati in almeno metà delle ore, altrimenti «dati insufficienti».
    /// </summary>
    public static DuctPeriod Period(IReadOnlyList<DuctNow> all)
    {
        if (all.Count == 0) { var none = new DuctNow(default, DuctVerdict.NoData, DuctReason.NoProfiles, double.NaN, double.NaN, double.NaN, 0); return new(none, default, default, all); }
        var top = all.Max(x => x.Verdict);
        if (top <= DuctVerdict.No && all.Count(x => x.Verdict == DuctVerdict.NoData) * 2 > all.Count) top = DuctVerdict.NoData;
        int a = 0; while (all[a].Verdict != top) a++;
        int b = a; while (b + 1 < all.Count && all[b + 1].Verdict == top) b++;
        var best = all.Skip(a).Take(b - a + 1).OrderByDescending(x => x.ReachKm).ThenBy(x => x.Utc).First();
        return new DuctPeriod(best, all[a].Utc, all[b].Utc, all);
    }
}
