// YA-CONTEST — GPL-3.0-or-later
// La voce di più stazioni sullo stesso PC: registrare per una non tocca le altre, e il nominativo sbagliato non va mai in aria.
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class StationVoiceTests
{
    const string Test = "CQWWSSB";
    static readonly string Root = Path.Combine(Path.GetTempPath(), "ya-voce-finta", "WAV"), Mine = Path.Combine(Root, "stazione_IQ8ZZ");
    static string Wav(string f) => f.Length == 0 || Path.IsPathRooted(f) ? f : Path.Combine(Root, f);
    static VoiceMessage Msg(string wav, string text = "", string label = "", bool composed = false) => new() { WavPath = wav, Text = text, Label = label, Composed = composed };

    readonly HashSet<string> _disk = new() { Wav("cq.wav"), Wav("59.wav"), Wav("tu.wav") };
    readonly Dictionary<string, VoiceMessage> _general = new() { ["F1"] = Msg("cq.wav", label: "CQ"), ["F2"] = Msg("59.wav", "{NR}", "Scambio"), ["F3"] = Msg("tu.wav", "{LOG}", "TU"), ["F6"] = Msg("") };
    readonly StationBook _b = new();

    public StationVoiceTests()
    {
        _b.Add(new StationInfo { Call = "IQ8ZZ", Locator = "JN71AA" }, new StationInfo { Call = "IC8TST", Locator = "JN70CN" });
        _b.LearnVoices(_general.Values.Select(v => v.WavPath));
    }

    StationVoice At(string call, string op = "", string contest = Test) => new(_b, call, Root, op, contest, _disk.Contains);
    VoiceFile File(string key, string call, ContestMessages? c = null, string op = "") => At(call, op).File(key, _general, c, Wav);
    /// <summary>La registrazione guidata, come in AppServices.KeepVoice.</summary>
    VoicePlace Record(string key, string call, bool contest = false, string op = "", ContestMessages? c = null)
    {
        var st = At(call, op);
        var p = new VoiceTarget(contest ? MessageSource.Contest : MessageSource.General, Test, "CQ WW SSB", st.Write) { Station = st.Own ? call : "" }.Place(key, _general, c, Wav);
        _disk.Add(p.Path); _b.Recorded(StationVoice.Id(p.Path, Root), call);
        if (p.Message != null && !contest) _general[key] = p.Message;
        return p;
    }

    [Fact]
    public void LaPrimaStazioneEComeSempre()
    {
        Assert.False(At("IC8TST").Own); Assert.Equal("", At("IC8TST").Write); Assert.Equal(new VoiceFile(Wav("cq.wav")), File("F1", "IC8TST")); Assert.Empty(At("IC8TST").Others(_general, null, Wav));
        Assert.Equal(Wav("voce_F1.wav"), Record("F1", "IC8TST").Path); Assert.Equal("voce_F1.wav", _general["F1"].WavPath);
        Assert.Equal(new VoiceFile(Wav("voce_F1.wav")), File("F1", "IC8TST"));
    }

    [Fact]
    public void SenzaLaSuaRegistrazioneNonTrasmette_EDiceDiChiE()
    {
        Assert.Equal(new VoiceFile(Wav("cq.wav"), "IC8TST"), File("F1", "IQ8ZZ"));
        Assert.Equal(new[] { "F1", "F2", "F3" }, At("IQ8ZZ").Others(_general, null, Wav).Select(x => x.Key));
        Assert.Equal("IC8TST", File("F1", "II8TST").Of);   // e così un nominativo speciale fuori dall'elenco
        // l'operatore ha detto che lo scambio va bene: si usa quello generale
        _b.VoicesFit(new[] { "59.wav" }, "IQ8ZZ");
        Assert.Equal(new VoiceFile(Wav("59.wav")), File("F2", "IQ8ZZ")); Assert.Equal("IC8TST", File("F1", "IQ8ZZ").Of);
        // un tasto senza file, o col file che non c'è più, resta com'era
        Assert.Equal(new VoiceFile(""), File("F6", "IQ8ZZ")); Assert.Equal(new VoiceFile(""), File("F9", "IQ8ZZ"));
        _disk.Remove(Wav("tu.wav")); Assert.Equal(new VoiceFile(Wav("tu.wav")), File("F3", "IQ8ZZ"));
    }

    [Fact]
    public void RegistrarePerUnaNonToccaLAltra()
    {
        var p = Record("F1", "IQ8ZZ");
        Assert.Equal((Path.Combine(Mine, "F1.wav"), (VoiceMessage?)null, ""), (p.Path, p.Message, p.Common));
        Assert.Equal(new VoiceFile(p.Path), File("F1", "IQ8ZZ")); Assert.Equal(new VoiceFile(Wav("cq.wav")), File("F1", "IC8TST")); Assert.Equal("cq.wav", _general["F1"].WavPath);
        Record("F1", "IC8TST");   // la prima rifà la sua, e il messaggio cambia nome
        Assert.Equal(new VoiceFile(Wav("voce_F1.wav")), File("F1", "IC8TST")); Assert.Equal(new VoiceFile(p.Path), File("F1", "IQ8ZZ"));
        Record("F1", "II8TST"); Assert.Equal(new VoiceFile(p.Path), File("F1", "IQ8ZZ")); Assert.Equal(Path.Combine(Root, "stazione_II8TST", "F1.wav"), File("F1", "II8TST").Path);
    }

    [Fact]
    public void InSPIlMessaggioESoloSuo()
    {
        Record("SP.F2", "IQ8ZZ"); Record("SP.F1", "IQ8ZZ");
        Assert.DoesNotContain("SP.F2", _general.Keys);
        Assert.Equal("SP.F2", At("IQ8ZZ").Key("F2", false, _general, null)); Assert.Equal("F2", At("IQ8ZZ").Key("F2", true, _general, null)); Assert.Equal("F2", At("IC8TST").Key("F2", false, _general, null));
        var m = At("IQ8ZZ").Pick("SP.F2", _general, null).Message!; Assert.Equal(("{NR}", "Scambio"), (m.Text, m.Label));   // dice ancora il progressivo
        Assert.Equal(Path.Combine(Mine, "SP_F2.wav"), File("SP.F2", "IQ8ZZ").Path);
        var f1 = At("IQ8ZZ").Pick("SP.F1", _general, null).Message!; Assert.False(MacroSeries.F1CallsCq(false, $"{f1.Label} {f1.Text} {f1.WavPath}"));
        Assert.Equal("F1", At("IC8TST").Key("F1", false, _general, null));   // la prima in S&P con F1 chiama ancora CQ
    }

    [Fact]
    public void MessaggioDiUnContest()
    {
        var c = new ContestMessages { Voice = { ["F1"] = Msg("cqww.wav", label: "CQ WW"), ["F2"] = Msg("", "{LOG}") } }; _disk.Add(Wav("cqww.wav")); _b.LearnVoices(new[] { "cqww.wav" });
        Record("F1", "IQ8ZZ"); Record("F2", "IQ8ZZ");
        Assert.Equal(new VoiceFile(Wav("cqww.wav"), "IC8TST"), File("F1", "IQ8ZZ", c));   // dice altro: la sua registrazione generale non lo sostituisce
        Assert.Equal(Path.Combine(Mine, "F2.wav"), File("F2", "IQ8ZZ", c).Path);           // il contest non ha un file suo: vale quella generale
        Record("F1", "IQ8ZZ", contest: true, c: c);
        Assert.Equal(Path.Combine(Mine, "CQWWSSB_F1.wav"), File("F1", "IQ8ZZ", c).Path); Assert.Equal(MessageSource.Contest, At("IQ8ZZ").Pick("F1", _general, c).From);
        Assert.Equal(new VoiceFile(Wav("cqww.wav")), File("F1", "IC8TST", c));
        Assert.Equal(Path.Combine(Mine, "F1.wav"), At("IQ8ZZ", contest: "").File("F1", _general, null, Wav).Path);   // messaggi dei contest esclusi
    }

    [Fact]
    public void VoceDiUnOperatore()
    {
        var op = Path.Combine(Root, "IK0ABC"); var own = Path.Combine(op, "cq.wav"); _disk.Add(own);
        Assert.Equal(new VoiceFile(own), File("F1", "IC8TST", op: op)); Assert.Equal(new VoiceFile(Wav("59.wav")), File("F2", "IC8TST", op: op));
        Assert.Equal("IC8TST", File("F1", "IQ8ZZ", op: op).Of);   // la sua voce, ma di quando la stazione era un'altra
        Assert.Equal(Path.Combine(Mine, "IK0ABC", "F1.wav"), Record("F1", "IQ8ZZ", op: op).Path);
        Assert.Equal(Path.Combine(Mine, "IK0ABC", "F1.wav"), File("F1", "IQ8ZZ", op: op).Path); Assert.Equal(new VoiceFile(own), File("F1", "IC8TST", op: op));
        Assert.Equal("IC8TST", File("F1", "IQ8ZZ").Of);   // un altro operatore non prende la voce di questo
        Record("F1", "IQ8ZZ"); Assert.Equal(Path.Combine(Mine, "F1.wav"), File("F1", "IQ8ZZ", op: Path.Combine(Root, "IK0DEF")).Path);
    }

    [Fact]
    public void LettereECifre()
    {
        const string All = "voce";
        Assert.Equal(All, At("IQ8ZZ").LettersDir("12", All));   // una lettera non dice il nominativo di nessuno
        _disk.Add(Path.Combine(Mine, "1.wav")); Assert.Equal(All, At("IQ8ZZ").LettersDir("12", All));   // mai due voci nello stesso numero
        _disk.Add(Path.Combine(Mine, "2.wav")); Assert.Equal(Mine, At("IQ8ZZ").LettersDir("12", All)); Assert.Equal(All, At("IC8TST").LettersDir("12", All));
    }

    [Fact]
    public void IlMessaggioNegatoNonParte()
    {
        var p = new VoicePlan(_ => "", _ => true); p.Message("59.wav", "", false, new("IK1AAA"), false); Assert.Equal("", p.Why("F2"));
        p.Deny("è la voce di IC8TST"); Assert.Equal("è la voce di IC8TST", p.Why("F5+F2"));   // basta un pezzo
    }

    [Fact]
    public void LaSceltaScrittaNellaFinestra()
    {
        var t = new VoiceTarget(MessageSource.General, "", "", Mine) { Station = "IQ8ZZ" };
        Assert.Equal("I messaggi che registri valgono per tutti i contest, solo con la stazione IQ8ZZ.", t.Text("IK0ABC"));
        Assert.Equal("", t.Recorded("F1", _general, null, Wav, _disk.Contains)); _disk.Add(Path.Combine(Mine, "F1.wav")); Assert.Equal(Path.Combine(Mine, "F1.wav"), t.Recorded("F1", _general, null, Wav, _disk.Contains));
    }

    [Fact]
    public void NomeNellElenco()
    {
        Assert.Equal(Path.Combine("stazione_IQ8ZZ", "F1.wav"), StationVoice.Id(Path.Combine(Mine, "F1.wav"), Root)); Assert.Equal("cq.wav", StationVoice.Id(Wav("cq.wav"), Root));
        Assert.Equal("cq.wav", StationVoice.Id(Path.Combine(Path.GetTempPath(), "altrove", "cq.wav"), Root)); Assert.Equal("", StationVoice.Id("", Root));
    }
}
