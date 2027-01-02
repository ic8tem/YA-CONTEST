// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Update;
using Xunit;

namespace YaContest.Tests;

public class OldWindowsTests
{
    static DateTime D(int y, int m, int d) => new(y, m, d, 12, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("6.1.7601", true)]
    [InlineData("6.2.9200", true)]
    [InlineData("6.3.9600", true)]
    [InlineData("10.0.19045", false)]
    [InlineData("10.0.22631", false)]
    [InlineData(null, false)]
    public void Windows_7_8_e_8_1(string? v, bool old) => Assert.Equal(old, OldWindows.Is(v == null ? null : new Version(v)));

    [Fact]
    public void Dal_primo_luglio_una_volta_al_mese_mai_in_gara()
    {
        bool T(DateTime now, DateTime? last = null, bool on = true, bool contest = false, bool old = true) => OldWindows.Tell(old, on, last, now, contest);
        Assert.False(T(D(2027, 6, 30))); Assert.True(T(D(2027, 7, 1)));
        Assert.False(T(D(2027, 7, 10), contest: true)); Assert.False(T(D(2027, 7, 10), on: false)); Assert.False(T(D(2027, 7, 10), old: false));
        Assert.False(T(D(2027, 7, 31), D(2027, 7, 1))); Assert.True(T(D(2027, 8, 1), D(2027, 7, 1)));
        Assert.True(T(D(2027, 8, 1), D(2030, 1, 1)));   // orologio sbagliato la volta prima
        Assert.True(T(D(2028, 3, 1), D(2028, 1, 15)));
    }

    [Fact]
    public void Il_testo_cambia_a_fine_2027()
    {
        Assert.Contains("fino a dicembre 2027", OldWindows.Text(D(2027, 12, 31)));
        Assert.Contains("riceve solo le correzioni", OldWindows.Text(D(2028, 1, 1)));
    }
}
