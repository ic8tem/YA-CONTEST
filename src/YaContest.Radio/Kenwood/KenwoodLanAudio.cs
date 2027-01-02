// YA-CONTEST — GPL-3.0-or-later
// Audio VoIP dei Kenwood TS-890S / TS-990S sulla LAN (KNS), sopra una sessione KenwoodLanTransport già collegata.
//
// Fonti (solo lette, codice non copiato alla lettera):
//  - open890 di Tony Collen (https://github.com/tonyc/open890, licenza MIT): lib/open890/tcp_client.ex ("##VP1;" = VoIP
//    alta qualità, "##VP2;" bassa qualità, "##VP0;" spento), lib/open890/udp_audio_server.ex e lib/open890/rtp.ex
//    (RTP su UDP 60001, intestazione di 12 byte), assets/js/hooks.js (riproduzione PCM 16 bit mono a 16000 Hz),
//    trasmissione: 320 campioni (20 ms) per pacchetto, RTP tipo 96, timestamp 0, SSRC 0x38393000, verso la porta 60001
//    della radio.
//  - wfview (https://github.com/wf-group/wfview, GPL-3): src/rtpaudio.cpp (stesso socket, legato alla porta 60001, per
//    ricevere e trasmettere; pacchetti TX da 640 byte = 320 campioni LPCM 16 bit, RTP tipo 96, SSRC 0x38393000),
//    include/lancodecs.h e src/radio/lancodecs.cpp (Kenwood a 16000 Hz fissi; ##VP1 = LPCM 16 bit, ##VP2 = ADPCM
//    IMA a blocchi), src/radio/kenwoodcommander.cpp (##TI0 = niente audio TX).
//
// Formato verificato in entrambi per la ricezione: RTP v2, tipo 96, numero di sequenza big-endian, dati PCM 16 bit con
// segno little-endian, mono, 16 kHz (VP1). In trasmissione i due progetti divergono: wfview manda PCM 16 bit con segno
// little-endian (lo stesso formato della ricezione, ed è quello che accetta il suo server che fa da radio), open890
// manda 16 bit "offset binary" big-endian (campione + 32768, prima il byte alto) attenuato a 1/100. Qui il predefinito è
// quello di wfview; l'altro resta selezionabile con TxEncoding. Nessuno dei due è stato provato qui con una radio vera.
//
// Sulla radio: menu LAN, KNS operation ON e, per trasmettere, la sorgente audio di modulazione su LAN (menu "Audio
// input for data/voice: LAN"); il PTT va comandato dal CAT (TX;/RX;).
using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using YaContest.Radio.Ports;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Kenwood;

/// <summary>Codifica dei campioni inviati alla radio.</summary>
public enum KenwoodTxEncoding
{
    /// <summary>16 bit con segno little-endian (wfview; stesso formato della ricezione).</summary>
    Pcm16LittleEndian,
    /// <summary>16 bit offset binary big-endian (open890: campione + 32768, prima il byte alto).</summary>
    OffsetBinaryBigEndian,
}

public sealed class KenwoodLanAudioSettings
{
    /// <summary>Porta UDP locale su cui la radio manda l'audio (KNS: 60001). 0 = scelta dal sistema (solo per le prove).</summary>
    public int LocalPort { get; set; } = 60001;
    /// <summary>Porta UDP della radio per l'audio TX (60001).</summary>
    public int RadioPort { get; set; } = 60001;
    /// <summary>Indirizzo della radio per l'audio TX; vuoto = quello del collegamento CAT.</summary>
    public string RadioHost { get; set; } = "";
    /// <summary>Abilita l'audio dal PC verso la radio.</summary>
    public bool EnableTx { get; set; } = true;
    public KenwoodTxEncoding TxEncoding { get; set; } = KenwoodTxEncoding.Pcm16LittleEndian;
    /// <summary>Guadagno applicato all'audio TX (open890 usava 0,01 sul microfono del browser).</summary>
    public float TxGain { get; set; } = 1.0f;
    /// <summary>Buchi fino a questo numero di pacchetti (20 ms l'uno) diventano silenzio; oltre si riparte.</summary>
    public int MaxGapFillPackets { get; set; } = 10;
    /// <summary>Manda "##VP0;" alla radio in Stop().</summary>
    public bool DisableVoipOnStop { get; set; } = true;

    public KenwoodLanAudioSettings Clone() => (KenwoodLanAudioSettings)MemberwiseClone();
}

/// <summary>Audio VoIP KNS (RTP su UDP 60001, PCM 16 bit mono 16 kHz) di un TS-890S / TS-990S collegato in rete.</summary>
public sealed class KenwoodLanAudio : ILanAudio
{
    public const int VoipSampleRate = 16000;
    public const int FrameSamples = 320;   // 20 ms
    const int RtpHeader = 12;
    const byte PayloadType = 96;
    const uint Ssrc = 0x38393000;

    readonly KenwoodLanTransport _t;
    readonly KenwoodLanAudioSettings _s;
    readonly object _lock = new();
    readonly LanAudioSequencer _seq;
    Socket? _sock;
    Thread? _rx;
    LanTxPacer? _pacer;
    LinearResampler? _txResampler;
    IPEndPoint? _radioEp;
    volatile bool _running;
    ushort _txSeq;
    int _lastPacketSamples = FrameSamples;

    public KenwoodLanAudio(KenwoodLanTransport transport, KenwoodLanAudioSettings? settings = null)
    {
        _t = transport ?? throw new ArgumentNullException(nameof(transport));
        _s = (settings ?? new KenwoodLanAudioSettings()).Clone();
        _seq = new LanAudioSequencer(_s.MaxGapFillPackets);
        _t.StatusChanged += OnTransportStatus;
        _t.LanMessage += OnLanMessage;
    }

    public event Action<float[], int, int>? Received;
    public Action<string>? Trace { get; set; }

    public int SampleRate => VoipSampleRate;
    public bool CanTransmit => _s.EnableTx && _t.TxAuthorized != false;
    public bool IsRunning => _running;
    /// <summary>Porta UDP locale effettiva (utile con LocalPort = 0).</summary>
    public int LocalPort { get { lock (_lock) return _sock?.LocalEndPoint is IPEndPoint ep ? ep.Port : 0; } }
    /// <summary>Ultimo stato VoIP annunciato dalla radio ("##VP0;"/"##VP1;"/"##VP2;"); null = non ancora.</summary>
    public int? VoipMode { get; private set; }

    public long PacketsReceived => _seq.Packets;
    public long PacketsLost => _seq.Lost;
    public long PacketsLate => _seq.Late;
    public long PacketsBad;
    public long TxPacketsSent;

    // ------------------------------------------------------------------ avvio e arresto

    public void Start()
    {
        lock (_lock)
        {
            if (_running) return;
            var host = string.IsNullOrWhiteSpace(_s.RadioHost) ? _t.Settings.Host : _s.RadioHost;
            _radioEp = new IPEndPoint(Resolve(host), _s.RadioPort);
            var sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            if (OperatingSystem.IsWindows())
            {
                // SIO_UDP_CONNRESET = off: un ICMP "porta irraggiungibile" non deve far fallire le ricezioni successive
                try { sock.IOControl(unchecked((int)0x9800000C), new byte[4], null); } catch { }
            }
            try { sock.Bind(new IPEndPoint(IPAddress.Any, _s.LocalPort)); }
            catch (SocketException ex)
            {
                sock.Dispose();
                throw new IOException($"Audio LAN Kenwood: porta UDP {_s.LocalPort} occupata (ARCP-890 o un altro programma la usa?): {ex.Message}", ex);
            }
            _sock = sock;
            lock (_seq) _seq.Reset();
            _running = true;
            _rx = new Thread(RxLoop) { IsBackground = true, Name = "YaContest Kenwood VoIP", Priority = ThreadPriority.AboveNormal };
            _rx.Start();
            if (_s.EnableTx) _pacer = new LanTxPacer(VoipSampleRate, SendFrame, "YaContest Kenwood VoIP TX");
        }
        EnableVoip();
    }

    public void Stop()
    {
        Socket? sock; Thread? rx; LanTxPacer? pacer;
        lock (_lock)
        {
            if (!_running) return;
            _running = false;
            sock = _sock; _sock = null;
            rx = _rx; _rx = null;
            pacer = _pacer; _pacer = null;
            _txResampler = null;
        }
        if (_s.DisableVoipOnStop && _t.IsLoggedIn)
            try { _t.SendLanCommand("##VP0;"); } catch (IOException) { }
        pacer?.Dispose();
        try { sock?.Dispose(); } catch { }
        if (rx != null && rx != Thread.CurrentThread) rx.Join(1000);
    }

    public void Dispose()
    {
        Stop();
        _t.StatusChanged -= OnTransportStatus;
        _t.LanMessage -= OnLanMessage;
    }

    void EnableVoip()
    {
        if (!_running || !_t.IsLoggedIn) return;   // dopo l'accesso lo rimanda OnTransportStatus
        try { _t.SendLanCommand("##VP1;"); Trace?.Invoke("VoIP: ##VP1; (LPCM 16 bit 16 kHz)"); }
        catch (IOException ex) { Trace?.Invoke("VoIP: ##VP1 non inviato: " + ex.Message); }
    }

    void OnTransportStatus(KenwoodLanStatus st, string _)
    {
        // dopo una ricollegata la radio riparte con il VoIP spento
        if (st == KenwoodLanStatus.Connected) EnableVoip();
        else lock (_seq) _seq.Reset();
    }

    void OnLanMessage(string f)
    {
        if (f.Length >= 6 && f.StartsWith("##VP", StringComparison.Ordinal) && f[4] is >= '0' and <= '9') VoipMode = f[4] - '0';
    }

    static IPAddress Resolve(string host)
    {
        host = host.Trim();
        if (IPAddress.TryParse(host, out var ip)) return ip;
        try
        {
            return Dns.GetHostAddresses(host).FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                ?? throw new IOException($"Audio LAN Kenwood: {host} non ha un indirizzo IPv4");
        }
        catch (SocketException ex) { throw new IOException($"Audio LAN Kenwood: nome {host} non trovato ({ex.Message})", ex); }
    }

    // ------------------------------------------------------------------ ricezione

    void RxLoop()
    {
        var buf = new byte[4096];
        Socket? sock;
        lock (_lock) sock = _sock;
        if (sock == null) return;
        while (_running)
        {
            int n;
            try
            {
                if (!sock.Poll(200_000, SelectMode.SelectRead)) continue;
                n = sock.Receive(buf);
            }
            catch (SocketException) { if (!_running) break; continue; }
            catch (ObjectDisposedException) { break; }
            try { OnDatagram(buf, n); }
            catch (Exception ex) { Trace?.Invoke("VoIP: pacchetto non gestito: " + ex.Message); }
        }
    }

    /// <summary>Un pacchetto RTP: intestazione (CSRC ed estensione saltate), dati PCM 16 bit LE.</summary>
    void OnDatagram(byte[] b, int n)
    {
        if (!TryParseRtp(b, n, out var seq, out var off, out var len) || len < 2) { Interlocked.Increment(ref PacketsBad); return; }
        int gap;
        lock (_seq) gap = _seq.Accept(seq);
        if (gap < 0) return;
        var handler = Received;
        if (handler == null) return;
        if (gap > 0)
        {
            int silence = gap * _lastPacketSamples;
            handler(new float[silence], silence, VoipSampleRate);
        }
        var samples = LanAudioDsp.Pcm16LeToFloat(b.AsSpan(off, len & ~1));
        _lastPacketSamples = samples.Length;
        handler(samples, samples.Length, VoipSampleRate);
    }

    internal static bool TryParseRtp(byte[] b, int n, out ushort seq, out int payloadOffset, out int payloadLength)
    {
        seq = 0; payloadOffset = 0; payloadLength = 0;
        if (n < RtpHeader) return false;
        if (b[0] >> 6 != 2) return false;                    // versione 2
        if ((b[1] & 0x7f) != PayloadType) return false;      // tipo 96 (come controlla wfview)
        int cc = b[0] & 0x0f;
        int off = RtpHeader + 4 * cc;
        if ((b[0] & 0x10) != 0)                              // estensione
        {
            if (n < off + 4) return false;
            off += 4 + 4 * BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(off + 2));
        }
        int end = n;
        if ((b[0] & 0x20) != 0 && n > off) end -= b[n - 1];  // padding
        if (end < off) return false;
        seq = BinaryPrimitives.ReadUInt16BigEndian(b.AsSpan(2));
        payloadOffset = off; payloadLength = end - off;
        return true;
    }

    // ------------------------------------------------------------------ trasmissione

    public void Send(float[] samples, int count, int rate)
    {
        if (samples == null) throw new ArgumentNullException(nameof(samples));
        if (rate <= 0) throw new ArgumentOutOfRangeException(nameof(rate));
        LanTxPacer? pacer; LinearResampler? rs;
        lock (_lock)
        {
            pacer = _pacer;
            if (pacer == null || !CanTransmit) return;
            if (_txResampler == null || _txResampler.FromRate != rate) _txResampler = new LinearResampler(rate, VoipSampleRate);
            rs = _txResampler;
        }
        var o = new List<float>(count * VoipSampleRate / rate + 2);
        lock (rs) rs.Process(samples, Math.Min(count, samples.Length), o);
        pacer.Push(o, _s.TxGain);
    }

    /// <summary>Svuota la coda TX (es. messaggio interrotto con ESC).</summary>
    public void ClearTx() { lock (_lock) _pacer?.Clear(); }
    /// <summary>Campioni TX ancora in coda (a 16 kHz).</summary>
    public int TxQueued { get { lock (_lock) return _pacer?.Queued ?? 0; } }

    void SendFrame(short[] frame)
    {
        Socket? sock; IPEndPoint? ep;
        lock (_lock) { sock = _sock; ep = _radioEp; }
        if (sock == null || ep == null || PracticeLog.Active) return;
        var p = BuildTxPacket(frame, _txSeq++, _s.TxEncoding);
        try { sock.SendTo(p, ep); Interlocked.Increment(ref TxPacketsSent); }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException) { Trace?.Invoke("VoIP TX: " + ex.Message); }
    }

    internal static byte[] BuildTxPacket(short[] frame, ushort seq, KenwoodTxEncoding enc)
    {
        var p = new byte[RtpHeader + frame.Length * 2];
        p[0] = 0x80;              // v2, niente padding/estensione/CSRC
        p[1] = PayloadType;       // marker 0
        BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(2), seq);
        // timestamp 0 come open890 e wfview
        BinaryPrimitives.WriteUInt32BigEndian(p.AsSpan(8), Ssrc);
        for (int i = 0; i < frame.Length; i++)
        {
            int o = RtpHeader + 2 * i;
            if (enc == KenwoodTxEncoding.Pcm16LittleEndian)
                BinaryPrimitives.WriteInt16LittleEndian(p.AsSpan(o), frame[i]);
            else
                BinaryPrimitives.WriteUInt16BigEndian(p.AsSpan(o), (ushort)(frame[i] + 32768));
        }
        return p;
    }
}
