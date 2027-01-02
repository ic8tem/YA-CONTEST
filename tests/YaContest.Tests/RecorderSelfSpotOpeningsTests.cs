using YaContest.Core.Audio;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class RecorderSelfSpotOpeningsTests
{
    static readonly DateTime T = new(2027, 1, 9, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(12000)] [InlineData(48000)] [InlineData(44100)] [InlineData(8000)]
    public void Clip_StartsBeforeAndEndsAfter(int rate)
    {
        var got = new List<(string P, short[] D)>();
        var r = new QsoRecorder(3, 2, (p, d) => got.Add((p, d)));
        // tono di 1000 Hz dal secondo 0 al 5, poi silenzio
        void Feed(double from, double to) { int n = (int)((to - from) * rate); var x = new float[n]; for (int i = 0; i < n; i++) { double t = from + (double)i / rate; x[i] = t < 5 ? 0.5f * (float)Math.Sin(2 * Math.PI * 1000 * t) : 0; } for (int i = 0; i < n; i += 700) r.Push(x.AsSpan(i, Math.Min(700, n - i)), rate); }
        Feed(0, 5); r.Mark("a.wav"); Feed(5, 6.9); Assert.Empty(got); Feed(6.9, 7.5);
        var d = Assert.Single(got).D;
        Assert.Equal(5 * QsoRecorder.Rate, d.Length);
        Assert.InRange(d.Take(3 * 8000 - 200).Skip(200).Max(v => (int)v), 15500, 17300);
        Assert.InRange(d.Skip(3 * 8000 + 400).Max(v => Math.Abs((int)v)), 0, 200);
        int zc = 0; for (int i = 1; i < 16000; i++) if (d[i - 1] < 0 && d[i] >= 0) zc++;
        Assert.InRange(zc, 1995, 2005);
    }

    [Fact]
    public void Heard_LastSecondsReceived_WithoutMyTransmissions()
    {
        Assert.Empty(new QsoRecorder(1, 0, (_, _) => { }).Heard());
        var got = new List<short[]>();
        var r = new QsoRecorder(4, 0, (_, d) => got.Add(d), 30);
        Assert.Empty(r.Heard());
        void Feed(double s, float v, bool rx) { var x = new float[1600]; Array.Fill(x, v); for (int i = 0; i < s * 5; i++) r.Push(x, 8000, rx); }   // a pezzi di 0,2 s, come dalla scheda
        Feed(10, 0.25f, true);
        Assert.InRange(r.Heard().Length, 10 * 8000 - 50, 10 * 8000);
        Feed(25, 0.5f, true); Feed(4, 0.9f, false); Feed(2, 0.75f, true);
        var d = r.Heard();
        Assert.Equal(30 * 8000, d.Length);
        Assert.InRange(d.Count(v => v > 27000), 0, 40);                            // la trasmissione non c'è (resta la coda del filtro, pochi ms)
        Assert.InRange(d.Count(v => v is > 24000 and < 25200), 15500, 16100);       // gli ultimi 2 s, in fondo
        Assert.InRange((int)d[^1], 24000, 25200); Assert.InRange((int)d[0], 8000, 8400);
        r.Mark("q.wav"); r.Flush();
        Assert.Contains(Assert.Single(got), v => v > 28000);                       // nel file del QSO invece resta tutto
        var name = QsoAudioFiles.HeardName(T, "EA8/DL1ABC", "2", Mode.SSB);
        Assert.Equal("ascolto_20270109_120000_EA8-DL1ABC_2_SSB.wav", name);
        Assert.Equal("ascolto_20270109_120000_2_SSB.wav", QsoAudioFiles.HeardName(T, "", "2", Mode.SSB));
        var dir = Path.Combine(Path.GetTempPath(), "yahe" + Guid.NewGuid().ToString("N"));
        try
        {
            QsoAudioFiles.WriteWav(Path.Combine(dir, name), d, QsoRecorder.Rate);
            Assert.Equal(0, QsoAudioFiles.Trim(dir, 1));                            // salvato a mano: il tetto di spazio non lo tocca
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Fact]
    public void Flush_WritesWhatThereIs_AndFilesAreFoundAndTrimmed()
    {
        var dir = Path.Combine(Path.GetTempPath(), "yarec" + Guid.NewGuid().ToString("N")); var log = Path.Combine(dir, "x.yalog");
        try
        {
            var q = new Qso { TimeUtc = T, Call = "EA8/DL1ABC", Band = "20", Mode = Mode.CW };
            var r = new QsoRecorder(5, 5, (p, d) => QsoAudioFiles.WriteWav(p, d, QsoRecorder.Rate));
            r.Push(new float[16000], 8000); r.Mark(Path.Combine(QsoAudioFiles.Folder(log), QsoAudioFiles.NameOf(q))); r.Flush();
            var f = QsoAudioFiles.Find(log, q); Assert.NotNull(f);
            Assert.InRange(new FileInfo(f!).Length, 44 + 30000, 44 + 32000);
            q.Call = "DL1ABD"; Assert.Equal(f, QsoAudioFiles.Find(log, q));   // corretto dopo
            File.WriteAllText(Path.Combine(QsoAudioFiles.Folder(log), "mio.wav"), "x");
            Assert.Equal(1, QsoAudioFiles.Trim(QsoAudioFiles.Folder(log), 1000));
            Assert.Null(QsoAudioFiles.Find(log, q)); Assert.True(File.Exists(Path.Combine(QsoAudioFiles.Folder(log), "mio.wav")));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    static Spot S(string call, double f, string by = "DL1XYZ") => new(f, call, by, "", T, by.EndsWith('#'), null, null);

    [Fact]
    public void SelfSpots()
    {
        var x = new SelfSpots();
        for (int i = 0; i <= 60; i++) x.NoteRun(14025.0, T.AddSeconds(i));
        var now = T.AddSeconds(70);
        SelfSpotKind K(Spot s) => x.Check(s, "IC8TEM", Mode.CW, now).Kind;
        Assert.Equal(SelfSpotKind.Good, K(S("IC8TEM", 14025.1)));
        Assert.Equal(SelfSpotKind.WrongFreq, K(S("IC8TEM", 14052.0)));
        Assert.Equal(SelfSpotKind.WrongCall, K(S("IC8TEN", 14025.0, "DL9GTB-#")));
        Assert.Equal(SelfSpotKind.None, K(S("DK8NE", 14025.0)));
        Assert.Equal(SelfSpotKind.None, K(S("IC8TEN", 14031.0)));
        Assert.Equal(SelfSpotKind.Good, K(S("IC8TEM", 7010.0)));             // altra banda: non c'è con che confrontare
        Assert.Equal(SelfSpotKind.None, K(S("IC8TEM", 14025.0, "IC8TEM")));   // autospot
        for (int i = 80; i <= 140; i++) x.NoteRun(14040.0, T.AddSeconds(i));
        now = T.AddSeconds(150);
        Assert.Equal(SelfSpotKind.Good, K(S("IC8TEM", 14025.0)));             // frequenza di due minuti fa
    }

    [Theory]
    [InlineData("IK8ABC", "IK8ABC", 0)] [InlineData("IK8ABC", "IK8ACB", 1)] [InlineData("IK8ABC", "IK8AB", 1)] [InlineData("IK8ABC", "IZ8ABD", 2)]
    public void Distance(string a, string b, int d) => Assert.Equal(d, CallDistance.Of(a, b));

    [Fact]
    public void Openings()
    {
        var o = new BandOpenings();
        for (int i = 0; i < 5; i++) o.Add(28010 + i, "K" + i + "AA", "NA", "EU", "EU", T.AddMinutes(-i));
        o.Add(28010, "K0AA", "NA", "EU", "EU", T);                 // la stessa stazione conta una volta
        o.Add(28010, "JA1AA", "AS", "NA", "EU", T);                // sentita dall'America: non conta
        o.Add(21010, "JA1AA", "AS", "EU", "EU", T.AddMinutes(-40));
        Assert.Equal(5, o.Count("10", "NA", T)); Assert.Equal(OpeningState.Open, BandOpenings.StateOf(5));
        Assert.Equal(0, o.Count("10", "AS", T)); Assert.Equal(0, o.Count("15", "AS", T));
        var tr = o.Trend("15", "AS", T); Assert.Equal(12, tr.Length); Assert.Equal(1, tr[9]);
    }
}
