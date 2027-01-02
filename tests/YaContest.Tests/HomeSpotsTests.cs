// YA-CONTEST — GPL-3.0-or-later
// Stazioni viste in casa: quante ne partono, quali prima, e quali restano fuori.
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class HomeSpotsTests
{
    static readonly DateTime T = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
    static HomeSpot S(string call, double khz = 14025, bool heard = true, string mode = "CW") => new() { Call = call, FreqKHz = khz, Heard = heard, Mode = mode, Comment = heard ? "25 WPM 18 dB CQ" : "" };

    /// <summary>Skimmer di un contest grosso: 600 stazioni al minuto per dieci minuti.</summary>
    [Fact]
    public void ABusySkimmer_StaysWithinTheLimit_AndMarksPassFirst()
    {
        var box = new HomeSpotBox(); int n = 0, sent = 0; var perMinute = new List<int>();
        for (int sec = 0; sec < 600; sec++)
        {
            var now = T.AddSeconds(sec);
            for (int i = 0; i < 10; i++) box.Offer(S($"K{n++}AA", 14000 + n % 300), now);
            if (sec == 300) box.Offer(S("TM5X", 14030, heard: false), now);
            var go = box.Take(now);
            Assert.True(go.Count <= HomeSpotBox.PerMessage); Assert.True(box.Waiting <= HomeSpotBox.MaxWaiting);
            if (sec is >= 300 and <= 301 && go.Count > 0) Assert.Equal("TM5X", go[0].Call);
            sent += go.Count;
            if (sec % 60 == 59) { perMinute.Add(sent); sent = 0; }
        }
        Assert.All(perMinute, m => Assert.InRange(m, HomeSpotBox.PerMinute / 2, HomeSpotBox.PerMinute + HomeSpotBox.PerMessage + 1));
    }

    [Fact]
    public void TheSameStation_IsNotRepeated()
    {
        var box = new HomeSpotBox();
        Assert.True(box.Offer(S("TM5X"), T)); Assert.Single(box.Take(T));
        Assert.False(box.Offer(S("TM5X", 14025.1), T.AddSeconds(60)));
        Assert.False(box.Offer(S("TM5X", 14030), T.AddSeconds(10)));     // spostata, ma troppo presto
        Assert.True(box.Offer(S("TM5X", 14030), T.AddSeconds(40)));      // spostata
        Assert.True(box.Offer(S("TM5X", 7025), T.AddSeconds(40)));       // un'altra banda
        Assert.True(box.Offer(S("TM5X", heard: false), T.AddSeconds(40)));   // segnata dall'operatore
        Assert.Equal(3, box.Take(T.AddSeconds(41)).Count);
        Assert.True(box.Offer(S("TM5X", 14030), T.AddSeconds(41) + HomeSpotBox.Again));
        Assert.True(HomeSpotBox.Again < SpotAge.Keep(SpotSource.Skimmer, 30, 5));   // ridetta prima che altrove scada
    }

    [Fact]
    public void AgeTravels_AndOldOnesAreDropped()
    {
        var box = new HomeSpotBox(); box.Offer(S("TM5X"), T);
        Assert.Equal(30, Assert.Single(box.Take(T.AddSeconds(30))).Age);
        box.Offer(S("TM6X"), T.AddSeconds(40));
        Assert.Empty(box.Take(T.AddSeconds(41) + HomeSpotBox.Again)); Assert.Equal(0, box.Waiting);   // nessuno a cui dirla: scade
    }

    [Fact]
    public void WrongOnes_AreRefused()
    {
        Assert.True(HomeSpot.IsValid(S("IK8ABC/P")));
        Assert.All(new[] { null, S(""), S("tm5x"), S("TM 5X"), S("12345"), S("TM5X", 15000), S("TM5X", double.NaN), S("TM5X", mode: "MODOLUNGO"),
            S("TM5X") with { Comment = "a\nb" }, S("TM5X") with { Comment = new string('x', 81) }, S("TM5X") with { Comment = null! }, S("TM5X") with { Age = -1 }, S("TM5X") with { By = null! } },
            s => Assert.False(HomeSpot.IsValid(s)));
    }

    [Fact]
    public void WhatThisPcAlreadySees_Stays()
    {
        bool Here(double khz, int minutesAgo, bool kept) => HomeSpots.AlreadyHere(new[] { new SpotHere("TM5X", khz, T.AddMinutes(-minutesAgo), kept) }, S("TM5X"), T);
        Assert.True(Here(14025.4, 1, true));
        Assert.False(Here(14028, 1, true)); Assert.False(Here(14025, 20, true)); Assert.False(Here(14025, 1, false));
    }

    [Fact]
    public void FilterSource_HasItsOwnKey()
    {
        Assert.Equal("net", SpotFilter.Key(SpotSource.Net));
        Assert.Equal(new[] { SpotSource.Net }, SpotFilter.ParseSources("net"));
        Assert.Equal(new[] { SpotSource.Kst }, SpotFilter.ParseSources("kst"));
        var f = new SpotFilter().WithSources(new[] { SpotSource.Net });
        Assert.False(f.Passes(new SpotFacts(SpotSource.Net, false, false, false, 1))); Assert.True(f.Passes(new SpotFacts(SpotSource.Cluster, false, false, false, 1)));
    }
}
