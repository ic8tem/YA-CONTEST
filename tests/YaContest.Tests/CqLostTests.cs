// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Rtty;

namespace YaContest.Tests;

public class CqLostTests
{
    /// <summary>CQ automatico: si spegne se il messaggio non è partito e nessuno lo riprova, e solo allora.</summary>
    [Fact]
    public async Task Un_CQ_che_non_parte_e_nessuno_riprova_e_perso()
    {
        static Task<bool> Lost(TxAttempt? t, bool again = false) => TxAttempt.Lost(t, () => again, () => false, 20);
        Assert.True(await Lost(TxAttempt.Failed("nessun file WAV"))); Assert.True(await Lost(null)); Assert.True(await Lost(TxAttempt.ByHand()));
        Assert.False(await Lost(TxAttempt.Failed("negato"), again: true));
        var ok = new TxAttempt(); ok.OnAir(); Assert.False(await Lost(ok));
        // il PTT dà errore: la fine della trasmissione programma il CQ seguente un attimo dopo
        bool busy = true, timer = false; var t = TxAttempt.Lost(TxAttempt.Failed("PTT"), () => timer, () => busy, 150);
        await Task.Delay(100); Assert.False(t.IsCompleted); busy = false; await Task.Delay(100); timer = true;
        Assert.False(await t);
    }

    static readonly AudioDevice[] Outs = { new(0, "Altoparlanti", false), new(1, "USB Audio CODEC", true), new(2, "Cuffie", false) };

    [Theory]
    [InlineData("", -1, -1)]                    // tutto di serie: la predefinita è la radio, e non si può sapere
    [InlineData("USB Audio CODEC", -1, -1)]     // scelta per nome, ma è la predefinita
    [InlineData("", 1, -1)] [InlineData("Cuffie", 2, -1)]
    [InlineData("Cuffie", -1, 2)] [InlineData("Cuffie", 1, 2)] [InlineData("", 0, 1)]
    [InlineData("Cuffie staccate", 1, -1)]      // non si ripiega sulla predefinita
    [InlineData("Cuffie", 7, -1)]
    public void Il_riascolto_non_va_mai_alla_radio(string listen, int tx, int want)
    {
        var (i, why) = ListenOutput.Pick(Outs, listen, tx);
        Assert.Equal(want, i); Assert.Equal(want < 0, why.Length > 0);
    }

    [Fact]
    public void Senza_sapere_la_scheda_non_si_riascolta()
    {
        var no = new AudioDevice[] { new(0, "USB Audio CODEC", false), new(1, "USB Audio CODEC", false), new(2, "Cuffie", false) };
        Assert.Equal(-1, ListenOutput.Pick(no, "Cuffie", -1).Index); Assert.Equal(-1, ListenOutput.Pick(no, "", 2).Index);
        Assert.Equal(-1, ListenOutput.Pick(no, "USB Audio CODEC", 1).Index);   // due radio uguali: quale delle due?
        Assert.Equal(-1, ListenOutput.Pick(Array.Empty<AudioDevice>(), "Cuffie", 1).Index);
    }
}
