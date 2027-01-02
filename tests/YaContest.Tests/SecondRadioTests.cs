// YA-CONTEST — GPL-3.0-or-later
// SO2R: la seconda radio non parte se si pesta i piedi con la prima.
using System.Text.Json;
using Xunit;
using YaContest.Core.So2r;

namespace YaContest.Tests;

public class SecondRadioTests
{
    static readonly RadioWiring Lines = new("hamlib", "COM3", "", "rts", "COM5", "dtr", "COM5", "fsk-dtr", "COM6");
    static readonly RadioWiring Cat = new("hamlib", "COM3", "", "cat", "", "cat", "");
    static SecondRadio Two(string port = "COM4") => new() { On = true, RigType = "hamlib", HamlibModel = 3073, RigPort = port };

    [Fact]
    public void Default_IsOff_AndOldSettingsStillOpen()
    {
        Assert.False(new SecondRadio().On);
        Assert.False(JsonSerializer.Deserialize<SecondRadio>("{}")!.On);
    }

    [Fact]
    public void CatOnly_TwoPorts_IsFine() => Assert.Empty(Two().Problems(Cat, box: false));

    [Theory]
    [InlineData("com3", "stessa porta CAT")]
    [InlineData(" ", "manca la porta CAT")]
    public void CatPort(string port, string why) => Assert.Contains(why, Assert.Single(Two(port).Problems(Cat, true)));

    [Fact]
    public void SharedLines_NeedTheBox()
    {
        var l = Two().Problems(Lines, box: false);
        Assert.Equal(3, l.Count); Assert.All(l, x => Assert.Contains("serve il commutatore SO2R", x));
        Assert.Contains("RTS di COM5", l[0]);
        Assert.Empty(Two().Problems(Lines, box: true));
        var own = Two(); own.PttPort = own.CwPort = "COM7"; own.FskPort = "COM8";
        Assert.Empty(own.Problems(Lines, false));
        own.PttMethod = "dtr"; own.PttPort = "COM5";                 // il DTR di COM5 è già il CW della prima: nemmeno col commutatore
        Assert.Contains("serve già per il CW", Assert.Single(own.Problems(Lines, true)));
    }

    [Fact]
    public void Same_TakesMethodAndPort()
    {
        var w = Two().Wiring(Lines);
        Assert.Equal(("rts", "COM5", "dtr", "COM5", "COM6"), (w.PttMethod, w.PttPort, w.CwKeyer, w.CwPort, w.FskPort));
        var own = Two(); own.PttMethod = "rts"; own.CwKeyer = "dtr";  // metodo suo senza porta: le linee del suo CAT
        w = own.Wiring(Lines);
        Assert.Equal(("COM4", "COM4"), (w.PttPort, w.CwPort));
        Assert.Equal("cat", Two().Wiring(Cat).PttMethod);
    }

    [Fact]
    public void WithoutCat_OrRemote_No()
    {
        Assert.Contains(new SecondRadio { On = true }.Problems(Cat, true), x => x.Contains("CAT della seconda"));
        Assert.Contains(Two().Problems(Cat with { RigType = "none" }, true), x => x.Contains("CAT della prima"));
        Assert.Contains(Two().Problems(Cat with { RigType = "ip-trx-ctrl" }, true), x => x.Contains("IP-TRX-CTRL"));
        var net = new SecondRadio { RigType = "rigctld", RigctldHost = "127.0.0.1:4532" };
        Assert.Contains("stesso rigctld", Assert.Single(net.Problems(new RadioWiring("rigctld", "", "127.0.0.1:4532", "cat", "", "none", ""), false)));
    }
}
