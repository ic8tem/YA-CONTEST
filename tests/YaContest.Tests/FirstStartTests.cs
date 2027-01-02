// YA-CONTEST — GPL-3.0-or-later
// Primo avvio: la scelta del primo log arriva solo a chi non ne ha mai avuto uno.
using Xunit;
using YaContest.Core.Contest;

namespace YaContest.Tests;

public class FirstStartTests
{
    [Theory]
    [InlineData("", false, true)]                         // installazione nuova
    [InlineData(" ", false, true)]
    [InlineData("C:/log/CQWWCW_2026.yalog", true, false)]  // chi aggiorna ritrova il suo log
    [InlineData("C:/log/CQWWCW_2026.yalog", false, false)] // non si trova: lo chiede la finestra del log mancante
    [InlineData("", true, false)]                         // impostazioni perse ma i log ci sono
    public void Si_chiede_solo_a_chi_non_ha_mai_avuto_un_log(string last, bool any, bool ask) => Assert.Equal(ask, FirstStart.Ask(last, any));

    [Fact]
    public void Guarda_solo_i_log_nella_cartella()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-primo-" + Guid.NewGuid().ToString("N"));
        Assert.False(FirstStart.AnyLog(dir));   // la cartella non c'è ancora
        Directory.CreateDirectory(dir);
        try
        {
            File.WriteAllText(Path.Combine(dir, "note.txt"), ""); Assert.False(FirstStart.AnyLog(dir));
            File.WriteAllText(Path.Combine(dir, "STATION_log.yalog"), ""); Assert.True(FirstStart.AnyLog(dir));
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void Tre_scelte_nell_ordine_e_ognuna_spiegata()
    {
        Assert.Equal(new[] { StartChoice.Contest, StartChoice.Station, StartChoice.Practice }, FirstStart.Choices.Select(c => c.Choice));
        Assert.All(FirstStart.Choices, c => { Assert.NotEmpty(c.Button); Assert.NotEmpty(c.Text); });
    }
}
