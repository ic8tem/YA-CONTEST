// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.App;

/// <summary>
/// Un contest aperto: definizione, motore punteggi e log.
/// Il log è un file JSONL in sola aggiunta (ogni inserimento, modifica o cancellazione è una riga):
/// se il PC si spegne si perde al massimo il QSO in corso.
/// </summary>
public sealed class ContestSession
{
    public ContestDefinition Def { get; }
    public ScoringEngine Engine { get; }
    public StationInfo Me { get; }
    public List<Qso> Log { get; } = new();
    public List<Qtc> Qtcs { get; } = new();
    /// <summary>Pause dichiarate dall'operatore (finestra «Ore di attività e pause»), salvate nel log.</summary>
    public List<DeclaredPause> Pauses { get; } = new();
    /// <summary>Inizio del contest scelto dall'operatore; null = stimato dal regolamento e dal primo QSO.</summary>
    public DateTime? StartOverrideUtc { get; private set; }
    public string FilePath { get; }
    public ScoreResult Score { get; private set; } = new();
    readonly Stack<(string op, string json)> _undo = new();
    long _nextId = 1;

    public event Action? Changed;

    public ContestSession(ContestDefinition def, StationInfo me, CtyDat? cty, string filePath)
    {
        Def = def; Me = me; FilePath = filePath;
        Engine = new ScoringEngine(def, me, cty);
        if (File.Exists(filePath)) Replay();
        FillMissingSent();
        Rescore();
    }

    /// <summary>
    /// QSO senza lo scambio inviato (log importati da altri programmi, es. ADIF di QARTest senza STX): si ricompone
    /// col regolamento del contest — RST del modo, progressivo (per banda nei contest a distanza, in ordine di tempo) e
    /// gli altri campi della stazione — così si vede nel log e finisce nelle esportazioni.
    /// </summary>
    public int FillMissingSent()
    {
        int n = 0;
        bool serial = Def.Sent.Values.Any(l => l.Contains("serial"));
        bool perBand = Def.Distance != null;
        var counters = new Dictionary<string, int>();
        foreach (var q in Log.OrderBy(q => q.TimeUtc))
        {
            var key = perBand ? q.Band : "";
            int last = counters.GetValueOrDefault(key);
            if (q.SentNr > 0) { counters[key] = Math.Max(last, q.SentNr); }
            if (q.SentExch.Length > 0) continue;
            if (serial && q.SentNr <= 0) { q.SentNr = last + 1; counters[key] = q.SentNr; }
            var se = Engine.SentExchange(q.SentNr, q.Mode);
            if (q.SentRst.Length > 0)
            {
                // l'RST inviato registrato vale più di quello di serie del modo
                var parts = se.Split(' ').ToList();
                if (parts.Count > 0 && parts[0] is "59" or "599") parts[0] = q.SentRst;
                se = string.Join(" ", parts);
            }
            else q.SentRst = q.Mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
            q.SentExch = se; n++;
        }
        return n;
    }

    sealed class Rec
    {
        public string Op { get; set; } = ""; public Qso? Q { get; set; } public Qtc? T { get; set; } public long Id { get; set; }
        public DeclaredPause? P { get; set; } public DateTime? S { get; set; }
    }
    static readonly JsonSerializerOptions J = new() { IncludeFields = false };

    void Replay()
    {
        foreach (var line in File.ReadLines(FilePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            Rec? r;
            try { r = JsonSerializer.Deserialize<Rec>(line, J); } catch { continue; }   // riga troncata da un crash: si salta
            if (r == null) continue;
            switch (r.Op)
            {
                case "add" when r.Q != null: Log.Add(r.Q); _nextId = Math.Max(_nextId, r.Q.Id + 1); break;
                case "upd" when r.Q != null: var i = Log.FindIndex(x => x.Id == r.Q.Id); if (i >= 0) Log[i] = r.Q; break;
                case "del": Log.RemoveAll(x => x.Id == r.Id); break;
                case "qtc" when r.T != null: Qtcs.Add(r.T); break;
                case "qtcdel": Qtcs.RemoveAll(x => x.Id == r.Id); break;
                case "pause" when r.P != null: Pauses.RemoveAll(x => x.Id == r.P.Id); Pauses.Add(r.P); break;
                case "pausedel": Pauses.RemoveAll(x => x.Id == r.Id); break;
                case "start": StartOverrideUtc = r.S; break;
            }
        }
    }

    bool _tailChecked;

    void Append(Rec r)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        if (!_tailChecked)
        {
            // dopo un crash l'ultima riga può essere troncata senza a capo: si chiude, così il prossimo record resta leggibile
            _tailChecked = true;
            try
            {
                if (File.Exists(FilePath) && new FileInfo(FilePath).Length > 0)
                {
                    using var rd = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    rd.Seek(-1, SeekOrigin.End);
                    if (rd.ReadByte() != '\n') { rd.Dispose(); File.AppendAllText(FilePath, "\n"); }
                }
            }
            catch (Exception ex) { Diagnostics.Write("Journal", ex); }
        }
        using var fs = new FileStream(FilePath, FileMode.Append, FileAccess.Write, FileShare.Read);
        using var w = new StreamWriter(fs);
        w.WriteLine(JsonSerializer.Serialize(r, J));
        w.Flush(); fs.Flush(true);
    }

    public Qso Add(Qso q)
    {
        q.Id = _nextId++;
        Log.Add(q);
        Append(new Rec { Op = "add", Q = q });
        _undo.Push(("del", q.Id.ToString()));
        RescoreAppended();
        return q;
    }

    /// <summary>Aggiunge molti QSO (importazione) ricalcolando il punteggio una volta sola.</summary>
    public void AddRange(IEnumerable<Qso> qsos)
    {
        foreach (var q in qsos)
        {
            q.Id = _nextId++;
            Log.Add(q);
            Append(new Rec { Op = "add", Q = q });
        }
        Rescore();
    }

    public void Update(Qso q)
    {
        var i = Log.FindIndex(x => x.Id == q.Id);
        if (i < 0) return;
        _undo.Push(("upd", JsonSerializer.Serialize(Log[i], J)));
        Log[i] = q;
        Append(new Rec { Op = "upd", Q = q });
        Rescore();
    }

    public void Delete(long id)
    {
        var q = Log.FirstOrDefault(x => x.Id == id);
        if (q == null) return;
        _undo.Push(("add", JsonSerializer.Serialize(q, J)));
        Log.Remove(q);
        Append(new Rec { Op = "del", Id = id });
        Rescore();
    }

    public void AddQtc(Qtc t)
    {
        t.Id = Qtcs.Count == 0 ? 1 : Qtcs.Max(x => x.Id) + 1;
        Qtcs.Add(t);
        Append(new Rec { Op = "qtc", T = t });
        RescoreAppended();
    }

    // ------------------------------------------------------------------ pause dichiarate e inizio del contest

    /// <summary>Aggiunge o modifica una pausa dichiarata (Id 0 = nuova).</summary>
    public DeclaredPause SavePause(DeclaredPause p)
    {
        if (p.Id == 0) p.Id = Pauses.Count == 0 ? 1 : Pauses.Max(x => x.Id) + 1;
        Pauses.RemoveAll(x => x.Id == p.Id);
        Pauses.Add(p);
        Append(new Rec { Op = "pause", P = p });
        return p;
    }

    public void DeletePause(long id)
    {
        if (Pauses.RemoveAll(x => x.Id == id) > 0) Append(new Rec { Op = "pausedel", Id = id });
    }

    /// <summary>Pausa dichiarata ancora aperta (senza fine), se c'è.</summary>
    public DeclaredPause? OpenPause => Pauses.Where(p => p.EndUtc == null).OrderByDescending(p => p.StartUtc).FirstOrDefault();

    public void SetStartOverride(DateTime? startUtc)
    {
        StartOverrideUtc = startUtc;
        Append(new Rec { Op = "start", S = startUtc });
    }

    /// <summary>Cosa ha annullato l'ultimo Undo (es. "inserimento di DL1ABC"), per il messaggio all'operatore.</summary>
    public string LastUndo { get; private set; } = "";

    /// <summary>Annulla l'ultima modifica al log.</summary>
    public bool Undo()
    {
        if (_undo.Count == 0) return false;
        var (op, data) = _undo.Pop();
        switch (op)
        {
            case "del": var id = long.Parse(data); LastUndo = "inserimento di " + (Log.FirstOrDefault(x => x.Id == id)?.Call ?? "QSO"); Log.RemoveAll(x => x.Id == id); Append(new Rec { Op = "del", Id = id }); break;
            case "upd": var old = JsonSerializer.Deserialize<Qso>(data, J)!; var i = Log.FindIndex(x => x.Id == old.Id); if (i >= 0) Log[i] = old; Append(new Rec { Op = "upd", Q = old }); LastUndo = "modifica di " + old.Call; break;
            case "add": var q = JsonSerializer.Deserialize<Qso>(data, J)!; Log.Add(q); Append(new Rec { Op = "add", Q = q }); LastUndo = "cancellazione di " + q.Call; break;
        }
        Rescore();
        return true;
    }

    /// <summary>Dopo QSO aggiunti in coda o QTC: il motore aggiorna il calcolo precedente invece di rileggere tutto il log
    /// (a 5000+ QSO il ricalcolo completo a ogni QSO pesa sui PC vecchi); se non si può, ricalcola tutto.</summary>
    void RescoreAppended()
    {
        Score = Engine.ScoreAppended(Log, Qtcs) ?? Engine.Score(Log, Qtcs);
        Changed?.Invoke();
    }

    public void Rescore()
    {
        Score = Engine.Score(Log, Qtcs);
        Changed?.Invoke();
    }

    (long Gen, int Count, int Qtcs, long Score, string Cat, DateTime? Start)? _ovlKey;
    OverlayScoreResult? _ovl;

    /// <summary>Punteggio dell'overlay con limite di ore dichiarato nella categoria (Classic), o null; ricalcolato solo
    /// quando cambia il log o la categoria.</summary>
    public OverlayScoreResult? OverlayScore(string cabrilloCategory)
    {
        if (YaContest.Core.Contest.OverlayScore.DeclaredHourOverlay(Def, cabrilloCategory) == null) { _ovlKey = null; _ovl = null; return null; }
        var key = (Score.Generation, Log.Count, Qtcs.Count, Score.Score, cabrilloCategory, StartOverrideUtc);
        if (_ovlKey == key) return _ovl;
        try { _ovl = YaContest.Core.Contest.OverlayScore.Compute(Engine, Log, cabrilloCategory, Qtcs, StartOverrideUtc); }
        catch (Exception ex) { Diagnostics.Write("Overlay", ex); _ovl = null; }
        _ovlKey = key;
        return _ovl;
    }

    public int NextSerial(string band)
    {
        // VHF IARU: progressivo per banda; altrimenti unico
        // il massimo inviato + 1: dopo una cancellazione o un annullamento il numero non si ripete
        bool perBand = Def.Distance != null;
        var nrs = (perBand ? Log.Where(q => q.Band == band) : Log).Select(q => q.SentNr).Where(n => n > 0);
        int max = nrs.DefaultIfEmpty(0).Max();
        int count = perBand ? Log.Count(q => q.Band == band) : Log.Count;
        return Math.Max(max, count) + 1;
    }

    /// <summary>Copia di sicurezza del log in una cartella (anche sincronizzata nel cloud).</summary>
    public void Backup(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder) || !File.Exists(FilePath)) return;
        try
        {
            Directory.CreateDirectory(folder);
            File.Copy(FilePath, Path.Combine(folder, Path.GetFileName(FilePath)), true);
        }
        catch (Exception ex) { Diagnostics.Write("Backup", ex); }
    }
}
