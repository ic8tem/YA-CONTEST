// YA-CONTEST — GPL-3.0-or-later
// I/Q dal TCI (server finto) e da una DLL ExtIO finta (native/extio/build.sh prova; saltata se non è compilata).
using System.Net;
using System.Net.WebSockets;
using System.Text;
using Xunit;
using YaContest.Sdr;

namespace YaContest.Sdr.Tests;

public class TciExtIoTests
{
    static byte[] Frame(uint rx, uint type, uint fmt, byte[] data, int reals, int rate = 96000)
    {
        var h = new byte[64 + data.Length];
        void W(int k, uint v) => BitConverter.GetBytes(v).CopyTo(h, k * 4);
        W(0, rx); W(1, (uint)rate); W(2, fmt); W(5, (uint)reals); W(6, type); W(7, 2);
        data.CopyTo(h, 64); return h;
    }

    [Fact]
    public void Formati_dei_campioni()
    {
        float[] i = Array.Empty<float>(), q = i;
        Assert.True(TciIq.Parse(Frame(0, 0, 0, new byte[] { 0, 0x40, 0, 0xC0 }, 2), 0, ref i, ref q, out var n, out var r));
        Assert.Equal((1, 96000, 0.5f, -0.5f), (n, r, i[0], q[0]));
        Assert.True(TciIq.Parse(Frame(0, 0, 1, new byte[] { 0, 0, 0x40, 0, 0, 0xC0 }, 2), 0, ref i, ref q, out n, out _));
        Assert.Equal((1, 0.5f, -0.5f), (n, i[0], q[0]));
        Assert.True(TciIq.Parse(Frame(0, 0, 2, new byte[] { 0, 0, 0, 0x40, 0, 0, 0, 0xC0 }, 2), 0, ref i, ref q, out n, out _));
        Assert.Equal((1, 0.5f, -0.5f), (n, i[0], q[0]));
        Assert.True(TciIq.Parse(Frame(0, 0, 3, BitConverter.GetBytes(0.25f).Concat(BitConverter.GetBytes(-1f)).ToArray(), 9999), 0, ref i, ref q, out n, out _));   // lunghezza falsa: conta quello che c'è
        Assert.Equal((1, 0.25f, -1f), (n, i[0], q[0]));
        Assert.False(TciIq.Parse(Frame(1, 0, 3, new byte[8], 2), 0, ref i, ref q, out _, out _));   // altro ricevitore
        Assert.False(TciIq.Parse(Frame(0, 1, 3, new byte[8], 2), 0, ref i, ref q, out _, out _));   // audio
        Assert.False(TciIq.Parse(new byte[10], 0, ref i, ref q, out _, out _));
    }

    [Fact]
    public async Task Flusso_dal_server_tci()
    {
        int port; using (var l = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0)) { l.Start(); port = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); }
        using var http = new HttpListener(); http.Prefixes.Add($"http://127.0.0.1:{port}/"); http.Start();
        var cmds = new List<string>();
        var srv = Task.Run(async () =>
        {
            var ws = (await (await http.GetContextAsync()).AcceptWebSocketAsync(null)).WebSocket;
            await ws.SendAsync(Encoding.ASCII.GetBytes("protocol:ExpertSDR3,2.1;dds:0,14050000;ready;"), WebSocketMessageType.Text, true, default);
            var b = new byte[4096];
            while (true)
            {
                var r = await ws.ReceiveAsync(new ArraySegment<byte>(b), default);
                if (r.MessageType == WebSocketMessageType.Close) return;
                var s = Encoding.ASCII.GetString(b, 0, r.Count);
                lock (cmds) cmds.Add(s);
                if (s == "iq_start:0;") await ws.SendAsync(Frame(0, 0, 3, new byte[2048 * 8], 4096, 192000), WebSocketMessageType.Binary, true, default);
                if (s.StartsWith("dds:0,7")) await ws.SendAsync(Encoding.ASCII.GetBytes("dds:0,7030001;"), WebSocketMessageType.Text, true, default);
            }
        });
        int got = 0;
        var t = new TciIq($"127.0.0.1:{port}", 0, 180000, 14025000);
        t.Samples += (_, _, n) => Interlocked.Add(ref got, n);
        async Task Until(Func<bool> f) { for (int k = 0; k < 200 && !f(); k++) await Task.Delay(25); Assert.True(f()); }
        await Until(() => Volatile.Read(ref got) == 2048);
        Assert.Equal(192000, t.SampleRate); Assert.Equal(14050000, t.CenterHz); Assert.True(t.Streaming);
        t.SetCenterHz(7030000);
        await Until(() => t.CenterHz == 7030001);
        lock (cmds) { Assert.Contains("iq_samplerate:192000;", cmds); }
        t.Dispose();
        await Until(() => { lock (cmds) return cmds.Contains("iq_stop:0;"); });
    }

    static string OutDir()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "YaContest.sln"))) d = d.Parent;
        return Path.Combine(d?.FullName ?? "", "native", "extio", "out");
    }

    [Theory]
    [InlineData(32)]
    [InlineData(64)]
    public async Task Dll_extio(int bits)
    {
        var dir = OutDir(); var dll = Path.Combine(dir, $"ExtIO_Prova{bits}.dll");
        if (!OperatingSystem.IsWindows() || !File.Exists(dll) || !File.Exists(Path.Combine(dir, $"yaextio{bits}.exe"))) return;
        Environment.SetEnvironmentVariable("YA_EXTIO_HOST", dir);
        Assert.Equal(bits == 64, ExtIoIq.Is64Bit(dll));
        var set = Path.GetTempFileName();
        try
        {
            for (int round = 1; round <= 2; round++)
            {
                using (var x = ExtIoIq.Open(dll, 14000000, 48000, false, set))
                {
                    Assert.Equal("Prova ExtIO", x.Name);
                    var i = new List<float>(); var q = new List<float>();
                    x.Samples += (a, b, n) => { lock (i) { i.AddRange(a.Take(n)); q.AddRange(b.Take(n)); } };
                    await Task.Delay(500);
                    Assert.Equal(96000, x.SampleRate); Assert.Equal(14000000, x.CenterHz);
                    double F() { lock (i) { double s = 0; int c = 0; for (int k = i.Count - 4000; k < i.Count; k++) { s += Math.Atan2(q[k] * i[k - 1] - i[k] * q[k - 1], i[k] * i[k - 1] + q[k] * q[k - 1]); c++; } return s / c * 96000 / 2 / Math.PI; } }
                    Assert.InRange(F(), 9950, 10050);
                    Assert.True(x.SetCenterHz(14005000)); await Task.Delay(400);
                    Assert.Equal(14005000, x.CenterHz); Assert.InRange(F(), 4950, 5050);
                }
                Assert.Equal($"0\t{(round == 1 ? 10 : 11)}", File.ReadAllText(set).Trim());   // le impostazioni tornano alla DLL la volta dopo
            }
        }
        finally { File.Delete(set); }
    }

    [Fact]
    public void Errori_chiari()
    {
        if (!OperatingSystem.IsWindows()) return;
        Assert.Contains("scegli la DLL", Assert.Throws<InvalidOperationException>(() => ExtIoIq.Open("", 0, 0, false, null)).Message);
        Assert.Contains("non trovata", Assert.Throws<InvalidOperationException>(() => ExtIoIq.Open(@"C:\nonce\ExtIO_x.dll", 0, 0, false, null)).Message);
        var dir = OutDir(); if (!File.Exists(Path.Combine(dir, "yaextio64.exe"))) return;
        Environment.SetEnvironmentVariable("YA_EXTIO_HOST", dir);
        Assert.Contains("funzioni ExtIO", Assert.Throws<InvalidOperationException>(() => ExtIoIq.Open(Path.Combine(Environment.SystemDirectory, "version.dll"), 0, 0, false, null)).Message);
    }
}
