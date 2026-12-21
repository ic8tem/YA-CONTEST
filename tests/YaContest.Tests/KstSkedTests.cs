using Xunit;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class KstSkedTests
{
    const string Me = "IC8TEM";
    static readonly DateTime Msg = new(2026, 9, 5, 21, 10, 0, DateTimeKind.Utc);

    static SkedHint? P(string from, string to, string text, string band = "2") => SkedParser.Parse(from, to, text, Me, Msg, null, band);

    // proposte dirette a me (dall'altra stazione)
    [Theory]
    [InlineData("sked 144.360 at 2130", 144360, 21, 30, "")]
    [InlineData("pse sked 144.360 at 2130 cw", 144360, 21, 30, "CW")]
    [InlineData("QRV 432.200 in 5 min", 432200, 21, 15, "")]
    [InlineData("pse sked 2m 144300 now", 144300, 21, 10, "")]
    [InlineData("1296.200 20:45z", 1296200, 20, 45, "")]
    [InlineData("ok 144.370 cw 21.30", 144370, 21, 30, "CW")]
    [InlineData("sked 144,325 um 2140 ssb?", 144325, 21, 40, "SSB")]
    [InlineData("proviamo su 144.380 alle 21:45 in cw", 144380, 21, 45, "CW")]
    // francese, olandese/fiammingo, polacco
    [InlineData("essayons 144.360 à 2130 cw", 144360, 21, 30, "CW")]
    [InlineData("sked 432.210 dans 5 min", 432210, 21, 15, "")]
    [InlineData("qrv 144.300 maintenant", 144300, 21, 10, "")]
    [InlineData("probeer 144.350 om 2130 ssb", 144350, 21, 30, "SSB")]
    [InlineData("sked 144.390 over 10 min", 144390, 21, 20, "")]
    [InlineData("spróbujmy 144.320 o 2145 cw", 144320, 21, 45, "CW")]
    [InlineData("sked 432.230 za 5 minut", 432230, 21, 15, "")]
    [InlineData("qrv 144.310 teraz", 144310, 21, 10, "")]
    // croato/serbo, sloveno, rumeno, ungherese, spagnolo, portoghese
    [InlineData("probajmo 144.330 u 2130 cw", 144330, 21, 30, "CW")]
    [InlineData("sked 432.240 za 5 minuta", 432240, 21, 15, "")]
    [InlineData("poskusimo 144.340 ob 2140", 144340, 21, 40, "")]
    [InlineData("sked 144.350 čez 10 min", 144350, 21, 20, "")]
    [InlineData("încercăm 144.360 la 2130 ssb", 144360, 21, 30, "SSB")]
    [InlineData("sked 432.250 peste 5 minute", 432250, 21, 15, "")]
    [InlineData("próbáljuk 144.370 2130-kor cw", 144370, 21, 30, "CW")]
    [InlineData("sked 144.380 5 perc múlva", 144380, 21, 15, "")]
    [InlineData("probamos 144.390 a las 2145 cw", 144390, 21, 45, "CW")]
    [InlineData("sked 432.260 en 5 min", 432260, 21, 15, "")]
    [InlineData("tentamos 144.395 às 2130", 144395, 21, 30, "")]
    [InlineData("qrv 144.305 agora", 144305, 21, 10, "")]
    // ceco, slovacco, bulgaro, greco (alfabeto proprio e lettere latine)
    [InlineData("zkusíme 144.310 v 2130 cw", 144310, 21, 30, "CW")]
    [InlineData("sked 432.270 za 5 minut", 432270, 21, 15, "")]
    [InlineData("skúsime 144.315 o 2140", 144315, 21, 40, "")]
    [InlineData("qrv 144.325 hneď", 144325, 21, 10, "")]
    [InlineData("пробваме 144.335 в 2130 cw", 144335, 21, 30, "CW")]
    [InlineData("sked 432.280 след 5 минути", 432280, 21, 15, "")]
    [InlineData("qrv 144.345 sega", 144345, 21, 10, "")]
    [InlineData("δοκιμάζουμε 144.355 στις 2130 ssb", 144355, 21, 30, "SSB")]
    [InlineData("sked 432.290 σε 5 λεπτά", 432290, 21, 15, "")]
    [InlineData("qrv 144.365 tora", 144365, 21, 10, "")]
    [InlineData("try 144.390 fsk441 2150z", 144390, 21, 50, "FSK441")]
    [InlineData("pse qrv 144.360 msk", 144360, 21, 10, "MSK144")]
    [InlineData("sked .370 cw 2135z", 144370, 21, 35, "CW")]
    [InlineData("can you qrv 432.250 @2200 ssb", 432250, 22, 0, "SSB")]
    [InlineData("qrg 144.174 ft8 now", 144174, 21, 10, "FT8")]
    [InlineData("10368.100 in 10 min, beam 310", 10368100, 21, 20, "")]
    [InlineData("jetzt 144.305 usb", 144305, 21, 10, "SSB")]
    [InlineData("sked 70cm 432.370 21h50", 432370, 21, 50, "")]
    [InlineData("pse 144.290 Q65 at 2200 utc", 144290, 22, 0, "Q65")]
    public void Proposta_diretta(string text, double khz, int h, int mi, string mode)
    {
        var s = P("9A2AA", "IC8TEM", text);
        Assert.NotNull(s);
        Assert.Equal(SkedHintKind.Proposal, s!.Kind);
        Assert.Equal("9A2AA", s.Call);
        Assert.Equal(khz, s.FreqKHz);
        Assert.Equal(new DateTime(2026, 9, 5, h, mi, 0, DateTimeKind.Utc), new DateTime(s.TimeUtc!.Value.Year, s.TimeUtc.Value.Month, s.TimeUtc.Value.Day, s.TimeUtc.Value.Hour, s.TimeUtc.Value.Minute, 0, DateTimeKind.Utc));
        Assert.Equal(mode, s.Mode);
    }

    [Fact]
    public void Telnet_con_destinatario_nel_testo()
    {
        var s = SkedParser.Parse("DM5KM", "", "(IC8TEM) pse sked 144.360 at 2130", Me, Msg, null, "2");
        Assert.NotNull(s); Assert.Equal("DM5KM", s!.Call); Assert.Equal(144360, s.FreqKHz);
        // destinatario diverso: non è per me
        Assert.Null(SkedParser.Parse("DM5KM", "", "(S51A) pse sked 144.360 at 2130", Me, Msg, null, "2"));
    }

    [Fact]
    public void Pubblico_che_mi_nomina()
    {
        var s = P("OK1KIR", "", "IC8TEM pse sked 144.375 2145z cw JO70FD");
        Assert.NotNull(s);
        Assert.Equal("OK1KIR", s!.Call); Assert.Equal("JO70FD", s.Locator); Assert.Equal(144375, s.FreqKHz);
        Assert.Equal(new DateTime(2026, 9, 5, 21, 45, 0, DateTimeKind.Utc), s.TimeUtc);
    }

    [Fact]
    public void Mia_proposta_diretta_e_pubblica()
    {
        var d = SkedParser.Parse("IC8TEM", "I5XYZ", "sked 144.360 at 2130?", Me, Msg, null, "2");
        Assert.Equal("I5XYZ", d!.Call); Assert.Equal("", d.Locator);
        var d2 = SkedParser.Parse("IC8TEM", "0", "/cq I5XYZ sked 432.200 2140z", Me, Msg, null, "2");
        Assert.Equal("I5XYZ", d2!.Call); Assert.Equal(432200, d2.FreqKHz);
        var p = SkedParser.Parse("IC8TEM/P", "", "S51ZO pse sked 144.390 21:40 my loc JN70DS", Me, Msg, null, "2");
        Assert.Equal("S51ZO", p!.Call); Assert.Equal("", p.Locator);   // il locatore è il mio
        // mio messaggio pubblico senza nessun altro nominativo
        Assert.Null(SkedParser.Parse("IC8TEM", "", "cq 144.300 cw now", Me, Msg, null, "2"));
    }

    [Fact]
    public void Ok_conferma()
    {
        var a = P("9A2AA", "IC8TEM", "ok 144.370 cw 21.30");
        Assert.True(a!.Confirm);
        var b = P("9A2AA", "IC8TEM", "sked 144.370 cw 21.30?");
        Assert.False(b!.Confirm);
        var c = P("9A2AA", "IC8TEM", "ok cfm");
        Assert.Equal(SkedHintKind.Confirm, c!.Kind);
        var d = P("9A2AA", "IC8TEM", "rr ok 2135");
        Assert.Equal(SkedHintKind.Confirm, d!.Kind); Assert.Equal(21, d.TimeUtc!.Value.Hour); Assert.Equal(35, d.TimeUtc.Value.Minute);
        var e = P("DL1ABC", "IC8TEM", "ja, einverstanden");
        Assert.Equal(SkedHintKind.Confirm, e!.Kind);
        var f = P("I0ABC", "IC8TEM", "va bene, a dopo");
        Assert.Equal(SkedHintKind.Confirm, f!.Kind);
    }

    [Theory]
    [InlineData("tnx qso 73")]
    [InlineData("TNX FER QSO, 73 Klaus")]
    [InlineData("qso ok, tnx")]
    [InlineData("grazie del qso")]
    [InlineData("danke für das QSO")]
    [InlineData("merci pour le qso 73")]
    [InlineData("bedankt voor het qso")]
    [InlineData("dzięki za qso")]
    [InlineData("hvala na qso")]
    [InlineData("hvala za zvezo 73")]
    [InlineData("multumesc pentru qso")]
    [InlineData("köszönöm a qso-t")]
    [InlineData("gracias por el qso")]
    [InlineData("obrigado pelo qso")]
    [InlineData("díky za qso")]
    [InlineData("ďakujem za qso")]
    [InlineData("благодаря за qso")]
    [InlineData("ευχαριστώ για το qso")]
    public void Qso_fatto(string text) => Assert.Equal(SkedHintKind.Done, P("9A2AA", "IC8TEM", text)!.Kind);

    // negativi: niente sked
    [Theory]
    [InlineData("9A2AA", "", "QRV 144.300 cw")]                         // pubblico, non per me
    [InlineData("9A2AA", "S51A", "sked 144.360 at 2130")]               // diretto a un altro
    [InlineData("9A2AA", "IC8TEM", "sri nil 144.360")]
    [InlineData("9A2AA", "IC8TEM", "my loc JN75AA, 350 km")]
    [InlineData("9A2AA", "IC8TEM", "hi Costy, gl in the contest")]
    [InlineData("9A2AA", "IC8TEM", "no sked now, qrt 144.360")]
    [InlineData("9A2AA", "IC8TEM", "144.300 is busy")]                  // frequenza senza ora né parola da sked
    [InlineData("9A2AA", "IC8TEM", "beam 1296 deg?")]
    [InlineData("9A2AA", "IC8TEM", "sked 14.030 at 2130")]               // HF, fuori dalle bande
    [InlineData("9A2AA", "IC8TEM", "rpt 59 JN75AA")]
    [InlineData("9A2AA", "IC8TEM", "leider nicht qrv 432")]
    [InlineData("9A2AA", "IC8TEM", "désolé, pas qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "helaas niet qrv 432.200")]
    [InlineData("9A2AA", "IC8TEM", "niestety nie qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "nažalost nisam qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "lo siento, no qrv 432.200")]
    [InlineData("9A2AA", "IC8TEM", "sajnos nem qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "bohužel nejsem qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "съжалявам, не съм qrv 432.200")]
    [InlineData("9A2AA", "IC8TEM", "δυστυχώς δεν είμαι qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "21.12.2026 test")]
    [InlineData("9A2AA", "IC8TEM", "")]
    public void Niente_sked(string from, string to, string text) => Assert.True(SkedParser.Parse(from, to, text, Me, Msg, null, "2") is null or { Kind: not SkedHintKind.Proposal });

    [Fact]
    public void Ora_dopo_mezzanotte_e_nel_passato()
    {
        var late = new DateTime(2026, 9, 5, 23, 50, 0, DateTimeKind.Utc);
        Assert.Equal(new DateTime(2026, 9, 6, 0, 10, 0, DateTimeKind.Utc), SkedParser.TimeOf("at 0010", late, out _));
        Assert.Equal(new DateTime(2026, 9, 5, 23, 30, 0, DateTimeKind.Utc), SkedParser.TimeOf("23:30z", late, out _));
        Assert.Null(SkedParser.TimeOf("144.300 432.200 1296", late, out _));
        Assert.Null(SkedParser.TimeOf("loc JN70DS 2130 km", late, out _));   // 4 cifre da sole: non è un'ora
        SkedParser.TimeOf("qrv now", late, out var now); Assert.True(now);
    }

    [Fact]
    public void Elenco_proposta_conferma_avvisi_e_scadenza()
    {
        var b = new SkedBook();
        var p = P("9A2AA", "IC8TEM", "sked 144.360 at 2130")!;
        var s = b.Apply(p, Msg, "JN75AA")!;
        Assert.Equal(SkedStatus.Proposto, s.Status); Assert.Equal("2", s.Band); Assert.Equal("JN75AA", s.Locator);
        Assert.Same(s, b.Apply(P("9A2AA", "IC8TEM", "ok")!, Msg.AddMinutes(1)));
        Assert.Equal(SkedStatus.Confermato, s.Status);
        // stessa stazione e banda: si aggiorna, non si duplica
        b.Apply(P("9A2AA", "IC8TEM", "better 144.365 at 2135 cw")!, Msg.AddMinutes(2));
        Assert.Single(b.Items); Assert.Equal(144365, s.FreqKHz); Assert.Equal(SkedStatus.Proposto, s.Status); Assert.Equal("CW", s.Mode);
        // altra banda = altro sked
        b.Apply(P("9A2AA", "IC8TEM", "then 432.200 at 2145")!, Msg.AddMinutes(3));
        Assert.Equal(2, b.Items.Count);
        Assert.Equal(s, b.Next(Msg));

        var t = new DateTime(2026, 9, 5, 21, 34, 0, DateTimeKind.Utc);
        Assert.Empty(b.Tick(t.AddSeconds(-1), out _));
        var a1 = b.Tick(t, out _);
        Assert.Single(a1); Assert.Equal(SkedAlertStage.Before, a1[0].Stage);
        Assert.Empty(b.Tick(t.AddSeconds(30), out _));
        var a2 = b.Tick(t.AddSeconds(60), out _);
        Assert.Equal(SkedAlertStage.At, Assert.Single(a2).Stage);
        // QSO nel log: fatto
        Assert.Single(b.MarkWorked("9A2AA/P", "2", t.AddMinutes(3)));
        Assert.Equal(SkedStatus.Fatto, s.Status);
        // l'altro scade dopo 15 minuti
        b.Tick(new DateTime(2026, 9, 5, 22, 1, 0, DateTimeKind.Utc), out var ch);
        Assert.True(ch);
        Assert.Equal(SkedStatus.Scaduto, b.Items[1].Status);
        Assert.Null(b.Next(new DateTime(2026, 9, 5, 22, 1, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Sked_arrivato_tardi_non_ripete_gli_avvisi()
    {
        var b = new SkedBook();
        var s = b.Apply(P("9A2AA", "IC8TEM", "qrv 144.360 now")!, Msg)!;
        Assert.True(s.AlertedBefore); Assert.False(s.AlertedAt);
        var a = b.Tick(Msg.AddSeconds(1), out _);
        Assert.Equal(SkedAlertStage.At, Assert.Single(a).Stage);
        Assert.Empty(b.Tick(Msg.AddSeconds(5), out _));
    }

    [Fact]
    public void Qso_fatto_dalla_chat_e_salvataggio()
    {
        var b = new SkedBook();
        b.Apply(P("9A2AA", "IC8TEM", "sked 144.360 at 2115")!, Msg);
        b.Apply(P("9A2AA", "IC8TEM", "tnx qso 73")!, Msg.AddMinutes(6));
        Assert.Equal(SkedStatus.Fatto, b.Items[0].Status);
        var path = Path.Combine(Path.GetTempPath(), "yasked-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            b.Save(path);
            var c = SkedBook.Load(path);
            Assert.Equal("9A2AA", Assert.Single(c.Items).Call);
            Assert.Equal(SkedStatus.Fatto, c.Items[0].Status);
            Assert.Contains("\"Fatto\"", File.ReadAllText(path));
        }
        finally { File.Delete(path); }
        Assert.Empty(SkedBook.FromJson("non json").Items);
    }
}
