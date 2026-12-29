// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Radio.Icom;

namespace YaContest.Tests;

public class IcomIfOutputTests
{
    [Fact]
    public void Comandi_solo_dove_il_numero_e_nel_manuale()
    {
        Assert.Equal("FE-FE-94-E0-1A-05-00-59-01-FD", BitConverter.ToString(IcomIfOutput.Select(IcomRadioProfiles.IC7300, true)!));
        Assert.Equal("FE-FE-94-E0-1A-05-00-59-00-FD", BitConverter.ToString(IcomIfOutput.Select(IcomRadioProfiles.IC7300, false)!));
        Assert.Equal("FE-FE-B6-E0-1A-05-00-69-01-FD", BitConverter.ToString(IcomIfOutput.Select(IcomRadioProfiles.IC7300MK2, true)!));
        Assert.Equal("FE-FE-A4-E0-1A-05-01-12-01-FD", BitConverter.ToString(IcomIfOutput.Select(IcomRadioProfiles.IC705, true)!));
        Assert.Equal("FE-FE-A2-E0-1A-05-01-05-01-FD", BitConverter.ToString(IcomIfOutput.Select(IcomRadioProfiles.IC9700, true)!));
        Assert.Equal("FE-FE-A2-E0-1A-05-01-05-00-FD", BitConverter.ToString(IcomIfOutput.Select(IcomRadioProfiles.IC9700, false)!));
        Assert.False(IcomIfOutput.Has(IcomRadioProfiles.IC7610));
    }
}
