// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Net;

namespace YaContest.Vhf.Tests;

public class SkedPanelTests
{
    /// <summary>Un suono senza nessuna striscia che lo spieghi: con l'avviso spento si tace.</summary>
    [Theory]
    [InlineData(true, true, 1)]
    [InlineData(true, false, 0)]
    [InlineData(false, true, 0)]
    public void Il_suono_degli_sked_c_e_solo_con_l_avviso(bool alert, bool sound, int beeps)
    {
        var p = new SkedPanel(new VhfSettings { SkedAlert = alert, SkedSound = sound }, _ => "", (_, _) => { });
        int n = 0; p.Sound = () => n++;
        p.AddManual(new Sked { Call = "S51AA", Band = "2", FreqKHz = 144300, TimeUtc = DateTime.UtcNow.AddMinutes(2) });   // il primo avviso è 3 minuti prima
        p.Tick(); p.Tick();
        Assert.Equal(beeps, n); Assert.Equal(alert, p.Book.Items[0].Alerting);
    }
}
