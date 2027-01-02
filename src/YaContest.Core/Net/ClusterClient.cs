// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Net;

/// <summary>Uno spot da DX cluster o Reverse Beacon Network.</summary>
public sealed record Spot(double FreqKHz, string Call, string Spotter, string Comment, DateTime TimeUtc, bool IsRbn, int? Snr, int? Wpm)
{
    /// <summary>Modo indicato nel commento (CW, RTTY, FT8, FT4, PSK31, SSB...) se presente.</summary>
    public string Mode { get; init; } = "";
    /// <summary>Tipo di spot RBN (CQ, DX, BEACON, NCDXF B) se presente.</summary>
    public string RbnType { get; init; } = "";
    /// <summary>Locatore dello spotter, se nel commento (cluster VHF).</summary>
    public string Locator { get; init; } = "";
}

/// <summary>Parser delle righe "DX de ..." di DX cluster (DXSpider, AR-Cluster, CC Cluster) e RBN/skimmer.</summary>
public static class SpotParser
{
    static readonly Regex DxRx = new(@"^DX de\s+(?<spotter>[A-Z0-9/\-#_]+):?\s*(?<freq>\d+(?:\.\d+)?)\s+(?<call>[A-Z0-9/]+)\s*(?<comment>.*?)\s*(?<time>\d{4})Z(?:\s+(?<loc>[A-R]{2}\d{2}))?\s*$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex SnrRx = new(@"(?<!\S)(-?\d{1,3})\s*dB\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex WpmRx = new(@"\b(\d{1,3})\s*(WPM|BPS)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex ModeRx = new(@"\b(CW|RTTY|FT8|FT4|PSK31|PSK63|PSK125|MSK144|JT65|SSB|USB|LSB|FM|AM)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex TypeRx = new(@"\b(CQ|DX|BEACON|NCDXF B)\s*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <param name="nowUtc">Data di riferimento per l'ora hhmmZ (se l'ora è "nel futuro" di oltre un'ora, si usa il giorno prima).</param>
    public static Spot? Parse(string line, DateTime? nowUtc = null)
    {
        var m = DxRx.Match(line.Trim());
        if (!m.Success) return null;
        var now = nowUtc ?? DateTime.UtcNow;
        double f = double.Parse(m.Groups["freq"].Value, CultureInfo.InvariantCulture);
        var hhmm = m.Groups["time"].Value;
        int h = int.Parse(hhmm.Substring(0, 2), CultureInfo.InvariantCulture), mi = int.Parse(hhmm.Substring(2), CultureInfo.InvariantCulture);
        var t = h < 24 && mi < 60 ? new DateTime(now.Year, now.Month, now.Day, h, mi, 0, DateTimeKind.Utc) : now;
        if (t > now.AddHours(1)) t = t.AddDays(-1);
        var spotter = m.Groups["spotter"].Value.ToUpperInvariant();
        var comment = m.Groups["comment"].Value.Trim();
        bool rbn = spotter.EndsWith("-#") || Regex.IsMatch(comment, @"\bdB\b.*\b(WPM|BPS)\b", RegexOptions.IgnoreCase);
        int? snr = null, wpm = null;
        var ms = SnrRx.Match(comment); if (ms.Success) snr = int.Parse(ms.Groups[1].Value, CultureInfo.InvariantCulture);
        var mw = WpmRx.Match(comment); if (mw.Success) wpm = int.Parse(mw.Groups[1].Value, CultureInfo.InvariantCulture);
        var mm = ModeRx.Match(comment);
        var mt = rbn ? TypeRx.Match(comment) : Match.Empty;
        return new Spot(f, m.Groups["call"].Value.ToUpperInvariant(), spotter, comment, t, rbn, snr, wpm)
        {
            Mode = mm.Success ? mm.Groups[1].Value.ToUpperInvariant() : "",
            RbnType = mt.Success ? mt.Groups[1].Value.ToUpperInvariant() : "",
            Locator = m.Groups["loc"].Success ? m.Groups["loc"].Value.ToUpperInvariant() : "",
        };
    }
}

/// <summary>
/// Client telnet per DX cluster e RBN (telnet.reversebeacon.net:7000 CW, :7001 digitale): login automatico
/// con il nominativo, riconnessione automatica, comandi iniziali opzionali (es. "set/skimmer", "set/ft8").
/// </summary>
public sealed class ClusterClient : IDisposable
{
    public string Host { get; }
    public int Port { get; }
    public string Call { get; }
    public string Password { get; set; } = "";
    public List<string> InitCommands { get; } = new();
    public TimeSpan ReconnectDelay { get; set; } = TimeSpan.FromSeconds(10);
    public TimeSpan ConnectTimeout { get; set; } = TimeSpan.FromSeconds(20);
    /// <summary>Dopo tanto silenzio si manda una riga vuota: se dall'altra parte non c'è più nessuno, il sistema se ne accorge.</summary>
    public TimeSpan ProbeAfter { get; set; } = TimeSpan.FromMinutes(2);
    /// <summary>Dopo tanto silenzio, nonostante le righe vuote, ci si ricollega: un cluster vivo qualcosa dice sempre.</summary>
    public TimeSpan SilenceLimit { get; set; } = TimeSpan.FromMinutes(15);
    public bool IsConnected => _tcp?.Connected == true;
    public string LastStatus { get; private set; } = "Non connesso";

    public event Action<Spot>? SpotReceived;
    public event Action<string>? LineReceived;
    public event Action<string>? StatusChanged;

    TcpClient? _tcp;
    NetworkStream? _stream;
    CancellationTokenSource? _cts;
    Task? _loop;
    readonly SemaphoreSlim _writeLock = new(1, 1);

    public ClusterClient(string host, int port, string call)
    {
        Host = host; Port = port; Call = call.Trim().ToUpperInvariant();
    }

    public void Start()
    {
        if (_loop != null) return;
        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => RunAsync(_cts.Token));
    }

    void SetStatus(string s) { LastStatus = s; StatusChanged?.Invoke(s); }

    async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                SetStatus($"Connessione a {Host}:{Port}...");
                _tcp = new TcpClient();
                using (var limit = CancellationTokenSource.CreateLinkedTokenSource(ct))
                {
                    limit.CancelAfter(ConnectTimeout);
                    try { await _tcp.ConnectAsync(Host, Port, limit.Token).ConfigureAwait(false); }
                    catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new TimeoutException($"{Host} non risponde"); }
                }
                TcpKeepAlive.Set(_tcp.Client);
                _stream = _tcp.GetStream();
                SetStatus($"Connesso a {Host}:{Port}");
                SetStatus(await ReadLoopAsync(_stream, ct).ConfigureAwait(false) ? "Connessione chiusa dal server"
                    : $"{Host} non manda più niente da {SilenceLimit.TotalMinutes:0} minuti: mi ricollego");
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex) { SetStatus($"Errore: {ex.Message}"); }
            finally { try { _tcp?.Dispose(); } catch { } _tcp = null; _stream = null; }
            try { await Task.Delay(ReconnectDelay, ct).ConfigureAwait(false); } catch (OperationCanceledException) { break; }
        }
        SetStatus("Non connesso");
    }

    /// <summary>Vero = ha chiuso il server; falso = troppo silenzio.</summary>
    async Task<bool> ReadLoopAsync(NetworkStream s, CancellationToken ct)
    {
        var buf = new byte[4096];
        var line = new StringBuilder();
        bool loggedIn = false, passwordSent = false;
        using var reg = ct.Register(() => { try { _tcp?.Dispose(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            var read = s.ReadAsync(buf, 0, buf.Length); var quiet = System.Diagnostics.Stopwatch.StartNew();
            while (await Task.WhenAny(read, Task.Delay(ProbeAfter, ct)).ConfigureAwait(false) != read)
            {
                if (ct.IsCancellationRequested) return true;
                if (quiet.Elapsed >= SilenceLimit) { _ = read.ContinueWith(t => t.Exception, TaskScheduler.Default); return false; }
                if (loggedIn) _ = SendAsync("");   // prima del nominativo no: sarebbe una risposta sbagliata
            }
            int n = await read.ConfigureAwait(false);
            if (n <= 0) return true;
            foreach (var ch in Encoding.Latin1.GetString(buf, 0, n))
            {
                if (ch == '\n')
                {
                    var l = line.ToString().TrimEnd('\r');
                    line.Clear();
                    LineReceived?.Invoke(l);
                    var sp = SpotParser.Parse(l);
                    if (sp != null) SpotReceived?.Invoke(sp);
                }
                else if (ch != '\0' && ch != 0xFF) line.Append(ch);
            }
            // prompt senza fine riga: login e password
            var pending = line.ToString();
            if (!loggedIn && Regex.IsMatch(pending, @"(login|call|callsign)\s*:\s*$", RegexOptions.IgnoreCase))
            {
                await SendAsync(Call).ConfigureAwait(false);
                loggedIn = true; line.Clear();
                foreach (var c in InitCommands) await SendAsync(c).ConfigureAwait(false);
            }
            else if (loggedIn && !passwordSent && Password.Length > 0 && Regex.IsMatch(pending, @"password\s*:\s*$", RegexOptions.IgnoreCase))
            {
                await SendAsync(Password).ConfigureAwait(false);
                passwordSent = true; line.Clear();
            }
        }
        return true;
    }

    /// <summary>Invia un comando al cluster (es. "DX 14025 IK0ABC 599"). Falso se non connesso.</summary>
    public async Task<bool> SendAsync(string command)
    {
        var s = _stream;
        if (s == null || PracticeLog.Silent) return false;
        var data = Encoding.Latin1.GetBytes(command + "\r\n");
        await _writeLock.WaitAsync().ConfigureAwait(false);
        try { await s.WriteAsync(data, 0, data.Length).ConfigureAwait(false); return true; }
        catch (Exception) { return false; }
        finally { _writeLock.Release(); }
    }

    public void Stop()
    {
        _cts?.Cancel();
        try { _tcp?.Dispose(); } catch { }
        try { _loop?.Wait(2000); } catch { }
        _loop = null;
    }

    public void Dispose() { Stop(); _cts?.Dispose(); _writeLock.Dispose(); }
}

/// <summary>Messaggio di una chat (es. ON4KST).</summary>
public sealed record ChatMessage(DateTime TimeUtc, string From, string FromName, string To, string Text, string Locator);

/// <summary>
/// Interfaccia per le chat VHF (ON4KST). TODO: implementazione del protocollo ON4KST (fuori dal perimetro della v0.1).
/// </summary>
public interface IChatClient : IDisposable
{
    bool IsConnected { get; }
    event Action<ChatMessage>? MessageReceived;
    event Action<IReadOnlyList<(string Call, string Locator)>>? UsersChanged;
    Task ConnectAsync(string call, string password, string room, CancellationToken ct = default);
    Task SendAsync(string to, string text);
}
