using System.Buffers.Binary;
using System.Net.WebSockets;
using System.Text;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Audio;

/// <summary>
/// Client minimo TCI (Expert Electronics SunSDR / ExpertSDR e programmi compatibili) per PTT e audio
/// di trasmissione, come in WavPTT. Il TCI è un WebSocket: comandi testuali «nome:arg,arg;» e frame
/// binari con intestazione di 16 uint32 (64 byte). In trasmissione con sorgente «tci» la radio manda
/// frame tx_chrono (tipo 3) che chiedono N campioni; si risponde con un frame audio TX (tipo 2)
/// della stessa lunghezza.
/// </summary>
public sealed class TciAudio : IDisposable
{
    public const string DefaultAddress = "127.0.0.1:40001";
    const int TypeTxAudio = 2, TypeTxChrono = 3, HeaderLen = 64;

    readonly ClientWebSocket _ws = new();
    readonly SemaphoreSlim _wmu = new(1, 1);
    readonly CancellationTokenSource _cts = new();
    readonly object _lk = new();
    readonly TaskCompletionSource<int> _rateSeen = new(TaskCreationOptions.RunContinuationsAsynchronously);
    readonly TaskCompletionSource _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    readonly TaskCompletionSource _closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    float[]? _buf; int _pos, _silence, _drain, _rate; bool _ptt;
    TaskCompletionSource? _finished;

    public string Address { get; }
    public bool IsOpen => _ws.State == WebSocketState.Open && !_closed.Task.IsCompleted;

    TciAudio(string addr) { Address = addr; }

    /// <summary>Si collega (host:porta), attende «ready;» (al più 3 s) e avvia l'audio a <paramref name="rate"/> Hz.</summary>
    public static async Task<TciAudio> ConnectAsync(string address, int rate = 48000, CancellationToken ct = default)
    {
        var addr = string.IsNullOrWhiteSpace(address) ? DefaultAddress : address.Trim();
        var c = new TciAudio(addr);
        try
        {
            using var to = CancellationTokenSource.CreateLinkedTokenSource(ct); to.CancelAfter(3000);
            await c._ws.ConnectAsync(new Uri("ws://" + addr), to.Token).ConfigureAwait(false);
        }
        catch (Exception) { c.Dispose(); throw new IOException($"TCI: impossibile collegarsi a {addr} (ExpertSDR acceso e TCI abilitato?)"); }
        _ = Task.Run(c.ReadLoop);
        await Task.WhenAny(c._ready.Task, c._closed.Task, Task.Delay(3000, ct)).ConfigureAwait(false);   // alcuni server non mandano «ready;»
        if (c._closed.Task.IsCompleted) { c.Dispose(); throw new IOException("TCI: collegamento chiuso"); }
        await c.SendAsync($"audio_samplerate:{rate};").ConfigureAwait(false);
        await c.SendAsync("audio_start:0;").ConfigureAwait(false);
        return c;
    }

    public async Task SendAsync(string cmd)
    {
        await _wmu.WaitAsync().ConfigureAwait(false);
        try { await _ws.SendAsync(Encoding.ASCII.GetBytes(cmd), WebSocketMessageType.Text, true, _cts.Token).ConfigureAwait(false); }
        finally { _wmu.Release(); }
    }

    /// <summary>PTT con sorgente audio TCI sul ricevitore 0, o rilascio.</summary>
    public Task PttAsync(bool on)
    {
        if (on) PracticeLog.Check();
        lock (_lk) _ptt = on;
        return SendAsync(on ? "trx:0,true,tci;" : "trx:0,false;");
    }

    /// <summary>Trasmette i campioni mono (alla frequenza <paramref name="rate"/>); ritorna a consegna finita, più 150 ms di silenzio.</summary>
    public async Task PlayAsync(float[] samples, int rate, CancellationToken ct)
    {
        PracticeLog.Check();
        var first = await Task.WhenAny(_rateSeen.Task, _closed.Task, Task.Delay(3000, ct)).ConfigureAwait(false);
        if (first != _rateSeen.Task)
        {
            ct.ThrowIfCancellationRequested();
            throw new IOException(_closed.Task.IsCompleted ? "TCI: collegamento interrotto" : "TCI: la radio non chiede l'audio (in ExpertSDR il TCI deve poter trasmettere)");
        }
        int r = _rateSeen.Task.Result;
        var buf = VoiceChain.Resample(samples, rate, r);
        var fin = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (_lk) { _buf = buf; _pos = 0; _silence = 0; _drain = r * 150 / 1000; _finished = fin; }
        try
        {
            var limit = Task.Delay(TimeSpan.FromSeconds(buf.Length / (double)r + 5), ct);
            var done = await Task.WhenAny(fin.Task, _closed.Task, limit).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();
            if (done == _closed.Task) throw new IOException("TCI: collegamento interrotto");
            if (done == limit) throw new IOException("TCI: la radio ha smesso di chiedere l'audio");
        }
        finally { lock (_lk) { _buf = null; _pos = 0; _finished = null; } }
    }

    async Task ReadLoop()
    {
        var buf = new byte[1 << 16];
        var msg = new MemoryStream();
        try
        {
            while (_ws.State == WebSocketState.Open && !_cts.IsCancellationRequested)
            {
                var res = await _ws.ReceiveAsync(buf, _cts.Token).ConfigureAwait(false);
                if (res.MessageType == WebSocketMessageType.Close) break;
                msg.Write(buf, 0, res.Count);
                if (!res.EndOfMessage) continue;
                var data = msg.ToArray(); msg.SetLength(0);
                if (res.MessageType == WebSocketMessageType.Text)
                {
                    foreach (var c in Encoding.ASCII.GetString(data).Split(';'))
                        if (c.Trim().Equals("ready", StringComparison.OrdinalIgnoreCase)) _ready.TrySetResult();
                }
                else if (data.Length >= HeaderLen && BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(24)) == TypeTxChrono)
                    await AnswerChrono(data.AsMemory(0, HeaderLen)).ConfigureAwait(false);
            }
        }
        catch { }
        finally { _closed.TrySetResult(); }
    }

    /// <summary>Risponde a una richiesta di campioni con il frame audio TX della stessa lunghezza.</summary>
    async Task AnswerChrono(ReadOnlyMemory<byte> hm)
    {
        var o = BuildAudio(hm.Span);
        if (o == null) return;
        await _wmu.WaitAsync().ConfigureAwait(false);
        try { await _ws.SendAsync(o, WebSocketMessageType.Binary, true, _cts.Token).ConfigureAwait(false); }
        catch { }
        finally { _wmu.Release(); }
    }

    byte[]? BuildAudio(ReadOnlySpan<byte> h)
    {
        int rate = (int)BinaryPrimitives.ReadUInt32LittleEndian(h[4..]);
        uint format = BinaryPrimitives.ReadUInt32LittleEndian(h[8..]);
        int n = (int)BinaryPrimitives.ReadUInt32LittleEndian(h[20..]);
        int ch = (int)BinaryPrimitives.ReadUInt32LittleEndian(h[28..]);
        if (ch is < 1 or > 2) ch = 2;   // predefinito TCI: stereo
        if (n <= 0 || n > 1 << 20) return null;
        int bps = format switch { 0 => 2, 1 => 3, _ => 4 };
        var o = new byte[HeaderLen + n * bps];
        h.CopyTo(o);
        BinaryPrimitives.WriteUInt32LittleEndian(o.AsSpan(24), TypeTxAudio);
        lock (_lk)
        {
            if (rate > 0) _rateSeen.TrySetResult(rate);
            if (_rate == 0) _rate = rate;
            for (int f = 0; f < n / ch; f++)
            {
                float v = 0;
                if (_buf != null && _pos < _buf.Length) v = _buf[_pos++];
                else if (_finished != null) _silence++;
                for (int k = 0; k < ch; k++) Put(o.AsSpan(HeaderLen + (f * ch + k) * bps), v, format);
            }
            if (_finished != null && _buf != null && _pos >= _buf.Length && _silence >= _drain) { _finished.TrySetResult(); _finished = null; }
        }
        return o;
    }

    static void Put(Span<byte> b, float v, uint format)
    {
        v = Math.Clamp(v, -1f, 1f);
        switch (format)
        {
            case 0: BinaryPrimitives.WriteInt16LittleEndian(b, (short)Math.Round(v * 32767.0)); break;
            case 1: int x = (int)Math.Round(v * 8388607.0); b[0] = (byte)x; b[1] = (byte)(x >> 8); b[2] = (byte)(x >> 16); break;
            case 2: BinaryPrimitives.WriteInt32LittleEndian(b, (int)Math.Round(v * 2147483647.0)); break;
            default: BinaryPrimitives.WriteSingleLittleEndian(b, v); break;
        }
    }

    public void Dispose()
    {
        bool ptt; lock (_lk) ptt = _ptt;
        try
        {
            if (_ws.State == WebSocketState.Open)
            {
                if (ptt) PttAsync(false).Wait(1000);
                SendAsync("audio_stop:0;").Wait(1000);
                _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).Wait(1000);
            }
        }
        catch { }
        _cts.Cancel();
        _ws.Dispose();
    }
}
