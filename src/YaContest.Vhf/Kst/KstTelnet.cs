// YA-CONTEST — GPL-3.0-or-later
// ON4KST col telnet classico (porta 23000), come NBMODES-IC8TEM (widgets/NbmKstChat.cpp, GPL-3, IC8TEM), già
// collaudato dall'utente: login col nominativo e poi la password, stanza scelta col numero del menu, tabella utenti
// con «/show users», messaggi diretti con «/cq NOMINATIVO testo». Riconoscimento delle righe portato da NBMODES.
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Vhf.Kst;

public interface IKstClient : IDisposable
{
    event Action<KstFrame>? Frame;
    event Action<string>? Status;
    bool Connected { get; }
    /// <summary>Collegato, o sta provando da solo a collegarsi.</summary>
    bool Active { get; }
    void Start(string call, string password, int room, string clientName);
    void Stop();
    void Say(string text);
    void SayTo(string call, string text);
}

public static class KstTelnetParser
{
    // «1056 IC8TEM  Costy> testo», «1056Z DM5KM Klaus> (IC8TEM) pse sked», «IK7XYZ: hello», «1421 IK7XYZ testo»
    static readonly Regex Named = new(@"^\s*(?:(\d{3,4})Z?\s+)?([A-Z]{0,2}\d[A-Z0-9]*[A-Z](?:/[A-Z0-9]+)?)\s+([^>]{0,40}?)\s*>\s?(.*)$", RegexOptions.IgnoreCase);
    static readonly Regex Plain = new(@"^\s*(?:(\d{3,4})Z?\s+)?([A-Z]{0,2}\d[A-Z0-9]*[A-Z](?:/[A-Z0-9]+)?)\s*[:>]?\s+(.*\S)\s*$", RegexOptions.IgnoreCase);
    static readonly Regex To = new(@"^\(\s*([A-Z0-9/]{3,})\s*\)\s*(.*)$", RegexOptions.IgnoreCase);
    static readonly Regex Prompt = new(@"^\s*\d{3,4}Z?\s+\S+\s+.*\bchat>\s*$", RegexOptions.IgnoreCase);
    // riga della tabella utenti: nominativo (fra parentesi = assente) + locatore (4/6) + nome
    static readonly Regex User = new(@"^\s*(\()?([A-Z]{0,2}\d[A-Z0-9]*[A-Z](?:/[A-Z0-9]+)?)\)?\s+([A-R]{2}\d{2}(?:[A-X]{2})?)\b\s*(.*)$", RegexOptions.IgnoreCase);

    public static bool IsPrompt(string line) => Prompt.IsMatch(line);

    public static KstUser? ParseUser(string line)
    {
        if (line.Contains('>')) return null;
        var m = User.Match(line);
        if (!m.Success || m.Groups[2].Value.Length < 3) return null;
        return new KstUser(m.Groups[2].Value.ToUpperInvariant(), m.Groups[4].Value.Trim(), m.Groups[3].Value.ToUpperInvariant(), m.Groups[1].Success ? 1 : 0);
    }

    public static KstChat? ParseMessage(string line, DateTime nowUtc)
    {
        string hhmm, from, name, text;
        var m = Named.Match(line);
        if (m.Success && m.Groups[3].Value.Count(c => c == ' ') <= 3)
        { hhmm = m.Groups[1].Value; from = m.Groups[2].Value; name = m.Groups[3].Value.Trim(); text = m.Groups[4].Value.Trim(); }
        else
        {
            m = Plain.Match(line);
            if (!m.Success) return null;
            hhmm = m.Groups[1].Value; from = m.Groups[2].Value; name = ""; text = m.Groups[3].Value.Trim();
        }
        if (from.Length < 3 || text.Length == 0) return null;
        var to = "";
        var t = To.Match(text);
        if (t.Success) { to = t.Groups[1].Value.ToUpperInvariant(); text = t.Groups[2].Value.Trim(); }
        var time = nowUtc;
        if (hhmm.Length >= 3 && int.TryParse(hhmm[..^2], out var h) && int.TryParse(hhmm[^2..], out var mi) && h < 24 && mi < 60)
            time = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, h, mi, 0, DateTimeKind.Utc);
        // un messaggio non arriva dal futuro: scritto alle 2359 e letto alle 0000 è di ieri (o di domani, se l'orologio di qui è indietro)
        if (time > nowUtc.AddHours(12)) time = time.AddDays(-1); else if (time < nowUtc.AddHours(-23)) time = time.AddDays(1);
        // il testo diretto resta con «(DEST)» davanti, come lo scrive la chat
        return new KstChat(time, from.ToUpperInvariant(), name, to.Length > 0 ? $"({to}) {text}" : text, to, false);
    }
}

public sealed class KstTelnetClient : IKstClient
{
    readonly string _host; readonly int _port;
    string _call = "", _password = "";
    int _room = 2;
    TcpClient? _tcp; Stream? _s;
    CancellationTokenSource? _cts;
    readonly object _wl = new();

    public event Action<KstFrame>? Frame;
    public event Action<string>? Status;
    public bool Connected { get; private set; }
    public bool Active => _cts != null;

    public KstTelnetClient(string host = KstProtocol.Host, int port = 23000) { _host = host; _port = port; }

    public void Start(string call, string password, int room, string clientName)
    {
        Stop();
        _call = call; _password = password; _room = room;
        _cts = new CancellationTokenSource();
        _ = RunAsync(_cts.Token);
    }

    void Write(string line)
    {
        lock (_wl) { try { var b = Encoding.UTF8.GetBytes(line + "\r\n"); _s?.Write(b, 0, b.Length); } catch { } }
    }

    async Task RunAsync(CancellationToken ct)
    {
        int failures = 0;
        while (!ct.IsCancellationRequested)
        {
            var since = DateTime.UtcNow;
            bool open = true;   // questo collegamento: TcpClient.Connected non va bene, in .NET 8 dopo un secondo di silenzio è falso
            try
            {
                Status?.Invoke($"collegamento a {_host}:{_port}…");
                _tcp = new TcpClient();
                using (var to = CancellationTokenSource.CreateLinkedTokenSource(ct)) { to.CancelAfter(15000); await _tcp.ConnectAsync(_host, _port, to.Token); }
                _s = _tcp.GetStream();
                bool sentCall = false, sentPwd = false, joined = false, inTable = false;
                DateTime lastTableLine = default, lastUsers = default;
                var buf = new StringBuilder();
                var rbuf = new byte[4096];
                while (!ct.IsCancellationRequested)
                {
                    using var tick = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    tick.CancelAfter(1000);
                    int n;
                    try { n = await _s.ReadAsync(rbuf, tick.Token); }
                    catch (OperationCanceledException) when (!ct.IsCancellationRequested) { n = -1; }
                    if (n == 0) break;
                    if (n > 0) buf.Append(Encoding.UTF8.GetString(rbuf, 0, n));
                    var low = buf.ToString().ToLowerInvariant();
                    // login: prima il nominativo, poi la password (i prompt non hanno fine riga)
                    if (!sentCall && (low.Contains("login") || low.Contains("call") || low.Contains("user name")))
                    {
                        Write(_call); sentCall = true; buf.Clear();
                        Status?.Invoke("ON4KST: accesso come " + _call);
                        _ = Task.Delay(2500, ct).ContinueWith(_ =>
                        {
                            if (ct.IsCancellationRequested || !open) return;
                            Write(_room.ToString());   // stanza (numero del menu)
                            joined = true; Connected = true; failures = 0;
                            Status?.Invoke("ON4KST: collegato");
                            Write("/show users"); lastUsers = DateTime.UtcNow;
                            Frame?.Invoke(new KstFrame(KstFrameKind.LoginStatus, Status: 100));
                        }, TaskScheduler.Default);
                        continue;
                    }
                    if (sentCall && !sentPwd && low.Contains("password") && _password.Length > 0) { Write(_password); sentPwd = true; buf.Clear(); continue; }
                    string s;
                    while ((s = buf.ToString()).IndexOf('\n') is var nl and >= 0)
                    {
                        var raw = s[..nl].Replace("\r", "").Replace("\a", "");
                        buf.Remove(0, nl + 1);
                        if (raw.Trim().Length == 0) continue;
                        if (low.Contains("wrong password") || raw.Contains("Wrong password", StringComparison.OrdinalIgnoreCase))
                        { Status?.Invoke("ON4KST: password errata"); Stop(); return; }
                        if (KstTelnetParser.IsPrompt(raw)) continue;
                        if (KstTelnetParser.ParseUser(raw) is { } u)
                        {
                            if (!inTable) { inTable = true; Frame?.Invoke(new KstFrame(KstFrameKind.UserListStart)); }
                            lastTableLine = DateTime.UtcNow;
                            Frame?.Invoke(new KstFrame(KstFrameKind.UserList, User: u));
                            continue;
                        }
                        if (joined && KstTelnetParser.ParseMessage(raw, DateTime.UtcNow) is { } c) Frame?.Invoke(new KstFrame(KstFrameKind.Chat, Chat: c));
                    }
                    // fine della tabella utenti: 2,5 s senza righe-utente
                    if (inTable && (DateTime.UtcNow - lastTableLine).TotalSeconds > 2.5) { inTable = false; Frame?.Invoke(new KstFrame(KstFrameKind.UserListEnd)); }
                    // elenco utenti aggiornato ogni 2 minuti (una riga sola, nessun carico per il server)
                    if (joined && (DateTime.UtcNow - lastUsers).TotalMinutes >= 2) { Write("/show users"); lastUsers = DateTime.UtcNow; }
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
            catch (Exception ex) { Status?.Invoke("ON4KST: " + ex.Message); }
            open = false; Connected = false;
            try { _tcp?.Dispose(); } catch { }
            if (ct.IsCancellationRequested) return;
            if ((DateTime.UtcNow - since).TotalMinutes > 2) failures = 0;
            failures++;
            var wait = Math.Min(900, 30 << Math.Min(failures - 1, 5));
            Status?.Invoke($"ON4KST: scollegato, nuovo tentativo fra {wait} s");
            try { await Task.Delay(TimeSpan.FromSeconds(wait), ct); } catch { return; }
        }
    }

    public void Say(string text) { if (Connected) Write(text.Replace("\r", " ").Replace("\n", " ")); }
    public void SayTo(string call, string text) => Say($"/cq {call.ToUpperInvariant()} {text}");

    public void Stop()
    {
        _cts?.Cancel(); _cts = null;
        if (Connected) Write("/quit");
        Connected = false;
        try { _tcp?.Dispose(); } catch { }
        _tcp = null; _s = null;
    }

    public void Dispose() => Stop();
}
