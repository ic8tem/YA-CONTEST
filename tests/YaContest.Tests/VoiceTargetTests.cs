using Xunit;
using YaContest.Core.Audio;
using YaContest.Core.Contest;

namespace YaContest.Tests;

/// <summary>Registrazione guidata dei messaggi F1–F12, di RUN e di S&amp;P: per tutti i contest o solo per quello aperto, e che cosa resta com'era.</summary>
public class VoiceTargetTests
{
    const string Id = "cq/romagna";
    static string Wav(string f) => Path.IsPathRooted(f) ? f : Path.Combine("WAV", f);
    static readonly string Own = Path.Combine("WAV", "IK0ABC");
    static VoiceTarget To(bool contest, string folder = "") => new(contest ? MessageSource.Contest : MessageSource.General, Id, "CQ Romagna", folder);
    static VoiceMessage Msg(string wav, string text = "", string label = "", bool composed = false) => new() { WavPath = wav, Text = text, Label = label, Composed = composed };

    static Dictionary<string, VoiceMessage> General() => new()
    {
        ["F1"] = Msg("cq.wav", label: "CQ"), ["F2"] = Msg("59.wav", "{NR}", "Scambio"), ["F3"] = Msg("tu.wav", "{LOG}", "TU"), ["F5"] = Msg("", composed: true), ["F8"] = Msg("", label: "Libero"),
        ["SP.F3"] = Msg("tusp.wav", "{LOG}", "TU S&P"),
    };
    static ContestMessages Contest() => new() { Voice = { ["F1"] = Msg("cqr.wav", label: "CQ R") } };

    static void Is(VoiceMessage? m, string wav, string text, string label, bool composed = false) =>
        Assert.Equal((wav, text, label, composed), (m!.WavPath, m.Text, m.Label, m.Composed));

    [Fact]
    public void Si_chiede_solo_se_il_contest_aperto_ha_messaggi_suoi()
    {
        var s = new MessageStore(); Assert.False(VoiceTarget.Ask(s, Id));
        s.SetVoice("altro", "Altro", "F1", Msg("x.wav")); Assert.False(VoiceTarget.Ask(s, Id)); Assert.False(VoiceTarget.Ask(s, ""));
        s.SetVoice(Id, "CQ Romagna", "F1", Msg("x.wav")); Assert.True(VoiceTarget.Ask(s, Id));
        s.ContestsOn = false; Assert.False(VoiceTarget.Ask(s, Id));   // esclusi: registrare lì non servirebbe a niente
    }

    [Fact]
    public void Per_tutti_i_contest()
    {
        var g = General();
        var p = To(false).Place("F2", g, Contest(), Wav);
        Assert.Equal((Wav("voce_F2.wav"), ""), (p.Path, p.Common)); Is(p.Message, "voce_F2.wav", "{NR}", "Scambio");
        Is(To(false).Place("F8", g, null, Wav).Message, "voce_F8.wav", "", "Libero");
        Is(To(false).Place("F9", g, null, Wav).Message, "voce_F9.wav", "", "");
        Assert.Equal("59.wav", g["F2"].WavPath);   // le copie in uso non si toccano
    }

    [Fact]
    public void Solo_per_questo_contest()
    {
        var c = Contest();
        var p = To(true).Place("F3", General(), c, Wav);
        Assert.Equal(Wav("voce_CQ-ROMAGNA_F3.wav"), p.Path);
        Is(p.Message, "voce_CQ-ROMAGNA_F3.wav", "{LOG}", "TU");        // registra ancora il QSO
        Is(To(true).Place("F1", General(), c, Wav).Message, "voce_CQ-ROMAGNA_F1.wav", "", "CQ R");
        Is(To(true).Place("F5", General(), c, Wav).Message, "voce_CQ-ROMAGNA_F5.wav", "", "", true);
    }

    [Fact]
    public void In_SP_si_parte_dal_messaggio_che_partiva_prima()
    {
        var g = General(); var c = Contest();
        var p = To(false).Place("SP.F2", g, c, Wav);
        Assert.Equal(Wav("voce_SP_F2.wav"), p.Path); Is(p.Message, "voce_SP_F2.wav", "{NR}", "Scambio");
        c.Voice["F4"] = Msg("loc.wav", "{LOC}", "Loc R");
        Is(To(true).Place("SP.F4", g, c, Wav).Message, "voce_CQ-ROMAGNA_SP_F4.wav", "{LOC}", "Loc R");   // il RUN del contest
        Is(To(true).Place("SP.F3", g, c, Wav).Message, "voce_CQ-ROMAGNA_SP_F3.wav", "{LOG}", "TU S&P");  // poi l'S&P generale
        Is(To(true).Place("SP.F2", g, c, Wav).Message, "voce_CQ-ROMAGNA_SP_F2.wav", "{NR}", "Scambio");  // poi il RUN generale

        // F1: con l'etichetta «CQ» di RUN, in S&P partirebbe il CQ con il messaggio nuovo
        foreach (var contest in new[] { false, true })
        {
            var f1 = To(contest).Place("SP.F1", g, c, Wav).Message!; Assert.Equal("S&P", f1.Label);
            Assert.False(MacroSeries.F1CallsCq(false, $"{f1.Label} {f1.Text} {f1.WavPath}"));
        }

        g["SP.F2"] = p.Message!;   // e adesso parte davvero
        Assert.Equal("SP.F2", MessageChoice.VoiceKey("F2", false, g, null)); Assert.Equal("F2", MessageChoice.VoiceKey("F2", true, g, null));
    }

    [Fact]
    public void Con_la_cartella_dell_operatore_il_messaggio_resta_e_cambia_solo_la_voce()
    {
        var g = General();
        Assert.Equal(new VoicePlace(Path.Combine(Own, "59.wav"), null), To(false, Own).Place("F2", g, null, Wav));
        Assert.Equal(new VoicePlace(Path.Combine(Own, "F8.wav"), null), To(false, Own).Place("F8", g, null, Wav));
        Assert.Equal(new VoicePlace(Path.Combine(Own, "cqr.wav"), null), To(true, Own).Place("F1", g, Contest(), Wav));
        // «F8.wav» è proprio quello che si suona
        Assert.Equal(Path.Combine(Own, "F8.wav"), OperatorVoice.File("", "F8", false, Own, _ => true));
    }

    [Fact]
    public void Con_la_cartella_dell_operatore_un_messaggio_nuovo_non_toglie_la_voce_agli_altri()
    {
        var g = General();
        var p = To(true, Own).Place("F2", g, Contest(), Wav);
        Assert.Equal((Path.Combine(Own, "voce_CQ-ROMAGNA_F2.wav"), Wav("voce_CQ-ROMAGNA_F2.wav"), Wav("59.wav")), (p.Path, p.Common, p.CommonFrom));
        Is(p.Message, "voce_CQ-ROMAGNA_F2.wav", "{NR}", "Scambio");
        p = To(false, Own).Place("SP.F1", g, null, Wav);               // in S&P senza file non si suona «F1.wav»: ci vuole un nome
        Assert.Equal((Path.Combine(Own, "voce_SP_F1.wav"), Wav("voce_SP_F1.wav"), ""), (p.Path, p.Common, p.CommonFrom));
        Assert.Equal(Wav("59.wav"), To(false, Own).Place("SP.F2", g, null, Wav).CommonFrom);
        p = To(false, Own).Place("F5", g, null, Wav);                  // dice il nominativo: nemmeno lì
        Assert.Equal((Path.Combine(Own, "voce_F5.wav"), ""), (p.Path, p.CommonFrom)); Is(p.Message, "voce_F5.wav", "", "", true);
    }

    [Fact]
    public void Registrare_un_tasto_non_cambia_gli_altri_che_usano_lo_stesso_file()
    {
        var g = General(); g["SP.F2"] = Msg("59.wav");
        Assert.Equal("voce_SP_F2.wav", To(false, Own).Place("SP.F2", g, null, Wav).Message!.WavPath);
        var c = new ContestMessages { Voice = { ["F2"] = Msg("59.wav", "{LOC}") } };   // il contest cambia solo il testo: il file è quello generale
        var p = To(true, Own).Place("F2", General(), c, Wav);
        Assert.Equal(Wav("59.wav"), p.CommonFrom); Is(p.Message, "voce_CQ-ROMAGNA_F2.wav", "{LOC}", "");
        c.Voice["F2"] = Msg("", "{LOC}");
        Assert.Equal(Wav("59.wav"), To(true, Own).Place("F2", General(), c, Wav).CommonFrom);
    }

    [Fact]
    public void Che_cosa_c_e_gia()
    {
        var g = General(); var c = Contest(); bool All(string _) => true;
        Assert.Equal(Wav("59.wav"), To(false).Recorded("F2", g, c, Wav, All));
        Assert.Equal("", To(false).Recorded("F2", g, c, Wav, _ => false));
        Assert.Equal("", To(false).Recorded("SP.F2", g, c, Wav, All));    // in S&P suona quello di RUN, ma non è suo
        Assert.Equal("", To(true).Recorded("F2", g, c, Wav, All)); Assert.Equal(Wav("cqr.wav"), To(true).Recorded("F1", g, c, Wav, All));
        Assert.Equal(Path.Combine(Own, "59.wav"), To(false, Own).Recorded("F2", g, c, Wav, All));
        Assert.Equal(Path.Combine(Own, "F8.wav"), To(false, Own).Recorded("F8", g, c, Wav, All));
        Assert.Equal("", To(false, Own).Recorded("F5", g, c, Wav, All));

        // dopo aver registrato, la voce risulta fatta e il file è quello che si suona
        foreach (var folder in new[] { "", Own }) foreach (var contest in new[] { false, true }) foreach (var key in new[] { "F1", "F2", "F5", "F8", "SP.F1", "SP.F2", "SP.F3" })
        {
            g = General(); c = Contest(); var t = To(contest, folder); var p = t.Place(key, g, c, Wav);
            if (p.Message != null) (contest ? c.Voice : g)[key] = p.Message;
            bool On(string f) => f == p.Path || f == p.Common;
            Assert.Equal(p.Path, t.Recorded(key, g, c, Wav, On));
            var m = MessageChoice.Voice(key, g, contest ? c : null).Message;
            Assert.Equal(p.Path, OperatorVoice.File(m?.WavPath is { Length: > 0 } w ? Wav(w) : "", key, m?.Composed == true, folder, On));
            Assert.Null(folder.Length > 0 ? t.Place(key, g, c, Wav).Message : null);   // rifarla non cambia più il messaggio
        }
    }

    [Fact]
    public void Nella_finestra_dei_messaggi_resta_quello_che_si_stava_scrivendo()
    {
        var saved = Msg("voce_F2.wav", "{NR}", "Scambio");
        Is(VoiceTarget.Merge(Msg("59.wav", "{NR} {LOC}", "Nuovo"), saved), "voce_F2.wav", "{NR} {LOC}", "Nuovo");
        Is(VoiceTarget.Merge(null, saved), "voce_F2.wav", "{NR}", "Scambio");
        Assert.NotSame(saved, VoiceTarget.Merge(null, saved));
    }

    [Fact]
    public void La_scelta_e_scritta()
    {
        Assert.Equal("I messaggi che registri valgono per tutti i contest.", To(false).Text("IK0ABC"));
        Assert.Equal("I messaggi che registri valgono solo in CQ Romagna, con la voce di IK0ABC.", To(true, Own).Text("IK0ABC"));
        Assert.Equal("CQ R", To(true).Label("F1", General(), Contest())); Assert.Equal("CQ", To(false).Label("F1", General(), Contest()));
        Assert.Equal("TU", To(true).Label("F3", General(), Contest())); Assert.Equal("", To(true).Label("SP.F2", General(), null));
    }
}
