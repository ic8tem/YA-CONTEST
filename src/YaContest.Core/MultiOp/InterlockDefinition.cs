// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;

namespace YaContest.Core.MultiOp;

/// <summary>
/// Regole di trasmissione ricavate dalla categoria scritta nella definizione del contest (data/contests/*.json):
/// trasmettitori, regola dei 10 minuti e cambi di banda per ora vengono dai campi; quello che per ora la definizione
/// dice solo nelle note (stazione mult, un segnale per banda e modo, tempi diversi dai 10 minuti) sta in <see cref="Table"/>.
/// </summary>
public static class InterlockDefinition
{
    [Flags]
    enum Note
    {
        None = 0,
        /// <summary>Seconda stazione su un'altra banda, solo per nuovi moltiplicatori, con gli stessi tempi della run.</summary>
        Mult = 1,
        /// <summary>I tempi valgono solo per la stazione run.</summary>
        MultFree = 2,
        /// <summary>La nota non limita la stazione mult ai soli nuovi moltiplicatori.</summary>
        MultAny = 4,
        /// <summary>Più stazioni mult insieme («altri trasmettitori in parallelo»).</summary>
        MultMany = 8,
        /// <summary>Un solo segnale alla volta (anche con la stazione mult, o dove la definizione non dice i trasmettitori).</summary>
        OneSignal = 16,
        /// <summary>Un segnale per banda e modo invece che per banda.</summary>
        PerMode = 32,
        /// <summary>Il cambio di modo conta come quello di banda.</summary>
        ModeChange = 64,
        /// <summary>Nessun limite di segnali per banda.</summary>
        SameBand = 128,
        Min5 = 256,
        Min10 = 512,
    }

    // Fonte: il campo «notes» della categoria indicata. Contest separati da spazi, categorie da virgole («*» in fondo = iniziano così).
    static readonly (string Contests, string Categories, Note Note)[] Table =
    {
        ("CQWWCW CQWWSSB CQWWRTTY CQMMDX", "MS-HP,MS-LP", Note.Mult),
        ("AADXCW AADXSSB", "MSHP,MSLP", Note.Mult),
        ("ARIDX GACWWWSA HOLYLAND OKOMDXCW OKOMDXSSB PACC RDXC YODXHF", "MOST", Note.Mult),
        ("RACCANADADAY RACWINTER", "MOSTHP,MOSTLP", Note.Mult),
        ("SACCW SACSSB", "MULTI-ONE", Note.Mult),
        ("JIDXCW JIDXSSB", "M1", Note.Mult),
        ("9ADX", "A10,B10", Note.Mult),
        ("IOTA", "ISLAND-M1", Note.Mult),
        ("TRIATHLON", "SOAB*", Note.Mult),
        ("HADX", "MS-MIX", Note.Mult | Note.MultFree),
        ("UBADXCW UBADXSSB", "ON-D,D", Note.Mult | Note.MultFree),
        ("YOTA", "MOST-YOTA", Note.Mult | Note.MultFree | Note.MultAny),
        ("WAECW WAESSB WAERTTY WAG", "MULTI-OP", Note.Mult | Note.MultFree | Note.MultMany),
        ("RDAC", "B-World", Note.Mult),
        ("EUDX", "MOST", Note.Mult | Note.OneSignal),
        ("LZDX", "MOST", Note.Mult | Note.OneSignal | Note.ModeChange),
        ("PACCDIGI", "MOST", Note.Mult | Note.MultFree | Note.MultAny | Note.OneSignal),
        ("NZARTMEM", "MO-*", Note.OneSignal),
        ("LZ6M", "MO,MO-LZ", Note.OneSignal),
        ("VOLTARTTY", "MULTI-OP", Note.OneSignal),
        ("EUHFC", "1,2,8", Note.ModeChange),
        ("BARTGHF BARTGSPRINT", "MS", Note.Min5),
        ("OKDXRTTY", "C", Note.Min5),
        ("OPENUKRRTTY", "MO", Note.Min5),
        ("IARUHF", "HQ", Note.PerMode),
        ("QP_FL", "MM-*", Note.PerMode),
        ("QP_ID", "MM", Note.PerMode),
        ("QP_KS", "KS-CLUB", Note.PerMode),
        ("QP_NM", "MO", Note.PerMode),
        ("QP_OK", "OK-FIXED-MULTI-MULTI", Note.PerMode),
        ("QP_PA", "MO-*", Note.PerMode),
        ("QP_GA", "M2", Note.PerMode),
        ("WASALMONRUN", "WA-CLUB-MO2T,EXP-MO2T", Note.PerMode),
        ("QP_IN", "MM", Note.SameBand),
    };

    /// <summary>Le righe della tabella, una per contest: le prove controllano che contest e categorie esistano ancora.</summary>
    public static IEnumerable<(string Contest, string Category)> NoteKeys =>
        Table.SelectMany(r => r.Contests.Split(' ').SelectMany(c => r.Categories.Split(',').Select(k => (c, k))));

    static bool Is(string pattern, string id) => pattern.EndsWith('*')
        ? id.StartsWith(pattern[..^1], StringComparison.OrdinalIgnoreCase) : pattern.Equals(id, StringComparison.OrdinalIgnoreCase);

    static Note NoteOf(string contestId, string? categoryId)
    {
        if (categoryId == null) return Note.None;
        foreach (var r in Table)
            if (r.Contests.Split(' ').Contains(contestId, StringComparer.OrdinalIgnoreCase) && r.Categories.Split(',').Any(k => Is(k, categoryId))) return r.Note;
        return Note.None;
    }

    /// <summary>La categoria ammette una stazione mult accanto alla run (ognuna coi suoi tempi)? E i tempi valgono solo per la run?</summary>
    public static (bool Allowed, bool FreeOfTimes) MultStation(string contestId, string? categoryId)
    {
        var n = NoteOf(contestId, categoryId);
        return (n.HasFlag(Note.Mult), n.HasFlag(Note.MultFree));
    }

    /// <summary>
    /// Regole per il contest e la categoria scelta (parole Cabrillo, es. «MULTI-OP ASSISTED ALL HIGH CW ONE», con in testa
    /// l'eventuale sezione EDI). Un singolo operatore ha un segnale alla volta e solo i tempi della sua categoria.
    /// </summary>
    /// <param name="matched">La categoria della definizione, se è già stata trovata; senza, si cerca quella che somiglia di più.</param>
    public static InterlockRules For(ContestDefinition def, string category, CategoryRule? matched = null)
    {
        if (def.IsStationLog || def.Id is "DXPEDITION" or Activation.ContestId)   // non sono contest: nessuna regola sui trasmettitori
            return InterlockPresets.Unlimited with { Name = $"{def.Name}: un segnale per banda", Source = "Fuori dai contest: un segnale per banda." };
        var words = (category ?? "").ToUpperInvariant().Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        bool multi = words.Any(w => w.StartsWith("MULTI", StringComparison.Ordinal));
        string tx = words.Overlaps(new[] { "TWO", "MULTI-TWO" }) ? "TWO"
            : words.Overlaps(new[] { "UNLIMITED", "LIMITED", "DISTRIBUTED", "MULTI-MULTI", "MULTI-UNLIMITED", "MULTI-DISTRIBUTED" }) ? "UNLIMITED" : "ONE";
        var cat = matched ?? Match(def, category ?? "", words, multi, tx);
        var n = NoteOf(def.Id, cat?.Id);
        int changes = cat?.MaxBandChangesPerHour ?? 0;
        var min = TimeSpan.FromMinutes(cat?.TenMinuteRule == true || n.HasFlag(Note.Min10) ? 10 : n.HasFlag(Note.Min5) ? 5 : 0);
        // trasmettitori: quelli della categoria; se non li dice, uno con le regole di tempo del multi-single, altrimenti un segnale per banda
        bool hq = cat is { Operator: null };
        var kind = !multi && !hq ? "ONE"
            : cat == null ? tx
            : cat.Transmitter != null ? Tx(cat.Transmitter)
            : min > TimeSpan.Zero || changes > 0 || (n & (Note.OneSignal | Note.Mult)) != 0 ? "ONE" : "UNLIMITED";
        bool mult = kind == "ONE" && n.HasFlag(Note.Mult);
        var r = new InterlockRules
        {
            Category = kind switch { "ONE" => InterlockCategory.MultiSingle, "TWO" => InterlockCategory.MultiTwo, _ => InterlockCategory.Unlimited },
            MaxSignals = kind switch { "ONE" => !mult || n.HasFlag(Note.OneSignal) ? 1 : n.HasFlag(Note.MultMany) ? 0 : 2, "TWO" => 2, _ => 0 },
            MaxTransmitters = kind switch { "ONE" => mult ? 2 : 1, "TWO" => 2, _ => 0 },
            OneSignalPerBand = !n.HasFlag(Note.SameBand), SignalPerMode = n.HasFlag(Note.PerMode),
            ModeIsChange = cat?.TenMinuteIncludesMode == true || n.HasFlag(Note.ModeChange),
            MinTimeOnBand = min, MaxBandChangesPerClockHour = changes,
            MultStationAllowed = mult, MultStationOnlyNewMults = mult && !n.HasFlag(Note.MultAny), SeveralMultStations = mult && n.HasFlag(Note.MultMany),
            MinTimeAppliesToMult = !n.HasFlag(Note.MultFree), SingleOperator = !multi && !hq,
            Source = cat == null ? "La definizione del contest non ha questa categoria: valgono solo i trasmettitori scelti." : $"{def.Id}, categoria {cat.Id}: {cat.Notes}",
        };
        var label = cat?.Label is { Length: > 0 } l ? l : multi ? "Multi-operatore" : "Singolo operatore";
        return r with { Name = $"{label}: {r.Describe()}" };
    }

    static string Tx(string transmitter) => transmitter.ToUpperInvariant() switch { "ONE" => "ONE", "TWO" => "TWO", _ => "UNLIMITED" };

    static CategoryRule? Match(ContestDefinition def, string category, HashSet<string> words, bool multi, string tx)
    {
        if (def.Rules?.Categories is not { Count: > 0 } cats) return null;
        if (words.Contains("HQ") && cats.FirstOrDefault(c => c.Operator == null && c.Id.Equals("HQ", StringComparison.OrdinalIgnoreCase)) is { } hq) return hq;
        var same = cats.Where(c => c.Operator != null && c.Operator.Split('|').Contains(multi ? "MULTI-OP" : "SINGLE-OP", StringComparer.OrdinalIgnoreCase)).ToList();
        // prima le categorie coi trasmettitori scelti; se il contest non ne ha, quelle che ha
        var fit = multi ? same.Where(c => c.Transmitter == null || Tx(c.Transmitter) == tx).ToList() : same;
        if (fit.Count == 0) fit = same;
        if (fit.Count == 0) return null;
        return RulesChecker.MatchCategory(new ContestDefinition { Rules = new ContestRules { Categories = fit } }, category) ?? fit[0];
    }
}
