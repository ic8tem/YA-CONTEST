// dotnet-check — loads the native yartty through YaContest.Rtty and decodes.
//   dotnet run -- [file.wav [reference.txt]]
// SPDX-License-Identifier: GPL-3.0-or-later
using YaContest.Rtty;

Console.WriteLine($"{RttyEngine.Version} | ABI {RttyEngine.Abi} | C: {(RttyEngine.DeepAvailable ? "ok" : "NO")} ({RttyEngine.DeepInfo})");
int fail = 0;

// Baudot
var codes = RttyEngine.BaudotCodes("RY 599 ABC", TxUsos.On, out var chars);
Console.WriteLine("Baudot: " + string.Join(" ", codes.Select((c, i) => c.ToString("X2") + (chars[i] == '\0' ? "*" : ""))));
if (!codes.SequenceEqual(new byte[] { 0x1F, 0x0A, 0x15, 0x04, 0x1B, 0x10, 0x18, 0x18, 0x04, 0x03, 0x19, 0x0E })) { Console.WriteLine("  BAUDOT MISMATCH"); fail++; }

// TX → RX loopback
const string msg = "CQ TEST IK2ABC IK2ABC 599 001 TU\r\n";
float[] afsk = RttyEngine.TxAfsk(msg, 12000);
using (var rx = new RttyEngine(12000, 2125, 2295, 45.45, RttyDecoders.A | RttyDecoders.B))
{
    int got = 0;
    rx.CharReceived += _ => got++;
    rx.Process(afsk, afsk.Length);
    rx.Process(new float[24000], 24000);
    var st = rx.Status;
    string a = rx.ReadText(RttyDecoderId.A);
    Console.WriteLine($"loopback: {afsk.Length} samples, A \"{a.Trim()}\", SNR {st.SnrDb:F1} dB, acquired {st.Acquired}");
    if (!a.Contains("IK2ABC IK2ABC 599 001 TU")) { Console.WriteLine("  LOOPBACK MISMATCH"); fail++; }
    rx.Process(afsk, afsk.Length); rx.Process(new float[24000], 24000);
    got = rx.Poll();
    Console.WriteLine($"Poll(): {got} chars via CharReceived");
    if (got == 0) fail++;
}

// a WAV file through all three decoders
if (args.Length > 0)
{
    var (pcm, ch, rate) = ReadWav(args[0]);
    using var eng = new RttyEngine(rate, 2125, 2295, 45.45, RttyDecoders.All,
                                   RttyFlags.Afc | RttyFlags.UnshiftOnSpace | RttyFlags.DeepInline);
    var sw = System.Diagnostics.Stopwatch.StartNew();
    eng.ProcessPcm16(pcm, ch);
    eng.Flush();
    var all = eng.ReadChars();
    Console.WriteLine($"{Path.GetFileName(args[0])}: {pcm.Length / ch / (double)rate:F1} s decoded in {sw.Elapsed.TotalSeconds:F1} s");
    string? reference = args.Length > 1 ? File.ReadAllText(args[1]) : null;
    foreach (RttyDecoderId d in Enum.GetValues<RttyDecoderId>())
    {
        var cs = all.Where(c => c.Decoder == d).ToList();
        string text = new(cs.Select(c => c.Ch).ToArray());
        double conf = cs.Count > 0 ? cs.Average(c => c.Confidence) : 0;
        string cer = reference is null ? "" : $", CER {100 * Cer(reference, text):F1} %";
        Console.WriteLine($"[{d}] {cs.Count} chars, mean confidence {conf:F2}{cer}");
        Console.WriteLine("    " + text.Replace("\r", "").Replace("\n", " | ").Trim());
    }
    var spec = new float[1024];
    Console.WriteLine($"spectrum frame: {eng.TryGetSpectrum(spec)}, status: {eng.Status}");
}

// sound cards (none in a container is fine)
try
{
    Console.WriteLine($"audio backend: {RttyEngine.AudioBackend}");
    foreach (var d in RttyEngine.CaptureDevices()) Console.WriteLine($"  in  {d.Index}: {d.Name}{(d.IsDefault ? " (default)" : "")}");
    foreach (var d in RttyEngine.PlaybackDevices()) Console.WriteLine($"  out {d.Index}: {d.Name}{(d.IsDefault ? " (default)" : "")}");
}
catch (Exception e) { Console.WriteLine("audio: " + e.Message); }

Console.WriteLine(fail == 0 ? "OK" : $"FAILED ({fail})");
return fail;

static (short[] pcm, int ch, int rate) ReadWav(string path)
{
    using var br = new BinaryReader(File.OpenRead(path));
    if (new string(br.ReadChars(4)) != "RIFF") throw new InvalidDataException("not WAV");
    br.ReadBytes(8);
    int ch = 1, rate = 0, bits = 0;
    while (true)
    {
        string id = new(br.ReadChars(4));
        int len = br.ReadInt32();
        if (id == "fmt ")
        {
            var f = br.ReadBytes(len);
            ch = BitConverter.ToInt16(f, 2); rate = BitConverter.ToInt32(f, 4); bits = BitConverter.ToInt16(f, 14);
        }
        else if (id == "data")
        {
            if (bits != 16) throw new InvalidDataException("16-bit PCM only");
            var b = br.ReadBytes(len);
            var s = new short[b.Length / 2];
            Buffer.BlockCopy(b, 0, s, 0, s.Length * 2);
            return (s, ch, rate);
        }
        else br.ReadBytes(len + (len & 1));
    }
}

static string Norm(string s) => string.Join(' ', s.ToUpperInvariant().Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries));

static double Cer(string reference, string copy)
{
    string r = Norm(reference), c = Norm(copy);
    var prev = Enumerable.Range(0, c.Length + 1).ToArray();
    for (int i = 1; i <= r.Length; i++)
    {
        var cur = new int[c.Length + 1];
        cur[0] = i;
        for (int j = 1; j <= c.Length; j++)
            cur[j] = Math.Min(Math.Min(prev[j] + 1, cur[j - 1] + 1), prev[j - 1] + (r[i - 1] == c[j - 1] ? 0 : 1));
        prev = cur;
    }
    return (double)prev[c.Length] / Math.Max(1, r.Length);
}
