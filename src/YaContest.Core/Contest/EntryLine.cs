// YA-CONTEST — GPL-3.0-or-later
// Riga di inserimento: nominativo corretto o stazione nuova, campo che manca, rapporto trasmesso uguale a quello del log,
// banda quando la frequenza è fuori da tutte, valori della call history nelle colonne di N1MM.
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class EntryLine
{
    /// <summary>
    /// I due nominativi sono la stessa stazione scritta meglio: uguali, uno è un pezzo dell'altro (ancora a metà, o con /P),
    /// oppure una lettera diversa o due scambiate (due lettere se il nominativo ne ha almeno sei).
    /// </summary>
    public static bool SameStation(string? a, string? b)
    {
        a = (a ?? "").Trim().Trim('?').ToUpperInvariant(); b = (b ?? "").Trim().Trim('?').ToUpperInvariant();
        if (a.Length == 0 || b.Length == 0) return false;
        if (a.Length > b.Length) (a, b) = (b, a);
        if (b.StartsWith(a, StringComparison.Ordinal) || a.Length >= 3 && b.Contains(a, StringComparison.Ordinal)) return true;
        return Distance(a, b) <= (b.Length >= 6 ? 2 : 1);
    }

    /// <summary>Lettere da cambiare, aggiungere, togliere o scambiare con la vicina per passare da un nominativo all'altro.</summary>
    static int Distance(string a, string b)
    {
        var d = new int[a.Length + 1, b.Length + 1];
        for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) d[0, j] = j;
        for (int i = 1; i <= a.Length; i++)
            for (int j = 1; j <= b.Length; j++)
            {
                d[i, j] = Math.Min(Math.Min(d[i - 1, j], d[i, j - 1]) + 1, d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1]) d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + 1);
            }
        return d[a.Length, b.Length];
    }

    /// <summary>
    /// Il nominativo messo nel campo da un clic è di un'altra stazione: scambio, rapporto e nota di quella di prima non valgono.
    /// Una parola che non ha la forma di un nominativo (clic sbagliato nel testo ricevuto) non fa perdere niente.
    /// </summary>
    public static bool IsOtherStation(string? before, string after) =>
        !string.IsNullOrWhiteSpace(before) && LocatorDatabase.LooksLikeCall(after.Trim().ToUpperInvariant()) && !SameStation(before, after);

    /// <summary>Nominativo completo che il database non conosce, con altri che gli somigliano: «forse DL1ABC»; null = niente da dire.</summary>
    public static string? DoubtfulCall(string call, Func<string, bool?> known, Func<string, bool> inLog, Func<string, IReadOnlyList<string>> near) =>
        LocatorDatabase.LooksLikeCall(call) && known(call) == false && !inLog(call) && near(call) is { Count: > 0 } n ? $"{call} non è nel database; forse {string.Join(", ", n)}" : null;

    /// <summary>Nominativo che non può essere giusto: un «?» rimasto dentro, o una forma che nessun nominativo ha («IK8»). Null = va bene.</summary>
    public static string? BrokenCall(string call)
    {
        var c = call.Trim().ToUpperInvariant();
        return c.Length == 0 || !c.Contains('?') && LocatorDatabase.LooksLikeCall(c) ? null : $"«{c}» non è un nominativo completo";
    }

    /// <summary>Primo campo obbligatorio dello scambio ancora vuoto, o -1.</summary>
    public static int FirstMissing(IList<ExchangeField> fields, IReadOnlyList<string?> values)
    {
        for (int i = 0; i < fields.Count && i < values.Count; i++)
            if (!fields[i].Optional && string.IsNullOrWhiteSpace(values[i])) return i;
        return -1;
    }

    /// <summary>
    /// Progressivo mentre lo si scrive: «ttn» → «009» se i numeri abbreviati sono accesi. Non mentre si aspetta che parta il messaggio
    /// finale (<paramref name="ahead"/>): quello che si scrive lì è già il prossimo nominativo, e OK1ABC diventerebbe 0K1ABC.
    /// </summary>
    public static string SerialTyped(string text, bool cut, bool ahead) => cut && !ahead ? ScoringEngine.CutNumbers(text) : text;

    /// <summary>
    /// Registrato il QSO, nel campo va il primo in attesa? Non se l'operatore ha già scritto il prossimo (<paramref name="ahead"/>, da
    /// <see cref="TypedAhead"/>); ma se il messaggio ha già chiamato il primo in attesa («TU NOW»), tocca a lui.
    /// </summary>
    public static bool TakesWaiting(string? ahead, bool called) => ahead != null && (ahead.Length == 0 || called);

    /// <summary>
    /// Quello che si è scritto mentre il messaggio finale stava partendo: se è cambiato un campo solo, è l'inizio del prossimo nominativo
    /// (in coda a quello che c'era, o al suo posto se era selezionato). "" se niente è cambiato, null se la riga è di un'altra stazione.
    /// </summary>
    public static string? TypedAhead(IReadOnlyList<string> before, IReadOnlyList<string> now)
    {
        if (before.Count != now.Count) return null;
        string res = ""; int changed = 0;
        for (int i = 0; i < now.Count; i++)
        {
            if (before[i] == now[i]) continue;
            if (++changed > 1) return null;
            res = now[i].StartsWith(before[i], StringComparison.Ordinal) ? now[i][before[i].Length..] : now[i];
        }
        return res;
    }

    /// <summary>
    /// Scambio da trasmettere con lo stesso rapporto che va nel log: se l'RST tx è stato cambiato a mano si manda quello. In CW 599
    /// resta 5NN e gli altri prendono l'abbreviazione scelta per i numeri («TN»: 579 → 57N).
    /// </summary>
    public static string SentExchange(ScoringEngine engine, int serial, Mode mode, string rst, string cut, bool leadingZeros)
    {
        var text = mode == Mode.CW ? engine.SentExchangeCw(serial, cut, leadingZeros) : engine.SentExchange(serial, mode);
        rst = rst.Trim();
        if (rst.Length == 0 || engine.SentExchangeParts(serial, mode) is not { Count: > 0 } p || p[0].Kind != "rst") return text;
        if (mode == Mode.CW) rst = rst == "599" ? "5NN" : ScoringEngine.CutSerial(rst, cut);
        int i = text.IndexOf(' ');
        return i < 0 ? rst : rst + text[i..];
    }

    /// <summary>Ripetizione a chi chiede «NR?»: il progressivo del QSO, o il resto dello scambio nei contest senza («Ripeto 123 a DL1ABC»).</summary>
    public static string RepeatLabel(ScoringEngine engine, Qso q)
    {
        var p = engine.SentExchangeParts(q.SentNr, q.Mode);
        var nr = p.FirstOrDefault(x => x.Kind == "serial").Text ?? string.Join(" ", p.Where(x => x.Kind != "rst").Select(x => x.Text));
        return $"Ripeto {(nr.Length > 0 ? nr : q.SentRst)} a {q.Call}";
    }

    /// <summary>
    /// Banda per il log e per la finestra. Con la frequenza fuori da tutte le bande vale la più vicina (entro il 5 %), altrimenti
    /// l'ultima buona: chi registra deve avvisare (<see cref="Band.FromKHz"/> nullo).
    /// </summary>
    public static string BandFor(double khz, string last)
    {
        if (Band.FromKHz(khz) is { } b) return b.Name;
        if (khz <= 0) return last;
        static double Off(Band x, double f) => f < x.LowKHz ? x.LowKHz - f : f - x.HighKHz;
        var near = Band.All.OrderBy(x => Off(x, khz)).First();
        return Off(near, khz) <= khz * 0.05 ? near.Name : last;
    }

    // ------------------------------------------------------------------ zona o sigla dell'associazione (IARU HF)
    /// <summary>Il valore resta com'è scritto: è la sigla di un'associazione (DARC, AC), non un numero abbreviato.</summary>
    public static bool IsSociety(ExchangeField f, string v) => f.Hq && v.Length > 0 && !v.Any(char.IsDigit);

    /// <summary>Zona ITU 1–90, o la sigla dell'associazione dove è ammessa (DARC, AC, R1).</summary>
    public static bool ValidItuZone(ExchangeField f, string v) =>
        f.Hq && v.Length > 0 && char.IsLetter(v[0]) && v.All(char.IsLetterOrDigit) || int.TryParse(v, out var z) && z is >= 1 and <= 90;

    /// <summary>Stazione di un'associazione (DA0HQ, TM0HQ): manda la sigla, quindi non si propone nessuna zona.</summary>
    public static bool SendsSociety(ExchangeField f, string call) => f.Hq && call.Trim().EndsWith("HQ", StringComparison.OrdinalIgnoreCase);

    // ------------------------------------------------------------------ call history
    /// <summary>
    /// Valori della call history per i campi dello scambio ("" = non si sa): prima la colonna col nome del campo, poi quelle di
    /// N1MM (Sect, State, CK, Power) e infine Exch1, che vale per un campo solo. <paramref name="valid"/>: il valore è nell'elenco.
    /// </summary>
    public static string[] HistoryValues(IReadOnlyDictionary<string, string>? h, IList<ExchangeField> fields, Func<string, string, bool>? valid = null)
    {
        var res = new string[fields.Count];
        Array.Fill(res, "");
        if (h == null) return res;
        string Get(string col)
        {
            if (h.TryGetValue(col, out var v)) return v.Trim().ToUpperInvariant();
            return h.FirstOrDefault(kv => kv.Key.Equals(col, StringComparison.OrdinalIgnoreCase)).Value?.Trim().ToUpperInvariant() ?? "";
        }
        bool Ok(ExchangeField f, string v) => v.Length > 0 && (f.Kind is not ("locator" or "locator4") || LocatorDatabase.IsUsableLocator(v)) && (string.IsNullOrEmpty(f.List)
            || f.ListWarnOnly && f.Kind != "qth"   // QSO party: una stazione del posto ha «TX» nella call history ma manda la contea
            || valid == null || valid(f.List!, v) || valid(f.List!, f.Canonical(v)));
        bool exch1 = false;
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < fields.Count; i++)
            {
                var f = fields[i];
                if (res[i].Length > 0 || f.Kind is "rst" or "serial") continue;
                if (pass == 0)
                {
                    foreach (var c in Columns(f).Prepend(f.Id).Prepend(f.Kind))
                        if (Get(c) is var v && Ok(f, v)) { res[i] = f.Kind == "locator4" ? v[..4] : v; break; }
                }
                // orari, temperature e simili cambiano da un QSO all'altro; nome e QTH hanno le loro colonne
                else if (!exch1 && f.Kind is "text" or "section" or "state" or "qth" or "province" or "asc" or "number" or "power" or "year"
                         && f.Id is not ("name" or "loc" or "time" or "temp" or "sfx" or "prec") && (f.Kind, f.Id) is not ("text", "qth") && Get("Exch1") is var e && Ok(f, e)) { res[i] = e; exch1 = true; }
            }
        return res;
    }

    static string[] Columns(ExchangeField f) => f switch
    {
        { Kind: "section" } or { Id: "sec" } => new[] { "Sect", "Section" },
        { Kind: "state" or "qth" or "province" } => new[] { "State", "Sect" },
        { Kind: "power" } => new[] { "Power" },
        { Id: "chk" } => new[] { "CK" },
        { Kind: "locator" or "locator4" } => new[] { "Loc1", "Grid", "Locator" },
        _ => Array.Empty<string>(),
    };

    /// <summary>Zona da proporre: quella scritta fra le mie eccezioni, quella della call history (se possibile), altrimenti quella di cty.dat; 0 = non si sa.</summary>
    public static int ProposedZone(string call, bool cq, CtyMatch? cty, IReadOnlyDictionary<string, string>? h) =>
        cty != null && (cq ? cty.MyCq : cty.MyItu) ? cq ? cty.CqZone : cty.ItuZone
        : RiskyQsos.ExpectedZone(call, cq, null, h, out _) is int z && z <= (cq ? 40 : 90) ? z : cty == null ? 0 : cq ? cty.CqZone : cty.ItuZone;
}

/// <summary>Macro CW con «&lt;» (+2 WPM) e «&gt;» (−2 WPM): i pezzi del messaggio, ognuno con la differenza dalla velocità scelta.</summary>
public static class CwSpeedSteps
{
    public static List<(string Text, int Delta)> Split(string text)
    {
        var res = new List<(string, int)>();
        int delta = 0, from = 0;
        for (int i = 0; i <= text.Length; i++)
        {
            if (i < text.Length && text[i] is not ('<' or '>')) continue;
            if (i > from) res.Add((text[from..i], delta));
            if (i < text.Length) delta += text[i] == '<' ? 2 : -2;
            from = i + 1;
        }
        return res;
    }

    /// <summary>Velocità del pezzo: si parte sempre da quella scelta in quel momento, anche se è cambiata a metà messaggio.</summary>
    public static int Wpm(int chosen, int delta) => Math.Clamp(chosen + delta, 10, 60);
}
