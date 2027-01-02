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
    // altre lingue europee: nordiche, baltiche, slave orientali, macedone, serbo cirillico, albanese, turco, catalano,
    // galiziano, basco, lussemburghese, svizzero, belga, maltese, irlandese, gallese, georgiano, armeno
    [InlineData("prøv 144.310 kl 2130 cw", 144310, 21, 30, "CW")]
    [InlineData("sked 432.210 om 5 minutter", 432210, 21, 15, "")]
    [InlineData("144.310 straks", 144310, 21, 10, "")]
    [InlineData("vi provar 144.320 kl. 2140", 144320, 21, 40, "")]
    [InlineData("sked 432.220 om 10 minuter", 432220, 21, 20, "")]
    [InlineData("144.320 genast", 144320, 21, 10, "")]
    [InlineData("144.330 kl 2145 ssb", 144330, 21, 45, "SSB")]
    [InlineData("sked 432.230 om 5 minutt", 432230, 21, 15, "")]
    [InlineData("144.330 nå", 144330, 21, 10, "")]
    [InlineData("reynum 144.340 kl 2130", 144340, 21, 30, "")]
    [InlineData("sked 432.240 eftir 5 mínútur", 432240, 21, 15, "")]
    [InlineData("144.340 núna", 144340, 21, 10, "")]
    [InlineData("kokeillaan 144.350 klo 2130 cw", 144350, 21, 30, "CW")]
    [InlineData("sked 432.250 5 minuutin päästä", 432250, 21, 15, "")]
    [InlineData("sked 432.250 5 min kuluttua", 432250, 21, 15, "")]
    [InlineData("144.350 nyt", 144350, 21, 10, "")]
    [InlineData("proovime 144.360 kell 2135", 144360, 21, 35, "")]
    [InlineData("sked 432.260 5 minuti pärast", 432260, 21, 15, "")]
    [InlineData("144.360 kohe", 144360, 21, 10, "")]
    [InlineData("mēģinām 144.370 plkst. 2140", 144370, 21, 40, "")]
    [InlineData("sked 432.270 pēc 5 minūtēm", 432270, 21, 15, "")]
    [InlineData("sked 432.270 pec 5 min", 432270, 21, 15, "")]
    [InlineData("144.370 tagad", 144370, 21, 10, "")]
    [InlineData("bandom 144.380 apie 2130", 144380, 21, 30, "")]
    [InlineData("sked 432.280 po 5 minučių", 432280, 21, 15, "")]
    [InlineData("sked 432.280 uz 5 min", 432280, 21, 15, "")]
    [InlineData("144.380 dabar", 144380, 21, 10, "")]
    [InlineData("попробуем 144.390 в 2130 cw", 144390, 21, 30, "CW")]
    [InlineData("sked 432.290 через 5 минут", 432290, 21, 15, "")]
    [InlineData("sked 432.290 cherez 5 min", 432290, 21, 15, "")]
    [InlineData("144.390 сейчас", 144390, 21, 10, "")]
    [InlineData("144.390 seychas", 144390, 21, 10, "")]
    [InlineData("спробуємо 144.305 о 2145", 144305, 21, 45, "")]
    [InlineData("sked 432.205 через 5 хвилин", 432205, 21, 15, "")]
    [InlineData("144.305 зараз", 144305, 21, 10, "")]
    [InlineData("паспрабуем 144.315 у 2130", 144315, 21, 30, "")]
    [InlineData("sked 432.215 праз 5 хвілін", 432215, 21, 15, "")]
    [InlineData("sked 432.215 praz 5 min", 432215, 21, 15, "")]
    [InlineData("144.315 адразу", 144315, 21, 10, "")]
    [InlineData("пробаме 144.325 во 2130 ssb", 144325, 21, 30, "SSB")]
    [InlineData("sked 432.225 за 5 минути", 432225, 21, 15, "")]
    [InlineData("144.325 веднаш", 144325, 21, 10, "")]
    [InlineData("144.325 vednash", 144325, 21, 10, "")]
    [InlineData("пробајмо 144.335 у 2140", 144335, 21, 40, "")]
    [InlineData("sked 432.235 за 5 минута", 432235, 21, 15, "")]
    [InlineData("144.335 одмах", 144335, 21, 10, "")]
    [InlineData("144.335 odma", 144335, 21, 10, "")]
    [InlineData("provojmë 144.345 në 2130", 144345, 21, 30, "")]
    [InlineData("sked 432.245 pas 5 minuta", 432245, 21, 15, "")]
    [InlineData("144.345 tani", 144345, 21, 10, "")]
    [InlineData("deneyelim 144.355 saat 2130 cw", 144355, 21, 30, "CW")]
    [InlineData("sked 432.255 5 dakika sonra", 432255, 21, 15, "")]
    [InlineData("sked 432.255 5 dk sonra", 432255, 21, 15, "")]
    [InlineData("sked 144.355 2130'da", 144355, 21, 30, "")]
    [InlineData("144.355 şimdi", 144355, 21, 10, "")]
    [InlineData("144.355 simdi", 144355, 21, 10, "")]
    [InlineData("provem 144.365 a les 2130", 144365, 21, 30, "")]
    [InlineData("sked 432.265 en 5 minuts", 432265, 21, 15, "")]
    [InlineData("144.365 ara mateix", 144365, 21, 10, "")]
    [InlineData("probamos 144.375 ás 2140", 144375, 21, 40, "")]
    [InlineData("144.375 axiña", 144375, 21, 10, "")]
    [InlineData("sked 144.385 2130etan", 144385, 21, 30, "")]
    [InlineData("sked 144.385 21:30etan", 144385, 21, 30, "")]
    [InlineData("sked 432.285 5 minutu barru", 432285, 21, 15, "")]
    [InlineData("144.385 orain", 144385, 21, 10, "")]
    [InlineData("probéieren 144.395 um 2130", 144395, 21, 30, "")]
    [InlineData("sked 432.295 an 5 minutten", 432295, 21, 15, "")]
    [InlineData("144.395 elo", 144395, 21, 10, "")]
    [InlineData("probiered 144.300 um 2135", 144300, 21, 35, "")]
    [InlineData("144.300 jetz", 144300, 21, 10, "")]
    [InlineData("sked 432.300 endéans 5 min", 432300, 21, 15, "")]
    [InlineData("nippruvaw 144.312 at 2130", 144312, 21, 30, "")]
    [InlineData("sked 432.212 fi 5 minuti", 432212, 21, 15, "")]
    [InlineData("144.312 issa", 144312, 21, 10, "")]
    [InlineData("sked 432.214 i gceann 5 nóiméad", 432214, 21, 15, "")]
    [InlineData("144.314 anois", 144314, 21, 10, "")]
    [InlineData("sked 432.216 mewn 5 munud", 432216, 21, 15, "")]
    [InlineData("144.316 nawr", 144316, 21, 10, "")]
    [InlineData("sked 432.218 5 წუთში", 432218, 21, 15, "")]
    [InlineData("144.318 ახლა", 144318, 21, 10, "")]
    [InlineData("144.318 akhla", 144318, 21, 10, "")]
    [InlineData("sked 432.222 5 րոպե հետո", 432222, 21, 15, "")]
    [InlineData("144.322 հիմա", 144322, 21, 10, "")]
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
    [InlineData("tak for qso'en")]
    [InlineData("tack för qso:t")]
    [InlineData("takk for qso")]
    [InlineData("takk fyrir qso")]
    [InlineData("kiitos qso:sta")]
    [InlineData("kiitos yhteydestä")]
    [InlineData("aitäh qso eest")]
    [InlineData("tanan qso eest")]
    [InlineData("paldies par qso")]
    [InlineData("ačiū už qso")]
    [InlineData("aciu uz qso")]
    [InlineData("спасибо за qso")]
    [InlineData("spasibo za svyaz")]
    [InlineData("дякую за qso")]
    [InlineData("dyakuyu za qso")]
    [InlineData("дзякуй за qso")]
    [InlineData("dziakuj za qso")]
    [InlineData("фала за qso")]
    [InlineData("blagodaram za qso")]
    [InlineData("хвала на qso")]
    [InlineData("faleminderit për qso")]
    [InlineData("flm per qso")]
    [InlineData("qso için teşekkürler")]
    [InlineData("tesekkurler qso")]
    [InlineData("gràcies pel qso")]
    [InlineData("grazas polo qso")]
    [InlineData("eskerrik asko qsoagatik")]
    [InlineData("merci fir de qso")]
    [InlineData("merci für s qso")]
    [InlineData("danke fürs qso")]
    [InlineData("grazzi tal-qso")]
    [InlineData("go raibh maith agat as an qso")]
    [InlineData("diolch am y qso")]
    [InlineData("მადლობა qso-სთვის")]
    [InlineData("madloba qso")]
    [InlineData("շնորհակալություն qso")]
    [InlineData("shnorhakalutyun qso")]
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
    [InlineData("9A2AA", "IC8TEM", "desværre ikke qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "tyvärr inte qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "dessverre ikke qrv 432.200")]
    [InlineData("9A2AA", "IC8TEM", "því miður ekki qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "beklager, aflyst qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "valitettavasti en ole qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "kahjuks ei ole qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "diemžēl neesmu qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "atsiprašau, nesu qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "извините, не qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "izvini, ne qrv 432.200")]
    [InlineData("9A2AA", "IC8TEM", "на жаль, не qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "vybachte, skasovano qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "прабачце, не qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "жал ми е, не сум qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "нажалост нисам qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "më vjen keq, nuk jam qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "maalesef qrv değilim 144.300")]
    [InlineData("9A2AA", "IC8TEM", "uzgunum, iptal qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "ho sento, no estic qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "síntoo, non estou qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "barkatu, ez nago qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "leider net qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "skużani, mhux qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "tá brón orm, níl mé qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "sori, dim qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "სამწუხაროდ qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "ցավոք qrv 144.300")]
    [InlineData("9A2AA", "IC8TEM", "la selva di segnali su 144.300")]
    [InlineData("9A2AA", "IC8TEM", "iva inclusa, 144.300 libera")]
    [InlineData("9A2AA", "IC8TEM", "most stations on 144.300 ieri")]
    [InlineData("9A2AA", "IC8TEM", "sad, 144.300 busy")]
    [InlineData("9A2AA", "IC8TEM", "mire basse su 144.300")]
    [InlineData("9A2AA", "IC8TEM", "ho sentito da 144.300 a 144.320")]
    [InlineData("9A2AA", "IC8TEM", "per 5 minuti ho sentito 144.300")]
    [InlineData("9A2AA", "IC8TEM", "ne ho fatti tanti su 144.300")]
    [InlineData("9A2AA", "IC8TEM", "hello, I am on 144.300 tomorrow")]
    [InlineData("9A2AA", "IC8TEM", "prima era 144.300")]
    [InlineData("9A2AA", "IC8TEM", "21.12.2026 test")]
    [InlineData("9A2AA", "IC8TEM", "")]
    public void Niente_sked(string from, string to, string text) => Assert.True(SkedParser.Parse(from, to, text, Me, Msg, null, "2") is null or { Kind: not SkedHintKind.Proposal });


    // parole da sked senza ora: proposta "adesso"
    [Theory]
    [InlineData("prøver 144.300")] [InlineData("lyssnar 144.300")] [InlineData("kuuntelen 144.300")] [InlineData("kuulan 144.300")]
    [InlineData("klausos 144.300")] [InlineData("klausau 144.300")] [InlineData("слушаю 144.300")] [InlineData("slushayu 144.300")]
    [InlineData("слухаю 144.300")] [InlineData("клічу 144.300")] [InlineData("зовем 144.300")] [InlineData("degjoj 144.300")]
    [InlineData("dinliyorum 144.300")] [InlineData("escolto 144.300")] [InlineData("escoito 144.300")] [InlineData("entzuten 144.300")]
    [InlineData("probeieren 144.300")] [InlineData("nisma' 144.300")] [InlineData("ag éisteacht 144.300")] [InlineData("gwrando 144.300")]
    [InlineData("ვცადოთ 144.300")] [InlineData("փորձենք 144.300")] [InlineData("svp 144.300")]
    public void Parola_da_sked_senza_ora(string text)
    {
        var s = P("9A2AA", "IC8TEM", text);
        Assert.Equal(SkedHintKind.Proposal, s!.Kind); Assert.True(s.TimeIsNow); Assert.Equal(144300, s.FreqKHz);
    }

    [Theory]
    [InlineData("aftalt")] [InlineData("överens")] [InlineData("avtalt")] [InlineData("allt í lagi")] [InlineData("kyllä, sovittu")]
    [InlineData("jah, sobib")] [InlineData("labi, norunāts")] [InlineData("taip, sutarta")] [InlineData("хорошо")] [InlineData("dogovorilis")]
    [InlineData("так, домовились")] [InlineData("добра")] [InlineData("може, добро")] [InlineData("važi")] [InlineData("në rregull")]
    [InlineData("tamam")] [InlineData("evet")] [InlineData("perfecte")] [InlineData("de acordo")] [InlineData("bai, ados")]
    [InlineData("jo, passt")] [InlineData("miftiehem")] [InlineData("ceart go leor")] [InlineData("iawn")] [InlineData("კარგი")] [InlineData("այո")]
    public void Conferma_altre_lingue(string text) => Assert.Equal(SkedHintKind.Confirm, P("9A2AA", "IC8TEM", text)!.Kind);

    // chat normale in italiano e inglese, breve e senza frequenza: niente conferme
    [Theory]
    [InlineData("ciao, come va?")] [InlineData("la selva oscura")] [InlineData("iva inclusa")] [InlineData("mire basse stasera")]
    [InlineData("un po' di qsb")] [InlineData("ne parliamo dopo")] [InlineData("I am here")] [InlineData("sad conditions")]
    [InlineData("most stations qrt")] [InlineData("hello all")]
    public void Chat_normale_senza_conferma(string text) => Assert.True(P("9A2AA", "IC8TEM", text) is null or { Kind: not SkedHintKind.Confirm and not SkedHintKind.Proposal });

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

    // ------------------------------------------------ rinunce, avvisi che restano, inviti miei

    [Theory]   // un saluto o una scusa con un'ora buona non butta via la proposta
    [InlineData("ok 144.370 at 2130 73 Klaus", 21, 30, true)]
    [InlineData("sorry, was away. try 144.370 at 2140", 21, 40, false)]
    [InlineData("leider QRM, 144.370 um 2145", 21, 45, false)]
    public void Saluti_e_scuse_non_sono_rinunce(string text, int h, int mi, bool ok)
    {
        var s = P("9A2AA", "IC8TEM", text)!;
        Assert.Equal(SkedHintKind.Proposal, s.Kind); Assert.Equal(ok, s.Confirm);
        Assert.Equal((h, mi), (s.TimeUtc!.Value.Hour, s.TimeUtc.Value.Minute));
    }

    [Theory]
    [InlineData("tnx 144.370, 73")] [InlineData("sri nil 144.360")] [InlineData("nil at 2110 on 144.360")] [InlineData("sorry pse 144.300 now")]
    [InlineData("most stations on 144.300 qrt at 2200")]
    public void Ne_proposta_ne_rinuncia(string text) => Assert.Null(P("9A2AA", "IC8TEM", text));

    [Fact]
    public void Rinuncia_chiude_lo_sked_della_banda_giusta()
    {
        var b = new SkedBook();
        b.Apply(P("9A2AA", "IC8TEM", "sked 144.360 at 2130")!, Msg);
        b.Apply(P("9A2AA", "IC8TEM", "sked 432.200 at 2140")!, Msg);
        var c = b.Apply(P("9A2AA", "IC8TEM", "leider nicht qrv 432")!, Msg.AddMinutes(1))!;
        Assert.Equal("70cm", c.Band); Assert.Equal(SkedStatus.Scaduto, c.Status); Assert.Equal("annullato", c.StateText);
        Assert.True(b.Items.Single(x => x.Band == "2").Open);
        Assert.Null(b.Apply(P("S51ZO", "IC8TEM", "sorry, no sked")!, Msg));   // nessuno sked con lui
        b.Apply(SkedParser.Parse("IC8TEM", "9A2AA", "sorry no sked", Me, Msg, null, "2")!, Msg.AddMinutes(2));   // rinuncio io
        Assert.DoesNotContain(b.Items, x => x.Open);
    }

    static SkedBook With(string text, out Sked s) { var b = new SkedBook(); s = b.Apply(P("9A2AA", "IC8TEM", text)!, Msg)!; return b; }
    static DateTime T(int h, int mi, int sec = 0) => new(2026, 9, 5, h, mi, sec, DateTimeKind.Utc);

    [Fact]
    public void Avviso_resta_finche_non_si_risponde()
    {
        var b = With("sked 144.360 at 2130", out var s);
        Assert.Empty(b.Tick(T(21, 26, 59), out _, 3));
        Assert.Equal(SkedAlertStage.Before, Assert.Single(b.Tick(T(21, 27), out _, 3)).Stage);
        Assert.True(s.Alerting);
        Assert.Equal(SkedAlertStage.At, Assert.Single(b.Tick(T(21, 30), out _, 3)).Stage);
        b.Tick(T(22, 30), out _, 3);
        Assert.True(s.Open && s.Alerting);   // un'ora dopo è ancora lì
        new VhfAlerts().Close(s.Id, b);
        b.Tick(T(22, 30, 1), out _, 3);
        Assert.Equal(SkedStatus.Scaduto, s.Status);
    }

    [Fact]
    public void Chiuso_il_primo_avviso_quello_all_ora_arriva_lo_stesso()
    {
        var b = With("sked 144.360 at 2130", out var s);
        b.Tick(T(21, 27), out _, 3); new VhfAlerts().Close(s.Id, b);
        Assert.Empty(b.Tick(T(21, 29, 59), out _, 3));
        Assert.Single(b.Tick(T(21, 30), out _, 3)); Assert.True(s.Alerting);
    }

    [Fact]
    public void Aspetta_tace_anche_all_ora_e_poi_riavvisa()
    {
        var b = With("sked 144.360 at 2130", out var s);
        b.Tick(T(21, 28), out _, 3);
        Assert.True(b.Wait(s.Id, 5, T(21, 28)));
        Assert.False(s.Alerting);
        Assert.Empty(b.Tick(T(21, 30), out _, 3)); Assert.Empty(b.Tick(T(21, 32, 59), out _, 3));
        Assert.Equal(SkedAlertStage.At, Assert.Single(b.Tick(T(21, 33), out _, 3)).Stage);
        Assert.Empty(b.Tick(T(21, 33, 1), out _, 3)); Assert.True(s.Alerting);
        // rimandato ancora, oltre la scadenza normale di 15 minuti
        for (int i = 0; i < 4; i++) { b.Wait(s.Id, 10, T(21, 33).AddMinutes(10 * i)); b.Tick(T(21, 33).AddMinutes(10 * i + 9), out _, 3); Assert.True(s.Open); b.Tick(T(21, 43).AddMinutes(10 * i), out _, 3); Assert.True(s.Alerting); }
        Assert.False(b.Wait("nessuno", 5, T(22, 0)));
    }

    [Fact]
    public void Vai_sceglie_quello_che_avvisa()
    {
        var b = With("sked 144.360 at 2130", out var s);
        var o = b.Apply(P("S51ZO", "IC8TEM", "sked 144.380 at 2150")!, Msg)!;
        b.Tick(T(21, 27), out _, 3);
        Assert.Same(s, b.Target(null, T(21, 27)));
        Assert.Same(o, b.Target(o, T(21, 27)));          // scelto dall'operatore
        o.Status = SkedStatus.Fatto; Assert.Same(s, b.Target(o, T(21, 27)));   // scelto ma già fatto
        b.Went(s.Id, T(21, 28)); Assert.False(s.Alerting);
        Assert.Single(b.Tick(T(21, 30), out _, 3));      // andato prima: all'ora si avvisa lo stesso
    }

    static SkedHint Mine(string text, int min = 0) => SkedParser.Parse("IC8TEM", "9A2AA", text, Me, Msg.AddMinutes(min), null, "2")!;

    [Fact]
    public void Inviti_miei_senza_avviso_finche_non_rispondono()
    {
        var b = new SkedBook();
        var s = b.Apply(Mine("pse try 144.285 now"), Msg)!;
        Assert.True(s.Invite);
        Assert.Empty(b.Tick(Msg.AddSeconds(1), out _, 3)); Assert.False(s.Alerting);
        Assert.Null(b.Apply(Mine("ok"), Msg.AddMinutes(1)));   // il mio ok non vale
        b.Apply(SkedParser.Parse("9A2AA", "IC8TEM", "ok", Me, Msg.AddMinutes(4), null, "2")!, Msg.AddMinutes(4));
        Assert.Equal(SkedStatus.Confermato, s.Status);
        Assert.Single(b.Tick(Msg.AddMinutes(4).AddSeconds(1), out _, 3)); Assert.True(s.Alerting);
    }

    [Fact]
    public void Invito_senza_risposta_sparisce_e_proposta_ricevuta_avvisa()
    {
        var b = new SkedBook();
        b.Apply(Mine("pse try 144.285 now"), Msg);
        b.Tick(Msg.AddMinutes(6), out var ch, 3); Assert.True(ch); Assert.Empty(b.Items);
        var r = b.Apply(P("9A2AA", "IC8TEM", "pse 144.285 now")!, Msg)!;
        Assert.False(r.Invite); Assert.Single(b.Tick(Msg.AddSeconds(1), out _, 3));
        // rispondo con un'altra frequenza: la palla è sua
        Assert.True(b.Apply(Mine("better 144.290 at 2130", 1), Msg.AddMinutes(1))!.Invite);
    }

    [Fact]
    public void Qso_tolto_dal_log_riapre_lo_sked()
    {
        var b = With("ok sked 144.360 at 2130", out var s);
        b.MarkWorked("9A2AA", "2", T(21, 20)); Assert.Equal(SkedStatus.Fatto, s.Status);
        Assert.Equal(0, b.Reopen("9A2AA", "70cm", T(21, 21)));
        Assert.Equal(1, b.Reopen("9A2AA", "2", T(21, 21))); Assert.Equal(SkedStatus.Confermato, s.Status);
        Assert.Single(b.Tick(T(21, 27), out _, 3));
        Assert.Equal(0, b.Reopen("9A2AA", "2", T(21, 28)));
    }

    [Fact]
    public void Lo_stato_dell_avviso_si_salva()
    {
        var b = With("sked 144.360 at 2130", out var s);
        b.Tick(T(21, 27), out _, 3); b.Wait(s.Id, 5, T(21, 28));
        var c = Assert.Single(SkedBook.FromJson(b.ToJson()).Items);
        Assert.Equal(T(21, 33), c.RemindUtc); Assert.True(c.AlertedBefore); Assert.False(c.Invite);
    }
}
