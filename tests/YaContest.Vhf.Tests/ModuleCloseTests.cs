// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Model;
using YaContest.Vhf;

namespace YaContest.Vhf.Tests;

public class ModuleCloseTests
{
    /// <summary>Il programma che si aggiorna chiede al modulo di chiudersi, con il messaggio di AppServices.CloseOwnVhfModule.</summary>
    [Fact]
    public void Il_principale_puo_chiedere_al_modulo_di_chiudersi()
    {
        using var link = new MainLink(1);
        int n = 0; link.Quit += () => n++;
        link.Handle(System.Text.Json.JsonSerializer.Serialize(new { t = "quit" }));
        Assert.Equal(1, n);
    }

    /// <summary>L'opzione comincia con «-»: un programma non la prende mai per un file da aprire.</summary>
    [Fact]
    public void L_opzione_del_modulo_non_sembra_un_file() => Assert.False(SetupGuide.OpenedWithFile(new[] { StationBands.ModuleAutoArg }));
}
