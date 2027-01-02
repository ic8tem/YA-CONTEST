// YA-CONTEST — GPL-3.0-or-later
// Più stazioni sullo stesso PC: quale va in uso con un log, che cosa resta se si torna alla 0.9.x, di chi sono i conti e le registrazioni.
using System.Text.Json.Nodes;
using YaContest.App;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using Xunit;

namespace YaContest.Tests;

public class StationBookTests
{
    static StationInfo S(string call, string loc = "JN70CN") => new() { Call = call, Locator = loc, CqZone = 15, ItuZone = 28, Name = "Nome " + call };
    static StationBook Two(out string club)
    {
        var b = new StationBook(); club = b.Add(S("IQ8ZZ", "JN71AA"), S("IC8TST"));
        return b;
    }

    [Fact]
    public void UnaSolaStazione_NienteDiNuovo()
    {
        var b = new StationBook();
        Assert.True(b.IsDefault); Assert.False(b.Many); Assert.Equal("STATION_log.yalog", b.StationLogNow);
        Assert.False(b.Follow(S("IC8TST"))); Assert.True(b.IsDefault);   // il file non nasce
        Assert.Null(b.Match("IC8TST")); Assert.False(b.IsOrphanLog("STATION_log.yalog")); Assert.False(b.IsOrphanLog("STATION_IQ8ZZ_log.yalog"));
        b.LearnVoices(new[] { "cq.wav" }); b.Recorded("cq.wav", "IC8TST"); b.VoicesFit(new[] { "cq.wav" }, "IC8TST");
        Assert.Empty(b.Voices); Assert.Equal("", b.VoiceOf("cq.wav", "IQ8ZZ", false)); Assert.Equal("", b.VoiceFolder("IQ8ZZ"));
    }

    [Fact]
    public void LaPrimaVoceEQuellaCheCEra_EResta()
    {
        var b = Two(out var club);
        Assert.Equal(new[] { "IC8TST", "IQ8ZZ" }, b.InOrder.Select(x => x.Station.Info.Call)); Assert.True(b.Many);
        Assert.Equal("IC8TST", b.Current!.Info.Call); Assert.Equal("IC8TST", b.First);   // aggiungere non mette in uso
        Assert.Equal("STATION_log.yalog", b.StationLogNow); Assert.Equal("STATION_IQ8ZZ_log.yalog", b.Stations[club].StationLog);
        Assert.Equal("STATION_IC8TST-P_log.yalog", b.Stations[b.Add(S("ic8tst/p"), S("x"))].StationLog);
        Assert.Contains("IQ8ZZ", b.CannotUse("iq8zz", null)); Assert.Null(b.CannotUse("IQ8ZZ", club)); Assert.Null(b.CannotUse("II8TST", null));
    }

    [Fact]
    public void DalLogAllaStazione()
    {
        var b = Two(out var club); var first = b.Now;
        Assert.Equal(club, b.Match("iq8zz")); Assert.Equal(first, b.Match("IC8TST")); Assert.Equal(club, b.Match("IQ8ZZ/P")); Assert.Equal(first, b.Match("EA8/IC8TST"));
        Assert.Null(b.Match("II8TST")); Assert.Null(b.Match(""));
        var hill = b.Add(S("IC8TST/P", "JN71BB"), S("x"));
        Assert.Equal(hill, b.Match("IC8TST/P")); Assert.Equal(first, b.Match("IC8TST/8"));
        b.Now = hill; Assert.Equal(hill, b.Match("IC8TST/8")); Assert.Equal(first, b.Match("IC8TST"));   // a parità, quella in uso
        Assert.Equal(club, b.OfStationLog("STATION_IQ8ZZ_log.yalog")); Assert.Equal(first, b.OfStationLog("STATION_log.yalog")); Assert.Null(b.OfStationLog("STATION_II8TST_log.yalog"));
    }

    [Fact]
    public void Togliere_IlSuoLogDiStazioneNonPassaAUnAltra()
    {
        var b = Two(out var club);
        Assert.NotNull(b.CannotRemove(b.Now)); Assert.False(b.Remove(b.Now));
        Assert.True(b.Remove(club)); Assert.False(b.Many); Assert.NotNull(b.CannotRemove(b.Now));
        Assert.True(b.IsOrphanLog("STATION_IQ8ZZ_log.yalog")); Assert.False(b.IsOrphanLog("STATION_log.yalog")); Assert.False(b.IsOrphanLog("STATION_IQ8ZZ_JN71AA_20270102_1000.yalog"));
        club = b.Add(S("IQ8ZZ"), S("x")); Assert.False(b.IsOrphanLog("STATION_IQ8ZZ_log.yalog"));   // rimessa: ritrova il suo
        // anche la prima: il log di sempre resta suo
        var first = b.Now; b.Now = club; Assert.True(b.Remove(first)); Assert.True(b.IsOrphanLog("STATION_log.yalog"));
        Assert.Equal("STATION_log.yalog", b.Stations[b.Add(S("IC8TST"), S("x"))].StationLog);
    }

    [Fact]
    public void NominativoCorretto_StessoLogDiStazione()
    {
        var b = Two(out var club); b.Edit(club, S("IQ8ZY")); b.Edit(b.Now, S("IC8TSU"));
        Assert.Equal("STATION_IQ8ZZ_log.yalog", b.Stations[club].StationLog); Assert.Equal("IC8TSU", b.First); Assert.Equal("STATION_log.yalog", b.StationLogNow);
        Assert.Equal("STATION_IQ8ZZ-2_log.yalog", b.Stations[b.Add(S("IQ8ZZ"), S("x"))].StationLog);   // mai lo stesso file per due
    }

    /// <summary>Con la 0.9.x si lavora sulla stazione in uso: che cosa ha cambiato lei si ritrova, e niente si perde.</summary>
    [Fact]
    public void DopoUnaVersioneVecchia()
    {
        var b = Two(out var club); var first = b.Now;
        Assert.False(b.Follow(S("IC8TST", "JN70AA"))); Assert.Equal("JN70AA", b.Current!.Info.Locator);
        Assert.True(b.Follow(S("IQ8ZZ", "JN71AA"))); Assert.Equal(club, b.Now);
        Assert.True(b.Follow(S("II8TST"))); Assert.Equal(3, b.Stations.Count); Assert.Equal("II8TST", b.Current!.Info.Call);
        Assert.Equal("JN70AA", b.Stations[first].Info.Locator); Assert.False(b.Follow(S("")));
        var one = Two(out club); one.Remove(club); Assert.False(one.Follow(S("IC8TSU"))); Assert.Equal("IC8TSU", Assert.Single(one.Stations).Value.Info.Call);   // una sola: è una correzione
    }

    [Fact]
    public void FileLettoERiletto()
    {
        var b = Two(out var club);
        b.Stations[club].Contests["CQWWCW"] = (JsonObject)JsonNode.Parse("{\"Category\":\"MULTI-OP ALL HIGH\",\"VoceNuova\":1}")!;
        b.LearnVoices(new[] { "cq.wav" });
        var r = StationBook.Parse(b.ToText())!;
        Assert.Equal(b.ToText(), r.ToText()); Assert.Equal("IQ8ZZ", r.Stations[club].Info.Call); Assert.Equal(b.Now, r.Now);
        Assert.Equal(1, (int)r.Stations[club].Contests["CQWWCW"]["VoceNuova"]!);   // dati di una versione più nuova: restano
        Assert.DoesNotContain("\"Many\"", b.ToText());
        Assert.Null(StationBook.Parse("{\"Stations\":")); Assert.Null(StationBook.Parse("null")); Assert.NotNull(StationBook.Parse("{}"));
        Assert.Empty(StationBook.Parse("{\"Stations\":{\"s1\":null},\"Voices\":null}")!.Stations);
    }

    [Theory]
    [InlineData("", "IQ8ZZ", true)] [InlineData("IC8TST", "IC8TST", true)] [InlineData("ic8tst", "IC8TST/P", true)]
    [InlineData("IC8TST", "IQ8ZZ", false)] [InlineData("IC8TST/P", "II8TST", false)]
    public void UnContoDiUnAltroNominativoNonRiceveNiente(string account, string station, bool ok) => Assert.Equal(ok, StationBook.Mine(account, station));

    [Fact]
    public void DiChiEUnaRegistrazione()
    {
        var b = Two(out var club); string Of(string f, string call, bool sure = false) => b.VoiceOf(f, call, sure);
        b.LearnVoices(new[] { "cq.wav", "sub\\Agn.wav", "" });
        Assert.Equal("", Of("CQ.wav", "IC8TST")); Assert.Equal("", Of("cq.wav", "IC8TST/P")); Assert.Equal("IC8TST", Of("cq.wav", "IQ8ZZ")); Assert.Equal("IC8TST", Of("sub/agn.wav", "IQ8ZZ"));
        Assert.Equal("IC8TST", Of("mai-visto.wav", "IQ8ZZ")); Assert.Equal("", Of("mai-visto.wav", "IQ8ZZ", true));   // nel dubbio un file generale non è suo
        b.VoicesFit(new[] { "sub/agn.wav" }, "IQ8ZZ"); Assert.Equal("", Of("sub/agn.wav", "IQ8ZZ")); Assert.Equal("", Of("sub/agn.wav", "IC8TST"));
        b.Recorded("sub/agn.wav", "IC8TST"); Assert.Equal("IC8TST", Of("sub/agn.wav", "IQ8ZZ"));   // rifatta: si riascolta da capo
        b.CopiedVoice("cq.wav", "copia.wav"); b.Now = club; b.LearnVoices(new[] { "copia.wav", "nuovo.wav" });
        Assert.Equal("IC8TST", Of("copia.wav", "IQ8ZZ")); Assert.Equal("IQ8ZZ", Of("nuovo.wav", "IC8TST"));   // scelto adesso, è della stazione in uso
        // rimasta una stazione sola, la voce di quella tolta non diventa sua
        var first = b.Match("IC8TST")!; Assert.True(b.Remove(first)); Assert.Equal("IC8TST", Of("cq.wav", "IQ8ZZ"));
    }

    [Fact]
    public void CartellaDelleRegistrazioni()
    {
        var b = Two(out var club);
        Assert.Equal("", b.VoiceFolder("IC8TST")); Assert.Equal("", b.VoiceFolder("IC8TST/P")); Assert.Equal("stazione_IQ8ZZ", b.VoiceFolder("IQ8ZZ"));
        Assert.Equal("stazione_II8TST", b.VoiceFolder("II8TST")); Assert.Equal("stazione_II8TST", b.VoiceFolder("II8TST/P"));   // nominativo speciale fuori dall'elenco
        b.Edit(club, S("IQ8ZY")); Assert.Equal("stazione_IQ8ZZ", b.VoiceFolder("IQ8ZY"));   // nominativo corretto: le registrazioni si ritrovano
        Assert.Equal("stazione_IC8TST-P", b.Stations[b.Add(S("IC8TST/P"), S("x"))].VoiceFolder); Assert.Equal("stazione_IC8TST-P", b.VoiceFolder("IC8TST/P")); Assert.Equal("", b.VoiceFolder("IC8TST"));
        Assert.DoesNotContain("VoiceFolder", b.ToText());
    }

    /// <summary>Cambiare stazione non tocca i dati di un log già fatto: dentro sono scritti per esteso.</summary>
    [Fact]
    public void IlLogTieneLaStazioneConCuiENato()
    {
        var b = Two(out var club);
        var h = new ContestHeader { Name = "Nome" }.Resolved(b.Current!.Info);
        b.Edit(b.Now, S("IC8TSU", "JN71CC")); b.Now = club;
        var st = new StationInfo(); h.ApplyTo(st, b.Current!.Info);
        Assert.Equal(("IC8TST", "JN70CN", "Nome"), (st.Call, st.Locator, st.Name));
    }

    [Fact]
    public void InRete_StessoLogConUnAltroNominativo()
    {
        LogSummary L(string id, string call) => new(id, call, 5);
        Assert.Contains("IQ8ZZ", LogCheck.OtherCall(L("net", "IC8TST"), L("net", "IQ8ZZ")));
        Assert.Equal("", LogCheck.OtherCall(L("net", "IC8TST"), L("net", "ic8tst"))); Assert.Equal("", LogCheck.OtherCall(L("net", ""), L("net", "IQ8ZZ")));
        Assert.Equal("", LogCheck.OtherCall(L("qui", "IC8TST"), L("net", "IQ8ZZ")));   // lì si chiede, prima di unire
        Assert.Equal("", LogCheck.OtherCall(L("net", "IC8TST"), null));
    }
}
