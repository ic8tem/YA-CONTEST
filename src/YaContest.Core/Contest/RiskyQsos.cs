// YA-CONTEST — GPL-3.0-or-later
// QSO da rivedere prima di mandare il log (File › Verifica del regolamento): nominativi che non sono in MASTER.SCP,
// unici (lavorati una volta sola), zone diverse da quella attesa, distanze VHF poco plausibili. Sono gli errori che il log checker trova più spesso
// (nominativo sbagliato = QSO tolto e penalità); l'operatore li rivede uno per uno e corregge quelli sbagliati.
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Un QSO da rivedere, con i motivi (uno o più, già in italiano).</summary>
public sealed record RiskyQso(Qso Q, IReadOnlyList<string> Reasons)
{
    public string ReasonText => string.Join(" · ", Reasons);
}

public static class RiskyQsos
{
    /// <summary>Paesi con più zone CQ/ITU (prefisso principale di cty.dat): la zona di cty.dat non dice quella vera della
    /// stazione, quindi per loro la zona si confronta solo con la call history.</summary>
    public static readonly HashSet<string> MultiZone = new(StringComparer.OrdinalIgnoreCase)
        { "K", "VE", "UA9", "VK", "BY", "PY", "LU", "CE", "JA", "ZL", "UN", "XE", "OA", "YB", "VU" };

    /// <summary>Altri paesi con più zone ITU (Alaska 1–2, Groenlandia 5–75, Mongolia 32–33…).</summary>
    static readonly HashSet<string> MultiZoneItu = new(StringComparer.OrdinalIgnoreCase) { "UA", "KL", "OX", "JT", "EX", "CP", "CE9" };

    static readonly string[] CqKeys = { "CQZone", "CQZ", "Zone", "CQ" };
    static readonly string[] ItuKeys = { "ITUZone", "ITUZ", "ITU" };

    /// <summary>
    /// Zona attesa per il nominativo: prima la call history (colonne CQZone/ITUZone e simili), poi cty.dat ma solo per i
    /// paesi con una zona sola. Null = nessuna attesa (paese con più zone senza call history, nominativo sconosciuto,
    /// stazioni senza paese come le /MM del CQ WW).
    /// </summary>
    public static int? ExpectedZone(string call, bool cq, CtyDat? cty, IReadOnlyDictionary<string, string>? history, out string source)
    {
        var m = cty?.Lookup(call);
        if (m != null && (cq ? m.MyCq : m.MyItu)) { source = "mie eccezioni"; return cq ? m.CqZone : m.ItuZone; }
        source = "";
        if (history != null)
            foreach (var k in cq ? CqKeys : ItuKeys)
                foreach (var kv in history)
                    if (kv.Key.Equals(k, StringComparison.OrdinalIgnoreCase) && int.TryParse(kv.Value, out var hz) && hz > 0) { source = "call history"; return hz; }
        if (m == null || MultiZone.Contains(m.Entity.MainPrefix) || !cq && MultiZoneItu.Contains(m.Entity.MainPrefix)) return null;
        source = "cty.dat";
        int z = cq ? m.CqZone : m.ItuZone;
        return z > 0 ? z : null;
    }

    /// <summary>Nominativo da cercare in MASTER.SCP: com'è scritto, poi senza le aggiunte (/P, /MM, DL/…): il nominativo di casa.</summary>
    internal static bool InScp(string call, Func<string, bool> inScp)
    {
        if (inScp(call)) return true;
        var parts = call.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2) return false;
        var home = parts.OrderByDescending(p => p.Length).First();
        return inScp(home) || inScp(CtyDat.EffectiveCall(call));
    }

    /// <summary>
    /// QSO da rivedere (doppi esclusi), in ordine di tempo.
    /// <paramref name="inScp"/>: il nominativo è in MASTER.SCP/Master.dta; null = nessuna banca dati caricata (allora gli
    /// unici si segnalano tutti, senza il filtro di MASTER.SCP). <paramref name="history"/>: riga della call history.
    /// <paramref name="lists"/>: elenchi dei valori ammessi, per i campi accettati anche fuori elenco (ExchangeField.ListWarnOnly,
    /// es. sezione UBA non in elenco). <paramref name="unknownCountry"/>: nominativi che cty.dat non conosce; <paramref name="variants"/>:
    /// stessa stazione collegata con e senza /P, /QRP, /M, /A; <paramref name="squares"/>: paesi noti in ogni quadrato.
    /// </summary>
    public static List<RiskyQso> Find(ScoringEngine engine, IReadOnlyList<Qso> log, Func<string, bool>? inScp,
        Func<string, IReadOnlyDictionary<string, string>?>? history = null, YaContest.Core.Data.ValueLists? lists = null,
        bool unknownCountry = true, bool variants = true, YaContest.Core.Data.LocatorCountries? squares = null)
    {
        var res = new List<RiskyQso>();
        var valid = log.Where(q => q.Counts && !string.IsNullOrWhiteSpace(q.Call)).OrderBy(q => q.TimeUtc).ToList();
        var times = valid.GroupBy(q => q.Call.Trim().ToUpperInvariant()).ToDictionary(g => g.Key, g => g.Count());
        var scpCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        // scambi che una stazione manda uguali per tutto il contest: zona, provincia, isola, locatore…
        var usual = Usual(engine, valid);
        var sameBase = !variants ? null : valid.GroupBy(q => CallVariants.Base(q.Call)).Where(g => g.Select(q => q.Call.Trim().ToUpperInvariant()).Distinct().Count() > 1).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var q in valid)
        {
            var call = q.Call.Trim().ToUpperInvariant();
            var reasons = new List<string>();
            if (q.NoCat) reasons.Add(NoCatReason);
            if (q.TxForbidden) reasons.Add("registrato mentre la regola vietava di trasmettere: controlla i cambi di banda");
            if (engine.LateWarning(q) is { } late) reasons.Add(late);
            if (engine.IsHalf(q)) reasons.Add("da completare, 0 punti: manca " + string.Join(", ", IncompleteQso.Missing(engine, q)));
            if (q.LocUnconfirmed) reasons.Add(LocReason);
            if (squares != null && Loc(engine, q) is { } loc && squares.Warning(call, loc) is { } foreign) reasons.Add(foreign);
            if (EntryLine.BrokenCall(call) is { } broken) reasons.Add(broken);
            if (RstCheck.Warning(Rst(engine, q), q.Mode) is { } badRst) reasons.Add(badRst);
            if (RstCheck.Warning(q.SentRst, q.Mode, sent: true) is { } badSent) reasons.Add(badSent);
            if (engine.BandWarning(q.Band) is { } badBand) reasons.Add(badBand);
            if (engine.ModeWarning(q.Mode) is { } badMode) reasons.Add(badMode);
            if (unknownCountry && engine.IsUnknownCountry(call)) reasons.Add("paese sconosciuto: controlla il nominativo");
            if (sameBase != null && sameBase.TryGetValue(CallVariants.Base(call), out var twins) && engine.WorkedVariant(q, twins) is { } twin)
                reasons.Add($"collegato anche come {twin.Call} alle {twin.TimeUtc:HH:mm}");
            int n = times[call];
            bool? known = null;
            if (inScp != null)
            {
                if (!scpCache.TryGetValue(call, out var k)) scpCache[call] = k = InScp(call, inScp);
                known = k;
            }
            if (known == false)
            {
                reasons.Add(n == 1 ? "unico, non in MASTER.SCP" : $"non in MASTER.SCP (lavorato {n} volte)");
                // quasi uguale a una stazione collegata più volte: l'errore di copiatura più comune
                if (n == 1 && times.Where(t => t.Value >= 2 && Math.Abs(t.Key.Length - call.Length) <= 1 && YaContest.Core.Net.CallDistance.Of(t.Key, call) == 1).OrderByDescending(t => t.Value).Select(t => t.Key).FirstOrDefault() is { } near)
                    reasons.Add($"simile a {near}, collegato {times[near]} volte");
            }
            else if (known == null && n == 1)
                reasons.Add("unico (MASTER.SCP non caricato)");

            // zone ricevute diverse da quella attesa (le stazioni senza paese, /MM nel CQ WW, dichiarano la zona dove sono)
            if (!engine.IsZoneOnly(call))
            {
                var fields = engine.FieldsFor(call, q.RcvdExch);
                IReadOnlyDictionary<string, string>? h = null; bool hDone = false;
                for (int i = 0; i < fields.Count && i < q.RcvdExch.Length; i++)
                {
                    bool cq = fields[i].Kind == "cqzone", itu = fields[i].Kind == "ituzone";
                    if (!cq && !itu || !int.TryParse(fields[i].Canonical(q.RcvdExch[i]), out var got)) continue;
                    if (!hDone) { h = history?.Invoke(call); hDone = true; }
                    if (ExpectedZone(call, cq, engine.Cty, h, out var from) is int exp && exp != got)
                        reasons.Add($"zona {(cq ? "CQ" : "ITU")} {got}, attesa {exp} ({from})");
                }
            }
            if (usual.TryGetValue(call, out var ex))
            {
                var fs = engine.FieldsFor(call, q.RcvdExch);
                for (int i = 0; i < fs.Count && i < q.RcvdExch.Length; i++)
                    if (ex.TryGetValue(fs[i].Id, out var v) && !SameValue(fs[i].Canonical(q.RcvdExch[i]), fs[i].Canonical(v)))
                        reasons.Add($"{(fs[i].Label.Length > 0 ? fs[i].Label : fs[i].Id)} {q.RcvdExch[i]}, negli altri QSO {v}");
            }
            // VHF: distanza oltre il massimo plausibile per banda e modo (quasi sempre un locatore copiato male)
            if (DistancePlausibility.Check(engine, q) is { } far) reasons.Add(far);
            // sezione ARRL che non torna con l'area del nominativo (ARRL 160 m): accettata come scritta, da ricontrollare
            if (engine.SectionMismatch(q) is { } sm)
                reasons.Add($"sezione {sm.Got}, attesa {string.Join("/", sm.Expected)} ({sm.Area})");
            if (engine.QuestionFor(q) is { Open: true } ask) reasons.Add(ask.Review);
            if (lists != null) reasons.AddRange(OffListWarnings(engine, call, q.RcvdExch, lists));
            if (reasons.Count > 0) res.Add(new RiskyQso(q, reasons));
        }
        // un doppio fatto col CAT perso può essere un QSO buono sulla banda sbagliata
        var dupes = log.Where(q => q.NoCat && q.IsDupe && !q.XQso).Select(q => new RiskyQso(q, new[] { NoCatReason, "doppio su questa banda" })).ToList();
        return dupes.Count == 0 ? res : res.Concat(dupes).OrderBy(x => x.Q.TimeUtc).ToList();
    }

    public const string LocReason = "locatore non confermato: viene da una banca dati";

    /// <summary>Il locatore ricevuto, o null se il contest non lo scambia.</summary>
    static string? Loc(ScoringEngine engine, Qso q)
    {
        var fs = engine.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < fs.Count; i++) if (fs[i].Kind is "locator" or "locator4") return q.Exch(i);
        return null;
    }

    static string Rst(ScoringEngine engine, Qso q)
    {
        if (q.RcvdRst.Length > 0) return q.RcvdRst;
        var fs = engine.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < fs.Count; i++) if (fs[i].Kind == "rst") return q.Exch(i);
        return "";
    }

    const string NoCatReason = "registrato col CAT perso: controlla banda e frequenza";

    static bool Constant(string kind) => kind is "cqzone" or "ituzone" or "province" or "section" or "state" or "asc" or "iota" or "locator" or "locator4";
    static bool SameValue(string a, string b)
    {
        a = a.Trim().ToUpperInvariant(); b = b.Trim().ToUpperInvariant();
        return a == b || a.Length == 0 || int.TryParse(a, out var x) && int.TryParse(b, out var y) && x == y || a.Length >= 4 && b.Length >= 4 && (a.StartsWith(b, StringComparison.Ordinal) || b.StartsWith(a, StringComparison.Ordinal));
    }

    /// <summary>
    /// Per ogni stazione collegata più volte con uno scambio che non torna: il valore più frequente di ogni campo fisso. Con
    /// due soli QSO diversi fra loro non si sa quale sia giusto: vale il secondo, così si segnala il primo e si guardano entrambi.
    /// </summary>
    static Dictionary<string, Dictionary<string, string>> Usual(ScoringEngine engine, List<Qso> valid)
    {
        var res = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        if (!engine.Def.Rcvd.Values.Any(l => l.Any(f => Constant(f.Kind)))) return res;
        foreach (var g in valid.GroupBy(q => q.Call.Trim().ToUpperInvariant()).Where(g => g.Count() > 1))
        {
            if (g.Key.EndsWith("/M", StringComparison.Ordinal) || g.Key.EndsWith("/MM", StringComparison.Ordinal)) continue;   // chi si muove cambia scambio
            var seen = new Dictionary<string, (ExchangeField F, List<string> L)>();
            foreach (var q in g)
            {
                var fs = engine.FieldsFor(g.Key, q.RcvdExch);
                for (int i = 0; i < fs.Count && i < q.RcvdExch.Length; i++)
                    if (Constant(fs[i].Kind) && q.RcvdExch[i].Trim().Length > 0) { if (!seen.TryGetValue(fs[i].Id, out var s)) seen[fs[i].Id] = s = (fs[i], new()); s.L.Add(q.RcvdExch[i].Trim().ToUpperInvariant()); }
            }
            foreach (var (id, (f, l)) in seen)
            {
                if (l.All(v => SameValue(f.Canonical(v), f.Canonical(l[0])))) continue;
                var best = l.Select((v, i) => (v, i)).GroupBy(x => x.v).OrderByDescending(x => x.Count()).ThenByDescending(x => x.Max(y => y.i)).First().Key;
                if (!res.TryGetValue(g.Key, out var d)) res[g.Key] = d = new(); d[id] = best;
            }
        }
        return res;
    }

    /// <summary>
    /// Valori ricevuti fuori dall'elenco nei campi che li accettano lo stesso (ExchangeField.ListWarnOnly): un avviso per
    /// campo, es. «sezione QQQ non in elenco». Gli elenchi che il programma non conosce non danno avvisi.
    /// </summary>
    public static List<string> OffListWarnings(IList<ExchangeField> fields, IReadOnlyList<string> vals, YaContest.Core.Data.ValueLists lists)
    {
        var res = new List<string>();
        for (int i = 0; i < fields.Count && i < vals.Count; i++)
        {
            var f = fields[i];
            var v = (vals[i] ?? "").Trim().ToUpperInvariant();
            if (!f.ListWarnOnly || string.IsNullOrEmpty(f.List) || v.Length == 0 || !lists.Has(f.List) || lists.IsValid(f.List, v) || lists.IsValid(f.List, f.Canonical(v))) continue;
            res.Add($"{OffListNoun(f)} {v} non in elenco");
        }
        return res;
    }

    /// <summary>
    /// Come sopra, per una stazione del contest. Non si avvisa per i valori che il contest conta pur non essendo nell'elenco
    /// (QSO party: l'elenco ha le contee, stati, province e sezioni stanno nella regola del moltiplicatore), per «DX» o il prefisso del
    /// paese mandati da fuori USA e Canada, né per il numero al posto dello stato (ARRL 10 m: ha già il suo avviso).
    /// </summary>
    public static List<string> OffListWarnings(ScoringEngine engine, string call, string[] vals, YaContest.Core.Data.ValueLists lists)
    {
        var fields = engine.FieldsFor(call, vals);
        if (!fields.Any(f => f.ListWarnOnly)) return new();
        var country = engine.Cty?.Lookup(call)?.Entity.MainPrefix ?? "";
        var check = vals.ToArray();
        for (int i = 0; i < fields.Count && i < check.Length; i++)
        {
            var f = fields[i];
            var v = f.Canonical(check[i]);
            if (country is not ("K" or "VE" or "") && (v == "DX" || v == country) || engine.IsMixedExchangeValue(f.Kind, v)
                || new[] { "us_states", "ve_provinces", "arrl_sections" }.Any(l => lists.IsValid(l, v)) && engine.Def.Mults.Any(m => m.Regex != null && m.Source == "rcvd:" + f.Id && System.Text.RegularExpressions.Regex.IsMatch(v, m.Regex))) check[i] = "";
        }
        return OffListWarnings(fields, check, lists);
    }

    /// <summary>Nome del campo negli avvisi: «sezione» per le sezioni (UBA, ARRL…), altrimenti l'etichetta del campo.</summary>
    static string OffListNoun(ExchangeField f) =>
        f.Kind == "section" || (f.List ?? "").Contains("section", StringComparison.OrdinalIgnoreCase) ? "sezione"
        : (f.Label.Length > 0 ? f.Label : f.Id);
}
