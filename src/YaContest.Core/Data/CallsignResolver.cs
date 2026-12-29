// YA-CONTEST — GPL-3.0-or-later
// Decodifica guidata dei nominativi (CW e RTTY): il testo del decodificatore si confronta con i nominativi che ci
// si aspetta di sentire (MASTER.SCP, call history, log del contest, band map) con un modello degli errori tipici del
// modo: in CW punti e linee scambiati, persi o in più, caratteri spezzati o fusi (W → AT, ET → A); in RTTY il cambio
// lettere/cifre perso e i bit sbagliati del codice ITA2. Niente reti neurali e niente addestramento: un punteggio
// «a priori» del candidato (in quali elenchi c'è) meno il costo degli errori necessari per leggere quel testo.
namespace YaContest.Core.Data;

/// <summary>Un'alternativa con la sua probabilità (0..1) e la fonte che la conosce.</summary>
public sealed record CallAlternative(string Call, double Probability, string Source);

/// <summary>
/// Esito della decodifica guidata. <see cref="Decoded"/> = testo del decodificatore (resta sempre disponibile);
/// <see cref="Call"/> = nominativo proposto; <see cref="Changed"/> = diverso da quello decodificato;
/// <see cref="Confidence"/> 0..1; <see cref="Source"/>: «log», «spot», «history», «scp», «nuovo» (forma valida ma in
/// nessun elenco) o «» (nessun nominativo credibile: <see cref="Call"/> = testo decodificato).
/// </summary>
public sealed record CallResolution(string Decoded, string Call, double Confidence, bool Changed, string Source,
                                    IReadOnlyList<CallAlternative> Alternatives, bool Uncertain)
{
    /// <summary>Testo breve per la band map o l'interfaccia: «letto DL1A8C» se corretto, «?» se incerto.</summary>
    public string Note => Changed ? $"letto {Decoded}" : Uncertain ? "?" : "";
}

/// <summary>
/// Dato un nominativo decodificato (anche sporco: «TDL1ABC», «DL1A8C», «DLQABC»), trova il nominativo più probabile tra
/// quelli attesi e ne dà la confidenza. Regole: un nominativo decodificato che è già in un elenco non si cambia salvo
/// prove molto più forti (<see cref="MarginKnown"/>); uno di forma valida ma in nessun elenco (stazione nuova) resta,
/// con confidenza più bassa, salvo prove forti (<see cref="MarginNew"/>); un testo che non è un nominativo si corregge
/// solo se il candidato migliore ha probabilità almeno <see cref="MinAccept"/>. Thread-safe in lettura: gli elenchi
/// (<see cref="LogCalls"/>, <see cref="SpotCalls"/>) si sostituiscono interi.
/// </summary>
public sealed class CallsignResolver
{
    /// <summary>MASTER.SCP / Master.dta.</summary>
    public ScpDatabase? Scp { get; set; }
    /// <summary>Nominativi della call history (indicizzati come il MASTER.SCP).</summary>
    public ScpDatabase? History { get; set; }
    /// <summary>Nominativi già nel log del contest (istantanea: si sostituisce intera).</summary>
    public IReadOnlySet<string>? LogCalls { get; set; }
    /// <summary>Nominativi in band map adesso (istantanea: si sostituisce intera).</summary>
    public IReadOnlySet<string>? SpotCalls { get; set; }
    /// <summary>Il prefisso esiste (cty.dat)? null = non si controlla.</summary>
    public Func<string, bool>? PrefixValid { get; set; }

    // ---- parametri (log naturale: 1 = un fattore e ≈ 2,7). Tarati sul banco (tools/bench, «calls»).
    /// <summary>Bonus a priori per chi è nella call history.</summary>
    public double PriorHistory { get; set; } = 0.7;
    /// <summary>Bonus a priori per chi è già nel log del contest.</summary>
    public double PriorLog { get; set; } = 1.5;
    /// <summary>Bonus a priori per chi è in band map adesso.</summary>
    public double PriorSpot { get; set; } = 1.5;
    /// <summary>Penalità a priori di un nominativo di forma valida che non è in nessun elenco (stazione nuova).</summary>
    public double NewPenalty { get; set; } = 2.5;
    /// <summary>Massa del «qualcos'altro» (un nominativo che non si conosce, diverso dal testo decodificato).</summary>
    public double OtherPenalty { get; set; } = 4.0;
    /// <summary>Di quanto un candidato deve battere un nominativo decodificato già in un elenco per sostituirlo.</summary>
    public double MarginKnown { get; set; } = 3.0;
    /// <summary>Di quanto un candidato deve battere un nominativo nuovo (forma valida, in nessun elenco) per sostituirlo.</summary>
    public double MarginNew { get; set; } = 3.0;
    /// <summary>Come <see cref="MarginNew"/> quando il candidato è già nel log o in band map (prova più forte).</summary>
    public double MarginNewListed { get; set; } = 1.5;
    /// <summary>Probabilità minima per correggere un testo che non ha la forma di un nominativo.</summary>
    public double MinAccept { get; set; } = 0.5;
    /// <summary>Sotto questa confidenza il nominativo si mostra come incerto («?»).</summary>
    public double UncertainBelow { get; set; } = 0.75;
    /// <summary>Moltiplicatore dei costi degli errori (più alto = decodificatore più affidabile, si corregge meno).</summary>
    public double ErrorScale { get; set; } = 1.0;
    /// <summary>Con più copie: costo massimo di una copia (oltre, la copia si considera rovinata e non conta).</summary>
    public double OutlierCost { get; set; } = 4.0;
    /// <summary>Costo massimo degli errori di un candidato (oltre non si considera).</summary>
    public double MaxCost { get; set; } = 6.0;

    /// <summary>Forma di nominativo (e prefisso esistente, se c'è il cty.dat).</summary>
    public bool IsCallFormat(string call)
    {
        if (call.Length < 3 || call.Length > 13 || !call.Any(char.IsDigit) || !call.Any(char.IsLetter)) return false;
        if (!LocatorDatabase.LooksLikeCall(call)) return false;
        if (PrefixValid != null) { try { if (!PrefixValid(call)) return false; } catch { } }
        return true;
    }

    bool InScp(string c) => Scp?.Contains(c) == true;
    bool InHistory(string c) => History?.Contains(c) == true;
    bool InLog(string c) => LogCalls?.Contains(c) == true;
    bool InSpots(string c) => SpotCalls?.Contains(c) == true;

    /// <summary>Punteggio a priori e fonte principale; null se il nominativo non è in nessun elenco.</summary>
    (double Prior, string Source)? Known(string c)
    {
        bool s = InScp(c), h = InHistory(c), l = InLog(c), p = InSpots(c);
        if (!s && !h && !l && !p) return null;
        double prior = (h ? PriorHistory : 0) + (l ? PriorLog : 0) + (p ? PriorSpot : 0);
        string src = l ? "log" : p ? "spot" : h ? "history" : "scp";
        return (prior, src);
    }

    /// <summary>
    /// Il nominativo più probabile per il testo <paramref name="decoded"/> del decodificatore nel modo indicato.
    /// <paramref name="charConfidence"/> (facoltativo, uno per carattere, 0..1): confidenza del decodificatore su
    /// ciascun carattere (es. DeepRTTY); un carattere incerto costa meno da correggere.
    /// </summary>
    public CallResolution Resolve(string decoded, ConfusionMode mode, IReadOnlyList<float>? charConfidence = null)
        => Resolve(new[] { decoded ?? "" }, mode, charConfidence == null ? null : new[] { charConfidence });

    /// <summary>
    /// Come sopra con più copie dello stesso nominativo (es. «DL1A8C DLIABC» ricevuti nello stesso passaggio): gli
    /// errori di ciascuna copia si sommano, così due copie sporche in punti diversi indicano insieme il nominativo giusto.
    /// Il testo di riferimento (<see cref="CallResolution.Decoded"/>) è la copia più frequente (a parità, l'ultima).
    /// </summary>
    public CallResolution Resolve(IReadOnlyList<string> copies, ConfusionMode mode, IReadOnlyList<IReadOnlyList<float>?>? charConfidence = null)
    {
        var obs = new List<(string Text, IReadOnlyList<float>? Conf)>();
        for (int i = 0; i < copies.Count; i++)
        {
            var t = (copies[i] ?? "").Trim().ToUpperInvariant();
            // un prosegno decodificato dentro il nominativo («N<KA>6Z»): un carattere non riconosciuto
            if (t.Contains('<')) t = System.Text.RegularExpressions.Regex.Replace(t, "<[^>]*>?", "*");
            if (t.Length < 3 || t.Length > 14) continue;
            var cf = charConfidence != null && i < charConfidence.Count ? charConfidence[i] : null;
            if (cf != null && cf.Count != t.Length) cf = null;
            obs.Add((t, cf));
        }
        string d = obs.Count == 0 ? (copies.LastOrDefault() ?? "").Trim().ToUpperInvariant()
            : obs.GroupBy(o => o.Text).OrderByDescending(g => g.Count()).ThenByDescending(g => obs.FindLastIndex(o => o.Text == g.Key)).First().Key;
        var none = new CallResolution(d, d, 0, false, "", Array.Empty<CallAlternative>(), true);
        if (obs.Count == 0) return none;

        // ogni copia diversa (di forma valida, o già in un elenco) è a sua volta un'ipotesi
        var hyp = new Dictionary<string, (double Score, string Source)>(StringComparer.Ordinal);
        double CostAll(string cand)
        {
            double sum = 0;
            foreach (var (t, cf) in obs)
            {
                if (t == cand) continue;
                // una copia rovinata (troppo lontana) costa al massimo OutlierCost per tutte le ipotesi: non decide niente
                double c = !Near(t, cand, mode) ? OutlierCost : Math.Min(OutlierCost, Cost(t, cand, mode, cf) * ErrorScale);
                sum += c;
            }
            return sum;
        }
        // parole incollate al nominativo (spazio perso): «IK2AITTEST», «CQIK2AIT», «OM6JKTNOM6JKT»
        var glued = new Dictionary<string, string>(StringComparer.Ordinal);   // nominativo staccato → copia
        foreach (var t in obs.Select(o => o.Text).Distinct())
            foreach (var x in Unglue(t))
                if ((Known(x) != null || IsCallFormat(x)) && !glued.ContainsKey(x)) glued[x] = t;
        foreach (var t in obs.Select(o => o.Text).Distinct())
        {
            if (glued.ContainsValue(t)) continue;   // la copia con una parola incollata non è un nominativo nuovo
            var kn = Known(t);
            if (kn == null && !IsCallFormat(t)) continue;
            double cost = CostAll(t);
            hyp[t] = kn is { } k ? (k.Prior - cost, k.Source) : (-NewPenalty - cost, "nuovo");
        }
        foreach (var (x, t) in glued)
        {
            if (hyp.ContainsKey(x)) continue;
            double cost = obs.Sum(o => o.Text == t ? GlueCost : o.Text == x ? 0 : Math.Min(OutlierCost, Near(o.Text, x, mode) ? Cost(o.Text, x, mode, o.Conf) * ErrorScale : OutlierCost));
            var kn = Known(x);
            hyp[x] = kn is { } k ? (k.Prior - cost, k.Source) : (-NewPenalty - cost, "nuovo");
        }
        var seen = new HashSet<string>(StringComparer.Ordinal);
        void Consider(string cand, string near, bool checkedNear)
        {
            if (hyp.ContainsKey(cand) || !seen.Add(cand)) return;
            if (!checkedNear && !Near(near, cand, mode)) return;
            var kn = Known(cand);
            if (kn == null) return;
            if (Cost(near, cand, mode, null) * ErrorScale > MaxCost) return;
            double cost = CostAll(cand);
            hyp[cand] = (kn.Value.Prior - cost, kn.Value.Source);
        }
        foreach (var near in obs.Select(o => o.Text).Distinct())
        {
            {
                int me = near.Length <= 4 ? 1 : 2;
                for (int len = Math.Max(3, near.Length - me); len <= near.Length + me; len++)
                {
                    if (Scp != null) foreach (var c in Scp.CallsOfLength(len)) Consider(c, near, false);
                    if (History != null) foreach (var c in History.CallsOfLength(len)) Consider(c, near, false);
                }
            }
            if (LogCalls is { } lc) foreach (var c in lc) Consider(c, near, false);
            if (SpotCalls is { } sc) foreach (var c in sc) Consider(c, near, false);
        }

        if (hyp.Count == 0) return none;
        double max = Math.Max(hyp.Values.Max(h => h.Score), -OtherPenalty);
        double z = Math.Exp(-OtherPenalty - max);
        foreach (var h in hyp.Values) z += Math.Exp(h.Score - max);
        double P(double score) => Math.Exp(score - max) / z;
        var ranked = hyp.OrderByDescending(h => h.Value.Score).ThenBy(h => h.Key, StringComparer.Ordinal).ToList();
        var best = ranked[0];

        // con più copie diverse il riferimento è la copia che spiega meglio le altre (es. quella che è in un elenco)
        var bestCopy = obs.Select(o => o.Text).Distinct().Where(hyp.ContainsKey).OrderByDescending(t => hyp[t].Score).FirstOrDefault();
        if (bestCopy != null) d = bestCopy;
        string chosen;
        // il margine protegge un nominativo letto con costanza; se le copie non sono d'accordo vince il più probabile
        bool solid = obs.Count(o => o.Text == d) * 2 > obs.Count;
        if (hyp.TryGetValue(d, out var self) && solid)
        {
            double margin = self.Source != "nuovo" ? MarginKnown : best.Value.Source is "log" or "spot" ? MarginNewListed : MarginNew;
            chosen = best.Key != d && best.Value.Score - self.Score >= margin && P(best.Value.Score) >= MinAccept ? best.Key : d;
        }
        else chosen = P(best.Value.Score) >= MinAccept ? best.Key : hyp.ContainsKey(d) ? d : "";

        var alts = ranked.Where(h => h.Key != chosen).Take(3).Select(h => new CallAlternative(h.Key, P(h.Value.Score), h.Value.Source)).ToList();
        if (chosen.Length == 0) return none with { Alternatives = alts };
        var ch = hyp[chosen];
        double conf = P(ch.Score);
        // incerto: stazione nuova (in nessun elenco), correzione poco sicura, oppure nominativo dell'elenco lasciato
        // com'era con un'alternativa almeno altrettanto probabile (es. una in band map a un punto di distanza)
        bool unsure = ch.Source == "nuovo" || (chosen != d ? conf < UncertainBelow : alts.Count > 0 && alts[0].Probability >= conf);
        return new CallResolution(d, chosen, conf, chosen != d, ch.Source, alts, unsure);
    }

    // ------------------------------------------------------------------ distanza tra testo e candidato

    /// <summary>Parole che il decodificatore attacca al nominativo quando perde lo spazio.</summary>
    static readonly string[] GlueWords = { "TEST", "CQ", "TU", "DE", "QRZ", "599", "5NN", "QRV", "TNX", "NR" };
    const double GlueCost = 0.3;

    /// <summary>Nominativi possibili dentro una copia con parole incollate: X+TEST, CQ+X, X+…+X.</summary>
    static IEnumerable<string> Unglue(string t)
    {
        if (t.Length < 6) yield break;
        foreach (var g in GlueWords)
        {
            if (t.Length - g.Length >= 3 && t.EndsWith(g, StringComparison.Ordinal)) yield return t[..^g.Length];
            if (t.Length - g.Length >= 3 && t.StartsWith(g, StringComparison.Ordinal)) yield return t[g.Length..];
        }
        // ripetuto senza spazio: «OM6JKTNOM6JKT», «DL1ABCDL1ABC»
        for (int k = 3; 2 * k <= t.Length; k++)
            if (t.Length - 2 * k <= 2 && t.EndsWith(t[..k], StringComparison.Ordinal)) yield return t[..k];
    }

    /// <summary>Distanza di edit (caratteri) al massimo <paramref name="k"/>: filtro veloce dei candidati.</summary>
    static bool WithinEdit(string a, string b, int k)
    {
        int n = a.Length, m = b.Length;
        if (Math.Abs(n - m) > k) return false;
        Span<int> prev = stackalloc int[m + 1], cur = stackalloc int[m + 1];
        for (int j = 0; j <= m; j++) prev[j] = j;
        for (int i = 1; i <= n; i++)
        {
            cur[0] = i;
            int rowMin = cur[0];
            for (int j = 1; j <= m; j++)
            {
                int v = Math.Min(Math.Min(prev[j] + 1, cur[j - 1] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
                cur[j] = v;
                if (v < rowMin) rowMin = v;
            }
            if (rowMin > k) return false;
            var t = prev; prev = cur; cur = t;
        }
        return prev[m] <= k;
    }

    /// <summary>Filtro veloce: il candidato è abbastanza vicino al testo da valere il calcolo del costo.</summary>
    static bool Near(string text, string cand, ConfusionMode mode)
    {
        int me = text.Length <= 4 ? 1 : 2;
        return Math.Abs(cand.Length - text.Length) <= me && WithinEdit(text, cand, me);
    }

    /// <summary>
    /// Costo (log naturale, ≥ 0) per ricevere <paramref name="decoded"/> quando era trasmesso <paramref name="cand"/>:
    /// allineamento per caratteri con sostituzioni, caratteri persi o in più e (CW) caratteri spezzati o fusi.
    /// </summary>
    public static double Cost(string decoded, string cand, ConfusionMode mode, IReadOnlyList<float>? charConfidence = null)
    {
        int n = decoded.Length, m = cand.Length;
        var D = new double[n + 1, m + 1];
        double Scale(int i) => charConfidence == null ? 1 : 0.3 + 0.7 * Math.Clamp(charConfidence[i], 0f, 1f);
        D[0, 0] = 0;
        for (int i = 1; i <= n; i++) D[i, 0] = D[i - 1, 0] + Ins(decoded[i - 1], mode, i == 1 || i == n) * Scale(i - 1);
        for (int j = 1; j <= m; j++) D[0, j] = D[0, j - 1] + Del(cand[j - 1], mode, j == 1 || j == m);
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
            {
                char a = decoded[i - 1], b = cand[j - 1];
                double v = D[i - 1, j - 1] + (a == b ? 0 : Sub(a, b, mode) * Scale(i - 1));
                v = Math.Min(v, D[i - 1, j] + Ins(a, mode, i == 1 || i == n) * Scale(i - 1));
                v = Math.Min(v, D[i, j - 1] + Del(b, mode, j == 1 || j == m));
                if (mode == ConfusionMode.CW)
                {
                    // un carattere spezzato in due (pausa troppo lunga dentro il carattere: W → AT, P → AN)
                    if (i >= 2) v = Math.Min(v, D[i - 2, j - 1] + SplitCost + MorseDist(MorseOrNull(decoded[i - 2]) + MorseOrNull(a), MorseOrNull(b)));
                    // due caratteri fusi in uno (pausa tra i caratteri troppo corta: ET → A, TE → N)
                    if (j >= 2) v = Math.Min(v, D[i - 1, j - 2] + SplitCost + MorseDist(MorseOrNull(a), MorseOrNull(cand[j - 2]) + MorseOrNull(b)));
                }
                D[i, j] = v;
            }
        return D[n, m];
    }

    const double SplitCost = 0.8;

    static string MorseOrNull(char c) => Confusion.MorseOf(c) ?? "#";

    static double Sub(char a, char b, ConfusionMode mode)
    {
        if (mode == ConfusionMode.CW)
        {
            var ma = Confusion.MorseOf(a); var mb = Confusion.MorseOf(b);
            if (ma == null || mb == null) return a is '*' or '?' ? 1.0 : 3.5;   // «*» = carattere non riconosciuto
            return Math.Min(3.5, MorseDist(ma, mb));
        }
        if (mode == ConfusionMode.RTTY)
        {
            int ca = Ita2(a), cb = Ita2(b);
            if (ca < 0 || cb < 0) return a is '*' or '?' ? 1.5 : 4.5;
            if (ca == cb) return 0.5;                       // stesso codice: cambio lettere/cifre perso
            int h = PopCount(ca ^ cb);
            return h == 1 ? 1.5 : h == 2 ? 3.0 : 4.5;
        }
        return 4.0 * (1 - Confusion.Substitution(a, b, mode)) + 0.5;
    }

    /// <summary>Carattere in più nel testo decodificato (in CW soprattutto E e T: rumore preso per un punto o una linea).</summary>
    static double Ins(char a, ConfusionMode mode, bool edge)
    {
        if (mode == ConfusionMode.CW)
        {
            double w = a switch { 'E' or 'T' => 1.0, 'I' or 'A' or 'N' or 'M' => 1.8, _ => 3.0 };
            return edge ? w * 0.8 : w;
        }
        return edge ? 2.0 : 2.5;
    }

    /// <summary>Carattere perso (QSB, sincronismo RTTY perso).</summary>
    static double Del(char b, ConfusionMode mode, bool edge)
    {
        if (mode == ConfusionMode.CW) return (b is 'E' or 'T' ? 1.5 : 2.5) * (edge ? 0.8 : 1);
        return edge ? 2.0 : 2.5;
    }

    /// <summary>Distanza tra due sequenze di punti e linee: linea↔punto 1, punto in più o in meno 0,8, linea 1.</summary>
    static double MorseDist(string s, string t)
    {
        if (s == t) return 0;
        if (s.Contains('#') || t.Contains('#')) return 3.5;
        int n = s.Length, m = t.Length;
        Span<double> prev = stackalloc double[m + 1], cur = stackalloc double[m + 1];
        prev[0] = 0;
        for (int j = 1; j <= m; j++) prev[j] = prev[j - 1] + El(t[j - 1]);
        for (int i = 1; i <= n; i++)
        {
            cur[0] = prev[0] + El(s[i - 1]);
            for (int j = 1; j <= m; j++)
                cur[j] = Math.Min(Math.Min(prev[j] + El(s[i - 1]), cur[j - 1] + El(t[j - 1])), prev[j - 1] + (s[i - 1] == t[j - 1] ? 0 : 1.0));
            var tmp = prev; prev = cur; cur = tmp;
        }
        return prev[m];
    }

    static double El(char e) => e == '.' ? 0.8 : 1.0;

    // ITA2 completo (anche la punteggiatura del registro cifre: un nominativo col cambio perso arriva come «DL1-?:»)
    const string Ltrs = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\0MXV\0", Figs = "\03\n- '87\r$4',!:(5\")2#6019?&\0./;\0";
    static int Ita2(char c)
    {
        if (c is '\0' or ' ' or '\n' or '\r') return -1;
        int i = Ltrs.IndexOf(c);
        return i >= 0 ? i : Figs.IndexOf(c);
    }

    static int PopCount(int x) { int n = 0; while (x != 0) { n += x & 1; x >>= 1; } return n; }
}
