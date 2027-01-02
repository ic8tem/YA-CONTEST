// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>Una riga del log condiviso vista dall'interlock: ora, banda, trasmettitore (Qso.Radio), se è un nuovo moltiplicatore.</summary>
public readonly record struct TxLogEntry(DateTime TimeUtc, string Band, int Tx, bool IsNewMult, string Call = "", Mode? Mode = null)
{
    /// <summary>Dal QSO: Tx = Qso.Radio, nuovo molt = il motore punteggi ha segnato almeno un moltiplicatore nuovo.</summary>
    public static TxLogEntry FromQso(Qso q) => new(q.TimeUtc, q.Band, q.Radio, q.NewMults.Count > 0, q.Call, q.Mode);

    public static IReadOnlyList<TxLogEntry> FromLog(IEnumerable<Qso> log) => log.Select(FromQso).ToList();
}

/// <summary>Richiesta di trasmettere: chi (nome stazione), su che banda, con quale trasmettitore, se il corrispondente è un nuovo molt (null = non noto), in che modo, e se è un CQ o un messaggio di QSO (null = non noto: TUNE, versioni vecchie).</summary>
public sealed record TxRequest(string Station, string Band, int Tx = 1, bool? IsNewMult = null, Mode? Mode = null, bool? Cq = null);

/// <summary>Una stazione che in questo momento ha il permesso di trasmettere.</summary>
public sealed record TxLease(string Station, string Band, int Tx, TxRole Role, DateTime GrantedUtc, DateTime ExpiresUtc, Mode? Mode = null, bool? Cq = null);

/// <summary>Esito di una richiesta: permesso o no, con il motivo; <see cref="RetryAtUtc"/> = quando la richiesta potrà essere accolta, se si sa.</summary>
public sealed record TxDecision(bool Allowed, string Reason = "", DateTime? RetryAtUtc = null)
{
    /// <summary>Avviso non bloccante (es. stazione mult senza sapere se il corrispondente è un nuovo moltiplicatore).</summary>
    public string Warning { get; init; } = "";
    /// <summary>Che cosa la ferma; con <see cref="TxBlock.Signal"/> anche chi trasmette e su che banda.</summary>
    public TxBlock Block { get; init; }
    public string By { get; init; } = "";
    /// <summary>Il messaggio di QSO non è perso, aspetta che l'altra radio finisca: il suo CQ, che si ferma, o con un operatore solo anche un messaggio.</summary>
    public bool Wait { get; init; }
    public string ByBand { get; init; } = "";
    /// <summary>Quello in aria è un CQ: a un messaggio di QSO lascia il posto.</summary>
    public bool ByCq { get; init; }

    internal static TxDecision Busy(string reason, TxLease by) => new(false, reason) { Block = TxBlock.Signal, By = by.Station, ByBand = by.Band, ByCq = by.Cq == true };
    internal static TxDecision Rule(TxBlock block, string reason, DateTime? retryAt = null) => new(false, reason, retryAt) { Block = block };
    public static TxDecision Ok(string warning = "") => new(true) { Warning = warning };
    public static TxDecision Deny(string reason, DateTime? retryAt = null) => new(false, reason, retryAt) { Block = TxBlock.Other };
}

/// <summary>Tipo di violazione trovata a posteriori sul log.</summary>
public enum ViolationKind { TenMinuteRule, BandChangesPerHour, MultNotNewMultiplier, MultOnRunBand, TooManyTransmitters }

/// <summary>Una violazione delle regole multi-operatore trovata nel log.</summary>
public sealed record InterlockViolation(DateTime TimeUtc, int Tx, string Band, string Call, ViolationKind Kind, string Message);

/// <summary>Stato di banda di un trasmettitore ricavato dal log.</summary>
public sealed record TxBandState(int Tx, string Band, DateTime BandSinceUtc, int ChangesThisHour, DateTime LastQsoUtc, Mode? Mode = null);

/// <summary>
/// Motore delle regole di interlock: funzioni pure (nessun socket, nessun orologio interno) che dicono se una stazione
/// può trasmettere ora su una banda, e che trovano le violazioni in un log già fatto.
/// </summary>
public static class InterlockEngine
{
    static string Hm(DateTime t) => t.ToString("HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Stato attuale (banda, da quando, cambi nell'ora d'orologio di <paramref name="nowUtc"/>) del gruppo di trasmettitore indicato.</summary>
    public static TxBandState? BandState(InterlockRules rules, IEnumerable<TxLogEntry> log, int txGroup, DateTime nowUtc)
    {
        string band = ""; DateTime since = default, last = default;
        var hour = ClockHour(nowUtc);
        int changes = 0;
        Mode? mode = null;
        foreach (var e in log.Where(e => rules.TxGroupOf(e.Tx) == txGroup && e.TimeUtc <= nowUtc && e.Band.Length > 0).OrderBy(e => e.TimeUtc))
        {
            if (band.Length == 0) { band = e.Band; mode = e.Mode; since = e.TimeUtc; }
            else if (!SamePlace(rules, e.Band, e.Mode, band, mode))
            {
                if (ClockHour(e.TimeUtc) == hour) changes++;
                band = e.Band; mode = e.Mode; since = e.TimeUtc;
            }
            last = e.TimeUtc;
        }
        return band.Length == 0 ? null : new TxBandState(txGroup, band, since, changes, last, mode);
    }

    static DateTime ClockHour(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, 0, 0, t.Kind);
    static bool SameBand(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>CW, fonia o digitale: è così che i regolamenti contano i modi. Modo non noto = uguale.</summary>
    internal static bool SameMode(Mode? a, Mode? b) => a == null || b == null || Group(a.Value) == Group(b.Value);
    static string Group(Mode m) => m switch { Mode.CW => "CW", Mode.SSB or Mode.FM or Mode.AM => "fonia", _ => "digitale" };

    /// <summary>Stessa banda (e stesso modo, dove il cambio di modo conta come quello di banda): nessun cambio.</summary>
    static bool SamePlace(InterlockRules r, string band, Mode? mode, string band2, Mode? mode2) =>
        SameBand(band, band2) && (!r.ModeIsChange || SameMode(mode, mode2));

    static string Place(InterlockRules r, string band, Mode? mode) => r.ModeIsChange && mode is { } m ? $"{band} {Group(m)}" : band;

    /// <summary>
    /// Può la stazione trasmettere ora sulla banda richiesta?
    /// </summary>
    /// <param name="others">Le altre stazioni che in questo momento trasmettono (o hanno il permesso di farlo); quella che chiede va esclusa.</param>
    public static TxDecision CanTransmit(InterlockRules rules, TxRequest req, IReadOnlyCollection<TxLogEntry> log,
        IEnumerable<TxLease> others, DateTime nowUtc)
    {
        var band = req.Band?.Trim() ?? "";
        if (band.Length == 0) return TxDecision.Deny("Banda non indicata");
        var busy = others.Where(o => !string.Equals(o.Station, req.Station, StringComparison.OrdinalIgnoreCase)).ToList();

        // un segnale per banda (o per banda e modo)
        if (rules.OneSignalPerBand && busy.FirstOrDefault(o => SameBand(o.Band, band) && (!rules.SignalPerMode || SameMode(o.Mode, req.Mode))) is { } sameBand)
            return TxDecision.Busy($"Interlock: {sameBand.Station} sta trasmettendo sui {band}" + (rules.SignalPerMode && req.Mode is { } rm ? $" in {Group(rm)}" : ""), sameBand);
        if (rules.Category == InterlockCategory.Unlimited) return TxDecision.Ok();

        if (rules.Category == InterlockCategory.MultiTwo && rules.MaxTransmitters > 0 && (req.Tx < 1 || req.Tx > rules.MaxTransmitters))
            return TxDecision.Deny($"M2: il trasmettitore TX{req.Tx} non è ammesso (solo TX1..TX{rules.MaxTransmitters})");

        int group = rules.TxGroupOf(req.Tx);
        var role = rules.RoleOf(req.Tx);

        // lo stesso trasmettitore è già in uso da un'altra stazione (MS: tutte le stazioni run sono un solo trasmettitore)
        if (!(role == TxRole.Mult && rules.SeveralMultStations) && busy.FirstOrDefault(o => rules.TxGroupOf(o.Tx) == group) is { } sameTx)
            return TxDecision.Busy($"Interlock: {sameTx.Station} sta trasmettendo" + (rules.Category == InterlockCategory.MultiTwo ? $" (TX{group})" : ""), sameTx);
        if (rules.MaxSignals > 0 && busy.Count >= rules.MaxSignals)
            return TxDecision.Busy($"Interlock: già {busy.Count} segnali in aria ({string.Join(", ", busy.Select(b => b.Station))})", busy[0]);

        string warning = "";
        if (role == TxRole.Mult)
        {
            // la mult lavora su una banda diversa da quella della run
            var run = busy.FirstOrDefault(o => rules.RoleOf(o.Tx) == TxRole.Run);
            var runBand = run?.Band ?? BandState(rules, log, 1, nowUtc)?.Band ?? "";
            if (runBand.Length > 0 && SameBand(runBand, band))
                return TxDecision.Rule(TxBlock.RunBand, $"Stazione mult: i {band} sono la banda della run, usare un'altra banda");
            if (rules.MultStationOnlyNewMults)
            {
                if (req.IsNewMult == false) return TxDecision.Rule(TxBlock.OnlyNewMults, "Stazione mult: solo per nuovi moltiplicatori");
                if (req.IsNewMult == null) warning = "Stazione mult: collegare solo nuovi moltiplicatori";
            }
        }

        // regole di cambio banda
        var st = BandState(rules, log, group, nowUtc);
        if (st != null && !SamePlace(rules, st.Band, st.Mode, band, req.Mode))
        {
            string who = role == TxRole.Mult ? "la stazione mult" : rules.Category == InterlockCategory.MultiTwo ? $"TX{group}" : "la stazione run";
            string change = rules.ModeIsChange ? "cambio di banda o modo" : "cambio banda";
            bool minTime = rules.MinTimeOnBand > TimeSpan.Zero && (role == TxRole.Run || rules.MinTimeAppliesToMult);
            if (minTime && nowUtc < st.BandSinceUtc + rules.MinTimeOnBand)
            {
                var next = st.BandSinceUtc + rules.MinTimeOnBand;
                return TxDecision.Rule(TxBlock.MinTime, $"Regola dei {rules.MinTimeOnBand.TotalMinutes:0} minuti: {who} è sui {Place(rules, st.Band, st.Mode)} dalle {Hm(st.BandSinceUtc)}, " +
                                       $"prossimo {change} alle {Hm(next)}", next);
            }
            if (rules.MaxBandChangesPerClockHour > 0 && st.ChangesThisHour >= rules.MaxBandChangesPerClockHour)
            {
                var next = ClockHour(nowUtc).AddHours(1);
                return TxDecision.Rule(TxBlock.BandChanges, $"{(rules.Category == InterlockCategory.MultiTwo ? "M2: " : "")}{who} ha già fatto " +
                                       $"{st.ChangesThisHour} cambi di banda su {rules.MaxBandChangesPerClockHour} in quest'ora, prossimo cambio alle {Hm(next)}", next);
            }
        }
        return TxDecision.Ok(warning);
    }

    /// <summary>Verifica a posteriori di tutto il log: elenco delle violazioni, in ordine di tempo.</summary>
    public static IReadOnlyList<InterlockViolation> Audit(InterlockRules rules, IEnumerable<TxLogEntry> log)
    {
        var res = new List<InterlockViolation>();
        var sorted = log.Where(e => e.Band.Length > 0).OrderBy(e => e.TimeUtc).ToList();
        if (rules.Category == InterlockCategory.Unlimited) return res;

        var band = new Dictionary<int, (string Band, Mode? Mode, DateTime Since)>();
        var changes = new Dictionary<(int, DateTime), int>();
        foreach (var e in sorted)
        {
            if (rules.Category == InterlockCategory.MultiTwo && rules.MaxTransmitters > 0 && (e.Tx < 1 || e.Tx > rules.MaxTransmitters))
                res.Add(new(e.TimeUtc, e.Tx, e.Band, e.Call, ViolationKind.TooManyTransmitters, $"TX{e.Tx} non ammesso (max {rules.MaxTransmitters} trasmettitori)"));

            int g = rules.TxGroupOf(e.Tx);
            var role = rules.RoleOf(e.Tx);
            if (role == TxRole.Mult)
            {
                if (rules.MultStationOnlyNewMults && !e.IsNewMult)
                    res.Add(new(e.TimeUtc, e.Tx, e.Band, e.Call, ViolationKind.MultNotNewMultiplier, $"{Hm(e.TimeUtc)} {e.Call}: la stazione mult ha collegato un non-moltiplicatore"));
                if (band.TryGetValue(1, out var run) && SameBand(run.Band, e.Band))
                    res.Add(new(e.TimeUtc, e.Tx, e.Band, e.Call, ViolationKind.MultOnRunBand, $"{Hm(e.TimeUtc)} {e.Call}: la stazione mult è sulla banda della run ({e.Band})"));
            }

            if (!band.TryGetValue(g, out var cur)) { band[g] = (e.Band, e.Mode, e.TimeUtc); continue; }
            if (SamePlace(rules, cur.Band, cur.Mode, e.Band, e.Mode)) continue;

            // cambio di banda
            bool minTime = rules.MinTimeOnBand > TimeSpan.Zero && (role == TxRole.Run || rules.MinTimeAppliesToMult);
            if (minTime && e.TimeUtc < cur.Since + rules.MinTimeOnBand)
                res.Add(new(e.TimeUtc, e.Tx, e.Band, e.Call, ViolationKind.TenMinuteRule,
                    $"{Hm(e.TimeUtc)} {e.Call}: TX{g} passa dai {Place(rules, cur.Band, cur.Mode)} ai {Place(rules, e.Band, e.Mode)} dopo {(e.TimeUtc - cur.Since).TotalMinutes:0.#} minuti " +
                    $"(minimo {rules.MinTimeOnBand.TotalMinutes:0}, dal primo QSO delle {Hm(cur.Since)})"));
            if (rules.MaxBandChangesPerClockHour > 0)
            {
                var key = (g, ClockHour(e.TimeUtc));
                changes.TryGetValue(key, out var n);
                changes[key] = ++n;
                if (n > rules.MaxBandChangesPerClockHour)
                    res.Add(new(e.TimeUtc, e.Tx, e.Band, e.Call, ViolationKind.BandChangesPerHour,
                        $"{Hm(e.TimeUtc)} {e.Call}: TX{g} al {n}° cambio di banda nell'ora delle {e.TimeUtc:HH}:00 (max {rules.MaxBandChangesPerClockHour})"));
            }
            band[g] = (e.Band, e.Mode, e.TimeUtc);
        }
        return res;
    }

    /// <summary>Comodo: verifica di un log di QSO.</summary>
    public static IReadOnlyList<InterlockViolation> Audit(InterlockRules rules, IEnumerable<Qso> log) => Audit(rules, log.Select(TxLogEntry.FromQso));
}
