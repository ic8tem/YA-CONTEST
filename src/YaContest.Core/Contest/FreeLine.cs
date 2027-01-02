// YA-CONTEST — GPL-3.0-or-later
// Scrittura libera come in TACLog: nel campo del nominativo si scrive tutto il QSO in qualsiasi ordine («IC8FAX JN70CN 59R 014») e ogni
// pezzo va nel suo campo. Comandano i campi del contest; quello che non si capisce resta nella riga, e un caso dubbio si dice sempre.
using System.Text.RegularExpressions;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Un pezzo della riga e dove va.</summary>
public sealed class LinePiece
{
    public const int Call = -1, SentRst = -2, Unknown = -3, Replaced = -4;
    public string Text { get; init; } = "";
    /// <summary>Campo dello scambio (da 0), o <see cref="Call"/>, <see cref="SentRst"/>, <see cref="Unknown"/>; <see cref="Replaced"/> = riscritto più avanti.</summary>
    public int Field { get; set; } = Unknown;
    public string Value { get; set; } = "";
    /// <summary>Perché non si capisce, o che cos'altro poteva essere.</summary>
    public string Note { get; set; } = "";
    /// <summary>Messo nel campo più probabile, ma poteva essere un altro: prima di registrare si avvisa.</summary>
    public bool Doubt { get; set; }
}

public sealed class LineReading
{
    public List<LinePiece> Pieces { get; } = new();
    public IReadOnlyList<ExchangeField> Fields { get; init; } = Array.Empty<ExchangeField>();
    public string Call => Pieces.FirstOrDefault(p => p.Field == LinePiece.Call)?.Value ?? "";
    /// <summary>Il nominativo, o il pezzo che si sta scrivendo se ancora non si sa che cos'è («IC8»).</summary>
    public string CallOrPartial => Call.Length > 0 ? Call : Pieces.LastOrDefault() is { Field: LinePiece.Unknown } p && p.Value.Any(char.IsLetter) ? p.Value : "";
    public string? SentRst => Pieces.LastOrDefault(p => p.Field == LinePiece.SentRst)?.Value;
    public string? ValueOf(int field) => Pieces.LastOrDefault(p => p.Field == field)?.Value;
    public IEnumerable<LinePiece> Unknown => Pieces.Where(p => p.Field == LinePiece.Unknown);
    /// <summary>C'è qualcosa oltre al nominativo.</summary>
    public bool HasExchange => Pieces.Any(p => p.Field is >= 0 or LinePiece.SentRst);

    /// <summary>La riga sotto il campo: «IC8FAX · Loc JN70CN · RST rx 59 · Nr 014».</summary>
    public static string Label(LinePiece p, IReadOnlyList<ExchangeField> fields) => p.Field switch
    {
        LinePiece.Call => p.Value + (p.Note.Length > 0 ? $" ({p.Note})" : ""),
        LinePiece.SentRst => "RST tx " + p.Value,
        LinePiece.Unknown => $"«{p.Text}»: {p.Note}",
        LinePiece.Replaced => "",
        _ => $"{(fields[p.Field].Kind == "rst" ? "RST rx" : fields[p.Field].Label.Length > 0 ? fields[p.Field].Label : fields[p.Field].Id)} {p.Value}" + (p.Note.Length > 0 ? $" ({p.Note})" : ""),
    };
}

/// <summary>Quello che si sa oltre alla riga.</summary>
public sealed class LineContext
{
    /// <summary>Campi dello scambio per quel nominativo ("" = non ancora scritto).</summary>
    public Func<string, IReadOnlyList<ExchangeField>> Fields { get; init; } = _ => Array.Empty<ExchangeField>();
    public Mode Mode { get; init; } = Mode.SSB;
    public Func<string, string, bool>? InList { get; init; }
    /// <summary>Nominativo conosciuto (banche dati, log): decide per HG75AB, che ha anche la forma di un locatore.</summary>
    public Func<string, bool>? Known { get; init; }
    /// <summary>Il campo l'ha già scritto l'operatore: un pezzo ambiguo non lo cambia.</summary>
    public Func<int, bool> ByHand { get; init; } = _ => false;
    /// <summary>Valore proposto dal programma nel campo (zona, provincia).</summary>
    public Func<int, string?> Proposed { get; init; } = _ => null;
    /// <summary>Microonde: «59S» è il rain scatter di tutti i giorni, altrove può voler dire «inviato».</summary>
    public bool Scatter { get; init; }
}

public static class FreeLine
{
    static readonly Regex Report = new(@"^([1-5][1-9][1-9]?)([SAM]?)([SR]?)$", RegexOptions.Compiled);
    static readonly Regex LocShape = new(@"^[A-Z]{2}\d\d[A-Z]{2}(\d\d)?$", RegexOptions.Compiled);

    public static string[] Split(string? text) => (text ?? "").ToUpperInvariant().Split(new[] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

    /// <summary>La riga va letta pezzo per pezzo? Con un pezzo solo no (nominativo, frequenza, comandi: come sempre), salvo un locatore o un
    /// rapporto con la lettera, che nominativi non sono.</summary>
    public static bool IsLine(string? text, LineContext c)
    {
        var t = Split(text);
        if (t.Length != 1) return t.Length > 1;
        var f = c.Fields("");
        return IsLoc(t[0], f) && c.Known?.Invoke(t[0]) != true || !t[0].All(char.IsDigit) && t[0] != "5NN" && Report.IsMatch(t[0]) && f.Any(x => x.Kind == "rst");
    }

    static bool IsLoc(string t, IReadOnlyList<ExchangeField> f) => f.Any(x => x.Kind is "locator" or "locator4") && t.Length is 4 or 6 or 8 && Locator.IsValid(t);

    /// <summary>Il nominativo della riga: quello riconosciuto, o l'unico pezzo scritto. Mai con gli spazi intorno: «IC8FAX» e «IC8FAX » sono lo stesso
    /// QSO (numero chiesto al master, avviso già dato).</summary>
    public static string CallOf(string? text, LineReading? read) => read?.CallOrPartial ?? (text ?? "").Trim();

    public static LineReading Parse(string? text, LineContext c)
    {
        var pieces = Split(text).Select(t => new LinePiece { Text = t, Value = t.StartsWith("5NN", StringComparison.Ordinal) ? "599" + t[3..] : t }).ToList();
        FindCall(pieces, c);
        var f = c.Fields(pieces.FirstOrDefault(p => p.Field == LinePiece.Call)?.Value ?? "");
        var res = new LineReading { Fields = f };
        int rst = Index(f, x => x.Kind == "rst"), loc = Index(f, x => x.Kind is "locator" or "locator4");
        bool phone = c.Mode is Mode.SSB or Mode.FM or Mode.AM;

        foreach (var p in Open(pieces).Where(p => IsLoc(p.Value, f)))
            Put(pieces, p, loc, f[loc].Kind == "locator4" ? p.Value[..4] : p.Value);
        // JN70CN e poi JN70: il secondo non toglie le ultime due lettere al primo
        var locs = pieces.Where(p => p.Field == loc || p.Field == LinePiece.Replaced).ToList();
        if (loc >= 0 && locs.Count > 1 && locs[^1] is { Value.Length: 4 } shortLoc && locs.LastOrDefault(p => p.Value.Length > 4 && p.Value.StartsWith(shortLoc.Value, StringComparison.Ordinal)) is { } full)
        { shortLoc.Field = LinePiece.Replaced; full.Field = loc; }

        Reports(pieces, rst, c);
        pieces = Glued(pieces, f, rst, phone, c);
        Numbers(pieces, f, rst, phone, c);
        Words(pieces, f, c);
        foreach (var p in Open(pieces).Where(p => p.Note.Length == 0))
            p.Note = rst < 0 && RstLike(p.Value, phone) ? "qui non serve il rapporto"
                : loc >= 0 && LocShape.IsMatch(p.Value) ? "non è un locatore" : "non so dove va";
        res.Pieces.AddRange(pieces);
        return res;
    }

    static IEnumerable<LinePiece> Open(List<LinePiece> l) => l.Where(p => p.Field == LinePiece.Unknown && p.Note.Length == 0).ToList();
    static int Index(IReadOnlyList<ExchangeField> f, Func<ExchangeField, bool> ok) { for (int i = 0; i < f.Count; i++) if (ok(f[i])) return i; return -1; }

    /// <summary>Il pezzo va nel campo; quello messo lì prima è riscritto.</summary>
    static void Put(List<LinePiece> all, LinePiece p, int field, string value)
    {
        foreach (var old in all.Where(o => o != p && o.Field == field)) old.Field = LinePiece.Replaced;
        p.Field = field; p.Value = value;
    }

    // ------------------------------------------------------------------ nominativo
    static void FindCall(List<LinePiece> pieces, LineContext c)
    {
        var f = c.Fields("");
        bool hasLoc = f.Any(x => x.Kind is "locator" or "locator4");
        bool LooksCall(string t) => LocatorDatabase.LooksLikeCall(t) && !(hasLoc && LocShape.IsMatch(t));
        var calls = pieces.Where(p => LooksCall(p.Value)).ToList();
        // HG75AB ha la forma di un locatore: è il nominativo se lo si conosce, o se non ce n'è un altro e il locatore è un altro pezzo
        if (calls.Count == 0 && hasLoc)
        {
            var twins = pieces.Where(p => LocShape.IsMatch(p.Value) && LocatorDatabase.LooksLikeCall(p.Value)).ToList();
            var known = twins.Where(p => c.Known?.Invoke(p.Value) == true).ToList();
            if (known.Count > 0) calls.Add(known[0]);
            else if (twins.Count > 1 && twins.Select(p => p.Value).Distinct().Count() > 1)
            {
                var first = twins.FirstOrDefault(p => !Locator.IsValid(p.Value)) ?? twins[0];
                calls.Add(first); first.Doubt = true; first.Note = "nominativo o locatore?";
            }
        }
        if (calls.Count == 0) return;
        var call = calls[0];
        call.Field = LinePiece.Call;
        foreach (var p in calls.Skip(1))
        {
            if (!EntryLine.SameStation(call.Value, p.Value)) { p.Note = $"il nominativo è già {call.Value}"; continue; }
            Put(pieces, p, LinePiece.Call, p.Value); call = p;   // riscritto meglio
        }
    }

    // ------------------------------------------------------------------ rapporti con la lettera
    /// <summary>
    /// Come in TACLog: due o tre cifre, la lettera della propagazione (S scatter, A aurora, M multipath) e poi R ricevuto o S inviato.
    /// «59R» ricevuto, «59SR» ricevuto con scatter, «59SS» inviato con scatter. «59S» da solo è il ricevuto con scatter, come nel campo
    /// RST; accanto a un «…R» è l'inviato. Con un rapporto senza lettera non si sa, e si chiede.
    /// </summary>
    static void Reports(List<LinePiece> pieces, int rst, LineContext c)
    {
        var reps = Open(pieces).Where(p => p.Value.Any(char.IsLetter)).Select(p => (P: p, M: Report.Match(p.Value))).Where(x => x.M.Success).ToList();
        if (rst < 0) return;
        bool explicitRx = reps.Any(x => x.M.Groups[3].Value == "R");
        bool bare = pieces.Any(p => p.Field == LinePiece.Unknown && p.Value is "59" or "599");
        foreach (var (p, m) in reps)
        {
            var (v, prop, dir) = (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value);
            if (dir == "S") Put(pieces, p, LinePiece.SentRst, v + prop);
            else if (dir == "R" || prop != "S") Put(pieces, p, rst, v + prop);
            else if (explicitRx) Put(pieces, p, LinePiece.SentRst, v);
            else if (bare) p.Note = $"{v}SR ricevuto con scatter, o {v}SS inviato?";
            else { Put(pieces, p, rst, v + prop); p.Note = $"scatter; inviato: {v}SS"; p.Doubt = !c.Scatter; }
        }
    }

    // ------------------------------------------------------------------ numeri
    static bool RstLike(string t, bool phone) => t is "59" or "599" || t.All(char.IsDigit) && Report.IsMatch(t) && (t.Length == 2 || !phone && t[2] == '9');
    static bool Numeric(ExchangeField f) => f.Kind is "serial" or "cqzone" or "ituzone" or "number" or "year" or "power";

    /// <summary>Quanto il pezzo va bene per il campo: 0 no, 1 testo qualsiasi, 2 valore del suo tipo o dell'elenco, 3 è quello proposto.</summary>
    static int Fit(int i, string t, IReadOnlyList<ExchangeField> f, LineContext c)
    {
        var x = f[i];
        if (x.Kind is "rst" or "locator" or "locator4") return 0;
        if (c.Proposed(i) is { Length: > 0 } pr && x.Canonical(pr) == x.Canonical(t)) return 3;
        if (x.List != null)
            return c.InList == null || c.InList(x.List, t) || c.InList(x.List, x.Canonical(t)) ? 2 : x.ListWarnOnly && ExchangeLineParser.Fits(x, t, null) ? 1 : 0;
        if (!ExchangeLineParser.Fits(x, t, null)) return 0;
        return Numeric(x) || x.Kind == "iota" ? 2 : 1;
    }

    /// <summary>«59014»: rapporto e numero attaccati. «5914» può essere anche il numero 5914: si chiede.</summary>
    static List<LinePiece> Glued(List<LinePiece> pieces, IReadOnlyList<ExchangeField> f, int rst, bool phone, LineContext c)
    {
        if (rst < 0 || pieces.Any(p => p.Field == rst) || c.ByHand(rst) || Open(pieces).Any(p => RstLike(p.Value, phone) && p.Value[0] == '5')) return pieces;
        bool Fits(string t) => Enumerable.Range(0, f.Count).Any(i => Fit(i, t, f, c) >= 2);
        bool strong = f.Any(Numeric);
        var res = new List<LinePiece>();
        foreach (var p in pieces)
        {
            var t = p.Value;
            if (p.Field != LinePiece.Unknown || p.Note.Length > 0 || t.Length < 3 || !t.All(char.IsDigit) || RstLike(t, phone) || t[0] is < '3' or > '5' || t[1] == '0' || !strong) { res.Add(p); continue; }
            bool alone = Fits(t);
            if (alone && t.Length == 4 && t.StartsWith("59", StringComparison.Ordinal)) { p.Note = $"59 e {t[2..]}, o il numero {t}?"; res.Add(p); continue; }
            if (alone && t.Length < 5) { res.Add(p); continue; }
            var ways = new List<(string R, string N)> { (t[..2], t[2..]) };
            if (t.Length > 3 && t[2] == '9') ways.Insert(phone ? 1 : 0, (t[..3], t[3..]));
            var ok = ways.Where(w => Fits(w.N)).ToList();
            if (ok.Count == 0) { res.Add(p); continue; }
            var best = !phone && ok[0].R.Length == 3 ? ok[0] : ok.FirstOrDefault(w => w.N.Length == 3, ok[0]);
            res.Add(new LinePiece { Text = best.R, Value = best.R, Field = rst });
            res.Add(new LinePiece { Text = best.N, Value = best.N });
        }
        return res;
    }

    static void Numbers(List<LinePiece> pieces, IReadOnlyList<ExchangeField> f, int rst, bool phone, LineContext c)
    {
        var nums = Open(pieces).Where(p => p.Value.All(char.IsDigit)).ToList();
        int Best(string t) => Enumerable.Range(0, f.Count).Select(i => Fit(i, t, f, c)).DefaultIfEmpty(0).Max();
        string Lab(int i) => f[i].Label.Length > 0 ? f[i].Label : f[i].Id;
        if (rst >= 0 && !pieces.Any(p => p.Field == rst))
        {
            // quello che non va bene per nessun campo numerico è il rapporto; quello uguale al valore proposto (la zona) non lo è
            foreach (var p in nums.Where(p => RstLike(p.Value, phone) && Best(p.Value) == 0)) Put(pieces, p, rst, p.Value);
            if (!pieces.Any(p => p.Field == rst))
            {
                var like = nums.Where(p => RstLike(p.Value, phone) && Best(p.Value) < 3).ToList();
                var likely = like.Where(p => p.Value[0] >= '3').ToList();
                int free = Enumerable.Range(0, f.Count).Count(i => (Numeric(f[i]) || f[i].List != null && nums.Any(p => Fit(i, p.Value, f, c) >= 2)) && !c.ByHand(i));
                if (free == 0 && !f.Any(Numeric)) free = Enumerable.Range(0, f.Count).Count(i => nums.Any(p => Fit(i, p.Value, f, c) > 0) && !c.ByHand(i));
                bool full = nums.Count > free;
                if (c.ByHand(rst)) { if (free == 0) foreach (var p in like) p.Note = $"è il rapporto o {NumberName(f)}? I campi sono già scritti"; }
                else if (likely.Count > 0 && likely[0].Value is "59" or "599") Put(pieces, likely[0], rst, likely[0].Value);
                else if (likely.FirstOrDefault(p => p.Value is "59" or "599") is { } def)
                    foreach (var p in new[] { likely[0], def }) p.Note = $"il rapporto è questo? Scrivi {p.Value}R";
                else if (full && like.Count > 0)
                {
                    var p = likely.FirstOrDefault() ?? like[0];
                    Put(pieces, p, rst, p.Value);
                    if (like.Count > 1 || likely.Count == 0) { p.Doubt = true; p.Note = $"o è {NumberName(f)}?"; }
                }
                else foreach (var p in likely) { p.Doubt = true; }   // è il numero, se non c'è altro: si dice sotto
            }
        }
        foreach (var p in nums.Where(p => p.Field == LinePiece.Unknown && p.Note.Length == 0))
        {
            var can = Enumerable.Range(0, f.Count).Select(i => (I: i, S: Fit(i, p.Value, f, c))).Where(x => x.S > 0).ToList();
            bool Taken(int i) => pieces.Any(q => q.Field == i);
            var open = can.Where(x => !Taken(x.I)).ToList();
            bool sure = !p.Doubt && !RstLike(p.Value, phone);
            if (!sure) open = open.Where(x => !c.ByHand(x.I)).ToList();
            if (open.Count > 0)
            {
                int top = open.Max(x => x.S);
                var at = open.Where(x => x.S == top).OrderBy(x => c.ByHand(x.I) ? 1 : 0).ThenBy(x => x.I).First().I;
                Put(pieces, p, at, p.Value);
                if (p.Doubt) p.Note = $"se è il rapporto: {p.Value}R";
                continue;
            }
            // riscritto: vale l'ultimo, se nessuno dei due può essere un rapporto
            var back = can.Where(x => Taken(x.I)).OrderByDescending(x => x.S).ToList();
            if (back.Count > 0 && pieces.First(q => q.Field == back[0].I) is var old && (old.Value == p.Value || sure && !RstLike(old.Value, phone))) Put(pieces, p, back[0].I, p.Value);
            else if (back.Count > 0) p.Note = $"{Lab(back[0].I)} è già {pieces.First(q => q.Field == back[0].I).Value}";
            else if (can.Count > 0) p.Note = $"{Lab(can[0].I)} è già scritto";
            p.Doubt = false;
        }
    }

    static string NumberName(IReadOnlyList<ExchangeField> f) => f.FirstOrDefault(Numeric) is { } n ? n.Kind is "cqzone" or "ituzone" ? "la zona" : "il numero" : "il numero";

    // ------------------------------------------------------------------ sigle, nomi, IOTA, potenza
    static void Words(List<LinePiece> pieces, IReadOnlyList<ExchangeField> f, LineContext c)
    {
        var words = Open(pieces).Where(p => p.Value.Any(char.IsLetter)).ToList();
        // prima quelli che stanno in un elenco, poi i testi liberi: in «JOHN CT» lo stato è CT anche se il nome viene dopo
        foreach (int level in new[] { 2, 1 })
            foreach (var p in words.Where(p => p.Field == LinePiece.Unknown && p.Note.Length == 0))
            {
                var can = Enumerable.Range(0, f.Count).Select(i => (I: i, S: Fit(i, p.Value, f, c))).Where(x => level == 2 ? x.S >= 2 : x.S == 1).ToList();
                if (can.Count == 0) continue;
                var open = can.Where(x => !pieces.Any(q => q.Field == x.I)).OrderByDescending(x => x.S).ThenBy(x => c.ByHand(x.I) ? 1 : 0).ThenBy(x => x.I).ToList();
                int at = open.Count > 0 ? open[0].I : can[^1].I;
                if (level == 1 && p.Value.Any(char.IsDigit))
                {   // lettere e cifre in un testo libero: può essere un nominativo o un locatore sbagliato
                    if (c.ByHand(at) || open.Count == 0) { p.Note = "non so dove va"; continue; }
                    p.Doubt = true; p.Note = "è giusto?";
                }
                Put(pieces, p, at, f[at].Kind == "iota" ? ScoringEngine.NormIota(p.Value) : p.Value);
            }
    }
}
