// YA-CONTEST — GPL-3.0-or-later
// Radio che rifiuta una frequenza, messaggi AFSK in coda e CAT che cade in gara.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Radio.Keying;
using YaContest.Radio.Rig;
using YaContest.Tests.Sim;
using Xunit;

namespace YaContest.Tests;

public class CatLostTests
{
    /// <summary>Radio finta: rifiuta le frequenze oltre i 30 MHz.</summary>
    sealed class HfRig : RigBase
    {
        public double Now = 14025;
        public HfRig() : base("prova") { }
        public override string Name => "prova";
        protected override void DoConnect() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() => Publish(State with { FreqKHz = Now, RawMode = "CW", Mode = Mode.CW });
        protected override void DoSetFreq(double khz) { if (khz > 30000) throw new InvalidOperationException("fuori dalle bande della radio"); Now = khz; }
        protected override void DoSetMode(string m) { }
        protected override void DoSetFilter(string m, int hz) { }
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    [Fact]
    public async Task Frequenza_rifiutata_la_radio_ripete_quella_vera()
    {
        using var r = new HfRig { PollIntervalMs = 20 };
        await r.ConnectAsync();
        var seen = new System.Collections.Concurrent.ConcurrentQueue<double>();
        r.FrequencyChanged += x => seen.Enqueue(x.FreqKHz);
        await r.SetFreqAsync(21010);
        Assert.Equal(new[] { 21010.0 }, seen);          // accettata: un avviso solo
        await Assert.ThrowsAsync<InvalidOperationException>(() => r.SetFreqAsync(50100));
        Assert.Equal(new[] { 21010.0, 21010.0 }, seen); // rifiutata: chi aveva già scritto 50100 torna a 21010
        Assert.Equal(21010, r.FreqKHz);
    }

    [Fact]
    public async Task Messaggi_AFSK_uno_alla_volta_e_Esc_svuota_la_coda()
    {
        // stesso giro di AppServices.SendRtty: chi trova libero trasmette e prende i seguenti prima di lasciare il turno
        var q = new TxQueue<string>(); var air = new List<string>(); int on = 0, most = 0;
        var go = new SemaphoreSlim(0);
        async Task Send(string text)
        {
            if (!q.Enter(text)) return;
            for (string? t = text; t != null; t = q.Leave())
                for (string? m = t; m != null; m = q.Next())
                {
                    most = Math.Max(most, Interlocked.Increment(ref on));
                    lock (air) air.Add(m);
                    await go.WaitAsync();
                    Interlocked.Decrement(ref on);
                }
        }
        var first = Send("F1"); _ = Send("F2"); _ = Send("F3");
        Assert.Equal(new[] { "F1" }, air);      // il secondo tasto non taglia il primo
        go.Release(3); await first;
        Assert.Equal(new[] { "F1", "F2", "F3" }, air);
        Assert.Equal(1, most);

        air.Clear();
        first = Send("F1"); _ = Send("F2");
        q.Clear();                              // Esc
        _ = Send("F4");                         // premuto subito dopo Esc: parte
        go.Release(2); await first;
        Assert.Equal(new[] { "F1", "F4" }, air);
        Assert.True(q.Enter("F5")); Assert.Null(q.Leave());   // coda libera
    }

    /// <summary>Radio finta che tiene il modo che le si dà.</summary>
    sealed class ModeRig : RigBase
    {
        public volatile string Raw = "PKTUSB"; public double Khz = 14200;
        public ModeRig() : base("prova") { }
        public override string Name => "prova";
        protected override void DoConnect() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() => Publish(State with { FreqKHz = Khz, RawMode = Raw, Mode = MapReadMode(Raw) });
        protected override void DoSetFreq(double khz) => Khz = khz;
        protected override void DoSetMode(string m) => Raw = m;
        protected override void DoSetFilter(string m, int hz) { }
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    /// <summary>Aspetta la lettura seguente della radio finta, senza occupare il processore.</summary>
    static async Task<bool> Rilegge(Func<bool> ok)
    {
        for (int i = 0; i < 1000 && !ok(); i++) await Task.Delay(20);
        return ok();
    }

    [Theory]
    [InlineData("contest", "SSB", true)]
    [InlineData("contest", "CW,SSB", true)]
    [InlineData("contest", "CW,SSB,RTTY", false)]
    [InlineData("contest", "CW,SSB,DIGI", false)]
    [InlineData("contest", "FT8,FT4", false)]
    [InlineData("contest", "CW", false)]
    [InlineData("contest", null, false)]
    [InlineData("rtty", "SSB", false)]
    [InlineData("ssb", "CW,SSB,RTTY", true)]
    public void DATA_della_radio_secondo_il_contest(string setting, string? modes, bool ssb) =>
        Assert.Equal(ssb, DataMode.IsSsb(setting, modes?.Split(',')));

    [Fact]
    public async Task DATA_come_fonia_la_radio_resta_in_DATA()
    {
        bool phone = true;
        using var r = new ModeRig { PollIntervalMs = 20, ModeOptions = new RigModeOptions { RttyAsAfsk = true, DataModeMeans = Mode.RTTY, DataIsSsb = () => phone } };
        await r.ConnectAsync();
        Assert.Equal(Mode.SSB, r.Mode);                                      // USB-D in un contest SSB: niente 599 né macro RTTY
        await r.SetModeAsync(Mode.CW); Assert.Equal("CW", r.Raw);            // TUNE
        await r.SetModeAsync(Mode.SSB); Assert.Equal("PKTUSB", r.Raw);       // e ritorno: DATA, non USB
        Assert.Equal(Mode.SSB, r.Mode);
        await r.SetFreqAsync(7150); await r.SetModeAsync(Mode.SSB); Assert.Equal("PKTLSB", r.Raw);

        r.Raw = "LSB";                                                      // DATA tolto dalla radio
        Assert.True(await Rilegge(() => r.RawMode == "LSB"));
        await r.SetModeAsync(Mode.CW); await r.SetModeAsync(Mode.SSB); Assert.Equal("LSB", r.Raw);

        phone = false; r.Raw = "PKTLSB";                                     // contest con l'RTTY: come prima
        Assert.True(await Rilegge(() => r.RawMode == "PKTLSB"));
        Assert.Equal(Mode.RTTY, r.Mode);
        await r.SetModeAsync(Mode.SSB); Assert.Equal("LSB", r.Raw);
        phone = true; r.Raw = "PKTLSB";                                      // aperto un contest SSB: la radio si rilegge
        Assert.True(await Rilegge(() => r.RawMode == "PKTLSB" && r.Mode == Mode.SSB));
    }

    static readonly DateTime T0 = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
    static DateTime At(double s) => T0.AddSeconds(s);

    [Fact]
    public void CAT_perso_chiede_la_banda_una_volta_sola_finche_non_torna()
    {
        var c = new CatWatch(T0);
        Assert.False(c.Update(true, At(2)));                       // primo collegamento: niente da riallineare
        Assert.False(c.Lost(At(100)) || c.Doubtful(At(100)) || c.Ask(At(100)));
        c.Confirm();                                               // banda cambiata col CAT presente: non vale come risposta
        Assert.False(c.Update(false, At(200)));
        Assert.True(c.Lost(At(200)));                              // rossa subito
        Assert.False(c.Ask(At(203)) || c.Doubtful(At(203)));       // interruzione di un attimo
        Assert.False(c.Update(false, At(230)));                    // ritenti andati male: l'inizio resta il primo
        Assert.True(c.Ask(At(231)) && c.Doubtful(At(231)));
        c.Confirm();
        Assert.False(c.Ask(At(232))); Assert.True(c.Doubtful(At(232)));   // non chiede più, ma i QSO restano da rivedere
        Assert.True(c.Update(true, At(300)));                      // tornato: lo schermo si riallinea
        Assert.False(c.Lost(At(300)) || c.Doubtful(At(310)));
        c.Update(false, At(400));
        Assert.True(c.Ask(At(410)));                               // caduto di nuovo: si chiede di nuovo
    }

    [Fact]
    public void Radio_spenta_all_avvio_si_aspetta_prima_di_dirla_persa()
    {
        var c = new CatWatch(T0);
        c.Update(false, At(3));
        Assert.False(c.Lost(At(15)) || c.Ask(At(15)));
        Assert.True(c.Lost(At(21)) && c.Ask(At(21)));
        Assert.False(c.Update(true, At(60)));
    }

    static ScoringEngine Cqww() => new(SimWorld.Instance.Defs.First(d => d.File == "CQWWCW").Def, new StationInfo { Call = "IC8TEM" }, SimWorld.Instance.Cty);

    [Fact]
    public void QSO_spostato_sulla_banda_giusta()
    {
        var e = Cqww();
        var q = new Qso { Id = 7, TimeUtc = T0, Band = "20", FreqKHz = 14025, Mode = Mode.CW, Call = "DL1ABC", SentNr = 3, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" }, NoCat = true };
        var n = CatWatch.Move(q, "15", 21025, Mode.CW, e);
        Assert.Equal(("15", 21025.0, "599 15", 7L, 3, true), (n.Band, n.FreqKHz, n.SentExch, n.Id, n.SentNr, n.NoCat));
        Assert.Equal("20", q.Band);
        n = CatWatch.Move(q, "15", 21250, Mode.SSB, e);
        Assert.Equal(("59", "59 15", "59", "59 14"), (n.SentRst, n.SentExch, n.RcvdRst, string.Join(" ", n.RcvdExch)));
        q.SentRst = "579"; q.SentExch = "579 15";                 // rapporto scritto a mano: resta
        Assert.Equal("579 15", CatWatch.Move(q, "20", 14200, Mode.SSB, e).SentExch);
    }

    [Fact]
    public void QSO_col_CAT_perso_fra_quelli_da_rivedere_anche_se_doppi()
    {
        var e = Cqww();
        Qso Q(int min, bool noCat) => new() { Id = min, TimeUtc = T0.AddMinutes(min), Band = "20", FreqKHz = 14025, Mode = Mode.CW, Call = "DL1ABC", RcvdExch = new[] { "599", "14" }, NoCat = noCat };
        var log = new List<Qso> { Q(1, false), Q(9, true) };
        e.Score(log, new List<Qtc>());
        var r = RiskyQsos.Find(e, log, _ => true);
        Assert.Equal(9, Assert.Single(r).Q.Id); Assert.Contains("CAT perso", r[0].ReasonText); Assert.True(r[0].Q.IsDupe);
        log = new List<Qso> { Q(1, true) };
        e.Score(log, new List<Qtc>());
        Assert.Contains("CAT perso", Assert.Single(RiskyQsos.Find(e, log, _ => true)).ReasonText);
        Assert.False(System.Text.Json.JsonSerializer.Deserialize<Qso>("{\"Call\":\"DL1ABC\"}")!.NoCat);   // log di prima
    }
}
