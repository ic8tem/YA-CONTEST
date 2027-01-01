// YA-CONTEST — GPL-3.0-or-later
// QTC del WAE (regolamento DARC, §7 e §12): chi può mandarli a chi, quanti ne restano con una stazione, e i QTC da
// rivedere prima di mandare il log (File › Verifica del regolamento): ora fuori dal contest, nominativo non in
// MASTER.SCP, serie incompleta, numerazione delle serie saltata o ripetuta, più di 10 QTC con la stessa stazione.
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class QtcRules
{
    /// <summary>Continente della stazione da cty.dat ("" se sconosciuto).</summary>
    public static string ContinentOf(ScoringEngine e, string call)
    {
        if (string.IsNullOrWhiteSpace(call)) return "";
        var m = e.Cty?.Lookup(call.Trim().ToUpperInvariant());
        if (m == null) return "";
        // paesi solo-WAE (lista WAE del regolamento): IG9/IH9, IT9, GM/s, JW/b, 4U1V e TA1 sono Europa anche se cty.dat dice altro
        return WaeOnlyEu.Contains(m.Entity.MainPrefix) ? "EU" : m.Continent;
    }

    static readonly HashSet<string> WaeOnlyEu = new(StringComparer.OrdinalIgnoreCase) { "IG9", "IT9", "GM/s", "JW/b", "4U1V", "TA1" };

    static string MyContinent(ScoringEngine e) => e.Me.Continent is { Length: > 0 } c ? c : ContinentOf(e, e.Me.Call);

    /// <summary>
    /// Se con <paramref name="hisCall"/> si possono ricevere e/o mandare QTC. WAE CW e SSB (euFromDx): solo dagli
    /// extraeuropei agli europei. WAE RTTY (anyOtherContinent): «Only QTC traffic must be performed between different
    /// continents», e ognuno può mandarli e riceverli. Continente sconosciuto (manca cty.dat): non si esclude niente.
    /// </summary>
    public static (bool Receive, bool Send) Allowed(ScoringEngine e, string hisCall)
    {
        var r = e.Def.Qtc;
        if (r == null || !r.Enabled) return (false, false);
        string my = MyContinent(e), his = ContinentOf(e, hisCall);
        if (my.Length == 0 || his.Length == 0) return (true, true);
        if (r.Direction.Equals("anyOtherContinent", StringComparison.OrdinalIgnoreCase))
            return my != his ? (true, true) : (false, false);
        bool myEu = my == "EU", hisEu = his == "EU";
        return (myEu && !hisEu, !myEu && hisEu);
    }

    /// <summary>Se la mia stazione, in questo contest, può ricevere e mandare QTC (a chiunque): un europeo nel WAE CW/SSB riceve soltanto.</summary>
    public static (bool Receive, bool Send) Possible(ScoringEngine e)
    {
        var r = e.Def.Qtc;
        if (r == null || !r.Enabled) return (false, false);
        var my = MyContinent(e);
        if (my.Length == 0 || r.Direction.Equals("anyOtherContinent", StringComparison.OrdinalIgnoreCase)) return (true, true);
        return my == "EU" ? (true, false) : (false, true);
    }

    /// <summary>Spiegazione della regola sulla direzione dei QTC, per gli avvisi.</summary>
    public static string DirectionText(QtcRule r) => r.Direction.Equals("anyOtherContinent", StringComparison.OrdinalIgnoreCase)
        ? "nel WAE RTTY i QTC si scambiano solo tra stazioni di continenti diversi"
        : "nel WAE CW/SSB i QTC vanno solo dalle stazioni extraeuropee a quelle europee";

    internal static string Norm(string c) => (c ?? "").Trim().ToUpperInvariant();

    /// <summary>QTC già ricevuti da <paramref name="call"/> e già mandati a lui.</summary>
    public static (int Received, int Sent) CountWith(IEnumerable<Qtc> qtcs, string call)
    {
        call = Norm(call);
        int rx = 0, tx = 0;
        foreach (var q in qtcs)
        {
            if (q.Sent) { if (Norm(q.ReceiverCall) == call) tx++; }
            else if (Norm(q.SenderCall) == call) rx++;
        }
        return (rx, tx);
    }

    /// <summary>Riga per la riga di inserimento: «QTC: 7 ricevuti, 3 ancora possibili»; "" se con questa stazione non si scambiano QTC.</summary>
    public static string EntryLine(ScoringEngine e, IEnumerable<Qtc> qtcs, string call)
    {
        var r = e.Def.Qtc;
        if (r == null || !r.Enabled || Norm(call).Length < 3) return "";
        var (canRx, canTx) = Allowed(e, call);
        var (rx, tx) = CountWith(qtcs, call);
        if (!canRx && !canTx && rx + tx == 0) return "";
        int left = Math.Max(0, r.MaxPerStation - rx - tx);
        var parts = new List<string>();
        if (canRx || rx > 0 || !canTx) parts.Add($"{rx} ricevut{(rx == 1 ? "o" : "i")}");
        if (canTx || tx > 0) parts.Add($"{tx} inviat{(tx == 1 ? "o" : "i")}");
        parts.Add(left == 0 ? "nessuno ancora possibile" : $"{left} ancora possibil{(left == 1 ? "e" : "i")}");
        return "QTC: " + string.Join(", ", parts);
    }

    /// <summary>QTC che si possono ancora scambiare con la stazione (0 se il regolamento non li ammette con lei).</summary>
    public static int Remaining(ScoringEngine e, IEnumerable<Qtc> qtcs, string call)
    {
        var r = e.Def.Qtc;
        if (r == null || !r.Enabled || Norm(call).Length < 3) return 0;
        var (canRx, canTx) = Allowed(e, call);
        if (!canRx && !canTx) return 0;
        var (rx, tx) = CountWith(qtcs, call);
        return Math.Max(0, r.MaxPerStation - rx - tx);
    }

    // Riga QTC nel testo ricevuto: «1234 DL1ABC 567», «1234/DL1ABC/567», «1234-DL1ABC-567», spazi in più. Il formato
    // esatto delle righe che mandano gli altri programmi (N1MM…) si può adattare qui senza toccare il resto.
    // Il separatore è lo stesso prima e dopo il nominativo: così «0343/IU7WO/7» non diventa IU7WO/7 e «0635-OK5FUO/4-43» resta OK5FUO/4.
    static readonly Regex LineRx = new(@"(?<![0-9A-Z])(?<t>\d{3,4})(?:[ \t]+(?<c>CALL)[ \t]+(?<n>\d{1,4})(?![0-9A-Z/\-])|[ \t]*-[ \t]*(?<c>CALL)[ \t]*-[ \t]*(?<n>\d{1,4})(?![0-9A-Z])|[ \t]*/[ \t]*(?<c>CALL)[ \t]*/[ \t]*(?<n>\d{1,4})(?![0-9A-Z]))"
        .Replace("CALL", "[A-Z0-9]+(?:/[A-Z0-9]+)*"), RegexOptions.Compiled);
    static readonly Regex Before599Rx = new(@"(?<![0-9A-Z])599[ \t\-]+$", RegexOptions.Compiled);
    static readonly Regex HeaderRx = new(@"\bQTC\s*:?\s*(\d{1,4})\s*/\s*(\d{1,2})\b", RegexOptions.Compiled);

    /// <summary>Prima riga QTC (ora hhmm, nominativo, numero) trovata nel testo; l'ora di 3 cifre prende lo zero davanti. Null se non c'è.</summary>
    public static (string Time, string Call, string Nr)? ParseLine(string text)
    {
        foreach (var l in ParseLines(text)) return l;
        return null;
    }

    static readonly Regex HeaderCutRx = new(@"\bQTC\s*:?\s*\d{1,4}\s*/\s*\d{1,2}(\s+\d{1,4}\s*/\s*\d{1,2})?", RegexOptions.Compiled);

    /// <summary>Tutte le righe QTC del testo, anche più d'una di seguito; l'intestazione «QTC 3/10 3/10» non conta come riga.</summary>
    public static IEnumerable<(string Time, string Call, string Nr)> ParseLines(string text) => ParseLinesAt(text).Select(x => x.Line);

    /// <summary>Come <see cref="ParseLines"/>, con il posto di ogni riga nel testo.</summary>
    public static IEnumerable<((string Time, string Call, string Nr) Line, int Start, int End)> ParseLinesAt(string text)
    {
        var t = HeaderCutRx.Replace((text ?? "").ToUpperInvariant(), m => new string(' ', m.Length));
        // scartata una lettura si riparte dal carattere dopo: la riga buona può cominciare lì dentro
        Match m; int pos = 0;
        for (; pos <= t.Length && (m = LineRx.Match(t, pos)).Success;)
        {
            pos = m.Index + 1;
            string tm = m.Groups["t"].Value.PadLeft(4, '0'), call = m.Groups["c"].Value, nr = m.Groups["n"].Value;
            if (nr == "599" && Before599Rx.IsMatch(t[..m.Index])) continue;   // «599 009 CE8SH 599 004»: scambi di due stazioni
            if (int.Parse(tm[..2], CultureInfo.InvariantCulture) > 23 || int.Parse(tm[2..], CultureInfo.InvariantCulture) > 59) continue;
            if (!call.Any(char.IsLetter) || !call.Any(char.IsDigit) || call.Length < 3) continue;
            yield return ((tm, call, nr), m.Index, m.Index + m.Length);
            pos = m.Index + m.Length;
        }
    }

    /// <summary>Intestazione «QTC 3/10» nel testo ricevuto → (serie, righe), null se non c'è.</summary>
    public static (int Serial, int Count)? ParseHeader(string text)
    {
        var m = HeaderRx.Match((text ?? "").ToUpperInvariant());
        return m.Success ? (int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)) : null;
    }

    /// <summary>QSO del log non ancora passati come QTC (doppi esclusi), in ordine di tempo: la coda da mandare.</summary>
    public static List<Qso> Pending(ScoringEngine e, IEnumerable<Qso> log, IEnumerable<Qtc> qtcs)
    {
        log = log as IReadOnlyCollection<Qso> ?? log.ToList();
        var sent = qtcs.Where(q => q.Sent).ToList();
        // un QSO corretto dopo averlo mandato resta mandato: un secondo QTC dello stesso QSO non vale
        var link = sent.Count > 0 ? new QtcLink(log) : null;
        var linked = sent.Select(t => link!.QsoOf(t)).Where(q => q != null).ToHashSet();
        var done = sent.Select(q => Norm(q.QsoCall) + "|" + (q.QsoTime ?? "").Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return log.Where(q => q.Counts && Norm(q.Call).Length > 0 && !linked.Contains(q) && !done.Contains(Norm(q.Call) + "|" + q.TimeUtc.ToString("HHmm", CultureInfo.InvariantCulture)))
                  .OrderBy(q => q.TimeUtc).ToList();
    }

    /// <summary>Prossima serie da mandare a <paramref name="to"/>: fino a 10 QSO della coda, mai i suoi stessi QSO, entro il
    /// massimo che resta con lui; vuota se il regolamento non ammette di mandargli QTC.</summary>
    public static List<Qso> NextSendBlock(ScoringEngine e, IEnumerable<Qso> log, IEnumerable<Qtc> qtcs, string to)
    {
        var list = qtcs as IReadOnlyCollection<Qtc> ?? qtcs.ToList();
        to = Norm(to);
        if (to.Length < 3 || !Allowed(e, to).Send) return new();
        int left = Math.Min(10, Remaining(e, list, to));
        return Pending(e, log, list).Where(q => Norm(q.Call) != to && CtyDat.EffectiveCall(Norm(q.Call)) != CtyDat.EffectiveCall(to)).Take(left).ToList();
    }

    /// <summary>
    /// A chi si può mandare adesso una serie: prima <paramref name="current"/> (il nominativo nel campo), poi le stazioni del log
    /// dalla più recente. "" se il regolamento non ammette nessuna o il limite è raggiunto con tutte.
    /// </summary>
    public static string SuggestReceiver(ScoringEngine e, IReadOnlyCollection<Qso> log, IReadOnlyCollection<Qtc> qtcs, string current)
    {
        foreach (var c in new[] { Norm(current) }.Concat(log.Where(q => q.Counts).OrderByDescending(q => q.TimeUtc).Select(q => Norm(q.Call))).Distinct())
            if (c.Length >= 3 && NextSendBlock(e, log, qtcs, c).Count > 0) return c;
        return "";
    }

    /// <summary>Stazione con cui si è scambiato il QTC.</summary>
    public static string OtherOf(Qtc t) => t.Sent ? t.ReceiverCall : t.SenderCall;

    /// <summary>QTC di un file che nel log non ci sono ancora (stessa stazione, serie e riga; 0266 = 266).</summary>
    public static List<Qtc> NotYetIn(IEnumerable<Qtc> have, IEnumerable<Qtc> incoming)
    {
        static string Key(Qtc t) => string.Join("|", t.Sent, Norm(OtherOf(t)), (t.Group ?? "").Trim(), (t.QsoTime ?? "").Trim().PadLeft(4, '0'), Norm(t.QsoCall), (t.QsoNr ?? "").Trim().TrimStart('0'));
        var known = have.Select(Key).ToHashSet();
        return incoming.Where(t => known.Add(Key(t))).ToList();
    }

    /// <summary>Testo da trasmettere per una serie: «QTC 3/10 3/10 1234 DL1ABC 567 …». In RTTY (<paramref name="newLines"/>) «QTC 3/10 QTC 3/10» e poi
    /// ogni QTC a capo, su una riga sua coi trattini: «1234-DL1ABC-567». {CR} è l'a capo delle macro.</summary>
    public static string SendText(string group, IEnumerable<(string Time, string Call, string Nr)> lines, bool newLines = false)
    {
        var sep = newLines ? "{CR}" : " ";
        return SendHeader(group, newLines) + sep + string.Join(sep, lines.Select(l => SendLine(l, newLines)));
    }

    /// <summary>Due letture dello stesso QTC: uguali, o con un solo dato diverso per un errore di copia («0021 BM6DX 014» e «0021 DM6DX 014»).
    /// Due nominativi davvero diversi nello stesso minuto con lo stesso numero restano due QTC.</summary>
    public static bool SameQtc((string Time, string Call, string Nr) a, (string Time, string Call, string Nr) b)
    {
        static string N(string n) => n.TrimStart('0');
        bool t = a.Time == b.Time, c = a.Call == b.Call, n = N(a.Nr) == N(b.Nr);
        return c && (t || n) || t && n && Near(a.Call, b.Call);
    }

    /// <summary>Un solo carattere cambiato, mancante o in più.</summary>
    static bool Near(string a, string b)
    {
        if (a.Length > b.Length) (a, b) = (b, a);
        if (b.Length - a.Length > 1) return false;
        int i = 0; while (i < a.Length && a[i] == b[i]) i++;
        return a.Length == b.Length ? a[(Math.Min(i, a.Length - 1) + 1)..] == b[(Math.Min(i, b.Length - 1) + 1)..] : a[i..] == b[(i + 1)..];
    }

    public static string SendHeader(string group, bool rtty) => rtty ? $"QTC {group} QTC {group}" : $"QTC {group} {group}";
    public static string SendLine((string Time, string Call, string Nr) l, bool rtty) => rtty ? $"{l.Time}-{l.Call}-{l.Nr}" : $"{l.Time} {l.Call} {l.Nr}";

    /// <summary>Serie «n/m» → (n, m), null se scritta male.</summary>
    public static (int Serial, int Count)? ParseGroup(string group)
    {
        var m = Regex.Match(group ?? "", @"^\s*(\d{1,4})\s*/\s*(\d{1,2})\s*$");
        return m.Success ? (int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)) : null;
    }

    /// <summary>Prossimo numero delle proprie serie mandate (le serie si numerano da 1 per stazione che le manda).</summary>
    public static int NextSentSerial(IEnumerable<Qtc> qtcs) =>
        qtcs.Where(q => q.Sent).Select(q => ParseGroup(q.Group)?.Serial ?? 0).DefaultIfEmpty(0).Max() + 1;

    /// <summary>Le righe di una stessa serie: stessa direzione, stessa stazione, stesso gruppo, a non più di 3 minuti l'una dall'altra (in CW una serie dura anche 4-5 minuti).</summary>
    public static List<List<Qtc>> Blocks(IEnumerable<Qtc> qtcs)
    {
        var res = new List<List<Qtc>>();
        var open = new Dictionary<string, List<Qtc>>();
        foreach (var q in qtcs.OrderBy(q => q.TimeUtc).ThenBy(q => q.Id))
        {
            var key = $"{q.Sent}|{Norm(q.Sent ? q.ReceiverCall : q.SenderCall)}|{(q.Group ?? "").Trim()}";
            if (open.TryGetValue(key, out var b) && (q.TimeUtc - b[^1].TimeUtc).TotalMinutes <= 3) { b.Add(q); continue; }
            b = new List<Qtc> { q };
            open[key] = b; res.Add(b);
        }
        return res;
    }
}

/// <summary>Una serie di QTC da rivedere, con i motivi (già in italiano).</summary>
public sealed record RiskyQtc(IReadOnlyList<Qtc> Block, IReadOnlyList<string> Reasons)
{
    public Qtc First => Block[0];
    /// <summary>Stazione con cui si è scambiata la serie.</summary>
    public string Other => First.Sent ? First.ReceiverCall : First.SenderCall;
    public string ReasonText => string.Join(" · ", Reasons);
}

public static class RiskyQtcs
{
    /// <summary>
    /// Serie di QTC da rivedere, in ordine di tempo. <paramref name="inScp"/>: il nominativo è in MASTER.SCP (null = non
    /// caricato: il controllo dei nominativi si salta). <paramref name="startUtc"/>: inizio del contest scelto dall'operatore;
    /// null = stimato dall'ora d'inizio della definizione e dal primo QSO.
    /// </summary>
    public static List<RiskyQtc> Find(ScoringEngine engine, IReadOnlyList<Qso> log, IReadOnlyList<Qtc> qtcs,
        Func<string, bool>? inScp, DateTime? startUtc = null)
    {
        var res = new List<RiskyQtc>();
        if (qtcs.Count == 0) return res;
        var def = engine.Def;
        int max = def.Qtc?.MaxPerStation ?? 10;

        // periodo del contest
        DateTime? from = null, to = null;
        var lim = TimeLimits.For(def, "");
        if (lim.DurationHours > 0)
        {
            var first = log.Count > 0 ? log.Min(q => q.TimeUtc) : qtcs.Min(q => q.TimeUtc);
            from = startUtc ?? lim.GuessStart(first, first);
            to = from.Value.AddHours(lim.DurationHours);
        }

        var scpCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        bool Known(string c) { if (!scpCache.TryGetValue(c, out var k)) scpCache[c] = k = RiskyQsos.InScp(c, inScp!); return k; }

        var perStation = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var sentSerials = new Dictionary<int, DateTime>();
        int lastSent = 0;
        var rxSerials = new Dictionary<string, Dictionary<int, DateTime>>(StringComparer.OrdinalIgnoreCase);
        var rxLast = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var sentQsos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var allowedCache = new Dictionary<string, (bool Receive, bool Send)>(StringComparer.OrdinalIgnoreCase);

        var link = new QtcLink(log);
        foreach (var b in QtcRules.Blocks(qtcs))
        {
            var reasons = new List<string>();
            var q0 = b[0];
            bool sent = q0.Sent;
            var other = (sent ? q0.ReceiverCall : q0.SenderCall).Trim().ToUpperInvariant();

            if (from is DateTime f && to is DateTime t && (q0.TimeUtc < f || q0.TimeUtc >= t))
                reasons.Add($"ora {q0.TimeUtc:dd HH:mm} fuori dal contest ({f:dd HH:mm}–{t:dd HH:mm} UTC)");

            if (def.Qtc != null && other.Length > 0)
            {
                if (!allowedCache.TryGetValue(other, out var al)) allowedCache[other] = al = QtcRules.Allowed(engine, other);
                if (sent ? !al.Send : !al.Receive) reasons.Add($"{(sent ? "mandati a" : "ricevuti da")} {other}: {QtcRules.DirectionText(def.Qtc)}");
            }

            // serie «n/m» e righe davvero registrate
            var g = QtcRules.ParseGroup(q0.Group);
            if (g == null) reasons.Add($"serie «{q0.Group}» scritta male (serve numero/righe, es. 3/10)");
            else
            {
                var (n, m) = g.Value;
                if (m < 1 || m > 10) reasons.Add($"serie {n}/{m}: una serie ha da 1 a 10 QTC");
                if (b.Count < m) reasons.Add($"serie {n}/{m} incompleta: {b.Count} righe su {m}");
                else if (b.Count > m) reasons.Add($"serie {n}/{m} con {b.Count} righe (più di {m})");
                if (sent)
                {
                    if (sentSerials.TryGetValue(n, out var when)) reasons.Add($"numero di serie {n} già usato alle {when:dd HH:mm}");
                    else if (n != lastSent + 1)
                        reasons.Add(n > lastSent + 1 ? $"numerazione saltata: serie {n} dopo la {lastSent}" : $"numerazione all'indietro: serie {n} dopo la {lastSent}");
                    sentSerials.TryAdd(n, q0.TimeUtc);
                    lastSent = Math.Max(lastSent, n);
                }
                else if (other.Length > 0)
                {
                    if (!rxSerials.TryGetValue(other, out var seen)) rxSerials[other] = seen = new Dictionary<int, DateTime>();
                    if (seen.TryGetValue(n, out var when)) reasons.Add($"serie {n} di {other} già ricevuta alle {when:dd HH:mm}");
                    else if (rxLast.TryGetValue(other, out var prev) && n < prev) reasons.Add($"numerazione all'indietro: serie {n} di {other} dopo la {prev}");
                    seen.TryAdd(n, q0.TimeUtc);
                    rxLast[other] = Math.Max(rxLast.GetValueOrDefault(other), n);
                }
            }

            // limite per stazione (mandati più ricevuti)
            if (other.Length > 0)
            {
                int before = perStation.GetValueOrDefault(other);
                int after = before + b.Count;
                perStation[other] = after;
                if (after > max) reasons.Add($"con {other} {after} QTC: oltre il massimo di {max} per stazione");
            }

            // righe
            for (int i = 0; i < b.Count; i++)
            {
                var l = b[i];
                var c = (l.QsoCall ?? "").Trim().ToUpperInvariant();
                var tm = (l.QsoTime ?? "").Trim();
                bool okTime = tm.Length == 4 && tm.All(char.IsDigit) && int.Parse(tm[..2], CultureInfo.InvariantCulture) < 24 && int.Parse(tm[2..], CultureInfo.InvariantCulture) < 60;
                var miss = new List<string>();
                if (!okTime) miss.Add(tm.Length == 0 ? "manca l'ora" : $"ora «{tm}» non valida");
                if (c.Length == 0) miss.Add("manca il nominativo");
                if ((l.QsoNr ?? "").Trim().Length == 0) miss.Add("manca il numero");
                if (miss.Count > 0) reasons.Add($"riga {i + 1}: {string.Join(", ", miss)}");
                if (c.Length == 0) continue;
                if (c == QtcRules.Norm(l.ReceiverCall)) reasons.Add($"riga {i + 1}: {c} è la stazione che riceve il QTC (non si riporta un QSO alla stazione stessa)");
                if (!sent && inScp != null && !Known(c)) reasons.Add($"riga {i + 1}: {c} non in MASTER.SCP");
                if (sent && okTime && !sentQsos.Add(c + "|" + tm)) reasons.Add($"riga {i + 1}: il QSO {tm} {c} è già stato mandato come QTC");
                if (link.Difference(engine, l) is { } diff) reasons.Add($"riga {i + 1}: {diff}");
            }
            if (reasons.Count > 0) res.Add(new RiskyQtc(b, reasons));
        }
        return res;
    }
}
