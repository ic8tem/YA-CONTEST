// YA-CONTEST — GPL-3.0-or-later
// Distanze VHF/UHF/SHF poco plausibili per banda e modo: solo in File › Verifica del regolamento (QSO da rivedere),
// mai durante il traffico (decisione dell'utente). Un QSO oltre il massimo è quasi sempre un locatore copiato male
// (JN61FW → JO61FW sposta la stazione di 1000 km): il log checker lo toglie, meglio ricontrollarlo prima dell'invio.
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class DistancePlausibility
{
    /// <summary>
    /// Massimi plausibili in km, per banda: (fonia/CW, digitali deboli come FT8/FT4, meteor scatter MSK144/JT6M/FSK441).
    /// Valori prudenti: devono segnalare gli errori evidenti, non i DX veri. Bande senza riga (HF, 6 m) = nessun controllo.
    /// </summary>
    /// <remarks>
    /// 6 m: Es multi-salto, F2 e TEP portano ovunque → nessun limite.
    /// 4 m: Es doppio salto fino a ~4000–5000 km; F2 rarissimo → 6000.
    /// 2 m: tropo normale e forte ~1000–1500 km, Es singolo fino a ~2300; i condotti atlantici (EA8–G, ~2800) sono rari → 2000;
    ///      meteor scatter fino a ~2300 km geometrici → 2400; FT8 in tropo/Es → 2500.
    /// 70 cm: condotti e tropo forte fino a ~1500 → 1500 (FT8 2000, MS 2300).
    /// 23 cm: 1200 (FT8 1600). 13/9 cm: 1000. 6/3 cm: 900 (rain scatter e condotti).
    /// 1,2 cm: 600. Onde millimetriche (6 mm e oltre): 400, 300 dai 122 GHz, 200 a 241 GHz.
    /// 1,25 m e 33 cm (bande della Regione 2, contest ARRL): come i vicini 2 m e 23 cm.
    /// EME: nei contest via Luna non si controlla niente; negli altri (IARU R1) l'EME non vale e un QSO così finisce nella lista, è voluto.
    /// </remarks>
    public static readonly IReadOnlyDictionary<string, (int Voice, int Digital, int MeteorScatter)> MaxKm =
        new Dictionary<string, (int, int, int)>(StringComparer.OrdinalIgnoreCase)
        {
            ["4"] = (6000, 6000, 6000),
            ["2"] = (2000, 2500, 2400),
            ["1.25m"] = (2000, 2500, 2400),
            ["70cm"] = (1500, 2000, 2300),
            ["33cm"] = (1200, 1600, 1600),
            ["23cm"] = (1200, 1600, 1600),
            ["13cm"] = (1000, 1300, 1300),
            ["9cm"] = (1000, 1300, 1300),
            ["6cm"] = (900, 1100, 1100),
            ["3cm"] = (900, 1100, 1100),
            ["1.2cm"] = (600, 700, 700),
            ["6mm"] = (400, 450, 450),
            ["4mm"] = (400, 450, 450),
            ["2.5mm"] = (300, 350, 350),
            ["2mm"] = (300, 350, 350),
            ["1.2mm"] = (200, 250, 250),
        };

    public static bool IsMeteorScatter(Mode m) => m is Mode.MSK144 or Mode.JT6M or Mode.FSK441;
    public static bool IsWeakDigital(Mode m) => m is Mode.FT8 or Mode.FT4 or Mode.DIGI or Mode.PSK or Mode.RTTY;

    /// <summary>Massimo plausibile per banda e modo, o null se la banda non si controlla.</summary>
    public static int? Max(string band, Mode mode)
    {
        if (!MaxKm.TryGetValue(band, out var m)) return null;
        return IsMeteorScatter(mode) ? m.MeteorScatter : IsWeakDigital(mode) ? m.Digital : m.Voice;
    }

    /// <summary>
    /// Motivo da mostrare se la distanza tra il mio locatore e quello ricevuto supera il massimo plausibile; null altrimenti
    /// (banda non controllata, locatori mancanti o non validi).
    /// </summary>
    public static string? Check(string myLocator, string hisLocator, string band, Mode mode)
    {
        if (Max(band, mode) is not int max) return null;
        myLocator = myLocator.Trim(); hisLocator = hisLocator.Trim();
        if (myLocator.Length < 4 || hisLocator.Length < 4 || !Locator.IsValid(myLocator) || !Locator.IsValid(hisLocator)) return null;
        int km = (int)Math.Round(Locator.Km(myLocator, hisLocator));
        if (km <= max) return null;
        var bandName = Band.FromName(band) is { LowKHz: < 100000 } ? band + " m" : band;
        return $"{km} km (max plausibile {max} su {bandName} {mode}): spesso un locatore copiato male";
    }

    /// <summary>Lo stesso per un QSO del log: il locatore ricevuto è il campo «locator»/«locator4» dello scambio.</summary>
    public static string? Check(ScoringEngine engine, Qso q)
    {
        if (MoonEphemeris.IsEmeContest(engine.Def.Id) || MoonEphemeris.IsEmeContest(engine.Def.Name)) return null;   // via Luna ogni distanza va bene
        var fields = engine.FieldsFor(q.Call, q.RcvdExch);
        int i = fields.ToList().FindIndex(f => f.Kind is "locator" or "locator4");
        if (i < 0 || i >= q.RcvdExch.Length) return null;
        return Check(engine.Me.Locator, q.RcvdExch[i], q.Band, q.Mode);
    }
}
