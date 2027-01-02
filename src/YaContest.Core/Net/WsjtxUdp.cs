// YA-CONTEST — GPL-3.0-or-later
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Net;

/// <summary>Scrittura in formato QDataStream (big-endian, Qt 5.4) come in WSJT-X NetworkMessage.</summary>
public sealed class QDataWriter
{
    readonly MemoryStream _ms = new();
    readonly byte[] _b = new byte[8];

    public byte[] ToArray() => _ms.ToArray();
    public void U8(byte v) => _ms.WriteByte(v);
    public void I8(sbyte v) => _ms.WriteByte(unchecked((byte)v));
    public void Bool(bool v) => _ms.WriteByte(v ? (byte)1 : (byte)0);
    public void U16(ushort v) { BinaryPrimitives.WriteUInt16BigEndian(_b, v); _ms.Write(_b, 0, 2); }
    public void U32(uint v) { BinaryPrimitives.WriteUInt32BigEndian(_b, v); _ms.Write(_b, 0, 4); }
    public void I32(int v) { BinaryPrimitives.WriteInt32BigEndian(_b, v); _ms.Write(_b, 0, 4); }
    public void U64(ulong v) { BinaryPrimitives.WriteUInt64BigEndian(_b, v); _ms.Write(_b, 0, 8); }
    public void I64(long v) { BinaryPrimitives.WriteInt64BigEndian(_b, v); _ms.Write(_b, 0, 8); }
    public void F64(double v) => I64(BitConverter.DoubleToInt64Bits(v));

    /// <summary>QByteArray UTF-8; null → lunghezza 0xFFFFFFFF.</summary>
    public void Utf8(string? s)
    {
        if (s == null) { U32(0xFFFFFFFF); return; }
        var d = Encoding.UTF8.GetBytes(s);
        U32((uint)d.Length); _ms.Write(d, 0, d.Length);
    }

    /// <summary>QTime: millisecondi dalla mezzanotte.</summary>
    public void Time(TimeSpan t) => U32((uint)Math.Round(t.TotalMilliseconds));

    /// <summary>QDateTime (Qt ≥ 5.2): giorno giuliano, ms del giorno, timespec (1 = UTC).</summary>
    public void DateTime(DateTime t)
    {
        var u = t.Kind == DateTimeKind.Local ? t.ToUniversalTime() : t;
        I64(JulianDay(u.Date));
        U32((uint)Math.Round(u.TimeOfDay.TotalMilliseconds));
        U8(1);
    }

    /// <summary>QColor: spec (1 = RGB), alpha, red, green, blue, pad a 16 bit (valore 8 bit × 0x101). Null → colore non valido.</summary>
    public void Color(WsjtxColor? c)
    {
        if (c == null) { I8(0); U16(0xFFFF); U16(0); U16(0); U16(0); U16(0); return; }
        I8(1);
        U16((ushort)(c.Value.A * 0x101)); U16((ushort)(c.Value.R * 0x101)); U16((ushort)(c.Value.G * 0x101)); U16((ushort)(c.Value.B * 0x101)); U16(0);
    }

    public static long JulianDay(DateTime date) => (long)(date.Date - new DateTime(1970, 1, 1)).TotalDays + 2440588;
}

/// <summary>Lettura QDataStream big-endian.</summary>
public sealed class QDataReader
{
    readonly byte[] _d;
    int _p;
    public QDataReader(byte[] data) { _d = data; }
    public bool AtEnd => _p >= _d.Length;
    public int Remaining => _d.Length - _p;

    void Need(int n) { if (_p + n > _d.Length) throw new EndOfStreamException("Messaggio WSJT-X troncato"); }
    public byte U8() { Need(1); return _d[_p++]; }
    public sbyte I8() => unchecked((sbyte)U8());
    public bool Bool() => U8() != 0;
    public ushort U16() { Need(2); var v = BinaryPrimitives.ReadUInt16BigEndian(_d.AsSpan(_p)); _p += 2; return v; }
    public uint U32() { Need(4); var v = BinaryPrimitives.ReadUInt32BigEndian(_d.AsSpan(_p)); _p += 4; return v; }
    public int I32() { Need(4); var v = BinaryPrimitives.ReadInt32BigEndian(_d.AsSpan(_p)); _p += 4; return v; }
    public ulong U64() { Need(8); var v = BinaryPrimitives.ReadUInt64BigEndian(_d.AsSpan(_p)); _p += 8; return v; }
    public long I64() { Need(8); var v = BinaryPrimitives.ReadInt64BigEndian(_d.AsSpan(_p)); _p += 8; return v; }
    public double F64() => BitConverter.Int64BitsToDouble(I64());

    public string Utf8()
    {
        uint n = U32();
        if (n == 0xFFFFFFFF) return "";
        Need((int)n);
        var s = Encoding.UTF8.GetString(_d, _p, (int)n); _p += (int)n; return s;
    }

    public TimeSpan Time() { uint ms = U32(); return ms == 0xFFFFFFFF ? TimeSpan.Zero : TimeSpan.FromMilliseconds(ms); }

    public DateTime DateTime()
    {
        long jd = I64(); uint ms = U32(); byte spec = U8();
        int offset = 0;
        if (spec == 2) offset = I32();
        else if (spec == 3) Utf8();   // QTimeZone: id come QByteArray
        var d = new DateTime(1970, 1, 1).AddDays(jd - 2440588).AddMilliseconds(ms == 0xFFFFFFFF ? 0 : ms);
        if (spec == 2) d = d.AddSeconds(-offset);
        return System.DateTime.SpecifyKind(d, spec == 0 ? DateTimeKind.Local : DateTimeKind.Utc);
    }

    public WsjtxColor? Color()
    {
        sbyte spec = I8(); ushort a = U16(), r = U16(), g = U16(), b = U16(); U16();
        if (spec == 0) return null;
        return new WsjtxColor((byte)(r >> 8), (byte)(g >> 8), (byte)(b >> 8), (byte)(a >> 8));
    }
}

public readonly record struct WsjtxColor(byte R, byte G, byte B, byte A = 255)
{
    public static WsjtxColor FromRgb(byte r, byte g, byte b) => new(r, g, b, 255);
}

public enum WsjtxType : uint
{
    Heartbeat = 0, Status = 1, Decode = 2, Clear = 3, Reply = 4, QsoLogged = 5, Close = 6, Replay = 7, HaltTx = 8, FreeText = 9,
    WsprDecode = 10, Location = 11, LoggedAdif = 12, HighlightCallsign = 13, SwitchConfiguration = 14, Configure = 15,
}

public abstract record WsjtxMessage(string Id)
{
    public abstract WsjtxType Type { get; }
    public uint Schema { get; init; } = 3;
}

public sealed record WsjtxHeartbeat(string Id, uint MaxSchema, string Version, string Revision) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.Heartbeat; }

public sealed record WsjtxStatus(string Id) : WsjtxMessage(Id)
{
    public override WsjtxType Type => WsjtxType.Status;
    public ulong DialFrequencyHz { get; init; }
    public string Mode { get; init; } = "";
    public string DxCall { get; init; } = "";
    public string Report { get; init; } = "";
    public string TxMode { get; init; } = "";
    public bool TxEnabled { get; init; }
    public bool Transmitting { get; init; }
    public bool Decoding { get; init; }
    public uint RxDf { get; init; }
    public uint TxDf { get; init; }
    public string DeCall { get; init; } = "";
    public string DeGrid { get; init; } = "";
    public string DxGrid { get; init; } = "";
    public bool TxWatchdog { get; init; }
    public string SubMode { get; init; } = "";
    public bool FastMode { get; init; }
    public byte SpecialOperationMode { get; init; }
    public uint FrequencyTolerance { get; init; } = uint.MaxValue;
    public uint TrPeriod { get; init; } = uint.MaxValue;
    public string ConfigurationName { get; init; } = "";
    public string TxMessage { get; init; } = "";
}

public sealed record WsjtxDecode(string Id, bool New, TimeSpan Time, int Snr, double DeltaTime, uint DeltaFrequency, string Mode, string Message, bool LowConfidence, bool OffAir) : WsjtxMessage(Id)
{
    public override WsjtxType Type => WsjtxType.Decode;
}

public sealed record WsjtxClear(string Id, byte? Window = null) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.Clear; }

public sealed record WsjtxReply(string Id, TimeSpan Time, int Snr, double DeltaTime, uint DeltaFrequency, string Mode, string Message, bool LowConfidence, byte Modifiers) : WsjtxMessage(Id)
{
    public override WsjtxType Type => WsjtxType.Reply;
    public static WsjtxReply From(WsjtxDecode d, byte modifiers = 0) => new(d.Id, d.Time, d.Snr, d.DeltaTime, d.DeltaFrequency, d.Mode, d.Message, d.LowConfidence, modifiers);
}

public sealed record WsjtxQsoLogged(string Id) : WsjtxMessage(Id)
{
    public override WsjtxType Type => WsjtxType.QsoLogged;
    public DateTime TimeOff { get; init; }
    public string DxCall { get; init; } = "";
    public string DxGrid { get; init; } = "";
    public ulong TxFrequencyHz { get; init; }
    public string Mode { get; init; } = "";
    public string ReportSent { get; init; } = "";
    public string ReportReceived { get; init; } = "";
    public string TxPower { get; init; } = "";
    public string Comments { get; init; } = "";
    public string Name { get; init; } = "";
    public DateTime TimeOn { get; init; }
    public string OperatorCall { get; init; } = "";
    public string MyCall { get; init; } = "";
    public string MyGrid { get; init; } = "";
    public string ExchangeSent { get; init; } = "";
    public string ExchangeReceived { get; init; } = "";
    public string AdifPropagationMode { get; init; } = "";
}

public sealed record WsjtxClose(string Id) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.Close; }
public sealed record WsjtxReplay(string Id) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.Replay; }
public sealed record WsjtxHaltTx(string Id, bool AutoTxOnly) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.HaltTx; }
public sealed record WsjtxFreeText(string Id, string Text, bool Send) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.FreeText; }
public sealed record WsjtxLocation(string Id, string Location) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.Location; }
public sealed record WsjtxLoggedAdif(string Id, string Adif) : WsjtxMessage(Id) { public override WsjtxType Type => WsjtxType.LoggedAdif; }
public sealed record WsjtxHighlightCallsign(string Id, string Callsign, WsjtxColor? Background, WsjtxColor? Foreground, bool HighlightLast) : WsjtxMessage(Id)
{
    public override WsjtxType Type => WsjtxType.HighlightCallsign;
}
/// <summary>Messaggio di tipo non gestito (conservato grezzo).</summary>
public sealed record WsjtxUnknown(string Id, uint RawType, byte[] Payload) : WsjtxMessage(Id) { public override WsjtxType Type => (WsjtxType)RawType; }

/// <summary>Codifica e decodifica dei messaggi del protocollo UDP di WSJT-X (NetworkMessage.hpp), schema 2/3.</summary>
public static class WsjtxCodec
{
    public const uint Magic = 0xadbccbda;

    public static byte[] Encode(WsjtxMessage m)
    {
        var w = new QDataWriter();
        w.U32(Magic); w.U32(m.Schema); w.U32((uint)m.Type); w.Utf8(m.Id);
        switch (m)
        {
            case WsjtxHeartbeat h: w.U32(h.MaxSchema); w.Utf8(h.Version); w.Utf8(h.Revision); break;
            case WsjtxStatus s:
                w.U64(s.DialFrequencyHz); w.Utf8(s.Mode); w.Utf8(s.DxCall); w.Utf8(s.Report); w.Utf8(s.TxMode);
                w.Bool(s.TxEnabled); w.Bool(s.Transmitting); w.Bool(s.Decoding); w.U32(s.RxDf); w.U32(s.TxDf);
                w.Utf8(s.DeCall); w.Utf8(s.DeGrid); w.Utf8(s.DxGrid); w.Bool(s.TxWatchdog); w.Utf8(s.SubMode); w.Bool(s.FastMode);
                w.U8(s.SpecialOperationMode); w.U32(s.FrequencyTolerance); w.U32(s.TrPeriod); w.Utf8(s.ConfigurationName); w.Utf8(s.TxMessage);
                break;
            case WsjtxDecode d:
                w.Bool(d.New); w.Time(d.Time); w.I32(d.Snr); w.F64(d.DeltaTime); w.U32(d.DeltaFrequency); w.Utf8(d.Mode); w.Utf8(d.Message);
                w.Bool(d.LowConfidence); w.Bool(d.OffAir); break;
            case WsjtxClear c: if (c.Window != null) w.U8(c.Window.Value); break;
            case WsjtxReply r:
                w.Time(r.Time); w.I32(r.Snr); w.F64(r.DeltaTime); w.U32(r.DeltaFrequency); w.Utf8(r.Mode); w.Utf8(r.Message);
                w.Bool(r.LowConfidence); w.U8(r.Modifiers); break;
            case WsjtxQsoLogged q:
                w.DateTime(q.TimeOff); w.Utf8(q.DxCall); w.Utf8(q.DxGrid); w.U64(q.TxFrequencyHz); w.Utf8(q.Mode); w.Utf8(q.ReportSent);
                w.Utf8(q.ReportReceived); w.Utf8(q.TxPower); w.Utf8(q.Comments); w.Utf8(q.Name); w.DateTime(q.TimeOn); w.Utf8(q.OperatorCall);
                w.Utf8(q.MyCall); w.Utf8(q.MyGrid); w.Utf8(q.ExchangeSent); w.Utf8(q.ExchangeReceived); w.Utf8(q.AdifPropagationMode); break;
            case WsjtxClose: case WsjtxReplay: break;
            case WsjtxHaltTx h: w.Bool(h.AutoTxOnly); break;
            case WsjtxFreeText f: w.Utf8(f.Text); w.Bool(f.Send); break;
            case WsjtxLocation l: w.Utf8(l.Location); break;
            case WsjtxLoggedAdif a: w.Utf8(a.Adif); break;
            case WsjtxHighlightCallsign hc: w.Utf8(hc.Callsign); w.Color(hc.Background); w.Color(hc.Foreground); w.Bool(hc.HighlightLast); break;
            case WsjtxUnknown u: var b = w; foreach (var x in u.Payload) b.U8(x); break;
        }
        return w.ToArray();
    }

    /// <summary>Decodifica un datagramma; null se non è un messaggio WSJT-X valido. I campi aggiunti nelle versioni recenti sono opzionali.</summary>
    public static WsjtxMessage? Decode(byte[] data)
    {
        try
        {
            var r = new QDataReader(data);
            if (r.U32() != Magic) return null;
            uint schema = r.U32();
            uint type = r.U32();
            string id = r.Utf8();
            switch ((WsjtxType)type)
            {
                case WsjtxType.Heartbeat:
                {
                    uint max = r.AtEnd ? 2 : r.U32();
                    string ver = r.AtEnd ? "" : r.Utf8(), rev = r.AtEnd ? "" : r.Utf8();
                    return new WsjtxHeartbeat(id, max, ver, rev) { Schema = schema };
                }
                case WsjtxType.Status:
                {
                    var s = new WsjtxStatus(id)
                    {
                        Schema = schema, DialFrequencyHz = r.U64(), Mode = r.Utf8(), DxCall = r.Utf8(), Report = r.Utf8(), TxMode = r.Utf8(),
                        TxEnabled = r.Bool(), Transmitting = r.Bool(), Decoding = r.Bool(),
                    };
                    if (r.AtEnd) return s;
                    s = s with { RxDf = r.U32(), TxDf = r.U32(), DeCall = r.Utf8(), DeGrid = r.Utf8(), DxGrid = r.Utf8() };
                    if (r.AtEnd) return s;
                    s = s with { TxWatchdog = r.Bool() };
                    if (r.AtEnd) return s;
                    s = s with { SubMode = r.Utf8(), FastMode = r.Bool() };
                    if (r.AtEnd) return s;
                    s = s with { SpecialOperationMode = r.U8() };
                    if (r.AtEnd) return s;
                    s = s with { FrequencyTolerance = r.U32(), TrPeriod = r.U32() };
                    if (r.AtEnd) return s;
                    s = s with { ConfigurationName = r.Utf8() };
                    if (r.AtEnd) return s;
                    return s with { TxMessage = r.Utf8() };
                }
                case WsjtxType.Decode:
                {
                    bool nw = r.Bool(); var t = r.Time(); int snr = r.I32(); double dt = r.F64(); uint df = r.U32();
                    string mode = r.Utf8(), msg = r.Utf8();
                    bool low = !r.AtEnd && r.Bool(); bool off = !r.AtEnd && r.Bool();
                    return new WsjtxDecode(id, nw, t, snr, dt, df, mode, msg, low, off) { Schema = schema };
                }
                case WsjtxType.Clear: return new WsjtxClear(id, r.AtEnd ? null : r.U8()) { Schema = schema };
                case WsjtxType.Reply:
                {
                    var t = r.Time(); int snr = r.I32(); double dt = r.F64(); uint df = r.U32(); string mode = r.Utf8(), msg = r.Utf8();
                    bool low = !r.AtEnd && r.Bool(); byte mod = r.AtEnd ? (byte)0 : r.U8();
                    return new WsjtxReply(id, t, snr, dt, df, mode, msg, low, mod) { Schema = schema };
                }
                case WsjtxType.QsoLogged:
                {
                    var q = new WsjtxQsoLogged(id)
                    {
                        Schema = schema, TimeOff = r.DateTime(), DxCall = r.Utf8(), DxGrid = r.Utf8(), TxFrequencyHz = r.U64(), Mode = r.Utf8(),
                        ReportSent = r.Utf8(), ReportReceived = r.Utf8(), TxPower = r.Utf8(), Comments = r.Utf8(), Name = r.Utf8(),
                    };
                    if (r.AtEnd) return q;
                    q = q with { TimeOn = r.DateTime() };
                    if (r.AtEnd) return q;
                    q = q with { OperatorCall = r.Utf8() };
                    if (r.AtEnd) return q;
                    q = q with { MyCall = r.Utf8(), MyGrid = r.Utf8() };
                    if (r.AtEnd) return q;
                    q = q with { ExchangeSent = r.Utf8(), ExchangeReceived = r.Utf8() };
                    if (r.AtEnd) return q;
                    return q with { AdifPropagationMode = r.Utf8() };
                }
                case WsjtxType.Close: return new WsjtxClose(id) { Schema = schema };
                case WsjtxType.Replay: return new WsjtxReplay(id) { Schema = schema };
                case WsjtxType.HaltTx: return new WsjtxHaltTx(id, !r.AtEnd && r.Bool()) { Schema = schema };
                case WsjtxType.FreeText: { var tx = r.Utf8(); return new WsjtxFreeText(id, tx, !r.AtEnd && r.Bool()) { Schema = schema }; }
                case WsjtxType.Location: return new WsjtxLocation(id, r.Utf8()) { Schema = schema };
                case WsjtxType.LoggedAdif: return new WsjtxLoggedAdif(id, r.Utf8()) { Schema = schema };
                case WsjtxType.HighlightCallsign:
                {
                    var call = r.Utf8(); var bg = r.Color(); var fg = r.Color();
                    return new WsjtxHighlightCallsign(id, call, bg, fg, !r.AtEnd && r.Bool()) { Schema = schema };
                }
                default:
                {
                    var rest = new byte[r.Remaining];
                    Array.Copy(data, data.Length - rest.Length, rest, 0, rest.Length);
                    return new WsjtxUnknown(id, type, rest) { Schema = schema };
                }
            }
        }
        catch (EndOfStreamException) { return null; }
        catch (ArgumentException) { return null; }
    }
}

/// <summary>
/// Server UDP per WSJT-X, JTDX, MSHV, NBMODES-IC8TEM (stesso protocollo; qualunque id client è accettato).
/// Riceve Heartbeat/Status/Decode/Clear/QSOLogged/Close/LoggedADIF e invia Reply/HaltTx/FreeText/HighlightCallsign/Location
/// all'indirizzo da cui il client ha trasmesso.
/// </summary>
public sealed class WsjtxServer : IDisposable
{
    public const int DefaultPort = 2237;
    public const uint OurMaxSchema = 3;

    sealed class Client { public IPEndPoint Ep = null!; public uint Schema = 2; public DateTime LastSeenUtc; }

    readonly UdpClient _udp;
    readonly Dictionary<string, Client> _clients = new();
    readonly object _lock = new();
    CancellationTokenSource? _cts;
    Task? _rx;

    public event Action<WsjtxMessage, IPEndPoint>? MessageReceived;
    public event Action<WsjtxHeartbeat>? Heartbeat;
    public event Action<WsjtxStatus>? Status;
    public event Action<WsjtxDecode>? Decoded;
    public event Action<WsjtxClear>? Cleared;
    public event Action<WsjtxQsoLogged>? QsoLogged;
    public event Action<WsjtxLoggedAdif>? LoggedAdif;
    public event Action<WsjtxClose>? ClientClosed;
    /// <summary>Si ascoltano solo i programmi di questo PC: su una rete con più postazioni, o col multicast, arriverebbero anche i QSO degli altri.</summary>
    public bool ThisPcOnly { get; set; } = true;
    /// <summary>Un QSO da un altro PC è stato ignorato (una volta per indirizzo).</summary>
    public event Action<IPAddress>? OtherPcIgnored;
    readonly HashSet<IPAddress> _told = new();
    /// <summary>Errori di ricezione (il server non si ferma).</summary>
    public event Action<Exception>? Error;

    public IPEndPoint LocalEndPoint => (IPEndPoint)_udp.Client.LocalEndPoint!;

    /// <param name="multicastGroup">Gruppo multicast da cui ricevere (es. 224.0.0.1 o 239.255.0.1), opzionale.</param>
    public WsjtxServer(int port = DefaultPort, IPAddress? bindAddress = null, IPAddress? multicastGroup = null)
    {
        _udp = new UdpClient(AddressFamily.InterNetwork);
        // porta condivisibile con altri programmi (JTAlert, GridTracker...): su Windows serve anche ExclusiveAddressUse = false
        try { _udp.ExclusiveAddressUse = false; } catch { }
        _udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        _udp.Client.Bind(new IPEndPoint(bindAddress ?? IPAddress.Any, port));
        if (multicastGroup != null) _udp.JoinMulticastGroup(multicastGroup);
    }

    public IReadOnlyList<string> ClientIds { get { lock (_lock) return _clients.Keys.ToList(); } }

    public void Start()
    {
        if (_rx != null) return;
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;
        _rx = Task.Run(async () =>
        {
            while (!ct.IsCancellationRequested)
            {
                UdpReceiveResult res;
                try { res = await _udp.ReceiveAsync().ConfigureAwait(false); }
                catch (ObjectDisposedException) { break; }
                catch (SocketException ex) { if (ct.IsCancellationRequested) break; Error?.Invoke(ex); continue; }
                try { Handle(res.Buffer, res.RemoteEndPoint); }
                catch (Exception ex) { Error?.Invoke(ex); }
            }
        });
    }

    /// <summary>Elabora un datagramma (pubblico per i test).</summary>
    public void Handle(byte[] data, IPEndPoint from)
    {
        var m = WsjtxCodec.Decode(data);
        if (m == null) return;
        if (ThisPcOnly && !LocalAddresses.IsThisPc(from.Address))
        {
            if (m is WsjtxQsoLogged or WsjtxLoggedAdif && _told.Add(from.Address)) OtherPcIgnored?.Invoke(from.Address);
            return;
        }
        lock (_lock)
        {
            if (!_clients.TryGetValue(m.Id, out var c)) _clients[m.Id] = c = new Client();
            c.Ep = from; c.LastSeenUtc = DateTime.UtcNow;
            if (m is WsjtxHeartbeat hb) c.Schema = Math.Min(hb.MaxSchema == 0 ? 2 : hb.MaxSchema, OurMaxSchema);
            if (m is WsjtxClose) _clients.Remove(m.Id);
        }
        MessageReceived?.Invoke(m, from);
        switch (m)
        {
            case WsjtxHeartbeat h:
                Heartbeat?.Invoke(h);
                // risposta con lo schema negoziato
                Send(new WsjtxHeartbeat(h.Id, OurMaxSchema, "0.1", "YA-CONTEST"));
                break;
            case WsjtxStatus s: Status?.Invoke(s); break;
            case WsjtxDecode d: Decoded?.Invoke(d); break;
            case WsjtxClear c: Cleared?.Invoke(c); break;
            case WsjtxQsoLogged q: QsoLogged?.Invoke(q); break;
            case WsjtxLoggedAdif a: LoggedAdif?.Invoke(a); break;
            case WsjtxClose cl: ClientClosed?.Invoke(cl); break;
        }
    }

    /// <summary>Invia un messaggio al client con l'id indicato nel messaggio. Falso se il client non è noto.</summary>
    public bool Send(WsjtxMessage m)
    {
        if (PracticeLog.Active && m is not WsjtxHaltTx) return false;   // «Reply» fa chiamare WSJT-X; fermarlo si può sempre
        IPEndPoint ep; uint schema;
        lock (_lock)
        {
            if (!_clients.TryGetValue(m.Id, out var c)) return false;
            ep = c.Ep; schema = c.Schema;
        }
        var data = WsjtxCodec.Encode(m with { Schema = schema });
        try { _udp.Send(data, data.Length, ep); return true; }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException) { Error?.Invoke(ex); return false; }
    }

    public bool Reply(WsjtxDecode d, byte modifiers = 0) => Send(WsjtxReply.From(d, modifiers));
    public bool HaltTx(string id, bool autoTxOnly) => Send(new WsjtxHaltTx(id, autoTxOnly));
    public bool FreeText(string id, string text, bool send) => Send(new WsjtxFreeText(id, text, send));
    public bool Highlight(string id, string call, WsjtxColor? bg, WsjtxColor? fg, bool last = false) => Send(new WsjtxHighlightCallsign(id, call, bg, fg, last));
    public bool SetLocation(string id, string locator) => Send(new WsjtxLocation(id, locator));
    public bool ClearWindow(string id, byte window) => Send(new WsjtxClear(id, window));
    public bool RequestReplay(string id) => Send(new WsjtxReplay(id));

    public void Dispose()
    {
        _cts?.Cancel();
        _udp.Dispose();
        try { _rx?.Wait(500); } catch { }
    }
}
