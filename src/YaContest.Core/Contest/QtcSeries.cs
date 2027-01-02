// YA-CONTEST — GPL-3.0-or-later
// Serie di QTC: un solo controllo per il riquadro (Ctrl+Z) e la finestra (Alt+Q). In ricezione l'intestazione «3/10» dice quante
// righe servono: serie completa e leggibile = si salva; altrimenti si chiede. Le righe sono della stazione da cui arrivano, sempre.
using System.Text.Json;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Una riga della serie. <paramref name="Doubt"/>: letta a fatica, da controllare (gialla).</summary>
public sealed record QtcRowData(string Time = "", string Call = "", string Nr = "", bool Doubt = false, DateTime AtUtc = default)
{
    public bool Empty => Time.Length + Call.Length + Nr.Length == 0;
}

/// <param name="Error">Così non si può né trasmettere né salvare.</param>
/// <param name="Reasons">Ricezione: perché la serie non è completa e sicura; con almeno un motivo si chiede.</param>
/// <param name="Warning">Direzione non ammessa dal regolamento, in trasmissione: si avvisa soltanto.</param>
/// <param name="Good">Righe che si possono salvare (indici da 0).</param>
/// <param name="Question">Domanda da fare se la serie non è completa.</param>
public sealed record QtcCheck(string? Error, IReadOnlyList<string> Reasons, string? Warning, IReadOnlyList<int> Good, int Filled, string Question)
{
    public bool Complete => Error == null && Reasons.Count == 0;
    public bool CanSave => Error == null && Good.Count > 0;
}

public static class QtcSeries
{
    public static bool GoodTime(string t) => t.Length == 4 && t.All(char.IsDigit) && int.Parse(t[..2]) < 24 && int.Parse(t[2..]) < 60;

    /// <summary>Cosa manca alla riga, e in quale campo (0 ora, 1 nominativo, 2 numero); null se è a posto.</summary>
    public static (string Text, int Field)? RowError(QtcRowData r)
    {
        if (!GoodTime(r.Time)) return (r.Time.Length == 0 ? "manca l'ora" : $"orario «{r.Time}» non valido (hhmm)", 0);
        if (r.Call.Length < 3) return ("manca il nominativo", 1);
        if (r.Call.Any(char.IsWhiteSpace)) return ($"nominativo «{r.Call}» con uno spazio", 1);
        if (r.Nr.Length == 0) return ("manca il numero", 2);
        return r.Nr.Any(char.IsWhiteSpace) ? ($"numero «{r.Nr}» con uno spazio", 2) : null;
    }

    /// <summary>QTC ancora possibili con la stazione, senza guardare la direzione (che si avvisa, non si vieta).</summary>
    public static int Left(ScoringEngine e, IEnumerable<Qtc> qtcs, string call)
    {
        var (rx, tx) = QtcRules.CountWith(qtcs, call);
        return Math.Max(0, (e.Def.Qtc?.MaxPerStation ?? 10) - rx - tx);
    }

    /// <summary>Serie da scrivere nel log: com'è stata data, o «?/righe» se il numero non si è copiato (senza spazi: nel Cabrillo è una colonna).</summary>
    public static string GroupFor(string group, int filled) =>
        QtcRules.ParseGroup(group) != null ? Regex.Replace(group, @"\s", "") : $"?/{Expected(group) ?? filled}";

    /// <summary>Righe annunciate dall'intestazione, anche senza il numero della serie («/10»); null se non si sa.</summary>
    public static int? Expected(string group) =>
        Regex.Match(group ?? "", @"/\s*(\d{1,2})\s*$") is { Success: true } m && int.Parse(m.Groups[1].Value) is > 0 and var n ? n : null;

    static string Count(int n, string one, string many) => n == 1 ? one : string.Format(many, n);

    public static QtcCheck Check(ScoringEngine e, IReadOnlyCollection<Qtc> qtcs, bool send, string station, string group, IReadOnlyList<QtcRowData> rows)
    {
        station = QtcRules.Norm(station);
        var filled = Enumerable.Range(0, rows.Count).Where(i => !rows[i].Empty).ToList();
        var g = QtcRules.ParseGroup(group);
        var (canRx, canTx) = QtcRules.Allowed(e, station);
        var direction = station.Length >= 3 && e.Def.Qtc is { } rule && !(send ? canTx : canRx) ? $"Con {station} no: {QtcRules.DirectionText(rule)}" : null;
        int max = e.Def.Qtc?.MaxPerStation ?? 10, left = Left(e, qtcs, station);

        var good = new List<int>(); var bad = new List<(int Row, string Text)>(); var twins = new List<string>();
        var receiver = send ? station : QtcRules.Norm(e.Me.Call);
        foreach (var i in filled)
        {
            var r = rows[i];
            if (RowError(r) is { } x) { bad.Add((i, x.Text)); continue; }
            if (QtcRules.Norm(r.Call) == receiver) bad.Add((i, "non si passa a una stazione un suo QSO"));
            if (!send && good.Where(j => (rows[j].Time, rows[j].Call, rows[j].Nr) == (r.Time, r.Call, r.Nr)).Cast<int?>().FirstOrDefault() is { } twin) { twins.Add($"righe {twin + 1} e {i + 1} uguali"); continue; }
            good.Add(i);
        }

        string? error = station.Length < 3 ? "Scrivi la stazione nel campo «Nominativo» in basso a sinistra" : filled.Count == 0 ? "Nessuna riga QTC compilata" : null;
        if (send)
        {
            error ??= g == null ? "Serie: scrivi «numero/righe», es. 12/7"
                : g.Value.Count != filled.Count ? $"Serie {group.Trim()}: le righe compilate sono {filled.Count}, il numero dopo la barra deve essere {filled.Count}"
                : bad.Count > 0 ? $"Riga {bad[0].Row + 1}: {bad[0].Text}"
                : filled.Count > left ? $"Con {station} restano {left} QTC (massimo {max} per stazione): ne hai compilati {filled.Count}" : null;
            return new(error, Array.Empty<string>(), direction, good, filled.Count, "");
        }

        var why = new List<string>();
        int? want = Expected(group);
        if (g == null) why.Add(want == null ? "manca l'intestazione (serie e numero di righe)" : "manca il numero della serie");
        if (want is > 10) why.Add($"serie «{group.Trim()}»: una serie ha da 1 a 10 righe");
        else if (want is int m && m != filled.Count && g != null) why.Add(filled.Count < m ? Count(m - filled.Count, "manca 1 riga", "mancano {0} righe") : Count(filled.Count - m, "1 riga in più", "{0} righe in più"));
        why.AddRange(bad.Select(b => $"riga {b.Row + 1}: {b.Text}"));
        var doubt = filled.Where(i => rows[i].Doubt && good.Contains(i)).Select(i => i + 1).ToList();
        if (doubt.Count > 0) why.Add($"da controllare {(doubt.Count == 1 ? "la riga" : "le righe")} {string.Join(", ", doubt)}");
        why.AddRange(twins);
        if (good.Count > left) why.Add($"con {station} restano {left} QTC su {max}");
        if (direction != null) why.Add(direction);

        // frasi intere, non pezzi: nelle altre lingue l'ordine delle parole e i plurali cambiano
        var from = station.Length < 3 ? "una stazione non scritta" : station;
        var q = g != null && want is int w
            ? filled.Count == 1 ? $"Ricevuta 1 riga su {w} da {from}: salvarla o cancellarla?" : $"Ricevute {filled.Count} righe su {w} da {from}: salvarle o cancellarle?"
            : filled.Count == 1 ? $"Ricevuta 1 riga da {from}: salvarla o cancellarla?" : $"Ricevute {filled.Count} righe da {from}: salvarle o cancellarle?";
        if (why.Count > 0) q += "\n" + string.Join("\n", why.Select(x => "• " + x));
        if (error == null && good.Count < filled.Count)
        {
            var outside = string.Join(", ", filled.Except(good).Select(i => i + 1));
            q += good.Count == 0 ? "\nNessuna riga è completa: non c'è niente da salvare." : filled.Count - good.Count == 1 ? $"\nSalvando, resta fuori: {outside}." : $"\nSalvando, restano fuori: {outside}.";
        }
        if (station.Length < 3) q += "\nPer salvarle scrivi prima la stazione nel campo «Nominativo».";
        return new(error, why, null, good, filled.Count, q);
    }

    /// <summary>
    /// Serie già trasmessa, tutta o in parte (<see cref="QtcRowData.AtUtc"/> = quando è partita la riga), e non ancora nel log: se si chiude o si passa
    /// a un'altra stazione si chiede sempre, perché solo chi ha sentito il roger sa se è arrivata. Entrano solo le righe partite.
    /// </summary>
    /// <param name="voice">In fonia le righe si possono leggere senza segnarle: se nessuna è segnata valgono tutte.</param>
    public static QtcCheck CheckSent(string station, string group, IReadOnlyList<QtcRowData> rows, bool voice)
    {
        station = QtcRules.Norm(station);
        var filled = Enumerable.Range(0, rows.Count).Where(i => !rows[i].Empty).ToList();
        var gone = filled.Where(i => rows[i].AtUtc != default).ToList();
        bool read = voice && gone.Count == 0;
        var good = (read ? filled : gone).Where(i => RowError(rows[i]) == null).ToList();
        string? error = station.Length < 3 ? "Scrivi la stazione nel campo «Nominativo» in basso a sinistra" : filled.Count == 0 ? "Nessuna riga QTC compilata" : null;
        var why = new List<string>();
        if (read) why.Add("nessuna riga è segnata come mandata: salvando entrano tutte");
        else if (gone.Count < filled.Count) why.Add(gone.Count == 1 ? $"mandata 1 riga su {filled.Count}: salvando entra solo quella" : $"mandate {gone.Count} righe su {filled.Count}: salvando entrano solo quelle");
        var q = $"La serie QTC {GroupFor(group, filled.Count)} mandata a {(station.Length < 3 ? "una stazione non scritta" : station)} non è ancora nel log: salvarla o cancellarla?"
            + string.Concat(why.Select(x => "\n• " + x)) + (good.Count == 0 ? "\nNessuna riga è completa: non c'è niente da salvare." : "")
            + "\nCancellandola, i suoi QSO tornano fra quelli da mandare.";
        return new(error, why, null, good, filled.Count, q);
    }

    /// <summary>
    /// Più postazioni: da quando la serie è pronta un'altra ha registrato lo stesso numero, o uno di questi QSO? Il motivo, o null.
    /// </summary>
    public static string? TakenMeanwhile(IEnumerable<Qtc> qtcs, string group, IReadOnlyList<QtcRowData> rows)
    {
        var sent = qtcs.Where(q => q.Sent).ToList();
        if (QtcRules.ParseGroup(group) is { Serial: var n } && sent.FirstOrDefault(q => QtcRules.ParseGroup(q.Group)?.Serial == n) is { } same)
            return $"la serie {n} è già stata mandata a {QtcRules.Norm(same.ReceiverCall)}";
        var done = sent.Select(q => QtcRules.Norm(q.QsoCall) + "|" + (q.QsoTime ?? "").Trim()).ToHashSet();
        return rows.FirstOrDefault(r => !r.Empty && done.Contains(QtcRules.Norm(r.Call) + "|" + r.Time)) is { } twice ? $"il QSO {twice.Time} {twice.Call} è già stato mandato" : null;
    }

    /// <summary>
    /// Il nominativo nel campo è ancora quello della stazione che manda la serie, scritto meglio? Se con lei c'è già un QSO
    /// (<paramref name="worked"/>) il nominativo era giusto: solo /P e simili restano lei, W2AW dopo W1AW è un'altra.
    /// </summary>
    public static bool SameSender(string from, string now, bool worked)
    {
        from = QtcRules.Norm(from); now = QtcRules.Norm(now);
        if (from.Length == 0 || from == now) return true;
        return worked ? now.StartsWith(from + "/", StringComparison.Ordinal) || from.StartsWith(now + "/", StringComparison.Ordinal) : EntryLine.SameStation(from, now);
    }
}

/// <summary>Righe ricevute e non ancora salvate, accanto al log: se il programma si chiude a serie aperta si ritrovano, con la loro stazione.</summary>
public sealed class QtcDraft
{
    public string Station { get; set; } = "";
    public string Group { get; set; } = "";
    public string Band { get; set; } = "";
    public double FreqKHz { get; set; }
    public Mode Mode { get; set; }
    public List<QtcRowData> Rows { get; set; } = new();

    /// <summary>Scrive il file; senza righe lo toglie.</summary>
    public static void Save(string path, QtcDraft? d)
    {
        if (d == null || d.Rows.All(r => r.Empty)) { File.Delete(path); return; }
        File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(d));
        File.Move(path + ".tmp", path, true);
    }

    /// <summary>Null se non c'è, o se il file è rovinato.</summary>
    public static QtcDraft? Load(string path)
    {
        try { return File.Exists(path) && JsonSerializer.Deserialize<QtcDraft>(File.ReadAllText(path)) is { Rows: { } r } d && r.Any(x => x is { Empty: false }) ? d : null; }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { return null; }
    }
}
