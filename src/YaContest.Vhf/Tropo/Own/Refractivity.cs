// YA-CONTEST — GPL-3.0-or-later
// Fisica della previsione propria ripresa da LIVETROPOVHF di IC8TEM (https://github.com/ic8tem/LIVETROPOVHF, GPL-3.0),
// file Forecast/OwnForecast.cs della versione 1.8.3 (classi Level, LayerDuct, ProfileResult e Refractivity): stesse
// formule, stesse soglie, stessi interruttori di fabbrica, quindi stesso indice. Tolto quello che di fabbrica non entra
// nell'indice (probabilità statistica di condotto, profilo normale CRPL, stima aggressiva ITU, condotto d'evaporazione,
// neve, scirocco, altezza del sole) e quello che serve solo ai percorsi col terreno.
namespace YaContest.Vhf.Tropo;

/// <summary>Un livello del profilo verticale: quota sul mare (m), pressione (hPa), temperatura (°C), umidità (%), N e M.</summary>
internal struct Level { public double Z, P, T, RH, N, M; }

/// <summary>
/// Strato rifrattivo fra due livelli consecutivi. Con i livelli GFS (passi di 200–1000 m) un'inversione sottile viene
/// "spalmata": se c'è un'inversione (aria più stabile e più secca sopra) il salto di N in eccesso sul normale si considera
/// concentrato in circa 50 m e se ne ricava il condotto potenziale: deficit di M, profondità e λ massima (Kerr).
/// </summary>
internal sealed class LayerDuct
{
    public bool Inversion, Resolved, Surface;   // stabile e più secco sopra; M cala già fra i due livelli; la base tocca il suolo
    public double Deficit, DuctTop, DuctBase;   // unità M; m s.l.m.
    public bool Guess;                          // strato più sottile dei livelli del modello e nessuna climatologia P.453 a frenarlo: può essere gonfiato
    public double LambdaMax;                    // lunghezza d'onda massima intrappolata (m), Kerr eq. 17 con calo lineare
    public bool Traps(double freqMHz) => LambdaMax >= 299.792458 / freqMHz;
}

/// <summary>Dati aggiuntivi di un'ora (NaN se la sorgente non li ha).</summary>
internal struct WxExtra
{
    public double W850, W700, Wind850;          // velocità verticale (m/s, positiva verso l'alto), vento a 850 hPa
    public double Sst, T80, Rh80, TL30, RhL30;  // superficie (sul mare = SST), 80 m e strato 30–0 hPa (solo NOMADS)
    public static readonly WxExtra None = new() { W850 = double.NaN, W700 = double.NaN, Wind850 = double.NaN, Sst = double.NaN, T80 = double.NaN, Rh80 = double.NaN, TL30 = double.NaN, RhL30 = double.NaN };
}

/// <summary>Analisi di un profilo verticale (un punto, un'ora): strati di Bean e Dutton, condotti, guadagno stimato.</summary>
internal sealed class ProfileResult
{
    public double Elev, Ns;
    public double LayerGainDb;             // guadagno dal solo gradiente (0..15 dB, −10 con sub-rifrazione)
    public bool Sub, HasDuct, SurfaceDuct;
    public double DuctDeficit;
    public double Wind10, Blh, Cape;
    public double W850 = double.NaN, W700 = double.NaN, Wind850 = double.NaN;
    public double StabDb;                  // termine di stabilità di Misme (dB, rispetto all'atmosfera standard)
    public double KDrop;                   // calo massimo della rifrazione potenziale K fra due livelli
    public bool Subsidence, Ascent;
    public double VertDb;                  // correzione per moto verticale (dB)
    public bool Sea;                       // punto sul mare (quota del modello sotto 5 m)
    public double Sst = double.NaN, SeaAirC = double.NaN, SeaT2 = double.NaN, Rh925 = double.NaN, SstDrop = double.NaN;
    public double Pmsl = double.NaN;       // pressione ridotta al livello del mare (hPa)
    public bool HighP;                     // alta pressione estesa e vento debole nei bassi strati
    public readonly List<LayerDuct> Layers = new();

    /// <summary>
    /// Correzione aria-mare (dB): aria in quota più calda del mare (inversione d'avvezione) +1 / +2 dB, −0,5 con aria umida,
    /// +1 se il mare si è raffreddato di 1,5 °C o più nelle 72 ore prima; mare più caldo dell'aria a 2 m di 2 °C o più
    /// −1,5 dB, di 4 °C o più −3 dB. Fra −3 e +3 dB.
    /// </summary>
    public double SeaAirDb
    {
        get
        {
            if (!Sea || double.IsNaN(Sst)) return 0;
            double d = 0;
            if (!double.IsNaN(SeaT2) && SeaT2 <= -2) d = SeaT2 <= -4 ? -3 : -1.5;
            else if (!double.IsNaN(SeaAirC) && SeaAirC >= Refractivity.SeaAirMinK)
            {
                d = SeaAirC >= Refractivity.SeaAirStrongK ? 2 : 1;
                if (Rh925 > 80) d -= 0.5;
                if (SstDrop >= 1.5) d += 1;
            }
            return Math.Max(-3, Math.Min(3, d));
        }
    }

    public double HighPDb => HighP && !Ascent ? Refractivity.HighPDbBonus : 0;

    /// <summary>Lo strato che intrappola la frequenza con il deficit maggiore (null se nessuno).</summary>
    public LayerDuct? BestDuct(double freqMHz)
    {
        LayerDuct? best = null;
        foreach (var l in Layers) if (l.Traps(freqMHz) && (best == null || l.Deficit > best.Deficit)) best = l;
        return best;
    }

    /// <summary>Condotto "morbido": anche onde fino a 3 volte più lunghe di λmax lo sentono. Strato e fattore 0–1 (1 = intrappola davvero).</summary>
    public (LayerDuct? Layer, double S) SoftDuct(double freqMHz)
    {
        double lam = 299.792458 / freqMHz;
        LayerDuct? best = null; double bs = 0;
        foreach (var l in Layers)
        {
            if (l.Deficit <= 0 || l.LambdaMax <= 0) continue;
            double s = Math.Max(0, Math.Min(1, (l.LambdaMax / lam - 1.0 / 3) / (2.0 / 3)));
            if (s > bs || (s == bs && best != null && l.Deficit > best.Deficit)) { bs = s; best = l; }
        }
        return (best, bs);
    }

    /// <summary>Guadagno di un condotto che intrappola la banda: 20 dB più 1 dB ogni 5 unità M di deficit, al massimo 25.</summary>
    static double DuctGain(double deficit) => Math.Min(25, 20 + deficit / 5.0);

    /// <summary>C'è un condotto (pieno o morbido) per la banda: solo allora il guadagno può superare 16 dB.</summary>
    public bool DuctLike(double freqMHz) => BestDuct(freqMHz) != null || SoftDuct(freqMHz).S > 0;

    /// <summary>Guadagno stimato in dB rispetto al profilo normale, per una frequenza.</summary>
    public double GainDb(double freqMHz)
    {
        double g = LayerGainDb;
        var bd = BestDuct(freqMHz);
        var (sl, sf) = bd == null ? SoftDuct(freqMHz) : (null, 0.0);
        if (bd != null) g = Math.Max(g, DuctGain(bd.Deficit));
        else if (sf > 0) g = Math.Max(g, 15 + sf * (DuctGain(sl!.Deficit) - 15));   // condotto morbido: da 15 verso 20–25 dB
        else if (Layers.Any(l => l.Deficit > 0)) g = Math.Max(g, 15);               // condotto troppo sottile per la banda
        // vento forte al suolo o strato limite molto alto cancellano i condotti al suolo (Bean e Dutton § 4.4)
        bool surf = bd != null ? bd.Surface : sl != null ? sl.Surface : HasDuct && SurfaceDuct;
        if (surf && g > 10)
        {
            if (Wind10 > 8) g = 10 + (g - 10) * 0.4;
            else if (Wind10 > 5) g = 10 + (g - 10) * 0.7;
            if (Blh > 1500) g = 10 + (g - 10) * 0.6;
        }
        if (Cape > 1500) g -= 3; else if (Cape > 800) g -= 1.5;                      // convezione forte: strati rotti
        if (bd == null) g += StabDb * (1 - sf);                                       // Misme: conta dove non c'è un condotto per la banda
        g += VertDb;                                                                  // subsidenza o moti ascendenti (Moler e Holden 1960)
        g += HighPDb;
        // il mare più caldo dell'aria rimescola solo i primi metri: non tocca uno strato con la base oltre 150 m dal suolo
        double sa = SeaAirDb;
        var lay = bd ?? sl;
        if (sa < 0 && lay != null && !lay.Surface && lay.DuctBase - Elev > Refractivity.ElevatedBaseM) sa = 0;
        g += sa;
        if (bd == null && sf <= 0) g = Math.Min(g, Refractivity.NoDuctCapDb);
        return g;
    }

    /// <summary>Indice 0–10 sulla scala di Hepburn (2,5 dB per unità), senza il bonus di persistenza.</summary>
    public double Index(double freqMHz) => Math.Max(0, Math.Min(10, GainDb(freqMHz) / 2.5));
}

/// <summary>Fisica del profilo: rifrattività, quote dei livelli, strati e condotti.</summary>
internal static class Refractivity
{
    public static readonly int[] PLevels = { 1000, 975, 950, 925, 900, 850, 800, 700, 600, 500 };
    public const double MismeDbPerJ = 0.07, DeltaWStd = 56;      // dB per J/kg di ΔW oltre l'atmosfera standard
    public const double NoDuctCapDb = 16;                        // tetto del guadagno senza condotto
    public const double DuctCeilingM = 2500;                     // strati cercati fino a questa altezza dal suolo
    public const double ElevatedBaseM = 150;
    public const double SeaAirMinK = 4, SeaAirStrongK = 7;
    public const double HighPDbBonus = 1.0, HighPHpa = 1020, HighPWind10 = 5, HighPWind850 = 8;
    public const double PersistMaxDb = 2, PersistThrDb = 13;
    public const int PersistSteps = 24;

    /// <summary>Temperatura potenziale (K).</summary>
    public static double Theta(double tC, double p) => (tC + 273.15) * Math.Pow(1000.0 / p, 0.2857);

    /// <summary>Indice di rifrazione potenziale K (Bean e Dutton § 6): N dell'aria portata adiabaticamente a 1000 hPa.</summary>
    public static double K(double p, double tC, double rh)
    {
        double th = Theta(tC, p);
        double e = Math.Max(0, Math.Min(100, rh)) / 100.0 * Es(tC, p) * 1000.0 / p;
        return 77.6 / th * (1000 + 4810.0 * e / th);
    }

    /// <summary>Pressione di saturazione del vapore (hPa) sull'acqua, ITU-R P.453-14 eq. 9.</summary>
    public static double Es(double tC, double p = 1013.25)
    {
        double ef = 1 + 1e-4 * (7.2 + p * (0.0320 + 5.9e-6 * tC * tC));
        return ef * 6.1121 * Math.Exp((18.678 - tC / 234.5) * tC / (tC + 257.14));
    }

    /// <summary>N = 77,6/T·(P + 4810·e/T) (ITU-R P.453), T in K, P ed e in hPa.</summary>
    public static double N(double pHpa, double tC, double rh)
    {
        double tk = tC + 273.15;
        double e = Math.Max(0, Math.Min(100, rh)) / 100.0 * Es(tC, pHpa);
        return 77.6 / tk * (pHpa + 4810.0 * e / tk);
    }

    /// <summary>Guadagno dal gradiente: 0 fino al limite del normale, 10 dB alla soglia di super-rifrazione, 15 dB a 157 N/km.</summary>
    static double Ramp(double grad, double lo, double hi) => grad <= lo ? 0 : grad < hi ? 10 * (grad - lo) / (hi - lo) : 10 + 5 * Math.Min(1, (grad - hi) / Math.Max(1, 157 - hi));

    /// <summary>Soglie di Bean e Dutton (NBS Monograph 92, tab. 6.5): limite alto del profilo normale e soglia di super-rifrazione (N/km).</summary>
    static (double NormHi, double SuperThr) LayerFor(double pMid) => pMid >= 850 ? (60, 100) : pMid >= 700 ? (50, 80) : pMid >= 600 ? (40, 70) : (30, 50);

    static Level Lev(double z, double p, double t, double rh)
    {
        var l = new Level { Z = z, P = p, T = t, RH = rh };
        l.N = N(p, t, rh); l.M = l.N + 157 * z / 1000.0;
        return l;
    }

    /// <summary>
    /// Costruisce il profilo dal suolo a 500 hPa (quote con l'equazione ipsometrica, temperatura virtuale) e ne analizza
    /// strati e condotti. Null se mancano i dati al suolo o ci sono meno di tre livelli.
    /// </summary>
    public static ProfileResult? Analyze(double elev, double ps, double t2, double rh2, double[] tLev, double[] rhLev,
                                         double wind10, double blh, double cape, double lat = double.NaN, double lon = double.NaN, WxExtra? extra = null)
    {
        var ex = extra ?? WxExtra.None;
        if (double.IsNaN(ps) || double.IsNaN(t2) || double.IsNaN(rh2)) return null;
        var r = new ProfileResult { Elev = elev, Wind10 = wind10, Blh = blh, Cape = cape, W850 = ex.W850, W700 = ex.W700, Wind850 = ex.Wind850, Sst = ex.Sst };
        var clim = P453.At(lat, lon);
        var lev = new List<Level>(13);
        double z0 = elev + 2;
        lev.Add(Lev(z0, ps, t2, rh2));
        for (int i = 0; i < PLevels.Length; i++)
        {
            double p = PLevels[i];
            if (p >= ps - 2) continue;                 // livello sotto il suolo (o troppo vicino)
            if (double.IsNaN(tLev[i]) || double.IsNaN(rhLev[i])) continue;
            var prev = lev[^1];
            double tv1 = Tv(prev.T, prev.RH, prev.P), tv2 = Tv(tLev[i], rhLev[i], p);
            lev.Add(Lev(prev.Z + 287.05 * (tv1 + tv2) / 2 / 9.80665 * Math.Log(prev.P / p), p, tLev[i], rhLev[i]));
        }
        // sul mare (quota del modello sotto 5 m) anche i livelli NOMADS vicini al suolo (80 m e strato 30–0 hPa)
        r.Sea = elev < 5;
        if (r.Sea && lev.Count >= 2)
        {
            double zNext = lev[1].Z;
            void AddLow(double z, double p, double t, double rh)
            {
                if (double.IsNaN(t) || double.IsNaN(rh) || z >= zNext - 10 || z <= z0 + 5) return;
                lev.Add(Lev(z, p, t, Math.Max(1, Math.Min(100, rh))));
            }
            double tv0 = Tv(t2, rh2, ps), pl = ps - 15;
            AddLow(elev + 80, ps * Math.Exp(-9.80665 * 78 / (287.05 * tv0)), ex.T80, ex.Rh80);
            AddLow(z0 + 287.05 * tv0 / 9.80665 * Math.Log(ps / pl), pl, ex.TL30, ex.RhL30);
            lev.Sort((a, b) => a.Z.CompareTo(b.Z));
        }
        if (lev.Count < 3) return null;
        r.Ns = lev[0].N;
        r.Pmsl = ps * Math.Pow(1 - 0.0065 * elev / (t2 + 0.0065 * elev + 273.15), -5.257);

        // ---- strati di Bean e Dutton: gradiente più forte fra livelli vicini, con le soglie dello strato
        double best = 0;
        for (int i = 1; i < lev.Count; i++)
        {
            double dz = (lev[i].Z - lev[i - 1].Z) / 1000.0;
            if (dz <= 0.01) continue;
            if (lev[i - 1].Z > z0 + DuctCeilingM) break;
            var (normHi, superThr) = LayerFor((lev[i].P + lev[i - 1].P) / 2);
            best = Math.Max(best, Ramp(-(lev[i].N - lev[i - 1].N) / dz, normHi, superThr));   // −dN/dh in N/km
        }
        // sub-rifrazione: N cresce con la quota nel primo strato sopra il suolo
        if (lev[1].N > lev[0].N && best < 1) { r.Sub = true; best = -10; }
        r.LayerGainDb = best;

        // ---- condotto visibile al modello: M cala con la quota; si prende quello con il deficit maggiore
        for (int i = 1; i < lev.Count; i++)
        {
            if (lev[i].M >= lev[i - 1].M) continue;
            int top = i;
            while (top + 1 < lev.Count && lev[top + 1].M < lev[top].M) top++;
            double mTop = lev[top].M, deficit = lev[i - 1].M - mTop;
            bool surf = true;                          // la base è il suolo se sotto M non torna mai uguale a quello della cima
            for (int k = i - 1; k > 0; k--) if (lev[k - 1].M <= mTop) { surf = false; break; }
            if (!r.HasDuct || deficit > r.DuctDeficit) { r.HasDuct = true; r.DuctDeficit = deficit; r.SurfaceDuct = surf; }
            i = top;
        }

        // ---- strati fra livelli consecutivi: condotti risolti e potenziali (salto netto nascosto dal passo dei livelli)
        for (int i = 1; i < lev.Count; i++)
        {
            var a = lev[i - 1]; var b = lev[i];
            double dz = b.Z - a.Z;
            if (dz < 10) continue;
            if (a.Z > z0 + DuctCeilingM) break;
            double excess = -(b.N - a.N) - 40 * dz / 1000.0;      // calo di N oltre il normale (40 N/km)
            if (excess <= 0) continue;
            double qa = Q(a), qb = Q(b), lapse = (a.T - b.T) / (dz / 1000.0);
            var ld = new LayerDuct { Inversion = lapse < 3.0 && (qa > 0 ? qb / qa : 1) < 0.8, Resolved = b.M < a.M, Guess = b.M >= a.M && !clim.Ok };
            double deficit = 0, top = (a.Z + b.Z) / 2;
            if (ld.Resolved) { deficit = a.M - b.M; top = b.Z; }
            else if (ld.Inversion) deficit = excess - 157 * 0.05;  // salto in circa 50 m a metà strato
            if (deficit > 0)
            {
                ld.Deficit = deficit; ld.DuctTop = top;
                double depth = deficit / 0.118;                    // sotto il salto M cresce di circa 118 unità/km
                if (ld.Resolved) depth = Math.Max(depth, b.Z - a.Z);
                ld.DuctBase = top - depth;
                if (ld.DuctBase <= lev[0].Z + 10) { ld.DuctBase = lev[0].Z; ld.Surface = true; }
                ld.LambdaMax = Kerr(deficit, ld.DuctTop - ld.DuctBase);
                if (!ld.Resolved && clim.Ok) DualCalc(ld, excess, a, b, lev[0].Z, clim);
            }
            r.Layers.Add(ld);
        }
        Weather(r, lev);
        return r;
    }

    /// <summary>Stabilità di Misme (ΔW nel primo km), calo di K, subsidenza o moti ascendenti, contrasto aria-mare.</summary>
    static void Weather(ProfileResult r, List<Level> lev)
    {
        // ΔW = g·∫(θ(z) − θ0)/θ0 dz fra il suolo e 1 km sopra (J/kg): lavoro per sollevare l'aria contro la stabilità
        double z0 = lev[0].Z, th0 = Theta(lev[0].T, lev[0].P), w = 0;
        for (int i = 1; i < lev.Count; i++)
        {
            double za = lev[i - 1].Z, zb = lev[i].Z;
            double ta = Theta(lev[i - 1].T, lev[i - 1].P) - th0, tb = Theta(lev[i].T, lev[i].P) - th0;
            if (zb > z0 + 1000)
            {
                double f = (z0 + 1000 - za) / Math.Max(1, zb - za), tm = ta + f * (tb - ta);
                w += (ta + tm) / 2 * (z0 + 1000 - za);
                r.StabDb = Math.Max(-4, Math.Min(6, MismeDbPerJ * (9.80665 * w / th0 - DeltaWStd)));
                break;
            }
            w += (ta + tb) / 2 * (zb - za);
        }
        for (int i = 1; i < lev.Count; i++)
            r.KDrop = Math.Max(r.KDrop, K(lev[i - 1].P, lev[i - 1].T, lev[i - 1].RH) - K(lev[i].P, lev[i].T, lev[i].RH));
        // moto verticale: −1 cm/s = discesa lenta tipica degli anticicloni; +5 cm/s = salita che rompe gli strati
        double wmin = Min(r.W850, r.W700), wmax = Max(r.W850, r.W700);
        r.Subsidence = !double.IsNaN(wmin) && wmax < -0.01 && (r.Layers.Any(l => l.Inversion || l.Resolved) || r.KDrop >= 15);
        r.Ascent = !double.IsNaN(wmax) && wmax > 0.05;
        r.VertDb = r.Subsidence ? 1.5 : r.Ascent ? -2 : 0;
        // sul mare: temperatura potenziale a 925 hPa (o 950) contro la SST, e aria a 2 m contro la SST
        if (!r.Sea || double.IsNaN(r.Sst)) return;
        r.SeaT2 = lev[0].T - r.Sst;
        foreach (var pl in new[] { 925.0, 950.0 })
        {
            int li = lev.FindIndex(x => Math.Abs(x.P - pl) < 0.5);
            if (li < 0) continue;
            r.SeaAirC = Theta(lev[li].T, lev[li].P) - 273.15 - r.Sst;
            r.Rh925 = lev[li].RH; break;
        }
    }

    static double Min(double a, double b) => double.IsNaN(a) ? b : double.IsNaN(b) ? a : Math.Min(a, b);
    static double Max(double a, double b) => double.IsNaN(a) ? b : double.IsNaN(b) ? a : Math.Max(a, b);

    /// <summary>Lunghezza d'onda massima intrappolata (m), Kerr 1951 eq. 17 con calo lineare di M nel condotto.</summary>
    public static double Kerr(double deficitM, double depthM) => deficitM > 0 && depthM > 0 ? 2 * Math.Sqrt(2) * (2.0 / 3.0) * Math.Sqrt(deficitM * 1e-6) * depthM : 0;

    /// <summary>
    /// Doppio calcolo di un condotto potenziale. A (già fatto): salto concentrato in 50 m. B: lo stesso salto distribuito
    /// sullo spessore climatologico ITU-R P.453 del punto. Per deficit e λmax si tiene il più basso dei due.
    /// </summary>
    static void DualCalc(LayerDuct ld, double excess, Level a, Level b, double ground, DuctClimate c)
    {
        double defA = ld.Deficit, lamA = ld.LambdaMax;
        double h = Math.Max(50, Math.Min(ld.Surface ? c.SThick : c.EThick, b.Z - a.Z));
        double defB = excess - 0.157 * h, topB = Math.Min(b.Z, (a.Z + b.Z) / 2 + h / 2), baseB = 0;
        bool surfB = false;
        if (defB > 0)
        {
            baseB = topB - h - defB / 0.118;
            if (baseB <= ground + 10) { baseB = ground; surfB = true; }
        }
        double lamB = defB > 0 ? Kerr(defB, topB - baseB) : 0;
        if (!(lamB < lamA || Math.Max(0, defB) < defA)) return;
        ld.Deficit = Math.Min(defA, Math.Max(0, defB));
        ld.LambdaMax = Math.Min(lamA, lamB);
        if (defB > 0 && lamB <= lamA) { ld.DuctTop = topB; ld.DuctBase = baseB; ld.Surface = surfB; }
    }

    /// <summary>Umidità specifica (kg/kg) di un livello.</summary>
    static double Q(Level l)
    {
        double e = Math.Max(0, Math.Min(100, l.RH)) / 100.0 * Es(l.T);
        return 0.622 * e / Math.Max(1, l.P - 0.378 * e);
    }

    /// <summary>Temperatura virtuale (K).</summary>
    static double Tv(double tC, double rh, double p)
    {
        double e = Math.Max(0, Math.Min(100, rh)) / 100.0 * Es(tC);
        return (tC + 273.15) * (1 + 0.61 * (0.622 * e / Math.Max(1, p - 0.378 * e)));
    }
}
