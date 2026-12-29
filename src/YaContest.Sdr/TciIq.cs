// YA-CONTEST — GPL-3.0-or-later
// I/Q dal TCI di Expert Electronics (SunSDR con ExpertSDR, e i programmi compatibili) per panadapter e skimmer.
// Fatti dal documento pubblico «TCI Protocol 2.1» (github.com/ExpertSDR3/TCI): WebSocket, comandi di testo
// «nome:arg,arg;», flussi binari con intestazione di 64 byte (16 uint32 little-endian: ricevitore, campioni/s, formato
// 0 = int16, 1 = int24, 2 = int32, 3 = float32, …, [5] numero di valori reali, [6] tipo: 0 = I/Q, [7] canali);
// iq_samplerate 48/96/192/384 kHz; dds = centro del ricevitore, cioè dell'I/Q.
using System.Buffers.Binary;
using System.Globalization;
using System.Net.WebSockets;
using System.Text;

namespace YaContest.Sdr;

public sealed class TciIq : IIqSource
{
    public const string DefaultAddress = "127.0.0.1:40001";
    public static readonly int[] Rates = { 48000, 96000, 192000, 384000 };
    const int HeaderLen = 64;

    readonly string _addr; readonly int _rx, _wantRate;
    readonly CancellationTokenSource _cts = new();
    readonly SemaphoreSlim _wmu = new(1, 1);
    ClientWebSocket? _ws;
    double _center, _rate;
    double _wanted = double.NaN;      // centro chiesto prima che il collegamento sia pronto
    float[] _i = Array.Empty<float>(), _q = Array.Empty<float>();
    volatile bool _streaming;

    public double SampleRate => Volatile.Read(ref _rate);
    public double CenterHz => Volatile.Read(ref _center);
    public string Status { get; private set; } = "";
    /// <summary>Arrivano campioni.</summary>
    public bool Streaming => _streaming;
    public event Action<float[], float[], int>? Samples;
    public event Action<string>? StatusChanged;

    /// <summary>Si collega da solo e si ricollega ogni 3 s se il programma dell'SDR si chiude.</summary>
    public TciIq(string address, int receiver, int rate, double centerHz)
    {
        _addr = string.IsNullOrWhiteSpace(address) ? DefaultAddress : address.Trim();
        _rx = Math.Clamp(receiver, 0, 7);
        _wantRate = Rates.OrderBy(r => Math.Abs(r - rate)).First();
        _rate = _wantRate; _center = centerHz;
        _ = Task.Run(Run);
    }

    void SetStatus(string s) { if (s == Status) return; Status = s; try { StatusChanged?.Invoke(s); } catch { } }

    async Task Run()
    {
        while (!_cts.IsCancellationRequested)
        {
            using var ws = new ClientWebSocket();
            try
            {
                using (var to = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token))
                {
                    to.CancelAfter(3000);
                    await ws.ConnectAsync(new Uri("ws://" + _addr), to.Token).ConfigureAwait(false);
                }
                _ws = ws;
                SetStatus($"collegato a {_addr}, in attesa dell'I/Q");
                await Send($"iq_samplerate:{_wantRate};").ConfigureAwait(false);
                await Send($"dds:{_rx};").ConfigureAwait(false);
                await Send($"iq_start:{_rx};").ConfigureAwait(false);
                var w = Volatile.Read(ref _wanted);
                if (!double.IsNaN(w)) await Send(Dds(w)).ConfigureAwait(false);
                await ReadLoop(ws).ConfigureAwait(false);
                SetStatus("collegamento TCI chiuso: riprovo");
            }
            catch (OperationCanceledException) when (_cts.IsCancellationRequested) { return; }
            catch (UriFormatException) { SetStatus($"indirizzo TCI non valido: {_addr}"); return; }
            catch (Exception) { SetStatus($"nessuna risposta da {_addr} (programma dell'SDR acceso e TCI abilitato?): riprovo"); }
            finally { _ws = null; _streaming = false; }
            try { await Task.Delay(3000, _cts.Token).ConfigureAwait(false); } catch { return; }
        }
    }

    string Dds(double hz) => $"dds:{_rx},{Math.Round(hz).ToString("0", CultureInfo.InvariantCulture)};";

    async Task Send(string cmd)
    {
        var ws = _ws;
        if (ws == null || ws.State != WebSocketState.Open) return;
        await _wmu.WaitAsync(_cts.Token).ConfigureAwait(false);
        try { await ws.SendAsync(Encoding.ASCII.GetBytes(cmd), WebSocketMessageType.Text, true, _cts.Token).ConfigureAwait(false); }
        finally { _wmu.Release(); }
    }

    /// <summary>Sposta il centro del ricevitore (DDS); il valore vero torna col messaggio «dds» del programma.</summary>
    public bool SetCenterHz(double hz)
    {
        if (hz <= 0) return false;
        Volatile.Write(ref _wanted, hz);
        if (_ws == null) { Volatile.Write(ref _center, hz); return true; }
        Volatile.Write(ref _center, Math.Round(hz));
        _ = Send(Dds(hz)).ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted);
        return true;
    }

    async Task ReadLoop(ClientWebSocket ws)
    {
        var buf = new byte[1 << 16];
        var msg = new MemoryStream();
        while (ws.State == WebSocketState.Open)
        {
            var res = await ws.ReceiveAsync(new ArraySegment<byte>(buf), _cts.Token).ConfigureAwait(false);
            if (res.MessageType == WebSocketMessageType.Close) return;
            msg.Write(buf, 0, res.Count);
            if (msg.Length > 1 << 23) return;
            if (!res.EndOfMessage) continue;
            if (res.MessageType == WebSocketMessageType.Text)
            {
                foreach (var c in Encoding.ASCII.GetString(msg.GetBuffer(), 0, (int)msg.Length).Split(';')) OnCommand(c.Trim());
            }
            else OnBinary(msg.GetBuffer().AsSpan(0, (int)msg.Length));
            msg.SetLength(0);
        }
    }

    void OnCommand(string c)
    {
        if (!c.StartsWith("dds:", StringComparison.OrdinalIgnoreCase)) return;
        var a = c[4..].Split(',');
        if (a.Length < 2 || !int.TryParse(a[0], out var rx) || rx != _rx) return;
        if (double.TryParse(a[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var hz) && hz > 0) Volatile.Write(ref _center, hz);
    }

    void OnBinary(ReadOnlySpan<byte> d)
    {
        if (!Parse(d, _rx, ref _i, ref _q, out var n, out var rate)) return;
        if (rate > 0 && Math.Abs(rate - SampleRate) > 0.5) Volatile.Write(ref _rate, rate);
        if (!_streaming) { _streaming = true; SetStatus($"I/Q {rate / 1000.0:0} kS/s"); }
        try { Samples?.Invoke(_i, _q, n); } catch { }
    }

    /// <summary>Blocco binario TCI → I e Q (−1..1); false se non è il flusso I/Q del ricevitore <paramref name="receiver"/>.</summary>
    public static bool Parse(ReadOnlySpan<byte> d, int receiver, ref float[] i, ref float[] q, out int n, out int rate)
    {
        n = 0; rate = 0;
        if (d.Length < HeaderLen) return false;
        uint H(ReadOnlySpan<byte> s, int k) => BinaryPrimitives.ReadUInt32LittleEndian(s[(k * 4)..]);
        if (H(d, 6) != 0 || H(d, 0) != (uint)receiver) return false;
        rate = (int)H(d, 1);
        uint fmt = H(d, 2); int bps = fmt switch { 0 => 2, 1 => 3, 2 => 4, 3 => 4, _ => 0 };
        if (bps == 0) return false;
        var p = d[HeaderLen..];
        // length = valori reali (I e Q contati a parte); non si legge mai oltre i dati arrivati
        long count = Math.Min(H(d, 5), (uint)(p.Length / bps));
        n = (int)(count / 2);
        if (n <= 0) return false;
        if (i.Length < n) { i = new float[n]; q = new float[n]; }
        for (int k = 0; k < n; k++) { i[k] = Val(p[(2 * k * bps)..], fmt); q[k] = Val(p[((2 * k + 1) * bps)..], fmt); }
        return true;
    }

    static float Val(ReadOnlySpan<byte> b, uint fmt) => fmt switch
    {
        0 => BinaryPrimitives.ReadInt16LittleEndian(b) / 32768f,
        1 => ((b[0] << 8) | (b[1] << 16) | (b[2] << 24)) / 2147483648f,
        2 => BinaryPrimitives.ReadInt32LittleEndian(b) / 2147483648f,
        _ => BinaryPrimitives.ReadSingleLittleEndian(b),
    };

    public void Dispose()
    {
        try { Send($"iq_stop:{_rx};").Wait(500); } catch { }
        _cts.Cancel();
    }
}
