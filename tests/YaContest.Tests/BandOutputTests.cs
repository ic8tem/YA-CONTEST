// YA-CONTEST — GPL-3.0-or-later
// BAND1/BAND2 e AUX del commutatore SO2R: mai con la radio in aria, neanche a pedale; subito all'avvio; e la radio dice se si sa che trasmette. Senza thread né attese.
using System.IO;
using Xunit;
using YaContest.Radio.Rig;
using YaContest.Radio.So2r;

namespace YaContest.Tests;

public class BandOutputTests
{
    sealed class Box
    {
        public bool Ready = true, Tx; public readonly List<string> Sent = new(); public readonly BandOutput Out;
        public Box() => Out = new(() => Ready, () => Tx, (r, k) => { Assert.False(Tx); Sent.Add($"{r}:{k:0}"); });
    }

    [Fact]
    public void Col_pedale_premuto_l_uscita_aspetta_la_ricezione()
    {
        var b = new Box(); b.Out.Follow(1, 14200); b.Out.Follow(2, 7100);
        b.Tx = true; b.Out.Follow(1, 21200); b.Out.Follow(2, 3700); b.Out.Follow(1, 28400); b.Out.Tick();
        Assert.Equal(new[] { "1:14200", "2:7100" }, b.Sent);
        b.Tx = false; b.Out.Tick(); b.Out.Tick();
        Assert.Equal(new[] { "1:14200", "2:7100", "1:28400", "2:3700" }, b.Sent);   // solo l'ultima, una volta
    }

    [Fact]
    public void Tornati_sulla_banda_di_prima_non_si_manda_niente()
    {
        var b = new Box(); b.Out.Follow(1, 14200); b.Out.Follow(1, 14250);
        b.Tx = true; b.Out.Follow(1, 21200); b.Out.Follow(1, 14010); b.Tx = false; b.Out.Tick();
        Assert.Equal(new[] { "1:14200" }, b.Sent);
    }

    [Fact]
    public void Commutatore_pronto_dopo_la_radio_la_banda_parte_senza_muovere_il_VFO()
    {
        var b = new Box { Ready = false };
        b.Out.Follow(1, 14200); b.Out.Follow(2, 7100); b.Out.Tick(); Assert.Empty(b.Sent);
        b.Ready = true; b.Tx = true; b.Out.Tick(); Assert.Empty(b.Sent);   // pronto, ma col pedale premuto
        b.Tx = false; b.Out.Tick();
        Assert.Equal(new[] { "1:14200", "2:7100" }, b.Sent);
    }

    [Fact]
    public void Il_PTT_del_programma_aspetta_la_banda_e_poi_la_ferma()
    {
        var b = new Box(); b.Out.Follow(1, 14200); Assert.True(b.Out.Hold(1)); b.Out.Release();
        b.Tx = true; b.Out.Follow(1, 7100); Assert.False(b.Out.Hold(1));
        b.Tx = false; Assert.True(b.Out.Hold(1)); Assert.Equal("1:7100", b.Sent[^1]);
        b.Out.Follow(1, 3700); b.Out.Lock(); b.Out.Tick(); Assert.Equal("1:7100", b.Sent[^1]);
        b.Out.Release(); Assert.Equal("1:3700", b.Sent[^1]); Assert.Equal(3, b.Sent.Count);
    }

    [Fact]
    public void Senza_niente_da_cambiare_il_PTT_non_si_ferma()
    {
        var b = new Box { Tx = true }; Assert.True(b.Out.Hold(1)); b.Out.Release();   // nessuna frequenza
        b.Ready = false; b.Out.Follow(1, 14200); Assert.True(b.Out.Hold(1)); b.Out.Release();   // commutatore spento
        b.Ready = true; Assert.False(b.Out.Hold(1));
        b.Out.Forget(1); Assert.True(b.Out.Hold(1)); Assert.Empty(b.Sent);
    }

    [Fact]
    public void Ridire_e_dimenticare()
    {
        var b = new Box(); b.Out.Follow(1, 14200); b.Out.Follow(2, 7100); b.Sent.Clear();
        b.Out.Forget(2); b.Tx = true; b.Out.Again(); Assert.Empty(b.Sent);
        b.Tx = false; b.Out.Tick(); Assert.Equal(new[] { "1:14200" }, b.Sent);
    }

    // ------------------------------------------------------------------ la radio: si sa se trasmette?
    sealed class TxRig : RigBase
    {
        public double KHz = 14200; public Func<bool?> Tx = () => false; public int Reads, Fresh, Stale;
        public TxRig() : base("finta") { ReadTx = true; TxReadReset(); }
        public override string Name => "finta";
        public void Poll() => DoPoll();
        public void Swap(double khz) => Publish(State with { FreqKHz = khz });
        protected override int TxStaleMs => Stale;
        protected override void TxFresh(bool on) { if (on) Fresh++; }
        protected override void DoConnect() { }
        protected override void DoDisconnect() { }
        protected override void DoPoll() { bool tx = PollTx(() => { Reads++; return Tx(); }, KHz); Publish(State with { FreqKHz = KHz, RadioTx = tx }); }
        protected override void DoSetFreq(double khz) { }
        protected override void DoSetMode(string m) { }
        protected override void DoSetFilter(string m, int hz) { }
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    [Fact]
    public void Banda_cambiata_a_pedale_premuto_la_radio_lo_dice_insieme_alla_frequenza()
    {
        using var r = new TxRig(); r.Poll();
        Assert.True(r.TxKnown); Assert.Equal(1, r.Fresh);
        // premuto e banda cambiata nel giro in cui di solito non si chiede
        bool? atNews = null; r.FrequencyChanged += x => atNews = x.RadioTx;
        r.Tx = () => true; r.KHz = 21200; r.Poll();
        Assert.True(atNews); Assert.True(r.TxKnown); Assert.Equal(2, r.Reads); Assert.Equal(2, r.Fresh);
        r.Poll(); Assert.Equal(2, r.Reads);   // sulla stessa banda si torna a un giro su due
    }

    [Fact]
    public void Banda_cambiata_dal_programma_si_aspetta_la_lettura_dopo()
    {
        using var r = new TxRig(); r.Poll();
        r.Swap(14250); Assert.True(r.TxKnown);
        r.Swap(7100); Assert.Null(r.TxKnown);
        r.KHz = 7100; r.Poll(); Assert.True(r.TxKnown);
        r.DoubtTx(); Assert.Null(r.TxKnown); r.Poll(); Assert.True(r.TxKnown);
    }

    [Fact]
    public void Risposta_forse_vecchia_non_basta()
    {
        using var r = new TxRig { Stale = 60_000 }; r.Poll(); r.Poll();
        Assert.Null(r.TxKnown); Assert.Equal(2, r.Reads);
    }

    [Fact]
    public void Radio_che_non_lo_dice()
    {
        using (var r = new TxRig { Tx = () => null }) { Assert.False(r.TxKnown); r.Poll(); Assert.False(r.TxKnown); }
        using (var r = new TxRig { ReadTx = false }) { r.Poll(); Assert.False(r.TxKnown); Assert.Equal(0, r.Reads); }
        using (var r = new TxRig { Tx = () => throw new IOException("muta") }) { r.Poll(); Assert.Null(r.TxKnown); r.Poll(); r.Poll(); Assert.False(r.TxKnown); Assert.Equal(3, r.Reads); }
        using var n = new NoRig(); Assert.False(((IRig)n).TxKnown);
    }
}
