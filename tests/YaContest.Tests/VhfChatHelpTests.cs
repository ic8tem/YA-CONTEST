// YA-CONTEST — GPL-3.0-or-later
// Messaggi pronti della chat, sked vicini o andati a vuoto, spazi per il CQ secondo la forza, spot lontani, voci dei già collegati.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

public class VhfChatHelpTests
{
    static readonly DateTime T0 = new(2026, 9, 5, 14, 20, 0, DateTimeKind.Utc);
    static Sked S(string call, int min, double f = 144360, SkedStatus st = SkedStatus.Confermato) =>
        new() { Call = call, TimeUtc = T0.AddMinutes(min), FreqKHz = f, Band = Band.FromKHz(f)!.Name, Status = st, Mode = "SSB" };

    // ---------- K5

    [Fact]
    public void Pulsanti_di_serie_da_sei_a_otto_senza_dati_del_QSO()
    {
        var b = KstQuick.Parse(KstQuick.Default);
        Assert.InRange(b.Count, 6, 8);
        foreach (var (label, text) in b)
        {
            Assert.InRange(label.Length, 2, 14);
            var t = KstQuick.Fill(text, "9A2AA", 144250, "USB", T0, out _)!;
            Assert.False(KstExchange.HasQsoData(t), t); Assert.DoesNotContain("{", t); Assert.DoesNotContain("  ", t);
        }
    }

    [Fact]
    public void Segnaposto_della_chat()
    {
        Assert.Equal("9A2AA 144.250 SSB 1420 1430", KstQuick.Fill("{call} {FREQ} {Mode} {TIME} {TIME+10}", "9A2AA", 144250, "USB", T0, out _));
        Assert.Equal("pse sked 144.050 now?", KstQuick.Fill("pse sked {FREQ} now {MODE}?", "", 144050, "", T0, out _));
        Assert.Null(KstQuick.Fill("{CALL} qrv?", "", 144250, "CW", T0, out var m)); Assert.Contains("stazione", m);
        Assert.Null(KstQuick.Fill("now {FREQ}", "9A2AA", 0, "CW", T0, out m)); Assert.Contains("Frequenza", m);
        var p = KstQuick.Parse("Ciao | hello\r\n\r\ntnx 73\n|solo testo\nvuoto |");
        Assert.Equal(new[] { ("Ciao", "hello"), ("tnx 73", "tnx 73"), ("solo testo", "solo testo") }, p);
        Assert.Empty(KstQuick.Parse(""));
    }

    // ---------- K6

    [Fact]
    public void Due_sked_vicini_un_avviso_solo_finche_non_lo_chiudo()
    {
        var a = S("9A2AA", 30); var b = S("S51ZO", 33, 432210); var c = S("OK1AB", 38);   // c è a 5 minuti da b: va bene
        var book = new SkedBook { Items = { c, b, a } }; var al = new VhfAlerts();
        List<VhfLinkAlert> L() => al.List(book, false, _ => "", T0);
        var x = Assert.Single(L());
        Assert.Equal(VhfLinkAlert.Clash, x.Kind); Assert.Equal("S51ZO", x.Call);
        Assert.Equal("⚠ Sked a meno di 5 minuti: 9A2AA 14:50 · S51ZO 14:53 UTC", x.Line(T0));
        Assert.Empty(al.List(book, false, _ => ""));   // spento
        var (call, text) = VhfAlerts.Prepare(x.Id, book, T0)!.Value;
        Assert.Equal("S51ZO", call); Assert.Equal("pse can we move our sked at 1505 432.210 SSB ?", text);   // 1455 e 1500 sono vicini a OK1AB
        Assert.Equal(T0.AddMinutes(33), b.TimeUtc);   // niente si sposta da solo
        Assert.True(al.Close(x.Id, book)); Assert.Empty(L());
        b.TimeUtc = T0.AddMinutes(31); b.ResetAlerts(); Assert.Single(L());   // ora nuova: si riavvisa
    }

    [Fact]
    public void In_testa_lo_sked_di_adesso_poi_chi_ha_scritto_in_fondo_gli_sked_vicini()
    {
        // la prima riga è quella dei tasti rapidi: mai lo sked già andato a vuoto se ce n'è uno adesso
        var missed = S("9A2AA", -6); missed.Alerting = missed.Missed = true; var now = S("S51ZO", 0); now.Alerting = true;
        var al = new VhfAlerts(); al.OnMessage("IK2ABC", "ciao", T0, false, T0);
        var l = al.List(new SkedBook { Items = { missed, now, S("OK1AB", 3) } }, false, _ => "", T0);
        Assert.Equal(new[] { ("S51ZO", VhfLinkAlert.Sked), ("9A2AA", VhfLinkAlert.Sked), ("IK2ABC", VhfLinkAlert.Message) }, l.Take(3).Select(x => (x.Call, x.Kind)));
        Assert.Equal(VhfLinkAlert.Clash, Assert.Single(l.Skip(3)).Kind);
    }

    [Fact]
    public void Vicini_ma_non_in_conflitto()
    {
        var invite = S("DL1AA", 31, st: SkedStatus.Proposto); invite.FromMe = true;
        Assert.Empty(new SkedBook { Items = { S("9A2AA", 30), S("9A2AA/P", 32, 432210), invite } }.Clashes(T0));   // stessa stazione su due bande, mio invito
        Assert.Empty(new SkedBook { Items = { S("9A2AA", -10), S("S51ZO", -8) } }.Clashes(T0));
        // si sposta quello non ancora confermato, anche se è il primo
        var p = S("9A2AA", 30, st: SkedStatus.Proposto); Assert.Same(p, SkedBook.ToMove(p, S("S51ZO", 33)));
    }

    [Fact]
    public void Sked_andato_a_vuoto_torna_una_volta_con_Riprova()
    {
        var s = S("9A2AA", 0); var book = new SkedBook { Items = { s } }; var al = new VhfAlerts();
        Assert.Single(book.Tick(T0, out _, 3, missed: true)); book.Went(s.Id, T0);
        Assert.Empty(book.Tick(T0.AddMinutes(4), out _, 3, missed: true)); Assert.False(s.Alerting);
        Assert.Empty(book.Tick(T0.AddMinutes(5), out var ch, 3, missed: true)); Assert.True(ch);   // solo a video: nessun suono
        var x = Assert.Single(al.List(book, false, _ => "")); Assert.True(x.Retry); Assert.EndsWith("QSO non fatto", x.Line(T0.AddMinutes(5)));
        Assert.Equal(("9A2AA", "no copy, pse try again at 1430 144.360 SSB ?"), VhfAlerts.Prepare(s.Id, book, T0.AddMinutes(5))!.Value);
        al.Close(s.Id, book); book.Tick(T0.AddMinutes(7), out _, 3, missed: true); Assert.False(s.Alerting);
        book.Tick(T0.AddMinutes(16), out _, 3, missed: true); Assert.Equal(SkedStatus.Scaduto, s.Status);
    }

    [Fact]
    public void Sked_fatto_o_rimandato_non_e_andato_a_vuoto()
    {
        var done = S("9A2AA", 0); var wait = S("S51ZO", 0); var book = new SkedBook { Items = { done, wait } };
        book.Tick(T0, out _, 3, missed: true); book.MarkWorked("9A2AA", "2", T0.AddMinutes(2)); book.Wait(wait.Id, 10, T0);
        book.Tick(T0.AddMinutes(6), out _, 3, missed: true);
        Assert.False(done.Missed); Assert.False(wait.Missed); Assert.False(wait.Alerting);
        var off = S("OK1AB", 0); var b2 = new SkedBook { Items = { off } }; b2.Tick(T0.AddMinutes(6), out _, 3); Assert.False(off.Missed);
    }

    [Theory]
    [InlineData("pse can we move our sked at 1505 432.210 SSB ?", 432210)]
    [InlineData("no copy, pse try again at 1505 144.360 CW ?", 144360)]
    public void I_messaggi_preparati_si_leggono_come_proposte(string text, double f)
    {
        var h = SkedParser.Parse("IC8TEM", "S51ZO", text, "IC8TEM", T0);
        Assert.Equal(SkedHintKind.Proposal, h!.Kind); Assert.Equal(f, h.FreqKHz); Assert.Equal(T0.AddMinutes(45), h.TimeUtc);
        Assert.False(KstExchange.HasQsoData(text));
    }

    // ---------- B2

    [Fact]
    public void Distanza_secondo_la_forza()
    {
        Assert.Equal(3, CqSpace.Need(null, 3, 10)); Assert.Equal(3, CqSpace.Need(10, 3, 10)); Assert.Equal(10, CqSpace.Need(60, 3, 10));
        Assert.InRange(CqSpace.Need(32, 3, 10), 6, 7); Assert.Equal(4, CqSpace.Need(60, 4, 4));
        // vicino debole a 144,200 e fortissimo a 144,250
        var g = BandGaps.FreeForCq(new[] { (144200.0, CqSpace.Need(12, 3, 10)), (144250.0, CqSpace.Need(55, 3, 10)) }, "2", 144000, 148000, true);
        Assert.Equal(new[] { (144150.0, 144197.0), (144203.0, 144240.0), (144260.0, 144400.0), (144500.0, 146000.0) }, g);
    }

    [Fact]
    public void Spazi_senza_beacon_ne_fuori_banda()
    {
        foreach (var b in new[] { "6", "2", "70cm", "23cm" })
            foreach (var m in new[] { Mode.SSB, Mode.CW })
                foreach (var (lo, hi) in BandGaps.FreeForCq(Array.Empty<(double, double)>(), b, Band.FromName(b)!.LowKHz, Band.FromName(b)!.HighKHz, m != Mode.CW, m == Mode.FM))
                    for (double f = lo + 0.5; f < hi; f += 5) Assert.False(BeaconSpots.InSegment(f), $"{b} {m} {f}");
        Assert.Equal(new[] { (144500.0, 144794.0), (145194.0, 145594.0) }, BandGaps.FreeForCq(Array.Empty<(double, double)>(), "2", 144000, 148000, true, fm: true));
    }

    [Theory]
    [InlineData(144300, Mode.SSB, true)]
    [InlineData(144302.9, Mode.SSB, true)]
    [InlineData(144304, Mode.SSB, false)]
    [InlineData(144050.5, Mode.CW, true)]
    [InlineData(144052, Mode.CW, false)]
    [InlineData(432200, Mode.SSB, true)]
    [InlineData(14300, Mode.SSB, false)]
    public void Vicino_alla_frequenza_di_chiamata(double f, Mode m, bool near) => Assert.Equal(near, CqSpace.NearCalling(f, m) != null);

    // ---------- B3

    [Fact]
    public void Nascondi_oltre_N_km()
    {
        Assert.False(new SpotFilter().IsActive);
        var f = new SpotFilter { MaxKm = 800 }; Assert.True(f.IsActive);
        bool P(double? km, SpotSource s = SpotSource.Cluster) => f.Passes(new SpotFacts(s, false, false, false, null, false, km));
        Assert.True(P(799)); Assert.False(P(801)); Assert.True(P(null)); Assert.False(P(1500, SpotSource.Kst));
        Assert.True(P(1500, SpotSource.Skimmer)); Assert.True(P(1500, SpotSource.Log));   // sentita qui, o già nel log
    }

    [Theory]
    [InlineData("JN61ES<TR>IM67XX", "IM67XX")]
    [InlineData("jn61 <es> io91wm 59", "IO91WM")]
    [InlineData("tnx JN75AA", "JN75AA")]
    [InlineData("JN75AA JN61ES", "")]
    [InlineData("RR73 FT8", "")]
    [InlineData("", "")]
    public void Locatore_della_stazione_nel_commento(string comment, string loc) => Assert.Equal(loc, SpotDistance.DxLocator(comment));

    [Fact]
    public void Distanza_dello_spot()
    {
        Assert.InRange(SpotDistance.Km(144300, "JN70CN", "IO91WM", "")!.Value, 1500, 1800);
        Assert.InRange(SpotDistance.Km(144300, "JN70CN", null, "JN61ES")!.Value, 100, 300);
        Assert.Null(SpotDistance.Km(144300, "JN70CN", "", "tnx")); Assert.Null(SpotDistance.Km(14200, "JN70CN", "IO91WM", "")); Assert.Null(SpotDistance.Km(144300, "", "IO91WM", ""));
    }

    // ---------- B1

    [Fact]
    public void Voce_vicina_a_una_stazione_collegata()
    {
        WorkedPosition W(string c, double f, Mode m = Mode.SSB) => new(c, "2", m, f, T0, false);
        var seen = new[] { W("IK2ABC", 144210), W("9A2AA", 144210.4), W("DL1AA", 144220, Mode.CW) };
        Assert.Equal("IK2ABC", WorkedPositions.NearVoice(seen, 144209.5)); Assert.Equal("9A2AA", WorkedPositions.NearVoice(seen, 144210.5));
        Assert.Equal("", WorkedPositions.NearVoice(seen, 144211)); Assert.Equal("", WorkedPositions.NearVoice(seen, 144220));
    }
}
