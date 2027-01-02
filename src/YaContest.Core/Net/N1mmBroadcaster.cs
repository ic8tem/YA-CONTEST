// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml;
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Net;

/// <summary>Contenuto di un pacchetto contactinfo/contactreplace di N1MM (nomi dei campi come da documentazione N1MM).</summary>
public sealed class N1mmContact
{
    public string ContestName { get; set; } = "";
    public int ContestNr { get; set; } = 1;
    public DateTime TimeUtc { get; set; }
    public string MyCall { get; set; } = "";
    public double RxFreqKHz { get; set; }
    public double TxFreqKHz { get; set; }
    public string Operator { get; set; } = "";
    public string Mode { get; set; } = "";
    public string Call { get; set; } = "";
    public string CountryPrefix { get; set; } = "";
    public string WpxPrefix { get; set; } = "";
    public string StationPrefix { get; set; } = "";
    public string Continent { get; set; } = "";
    public string Snt { get; set; } = "";
    public int SntNr { get; set; }
    public string Rcv { get; set; } = "";
    public int RcvNr { get; set; }
    public string GridSquare { get; set; } = "";
    public string Exchange1 { get; set; } = "";
    public string Section { get; set; } = "";
    public string Comment { get; set; } = "";
    public string Qth { get; set; } = "";
    public string Name { get; set; } = "";
    public string Power { get; set; } = "";
    public string MiscText { get; set; } = "";
    public int Zone { get; set; }
    public string Prec { get; set; } = "";
    public int Ck { get; set; }
    public bool IsMultiplier1 { get; set; }
    public bool IsMultiplier2 { get; set; }
    public bool IsMultiplier3 { get; set; }
    public int Points { get; set; }
    public int RadioNr { get; set; } = 1;
    public int Run1Run2 { get; set; } = 1;
    public string RoverLocation { get; set; } = "";
    public bool RadioInterfaced { get; set; } = true;
    public int NetworkedCompNr { get; set; }
    public bool IsOriginal { get; set; } = true;
    public string NetBiosName { get; set; } = "";
    public bool IsRunQso { get; set; }
    public string StationName { get; set; } = Environment.MachineName;
    /// <summary>GUID del QSO, 32 caratteri esadecimali.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public bool IsClaimedQso { get; set; } = true;
    public DateTime? OldTimeUtc { get; set; }
    public string OldCall { get; set; } = "";
    public string SentExchange { get; set; } = "";

    /// <summary>Costruisce il contatto da un QSO (lo scambio ricevuto va in exchange1/gridsquare/zone in modo euristico).</summary>
    public static N1mmContact FromQso(Qso q, string myCall, string contestName, int contestNr = 1)
    {
        var c = new N1mmContact
        {
            ContestName = contestName, ContestNr = contestNr, TimeUtc = q.TimeUtc, MyCall = myCall.ToUpperInvariant(),
            RxFreqKHz = q.FreqKHz, TxFreqKHz = q.FreqKHz, Operator = q.Operator, Mode = N1mmBroadcaster.ModeName(q.Mode, q.FreqKHz),
            Call = q.Call.ToUpperInvariant(), CountryPrefix = q.Country, WpxPrefix = Geo.Wpx.Prefix(q.Call), StationPrefix = myCall.ToUpperInvariant(),
            Continent = q.Continent, Snt = q.SentRst, SntNr = q.SentNr, Rcv = q.RcvdRst, Zone = q.CqZone, Points = q.Points,
            RadioNr = q.Radio, IsRunQso = q.IsRun, Comment = q.Comment, SentExchange = q.SentExch,
            IsMultiplier1 = q.NewMults.Count > 0, IsMultiplier2 = q.NewMults.Count > 1, IsMultiplier3 = q.NewMults.Count > 2,
            Id = q.Id > 0 ? q.Id.ToString("x32", CultureInfo.InvariantCulture) : Guid.NewGuid().ToString("N"),
        };
        var rest = q.RcvdExch.Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        if (rest.Count > 0 && rest[0] == q.RcvdRst) rest.RemoveAt(0);
        foreach (var x in rest)
        {
            if (x.Length >= 4 && Geo.Locator.IsValid(x) && c.GridSquare.Length == 0) c.GridSquare = x.ToUpperInvariant();
            else if (x.All(char.IsDigit) && c.RcvNr == 0 && x.Length >= 3 && int.TryParse(x, out var n)) c.RcvNr = n;
            else if (c.Exchange1.Length == 0) c.Exchange1 = x;
            else c.MiscText = (c.MiscText + " " + x).Trim();
        }
        return c;
    }
}

/// <summary>Stato della radio per il pacchetto RadioInfo.</summary>
public sealed class N1mmRadioInfo
{
    public string StationName { get; set; } = Environment.MachineName;
    public int RadioNr { get; set; } = 1;
    public double FreqKHz { get; set; }
    public double TxFreqKHz { get; set; }
    public string Mode { get; set; } = "CW";
    public string MyCall { get; set; } = "";
    public string OpCall { get; set; } = "";
    public bool IsRunning { get; set; }
    public long FocusEntry { get; set; }
    public long EntryWindowHwnd { get; set; }
    public int Antenna { get; set; }
    public string Rotors { get; set; } = "";
    public int FocusRadioNr { get; set; } = 1;
    public bool IsStereo { get; set; }
    public bool IsSplit { get; set; }
    public int ActiveRadioNr { get; set; } = 1;
    public bool IsTransmitting { get; set; }
    public string FunctionKeyCaption { get; set; } = "";
    public string RadioName { get; set; } = "";
    public int AuxAntSelected { get; set; } = -1;
    public string AuxAntSelectedName { get; set; } = "";
    public bool IsConnected { get; set; } = true;
}

/// <summary>
/// Quando mandare RadioInfo: subito a ogni cambio che conta per un band decoder (banda, frequenza oltre la soglia,
/// modo, trasmissione, split e frequenza di TX, Run/S&amp;P, radio attiva), al massimo un pacchetto ogni
/// <see cref="MinInterval"/> (i cambi più fitti si raccolgono e parte l'ultimo stato), più un «battito» ogni
/// <see cref="Heartbeat"/> anche se non cambia niente (come N1MM). Una istanza per radio.
/// </summary>
public sealed class RadioInfoThrottle
{
    /// <summary>Spostamento minimo di frequenza (kHz) che fa partire subito un pacchetto. Gli spostamenti piccoli si
    /// sommano: conta la distanza dall'ultima frequenza inviata.</summary>
    public double FreqThresholdKHz { get; set; } = 1.0;
    public TimeSpan MinInterval { get; set; } = TimeSpan.FromMilliseconds(200);
    public TimeSpan Heartbeat { get; set; } = TimeSpan.FromSeconds(10);

    N1mmRadioInfo? _sent;
    DateTime _sentAt = DateTime.MinValue;

    /// <summary>Ultimo stato inviato (null prima del primo invio).</summary>
    public N1mmRadioInfo? LastSent => _sent;

    /// <summary>Vero se lo stato è cambiato in modo da interessare chi ascolta (band decoder, rotori, statistiche).</summary>
    public bool IsSignificant(N1mmRadioInfo prev, N1mmRadioInfo cur)
    {
        if (N1mmBroadcaster.BandMHz(prev.FreqKHz) != N1mmBroadcaster.BandMHz(cur.FreqKHz)) return true;
        if (Math.Abs(prev.FreqKHz - cur.FreqKHz) >= FreqThresholdKHz) return true;
        double ptx = prev.TxFreqKHz > 0 ? prev.TxFreqKHz : prev.FreqKHz, ctx = cur.TxFreqKHz > 0 ? cur.TxFreqKHz : cur.FreqKHz;
        if (N1mmBroadcaster.BandMHz(ptx) != N1mmBroadcaster.BandMHz(ctx) || Math.Abs(ptx - ctx) >= FreqThresholdKHz) return true;
        return prev.Mode != cur.Mode || prev.IsTransmitting != cur.IsTransmitting || prev.IsSplit != cur.IsSplit
            || prev.IsRunning != cur.IsRunning || prev.ActiveRadioNr != cur.ActiveRadioNr || prev.FocusRadioNr != cur.FocusRadioNr
            || prev.IsConnected != cur.IsConnected || prev.Antenna != cur.Antenna || prev.IsStereo != cur.IsStereo
            || prev.RadioNr != cur.RadioNr || prev.OpCall != cur.OpCall;
    }

    /// <summary>Si propone lo stato attuale: vero se va inviato adesso (e allora diventa l'«ultimo inviato»).</summary>
    public bool Offer(N1mmRadioInfo cur, DateTime now)
    {
        var since = now - _sentAt;
        bool send = _sent == null || since >= Heartbeat || since < TimeSpan.Zero
                    || (since >= MinInterval && IsSignificant(_sent, cur));
        if (!send) return false;
        _sent = cur; _sentAt = now;
        return true;
    }

    /// <summary>Dimentica l'ultimo invio: il prossimo stato parte subito.</summary>
    public void Reset() { _sent = null; _sentAt = DateTime.MinValue; }
}

/// <summary>
/// Trasmissioni UDP XML compatibili con N1MM Logger+ (porta predefinita 12060): contactinfo, contactreplace,
/// contactdelete, RadioInfo (a ogni cambio, al massimo 5 al secondo, e ogni 10 s), spot, AppInfo. Frequenze in unità di 10 Hz come in N1MM.
/// </summary>
public sealed class N1mmBroadcaster : IDisposable
{
    public const int DefaultPort = 12060;
    public string App { get; set; } = "YA-CONTEST";
    public List<IPEndPoint> Targets { get; } = new() { new IPEndPoint(IPAddress.Loopback, DefaultPort) };

    readonly UdpClient _udp;
    Timer? _radioTimer;

    public N1mmBroadcaster()
    {
        _udp = new UdpClient(AddressFamily.InterNetwork);
        _udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        _udp.EnableBroadcast = true;
        _udp.Client.Bind(new IPEndPoint(IPAddress.Any, 0));
    }

    /// <summary>Legge destinazioni nel formato N1MM "127.0.0.1:12060 192.168.1.255:12060".</summary>
    public void SetTargets(string spec)
    {
        Targets.Clear();
        foreach (var t in spec.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var p = t.Split(':');
            if (IPAddress.TryParse(p[0], out var ip))
                Targets.Add(new IPEndPoint(ip, p.Length > 1 && int.TryParse(p[1], out var port) ? port : DefaultPort));
        }
    }

    // ---------- formati ----------

    public static string Freq10Hz(double khz) => ((long)Math.Round(khz * 100)).ToString(CultureInfo.InvariantCulture);

    /// <summary>Banda in MHz come N1MM: 1.8, 3.5, 7, 14, 21, 28, 50, 144...</summary>
    public static string BandMHz(double khz)
    {
        var b = Band.FromKHz(khz);
        double low = b?.LowKHz ?? khz;
        double mhz = low / 1000.0;
        mhz = mhz switch { 5.25 => 5.3, 10.1 => 10, 18.068 => 18, 24.89 => 24, 420 => 432, _ => mhz };
        return mhz.ToString("0.###", CultureInfo.InvariantCulture);
    }

    public static string ModeName(Mode m, double khz) => m switch
    {
        Mode.SSB => khz > 0 && khz < 10000 && !(khz >= 5000 && khz < 5500) ? "LSB" : "USB",
        Mode.PSK => "PSK31",
        _ => m.ToString(),
    };

    static string B(bool v) => v ? "True" : "False";
    static string I(long v) => v.ToString(CultureInfo.InvariantCulture);
    static string Ts(DateTime t) => t.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    static string Xml(string root, IEnumerable<(string, string)> fields)
    {
        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n");
        using (var w = XmlWriter.Create(sb, new XmlWriterSettings { OmitXmlDeclaration = true, Indent = true, IndentChars = "\t", ConformanceLevel = ConformanceLevel.Fragment }))
        {
            w.WriteStartElement(root);
            foreach (var (k, v) in fields) w.WriteElementString(k, v ?? "");
            w.WriteEndElement();
        }
        return sb.ToString();
    }

    public string BuildAppInfo(string dbName, int contestNr, string contestName, string stationName, string myCall) =>
        Xml("AppInfo", new[] { ("app", App), ("dbname", dbName), ("contestnr", I(contestNr)), ("contestname", contestName), ("StationName", stationName), ("mycall", myCall) });

    IEnumerable<(string, string)> ContactFields(N1mmContact c) => new[]
    {
        ("app", App), ("contestname", c.ContestName), ("contestnr", I(c.ContestNr)), ("timestamp", Ts(c.TimeUtc)), ("mycall", c.MyCall),
        ("band", BandMHz(c.RxFreqKHz)), ("rxfreq", Freq10Hz(c.RxFreqKHz)), ("txfreq", Freq10Hz(c.TxFreqKHz)), ("operator", c.Operator),
        ("mode", c.Mode), ("call", c.Call), ("countryprefix", c.CountryPrefix), ("wpxprefix", c.WpxPrefix), ("stationprefix", c.StationPrefix),
        ("continent", c.Continent), ("snt", c.Snt), ("sntnr", I(c.SntNr)), ("rcv", c.Rcv), ("rcvnr", I(c.RcvNr)), ("gridsquare", c.GridSquare),
        ("exchange1", c.Exchange1), ("section", c.Section), ("comment", c.Comment), ("qth", c.Qth), ("name", c.Name), ("power", c.Power),
        ("misctext", c.MiscText), ("zone", I(c.Zone)), ("prec", c.Prec), ("ck", I(c.Ck)), ("ismultiplier1", c.IsMultiplier1 ? "1" : "0"),
        ("ismultiplier2", c.IsMultiplier2 ? "1" : "0"), ("ismultiplier3", c.IsMultiplier3 ? "1" : "0"), ("points", I(c.Points)),
        ("radionr", I(c.RadioNr)), ("run1run2", I(c.Run1Run2)), ("RoverLocation", c.RoverLocation), ("RadioInterfaced", c.RadioInterfaced ? "1" : "0"),
        ("NetworkedCompNr", I(c.NetworkedCompNr)), ("IsOriginal", B(c.IsOriginal)), ("NetBiosName", c.NetBiosName), ("IsRunQSO", c.IsRunQso ? "1" : "0"),
        ("StationName", c.StationName), ("ID", c.Id), ("IsClaimedQso", c.IsClaimedQso ? "1" : "0"),
        ("oldtimestamp", Ts(c.OldTimeUtc ?? c.TimeUtc)), ("oldcall", c.OldCall.Length > 0 ? c.OldCall : c.Call), ("SentExchange", c.SentExchange),
    };

    public string BuildContactInfo(N1mmContact c) => Xml("contactinfo", ContactFields(c));
    public string BuildContactReplace(N1mmContact c) => Xml("contactreplace", ContactFields(c));
    public string BuildLookupInfo(N1mmContact c) => Xml("lookupinfo", ContactFields(c));

    public string BuildContactDelete(N1mmContact c) => Xml("contactdelete", new[]
    {
        ("app", App), ("timestamp", Ts(c.OldTimeUtc ?? c.TimeUtc)), ("mycall", c.MyCall), ("band", BandMHz(c.RxFreqKHz)),
        ("call", c.OldCall.Length > 0 ? c.OldCall : c.Call), ("contestnr", I(c.ContestNr)), ("StationName", c.StationName), ("ID", c.Id),
    });

    public string BuildRadioInfo(N1mmRadioInfo r) => Xml("RadioInfo", new[]
    {
        ("app", App), ("StationName", r.StationName), ("RadioNr", I(r.RadioNr)), ("Freq", Freq10Hz(r.FreqKHz)),
        ("TXFreq", Freq10Hz(r.TxFreqKHz > 0 ? r.TxFreqKHz : r.FreqKHz)), ("Mode", r.Mode), ("mycall", r.MyCall),
        ("OpCall", r.OpCall.Length > 0 ? r.OpCall : r.MyCall), ("IsRunning", B(r.IsRunning)), ("FocusEntry", I(r.FocusEntry)),
        ("EntryWindowHwnd", I(r.EntryWindowHwnd)), ("Antenna", I(r.Antenna)), ("Rotors", r.Rotors), ("FocusRadioNr", I(r.FocusRadioNr)),
        ("IsStereo", B(r.IsStereo)), ("IsSplit", B(r.IsSplit)), ("ActiveRadioNr", I(r.ActiveRadioNr)), ("IsTransmitting", B(r.IsTransmitting)),
        ("FunctionKeyCaption", r.FunctionKeyCaption), ("RadioName", r.RadioName), ("AuxAntSelected", I(r.AuxAntSelected)),
        ("AuxAntSelectedName", r.AuxAntSelectedName), ("IsConnected", B(r.IsConnected)),
    });

    /// <summary>Spot; status: busy, bust, cq, dupe, qtc, single mult, double mult, new qso.</summary>
    public string BuildSpot(string stationName, string dxCall, double freqKHz, string spotter, DateTime timeUtc, string mode, string comment,
        string status = "new qso", bool delete = false) => Xml("spot", new[]
    {
        ("app", App), ("StationName", stationName), ("dxcall", dxCall), ("frequency", freqKHz.ToString("0.0", CultureInfo.InvariantCulture)),
        ("spottercall", spotter), ("timestamp", Ts(timeUtc)), ("action", delete ? "delete" : "add"), ("mode", mode), ("comment", comment),
        ("status", status), ("statuslist", status),
    });

    // ---------- invio ----------

    /// <summary>Invia un pacchetto a tutte le destinazioni. Non solleva eccezioni; restituisce il numero di invii riusciti.</summary>
    public int Send(string xml)
    {
        if (PracticeLog.Silent) return 0;
        var data = Encoding.UTF8.GetBytes(xml);
        int ok = 0;
        foreach (var t in Targets.ToArray())
        {
            try { _udp.Send(data, data.Length, t); ok++; }
            catch (SocketException) { /* destinazione non raggiungibile: ignora */ }
            catch (ObjectDisposedException) { return ok; }
        }
        return ok;
    }

    public void SendContact(N1mmContact c) => Send(BuildContactInfo(c));
    /// <summary>Modifica di un QSO: come N1MM invia contactdelete seguito da contactreplace.</summary>
    public void SendContactReplace(N1mmContact c) { Send(BuildContactDelete(c)); Send(BuildContactReplace(c)); }
    public void SendContactDelete(N1mmContact c) => Send(BuildContactDelete(c));
    public void SendRadioInfo(N1mmRadioInfo r) => Send(BuildRadioInfo(r));
    public void SendAppInfo(string dbName, int contestNr, string contestName, string stationName, string myCall) => Send(BuildAppInfo(dbName, contestNr, contestName, stationName, myCall));

    readonly Dictionary<int, RadioInfoThrottle> _throttles = new();
    /// <summary>Soglia di frequenza (kHz) per l'invio immediato di RadioInfo.</summary>
    public double RadioInfoThresholdKHz { get; set; } = 1.0;
    /// <summary>Battito di RadioInfo anche senza cambi (N1MM: 10 s).</summary>
    public TimeSpan RadioInfoHeartbeat { get; set; } = TimeSpan.FromSeconds(10);
    /// <summary>Intervallo minimo fra due RadioInfo della stessa radio (200 ms = al massimo 5 al secondo).</summary>
    public TimeSpan RadioInfoMinInterval { get; set; } = TimeSpan.FromMilliseconds(200);
    /// <summary>Pacchetti RadioInfo inviati (per la diagnostica e le prove).</summary>
    public int RadioInfoSent { get; private set; }

    /// <summary>Stato attuale di una radio: parte subito se è cambiato qualcosa che conta (con il limite di frequenza),
    /// oppure se è ora del battito. Vero se è partito.</summary>
    public bool OfferRadioInfo(N1mmRadioInfo r, DateTime? now = null)
    {
        RadioInfoThrottle t;
        lock (_throttles)
        {
            if (!_throttles.TryGetValue(r.RadioNr, out t!)) _throttles[r.RadioNr] = t = new RadioInfoThrottle();
            t.FreqThresholdKHz = RadioInfoThresholdKHz; t.Heartbeat = RadioInfoHeartbeat; t.MinInterval = RadioInfoMinInterval;
            if (!t.Offer(r, now ?? DateTime.UtcNow)) return false;
        }
        SendRadioInfo(r);
        RadioInfoSent++;
        return true;
    }

    /// <summary>
    /// Avvia RadioInfo: il provider (che può restituire più radio) si legge ogni <paramref name="poll"/> (default 100 ms) e
    /// il pacchetto parte subito ai cambi (al massimo 5 al secondo) e comunque ogni <see cref="RadioInfoHeartbeat"/>.
    /// </summary>
    public void StartRadioInfo(Func<IEnumerable<N1mmRadioInfo>> provider, TimeSpan? poll = null)
    {
        StopRadioInfo();
        var p = poll ?? TimeSpan.FromMilliseconds(100);
        int busy = 0;
        _radioTimer = new Timer(_ =>
        {
            if (Interlocked.Exchange(ref busy, 1) == 1) return;
            try { foreach (var r in provider()) OfferRadioInfo(r); } catch { /* mai eccezioni dal timer */ }
            finally { Volatile.Write(ref busy, 0); }
        }, null, TimeSpan.Zero, p);
    }

    public void StopRadioInfo() { _radioTimer?.Dispose(); _radioTimer = null; }

    public void Dispose()
    {
        StopRadioInfo();
        _udp.Dispose();
    }
}
