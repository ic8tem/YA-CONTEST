// YA-CONTEST — GPL-3.0-or-later
// Flusso audio (porta 50003) del protocollo di rete Icom e la sua faccia pubblica ILanAudio.
// Porting in C# di icomUdpAudio di wfview (https://github.com/wf-group/wfview, GPL-3, src/radio/icomudpaudio.cpp,
// include/packettypes.h "audio_packet", include/lancodecs.h; lato radio in src/radio/icomserver.cpp), limitato a LPCM
// 16 bit mono.
//
// Il flusso si apre come gli altri (are-you-there → I-am-here → are-you-ready → I-am-ready, ping), dalla porta locale
// dichiarata nella richiesta del flusso (conninfo 0x90, campo audioport): la radio manda l'audio lì senza altre
// richieste. Pacchetto audio: intestazione comune di 0x10 byte (seq = sequenza del flusso, condivisa con gli idle) +
//   0x10 ident (LE: 0x0080 audio; in TX 0x9781 quando i dati sono 0xa0 byte, come wfview)
//   0x12 sendseq (BE, sequenza dei soli pacchetti audio)   0x14 non usato   0x16 datalen (BE)
//   0x18 dati: LPCM 16 bit con segno little-endian, mono, alla frequenza concordata.
// La continuità si controlla su sendseq (il seq del flusso ha anche gli idle). In TX si mandano trame da 20 ms, in un
// solo datagramma se stanno in 1364 byte, altrimenti 1364 + il resto uno dietro l'altro (wfview: a passo diverso un
// IC-7610 trasmetteva senza modulazione).
//
// Frequenze nel pacchetto delle capacità (rxsample/txsample, maschera letta little-endian), dai valori che il server di
// wfview annuncia: 0x0001 = 24000, 0x0200 = 16000, 0x0400 = 32000, 0x0800 = 48000, 0x8000 = 12000, 0x8b01 = tutte;
// 0x0100 = 8000 è dedotto (unico bit rimasto in 0x8b01).
using YaContest.Radio.Ports;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Icom;

internal sealed class IcomAudioStream : IcomUdpStream
{
    public const byte CodecLpcm16Mono = 0x04;
    public const int AudioHeaderSize = 0x18;
    public const int MaxTxPayload = 1364;

    static readonly (ushort Bit, int Rate)[] RateBits =
    {
        (0x0100, 8000), (0x8000, 12000), (0x0200, 16000), (0x0001, 24000), (0x0400, 32000), (0x0800, 48000),
    };

    ushort _sendAudioSeq;
    readonly object _txLock = new();
    volatile bool _ready;

    public IcomAudioStream() : base("audio") { }

    /// <summary>Dati audio ricevuti: (sendseq, byte LPCM, inizio, lunghezza).</summary>
    public Action<ushort, byte[], int, int>? Audio;
    public bool IsReady => _ready;

    /// <summary>
    /// Sceglie la frequenza da chiedere: quella voluta se la maschera la comprende (o se la maschera non dice niente di
    /// noto), altrimenti la più vicina tra quelle offerte, preferendo le più alte a parità.
    /// </summary>
    public static int ChooseRate(ushort mask, int wanted)
    {
        if (wanted <= 0 || wanted == 24000) wanted = 16000;
        // niente 24 kHz: con LPCM 16 bit mono fa esattamente 48000 byte/s, combinazione che le radio accettano senza poi
        // mandare audio (Hamlib, rigs/icom/ICOM.md; IP-TRX-CTRL di IC8TEM, IcomRadioProfiles.RateFromBitmap)
        var offered = RateBits.Where(r => (mask & r.Bit) != 0 && r.Rate != 24000).Select(r => r.Rate).ToList();
        if (offered.Count == 0 || offered.Contains(wanted)) return wanted;
        return offered.OrderBy(r => Math.Abs(r - wanted)).ThenByDescending(r => r).First();
    }

    protected override void OnStarted()
    {
        // come wfview (startAudio): are-you-there e ping partono subito
        AreYouThereActive = true;
        KeepAliveActive = true;
    }

    protected override void OnPacket(byte[] r, bool duplicate)
    {
        var type = IcomPkt.Type(r);
        if (r.Length == IcomPkt.ControlSize)
        {
            if (type == IcomPkt.TypeAreYouReady)
            {
                RemoteId = IcomPkt.SentId(r);
                _ready = true;
            }
            return;
        }
        if (type == IcomPkt.TypeRetransmit || r.Length <= AudioHeaderSize || duplicate) return;
        int datalen = IcomPkt.U16BE(r, 0x16);
        int len = r.Length - AudioHeaderSize;
        if (datalen > 0 && datalen < len) len = datalen;
        Audio?.Invoke(IcomPkt.U16BE(r, 0x12), r, AudioHeaderSize, len);
    }

    /// <summary>Una trama TX (LPCM 16 bit LE), spezzata in datagrammi da al massimo 1364 byte.</summary>
    public void SendAudio(byte[] payload)
    {
        for (int o = 0; o < payload.Length; o += MaxTxPayload)
        {
            int n = Math.Min(MaxTxPayload, payload.Length - o);
            var p = IcomPkt.New(AudioHeaderSize + n, IcomPkt.TypeData, 0, MyId, RemoteId);
            IcomPkt.W16(p, 0x10, n == 0xa0 ? (ushort)0x9781 : (ushort)0x0080);
            IcomPkt.W16BE(p, 0x16, (ushort)n);
            lock (_txLock) { IcomPkt.W16BE(p, 0x12, _sendAudioSeq); _sendAudioSeq++; }
            Buffer.BlockCopy(payload, o, p, AudioHeaderSize, n);
            SendTracked(p);
        }
    }
}

/// <summary>
/// Audio di una radio Icom in rete (<see cref="IcomLanTransport.Audio"/>, con <see cref="IcomLanSettings.EnableAudio"/>).
/// L'oggetto resta lo stesso attraverso le ricollegate; il flusso sotto cambia. Start/Stop accendono e spengono solo
/// la consegna dei campioni: il flusso audio segue il collegamento CAT.
/// </summary>
public sealed class IcomLanAudio : ILanAudio
{
    readonly object _lock = new();
    readonly LanAudioSequencer _seq;
    IcomAudioStream? _stream;
    LanTxPacer? _pacer;
    LinearResampler? _txResampler;
    int _rxRate, _txRate;
    int _lastPacketSamples;
    volatile bool _running;
    bool _disposed;

    internal IcomLanAudio(IcomLanSettings s)
    {
        _seq = new LanAudioSequencer(s.AudioMaxGapFillPackets);
        _rxRate = s.AudioSampleRate > 0 ? s.AudioSampleRate : 16000;
    }

    public event Action<float[], int, int>? Received;
    public Action<string>? Trace { get; set; }

    /// <summary>Frequenza concordata con la radio (prima del collegamento: quella chiesta).</summary>
    public int SampleRate { get { lock (_lock) return _rxRate; } }
    /// <summary>Frequenza dell'audio TX (0 = la radio non accetta audio TX).</summary>
    public int TxSampleRate { get { lock (_lock) return _txRate; } }
    public bool CanTransmit { get { lock (_lock) return _txRate > 0 && _stream != null; } }
    /// <summary>Flusso audio aperto in questo momento (I-am-ready ricevuto).</summary>
    public bool IsStreaming { get { lock (_lock) return _stream?.IsReady == true; } }
    public bool IsRunning => _running;

    public long PacketsReceived { get { lock (_seq) return _seq.Packets; } }
    public long PacketsLost { get { lock (_seq) return _seq.Lost; } }
    public long PacketsLate { get { lock (_seq) return _seq.Late; } }
    public long TxFramesSent;

    public void Start() => _running = true;
    public void Stop() { _running = false; ClearTx(); }

    public void Dispose()
    {
        _running = false;
        LanTxPacer? p;
        lock (_lock) { _disposed = true; p = _pacer; _pacer = null; _stream = null; }
        p?.Dispose();
    }

    // ------------------------------------------------------------------ legame con il flusso (dal trasporto)

    internal void Attach(IcomAudioStream stream, int rxRate, int txRate)
    {
        LanTxPacer? old = null;
        lock (_lock)
        {
            if (_disposed) return;
            _stream = stream;
            _rxRate = rxRate;
            if (_txRate != txRate || (txRate > 0 && _pacer == null))
            {
                old = _pacer; _pacer = null;
                _txRate = txRate;
                _txResampler = null;
                if (txRate > 0) _pacer = new LanTxPacer(txRate, SendFrame, "YaContest Icom audio TX");
            }
            _lastPacketSamples = rxRate / 50;
        }
        lock (_seq) _seq.Reset();
        old?.Dispose();
        stream.Audio = OnAudio;
    }

    internal void Detach(IcomAudioStream? stream)
    {
        lock (_lock)
        {
            if (stream != null && _stream != stream) return;
            _stream = null;
        }
        if (stream != null) stream.Audio = null;
        lock (_seq) _seq.Reset();
    }

    void OnAudio(ushort sendSeq, byte[] r, int off, int len)
    {
        int gap;
        lock (_seq) gap = _seq.Accept(sendSeq);
        if (gap < 0 || !_running) return;
        var handler = Received;
        if (handler == null) return;
        int rate;
        lock (_lock) rate = _rxRate;
        if (gap > 0)
        {
            int silence = gap * _lastPacketSamples;
            handler(new float[silence], silence, rate);
        }
        var samples = LanAudioDsp.Pcm16LeToFloat(r.AsSpan(off, len & ~1));
        if (samples.Length > 0) _lastPacketSamples = samples.Length;
        handler(samples, samples.Length, rate);
    }

    // ------------------------------------------------------------------ trasmissione

    public void Send(float[] samples, int count, int rate)
    {
        if (samples == null) throw new ArgumentNullException(nameof(samples));
        if (rate <= 0) throw new ArgumentOutOfRangeException(nameof(rate));
        LanTxPacer? pacer; LinearResampler rs;
        lock (_lock)
        {
            pacer = _pacer;
            if (pacer == null || _stream == null) return;
            if (_txResampler == null || _txResampler.FromRate != rate || _txResampler.ToRate != _txRate)
                _txResampler = new LinearResampler(rate, _txRate);
            rs = _txResampler;
        }
        var o = new List<float>(count * rs.ToRate / rate + 2);
        lock (rs) rs.Process(samples, Math.Min(count, samples.Length), o);
        pacer.Push(o, 1f);
    }

    public void ClearTx() { lock (_lock) _pacer?.Clear(); }
    public int TxQueued { get { lock (_lock) return _pacer?.Queued ?? 0; } }

    void SendFrame(short[] frame)
    {
        IcomAudioStream? s;
        lock (_lock) s = _stream;
        if (s == null || !s.IsReady || PracticeLog.Active) return;
        var payload = new byte[frame.Length * 2];
        for (int i = 0; i < frame.Length; i++) { payload[2 * i] = (byte)frame[i]; payload[2 * i + 1] = (byte)(frame[i] >> 8); }
        s.SendAudio(payload);
        Interlocked.Increment(ref TxFramesSent);
    }
}
