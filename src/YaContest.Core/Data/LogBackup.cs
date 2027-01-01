// YA-CONTEST — GPL-3.0-or-later
// Copie di sicurezza del log con data e ora nel nome: le ultime 5, fatte in sottofondo perché una cartella di rete lenta o una
// chiavetta staccata non fermi chi sta operando. Si cancellano solo i file con il nome dato qui, di quel log.
using System.Text.RegularExpressions;

namespace YaContest.Core.Data;

public static class LogBackup
{
    public const int Keep = 5;

    /// <param name="tag">Nome della postazione in multi-operatore: log con lo stesso nome nella stessa cartella non si mescolano.</param>
    public static string NameFor(string log, DateTime nowUtc, string tag = "") => $"{Stem(log, tag)}.copia-{nowUtc:yyyyMMdd-HHmmss}.yalog";

    static string Stem(string log, string tag) => Path.GetFileNameWithoutExtension(log) + (tag.Length == 0 ? "" : "_" + string.Concat(tag.Select(c => char.IsLetterOrDigit(c) ? c : '-')));

    /// <summary>Le copie di questo log nella cartella, dalla più recente.</summary>
    public static List<string> Copies(string log, string folder, string tag = "")
    {
        var rx = new Regex("^" + Regex.Escape(Stem(log, tag)) + @"\.copia-\d{8}-\d{6}\.yalog$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
        return Directory.GetFiles(folder, "*.yalog").Where(f => rx.IsMatch(Path.GetFileName(f))).OrderByDescending(Path.GetFileName, StringComparer.Ordinal).ToList();
    }

    /// <summary>File del multi-operatore accanto al log: dice quali QSO sono gli stessi delle altre postazioni.</summary>
    public const string ShareExt = ".multiop.json";

    static byte[] ReadAll(string file)
    {
        using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var ms = new MemoryStream(); fs.CopyTo(ms);
        return ms.ToArray();
    }

    public static bool Copy(string log, string folder, string tag, DateTime nowUtc) => Copy(log, folder, tag, nowUtc, true);

    /// <param name="share">Copia anche il file del multi-operatore, se c'è: una copia riaperta ritrova i suoi QSO in rete.</param>
    /// <summary>Fa la copia e toglie le più vecchie oltre le ultime 5. Falso = il log non è cambiato dall'ultima copia, o non è ancora su disco.</summary>
    public static bool Copy(string log, string folder, string tag, DateTime nowUtc, bool share)
    {
        if (string.IsNullOrWhiteSpace(folder)) throw new DirectoryNotFoundException("nessuna cartella scelta");
        if (!File.Exists(log)) return false;
        // prima quello del multi-operatore: se intanto arriva un QSO è meglio che ne abbia uno in meno del log, non uno in più
        byte[]? net = null;
        try { if (share && File.Exists(log + ShareExt)) net = ReadAll(log + ShareExt); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        // si legge tutto subito, senza mai fermare chi scrive il log; una riga scritta a metà resta fuori
        var data = ReadAll(log);
        int n = Array.LastIndexOf(data, (byte)'\n') + 1;
        if (n == 0) return false;
        Directory.CreateDirectory(folder);
        var old = Copies(log, folder, tag);
        if (old.Count > 0 && new FileInfo(old[0]).Length == n && File.ReadAllBytes(old[0]).AsSpan().SequenceEqual(data.AsSpan(0, n))) return false;
        var to = Path.Combine(folder, NameFor(log, nowUtc, tag)); var tmp = to + ".tmp";
        try
        {
            using (var w = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None)) { w.Write(data, 0, n); w.Flush(true); }
            if (File.Exists(to)) File.Delete(to);   // due copie nello stesso secondo
            File.Move(tmp, to);
            if (net != null) try { File.WriteAllBytes(to + ShareExt, net); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // il log c'è: vale lo stesso
        }
        catch { try { File.Delete(tmp); } catch (Exception) { } throw; }
        foreach (var f in Copies(log, folder, tag).Skip(Keep)) try { File.Delete(f); File.Delete(f + ShareExt); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // si riprova alla prossima
        return true;
    }
}

/// <summary>Chi fa le copie: una alla volta, in sottofondo, e avvisa solo quando smette di funzionare e quando riprende.</summary>
public sealed class LogBackupRunner
{
    /// <summary>Una copia che dura più di così (rete bloccata) vale come non riuscita, anche se non è ancora tornata.</summary>
    public static readonly TimeSpan Stuck = TimeSpan.FromSeconds(60);

    readonly object _lock = new();
    readonly Func<string, string, string, DateTime, bool> _copy;
    readonly Func<DateTime> _now;
    readonly Func<Exception, string> _text;
    DateTime? _busySince;
    string _bad = "";   // cartella su cui l'ultima copia non è riuscita

    /// <summary>Messaggio per l'operatore; vero = errore. Arriva da un altro thread.</summary>
    public event Action<string, bool>? Notice;

    public LogBackupRunner(Func<Exception, string>? errorText = null, Func<string, string, string, DateTime, bool>? copy = null, Func<DateTime>? now = null)
    { _text = errorText ?? (e => e.Message); _copy = copy ?? LogBackup.Copy; _now = now ?? (() => DateTime.UtcNow); }

    /// <summary>Chiede una copia e torna subito. Se la precedente è ancora in corso non se ne comincia un'altra.</summary>
    public Task Request(string log, string folder, string tag = "")
    {
        lock (_lock)
        {
            if (_busySince is DateTime t)
            {
                if (_now() - t > Stuck) Failed(folder, "la cartella non risponde");
                return Task.CompletedTask;
            }
            _busySince = _now();
        }
        return Task.Run(() =>
        {
            Exception? err = null;
            try { _copy(log, folder, tag, _now()); } catch (Exception ex) { err = ex; }
            lock (_lock)
            {
                _busySince = null;
                if (err != null) { Failed(folder, _text(err)); return; }
                if (_bad.Length == 0) return;
                _bad = "";
            }
            Notice?.Invoke($"La copia di sicurezza del log funziona di nuovo ({folder})", false);
        });
    }

    void Failed(string folder, string why)
    {
        if (_bad == folder) return;   // già detto: non a ogni QSO
        _bad = folder;
        var n = Notice; Task.Run(() => n?.Invoke($"La copia di sicurezza del log in {folder} NON riesce: {why}. Il log aperto non è toccato.", true));
    }
}
