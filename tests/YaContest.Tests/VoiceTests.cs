using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using YaContest.Radio.Audio;
using Xunit;

namespace YaContest.Tests;

public class VoiceChainTests
{
    static float[] Sine(double hz, int rate, double sec, double amp = 0.5)
    {
        var o = new float[(int)(rate * sec)];
        for (int i = 0; i < o.Length; i++) o[i] = (float)(amp * Math.Sin(2 * Math.PI * hz * i / rate));
        return o;
    }
    static double Rms(float[] x, int from = 0) { double s = 0; for (int i = from; i < x.Length; i++) s += x[i] * x[i]; return Math.Sqrt(s / (x.Length - from)); }

    [Fact]
    public void Volume_logaritmico_come_WavPTT()
    {
        Assert.Equal(0, VoiceChain.GainOf(0));
        Assert.Equal(1000, VoiceChain.GainOf(100), 6);
        Assert.Equal(Math.Sqrt(1000), VoiceChain.GainOf(50), 6);
        Assert.Equal(1000, VoiceChain.GainOf(150), 6);
    }

    [Fact]
    public void Filtro_300_2700_taglia_fuori_banda()
    {
        int r = 8000;
        var inBand = VoiceChain.Process(Sine(1000, r, 1), r, 1, 1, 0);
        var low = VoiceChain.Process(Sine(80, r, 1), r, 1, 1, 0);
        var high = VoiceChain.Process(Sine(3800, r, 1), r, 1, 1, 0);
        Assert.InRange(Rms(inBand, 800) / 0.3536, 0.9, 1.2);
        Assert.True(Rms(low, 800) < 0.02, $"80 Hz: {Rms(low, 800)}");
        Assert.True(Rms(high, 800) < 0.06, $"3800 Hz: {Rms(high, 800)}");
    }

    [Fact]
    public void Picchi_limitati_e_compressore_alza_il_medio()
    {
        int r = 8000;
        var loud = VoiceChain.Process(Sine(1000, r, 0.5, 0.9), r, 100, 0, 0);
        Assert.All(loud, v => Assert.InRange(v, -1f, 1f));
        // segnale con una parte forte e una debole: il compressore riduce la differenza
        var x = Sine(1000, r, 1, 0.8); for (int i = x.Length / 2; i < x.Length; i++) x[i] *= 0.1f;
        var plain = VoiceChain.Process(x, r, 1, 0, 0);
        var comp = VoiceChain.Process(x, r, 1, 0, 9);
        double rp = Rms(plain[..(x.Length / 2)], 0) / Rms(plain[(x.Length / 2 + 2000)..], 0);
        double rc = Rms(comp[..(x.Length / 2)], 0) / Rms(comp[(x.Length / 2 + 2000)..], 0);
        Assert.True(rc < rp * 0.7, $"senza {rp:0.0}, con {rc:0.0}");
    }

    [Fact]
    public void Silenzio_iniziale_e_ricampionamento()
    {
        var x = new float[] { 1, 1, 1 };
        var y = VoiceChain.PrependSilence(x, 8000, 100);
        Assert.Equal(803, y.Length); Assert.Equal(0, y[799]); Assert.Equal(1, y[800]);
        Assert.Equal(48000, VoiceChain.Resample(Sine(500, 8000, 1), 8000, 48000).Length);
    }
}

public class TciTests
{
    [Fact]
    public async Task Ptt_e_audio_su_richiesta_tx_chrono()
    {
        int port; using (var l = new TcpListener(IPAddress.Loopback, 0)) { l.Start(); port = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); }
        using var http = new HttpListener();
        http.Prefixes.Add($"http://127.0.0.1:{port}/");
        http.Start();
        var texts = new List<string>(); int samplesBack = 0; float firstNonZero = 0;
        var server = Task.Run(async () =>
        {
            var ctx = await http.GetContextAsync();
            var ws = (await ctx.AcceptWebSocketAsync(null)).WebSocket;
            await ws.SendAsync(Encoding.ASCII.GetBytes("protocol:ExpertSDR3,1.8;ready;"), WebSocketMessageType.Text, true, default);
            var buf = new byte[1 << 16];
            bool ptt = false;
            while (ws.State == WebSocketState.Open)
            {
                var r = await ws.ReceiveAsync(buf, default);
                if (r.MessageType == WebSocketMessageType.Close) break;
                if (r.MessageType == WebSocketMessageType.Text)
                {
                    var t = Encoding.ASCII.GetString(buf, 0, r.Count); lock (texts) texts.Add(t);
                    if (t.StartsWith("trx:0,true")) { ptt = true; _ = Chrono(ws); }
                    if (t.StartsWith("trx:0,false")) ptt = false;
                }
                else if (ptt && r.Count >= 64 && BinaryPrimitives.ReadUInt32LittleEndian(buf.AsSpan(24)) == 2)
                {
                    int n = (int)BinaryPrimitives.ReadUInt32LittleEndian(buf.AsSpan(20)); samplesBack += n / 2;
                    for (int i = 0; i < n && firstNonZero == 0; i++) firstNonZero = BinaryPrimitives.ReadSingleLittleEndian(buf.AsSpan(64 + i * 4));
                }
            }
        });
        static async Task Chrono(WebSocket ws)
        {
            // la radio chiede 480 campioni stereo float a 48 kHz ogni 10 ms
            for (int k = 0; k < 60 && ws.State == WebSocketState.Open; k++)
            {
                var h = new byte[64];
                BinaryPrimitives.WriteUInt32LittleEndian(h.AsSpan(4), 48000);
                BinaryPrimitives.WriteUInt32LittleEndian(h.AsSpan(8), 3);
                BinaryPrimitives.WriteUInt32LittleEndian(h.AsSpan(20), 960);
                BinaryPrimitives.WriteUInt32LittleEndian(h.AsSpan(24), 3);
                BinaryPrimitives.WriteUInt32LittleEndian(h.AsSpan(28), 2);
                try { await ws.SendAsync(h, WebSocketMessageType.Binary, true, default); } catch { return; }
                await Task.Delay(10);
            }
        }

        using (var tci = await TciAudio.ConnectAsync($"127.0.0.1:{port}"))
        {
            await tci.PttAsync(true);
            var tone = new float[8000 / 5]; for (int i = 0; i < tone.Length; i++) tone[i] = 0.5f;   // 0,2 s a 8 kHz
            await tci.PlayAsync(tone, 8000, default);
            await tci.PttAsync(false);
        }
        await Task.WhenAny(server, Task.Delay(3000));
        http.Stop();
        lock (texts)
        {
            Assert.Contains(texts, t => t.Contains("audio_samplerate:48000;"));
            Assert.Contains(texts, t => t.Contains("audio_start:0;"));
            Assert.Contains(texts, t => t == "trx:0,true,tci;");
            Assert.Contains(texts, t => t == "trx:0,false;");
        }
        Assert.True(samplesBack >= 9600, $"campioni restituiti: {samplesBack}");   // 0,2 s a 48 kHz più la coda di silenzio
        Assert.Equal(0.5f, firstNonZero, 3);
    }

    [Fact]
    public async Task Senza_server_errore_chiaro()
    {
        int port; using (var l = new TcpListener(IPAddress.Loopback, 0)) { l.Start(); port = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); }
        var ex = await Assert.ThrowsAsync<IOException>(() => TciAudio.ConnectAsync($"127.0.0.1:{port}"));
        Assert.Contains("TCI", ex.Message);
    }
}
