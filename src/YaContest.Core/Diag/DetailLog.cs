// YA-CONTEST — GPL-3.0-or-later
// Registro dettagliato (dettaglio.log): cosa fa il programma, con tempi ed errori, per capire a distanza un problema.
// Spento non costa nulla. Acceso, chi scrive mette solo la riga in coda: il disco lo tocca un thread a parte, così CW e
// radio non aspettano mai. I file sono pochi e di grandezza limitata; le letture periodiche tutte uguali si contano.
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace YaContest.Core.Diag;

/// <summary>Argomenti del registro dettagliato (si accendono uno per uno).</summary>
[Flags]
public enum LogTopic
{
    None = 0,
    /// <summary>Radio e CAT, PTT, rotori, amplificatore.</summary>
    Radio = 1,
    /// <summary>CW, RTTY e audio.</summary>
    Audio = 2,
    /// <summary>Cluster, rete e multi-operatore.</summary>
    Net = 4,
    /// <summary>Panadapter e skimmer.</summary>
    Pan = 8,
    /// <summary>Contest, salvataggio dei QSO, avvio e interfaccia.</summary>
    Contest = 16,
    /// <summary>Ogni spot ricevuto e cosa ne fa la band map (tante righe: si spegne a parte).</summary>
    Spots = 32,
    All = 63,
}

public sealed class DetailLog : IDisposable
{
    /// <summary>Righe in attesa oltre le quali si scarta (disco fermo): il programma non deve riempire la memoria.</summary>
    public const int MaxQueue = 20_000;
    public const int MaxLine = 600;
    /// <summary>Una riga ripetuta uguale si riscrive al massimo ogni tanti secondi, col numero di volte.</summary>
    public const int RepeatSeconds = 10;

    readonly string _file;
    readonly long _maxBytes;
    readonly int _files;
    readonly ConcurrentQueue<string> _q = new();
    readonly AutoResetEvent _wake = new(false);
    readonly Dictionary<(string, string), (DateTime At, int Hidden)> _seen = new();
    readonly object _io = new();
    int _queued;
    long _dropped;
    volatile int _topics;
    volatile bool _stop;
    volatile string[] _secrets = Array.Empty<string>();
    volatile string[] _locators = Array.Empty<string>();
    Thread? _thread;

    /// <param name="files">File tenuti in tutto (dettaglio.log, .1, .2…).</param>
    public DetailLog(string file, long maxBytes = 5_000_000, int files = 4)
    {
        _file = file; _maxBytes = maxBytes; _files = Math.Max(1, files);
    }

    public string FilePath => _file;
    /// <summary>I file che possono esistere, dal più nuovo al più vecchio.</summary>
    public IEnumerable<string> Files => Enumerable.Range(0, _files).Select(i => i == 0 ? _file : _file + "." + i);

    public LogTopic Topics
    {
        get => (LogTopic)_topics;
        set
        {
            _topics = (int)value;
            if (value != LogTopic.None) lock (_io) if (_thread == null && !_stop)
            {
                _thread = new Thread(Loop) { IsBackground = true, Name = "YaContest registro", Priority = ThreadPriority.BelowNormal };
                _thread.Start();
            }
        }
    }

    public bool On(LogTopic t) => (_topics & (int)t) != 0;

    /// <summary>Parole da non scrivere mai (password, chiavi, e-mail) e locatori propri da accorciare a 6 caratteri.</summary>
    public void SetPrivate(IEnumerable<string?> secrets, IEnumerable<string?> locators)
    {
        // sotto i 4 caratteri si cancellerebbero pezzi di parole qualsiasi
        _secrets = secrets.Where(s => s != null && s.Trim().Length >= 4).Select(s => s!.Trim()).Distinct().OrderByDescending(s => s.Length).ToArray();
        _locators = locators.Where(s => s != null && s.Trim().Length > 6).Select(s => s!.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).OrderByDescending(s => s.Length).ToArray();
    }

    static readonly string[] SecretWords = { "Password", "Secret", "Token", "Email", "RemoteHost", "VrsUrl", "ClientId" };
    internal static readonly Regex CallLike = new(@"^(?=.*[0-9])(?=.*[A-Za-z])[A-Za-z0-9/]{3,12}$", RegexOptions.CultureInvariant);

    /// <summary>Il nome di un'impostazione dice che il valore è segreto o personale. Vale per il registro e per il file di diagnosi:
    /// ogni chiave («…Key») e ogni utente («…User») sono coperti senza doverli elencare.</summary>
    public static bool IsPrivateName(string name) =>
        SecretWords.Any(w => name.Contains(w, StringComparison.OrdinalIgnoreCase))
        || name.EndsWith("Key", StringComparison.OrdinalIgnoreCase) || name.EndsWith("User", StringComparison.OrdinalIgnoreCase)
        || name.Equals("Address", StringComparison.OrdinalIgnoreCase);

    /// <summary>Da un file di impostazioni (JSON): i valori da non scrivere mai e i locatori da accorciare.</summary>
    public static (List<string> Secrets, List<string> Locators) FindPrivate(string json)
    {
        var sec = new List<string>(); var loc = new List<string>();
        void Walk(JsonElement e)
        {
            if (e.ValueKind == JsonValueKind.Array) { foreach (var x in e.EnumerateArray()) Walk(x); return; }
            if (e.ValueKind == JsonValueKind.String) { sec.AddRange(UrlSecrets.Find(e.GetString())); return; }   // anche dentro un elenco di indirizzi
            if (e.ValueKind != JsonValueKind.Object) return;
            foreach (var p in e.EnumerateObject())
            {
                Walk(p.Value);
                if (p.Value.ValueKind != JsonValueKind.String) continue;
                if (IsPrivateName(p.Name))
                {
                    // un utente uguale a un nominativo non si toglie: sparirebbe il nominativo da tutto il registro
                    if (!(p.Name.EndsWith("User", StringComparison.OrdinalIgnoreCase) && CallLike.IsMatch(p.Value.GetString()!))) sec.Add(p.Value.GetString()!);
                }
                else if (p.Name.Contains("Locator", StringComparison.OrdinalIgnoreCase)) loc.Add(p.Value.GetString()!);
            }
        }
        using var doc = JsonDocument.Parse(json);
        Walk(doc.RootElement);
        return (sec, loc);
    }

    /// <summary>Cartella personale: contiene il nome utente del computer, che può essere un nome vero.</summary>
    static readonly string Home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile).TrimEnd('/', '\\');
    static readonly Regex Mail = new(@"[\w.+-]+@[\w-]+(\.[\w-]+)+", RegexOptions.CultureInvariant);
    static readonly Regex UrlUser = new(@"(://)[^/\s?#""]+@", RegexOptions.CultureInvariant);   // https://utente:password@server
    static readonly Regex KeyValue = new(@"(?i)\b(pass(word|wd)?|pwd|api_?key|key|token|secret|code)(""?\s*[=:]\s*""?)([^\s&""',;]+)", RegexOptions.CultureInvariant);

    /// <summary>Toglie da un testo password, chiavi ed e-mail e accorcia il locatore preciso.</summary>
    public string Scrub(string s)
    {
        foreach (var x in _secrets) s = s.Replace(x, "(tolto)", StringComparison.Ordinal);
        foreach (var l in _locators) s = s.Replace(l, l[..6], StringComparison.OrdinalIgnoreCase);
        if (Home.Length > 3)
        {
            s = s.Replace(Home, "~", StringComparison.OrdinalIgnoreCase);
            if (Home.Contains('\\')) s = s.Replace(Home.Replace("\\", "\\\\"), "~", StringComparison.OrdinalIgnoreCase);   // nel JSON le barre sono raddoppiate
        }
        if (s.IndexOf('@') >= 0) s = Mail.Replace(UrlUser.Replace(s, "$1(tolto)@"), "(e-mail)");
        if (s.IndexOf('=') >= 0 || s.IndexOf(':') >= 0) s = KeyValue.Replace(s, "$1$3(tolto)");
        return s;
    }

    /// <summary>Scrive una riga. <paramref name="collapse"/>: le righe uguali e ravvicinate si contano invece di ripeterle.</summary>
    public void Write(LogTopic topic, string source, string text, bool collapse = false)
    {
        if ((_topics & (int)topic) == 0 || _stop) return;
        try
        {
            var now = DateTime.UtcNow;
            if (collapse)
            {
                lock (_seen)
                {
                    if (_seen.TryGetValue((source, text), out var v))
                    {
                        if ((now - v.At).TotalSeconds < RepeatSeconds) { _seen[(source, text)] = (v.At, v.Hidden + 1); return; }
                        _seen[(source, text)] = (now, 0);
                        if (v.Hidden > 0) text += $"  [uguale altre {v.Hidden} volte]";
                    }
                    else
                    {
                        if (_seen.Count > 2000) _seen.Clear();
                        _seen[(source, text)] = (now, 0);
                    }
                }
            }
            if (Interlocked.Increment(ref _queued) > MaxQueue) { Interlocked.Decrement(ref _queued); Interlocked.Increment(ref _dropped); return; }
            // prima si toglie ciò che è privato, poi si taglia: un segreto tagliato a metà non si riconoscerebbe più
            text = Scrub(text).Replace("\r", "\\r").Replace("\n", "\\n");
            if (text.Length > MaxLine) text = text[..MaxLine] + "…";
            _q.Enqueue(now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture) + " [" + Name(topic) + "] " + source + ": " + text);
            _wake.Set();
        }
        catch { /* il registro non deve mai fermare il programma */ }
    }

    static string Name(LogTopic t) => t switch
    {
        LogTopic.Radio => "radio", LogTopic.Audio => "audio", LogTopic.Net => "rete", LogTopic.Pan => "panadapter", LogTopic.Contest => "contest", _ => "generale",
    };

    /// <summary>Azione da dare ai ganci «Trace» di radio, porte e reti.</summary>
    public Action<string> Tap(LogTopic topic, string source, bool collapse = true) => s =>
    {
        if (!On(topic)) return;
        // scopio delle Icom: decine di blocchi al secondo, si contano soltanto
        if (IsScopeFrame(s)) s = "RX dati dello scopio";
        Write(topic, source, s, collapse);
    };

    /// <summary>Riga esadecimale con un blocco CI-V dello scopio (FE FE .. .. 27 00).</summary>
    public static bool IsScopeFrame(string s)
    {
        if (!s.StartsWith("RX ", StringComparison.Ordinal)) return false;
        for (int i = s.IndexOf("FE FE ", StringComparison.Ordinal); i >= 0 && i + 17 <= s.Length; i = s.IndexOf("FE FE ", i + 3, StringComparison.Ordinal))
            if (string.CompareOrdinal(s, i + 12, "27 00", 0, 5) == 0) return true;
        return false;
    }

    void Loop()
    {
        while (!_stop) { _wake.WaitOne(1000); Drain(); if (!_stop) Thread.Sleep(100); }   // a gruppi: poche scritture su disco
    }

    void Drain()
    {
        lock (_io)
        {
            if (_q.IsEmpty) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
                var fs = Open();
                try
                {
                    var sb = new StringBuilder();
                    while (_q.TryDequeue(out var l))
                    {
                        Interlocked.Decrement(ref _queued);
                        sb.Append(l).Append('\n');
                        if (sb.Length < 60_000) continue;
                        Put(ref fs, sb);
                    }
                    var lost = Interlocked.Exchange(ref _dropped, 0);
                    if (lost > 0) sb.Append($"(scartate {lost} righe: il disco non stava dietro)\n");
                    Put(ref fs, sb);
                }
                finally { fs.Dispose(); }
            }
            catch { while (_q.TryDequeue(out _)) Interlocked.Decrement(ref _queued); }   // disco pieno o protetto: si perde il registro, non il programma
        }
    }

    FileStream Open() => new(_file, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);

    void Put(ref FileStream fs, StringBuilder sb)
    {
        if (sb.Length == 0) return;
        var b = Encoding.UTF8.GetBytes(sb.ToString()); sb.Clear();
        if (fs.Length > 0 && fs.Length + b.Length > _maxBytes)
        {
            fs.Dispose();
            if (_files == 1) File.Delete(_file);
            for (int i = _files - 1; i >= 1; i--) { var from = i == 1 ? _file : _file + "." + (i - 1); if (File.Exists(from)) File.Move(from, _file + "." + i, true); }
            fs = Open();
        }
        fs.Write(b, 0, b.Length); fs.Flush();
    }

    /// <summary>Scrive subito quello che è in coda (chiusura, errore grave, file di diagnosi).</summary>
    public void Flush() => Drain();

    /// <summary>Cancella i file del registro.</summary>
    public void Clear()
    {
        lock (_io) { while (_q.TryDequeue(out _)) Interlocked.Decrement(ref _queued); foreach (var f in Files) try { File.Delete(f); } catch { } }
        lock (_seen) _seen.Clear();
    }

    public void Dispose() { _stop = true; _wake.Set(); Drain(); }
}
