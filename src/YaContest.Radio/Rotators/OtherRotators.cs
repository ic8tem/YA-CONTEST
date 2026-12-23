// YA-CONTEST — GPL-3.0-or-later
// Rotori via Hamlib (libreria, diretto o attraverso il ponte su una SharedPort), via rotctld in rete, e verso un
// programma di rotori esterno (YA-ROT, PstRotator, o qualsiasi programma che accetti i comandi UDP di PstRotator sulla
// porta 12000 o quelli di N1MM Logger+ sulla 12040). Il formato dei messaggi UDP è quello accettato da YA-ROT
// (src/Core/Listeners.cs, GPL-3, di IC8TEM).
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Rotators;

public sealed class HamlibRotatorOptions
{
    /// <summary>Modello Hamlib (es. 603 = GS-232B, 901 = SPID Rot2Prog, 1 = finto rotore di prova).</summary>
    public int Model { get; set; } = 1;
    /// <summary>Porta condivisa aperta da YA-CONTEST: Hamlib passa dal ponte TCP locale.</summary>
    public SharedPort? SharedPort { get; set; }
    /// <summary>Percorso diretto (porta seriale o "host:porta") se non si usa la porta condivisa.</summary>
    public string Pathname { get; set; } = "";
    public int Baud { get; set; }
    public Dictionary<string, string> ExtraConf { get; set; } = new();
}

public sealed class HamlibRotator : RotatorBase
{
    readonly HamlibRotatorOptions _o;
    HamlibNative.RotHandle? _h;
    HamlibBridge? _bridge;
    public HamlibRotator(HamlibRotatorOptions o) : base("Hamlib rotore " + o.Model) { _o = o; }
    public override string Name => $"Hamlib rotore {_o.Model}" + (_o.SharedPort != null ? " su " + _o.SharedPort.Name : _o.Pathname != "" ? " su " + _o.Pathname : "");
    public HamlibBridge? Bridge => _bridge;

    protected override void DoOpen()
    {
        if (!HamlibNative.Load()) throw new IOException(HamlibNative.Error);
        string path = _o.Pathname;
        if (_o.SharedPort != null)
        {
            if (!_o.SharedPort.IsOpen) _o.SharedPort.Open();
            _bridge = new HamlibBridge(_o.SharedPort) { Trace = Trace };
            _bridge.Start();
            path = _bridge.HamlibPathname;
        }
        var conf = new List<KeyValuePair<string, string>> { new("rot_pathname", path) };
        bool network = path.Contains(':') && !path.StartsWith("/", StringComparison.Ordinal);
        if (_o.SharedPort == null && _o.Baud > 0 && !network) conf.Add(new("serial_speed", _o.Baud.ToString(CultureInfo.InvariantCulture)));
        conf.AddRange(_o.ExtraConf);
        _h = new HamlibNative.RotHandle(_o.Model, conf);
    }

    protected override void DoClose()
    {
        try { _h?.Dispose(); } catch { }
        _h = null;
        try { _bridge?.Dispose(); } catch { }
        _bridge = null;
    }

    HamlibNative.RotHandle H => _h ?? throw new IOException("rotore non collegato");
    protected override (double Az, double? El)? DoRead() { var p = H.GetPosition(); return (p.Az, HasElevation ? p.El : null); }
    protected override void DoSet(double az, double? el) => H.SetPosition((float)az, (float)(el ?? 0));
    protected override void DoStop() => H.Stop();
}

/// <summary>Rotore via rotctld (Hamlib in rete, porta 4533): p → az\nel, P az el → RPRT 0, S → stop.</summary>
public sealed class RotctldRotator : RotatorBase
{
    readonly string _host; readonly int _port;
    TcpClient? _c; NetworkStream? _ns; StreamReader? _r;
    public RotctldRotator(string host = "127.0.0.1", int port = 4533) : base($"rotctld {host}:{port}") { _host = host; _port = port; }
    public override string Name => $"rotctld {_host}:{_port}";

    protected override void DoOpen()
    {
        var c = new TcpClient { NoDelay = true };
        try { if (!c.ConnectAsync(_host, _port).Wait(4000)) throw new TimeoutException(); }
        catch (Exception ex) when (ex is TimeoutException or AggregateException or SocketException)
        {
            c.Dispose();
            throw new IOException($"rotctld non risponde su {_host}:{_port}");
        }
        _c = c; _ns = c.GetStream(); _ns.ReadTimeout = 2000; _r = new StreamReader(_ns, Encoding.ASCII);
    }

    protected override void DoClose() { try { _r?.Dispose(); } catch { } try { _c?.Dispose(); } catch { } _c = null; _ns = null; _r = null; }

    void Send(string s) { var b = Encoding.ASCII.GetBytes(s + "\n"); _ns!.Write(b, 0, b.Length); }
    string Line() => _r!.ReadLine() ?? throw new IOException("rotctld ha chiuso il collegamento");

    protected override (double Az, double? El)? DoRead()
    {
        Send("p");
        string a = Line();
        if (a.StartsWith("RPRT", StringComparison.Ordinal)) return null;
        string e = Line();
        double? el = double.TryParse(e.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var ev) ? ev : null;
        return (double.Parse(a.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture), HasElevation ? el : null);
    }

    void Expect0(string cmd)
    {
        Send(cmd);
        var l = Line();
        if (l.Trim() != "RPRT 0") throw new IOException($"rotctld: «{cmd}» → {l}");
    }

    protected override void DoSet(double az, double? el) => Expect0("P " + az.ToString("0.0", CultureInfo.InvariantCulture) + " " + (el ?? 0).ToString("0.0", CultureInfo.InvariantCulture));
    protected override void DoStop() => Expect0("S");
}

public enum RotatorUdpFormat { PstRotator, N1mm }

/// <summary>
/// Comanda un programma di rotori esterno via UDP: YA-ROT o PstRotator (porta 12000, &lt;PST&gt;&lt;AZIMUTH&gt;…; la
/// posizione si chiede con &lt;PST&gt;AZ?&lt;/PST&gt; e la risposta "AZ:123.0" arriva sulla porta +1) oppure il formato di
/// N1MM Logger+ (porta 12040, &lt;N1MMRotor&gt;&lt;rotor&gt;nome&lt;/rotor&gt;&lt;goazi&gt;…). In formato N1MM la posizione
/// si riceve, se il programma la manda, sulla porta di ritorno (13010 di serie, messaggi &lt;N1MMRotor&gt;&lt;heading&gt;).
/// </summary>
public sealed class UdpRotator : IRotator
{
    readonly UdpClient _tx = new();
    UdpClient? _rx;
    Thread? _rxThread, _pollThread;
    volatile bool _running;

    public UdpRotator(RotatorUdpFormat format, string host = "127.0.0.1", int port = 0, string rotorName = "")
    {
        Format = format; Host = host;
        Port = port > 0 ? port : format == RotatorUdpFormat.PstRotator ? 12000 : 12040;
        RotorName = rotorName;
        FeedbackPort = format == RotatorUdpFormat.PstRotator ? Port + 1 : 13010;
    }

    public RotatorUdpFormat Format { get; }
    public string Host { get; }
    public int Port { get; }
    /// <summary>Nome del rotore (formato N1MM: con più rotori il programma esterno sceglie quale muovere).</summary>
    public string RotorName { get; set; }
    /// <summary>Banda da indicare nel formato N1MM (es. 14 per i 20 m), vuota = 0.</summary>
    public string FreqBand { get; set; } = "";
    /// <summary>Porta locale dove arriva la posizione (0 = non ascoltare).</summary>
    public int FeedbackPort { get; set; }
    /// <summary>Ogni quanto chiedere la posizione in formato PstRotator (ms, 0 = mai).</summary>
    public int PollIntervalMs { get; set; } = 1000;

    public string Name => (Format == RotatorUdpFormat.PstRotator ? "PstRotator/YA-ROT" : "N1MM rotor") + $" UDP {Host}:{Port}" + (RotorName == "" ? "" : " «" + RotorName + "»");
    public DeviceStatus Status { get; private set; } = DeviceStatus.Disconnected;
    public string LastError { get; private set; } = "";
    public double? AzimuthDeg { get; private set; }
    public double? ElevationDeg { get; private set; }
    public double? TargetDeg { get; private set; }
    public bool CanReadPosition => FeedbackPort > 0;
    public event Action<IRotator>? PositionChanged;
    public event Action<DeviceStatus, string>? StatusChanged;

    public static string PstAzimuth(double az) => "<PST><AZIMUTH>" + az.ToString("0.0", CultureInfo.InvariantCulture) + "</AZIMUTH></PST>";
    public static string PstAzEl(double az, double el) => "<PST><AZIMUTH>" + az.ToString("0.0", CultureInfo.InvariantCulture) + "</AZIMUTH><ELEVATION>" + el.ToString("0.0", CultureInfo.InvariantCulture) + "</ELEVATION></PST>";
    public const string PstStop = "<PST><STOP>1</STOP></PST>";
    public const string PstQueryAz = "<PST>AZ?</PST>";
    public static string N1mmGoto(string rotor, double az, string band = "") =>
        "<N1MMRotor><rotor>" + SecurityElement.Escape(rotor) + "</rotor><goazi>" + az.ToString("0.0", CultureInfo.InvariantCulture) + "</goazi><offset>0</offset><bidirectional>0</bidirectional><freqband>" + (band == "" ? "0" : SecurityElement.Escape(band)) + "</freqband></N1MMRotor>";
    public static string N1mmStop(string rotor) => "<N1MMRotor><stop><rotor>" + SecurityElement.Escape(rotor) + "</rotor></stop></N1MMRotor>";

    void Send(string s)
    {
        var b = Encoding.UTF8.GetBytes(s);
        _tx.Send(b, b.Length, Host, Port);
    }

    public Task ConnectAsync(CancellationToken ct = default)
    {
        if (_running) return Task.CompletedTask;
        _running = true;
        if (FeedbackPort > 0)
        {
            try
            {
                _rx = new UdpClient(new IPEndPoint(IPAddress.Any, FeedbackPort));
                _rxThread = new Thread(RxLoop) { IsBackground = true, Name = "YaContest rotore UDP RX" };
                _rxThread.Start();
            }
            catch (SocketException ex)
            {
                LastError = $"porta UDP {FeedbackPort} occupata: la posizione del rotore non verrà letta ({ex.Message})";
                _rx = null;
            }
        }
        if (Format == RotatorUdpFormat.PstRotator && _rx != null && PollIntervalMs > 0)
        {
            _pollThread = new Thread(() =>
            {
                while (_running) { try { Send(PstQueryAz); } catch { } Thread.Sleep(PollIntervalMs); }
            }) { IsBackground = true, Name = "YaContest rotore UDP poll" };
            _pollThread.Start();
        }
        Status = DeviceStatus.Connected;
        try { StatusChanged?.Invoke(Status, LastError); } catch { }
        return Task.CompletedTask;
    }

    static readonly Regex AzReply = new(@"AZ\s*:\s*(-?\d+(?:[.,]\d+)?)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    static readonly Regex Heading = new(@"<heading>\s*(-?\d+(?:[.,]\d+)?)\s*</heading>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    static readonly Regex RotorTag = new(@"<rotor>(.*?)</rotor>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

    /// <summary>Interpreta un messaggio di posizione (risposta PstRotator "AZ:123.0" o N1MM &lt;heading&gt;).</summary>
    public static double? ParseFeedback(string s, string rotorName = "")
    {
        var m = AzReply.Match(s);
        if (!m.Success)
        {
            m = Heading.Match(s);
            if (!m.Success) return null;
            var r = RotorTag.Match(s);
            if (rotorName != "" && r.Success && !string.Equals(r.Groups[1].Value.Trim(), rotorName, StringComparison.OrdinalIgnoreCase)) return null;
        }
        return double.Parse(m.Groups[1].Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    void RxLoop()
    {
        var ep = new IPEndPoint(IPAddress.Any, 0);
        while (_running && _rx != null)
        {
            try
            {
                var d = _rx.Receive(ref ep);
                var az = ParseFeedback(Encoding.UTF8.GetString(d), RotorName);
                if (az.HasValue && az != AzimuthDeg) { AzimuthDeg = az; try { PositionChanged?.Invoke(this); } catch { } }
            }
            catch { if (!_running) break; }
        }
    }

    public Task DisconnectAsync() { Close(); return Task.CompletedTask; }

    public Task SetAzimuthAsync(double azimuthDeg, double? elevationDeg = null)
    {
        TargetDeg = azimuthDeg;
        try
        {
            Send(Format == RotatorUdpFormat.PstRotator
                ? elevationDeg.HasValue ? PstAzEl(azimuthDeg, elevationDeg.Value) : PstAzimuth(azimuthDeg)
                : N1mmGoto(RotorName, azimuthDeg, FreqBand));
            return Task.CompletedTask;
        }
        catch (Exception ex) { return Task.FromException(new IOException("invio UDP al programma dei rotori non riuscito: " + ex.Message, ex)); }
    }

    public void Stop() { try { Send(Format == RotatorUdpFormat.PstRotator ? PstStop : N1mmStop(RotorName)); } catch { } }

    void Close()
    {
        _running = false;
        try { _rx?.Dispose(); } catch { }
        _rx = null;
        Status = DeviceStatus.Disconnected;
    }

    public void Dispose() { Close(); _tx.Dispose(); }
}

/// <summary>Un rotore con le bande e la radio su cui si usa.</summary>
public sealed class RotatorBinding
{
    public RotatorBinding(IRotator rotator) { Rotator = rotator; }
    public IRotator Rotator { get; }
    /// <summary>Nome dato dall'utente (es. "Yagi 20-15-10").</summary>
    public string Label { get; set; } = "";
    /// <summary>Bande servite (nomi di Band, es. "20", "15"); vuoto = tutte.</summary>
    public HashSet<string> Bands { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Radio servita (1, 2… in SO2R); 0 = tutte.</summary>
    public int Radio { get; set; }
    /// <summary>Correzione da sommare all'azimut (antenna montata storta, offset del controllore).</summary>
    public double OffsetDeg { get; set; }
    /// <summary>Antenna bidirezionale (dipolo rotativo): basta girare entro 180°.</summary>
    public bool Bidirectional { get; set; }
    /// <summary>Corsa massima del rotore in gradi (360 = niente overlap; fino a 450 per i rotori con overlap).</summary>
    public double MaxAzimuthDeg { get; set; } = 360;

    public bool Serves(string band, int radio) => (Radio == 0 || Radio == radio) && (Bands.Count == 0 || Bands.Contains(band));
}

/// <summary>Più rotori, ciascuno legato a bande e radio: si gira quello giusto per la banda e la radio in uso.</summary>
public sealed class RotatorManager : IDisposable
{
    readonly List<RotatorBinding> _list = new();
    public IReadOnlyList<RotatorBinding> Rotators { get { lock (_list) return _list.ToList(); } }

    public RotatorBinding Add(IRotator r, IEnumerable<string>? bands = null, int radio = 0, string label = "")
    {
        var b = new RotatorBinding(r) { Radio = radio, Label = label == "" ? r.Name : label };
        if (bands != null) foreach (var x in bands) b.Bands.Add(x);
        lock (_list) _list.Add(b);
        return b;
    }

    public void Remove(RotatorBinding b) { lock (_list) _list.Remove(b); b.Rotator.Dispose(); }

    /// <summary>Rotori per banda e radio: prima quelli legati esplicitamente alla banda, poi quelli per tutte le bande.</summary>
    public IReadOnlyList<RotatorBinding> For(string band, int radio = 1)
    {
        lock (_list)
            return _list.Where(b => b.Serves(band, radio)).OrderBy(b => b.Bands.Count == 0 ? 1 : 0).ThenBy(b => b.Radio == 0 ? 1 : 0).ToList();
    }

    /// <summary>Gira verso un azimut il rotore (o i rotori, con allTheMatching) della banda e radio in uso.</summary>
    public async Task<IReadOnlyList<RotatorBinding>> TurnAsync(string band, int radio, double azimuthDeg, bool allTheMatching = false)
    {
        var l = For(band, radio);
        if (l.Count == 0) return l;
        var targets = allTheMatching ? l : new[] { l[0] };
        foreach (var b in targets)
        {
            double az = Bearing.Norm360(azimuthDeg + b.OffsetDeg);
            if (b.Bidirectional && az >= 180) az -= 180;
            // overlap: la strada più breve dalla posizione attuale (o dall'ultima comandata se il rotore non la dice)
            az = Bearing.Overlap(az, b.Rotator.AzimuthDeg ?? b.Rotator.TargetDeg, b.MaxAzimuthDeg, b.Bidirectional ? 180 : 360);
            await b.Rotator.SetAzimuthAsync(az).ConfigureAwait(false);
        }
        return targets;
    }

    public void StopAll() { foreach (var b in Rotators) try { b.Rotator.Stop(); } catch { } }

    public void Dispose() { foreach (var b in Rotators) try { b.Rotator.Dispose(); } catch { } lock (_list) _list.Clear(); }
}
