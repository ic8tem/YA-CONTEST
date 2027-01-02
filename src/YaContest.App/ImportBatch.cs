// YA-CONTEST — GPL-3.0-or-later
// I file di un'importazione da un altro programma, tutti o nessuno: prima si scrivono con un nome provvisorio che il programma non guarda,
// poi prendono insieme il nome vero. Annullando, o se qualcosa va storto, non ne resta traccia. Senza Avalonia: lo usano anche i test.
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class ImportBatch : IDisposable
{
    const string TempExt = ".importazione";   // né .yalog né .txt: se il PC si spegne a metà non sembra un log
    /// <param name="Replace">Il file con quel nome si mette da parte; altrimenti il nuovo prende un altro nome.</param>
    sealed record Item(string Temp, string Final, bool Replace);
    readonly List<Item> _items = new();

    /// <summary>I dati di base del log, scritti per esteso: non seguono la stazione di oggi.</summary>
    public static ContestHeader HeaderOf(N1mmLogPlan p)
    {
        var h = new ContestHeader { Name = p.Me.Name, Email = p.Me.Email, Club = p.Me.Club, Operators = p.Operators }.Resolved(p.Me);
        if (p.Category.Length > 0) h.Category = p.Category;
        return h;
    }

    string Temp(string final)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(final)!);
        return Path.Combine(Path.GetDirectoryName(final)!, Guid.NewGuid().ToString("N") + TempExt);
    }

    /// <summary>Scrive un log nuovo col nome provvisorio. Il nome vero ha la data del primo QSO.</summary>
    public void AddLog(N1mmLogPlan p, CtyDat? cty, string logDir, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (p.Qsos.Count == 0) throw new InvalidOperationException("nessun QSO da importare");
        var final = Path.Combine(logDir, LogNames.NewLog(p.Def.Id, p.Me.Call, p.Me.Locator, p.Qsos[0].TimeUtc));
        var it = new Item(Temp(final), final, false); _items.Add(it);
        if (!p.Def.IsStationLog) ContestSession.Create(it.Temp, p.Def.Id, HeaderOf(p));
        new ContestSession(p.Def, p.Me.Copy(), cty, it.Temp).AddRange(p.Qsos);
        ct.ThrowIfCancellationRequested();
        int n = ContestSession.Peek(p.Def, it.Temp).Log.Count;
        if (n != p.Qsos.Count) throw new IOException($"scritti {n} QSO su {p.Qsos.Count}");
        // l'ora del file è quella dell'ultimo QSO: un log di anni fa non deve sembrare di oggi
        try { File.SetLastWriteTimeUtc(it.Temp, p.Qsos[^1].TimeUtc); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { }
    }

    /// <summary>Copia una call history nella cartella delle banche dati, per un contest o (vuoto) per tutti.</summary>
    public void AddHistory(string source, string contestId, string dataDir)
    {
        var final = Path.Combine(dataDir, CallHistoryFiles.NameFor(contestId));
        var it = new Item(Temp(final), final, true); _items.Add(it);
        using var r = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var w = new FileStream(it.Temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        r.CopyTo(w);
    }

    /// <summary>Dà a tutti il nome vero; se uno non ci riesce tornano indietro anche gli altri. Restituisce i file, nell'ordine in cui sono entrati.</summary>
    public List<string> Commit()
    {
        var undo = new Stack<Action>(); var res = new List<string>();
        try
        {
            foreach (var it in _items)
            {
                var to = it.Final;
                if (it.Replace && File.Exists(to)) { var aside = Free(to + ".prima"); File.Move(to, aside); undo.Push(() => File.Move(aside, it.Final)); }
                else if (!it.Replace) to = Free(to);
                File.Move(it.Temp, to);   // se il nome nel frattempo è stato preso non lo sovrascrive: errore, e si torna indietro
                undo.Push(() => File.Delete(to)); res.Add(to);
            }
            _items.Clear();
            return res;
        }
        catch
        {
            foreach (var u in undo) try { u(); } catch (Exception ex) { Diagnostics.Write("Importazione annullata", ex); }
            throw;
        }
    }

    static string Free(string file)
    {
        var f = file;
        for (int n = 2; File.Exists(f); n++) f = Path.Combine(Path.GetDirectoryName(file)!, $"{Path.GetFileNameWithoutExtension(file)}_{n}{Path.GetExtension(file)}");
        return f;
    }

    /// <summary>Quello che non è arrivato in fondo si cancella.</summary>
    public void Dispose()
    {
        foreach (var it in _items) try { File.Delete(it.Temp); } catch (Exception ex) { Diagnostics.Write("Importazione annullata", ex); }
        _items.Clear();
    }
}
