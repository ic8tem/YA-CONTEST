// YA-CONTEST — GPL-3.0-or-later
// Client della chat ON4KST (porta 23001). Regole di buona educazione verso il server:
// riconnessione con attesa crescente (30 s → 15 min), mai in ciclo stretto; nessun messaggio automatico in chat:
// ogni invio parte da un clic o da Invio dell'operatore.
using System.Net.Sockets;
using System.Text;

namespace YaContest.Vhf.Kst;

public sealed class KstClient : IKstClient
{
    readonly string _host; readonly int _port;
    string _call = "", _password = "", _client = "YA-CONTEST-VHF";
    int _room = 2;
    TcpClient? _tcp; StreamWriter? _w;
    CancellationTokenSource? _cts;
    readonly object _wl = new();

    public event Action<KstFrame>? Frame;
    public event Action<string>? Status;
    public bool Connected { get; private set; }
    public bool Active => _cts != null;
    public int Room => _room;

    public KstClient(string host = KstProtocol.Host, int port = KstProtocol.Port) { _host = host; _port = port; }

    public void Start(string call, string password, int room, string clientName)
    {
        Stop();
        _call = call; _password = password; _room = room; _client = clientName;
        _cts = new CancellationTokenSource();
        _ = RunAsync(_cts.Token);
    }

    async Task RunAsync(CancellationToken ct)
    {
        var wait = TimeSpan.FromSeconds(30);
        while (!ct.IsCancellationRequested)
        {
            bool loggedIn = false;
            try
            {
                Status?.Invoke($"collegamento a {_host}:{_port}…");
                _tcp = new TcpClient();
                using (var to = CancellationTokenSource.CreateLinkedTokenSource(ct)) { to.CancelAfter(15000); await _tcp.ConnectAsync(_host, _port, to.Token); }
                var s = _tcp.GetStream();
                _w = new StreamWriter(s, new UTF8Encoding(false)) { NewLine = "\r\n", AutoFlush = true };
                using var r = new StreamReader(s, Encoding.UTF8);
                Send(KstProtocol.Login(_call, _password, _room, _client));
                var lastSent = DateTime.UtcNow;
                var keep = Task.Run(async () =>
                {
                    // riga vuota ogni 60 s, come i client noti: tiene viva la connessione dietro i NAT
                    while (!ct.IsCancellationRequested && _tcp?.Connected == true) { await Task.Delay(60000, ct); Send(""); }
                }, ct);
                while (!ct.IsCancellationRequested)
                {
                    var line = await r.ReadLineAsync().WaitAsync(ct);
                    if (line == null) break;
                    var f = KstProtocol.Parse(line);
                    if (f.Kind == KstFrameKind.KeepAlive) { Send(KstProtocol.KeepAliveReply); continue; }
                    if (f.Kind == KstFrameKind.LoginStatus)
                    {
                        if (f.Status != 100) { Status?.Invoke("ON4KST: " + KstProtocol.LoginText(f.Status)); Connected = false; if (f.Status is 101 or 114 or 103) { Stop(); return; } break; }
                        loggedIn = Connected = true; wait = TimeSpan.FromSeconds(30);
                        Send(KstProtocol.SettingsDone(_room));
                        Status?.Invoke("ON4KST: collegato");
                    }
                    Frame?.Invoke(f);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { return; }
            catch (Exception ex) { Status?.Invoke("ON4KST: " + ex.Message); }
            Connected = false;
            try { _tcp?.Dispose(); } catch { }
            if (ct.IsCancellationRequested) return;
            if (loggedIn) wait = TimeSpan.FromSeconds(30);
            Status?.Invoke($"ON4KST: scollegato, nuovo tentativo fra {wait.TotalSeconds:0} s");
            try { await Task.Delay(wait, ct); } catch { return; }
            wait = TimeSpan.FromSeconds(Math.Min(900, wait.TotalSeconds * 2));
        }
    }

    public void Send(string line)
    {
        lock (_wl) { try { _w?.WriteLine(line); } catch { } }
    }

    public void Say(string text) => Send(KstProtocol.Message(_room, text));
    public void SayTo(string call, string text) => Send(KstProtocol.DirectMessage(_room, call, text));

    public void Stop()
    {
        _cts?.Cancel(); _cts = null;
        if (Connected) Send(KstProtocol.Message(_room, "/QUIT"));
        Connected = false;
        try { _tcp?.Dispose(); } catch { }
        _tcp = null;
    }

    public void Dispose() => Stop();
}
