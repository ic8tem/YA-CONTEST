using YaContest.Core.Contest;
using Xunit;

namespace YaContest.Tests;

public class MacroCheckTests
{
    [Theory]
    [InlineData(1, "CQ TEST * * TEST", MacroProblem.None)]
    [InlineData(1, "CQ DE ik8abc", MacroProblem.None)]
    [InlineData(1, "CQ TEST", MacroProblem.CqNoCall)]
    [InlineData(1, " ", MacroProblem.CqEmpty)]
    [InlineData(2, "{EXCH}", MacroProblem.None)]
    [InlineData(2, "5NN # {LOC}", MacroProblem.None)]
    [InlineData(2, "5NN 15", MacroProblem.None)]
    [InlineData(2, "TU", MacroProblem.ExchangeMissing)]
    [InlineData(2, "", MacroProblem.ExchangeEmpty)]
    [InlineData(2, null, MacroProblem.ExchangeEmpty)]
    [InlineData(3, "TU * {LOG}", MacroProblem.None)]
    [InlineData(3, "TU {LOGG}", MacroProblem.UnknownCommand)]
    [InlineData(3, "TU {LOG", MacroProblem.UnknownCommand)]
    [InlineData(5, "", MacroProblem.None)]
    public void Messaggi_cw_e_rtty(int key, string? text, MacroProblem expected) =>
        Assert.Equal(expected, MacroCheck.Text(key, text, "IK8ABC", "5NN 001 JN70CN"));

    [Fact]
    public void Senza_scambio_nel_contest_F2_puo_essere_vuota() => Assert.Equal(MacroProblem.None, MacroCheck.Text(2, "", "IK8ABC", ""));

    [Fact]
    public void In_fonia_manca_solo_il_file_scelto()
    {
        Assert.Equal(MacroProblem.None, MacroCheck.Voice("", _ => false));
        Assert.Equal(MacroProblem.None, MacroCheck.Voice("cq.wav", _ => true));
        Assert.Equal(MacroProblem.FileMissing, MacroCheck.Voice("cq.wav", _ => false));
    }
}
