// YA-CONTEST — GPL-3.0-or-later
// Versione di prova: il profilo vero si legge e basta (anche mentre è in uso), gli invii partono spenti, e con l'altro YA-CONTEST aperto si tace.
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public sealed class TrialProfileTests : IDisposable
{
    static readonly DateTime Now = new(2027, 1, 2, 18, 30, 0, DateTimeKind.Utc);
    static readonly TimeSpan Short = TimeSpan.FromMilliseconds(300);
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-prova1-" + Guid.NewGuid().ToString("N"));
    string Real => Path.Combine(_dir, "vero");
    string Program => Path.Combine(_dir, "YA-CONTEST-PROVA");
    string Mine => TrialProfile.For(Program);
    public TrialProfileTests() { Directory.CreateDirectory(Real); Directory.CreateDirectory(Program); }
    public void Dispose() => Directory.Delete(_dir, true);

    static string Put(string root, string name, string text)
    {
        var f = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar)); Directory.CreateDirectory(Path.GetDirectoryName(f)!);
        File.WriteAllText(f, text); File.SetLastWriteTimeUtc(f, Now.AddDays(-3)); return f;
    }
    static string Get(string root, string name) => File.ReadAllText(Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar)));
    static string Qso(int id) => "{\"Op\":\"add\",\"Q\":{\"Id\":" + id + "}}\n";
    static JsonObject Json(string t) => (JsonObject)JsonNode.Parse(t)!;
    JsonObject Set() => Json(Get(Mine, "impostazioni.json"));

    /// <summary>Il profilo di una 0.9.12: password in chiaro, invii accesi, percorsi dentro e fuori.</summary>
    void Fill()
    {
        Put(Real, "log/CQWW_2026.yalog", Qso(1) + Qso(2) + "{\"Op\":\"add\",\"Q\":{\"Id\":3");   // il terzo QSO lo sta scrivendo adesso
        Put(Real, "log/CQWW_2026.yalog.qtc.json", "[]"); Put(Real, "log/CQWW_2026.lock", ""); Put(Real, "log/CQWW_2026_audio/a.wav", new string('a', 3000));
        Put(Real, "WAV/cq.wav", "cq"); Put(Real, "dati/MASTER.SCP", "IC8TEM"); Put(Real, "modulo-vhf.json", "{\"KstCall\":\"IC8TST\",\"KstPassword\":\"segreta9\",\"KstAutoConnect\":true}");
        Put(Real, "messaggi.json", "{\"Version\":1}");
        var wav = Put(_dir, "altrove/risposta.wav", "ris");
        Put(Real, "impostazioni.json", new JsonObject
        {
            ["GeneralCall"] = "IC8TST", ["RigPort"] = "COM5", ["PttPort"] = "COM6", ["AudioInDevice"] = 3, ["BackupFolder"] = Path.Combine(_dir, "Copie"),
            ["QrzPassword"] = "segreta1", ["ClubLogEnabled"] = true, ["ClubLogAllContests"] = true, ["QrzLogbookUpload"] = true, ["QrzAllContests"] = true, ["N1mmUdp"] = true,
            ["ClusterAutoConnect"] = true, ["AppUpdateAuto"] = true, ["AutoCheckAppUpdates"] = true, ["ScoreUpload"] = true, ["MultiOpEnabled"] = true, ["MultiOpKey"] = "identita",
            ["OnlineScore"] = new JsonObject { ["AllContests"] = true, ["Contests"] = new JsonArray("CQWW"), ["CosbPassword"] = "segreta2", ["Cosb"] = true },
            ["QLog"] = new JsonObject { ["Enabled"] = true, ["DbPath"] = "x" }, ["QsoRoutes"] = new JsonArray(new JsonObject { ["Name"] = "HamConnect", ["Enabled"] = true }),
            ["Voice"] = new JsonObject { ["F1"] = new JsonObject { ["WavPath"] = "cq.wav" }, ["F2"] = new JsonObject { ["WavPath"] = wav } },
            ["LastLogFile"] = Path.Combine(Real, "log", "CQWW_2026.yalog"), ["LastLogSeen"] = true, ["LogBeforePractice"] = Path.Combine(_dir, "altrove", "x.yalog"),
            ["CwWord"] = Path.Combine(Real, "WAV", "cq.wav"), ["RulesAutoUpdate"] = true, ["VoceDiDomani"] = "resta",
        }.ToJsonString());
    }

    /// <summary>Nome, contenuto e data di ogni file: se cambia qualcosa si vede.</summary>
    static string Shot(string root) => string.Join("\n", Directory.GetFileSystemEntries(root, "*", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal)
        .Select(f => $"{f} {(Directory.Exists(f) ? "" : Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))) + File.GetLastWriteTimeUtc(f).Ticks)}"));

    ArrivalResult Copy() { var r = TrialProfile.Stage(Real, Mine, Now, patience: Short); Assert.Equal(ArrivalState.Done, ProfileArrival.Apply(Mine, Now.AddMinutes(1))!.State); return r; }

    // ------------------------------------------------------------------ cartella e profilo
    [Fact]
    public void IlSegnoFaLaProva()
    {
        Assert.False(TrialProfile.IsTrial(Program));
        Put(Program, TrialProfile.MarkFile, "");
        Assert.True(TrialProfile.IsTrial(Program));
        Assert.True(TrialProfile.Inside(Mine, Program));
        Assert.False(TrialProfile.On);   // queste prove non sono la versione di prova
        Assert.NotEqual(VhfLinkServer.DefaultPort, TrialProfile.VhfPort);
    }

    [Fact]
    public void PreparaLaCartellaAncheSeMancaPortable()
    {
        Assert.Null(TrialProfile.Prepare(Program));
        Assert.True(File.Exists(Path.Combine(Program, "portable.txt"))); Assert.True(Directory.Exists(Mine)); Assert.Empty(Directory.GetFiles(Mine));
        Put(Program, "portable.txt", "mio"); Assert.Null(TrialProfile.Prepare(Program)); Assert.Equal("mio", Get(Program, "portable.txt"));
        Put(_dir, "file", "");   // una cartella che non si può creare
        Assert.Contains("non si può scrivere", TrialProfile.Prepare(Path.Combine(_dir, "file")));
    }

    [Fact]
    public void DentroEFuori()
    {
        Assert.True(TrialProfile.Inside(Real, Real)); Assert.True(TrialProfile.Inside(Path.Combine(Real, "log", "x"), Real + Path.DirectorySeparatorChar));
        Assert.False(TrialProfile.Inside(Real + "2", Real)); Assert.False(TrialProfile.Inside(_dir, Real));
        Assert.False(TrialProfile.Inside(Path.Combine(Real, "..", "altro"), Real));
    }

    [Fact]
    public void TrovaIlProfiloSceltoAMano()
    {
        Assert.Null(TrialProfile.Find(Real));
        var portable = Path.Combine(_dir, "YA 0.9"); Put(portable, "profilo/log/a.yalog", Qso(1));
        Assert.Equal(Path.Combine(portable, "profilo"), TrialProfile.Find(portable));
        Put(Real, "impostazioni.json", "{}"); Assert.Equal(Real, TrialProfile.Find(Real));
    }

    // ------------------------------------------------------------------ invii spenti
    [Fact]
    public void ProfiloNuovoConGliInviiSpenti()
    {
        var o = Json(TrialProfile.QuietOnce("{}"));
        Assert.All(new[] { "N1mmUdp", "AppUpdateAuto", "AutoCheckAppUpdates", "ClubLogEnabled", "QrzLogbookUpload", "ClusterAutoConnect", "MultiOpEnabled" }, n => Assert.False((bool)o[n]!));
        Assert.True((bool)o[TrialProfile.QuietKey]!);
        Assert.Null(o["QrzLookup"]); Assert.Null(o["RulesAutoUpdate"]);   // leggere non è mandare
    }

    [Fact]
    public void QuelloRiaccesoRestaAcceso()
    {
        var o = Json(TrialProfile.QuietOnce("{\"clublogenabled\":true,\"QsoRoutes\":null,\"OnlineScore\":null}"));
        Assert.False((bool)o["ClubLogEnabled"]!); Assert.False(o.ContainsKey("clublogenabled"));   // il programma legge senza badare alle maiuscole
        o["ClubLogEnabled"] = true;
        var again = o.ToJsonString();
        Assert.Equal(again, TrialProfile.QuietOnce(again));
    }

    // ------------------------------------------------------------------ copia
    [Fact]
    public void LOriginaleNonSiTocca()
    {
        Fill(); var before = Shot(Real);
        Copy();
        Assert.Equal(before, Shot(Real));
        Assert.False(Directory.Exists(Real + ".arrivo"));
        Assert.Contains("segreta1", Get(Real, "impostazioni.json"));   // di là restano com'erano
    }

    [Fact]
    public void CopiaImpostazioniELog()
    {
        Fill(); var r = Copy();
        Assert.Contains("1 log con 2 QSO", r.Text);
        Assert.Equal(Qso(1) + Qso(2), Get(Mine, "log/CQWW_2026.yalog"));   // la riga a metà resta fuori
        Assert.Equal("cq", Get(Mine, "WAV/cq.wav")); Assert.Equal("ris", Get(Mine, "WAV/risposta.wav")); Assert.Equal("[]", Get(Mine, "log/CQWW_2026.yalog.qtc.json"));
        Assert.False(Directory.Exists(Path.Combine(Mine, "log", "CQWW_2026_audio"))); Assert.Contains(r.Notes, n => n.Contains("registrazioni"));
        var o = Set();
        Assert.Equal("COM5", (string)o["RigPort"]!); Assert.Equal("COM6", (string)o["PttPort"]!); Assert.Equal(3, (int)o["AudioInDevice"]!); Assert.Equal("resta", (string)o["VoceDiDomani"]!);   // è lo stesso PC
        Assert.Equal(Path.Combine(Mine, "log", "CQWW_2026.yalog"), (string)o["LastLogFile"]!);
        Assert.Equal(Path.Combine(Mine, "WAV", "cq.wav"), (string)o["CwWord"]!);
        Assert.Equal("risposta.wav", (string)o["Voice"]!["F2"]!["WavPath"]!);
        Assert.Null(o["BackupFolder"]); Assert.Null(o["LogBeforePractice"]); Assert.Null(o["MultiOpKey"]);
        Assert.True((bool)o["TrialAsked"]!);
        Assert.False(Json(Get(Mine, "messaggi.json")).ContainsKey("KstAutoConnect"));
        // niente, nella copia, guarda ancora nel profilo vero
        Assert.DoesNotContain(JsonValue.Create(Real)!.ToJsonString().Trim('"'), Get(Mine, "impostazioni.json"), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void NellaCopiaGliInviiSonoSpenti()
    {
        Fill(); Copy(); var o = Set();
        Assert.All(new[] { "ClubLogEnabled", "ClubLogAllContests", "QrzLogbookUpload", "QrzAllContests", "N1mmUdp", "ClusterAutoConnect", "AppUpdateAuto", "AutoCheckAppUpdates", "ScoreUpload", "MultiOpEnabled" }, n => Assert.False((bool)o[n]!, n));
        Assert.False((bool)o["OnlineScore"]!["AllContests"]!); Assert.Empty((JsonArray)o["OnlineScore"]!["Contests"]!); Assert.True((bool)o["OnlineScore"]!["Cosb"]!);   // i server scelti restano
        Assert.False((bool)o["QLog"]!["Enabled"]!); Assert.False((bool)o["QsoRoutes"]![0]!["Enabled"]!); Assert.True((bool)o["RulesAutoUpdate"]!);
        Assert.False((bool)Json(Get(Mine, "modulo-vhf.json"))["KstAutoConnect"]!);
    }

    [Fact]
    public void PasswordCifrateNellaCopia()
    {
        Fill(); var r = Copy();
        var text = Get(Mine, "impostazioni.json"); var vhf = Get(Mine, "modulo-vhf.json");
        if (r.Notes.Any(n => n.Contains("non ha cifrato"))) return;   // un sistema che non sa cifrare: lo si è detto
        Assert.DoesNotContain("segreta", text); Assert.DoesNotContain("segreta", vhf);
        var open = Json(SettingsSecrets.For(Mine).Open(text));   // e dalla prova si leggono
        Assert.Equal("segreta1", (string)open["QrzPassword"]!); Assert.Equal("segreta2", (string)open["OnlineScore"]!["CosbPassword"]!);
    }

    [Fact]
    public void CopiaMentreLAltroScrive()
    {
        Fill(); var log = Path.Combine(Real, "log", "CQWW_2026.yalog");
        // come lo tiene aperto il programma in gara
        using var w = new FileStream(log, FileMode.Append, FileAccess.Write, FileShare.Read);
        Assert.Contains("2 QSO", Copy().Text);
        w.Write(System.Text.Encoding.UTF8.GetBytes("}}\n")); w.Flush();   // e può continuare
        Assert.Equal(Qso(1) + Qso(2), Get(Mine, "log/CQWW_2026.yalog"));
    }

    [Fact]
    public async Task ImpostazioniAMetaSiRileggono()
    {
        Fill(); var f = Path.Combine(Real, "impostazioni.json"); var whole = File.ReadAllText(f);
        File.WriteAllText(f, whole[..(whole.Length / 2)]);
        var bad = Assert.Throws<InvalidDataException>(() => TrialProfile.Stage(Real, Mine, Now, patience: Short));
        Assert.Contains("non si legge", bad.Message); Assert.False(Directory.Exists(Mine + ".arrivo"));
        var copy = Task.Run(() => TrialProfile.Stage(Real, Mine, Now, patience: TimeSpan.FromSeconds(20)));
        await Task.Delay(200); File.WriteAllText(f, whole);
        Assert.Contains("1 log", (await copy).Text);
    }

    [Fact]
    public void UnFileAMetaSiDice()
    {
        Fill(); Put(Real, "log/CQWW_2026.yalog.qtc.json", "[{\"a\":");
        var r = Copy();
        Assert.Contains(r.Notes, n => n.Contains("Non copiati (1)") && n.Contains("qtc.json"));
        Assert.False(File.Exists(Path.Combine(Mine, "log", "CQWW_2026.yalog.qtc.json"))); Assert.True(File.Exists(Path.Combine(Mine, "log", "CQWW_2026.yalog")));
    }

    [Fact]
    public void LogFattoInProvaNonSiPerde()
    {
        Fill(); Put(Mine, "log/CQWW_2026.yalog", Qso(7)); Put(Mine, "impostazioni.json", "{\"MultiOpKey\":\"della-prova\"}");
        Copy();
        Assert.Equal(Qso(7), Get(Mine, "log/CQWW_2026_di-questo-PC.yalog")); Assert.Equal(Qso(1) + Qso(2), Get(Mine, "log/CQWW_2026.yalog"));
        Assert.Equal("della-prova", (string)Set()["MultiOpKey"]!);
    }

    [Fact]
    public void IlTestoParlaDellaProva()
    {
        Fill(); TrialProfile.Stage(Real, Mine, Now); var r = ProfileArrival.Apply(Mine, Now.AddMinutes(1))!;
        Assert.True(r.Trial); Assert.DoesNotContain("altro PC", r.Text); Assert.False(File.Exists(Path.Combine(Mine, ProfileArrival.NotesFile)));
    }

    [Fact]
    public void NonCopiaDaSeStessaNeDaUnaCartellaVuota()
    {
        Put(Mine, "impostazioni.json", "{}");
        Assert.Throws<InvalidDataException>(() => TrialProfile.Stage(Mine, Mine, Now, patience: Short));
        Assert.Throws<InvalidDataException>(() => TrialProfile.Stage(Path.Combine(_dir, "niente"), Mine, Now, patience: Short));
        Assert.False(Directory.Exists(Mine + ".arrivo"));
    }

    // ------------------------------------------------------------------ log aperto da fuori
    [Fact]
    public void UnLogVeroSiApreInCopia()
    {
        var f = Put(_dir, "chiavetta/gara.yalog", Qso(1) + Qso(2)); Put(_dir, "chiavetta/gara.yalog.qtc.json", "[]"); Put(_dir, "chiavetta/gara.yalog.multiop.json", "{}");
        var before = Shot(Path.GetDirectoryName(f)!);
        var own = TrialProfile.Log(f, Mine);
        Assert.Equal(Path.Combine(Mine, "log", "gara.yalog"), own); Assert.Equal(Qso(1) + Qso(2), File.ReadAllText(own));
        Assert.True(File.Exists(own + ".qtc.json")); Assert.False(File.Exists(own + ".multiop.json"));
        File.AppendAllText(own, Qso(3));
        Assert.Equal(own, TrialProfile.Log(f, Mine));   // la stessa copia, coi QSO di prova
        Assert.Equal(own, TrialProfile.Log(own, Mine));
        Assert.Equal(before, Shot(Path.GetDirectoryName(f)!));
        File.AppendAllText(f, Qso(9));   // l'originale è andato avanti
        var second = TrialProfile.Log(f, Mine);
        Assert.Equal(Path.Combine(Mine, "log", "gara_2.yalog"), second); Assert.EndsWith(Qso(3), File.ReadAllText(own)); Assert.EndsWith(Qso(9), File.ReadAllText(second));
        var none = Path.Combine(_dir, "chiavetta", "manca.yalog"); Assert.Equal(none, TrialProfile.Log(none, Mine));
    }

    // ------------------------------------------------------------------ l'altro programma
    string Exe(string folder, string name = "YA-CONTEST") => Path.Combine(_dir, folder, name);

    [Fact]
    public void RiconosceLAltroProgramma()
    {
        var o = new OtherVersion(Program); string mine = Path.Combine(Program, "YA-CONTEST"), vhf = Path.Combine(Program, "YA-CONTEST-VHF");
        Assert.False(o.Look(new (int, string?)[] { (1, mine), (2, mine), (3, vhf) }, 1)); Assert.Null(o.Folder);   // un'altra copia della prova e il suo modulo no
        Assert.True(o.Look(new (int, string?)[] { (1, mine), (4, Exe("0.9.12")) }, 1)); Assert.Equal(Path.Combine(_dir, "0.9.12"), o.Folder);
        Assert.False(o.Look(new (int, string?)[] { (1, mine), (5, Exe("0.9.12", "YA-CONTEST-VHF")) }, 1)); Assert.NotNull(o.Folder);   // basta il suo modulo VHF
        Assert.False(o.Look(new (int, string?)[] { (1, mine) }, 1)); Assert.NotNull(o.Folder);   // una volta sola non basta: può star chiudendo le porte
        Assert.False(o.Look(new (int, string?)[] { (1, mine), (6, Exe("0.9.12")) }, 1)); Assert.NotNull(o.Folder);   // si è riaperto
        Assert.False(o.Look(new (int, string?)[] { (1, mine) }, 1));
        Assert.True(o.Look(new (int, string?)[] { (1, mine) }, 1)); Assert.Null(o.Folder);
    }

    [Fact]
    public void CartellaNonLeggibile()
    {
        var start = new OtherVersion(Program);
        Assert.True(start.Look(new (int, string?)[] { (9, null) }, 1)); Assert.Equal("", start.Folder);   // all'avvio, nel dubbio, si sta fermi
        var later = new OtherVersion(Program); later.Look(Array.Empty<(int, string?)>(), 1);
        Assert.False(later.Look(new (int, string?)[] { (9, null) }, 1)); Assert.Null(later.Folder);       // può essere un nostro processo appena nato
        Assert.False(later.Look(new (int, string?)[] { (10, null) }, 1));
        Assert.True(later.Look(new (int, string?)[] { (10, null) }, 1));
        Assert.True(later.Look(new (int, string?)[] { (10, null), (11, Exe("0.9.12")) }, 1)); Assert.Equal(Path.Combine(_dir, "0.9.12"), later.Folder);   // e appena si sa si dice dov'è
    }
}

/// <summary>Con l'altro programma aperto la prova tace. Il blocco vale per tutto il programma: non gira insieme alle altre.</summary>
[Collection("Prova")]
public sealed class TrialHeldTests : IDisposable
{
    public TrialHeldTests() => PracticeLog.Held = true;
    public void Dispose() => PracticeLog.Held = false;

    [Fact]
    public async Task NonTrasmetteENonManda()
    {
        Assert.False(PracticeLog.Active); Assert.True(PracticeLog.Silent);
        Assert.Equal(PracticeLog.HeldNoTx, Assert.Throws<InvalidOperationException>(() => PracticeLog.Check()).Message);
        using var http = Https.Client();
        Assert.Equal(PracticeLog.HeldNotSent, (await Assert.ThrowsAsync<HttpRequestException>(() => http.PostAsync("http://127.0.0.1:9/", new StringContent("x")))).Message);
        Assert.Equal(PracticeLog.HeldNotSent, (await Assert.ThrowsAsync<InvalidOperationException>(() => LotwUploader.UploadAsync("tqsl-che-non-c-e", "Casa", "IC8TST", Array.Empty<YaContest.Core.Model.Qso>()))).Message);
        PracticeLog.Held = false;
        PracticeLog.Check();
    }
}
