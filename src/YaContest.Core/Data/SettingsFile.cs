// YA-CONTEST — GPL-3.0-or-later
// Il file delle impostazioni: un file rotto si mette da parte e si riparte dall'ultima copia buona, uno occupato non si tocca; si scrive
// forzando il disco. Con due copie del programma aperte ognuna salva solo ciò che ha cambiato lei.
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace YaContest.Core.Data;

public enum SettingsRead
{
    /// <summary>Non c'è: installazione nuova.</summary>
    Missing,
    Ok,
    /// <summary>C'è ma non si capisce: messo da parte.</summary>
    Broken,
    /// <summary>C'è ma non si lascia leggere (antivirus, copia nel cloud, permessi): forse è buono, e non si tocca.</summary>
    Busy,
}

public sealed class SettingsFile
{
    readonly string _path;
    readonly Func<string, bool> _valid;
    readonly object _gate = new(), _disk = new();
    string? _base;        // com'erano le impostazioni di questa copia l'ultima volta che sono andate sul disco (o quando si sono lette)
    string? _next;        // da scrivere
    Task _writer = Task.CompletedTask;
    Exception? _error;
    bool _told;

    /// <param name="valid">Vero se il testo si può usare come impostazioni.</param>
    public SettingsFile(string path, Func<string, bool> valid) { _path = path; _valid = valid; }

    /// <summary>L'ultima copia che si leggeva bene, rifatta a ogni avvio.</summary>
    public string GoodCopy => Path.ChangeExtension(_path, ".buona.json");
    public SettingsRead State { get; private set; } = SettingsRead.Missing;
    /// <summary>Dove è finito il file rotto; vuoto se non si è potuto copiare.</summary>
    public string BrokenCopy { get; private set; } = "";
    /// <summary>Le impostazioni in uso vengono dalla copia buona, non dal file.</summary>
    public bool FromGoodCopy { get; private set; }
    /// <summary>Falso = non si scrive: il file all'avvio era occupato, e nessuno sa che cosa c'è dentro.</summary>
    public bool CanWrite => State != SettingsRead.Busy;
    /// <summary>Il salvataggio non riesce (una volta sola, finché non riprende). Arriva da un altro thread.</summary>
    public event Action<Exception>? Failed;

    static string ReadText(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var rd = new StreamReader(fs);
        return rd.ReadToEnd();
    }

    bool Usable(string text) { try { return _valid(text); } catch (Exception ex) when (ex is JsonException or NotSupportedException or ArgumentException or InvalidOperationException) { return false; } }

    /// <summary>Legge le impostazioni; null = si parte da quelle di serie (<see cref="State"/> dice perché). Un file occupato si riprova per <paramref name="wait"/>.</summary>
    public string? Load(TimeSpan wait, DateTime nowUtc)
    {
        string? text = null;
        var until = DateTime.UtcNow + wait;
        while (true)
        {
            try { text = ReadText(_path); State = Usable(text) ? SettingsRead.Ok : SettingsRead.Broken; break; }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { State = SettingsRead.Missing; return null; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                if (DateTime.UtcNow < until) { Thread.Sleep(100); continue; }
                _error = ex; State = SettingsRead.Busy; break;
            }
        }
        PrivateFile.Restrict(_path); PrivateFile.Restrict(GoodCopy);   // dati personali, e fino alla 0.9.x password in chiaro: le legge solo l'utente
        if (State == SettingsRead.Ok) { _base = text; KeepGood(text!); return text; }
        if (State == SettingsRead.Broken) SetAside(nowUtc);
        try { if (ReadText(GoodCopy) is var good && Usable(good)) { FromGoodCopy = true; return good; } }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return null;
    }

    void KeepGood(string text)
    {
        try { if (!File.Exists(GoodCopy) || ReadText(GoodCopy) != text) WriteSafe(GoodCopy, text); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // manca solo la copia: si riprova al prossimo avvio
    }

    void SetAside(DateTime nowUtc)
    {
        var to = Path.ChangeExtension(_path, $".illeggibile-{nowUtc:yyyyMMdd-HHmmss}.json");
        try { File.Copy(_path, to, true); PrivateFile.Restrict(to); BrokenCopy = to; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>File provvisorio scritto fino in fondo sul disco, poi al posto dell'altro: se manca la corrente resta intero quello di prima o quello nuovo.</summary>
    static void WriteSafe(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var tmp = path + ".tmp";
        using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            PrivateFile.Restrict(tmp);   // prima di scriverci
            fs.Write(new UTF8Encoding(false).GetBytes(text)); fs.Flush(true);
        }
        for (int i = 0; ; i++)
        {
            try { File.Move(tmp, path, true); return; }
            catch (Exception ex) when (i < 10 && ex is IOException or UnauthorizedAccessException) { Thread.Sleep(50); }   // un antivirus o un altro programma lo sta leggendo
        }
    }

    /// <summary>Salva in sottofondo: forzare il disco a ogni ritocco fermerebbe la finestra. Conta l'ultimo testo dato.</summary>
    public void Save(string mine)
    {
        lock (_gate)
        {
            _next = mine;
            if (_writer.IsCompleted) _writer = Task.Run(Drain);
        }
    }

    /// <summary>Salva e aspetta che sia sul disco (chiusura del programma). Null se è riuscito.</summary>
    public Exception? SaveNow(string mine)
    {
        lock (_gate) _next = mine;
        Drain();
        return _error;
    }

    void Drain()
    {
        lock (_disk)
            while (true)
            {
                string mine;
                lock (_gate) { if (_next == null) { _writer = Task.CompletedTask; return; } mine = _next; _next = null; }
                try { Write(mine); _error = null; _told = false; }
                catch (Exception ex) { _error = ex; if (!_told) { _told = true; Failed?.Invoke(ex); } }
            }
    }

    void Write(string mine)
    {
        if (!CanWrite || mine == _base) return;
        using var other = LogLock.TryTake(_path, out _);   // l'altra copia del programma non legge e scrive nello stesso momento
        string? now = null;
        try { now = ReadText(_path); } catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { }
        // rotto all'avvio e già messo da parte: si rifà intero
        var text = now == null || now == _base || _base == null && State == SettingsRead.Broken ? mine : Merge(now, _base, mine);
        if (text != now) WriteSafe(_path, text);
        _base = mine;   // se non riesce resta com'era: la prossima volta le modifiche ci sono ancora tutte
    }

    /// <summary>
    /// Nel file che c'è adesso (<paramref name="disk"/>) entra solo ciò che questa copia ha cambiato, cioè la differenza fra com'erano le sue
    /// impostazioni (<paramref name="was"/>) e come sono (<paramref name="mine"/>). Un file che non si capisce si sostituisce tutto.
    /// </summary>
    public static string Merge(string disk, string? was, string mine)
    {
        try
        {
            if (JsonNode.Parse(disk) is not JsonObject d || JsonNode.Parse(mine) is not JsonObject m) return mine;
            Merge(d, was == null ? new JsonObject() : JsonNode.Parse(was) as JsonObject ?? new JsonObject(), m, true);
            return d.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException) { return mine; }   // rotto, o con una voce scritta due volte
    }

    static void Merge(JsonObject disk, JsonObject was, JsonObject mine, bool top)
    {
        foreach (var (k, v) in mine.ToList())
        {
            bool had = was.TryGetPropertyValue(k, out var w);
            if (had && Same(w, v)) continue;
            if (v is JsonObject mo && disk[k] is JsonObject o) Merge(o, w as JsonObject ?? new JsonObject(), mo, false);
            else disk[k] = v == null ? null : JsonNode.Parse(v.ToJsonString());
        }
        // in cima manca solo ciò che questa versione non conosce (l'ha scritto una più nuova): resta. Dentro è una voce tolta
        if (!top) foreach (var (k, _) in was.ToList()) if (!mine.ContainsKey(k)) disk.Remove(k);
    }

    static bool Same(JsonNode? a, JsonNode? b) => a?.ToJsonString() == b?.ToJsonString();
}
