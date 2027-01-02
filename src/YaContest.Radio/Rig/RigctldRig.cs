// YA-CONTEST — GPL-3.0-or-later
// Radio controllata da un rigctld esterno (Hamlib in rete, porta 4532 di serie), con il protocollo testuale:
// f / F <Hz>, m / M <modo> <banda>, T 0|1, s / S <0|1> <VFO>, i / I <Hz>, j / J <Hz>, b <testo>, \stop_morse.
// Le risposte di comando sono "RPRT n" (0 = fatto, negativo = errore Hamlib).
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace YaContest.Radio.Rig;

public sealed class RigctldRig : RigBase
{
    readonly string _host; readonly int _port;
    TcpClient? _c; NetworkStream? _ns;
    readonly StringBuilder _line = new();
    readonly byte[] _buf = new byte[1024];
    int _bufLen, _bufPos;
    int _pollCount;
    bool _splitReadable = true, _ritReadable = true;

    public RigctldRig(string host = "127.0.0.1", int port = 4532) : base($"rigctld {host}:{port}") { _host = host; _port = port; }

    public override string Name => $"rigctld {_host}:{_port}";
    public override bool CanSendMorse => true;
    public int TimeoutMs { get; set; } = 2000;

    protected override void DoConnect()
    {
        var c = new TcpClient { NoDelay = true };
        try { if (!c.ConnectAsync(_host, _port).Wait(4000)) throw new TimeoutException(); }
        catch (Exception ex) when (ex is TimeoutException or AggregateException or SocketException)
        {
            c.Dispose();
            throw new IOException($"rigctld non risponde su {_host}:{_port} (avvialo con: rigctld -m <modello> -r <porta> -t {_port})");
        }
        _c = c; _ns = c.GetStream(); _bufLen = _bufPos = 0;
        _splitReadable = _ritReadable = true; TxReadReset();
        DoPoll();
    }

    protected override void DoDisconnect()
    {
        try { _ns?.Dispose(); } catch { }
        try { _c?.Dispose(); } catch { }
        _ns = null; _c = null;
    }

    void Send(string cmd)
    {
        var ns = _ns ?? throw new IOException("rigctld non collegato");
        // scarta eventuali righe arretrate (risposte arrivate dopo un tempo scaduto)
        while (_c!.Available > 0) { int n = ns.Read(_buf, 0, _buf.Length); if (n <= 0) break; }
        _bufLen = _bufPos = 0;
        var b = Encoding.ASCII.GetBytes(cmd + "\n");
        ns.Write(b, 0, b.Length);
        Trace?.Invoke("rigctld TX " + cmd);
    }

    string ReadLine()
    {
        var ns = _ns ?? throw new IOException("rigctld non collegato");
        _line.Clear();
        var until = DateTime.UtcNow.AddMilliseconds(TimeoutMs);
        while (true)
        {
            if (_bufPos >= _bufLen)
            {
                int left = (int)(until - DateTime.UtcNow).TotalMilliseconds;
                if (left <= 0 || !_c!.Client.Poll(left * 1000, SelectMode.SelectRead)) throw new IOException("rigctld: nessuna risposta");
                _bufLen = ns.Read(_buf, 0, _buf.Length); _bufPos = 0;
                if (_bufLen <= 0) throw new IOException("rigctld ha chiuso il collegamento");
            }
            char ch = (char)_buf[_bufPos++];
            if (ch == '\n') { var s = _line.ToString().TrimEnd('\r'); Trace?.Invoke("rigctld RX " + s); return s; }
            _line.Append(ch);
        }
    }

    static int? Rprt(string line) =>
        line.StartsWith("RPRT", StringComparison.Ordinal) && int.TryParse(line.Substring(4).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int r) ? r : null;

    /// <summary>Comando di impostazione: attende "RPRT 0".</summary>
    void Set(string cmd)
    {
        Send(cmd);
        var l = ReadLine();
        int? r = Rprt(l);
        if (r == null) throw new IOException($"rigctld: risposta inattesa a «{cmd}»: {l}");
        if (r.Value != 0) throw new IOException($"rigctld: «{cmd}» non eseguito (RPRT {r.Value}{RprtText(r.Value)})");
    }

    static string RprtText(int code) => code switch
    {
        -1 => ", parametro non valido", -4 or -11 => ", funzione non disponibile su questa radio", -5 => ", la radio non risponde", -6 => ", errore di I/O", _ => "",
    };

    /// <summary>Comando di lettura: n righe di valori (oppure RPRT di errore).</summary>
    string[]? Get(string cmd, int lines)
    {
        Send(cmd);
        var res = new string[lines];
        for (int i = 0; i < lines; i++)
        {
            res[i] = ReadLine();
            if (Rprt(res[i]) is int r) { if (r == 0 && i > 0) break; return r == -4 || r == -11 ? null : throw new IOException($"rigctld: «{cmd}» RPRT {r}{RprtText(r)}"); }
        }
        return res;
    }

    static double D(string s) => double.Parse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture);

    protected override int TxStaleMs => 600;   // dall'altra parte c'è Hamlib, che per mezzo secondo ridà la risposta di prima

    protected override void DoPoll()
    {
        var f = Get("f", 1) ?? throw new IOException("rigctld: frequenza non leggibile");
        double khz = D(f[0]) / 1000.0;
        string raw = State.RawMode; var mode = State.Mode; int width = State.FilterHz;
        var m = Get("m", 2);
        if (m != null)
        {
            raw = m[0].Trim(); mode = MapReadMode(raw);
            width = int.TryParse(m[1]?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int w) && w is > 0 and < 100_000 ? w : 0;
            CheckFilter(raw, width);
        }
        bool split = State.Split; double? tx = State.TxFreqKHz; int rit = State.RitHz;
        if (_pollCount++ % 4 == 0)
        {
            if (_splitReadable)
            {
                var s = Get("s", 2);
                if (s == null) _splitReadable = false;
                else
                {
                    split = s[0].Trim() == "1";
                    tx = null;
                    if (split) { var i = Get("i", 1); if (i != null) tx = D(i[0]) / 1000.0; }
                }
            }
            if (_ritReadable)
            {
                var j = Get("j", 1);
                if (j == null) _ritReadable = false; else rit = (int)D(j[0]);
            }
        }
        Publish(State with { FreqKHz = khz, RawMode = raw, Mode = mode, Split = split, TxFreqKHz = tx, RitHz = rit, FilterHz = width, RadioTx = PollTx(() => Get("t", 1) is { } t ? t[0].Trim() == "1" : null, khz) });
    }

    protected override void OnCommandError(Exception ex)
    {
        if (ex is IOException && (ex.Message.Contains("nessuna risposta") || ex.Message.Contains("chiuso"))) RequestReconnect(ex.Message);
    }

    static string Hz(double khz) => Math.Round(khz * 1000.0).ToString("0", CultureInfo.InvariantCulture);

    protected override void DoSetFreq(double khz) => Set("F " + Hz(khz));
    protected override void DoSetMode(string m) => Set("M " + m + " -1");
    protected override void DoSetFilter(string m, int hz) => Set("M " + m + " " + hz.ToString(CultureInfo.InvariantCulture));
    protected override void DoSetPtt(bool on) => Set(on ? "T 1" : "T 0");
    protected override void DoSetSplit(bool on, double? txKHz)
    {
        Set(on ? "S 1 VFOB" : "S 0 VFOA");
        if (on && txKHz.HasValue) Set("I " + Hz(txKHz.Value));
    }
    protected override void DoSetRit(int hz) => Set("J " + hz.ToString(CultureInfo.InvariantCulture));
    protected override void DoSendMorse(string text) => Set("b " + text);
    protected override bool DoSetKeySpeed(int wpm) { Set("L KEYSPD " + wpm.ToString(CultureInfo.InvariantCulture)); return true; }
    protected override int? DoGetCwPitch() { var r = Get("l CWPITCH", 1); return r != null && int.TryParse(r[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var p) ? p : null; }
    protected override void DoStopMorse() { try { Set("\\stop_morse"); } catch { } }
}
