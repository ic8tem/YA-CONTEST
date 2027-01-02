// YA-CONTEST — GPL-3.0-or-later
// «Cerca nel log»: nominativo, banda, modo, ora, numero; veloce con 5000 QSO e senza toccare il log.
using System.Diagnostics;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class LogSearchTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static readonly string[] Bands = { "160", "80", "40", "20", "15", "10", "2", "70cm" };
    static Qso Q(string call, string band, Mode mode, int min, int nr) => new() { Call = call, Band = band, Mode = mode, TimeUtc = T0.AddMinutes(min), SentNr = nr, RcvdExch = new[] { "599", "14" } };
    static bool Is(string text, Qso q) => new LogSearch(text, Bands).Match(q);

    [Theory]
    [InlineData("dl1", true)]
    [InlineData("1ab", true)]
    [InlineData("f5", false)]
    [InlineData("20", true)]
    [InlineData("20m", true)]
    [InlineData("40", false)]
    [InlineData("cw", true)]
    [InlineData("ssb", false)]
    [InlineData("dl 20 cw 14:", true)]
    [InlineData("dl 20 cw 15:", false)]
    [InlineData("14:0", true)]
    [InlineData("14:1", false)]
    [InlineData("14:05", true)]
    [InlineData("1405", true)]
    [InlineData("1406", false)]
    [InlineData("#45", true)]
    [InlineData("nr45", true)]
    [InlineData("#4", false)]
    [InlineData("045", true)]
    [InlineData("   ", true)]
    public void Parole(string text, bool want) => Assert.Equal(want, Is(text, Q("DL1ABC", "20", Mode.CW, 14 * 60 + 5, 45)));

    [Fact]
    public void LaBandaEsatta_NonIlPezzo()
    {
        Assert.False(Is("2", Q("DL2ABC", "20", Mode.CW, 0, 1)));
        Assert.True(Is("70cm", Q("DL2ABC", "70cm", Mode.SSB, 0, 1)));
        Assert.True(Is("#20", Q("DL2ABC", "40", Mode.CW, 0, 20)));
    }

    /// <summary>Una zona uguale al numero cercato non è un progressivo.</summary>
    [Fact]
    public void NumeroRicevuto_SoloSeProgressivo()
    {
        var q = Q("DL1ABC", "20", Mode.CW, 0, 3);
        Assert.False(new LogSearch("#14", Bands).Match(q));
        Assert.True(new LogSearch("#14", Bands, x => x.RcvdExch[1]).Match(q));
    }

    [Fact]
    public void RigheDeiQtc()
    {
        var t = new Qtc { TimeUtc = T0.AddHours(5), Band = "20", Mode = Mode.CW, SenderCall = "W1AAA", ReceiverCall = "IC8TEM", QsoTime = "0001", QsoCall = "OK2XYZ", QsoNr = "123" };
        Assert.True(new LogSearch("w1aaa", Bands).Match(t)); Assert.True(new LogSearch("ok2", Bands).Match(t)); Assert.True(new LogSearch("#123", Bands).Match(t));
        Assert.False(new LogSearch("40", Bands).Match(t));
    }

    [Fact]
    public void CinquemilaQso()
    {
        var log = Enumerable.Range(0, 5000).Select(i => Q($"DL{i % 10}A{(char)('A' + i % 26)}{(char)('A' + i / 26 % 26)}", Bands[i % 6], i % 2 == 0 ? Mode.CW : Mode.SSB, i / 2, i + 1)).ToList();
        var w = Stopwatch.StartNew();
        foreach (var text in new[] { "d", "dl", "dl1", "dl1 cw", "dl1 cw 1", "#4999" }) { var s = new LogSearch(text, Bands, q => q.RcvdExch[1]); _ = log.Count(s.Match); }
        Assert.True(w.ElapsedMilliseconds < 1000, $"{w.ElapsedMilliseconds} ms");   // sei tasti battuti
        Assert.Equal(5000, log[^1].SentNr);
        Assert.Equal(4999, log.Single(new LogSearch("#4999", Bands).Match).SentNr);
    }
}
