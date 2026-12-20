// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.MultiOp;

/// <summary>Famiglia della categoria multi-operatore, ai fini dell'interlock.</summary>
public enum InterlockCategory
{
    /// <summary>Nessun limite sul numero di trasmettitori (multi-multi, distribuito): resta solo "un segnale per banda".</summary>
    Unlimited,
    /// <summary>Multi-operatore singolo trasmettitore (MS / MULTI-ONE), con o senza stazione "mult".</summary>
    MultiSingle,
    /// <summary>Multi-operatore due trasmettitori (M2 / MULTI-TWO).</summary>
    MultiTwo,
}

/// <summary>Ruolo di una stazione in una multi-singolo: "run" (trasmettitore principale) o "mult" (solo nuovi moltiplicatori).</summary>
public enum TxRole { Run, Mult }

/// <summary>
/// Regole di interlock di una categoria multi-operatore, come dati (nessuna logica specifica per contest).
/// I preset con le fonti stanno in <see cref="InterlockPresets"/>.
/// </summary>
/// <remarks>
/// Trasmettitori: nel log ogni QSO porta il numero del trasmettitore in <c>Qso.Radio</c>.
/// In una multi-singolo tutti i Radio diversi da <see cref="MultTx"/> contano come l'unico trasmettitore "run" (TX 1),
/// così un secondo computer o un SO2R nella stessa postazione restano sotto le stesse regole;
/// <see cref="MultTx"/> (di norma 2) è la stazione mult, se ammessa. In M2 TX 1 e TX 2 sono indipendenti.
/// </remarks>
public sealed record InterlockRules
{
    public string Name { get; init; } = "";
    public InterlockCategory Category { get; init; } = InterlockCategory.Unlimited;

    /// <summary>Segnali trasmessi contemporaneamente al massimo (0 = nessun limite). MS = 1 (2 se c'è la stazione mult), M2 = 2.</summary>
    public int MaxSignals { get; init; }

    /// <summary>Un solo segnale per banda in ogni istante (vale per tutte le categorie multi dei contest maggiori).</summary>
    public bool OneSignalPerBand { get; init; } = true;

    /// <summary>Trasmettitori distinti ammessi nel log (M2 = 2; 0 = nessun controllo).</summary>
    public int MaxTransmitters { get; init; }

    /// <summary>Tempo minimo su una banda, contato dal primo QSO fatto sulla banda (la "regola dei 10 minuti"). Zero = nessuna regola.</summary>
    public TimeSpan MinTimeOnBand { get; init; }

    /// <summary>Se la regola del tempo minimo vale anche per la stazione mult (CQ WW, WPX, ARRL DX: sì).</summary>
    public bool MinTimeAppliesToMult { get; init; } = true;

    /// <summary>Ammessa una seconda stazione ("mult") su un'altra banda.</summary>
    public bool MultStationAllowed { get; init; }

    /// <summary>La stazione mult può collegare solo nuovi moltiplicatori.</summary>
    public bool MultStationOnlyNewMults { get; init; }

    /// <summary>Numero di trasmettitore (Qso.Radio) che identifica la stazione mult.</summary>
    public int MultTx { get; init; } = 2;

    /// <summary>Cambi di banda massimi per trasmettitore in un'ora d'orologio (hh:00-hh:59). 0 = nessun limite.</summary>
    public int MaxBandChangesPerClockHour { get; init; }

    /// <summary>Riferimento al regolamento e ipotesi fatte nell'interpretarlo.</summary>
    public string Source { get; init; } = "";

    /// <summary>Gruppo di trasmettitore (la "chiave" su cui si contano i cambi di banda) per un numero di Radio del log.</summary>
    public int TxGroupOf(int radio) => Category switch
    {
        InterlockCategory.MultiSingle => MultStationAllowed && radio == MultTx ? MultTx : 1,
        _ => radio <= 0 ? 1 : radio,
    };

    /// <summary>Ruolo del trasmettitore indicato.</summary>
    public TxRole RoleOf(int radio) => Category == InterlockCategory.MultiSingle && MultStationAllowed && radio == MultTx ? TxRole.Mult : TxRole.Run;

    public override string ToString() => Name;
}

/// <summary>
/// Preset delle regole per le categorie multi-operatore dei contest principali.
/// Le interpretazioni sono riportate nel campo <see cref="InterlockRules.Source"/> di ognuno; i regolamenti cambiano
/// di anno in anno: verificare sempre la versione corrente prima del contest.
/// </summary>
public static class InterlockPresets
{
    static readonly TimeSpan Ten = TimeSpan.FromMinutes(10);

    /// <summary>
    /// CQ WW DX (CW/SSB/RTTY) Multi-Single: un solo segnale per banda; una sola altra banda (stazione mult) può essere usata
    /// solo per collegare nuovi moltiplicatori; regola dei 10 minuti sia per la run sia per la mult, contati dal primo QSO sulla banda.
    /// Fonte: cqww.com/rules.htm, categoria MULTI-SINGLE.
    /// </summary>
    public static InterlockRules CqWwMultiSingle { get; } = new()
    {
        Name = "CQ WW Multi-Single", Category = InterlockCategory.MultiSingle, MaxSignals = 2, MaxTransmitters = 2,
        MinTimeOnBand = Ten, MultStationAllowed = true, MultStationOnlyNewMults = true,
        Source = "cqww.com/rules: MULTI-SINGLE — un segnale per banda, la stazione mult su un'altra banda solo per nuovi moltiplicatori, " +
                 "regola dei 10 minuti per run e mult (dal primo QSO sulla banda). Run = TX0/Radio 1, mult = TX1/Radio 2.",
    };

    /// <summary>
    /// CQ WPX (CW/SSB/RTTY) Multi-Single (MULTI-ONE): "un trasmettitore e una banda nello stesso periodo (10 minuti);
    /// eccezione: una e una sola altra banda se la stazione collegata è un nuovo moltiplicatore (prefisso)".
    /// Fonte: cqwpx.com/rules.htm, categoria MULTI-SINGLE.
    /// </summary>
    public static InterlockRules CqWpxMultiSingle { get; } = CqWwMultiSingle with
    {
        Name = "CQ WPX Multi-Single",
        Source = "cqwpx.com/rules: MULTI-SINGLE — un trasmettitore e una banda per periodo di 10 minuti, eccezione: un'altra banda " +
                 "solo per nuovi prefissi (stazione mult). Regola dei 10 minuti per entrambe.",
    };

    /// <summary>
    /// ARRL International DX Contest, Multioperator Single Transmitter: un segnale alla volta, regola dei 10 minuti;
    /// una stazione mult ammessa su un'altra banda solo per nuovi moltiplicatori, anch'essa soggetta ai 10 minuti.
    /// Fonte: regolamento ARRL DX (sezione Multioperator, Single Transmitter). Da verificare ogni anno.
    /// </summary>
    public static InterlockRules ArrlDxMultiSingle { get; } = CqWwMultiSingle with
    {
        Name = "ARRL DX Multi-Single",
        Source = "ARRL DX rules, Multioperator Single Transmitter: regola dei 10 minuti; una stazione 'multiplier' su banda diversa " +
                 "per soli nuovi moltiplicatori, soggetta anch'essa ai 10 minuti. (Interpretazione da verificare sul regolamento corrente.)",
    };

    /// <summary>
    /// IARU HF Championship, Multi-Operator Single Transmitter: un solo segnale; la stazione deve restare su una banda
    /// almeno 10 minuti; nessuna stazione mult.
    /// </summary>
    public static InterlockRules IaruHfMultiSingle { get; } = new()
    {
        Name = "IARU HF Multi-Single", Category = InterlockCategory.MultiSingle, MaxSignals = 1, MaxTransmitters = 1,
        MinTimeOnBand = Ten,
        Source = "IARU HF Championship (ARRL), Multi-Operator Single Transmitter: un segnale alla volta, minimo 10 minuti su una banda; " +
                 "nessuna stazione mult.",
    };

    /// <summary>WAE DX Contest (DARC), Multi-Operator Single Transmitter: un solo segnale, regola dei 10 minuti. Non verificato.</summary>
    public static InterlockRules WaeMultiSingle { get; } = IaruHfMultiSingle with
    {
        Name = "WAE Multi-Single",
        Source = "WAE (DARC), Multi-Operator Single Transmitter: un segnale alla volta, 10 minuti per banda; nessuna stazione mult. " +
                 "NON verificato sul regolamento corrente (anche i QTC contano come trasmissione).",
    };

    /// <summary>All Asian DX Contest (JARL), Multi-Operator Single Transmitter: un segnale, regola dei 10 minuti. Non verificato.</summary>
    public static InterlockRules AadxMultiSingle { get; } = IaruHfMultiSingle with
    {
        Name = "AADX Multi-Single",
        Source = "All Asian DX (JARL), Multi-Operator Single Transmitter: un segnale alla volta, regola dei 10 minuti. " +
                 "NON verificato sul regolamento corrente.",
    };

    /// <summary>World Wide Digi DX (FT4/FT8) MULTI-ONE: un segnale alla volta, al massimo 8 cambi di banda per ora d'orologio.</summary>
    public static InterlockRules WwDigiMultiOne { get; } = new()
    {
        Name = "WW Digi MULTI-ONE", Category = InterlockCategory.MultiSingle, MaxSignals = 1, MaxTransmitters = 1,
        MaxBandChangesPerClockHour = 8,
        Source = "ww-digi.com/rules: MULTI-ONE — un segnale alla volta, max 8 cambi di banda per ora d'orologio (00-59). " +
                 "Numero di cambi indicato dall'utente, da verificare sul regolamento corrente.",
    };

    /// <summary>CQ WW Multi-Two: max due segnali su due bande diverse, 8 cambi di banda per ora d'orologio per trasmettitore.</summary>
    public static InterlockRules CqWwMultiTwo { get; } = new()
    {
        Name = "CQ WW Multi-Two", Category = InterlockCategory.MultiTwo, MaxSignals = 2, MaxTransmitters = 2,
        MaxBandChangesPerClockHour = 8,
        Source = "cqww.com/rules: MULTI-TWO — max due segnali su bande diverse; ogni trasmettitore max 8 cambi di banda per ora " +
                 "d'orologio (00-59); il log indica il trasmettitore di ogni QSO (Qso.Radio 1/2).",
    };

    /// <summary>CQ WPX Multi-Two: come CQ WW (8 cambi di banda per ora d'orologio per trasmettitore).</summary>
    public static InterlockRules CqWpxMultiTwo { get; } = CqWwMultiTwo with
    {
        Name = "CQ WPX Multi-Two",
        Source = "cqwpx.com/rules: MULTI-TWO — max due segnali su bande diverse, 8 cambi di banda per ora d'orologio per trasmettitore.",
    };

    /// <summary>Multi-Two generico: due trasmettitori, 8 cambi di banda per ora d'orologio ciascuno.</summary>
    public static InterlockRules GenericMultiTwo { get; } = CqWwMultiTwo with
    {
        Name = "Multi-Two (8 cambi/ora per TX)",
        Source = "Multi-Two generico sul modello CQ WW/WPX.",
    };

    /// <summary>Multi-singolo generico con N cambi di banda per ora d'orologio (es. contest con regola MULTI-ONE propria).</summary>
    public static InterlockRules MultiOneWithBandChanges(int changesPerHour) => WwDigiMultiOne with
    {
        Name = $"Multi-One ({changesPerHour} cambi/ora)", MaxBandChangesPerClockHour = changesPerHour,
        Source = "Multi-singolo generico: un segnale alla volta, cambi di banda limitati per ora d'orologio.",
    };

    /// <summary>Multi-singolo generico con la sola regola dei 10 minuti, senza stazione mult.</summary>
    public static InterlockRules GenericMultiSingle { get; } = IaruHfMultiSingle with
    {
        Name = "Multi-Single (10 minuti)", Source = "Multi-singolo generico: un segnale alla volta, regola dei 10 minuti.",
    };

    /// <summary>Nessun interlock fra trasmettitori, salvo "un segnale per banda" (multi-multi, distribuito).</summary>
    public static InterlockRules Unlimited { get; } = new()
    {
        Name = "Senza limiti (multi-multi)", Category = InterlockCategory.Unlimited,
        Source = "Multi-multi: un solo segnale per banda, nessun altro limite.",
    };

    /// <summary>Tutti i preset, nell'ordine in cui mostrarli.</summary>
    public static IReadOnlyList<InterlockRules> All { get; } = new[]
    {
        CqWwMultiSingle, CqWpxMultiSingle, ArrlDxMultiSingle, IaruHfMultiSingle, WaeMultiSingle, AadxMultiSingle,
        WwDigiMultiOne, GenericMultiSingle, CqWwMultiTwo, CqWpxMultiTwo, GenericMultiTwo, Unlimited,
    };

    /// <summary>Cerca un preset per nome (senza distinzione maiuscole/minuscole).</summary>
    public static InterlockRules? ByName(string name) =>
        All.FirstOrDefault(r => string.Equals(r.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));
}
