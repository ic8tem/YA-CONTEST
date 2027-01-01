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

    /// <summary>Un segnale per banda e modo invece che per banda (stazioni HQ dello IARU HF, alcuni QSO party).</summary>
    public bool SignalPerMode { get; init; }

    /// <summary>Anche il cambio di modo segue i tempi del cambio di banda (IARU HF: «band and mode»).</summary>
    public bool ModeIsChange { get; init; }

    /// <summary>Trasmettitori distinti ammessi nel log (M2 = 2; 0 = nessun controllo).</summary>
    public int MaxTransmitters { get; init; }

    /// <summary>Tempo minimo su una banda, contato dal primo QSO fatto sulla banda (la "regola dei 10 minuti"). Zero = nessuna regola.</summary>
    public TimeSpan MinTimeOnBand { get; init; }

    /// <summary>Se la regola del tempo minimo vale anche per la stazione mult (CQ WW, All Asian: sì; WAE: no).</summary>
    public bool MinTimeAppliesToMult { get; init; } = true;

    /// <summary>Ammessa una seconda stazione ("mult") su un'altra banda.</summary>
    public bool MultStationAllowed { get; init; }

    /// <summary>La stazione mult può collegare solo nuovi moltiplicatori.</summary>
    public bool MultStationOnlyNewMults { get; init; }

    /// <summary>Più stazioni mult insieme, su bande diverse (WAE: «altri trasmettitori in parallelo»).</summary>
    public bool SeveralMultStations { get; init; }

    /// <summary>Numero di trasmettitore (Qso.Radio) che identifica la stazione mult.</summary>
    public int MultTx { get; init; } = 2;

    /// <summary>Cambi di banda massimi per trasmettitore in un'ora d'orologio (hh:00-hh:59). 0 = nessun limite.</summary>
    public int MaxBandChangesPerClockHour { get; init; }

    /// <summary>Categoria a un operatore: più PC o più radio, ma una persona sola.</summary>
    public bool SingleOperator { get; init; }

    /// <summary>Riferimento al regolamento e ipotesi fatte nell'interpretarlo.</summary>
    public string Source { get; init; } = "";

    /// <summary>Due segnali nello stesso log (run e mult, o TX1 e TX2): per ogni QSO va detto chi l'ha fatto, e il Cabrillo ha la colonna del trasmettitore.</summary>
    public bool LogsTransmitter => Category == InterlockCategory.MultiTwo || MultStationAllowed;

    /// <summary>Gruppo di trasmettitore (la "chiave" su cui si contano i cambi di banda) per un numero di Radio del log.</summary>
    public int TxGroupOf(int radio) => Category switch
    {
        InterlockCategory.MultiSingle => MultStationAllowed && radio == MultTx ? MultTx : 1,
        _ => radio <= 0 ? 1 : radio,
    };

    /// <summary>Ruolo del trasmettitore indicato.</summary>
    public TxRole RoleOf(int radio) => Category == InterlockCategory.MultiSingle && MultStationAllowed && radio == MultTx ? TxRole.Mult : TxRole.Run;

    /// <summary>Le regole in una riga, per l'operatore.</summary>
    public string Describe()
    {
        var what = ModeIsChange ? "banda e modo" : "banda";
        var s = Category switch
        {
            InterlockCategory.MultiTwo => SignalPerMode ? "due segnali su bande o modi diversi" : "due segnali su bande diverse",
            InterlockCategory.Unlimited => !OneSignalPerBand ? "nessun limite di segnali" : SignalPerMode ? "un segnale per banda e modo" : "un segnale per banda",
            _ when !MultStationAllowed => "un segnale alla volta",
            _ => "run più " + (SeveralMultStations ? "stazioni mult su altre bande" : "stazione mult su un'altra banda") + (MultStationOnlyNewMults ? ", solo nuovi moltiplicatori" : "") +
                 (MaxSignals == 1 ? ", un segnale alla volta" : ""),
        };
        if (MinTimeOnBand > TimeSpan.Zero)
            s += $", {MinTimeOnBand.TotalMinutes:0} minuti per {what}" + (MultStationAllowed && !MinTimeAppliesToMult ? " (solo la run)" : "");
        if (MaxBandChangesPerClockHour > 0)
            s += $", al massimo {MaxBandChangesPerClockHour} cambi di {what} per ora" + (Category == InterlockCategory.MultiTwo || MultStationAllowed ? " per trasmettitore" : "");
        return s;
    }

    public override string ToString() => Name;
}

/// <summary>
/// Preset delle regole per le categorie multi-operatore dei contest principali, da scegliere a mano; di serie le regole
/// vengono dalla definizione del contest (<see cref="InterlockDefinition.For"/>). Le interpretazioni sono riportate nel campo <see cref="InterlockRules.Source"/> di ognuno; i regolamenti cambiano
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

    /// <summary>CQ WW RTTY Multi-Single: run e mult come in CW/SSB, ma con 8 cambi di banda per ora ciascuna invece dei 10 minuti.</summary>
    public static InterlockRules CqWwRttyMultiSingle { get; } = CqWwMultiSingle with
    {
        Name = "CQ WW RTTY Multi-Single", MinTimeOnBand = TimeSpan.Zero, MaxBandChangesPerClockHour = 8,
        Source = "Definizione CQWWRTTY, MS: un segnale run e uno mult su un'altra banda solo per nuovi moltiplicatori; ciascuno al massimo 8 cambi per ora d'orologio.",
    };

    /// <summary>CQ WPX (CW/SSB/RTTY) Multi-Single: un solo segnale alla volta, al massimo 10 cambi di banda per ora d'orologio; nessuna stazione mult.</summary>
    public static InterlockRules CqWpxMultiSingle { get; } = new()
    {
        Name = "CQ WPX Multi-Single", Category = InterlockCategory.MultiSingle, MaxSignals = 1, MaxTransmitters = 1, MaxBandChangesPerClockHour = 10,
        Source = "Definizioni CQWPXCW/SSB/RTTY, MS: un solo segnale alla volta; al massimo 10 cambi di banda per ora d'orologio.",
    };

    /// <summary>ARRL DX e ARRL RTTY Roundup, Multioperator Single Transmitter: un segnale alla volta, 10 cambi di banda per ora d'orologio.</summary>
    public static InterlockRules ArrlDxMultiSingle { get; } = CqWpxMultiSingle with
    {
        Name = "ARRL DX Multi-Single",
        Source = "Definizioni ARRLDXCW/SSB e ARRLRTTY, MS: un solo segnale alla volta, massimo 10 cambi di banda per ora d'orologio (altrimenti si passa a MM).",
    };

    /// <summary>
    /// IARU HF Championship, Multi-Operator Single Transmitter: un solo segnale; la stazione deve restare su una banda
    /// e un modo almeno 10 minuti; nessuna stazione mult.
    /// </summary>
    public static InterlockRules IaruHfMultiSingle { get; } = new()
    {
        Name = "IARU HF Multi-Single", Category = InterlockCategory.MultiSingle, MaxSignals = 1, MaxTransmitters = 1,
        MinTimeOnBand = Ten, ModeIsChange = true,
        Source = "IARU HF Championship (ARRL), Multi-Operator Single Transmitter: un segnale alla volta, minimo 10 minuti su una banda e un modo; " +
                 "nessuna stazione mult.",
    };

    /// <summary>IARU HF Championship, stazioni HQ: un segnale per banda e modo.</summary>
    public static InterlockRules IaruHfHq { get; } = new()
    {
        Name = "IARU HF HQ", Category = InterlockCategory.Unlimited, SignalPerMode = true,
        Source = "Definizione IARUHF, HQ: un segnale per banda e modo.",
    };

    /// <summary>WAE DX Contest (DARC), multi-operatore: 10 minuti per la stazione run; altri trasmettitori in parallelo solo per moltiplicatori su altre bande.</summary>
    public static InterlockRules WaeMultiSingle { get; } = CqWwMultiSingle with
    {
        Name = "WAE Multi-Single", MaxSignals = 0, MinTimeAppliesToMult = false, SeveralMultStations = true,
        Source = "Definizioni WAECW/SSB/RTTY, MULTI-OP: cambio di banda ogni 10 minuti per la stazione principale (QTC e CQ compresi); " +
                 "altri trasmettitori in parallelo solo per lavorare moltiplicatori su altre bande.",
    };

    /// <summary>All Asian DX Contest (JARL), Multi-Operator Single Transmitter: come il CQ WW.</summary>
    public static InterlockRules AadxMultiSingle { get; } = CqWwMultiSingle with
    {
        Name = "AADX Multi-Single",
        Source = "Definizioni AADXCW/SSB, MS: un trasmettitore run e uno per i moltiplicatori su un'altra banda, ciascuno con la regola dei 10 minuti come nel CQ WW.",
    };

    /// <summary>World Wide Digi DX (FT4/FT8) MULTI-ONE: un segnale alla volta, al massimo 8 cambi di banda per ora d'orologio.</summary>
    public static InterlockRules WwDigiMultiOne { get; } = new()
    {
        Name = "WW Digi MULTI-ONE", Category = InterlockCategory.MultiSingle, MaxSignals = 1, MaxTransmitters = 1,
        MaxBandChangesPerClockHour = 8,
        Source = "ww-digi.com/rules: MULTI-ONE — un segnale alla volta, max 8 cambi di banda per ora d'orologio (00-59). " +
                 "Come nella definizione WWDIGI.",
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

    /// <summary>ARRL DX e ARRL RTTY Roundup Multi-Two: 6 cambi di banda per ora d'orologio per trasmettitore.</summary>
    public static InterlockRules ArrlMultiTwo { get; } = CqWwMultiTwo with
    {
        Name = "ARRL DX Multi-Two", MaxBandChangesPerClockHour = 6,
        Source = "Definizioni ARRLDXCW/SSB e ARRLRTTY, M2: due segnali su bande diverse, 6 cambi di banda per ora d'orologio per trasmettitore (altrimenti si passa a MM).",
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
        Name = "Multi-Single (10 minuti)", ModeIsChange = false, Source = "Multi-singolo generico: un segnale alla volta, regola dei 10 minuti.",
    };

    /// <summary>Un segnale alla volta, senza regole di tempo (singolo operatore con più PC, multi-single senza tempi).</summary>
    public static InterlockRules OneSignal { get; } = new()
    {
        Name = "Un segnale alla volta", Category = InterlockCategory.MultiSingle, MaxSignals = 1, MaxTransmitters = 1,
        Source = "Un segnale alla volta, nessuna regola sui cambi di banda.",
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
        CqWwMultiSingle, CqWwRttyMultiSingle, CqWpxMultiSingle, ArrlDxMultiSingle, IaruHfMultiSingle, IaruHfHq, WaeMultiSingle, AadxMultiSingle,
        WwDigiMultiOne, GenericMultiSingle, OneSignal, CqWwMultiTwo, CqWpxMultiTwo, ArrlMultiTwo, GenericMultiTwo, Unlimited,
    };

    /// <summary>Cerca un preset per nome (senza distinzione maiuscole/minuscole).</summary>
    public static InterlockRules? ByName(string name) =>
        All.FirstOrDefault(r => string.Equals(r.Name, name?.Trim(), StringComparison.OrdinalIgnoreCase));
}
