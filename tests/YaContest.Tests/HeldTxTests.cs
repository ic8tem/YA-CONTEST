// YA-CONTEST — GPL-3.0-or-later
// Tastiera CW chiusa mentre si sta ancora aprendo (attesa del permesso, radio lenta): il PTT non deve restare chiuso.
using Xunit;
using YaContest.Radio.Keying;

namespace YaContest.Tests;

public class HeldTxTests
{
    sealed class Radio
    {
        public readonly TaskCompletionSource<bool> Gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public readonly TaskCompletionSource<bool> Ptt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int Permits; public bool Tx; public readonly HeldTx H = new();
        public Task<bool> Start() => H.StartAsync(
            async () => { var ok = await Gate.Task; if (ok) Permits++; return ok; }, async () => { await Ptt.Task; Tx = true; },
            () => { Tx = false; return Task.CompletedTask; }, () => Permits--);
    }

    [Fact]
    public async Task Apertura_normale()
    {
        var r = new Radio(); r.Gate.SetResult(true); r.Ptt.SetResult(true);
        Assert.True(await r.Start()); Assert.True(r.H.On); Assert.True(r.Tx); Assert.Equal(1, r.Permits);
        Assert.True(await r.Start()); Assert.Equal(1, r.Permits);            // già aperta
        r.H.Cancel(); Assert.True(r.H.On);                                   // Esc con la finestra aperta: la chiude lei
        Assert.True(r.H.Stop()); Assert.False(r.H.On); Assert.False(r.H.Stop());
    }

    [Theory, InlineData(false), InlineData(true)]
    public async Task Chiusa_mentre_aspetta_il_permesso(bool esc)
    {
        var r = new Radio(); r.Ptt.SetResult(true);
        var t = r.Start();
        if (esc) r.H.Cancel(); else Assert.False(r.H.Stop());
        r.Gate.SetResult(true);
        Assert.False(await t); Assert.False(r.H.On); Assert.False(r.Tx); Assert.Equal(0, r.Permits);
    }

    [Fact]
    public async Task Chiusa_mentre_il_PTT_si_chiude()
    {
        var r = new Radio(); r.Gate.SetResult(true);
        var t = r.Start(); Assert.True(await PlugPort.Wait(() => r.Permits == 1));
        Assert.False(r.H.Stop());
        r.Ptt.SetResult(true);
        Assert.False(await t); Assert.False(r.Tx); Assert.Equal(0, r.Permits);
        Assert.True(await r.Start()); Assert.True(r.Tx);                     // e poi si riapre
    }

    [Fact]
    public async Task Permesso_negato_o_PTT_rifiutato()
    {
        var r = new Radio(); r.Gate.SetResult(false); Assert.False(await r.Start()); Assert.False(r.H.On); Assert.Equal(0, r.Permits);
        r = new Radio(); r.Gate.SetResult(true); r.Ptt.SetException(new IOException("no"));
        await Assert.ThrowsAsync<IOException>(r.Start); Assert.False(r.H.On); Assert.Equal(0, r.Permits);
    }
}
