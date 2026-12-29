// YA-CONTEST — GPL-3.0-or-later
// Prove del collegamento LAN Kenwood (KNS) con un TS-890S / TS-990S finto in processo, che fa il lato radio come
// descritto nei manuali "PC CONTROL COMMAND Reference Guide" (LAN COMMUNICATION PROCEDURES, ##CN, ##ID, ##UE, ##TI):
// ##CN; → ##CN1; (##CN0; se c'è già un collegamento), ##ID… → ##ID1;/##ID0;, comandi CAT solo dopo l'accesso, chiusura
// del TCP dopo un periodo senza traffico (10 s sulla radio vera, più corto qui).
#pragma warning disable xUnit1031
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Kenwood;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

/// <summary>Radio Kenwood finta sulla LAN: una sessione alla volta, come la radio vera.</summary>
sealed class FakeKenwoodLanRadio : IDisposable
{
    readonly TcpListener _l = new(IPAddress.Loopback, 0);
    readonly KenwoodLanModel _model;
    readonly object _lock = new();
    TcpClient? _session;           // collegamento che ha fatto ##CN con successo
    volatile bool _running = true;
    readonly List<TcpClient> _all = new();

    public string AdminUser = "kenwood", AdminPass = "admin";
    public string RegUser = "ic8tem", RegPass = "secret12", RegUserTi = "1", RegUserUe = "1";
    public int IdleTimeoutMs = 10000;
    public long Freq = 14025000;
    public int Port => ((IPEndPoint)_l.LocalEndpoint).Port;
    public int Logins, PsCount, CnRefused;
    /// <summary>Stato VoIP impostato con ##VP0/1/2 (la radio risponde ripetendo il comando).</summary>
    public volatile int VoipMode;
    public readonly List<string> Received = new();

    public FakeKenwoodLanRadio(KenwoodLanModel model = KenwoodLanModel.Ts890)
    {
        _model = model;
        _l.Start();
        new Thread(Accept) { IsBackground = true, Name = "finta TS LAN" }.Start();
    }

    void Accept()
    {
        while (_running)
        {
            TcpClient c;
            try { c = _l.AcceptTcpClient(); } catch { return; }
            lock (_lock) _all.Add(c);
            new Thread(() => Serve(c)) { IsBackground = true }.Start();
        }
    }

    public bool HasSession { get { lock (_lock) return _session != null; } }

    /// <summary>Chiude la sessione attiva (radio riavviata, rete caduta).</summary>
    public void DropSession()
    {
        TcpClient? s;
        lock (_lock) { s = _session; _session = null; }
        try { s?.Client.Shutdown(SocketShutdown.Both); } catch { }
        s?.Dispose();
    }

    /// <summary>Manda dati non richiesti alla sessione (uscita AI, messaggi ##).</summary>
    public void Push(string text)
    {
        TcpClient? s;
        lock (_lock) s = _session;
        var b = Encoding.ASCII.GetBytes(text);
        s?.GetStream().Write(b, 0, b.Length);
    }

    void Serve(TcpClient c)
    {
        var ns = c.GetStream();
        var sb = new StringBuilder();
        var buf = new byte[1024];
        bool connected = false, loggedIn = false;
        var last = Stopwatch.StartNew();
        void Send(string s) { var b = Encoding.ASCII.GetBytes(s); ns.Write(b, 0, b.Length); }
        try
        {
            while (_running)
            {
                if (!c.Client.Poll(50_000, SelectMode.SelectRead))
                {
                    if (last.ElapsedMilliseconds > IdleTimeoutMs) break;   // "no communications for 10 seconds"
                    continue;
                }
                int n = ns.Read(buf, 0, buf.Length);
                if (n == 0) break;
                last.Restart();
                sb.Append(Encoding.ASCII.GetString(buf, 0, n));
                int semi;
                while ((semi = sb.ToString().IndexOf(';')) >= 0)
                {
                    var cmd = sb.ToString(0, semi + 1);
                    sb.Remove(0, semi + 1);
                    lock (Received) Received.Add(cmd.StartsWith("##ID") ? "##ID" : cmd);
                    if (cmd == "##CN;")
                    {
                        lock (_lock)
                        {
                            if (_session != null && _session != c) { Interlocked.Increment(ref CnRefused); Send("##CN0;"); continue; }
                            _session = c;
                        }
                        connected = true; Send("##CN1;");
                    }
                    else if (cmd.StartsWith("##ID"))
                    {
                        if (!connected) continue;
                        var (ok, isUser) = CheckLogin(cmd);
                        // accesso rifiutato: la sessione si libera subito (la radio chiude), così un nuovo client non trova
                        // ancora «occupato» mentre questo thread non ha finito (corsa vista sui server di GitHub)
                        if (!ok) { lock (_lock) if (_session == c) _session = null; Send("##ID0;"); continue; }
                        loggedIn = true; Interlocked.Increment(ref Logins);
                        Send("##ID1;");
                        if (isUser) Send("##UE" + RegUserUe + ";##TI" + RegUserTi + ";");
                    }
                    else if (!loggedIn) { /* prima dell'accesso la radio ignora i comandi CAT */ }
                    else if (cmd == "FA;") Send("FA" + Interlocked.Read(ref Freq).ToString("00000000000") + ";");
                    else if (cmd.StartsWith("FA") && cmd.Length == 14) Interlocked.Exchange(ref Freq, long.Parse(cmd.Substring(2, 11)));
                    else if (cmd == "PS;") { Interlocked.Increment(ref PsCount); Send("PS1;"); }
                    else if (cmd == "ID;") Send(_model == KenwoodLanModel.Ts990 ? "ID024;" : "ID024;");
                    else if (cmd == "##ST;") Send("##ST000102000000;");
                    else if (cmd == "##VP;") Send("##VP" + VoipMode + ";");
                    else if (cmd.Length == 6 && cmd.StartsWith("##VP") && cmd[4] is >= '0' and <= '2') { VoipMode = cmd[4] - '0'; Send(cmd); }
                    else Send("?;");
                }
            }
        }
        catch { }
        lock (_lock) if (_session == c) _session = null;
        try { c.Dispose(); } catch { }
    }

    (bool Ok, bool IsUser) CheckLogin(string cmd)
    {
        try
        {
            var body = cmd.Substring(4, cmd.Length - 5);
            if (_model == KenwoodLanModel.Ts990)
            {
                // ##ID P1(1-8) P2(1-8) account password ;
                int lu = body[0] - '0', lp = body[1] - '0';
                if (lu < 1 || lu > 8 || lp < 1 || lp > 8 || body.Length != 2 + lu + lp) return (false, false);
                return (body.Substring(2, lu) == AdminUser && body.Substring(2 + lu, lp) == AdminPass, false);
            }
            // ##ID P1(0 amministratore / 1 utente) P2P2 P3P3 account password ;
            char type = body[0];
            int u = int.Parse(body.Substring(1, 2)), p = int.Parse(body.Substring(3, 2));
            if (u < 1 || u > 32 || p < 1 || p > 32 || body.Length != 5 + u + p) return (false, false);
            string acc = body.Substring(5, u), pw = body.Substring(5 + u, p);
            if (type == '0') return (acc == AdminUser && pw == AdminPass, false);
            if (type == '1') return (acc == RegUser && pw == RegPass, true);
            return (false, false);
        }
        catch { return (false, false); }
    }

    public void Dispose()
    {
        _running = false;
        try { _l.Stop(); } catch { }
        lock (_lock) foreach (var c in _all) try { c.Dispose(); } catch { }
    }
}

[Collection("RadioInRete")]
public class KenwoodLanTests
{
    static KenwoodLanSettings Settings(FakeKenwoodLanRadio r, string user = "kenwood", string pass = "admin", bool admin = true,
        KenwoodLanModel model = KenwoodLanModel.Ts890) => new()
    {
        Host = "127.0.0.1", Port = r.Port, User = user, Password = pass, IsAdmin = admin, Model = model,
        KeepAliveIntervalMs = 4000, ReconnectInitialDelayMs = 50, ReconnectMaxDelayMs = 400, LoginTimeoutMs = 2000, ConnectTimeoutMs = 2000,
    };

    static string ReadUntil(IPortTransport t, string end, int timeoutMs = 3000)
    {
        var sb = new StringBuilder(); var buf = new byte[256];
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs && !sb.ToString().Contains(end))
        {
            int n = t.Read(buf, 0, buf.Length, 50);
            sb.Append(Encoding.ASCII.GetString(buf, 0, n));
        }
        return sb.ToString();
    }

    static void Write(IPortTransport t, string s) { var b = Encoding.ASCII.GetBytes(s); t.Write(b, 0, b.Length); }

    static bool WaitFor(Func<bool> cond, int timeoutMs = 3000)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs) { if (cond()) return true; Thread.Sleep(10); }
        return cond();
    }

    [Fact]
    public void KenwoodLan_LoginCommand_MatchesManualExamples()
    {
        // esempi letterali dei manuali (TS-890S pag. 72, TS-990S pag. 61)
        Assert.Equal("##ID00705kenwoodadmin;", KenwoodLanTransport.BuildLoginCommand(new() { User = "kenwood", Password = "admin", IsAdmin = true }));
        Assert.Equal("##ID10608ic8temsecret12;", KenwoodLanTransport.BuildLoginCommand(new() { User = "ic8tem", Password = "secret12", IsAdmin = false }));
        Assert.Equal("##ID75kenwoodadmin;", KenwoodLanTransport.BuildLoginCommand(new() { User = "kenwood", Password = "admin", Model = KenwoodLanModel.Ts990 }));
        Assert.Throws<KenwoodLanException>(() => KenwoodLanTransport.BuildLoginCommand(new() { User = "troppolungo", Password = "x", Model = KenwoodLanModel.Ts990 }));
        Assert.Throws<KenwoodLanException>(() => KenwoodLanTransport.BuildLoginCommand(new() { User = "a;b", Password = "x" }));
        Assert.Throws<KenwoodLanException>(() => KenwoodLanTransport.BuildLoginCommand(new() { User = "a", Password = "" }));
        Assert.Equal(2041, KenwoodLanTransport.HamlibModelTs890S);
        Assert.Equal(2039, KenwoodLanTransport.HamlibModelTs990S);
    }

    [Fact]
    public void KenwoodLan_AdminLogin_CatRoundTrip_AndLanMessagesStripped()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(Settings(radio));
        var states = new List<KenwoodLanStatus>();
        var lan = new List<string>();
        t.StatusChanged += (s, _) => { lock (states) states.Add(s); };
        t.LanMessage += m => { lock (lan) lan.Add(m); };
        t.Open();
        Assert.Equal(KenwoodLanStatus.Connected, t.Status);
        Assert.True(t.IsOpen); Assert.False(t.HasControlLines);
        lock (states) Assert.Equal(new[] { KenwoodLanStatus.Connecting, KenwoodLanStatus.Connected }, states);
        lock (radio.Received) Assert.Equal(new[] { "##CN;", "##ID" }, radio.Received);

        Write(t, "FA;");
        Assert.Equal("FA00014025000;", ReadUntil(t, ";"));
        Write(t, "FA00007012500;");
        Write(t, "FA;");
        Assert.Equal("FA00007012500;", ReadUntil(t, ";"));

        // ## non richiesti in mezzo alle risposte CAT: tolti dal flusso e pubblicati a parte
        radio.Push("##ST000102000000;FA00007012500;##TI0;");
        Assert.Equal("FA00007012500;", ReadUntil(t, ";"));
        Assert.True(WaitFor(() => { lock (lan) return lan.Count == 2; }));
        Assert.Equal(false, t.TxAuthorized);
        Assert.Null(t.UserEnabled);   // l'amministratore non riceve ##UE
        t.Close();
        Assert.Equal(KenwoodLanStatus.Disconnected, t.Status);
        Assert.Throws<IOException>(() => t.Read(new byte[8], 0, 8, 10));
    }

    [Fact]
    public void KenwoodLan_UserLogin_ReceivesUeTi()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(Settings(radio, "ic8tem", "secret12", admin: false));
        t.Open();
        Assert.True(WaitFor(() => t.UserEnabled == true && t.TxAuthorized == true));
        Write(t, "FA;");
        Assert.Equal("FA00014025000;", ReadUntil(t, ";"));   // ##UE1;##TI1; non arrivano al lettore
    }

    [Fact]
    public void KenwoodLan_WrongPassword_AuthFailed_NoRetry()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(Settings(radio, pass: "sbagliata"));
        var ex = Assert.Throws<KenwoodLanException>(() => t.Open());
        Assert.Equal(KenwoodLanError.AuthFailed, ex.Kind);
        Assert.Contains("##ID0", ex.Message);
        Assert.Equal(KenwoodLanStatus.AuthFailed, t.Status);
        Assert.False(t.IsOpen);
        // utente registrato con la parola dell'amministratore: rifiutato anche lui
        using var u = new KenwoodLanTransport(Settings(radio, "kenwood", "admin", admin: false));
        Assert.Equal(KenwoodLanError.AuthFailed, Assert.Throws<KenwoodLanException>(() => u.Open()).Kind);
    }

    [Fact]
    public void KenwoodLan_SecondClient_Refused_WithCN0()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var a = new KenwoodLanTransport(Settings(radio));
        a.Open();
        using var b = new KenwoodLanTransport(Settings(radio));
        var ex = Assert.Throws<KenwoodLanException>(() => b.Open());
        Assert.Equal(KenwoodLanError.Refused, ex.Kind);
        Assert.Equal(KenwoodLanStatus.Refused, b.Status);
        Write(a, "FA;");
        Assert.Equal("FA00014025000;", ReadUntil(a, ";"));   // il primo non ne risente
    }

    [Fact]
    public void KenwoodLan_Ts990Dialect_Login()
    {
        using var radio = new FakeKenwoodLanRadio(KenwoodLanModel.Ts990);
        using var t = new KenwoodLanTransport(Settings(radio, model: KenwoodLanModel.Ts990));
        t.Open();
        Assert.Equal(2039, t.HamlibModel);
        Write(t, "FA;");
        Assert.Equal("FA00014025000;", ReadUntil(t, ";"));
        using var radio2 = new FakeKenwoodLanRadio(KenwoodLanModel.Ts990);
        using var wrongDialect = new KenwoodLanTransport(Settings(radio2));   // formato TS-890 verso un TS-990
        Assert.Equal(KenwoodLanError.AuthFailed, Assert.Throws<KenwoodLanException>(() => wrongDialect.Open()).Kind);
    }

    [Fact]
    public void KenwoodLan_KeepAlive_KeepsSessionAndAnswersAreSwallowed()
    {
        using var radio = new FakeKenwoodLanRadio { IdleTimeoutMs = 600 };
        var s = Settings(radio); s.KeepAliveIntervalMs = 150;
        using var t = new KenwoodLanTransport(s);
        t.Open();
        var got = ReadUntil(t, "nessuno", 1800);   // il programma tace per tre volte il tempo di chiusura
        Assert.Equal("", got);                      // le risposte PS1; non arrivano a Hamlib
        Assert.True(radio.PsCount >= 5, "PS mandati: " + radio.PsCount);
        Assert.Equal(1, radio.Logins);              // nessuna caduta, nessuna ricollegata
        Assert.Equal(KenwoodLanStatus.Connected, t.Status);
        // una richiesta PS; del programma riceve la sua risposta
        Write(t, "PS;");
        Assert.Equal("PS1;", ReadUntil(t, ";"));
    }

    [Fact]
    public void KenwoodLan_ServerWithoutKeepAlive_Drops_ThenReconnects()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(Settings(radio));
        var states = new List<KenwoodLanStatus>();
        t.StatusChanged += (st, _) => { lock (states) states.Add(st); };
        t.Open();
        radio.DropSession();
        Assert.True(WaitFor(() => radio.Logins == 2 && t.Status == KenwoodLanStatus.Connected, 4000), "stato " + t.Status + " " + t.LastError);
        lock (states) Assert.Contains(KenwoodLanStatus.Reconnecting, states);
        Assert.True(t.IsOpen);
        Write(t, "FA;");
        Assert.Equal("FA00014025000;", ReadUntil(t, ";"));
    }

    [Fact]
    public void KenwoodLan_Reconnect_RetriesWhileRadioBusy()
    {
        using var radio = new FakeKenwoodLanRadio();
        var st = Settings(radio); st.ReconnectInitialDelayMs = 400; st.ReconnectMaxDelayMs = 400;
        using var t = new KenwoodLanTransport(st);
        t.Open();
        radio.DropSession();
        // un altro programma prende la radio prima della ricollegata: ##CN0, si ritenta con attesa crescente
        using var other = new KenwoodLanTransport(Settings(radio));
        Assert.True(WaitFor(() => { try { other.Open(); return true; } catch { return false; } }, 3000));
        Assert.True(WaitFor(() => radio.CnRefused >= 2, 4000));
        Assert.Equal(KenwoodLanStatus.Reconnecting, t.Status);
        Assert.Equal(0, t.Read(new byte[8], 0, 8, 20));   // niente eccezioni a SharedPort durante l'attesa
        other.Close();
        Assert.True(WaitFor(() => t.Status == KenwoodLanStatus.Connected, 4000), t.LastError);
    }

    [Fact]
    public void KenwoodLan_ThroughSharedPortAndHamlibBridge_BytesFlowBothWays()
    {
        using var radio = new FakeKenwoodLanRadio();
        var t = new KenwoodLanTransport(Settings(radio));
        using var port = new SharedPort(t);
        port.Acquire();
        Assert.False(port.HasControlLines);
        using var bridge = new HamlibBridge(port);
        bridge.Start();

        // al posto di Hamlib: un cliente TCP sul percorso "127.0.0.1:porta"
        using var c = new TcpClient();
        c.Connect(IPAddress.Loopback, bridge.TcpPort);
        var s = c.GetStream();
        s.ReadTimeout = 3000;
        Assert.True(WaitFor(() => bridge.ClientConnected));

        string ReadReply(string end)
        {
            var sb = new StringBuilder(); var buf = new byte[256];
            while (!sb.ToString().Contains(end)) { int n = s.Read(buf, 0, buf.Length); if (n <= 0) break; sb.Append(Encoding.ASCII.GetString(buf, 0, n)); }
            return sb.ToString();
        }

        s.Write(Encoding.ASCII.GetBytes("FA;"));
        Assert.Equal("FA00014025000;", ReadReply(";"));
        s.Write(Encoding.ASCII.GetBytes("FA00021074000;FA;"));
        Assert.Equal("FA00021074000;", ReadReply(";"));
        Assert.Equal(21074000, Interlocked.Read(ref radio.Freq));

        // uscita AI della radio con un ## in mezzo: a Hamlib arriva solo la parte CAT
        radio.Push("##TI1;FA00014000000;");
        Assert.Equal("FA00014000000;", ReadReply(";"));
        // i contatori li aggiorna il thread del ponte dopo aver consegnato i byte: si aspetta (sotto carico arrivano dopo)
        Assert.True(WaitFor(() => bridge.BytesToPort >= 20 && bridge.BytesToClient >= 42), $"{bridge.BytesToPort} / {bridge.BytesToClient}");
        port.Release();
        Assert.False(port.IsOpen);
        Assert.True(WaitFor(() => t.Status == KenwoodLanStatus.Disconnected), t.Status.ToString());
    }
}
