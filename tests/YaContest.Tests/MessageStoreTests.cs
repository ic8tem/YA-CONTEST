using YaContest.Core.Contest;
using Xunit;

namespace YaContest.Tests;

/// <summary>Messaggi generali, serie di un contest, profilo di un operatore: chi vince tasto per tasto, e quando si cambia.</summary>
public class MessageStoreTests
{
    static readonly Dictionary<string, string> General = new()
    {
        ["CW.F1"] = "CQ TEST * * TEST", ["CW.F2"] = "{EXCH}", ["CW.F3"] = "TU *", ["CW.F4"] = "*", ["CW.F5"] = "!", ["CW.F6"] = "?", ["CW.F7"] = "QSO B4",
        ["CW.F8"] = "", ["SP.CW.F2"] = "TU {EXCH}", ["SP.CW.F3"] = " ",
    };

    static MessageStore Store()
    {
        var s = new MessageStore();
        s.SetText(MessageSource.Contest, "romagna", "CQ Romagna", "CW.F1", "CQ ROMAGNA * *");
        s.SetText(MessageSource.Operator, "ik0abc", "", "CW.F1", "CQ CQ DE * *");
        s.SetText(MessageSource.Operator, "IK0ABC", "", "CW.F3", "TU 73 *");
        return s;
    }

    static MessagePick Pick(MessageStore s, string key, bool run, string contest = "romagna", string op = "IK0ABC") =>
        MessageChoice.Text(key, run, General, s.Contest(contest), s.Operator(op));

    [Fact]
    public void Senza_serie_e_senza_profilo_restano_i_generali()
    {
        foreach (var k in Enumerable.Range(1, 8).Select(i => "CW.F" + i))
            Assert.Equal(new MessagePick(MessageSource.General, k, General[k]), MessageChoice.Text(k, true, General, null, null));
        Assert.Equal(new MessagePick(MessageSource.General, "CW.F12", ""), MessageChoice.Text("CW.F12", true, General, null, null));
        var s = Store();
        Assert.Equal("CQ TEST * * TEST", Pick(s, "CW.F1", true, "arrl-rtty", "").Text);   // un altro contest, nessun operatore
        Assert.Equal("CQ TEST * * TEST", Pick(s, "CW.F1", true, "", "IZ0XYZ").Text);      // operatore senza profilo
    }

    [Fact]
    public void Il_testo_e_del_contest_poi_dell_operatore_poi_generale()
    {
        var s = Store();
        Assert.Equal((MessageSource.Contest, "CQ ROMAGNA * *"), (Pick(s, "CW.F1", true).From, Pick(s, "CW.F1", true).Text));   // li hanno tutti e due
        Assert.Equal((MessageSource.Operator, "TU 73 *"), (Pick(s, "CW.F3", true).From, Pick(s, "CW.F3", true).Text));
        Assert.Equal((MessageSource.General, "{EXCH}"), (Pick(s, "CW.F2", true).From, Pick(s, "CW.F2", true).Text));         // non cambiato
        Assert.Equal("CQ CQ DE * *", Pick(s, "CW.F1", true, "").Text);
    }

    [Fact]
    public void In_SP_il_messaggio_del_contest_vince_anche_su_quello_SP_generale()
    {
        var s = Store();
        Assert.Equal(new MessagePick(MessageSource.General, "SP.CW.F2", "TU {EXCH}"), Pick(s, "CW.F2", false));   // nessuna serie ha F2
        s.SetText(MessageSource.Contest, "romagna", "", "CW.F2", "{EXCH} {LOC}");
        Assert.Equal(new MessagePick(MessageSource.Contest, "CW.F2", "{EXCH} {LOC}"), Pick(s, "CW.F2", false));
        Assert.Equal("{EXCH} {LOC}", Pick(s, "CW.F2", true).Text); Assert.Equal("TU {EXCH}", Pick(s, "CW.F2", false, "arrl-rtty").Text);
        s.SetText(MessageSource.Contest, "romagna", "", "SP.CW.F2", "TU {EXCH} {LOC}");
        Assert.Equal(new MessagePick(MessageSource.Contest, "SP.CW.F2", "TU {EXCH} {LOC}"), Pick(s, "CW.F2", false));
        // un testo S&P di soli spazi non conta: vale quello di RUN
        Assert.Equal(new MessagePick(MessageSource.Operator, "CW.F3", "TU 73 *"), Pick(s, "CW.F3", false));
        Assert.True(Pick(s, "CW.F2", false).IsSp); Assert.False(Pick(s, "CW.F3", false).IsSp);
    }

    [Fact]
    public void In_SP_si_guarda_una_serie_alla_volta()
    {
        // si toglie ogni volta quello che ha vinto: contest S&P, contest RUN, operatore S&P, operatore RUN, generale S&P, generale RUN
        var s = new MessageStore(); var g = new Dictionary<string, string> { ["SP.CW.F2"] = "g sp", ["CW.F2"] = "g run" };
        foreach (var (from, id) in new[] { (MessageSource.Contest, "romagna"), (MessageSource.Operator, "IK0ABC") })
            foreach (var k in new[] { "SP.CW.F2", "CW.F2" }) s.SetText(from, id, "", k, from + " " + k);
        string Now() => MessageChoice.Text("CW.F2", false, g, s.Contest("romagna"), s.Operator("IK0ABC")).Text;
        foreach (var (from, id) in new[] { (MessageSource.Contest, "romagna"), (MessageSource.Operator, "IK0ABC") })
            foreach (var k in new[] { "SP.CW.F2", "CW.F2" }) { Assert.Equal(from + " " + k, Now()); s.SetText(from, id, "", k, ""); }
        Assert.Equal("g sp", Now()); g.Remove("SP.CW.F2"); Assert.Equal("g run", Now());
    }

    [Fact]
    public void In_SP_anche_in_fonia_vince_il_contest()
    {
        var g = new Dictionary<string, VoiceMessage> { ["F2"] = new() { WavPath = "2.wav" }, ["SP.F2"] = new() { WavPath = "2sp.wav" }, ["F3"] = new() { WavPath = "3.wav" } };
        var s = new MessageStore();
        string Key(string k, bool run = false) => MessageChoice.VoiceKey(k, run, g, s.Contest("romagna"));
        Assert.Equal(("SP.F2", "F2", "F3"), (Key("F2"), Key("F2", true), Key("F3")));
        s.SetVoice("romagna", "", "F2", new VoiceMessage { WavPath = "romagna2.wav" });
        Assert.Equal("F2", Key("F2")); Assert.Equal("romagna2.wav", MessageChoice.Voice(Key("F2"), g, s.Contest("romagna")).Message!.WavPath);
        s.SetVoice("romagna", "", "SP.F2", new VoiceMessage { WavPath = "romagna2sp.wav" });
        Assert.Equal(("SP.F2", "F2"), (Key("F2"), Key("F2", true)));
    }

    [Fact]
    public void Togliendo_il_testo_torna_il_generale_e_la_serie_vuota_sparisce()
    {
        var s = Store();
        s.SetText(MessageSource.Contest, "romagna", "", "CW.F1", " ");
        Assert.Empty(s.Contests); Assert.Equal(MessageSource.Operator, Pick(s, "CW.F1", true).From);
        s.SetText(MessageSource.Operator, "IK0ABC", "", "CW.F1", ""); s.SetText(MessageSource.Operator, "IK0ABC", "", "CW.F3", null);
        Assert.True(s.IsDefault);
        s.OpenOperator("IK0ABC").CwWpm = 24; s.Clean();
        Assert.Equal(24, s.Operator("IK0ABC")!.CwWpm);   // basta la velocità
    }

    [Fact]
    public void Serie_e_profili_si_escludono_senza_perderli()
    {
        var s = Store();
        s.ContestsOn = false; Assert.Equal(MessageSource.Operator, Pick(s, "CW.F1", true).From);
        s.OperatorsOn = false; Assert.Equal(MessageSource.General, Pick(s, "CW.F1", true).From);
        s = s.Clone(); s.ContestsOn = s.OperatorsOn = true;
        Assert.Equal("CQ ROMAGNA * *", Pick(s, "CW.F1", true).Text);
    }

    [Fact]
    public void Il_profilo_si_trova_anche_con_la_barra()
    {
        var s = Store();
        Assert.NotNull(s.Operator("IK0ABC/P")); Assert.NotNull(s.Operator(" ik0abc ")); Assert.Null(s.Operator("")); Assert.Null(s.Operator("IK0ABD"));
        s.OpenOperator("IK0ABC/P").CwWpm = 20;      // lo stesso profilo, non uno nuovo
        Assert.Equal(20, Assert.Single(s.Operators).Value.CwWpm);
    }

    [Fact]
    public void In_fonia_il_contest_sceglie_il_messaggio()
    {
        var g = new Dictionary<string, VoiceMessage> { ["F1"] = new() { Label = "CQ", WavPath = "cq.wav" }, ["F9"] = new() { Label = "NR?" } };
        var s = new MessageStore();
        s.SetVoice("romagna", "CQ Romagna", "F1", new VoiceMessage { WavPath = "romagna.wav" });
        var (from, m) = MessageChoice.Voice("F1", g, s.Contest("romagna"));
        Assert.Equal((MessageSource.Contest, "romagna.wav", "CQ"), (from, m!.WavPath, m.Label));   // l'etichetta che manca è quella generale
        Assert.Equal("", s.Contests["romagna"].Voice["F1"].Label);                                 // e non si scrive nella serie
        Assert.Equal("cq.wav", MessageChoice.Voice("F1", g, null).Message!.WavPath);
        s.SetVoice("romagna", "", "F1", new VoiceMessage { Text = "{LOG}" });                       // cambia solo {LOG}: il file resta quello generale
        Assert.Equal(("cq.wav", "{LOG}"), (MessageChoice.Voice("F1", g, s.Contest("romagna")).Message!.WavPath, MessageChoice.Voice("F1", g, s.Contest("romagna")).Message!.Text));
        Assert.Equal("NR?", MessageChoice.Voice("F9", g, s.Contest("romagna")).Message!.Label);
        Assert.Null(MessageChoice.Voice("SP.F1", g, s.Contest("romagna")).Message);
        s.SetVoice("romagna", "", "F1", new VoiceMessage { Label = "solo etichetta" });             // niente da mandare: non è un messaggio
        Assert.True(s.IsDefault);
    }

    [Fact]
    public void L_operatore_mette_la_voce_sul_messaggio_scelto()
    {
        var wav = Path.Combine(Path.GetTempPath(), "WAV"); var own = OperatorVoice.Folder("IK0ABC", wav);
        var files = new HashSet<string> { Path.Combine(own, "cq.wav"), Path.Combine(own, "F3.wav"), Path.Combine(own, "F5.wav") };
        string File(string general, string key, bool composed = false) => OperatorVoice.File(general, key, composed, own, files.Contains);
        Assert.Equal(Path.Combine(own, "cq.wav"), File(Path.Combine(wav, "cq.wav"), "F1"));
        Assert.Equal(Path.Combine(wav, "romagna.wav"), File(Path.Combine(wav, "romagna.wav"), "F3"));   // il suo manca: quello generale, non un altro messaggio
        Assert.Equal(Path.Combine(own, "F3.wav"), File("", "F3"));
        Assert.Equal("", File("", "SP.F3")); Assert.Equal("", File("", "F5", composed: true)); Assert.Equal("", File("", "F4"));
        Assert.Equal("x.wav", OperatorVoice.File("x.wav", "F1", false, "", _ => true));                 // senza profilo non si cerca niente
        Assert.Equal("", OperatorVoice.Folder(" ", wav)); Assert.Equal(wav, OperatorVoice.Folder(wav, "altra"));
        Assert.Equal("IK0ABC-P", OperatorVoice.FolderName("ik0abc/p"));
    }

    [Fact]
    public void Le_lettere_sono_tutte_di_una_voce_sola()
    {
        var own = "sua"; var files = "dl1abc".Select(c => Path.Combine(own, c + ".wav")).ToHashSet();
        Assert.Equal(own, OperatorVoice.LettersDir("DL1ABC", own, "voce", files.Contains));
        Assert.Equal("voce", OperatorVoice.LettersDir("DL1ABC/P", own, "voce", files.Contains));   // mancano «stroke» e «p»
        Assert.Equal("voce", OperatorVoice.LettersDir("", own, "voce", _ => true));
        Assert.Equal("voce", OperatorVoice.LettersDir("DL1ABC", "", "voce", _ => true));
        Assert.Equal("stroke.wav", OperatorVoice.Letter('/')); Assert.Equal("a.wav", OperatorVoice.Letter('A'));
    }

    [Fact]
    public void Durante_un_messaggio_non_si_cambia_serie()
    {
        var u = new MessageUse();
        Assert.False(u.Follow("romagna", "CQ Romagna", "", false));
        Assert.True(u.Follow("romagna", "CQ Romagna", "ik0abc", true)); Assert.Equal("", u.Operator);    // aspetta
        Assert.False(u.Follow("romagna", "CQ Romagna", "ik0abc", false)); Assert.Equal("IK0ABC", u.Operator);
        Assert.False(u.Follow("romagna", "CQ Romagna", "IK0ABC", true));                                  // niente da cambiare: niente da aspettare
        Assert.True(u.Follow("arrl-rtty", "ARRL RTTY", "", true)); Assert.Equal(("romagna", "IK0ABC"), (u.Contest, u.Operator));
        Assert.False(u.Follow("arrl-rtty", "ARRL RTTY", "", false)); Assert.Equal(("arrl-rtty", "ARRL RTTY", ""), (u.Contest, u.ContestName, u.Operator));
    }

    [Fact]
    public void Il_file_si_rilegge_uguale_anche_con_voci_nulle()
    {
        var s = Store(); s.SetVoice("romagna", "", "SP.F2", new VoiceMessage { Composed = true }); s.OpenOperator("IK0ABC").VoiceFolder = "IK0ABC";
        var r = MessageStore.Parse(s.ToText())!;
        Assert.Equal(s.ToText(), r.ToText()); Assert.Equal("CQ Romagna", r.Contests["romagna"].Name); Assert.True(r.Contests["romagna"].Voice["SP.F2"].Composed);
        r = MessageStore.Parse("{\"Contests\":{\"a\":null,\"b\":{\"Macros\":null,\"Voice\":{\"F1\":null,\"F2\":{\"WavPath\":null,\"Composed\":true}}}},\"Operators\":{\"ik0abc\":{\"Macros\":{\"CW.F1\":null}}}}")!;
        Assert.Equal("b", Assert.Single(r.Contests).Key); Assert.Equal("F2", Assert.Single(r.Contests["b"].Voice).Key);
        Assert.NotNull(r.Operator("IK0ABC")); Assert.True(r.ContestsOn && r.OperatorsOn);
        Assert.Null(MessageStore.Parse("null")); Assert.True(MessageStore.Parse("{}")!.IsDefault);
    }
}
