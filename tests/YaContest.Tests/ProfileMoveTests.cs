// YA-CONTEST — GPL-3.0-or-later
// Profilo su un altro PC: che cosa entra nel file, che cosa resta fuori, file ostili rifiutati, scambio che non perde niente anche se si interrompe.
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using YaContest.Core.Data;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public sealed class ProfileMoveTests : IDisposable
{
    static readonly DateTime Now = new(2027, 1, 2, 18, 30, 0, DateTimeKind.Utc);
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-passa-" + Guid.NewGuid().ToString("N"));
    string Old => Path.Combine(_dir, "vecchio");
    string New => Path.Combine(_dir, "nuovo");
    string Pack => Path.Combine(_dir, "IC8TEM.yaprofilo");
    string Waiting => New + ".arrivo";
    public ProfileMoveTests() => Directory.CreateDirectory(Old);
    public void Dispose() => Directory.Delete(_dir, true);

    static string Put(string root, string name, string text, DateTime? when = null)
    {
        var f = Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar)); Directory.CreateDirectory(Path.GetDirectoryName(f)!);
        File.WriteAllText(f, text); File.SetLastWriteTimeUtc(f, when ?? Now.AddDays(-3)); return f;
    }
    static string Get(string root, string name) => File.ReadAllText(Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar)));
    static bool Has(string root, string name) => File.Exists(Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar)));
    static string Qso(int id) => "{\"Op\":\"add\",\"Q\":{\"Id\":" + id + "}}\n";
    static string Del(int id) => "{\"Op\":\"del\",\"Id\":" + id + "}\n";
    static JsonObject Json(string text) => (JsonObject)JsonNode.Parse(text)!;
    string Zipped(string name) { using var z = ZipFile.OpenRead(Pack); using var r = new StreamReader(z.GetEntry(name)!.Open()); return r.ReadToEnd(); }
    List<string> Names() { using var z = ZipFile.OpenRead(Pack); return z.Entries.Select(e => e.FullName).ToList(); }
    string[] Copies() => Directory.GetDirectories(_dir, "nuovo-prima-*");

    /// <summary>Il profilo del PC vecchio, con di tutto.</summary>
    void Fill()
    {
        Put(Old, "log/CQWWCW_2026.yalog", Qso(1) + Qso(2) + Del(1) + Qso(3) + "{\"Op\":\"add\",\"Q\":{\"Id\":4");   // l'ultima riga è a metà
        Put(Old, "log/CQWWCW_2026.yalog.multiop.json", "{}"); Put(Old, "log/CQWWCW_2026_audio/a.wav", new string('a', 5000));
        Put(Old, "log/statistiche/x/index.html", "x"); Put(Old, "WAV/cq.wav", "cq"); Put(Old, "voce/a.wav", "a"); Put(Old, "dati/MASTER.SCP", "IC8TEM");
        Put(Old, "eccezioni-nominativi.txt", "IQ9ABC I"); Put(Old, "contest/mio.json", "{}"); Put(Old, "sked/uno.json", "[]");
        Put(Old, "impostazioni.buona.json", "{\"QrzPassword\":\"segreta1\"}"); Put(Old, "impostazioni.illeggibile-20260101-000000.json", "segreta1");
        Put(Old, "diagnosi/errori.log", "x"); Put(Old, "dem/N40.tif", "x"); Put(Old, "log/x.lock", ""); Put(Old, "dati/strano.exe", "MZ");
        var outside = Put(_dir, "altrove/risposta.wav", "ris");
        Put(Old, "impostazioni.json", new JsonObject
        {
            ["GeneralCall"] = "IC8TEM", ["RigType"] = "hamlib", ["RigPort"] = "COM5", ["PttMethod"] = "rts", ["PttPort"] = "COM6", ["CwKeyer"] = "dtr", ["CwPort"] = "", ["RttyTx"] = "fsk-uart", ["RttyFskPort"] = "/dev/ttyUSB1",
            ["AudioInDevice"] = 3, ["DenoiseOutDevice"] = "Cuffie", ["BackupFolder"] = "D:\\Copie", ["HamlibPath"] = "C:\\hamlib\\libhamlib-4.dll", ["PanX"] = 4000,
            ["QrzUser"] = "IC8TEM", ["QrzPassword"] = "segreta1", ["QrzOperators"] = new JsonArray(new JsonObject { ["Call"] = "IK8AAA", ["LogbookKey"] = "segreta2" }),
            ["OnlineScore"] = new JsonObject { ["CosbPassword"] = "segreta3", ["CustomUrls"] = new JsonArray("https://ok.example/post", "https://u:segreta4@altro.example/p?key=segreta5") },
            ["Station"] = new JsonObject { ["Email"] = "io@example.org", ["Address"] = "Via Roma 1" }, ["ClubLogEmail"] = "io@example.org", ["RemoteHost"] = "10.0.0.5",
            ["MultiOpKey"] = "identita1", ["MultiOpSecret"] = "identita2", ["MultiOpEnabled"] = true, ["MultiOpTrusted"] = new JsonArray(new JsonObject { ["PublicKey"] = "identita3" }),
            ["Macros"] = new JsonObject { ["CW.F1"] = "CQ TEST * *" }, ["LastLogFile"] = Path.Combine(Old, "log", "CQWWCW_2026.yalog"), ["LastLogSeen"] = true,
            ["Voice"] = new JsonObject { ["F1"] = new JsonObject { ["WavPath"] = "cq.wav" }, ["F2"] = new JsonObject { ["WavPath"] = outside }, ["F3"] = new JsonObject { ["WavPath"] = "sub\\tre.wav" } },
            ["Rotors"] = new JsonArray(new JsonObject { ["Name"] = "144", ["Port"] = "COM9", ["Host"] = "127.0.0.1:12000" }), ["StationBands"] = new JsonObject { ["VECCHIO"] = new JsonArray("20") },
            ["Guide"] = new JsonObject { ["Pending"] = false, ["Proved"] = new JsonArray("Audio") }, ["VoceDiDomani"] = "resta",
        }.ToJsonString());
        Put(Old, "modulo-vhf.json", "{\"KstCall\":\"IC8TEM\",\"KstPassword\":\"segreta6\",\"OpenSkyClientSecret\":\"segreta7\",\"LiveTropoDir\":\"C:\\\\LT\",\"X\":5,\"KstRoom\":2}");
    }
    ProfileSummary Save(bool secrets = false, bool recordings = false, string program = "0.9.12") => new ProfileExport(Old, program, secrets, recordings).Write(Pack, Now);
    ArrivalResult? Take(DateTime? at = null) { ProfileImport.Stage(Pack, New, "0.9.12", Now); return ProfileArrival.Apply(New, at ?? Now.AddMinutes(1)); }

    // ------------------------------------------------------------------ il file
    [Fact]
    public void RiepilogoEContenuto()
    {
        Fill();
        var p = new ProfileExport(Old, "0.9.12");
        Assert.Equal((1, 2, 3), (p.Summary.Logs, p.Summary.Qsos, p.Summary.Voices));   // 3 aggiunti, 1 tolto; cq, risposta e la lettera
        Assert.Equal(5000, p.RecordingsHere); Assert.Equal(0, p.Summary.Recordings);
        Assert.Equal(new[] { "dati/strano.exe" }, p.Left);
        var s = p.Write(Pack, Now);
        Assert.Equal((1, 2, p.Summary.Files), (s.Logs, s.Qsos, s.Files)); Assert.False(s.Secrets); Assert.False(s.Newer); Assert.Equal(Now, s.CreatedUtc);
        var n = Names();
        foreach (var x in new[] { "impostazioni.json", "modulo-vhf.json", "log/CQWWCW_2026.yalog", "log/CQWWCW_2026.yalog.multiop.json", "WAV/cq.wav", "WAV/risposta.wav", "voce/a.wav", "dati/MASTER.SCP", "eccezioni-nominativi.txt", "contest/mio.json", "sked/uno.json" }) Assert.Contains(x, n);
        Assert.DoesNotContain(n, x => x.Contains("buona") || x.Contains("illeggibile") || x.Contains("diagnosi") || x.Contains("statistiche") || x.Contains("_audio") || x.EndsWith(".lock") || x.EndsWith(".exe") || x.StartsWith("dem"));
        Assert.EndsWith(Qso(3), Zipped("log/CQWWCW_2026.yalog"));   // la riga a metà resta fuori
        Assert.False(File.Exists(Pack + ".tmp"));
        Save(recordings: true); Assert.Contains("log/CQWWCW_2026_audio/a.wav", Names());
    }

    [Fact]
    public void SegretiFuori_SalvoSceltaContraria_LIdentitaMai()
    {
        Fill(); Save();
        var all = string.Join("\n", Names().Where(n => n.EndsWith(".json")).Select(Zipped));
        Assert.DoesNotContain("segreta", all); Assert.DoesNotContain("identita", all);
        Assert.Contains("io@example.org", all); Assert.Contains("10.0.0.5", all); Assert.Contains("https://altro.example/p", all); Assert.Contains("https://ok.example/post", all);
        Save(secrets: true);
        all = string.Join("\n", Names().Where(n => n.EndsWith(".json")).Select(Zipped));
        for (int i = 1; i <= 7; i++) Assert.Contains("segreta" + i, all);
        Assert.DoesNotContain("identita", all);
    }

    /// <summary>Sul disco password e chiavi sono cifrate per quel PC: nel file vanno in chiaro se lo si chiede, mai le cifre; la chiave di rete di qui resta.</summary>
    [Fact]
    public void PasswordCifrateSulDisco()
    {
        Fill();
        foreach (var n in new[] { "impostazioni.json", "modulo-vhf.json" }) Put(Old, n, SettingsSecrets.For(Old).Seal(Get(Old, n)));
        Assert.DoesNotContain("segreta1", Get(Old, "impostazioni.json"));
        Save();
        var all = string.Join("\n", Names().Where(n => n.EndsWith(".json")).Select(Zipped));
        Assert.DoesNotContain("segreta", all); Assert.DoesNotContain("\"" + SettingsSecrets.Mark, all);
        Save(secrets: true);
        Assert.Equal("segreta1", (string)Json(Zipped("impostazioni.json"))["QrzPassword"]!); Assert.Equal("segreta6", (string)Json(Zipped("modulo-vhf.json"))["KstPassword"]!);
        // questo PC aveva già la sua chiave, cifrata
        Put(New, "impostazioni.json", SettingsSecrets.For(New).Seal("{\"MultiOpKey\":\"mia\",\"QrzPassword\":\"vecchia\"}"));
        Assert.Equal(ArrivalState.Done, Take()!.State);
        var j = Json(SettingsSecrets.For(New).Open(Get(New, "impostazioni.json")));
        Assert.Equal("mia", (string)j["MultiOpKey"]!); Assert.Equal("segreta1", (string)j["QrzPassword"]!);
        Assert.DoesNotContain("CifraQrzPassword", ProfileSettings.ForThisPc("{\"QrzPassword\":\"\",\"CifraQrzPassword\":\"w1:AAAA\"}", true, New, _ => false, new List<string>()));
    }

    /// <summary>messaggi.json passa: i file di voce entrano, le cartelle scelte da altri no.</summary>
    [Fact]
    public void MessaggiDeiContestEProfili()
    {
        Fill(); var wav = Put(_dir, "altrove/f2.wav", "x"); Put(Old, "WAV/IK8AAA/a.wav", "a");
        Put(Old, "messaggi.json", new JsonObject
        {
            ["Contests"] = new JsonObject { ["CQWWSSB"] = new JsonObject { ["Voice"] = new JsonObject { ["F2"] = new JsonObject { ["WavPath"] = wav } } } },
            ["Operators"] = new JsonObject { ["IK8AAA"] = new JsonObject { ["VoiceFolder"] = "IK8AAA" }, ["IK8BBB"] = new JsonObject { ["VoiceFolder"] = "C:\\voci" } },
        }.ToJsonString());
        Save(); var r = Take()!;
        var j = Json(Get(New, "messaggi.json"));
        Assert.Equal("f2.wav", (string)j["Contests"]!["CQWWSSB"]!["Voice"]!["F2"]!["WavPath"]!); Assert.True(Has(New, "WAV/f2.wav")); Assert.True(Has(New, "WAV/IK8AAA/a.wav"));
        Assert.Equal("IK8AAA", (string)j["Operators"]!["IK8AAA"]!["VoiceFolder"]!); Assert.False(((JsonObject)j["Operators"]!["IK8BBB"]!).ContainsKey("VoiceFolder"));
        Assert.Contains(r.Notes, n => n.StartsWith("Cartella con la voce di un operatore"));
    }

    /// <summary>L'elenco delle stazioni passa intero: nominativi, locatori, log di stazione, dati dei contest e di chi sono le voci.</summary>
    [Fact]
    public void ElencoDelleStazioni()
    {
        Fill(); var b = new StationBook(); var id = b.Add(new StationInfo { Call = "IQ8ZZ", Locator = "JN71AA", Address = "Via Prova 1", Email = "sezione@example.org" }, new StationInfo { Call = "IC8TST", Locator = "JN70CN" });
        b.Stations[id].Contests["CQWWCW"] = new JsonObject { ["Category"] = "MULTI-OP ALL HIGH" }; b.LearnVoices(new[] { "cq.wav" });
        Put(Old, "stazioni.json", b.ToText()); Put(Old, "stazioni.buona.json", "{}"); Put(Old, "log/STATION_IQ8ZZ_log.yalog", Qso(1));
        Save(); Assert.DoesNotContain("stazioni.buona.json", Names());
        Assert.Equal(ArrivalState.Done, Take()!.State);
        Assert.True(JsonNode.DeepEquals(Json(b.ToText()), Json(Get(New, "stazioni.json")))); Assert.True(Has(New, "log/STATION_IQ8ZZ_log.yalog"));
    }

    [Theory]
    [InlineData("QrzPassword", true)] [InlineData("LogbookKey", true)] [InlineData("RemoteKey", true)] [InlineData("KstPassword", true)] [InlineData("OpenSkyClientSecret", true)]
    [InlineData("RigPwd", true)] [InlineData("WebPass", true)] [InlineData("ApiToken", true)]
    [InlineData("QrzUser", false)] [InlineData("ClubLogEmail", false)] [InlineData("Address", false)] [InlineData("RemoteHost", false)] [InlineData("RemoteFingerprint", false)] [InlineData("RigPort", false)] [InlineData("NorthPassing", false)]
    public void NomiSegreti(string name, bool secret) => Assert.Equal(secret, ProfileSettings.IsSecret(name));

    /// <summary>Le voci di oggi con un nome da password devono restare fuori dal file: se ne nasce una nuova che sfugge, questa prova lo dice.</summary>
    [Fact]
    public void TutteLePasswordDelleImpostazioni()
    {
        var root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "YaContest.sln"))) root = Path.GetDirectoryName(root)!;
        var names = new[] { "src/YaContest.App/Settings.cs", "src/YaContest.Vhf/VhfSettings.cs", "src/YaContest.Core/Net/ScoreUploader.cs" }.SelectMany(f =>
            System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(Path.Combine(root, f)), @"public string (\w*(?:[Pp]ass|Pwd|Secret|Token|Credential)\w*|\w*Key) \{ get; set; \}").Select(m => m.Groups[1].Value)).Distinct().ToList();
        Assert.Contains("QrzPassword", names); Assert.Contains("AirplanesLiveKey", names);
        Assert.All(names, n => Assert.True(ProfileSettings.IsSecret(n) || ProfileSettings.Identity.Contains(n), n));
    }

    // ------------------------------------------------------------------ arrivo
    [Fact]
    public void SulPcNuovo_PortePercorsiEAudioDaRiscegliere()
    {
        Fill(); Save(); var r = Take();
        Assert.Equal(ArrivalState.Done, r!.State); Assert.Equal("", r.Copy); Assert.False(Directory.Exists(Waiting));
        var j = Json(Get(New, "impostazioni.json"));
        foreach (var n in new[] { "RigPort", "PttPort", "RttyFskPort", "AudioInDevice", "DenoiseOutDevice", "BackupFolder", "HamlibPath", "PanX", "PttMethod", "CwKeyer", "RttyTx", "MultiOpKey", "MultiOpEnabled", "QrzPassword" }) Assert.False(j.ContainsKey(n), n);
        Assert.Equal("hamlib", (string)j["RigType"]!); Assert.Equal("resta", (string)j["VoceDiDomani"]!); Assert.Equal("CQ TEST * *", (string)j["Macros"]!["CW.F1"]!);
        Assert.False(((JsonObject)j["Rotors"]![0]!).ContainsKey("Port")); Assert.Equal("127.0.0.1:12000", (string)j["Rotors"]![0]!["Host"]!);
        Assert.Equal(Path.Combine(New, "log", "CQWWCW_2026.yalog"), (string)j["LastLogFile"]!); Assert.True(File.Exists((string)j["LastLogFile"]!));
        Assert.Equal(("cq.wav", "risposta.wav", "sub/tre.wav"), ((string)j["Voice"]!["F1"]!["WavPath"]!, (string)j["Voice"]!["F2"]!["WavPath"]!, (string)j["Voice"]!["F3"]!["WavPath"]!));
        var g = j["Guide"].Deserialize<SetupGuideProgress>()!;
        Assert.True(SetupGuide.ShowAtStart(g, true, false, false)); Assert.Equal(GuideStep.Radio, g.Current); Assert.Empty(g.Proved);
        var v = Json(Get(New, "modulo-vhf.json")); Assert.False(v.ContainsKey("LiveTropoDir")); Assert.False(v.ContainsKey("X")); Assert.Equal(2, (int)v["KstRoom"]!);
        Assert.Contains("Porta della radio: era COM5", r.Notes); Assert.Contains("PTT: era RTS", r.Notes); Assert.Contains("Cartella di copia: era D:\\Copie", r.Notes);
        Assert.Contains(r.Notes, n => n.StartsWith("Da riscrivere") && n.Contains("QRZ.com (password)") && n.Contains("ON4KST (password)"));
        Assert.Contains("COM5", Get(New, ProfileArrival.NotesFile));
        Assert.Equal(Now.AddDays(-3), File.GetLastWriteTimeUtc(Path.Combine(New, "log", "CQWWCW_2026.yalog")), TimeSpan.FromSeconds(3));
    }

    /// <summary>PTT e CW senza una porta propria usano quella dell'altro: se ne manca una, nessuna linea deve finire da sola sulla porta del CAT.</summary>
    [Theory]
    [InlineData("{\"RigPort\":\"COM5\",\"PttMethod\":\"rts\",\"PttPort\":\"\",\"CwKeyer\":\"dtr\",\"RttyTx\":\"fsk-dtr\"}", 3)]   // erano già su quella del CAT
    [InlineData("{\"PttMethod\":\"rts\",\"PttPort\":\"COM6\",\"CwKeyer\":\"dtr\",\"CwPort\":\"\",\"RttyTx\":\"fsk-dtr\"}", 0)]
    [InlineData("{\"PttMethod\":\"rts\",\"PttPort\":\"\",\"CwKeyer\":\"dtr\",\"CwPort\":\"COM6\"}", 0)]
    [InlineData("{\"PttMethod\":\"cat\",\"CwKeyer\":\"winkeyer\",\"CwPort\":\"COM6\",\"RttyTx\":\"afsk\"}", 3)]
    public void LineeSenzaPorta(string json, int left)
    {
        var j = Json(ProfileSettings.ForThisPc(json, true, New, _ => false, new List<string>()));
        Assert.Equal(left, new[] { "PttMethod", "CwKeyer", "RttyTx" }.Count(j.ContainsKey));
    }

    /// <summary>Un file fatto apposta: niente librerie, programmi o cartelle scelti da altri, neanche scritti con altre maiuscole.</summary>
    [Fact]
    public void ImpostazioniOstili()
    {
        var notes = new List<string>();
        var j = Json(ProfileSettings.ForThisPc("""
            {"hamlibpath":"\\\\male\\x.dll","ExtIoDll":"x.dll","LotwTqslPath":"/tmp/x","QLog":{"DBPATH":"C:\\a"},"multiopkey":"altrui","LastLogFile":"{profilo}/log/../../x.yalog",
             "Voice":{"F1":{"WavPath":"../../x.wav"},"F2":{"WavPath":"\\\\male\\x.wav"},"F3":{"WavPath":"C:x.wav"}},"Guide":7}
            """, true, New, _ => true, notes));
        Assert.Equal(new[] { "Guide", "QLog", "Voice" }, j.Select(p => p.Key).OrderBy(x => x));
        Assert.Empty((JsonObject)j["QLog"]!); Assert.All((JsonObject)j["Voice"]!, p => Assert.Empty((JsonObject)p.Value!));
        Assert.Throws<InvalidDataException>(() => ProfileSettings.ForThisPc("{\"RigPort\":\"COM1\",\"RigPort\":\"COM2\"}", true, New, _ => true, notes));
        Assert.Throws<InvalidDataException>(() => ProfileSettings.ForThisPc("[]", true, New, _ => true, notes));
    }

    [Fact]
    public void ProfiloGiaPresente_SiMetteDaParteEILogSiTengonoTutti()
    {
        Fill(); Put(Old, "log/UGUALE.yalog", Qso(1)); Save();
        Put(New, "log/CQWWCW_2026.yalog", Qso(7)); Put(New, "log/CQWWCW_2026.yalog.qtc.json", "qtc"); Put(New, "log/CQWWCW_2026_audio/mio.wav", "m");
        Put(New, "log/UGUALE.yalog", Qso(1)); Put(New, "log/SOLOQUI.yalog", Qso(1)); Put(New, "dem/N41.tif", "t"); Put(New, "diagnosi/errori.log", "e"); Put(New, "WAV/cq.wav", "mio cq"); Put(New, "WAV/mio.wav", "mio");
        Put(New, "impostazioni.json", "{\"RigPort\":\"COM3\",\"MultiOpKey\":\"mia\",\"MultiOpEnabled\":true,\"StationBands\":{\"NUOVO\":[\"2\"]}}");
        var r = Take()!;
        Assert.Equal(ArrivalState.Done, r.State);
        Assert.StartsWith(Qso(1), Get(New, "log/CQWWCW_2026.yalog")); Assert.Equal(Qso(7), Get(New, "log/CQWWCW_2026_di-questo-PC.yalog"));
        Assert.Equal("qtc", Get(New, "log/CQWWCW_2026_di-questo-PC.yalog.qtc.json")); Assert.Equal("m", Get(New, "log/CQWWCW_2026_di-questo-PC_audio/mio.wav"));
        Assert.True(Has(New, "log/SOLOQUI.yalog")); Assert.False(Has(New, "log/UGUALE_di-questo-PC.yalog")); Assert.Equal("cq", Get(New, "WAV/cq.wav")); Assert.True(Has(New, "WAV/mio.wav")); Assert.True(Has(New, "dem/N41.tif"));
        var j = Json(Get(New, "impostazioni.json"));
        Assert.Equal("mia", (string)j["MultiOpKey"]!); Assert.True((bool)j["MultiOpEnabled"]!); Assert.False(j.ContainsKey("RigPort")); Assert.Equal(2, ((JsonObject)j["StationBands"]!).Count);
        // quello di prima c'è ancora, com'era
        Assert.Equal(Copies().Single(), r.Copy); Assert.Equal(Qso(7), Get(r.Copy, "log/CQWWCW_2026.yalog")); Assert.Equal("mio cq", Get(r.Copy, "WAV/cq.wav")); Assert.Contains("COM3", Get(r.Copy, "impostazioni.json")); Assert.True(Has(r.Copy, "diagnosi/errori.log"));
        Assert.Contains("_di-questo-PC", r.Text);
        Assert.Null(ProfileArrival.Apply(New, Now));   // una volta sola
        // una seconda volta: il log di qui è già stato rinominato, e resta
        Put(New, "log/CQWWCW_2026.yalog", Qso(9)); Take(Now.AddMinutes(5));
        Assert.Equal(Qso(7), Get(New, "log/CQWWCW_2026_di-questo-PC.yalog")); Assert.Equal(Qso(9), Get(New, "log/CQWWCW_2026_di-questo-PC-2.yalog")); Assert.Equal(2, Copies().Length);
    }

    [Fact]
    public void PreparareNonToccaIlProfilo_EAnnullareToglieSoloLAttesa()
    {
        Fill(); Save(); Put(New, "impostazioni.json", "{\"A\":1}");
        ProfileImport.Stage(Pack, New, "0.9.12", Now);
        Assert.True(ProfileArrival.IsWaiting(New)); Assert.Equal("{\"A\":1}", Get(New, "impostazioni.json")); Assert.Single(Directory.GetFileSystemEntries(New));
        Assert.True(ProfileArrival.Cancel(New)); Assert.False(Directory.Exists(Waiting)); Assert.Null(ProfileArrival.Apply(New, Now)); Assert.Equal("{\"A\":1}", Get(New, "impostazioni.json"));
    }

    [Fact]
    public void InterrottoAMeta()
    {
        Fill(); Save(); Put(New, "impostazioni.json", "{\"A\":1}"); Put(New, "log/MIO.yalog", Qso(1));
        // 1. corrente mancata mentre si preparava: manca il foglio, vale il profilo di prima
        ProfileImport.Stage(Pack, New, "0.9.12", Now); File.Delete(Path.Combine(Waiting, "arrivo.json"));
        Assert.Null(ProfileArrival.Apply(New, Now)); Assert.Equal("{\"A\":1}", Get(New, "impostazioni.json")); Assert.False(Directory.Exists(Waiting));
        // 2. mancata fra i due cambi di nome: la volta dopo si finisce, e non si può più annullare
        ProfileImport.Stage(Pack, New, "0.9.12", Now);
        var copy = New + "-prima-prova"; var note = Path.Combine(Waiting, "arrivo.json"); var n = Json(File.ReadAllText(note)); n["Copy"] = copy; File.WriteAllText(note, n.ToJsonString());
        File.Copy(Path.Combine(New, "log", "MIO.yalog"), Path.Combine(Waiting, "profilo", "log", "MIO.yalog")); Directory.Move(New, copy);
        Assert.False(ProfileArrival.Cancel(New));
        var r = ProfileArrival.Apply(New, Now)!;
        Assert.Equal((ArrivalState.Done, copy), (r.State, r.Copy)); Assert.True(Has(New, "log/MIO.yalog")); Assert.True(Has(New, "log/CQWWCW_2026.yalog")); Assert.Equal("{\"A\":1}", Get(copy, "impostazioni.json"));
        // 3. mancata dopo lo scambio, prima delle pulizie
        ProfileImport.Stage(Pack, New, "0.9.12", Now); Directory.Delete(Path.Combine(Waiting, "profilo"), true);
        Assert.Equal(ArrivalState.Done, ProfileArrival.Apply(New, Now)!.State); Assert.True(Has(New, "log/MIO.yalog")); Assert.False(Directory.Exists(Waiting));
    }

    [Fact]
    public void StessoLogConAltreMaiuscole()
    {
        Fill(); Save(); Put(New, "log/cqwwcw_2026.yalog", Qso(7));
        Assert.Equal(ArrivalState.Done, Take()!.State);
        Assert.StartsWith(Qso(1), Get(New, "log/CQWWCW_2026.yalog")); Assert.Equal(Qso(7), Get(New, "log/cqwwcw_2026_di-questo-PC.yalog"));
    }

    /// <summary>Con uno scambio già a metà non se ne prepara un altro sopra: quello va finito.</summary>
    [Fact]
    public void NienteSecondoProfiloSopraUnoAMeta()
    {
        Fill(); Save(); Put(New, "impostazioni.json", "{}"); ProfileImport.Stage(Pack, New, "0.9.12", Now);
        var copy = New + "-prima-prova"; Directory.CreateDirectory(copy);
        var note = Path.Combine(Waiting, "arrivo.json"); var n = Json(File.ReadAllText(note)); n["Copy"] = copy; File.WriteAllText(note, n.ToJsonString());
        Assert.Throws<IOException>(() => ProfileImport.Stage(Pack, New, "0.9.12", Now));
        Assert.True(ProfileArrival.IsWaiting(New)); Assert.True(Has(Waiting, "profilo/log/CQWWCW_2026.yalog"));
    }

    [Fact]
    public void AspettaSeSiStaLavorando()
    {
        Fill(); Save(); Put(New, "log/GARA.yalog", Qso(1)); ProfileImport.Stage(Pack, New, "0.9.12", Now);
        using (LogLock.TryTake(Path.Combine(New, "log", "GARA.yalog"), out _)) Assert.Equal(ArrivalState.Waiting, ProfileArrival.Apply(New, Now)!.State);
        Put(New, "log/GARA.yalog", Qso(1) + Qso(2), Now.AddMinutes(20));
        Assert.Equal(ArrivalState.Waiting, ProfileArrival.Apply(New, Now.AddMinutes(40))!.State); Assert.Empty(Copies());
        Assert.Equal(ArrivalState.Done, ProfileArrival.Apply(New, Now.AddHours(2))!.State);
        Assert.Equal(Qso(1) + Qso(2), Get(New, "log/GARA.yalog"));   // anche i QSO fatti dopo la preparazione
    }

    [Fact]
    public void QuandoNo()
    {
        Assert.Null(ProfileArrival.Hold(false, false, false));
        Assert.Contains("trasmettendo", ProfileArrival.Hold(true, true, false)); Assert.Contains("contest in corso", ProfileArrival.Hold(true, false, false)); Assert.Contains("altra copia", ProfileArrival.Hold(false, false, true));
    }

    // ------------------------------------------------------------------ file ostili o rovinati
    [Theory]
    [InlineData("log/CQWW.yalog", true)] [InlineData("WAV/sub/a.wav", true)] [InlineData("cty.dat", true)]
    [InlineData("../x.txt", false)] [InlineData("log/../../x.txt", false)] [InlineData("/etc/passwd", false)] [InlineData("C:/x.txt", false)] [InlineData("log\\x.yalog", false)] [InlineData("log//x", false)]
    [InlineData("log/", false)] [InlineData("log", false)] [InlineData("log/x.yalog:flusso", false)] [InlineData("log/x.", false)] [InlineData("log/NUL.txt", false)] [InlineData("dati/com1", false)]
    [InlineData("dati/x.DLL", false)] [InlineData("dati/x.so.4", false)] [InlineData("lingue/avvia.sh", false)] [InlineData("portable.txt", false)] [InlineData("impostazioni.buona.json", false)] [InlineData("dem/x.tif", false)] [InlineData("altro/x.txt", false)] [InlineData("log/a\nb", false)]
    public void NomiAmmessi(string name, bool ok) => Assert.Equal(ok, ProfileNames.Ok(name));

    /// <summary>Un archivio scritto a mano. <paramref name="tell"/>: che cosa dichiara l'elenco per ogni file.</summary>
    void Forge(IEnumerable<(string Name, string Text)> files, Func<string, byte[], object?>? tell = null, int attributes = 0, int format = 1, string program = "0.9.12")
    {
        File.Delete(Pack);
        using var z = ZipFile.Open(Pack, ZipArchiveMode.Create); var list = new List<object>();
        foreach (var (name, text) in files)
        {
            var b = Encoding.UTF8.GetBytes(text); var e = z.CreateEntry(name); e.ExternalAttributes = attributes;
            using (var s = e.Open()) s.Write(b);
            if ((tell ?? ((n, d) => new { Name = n, Size = d.Length, Sha256 = Convert.ToHexString(SHA256.HashData(d)) }))(name, b) is { } o) list.Add(o);
        }
        using var m = z.CreateEntry("passaggio.json").Open();
        JsonSerializer.Serialize(m, new { Format = format, Program = program, CreatedUtc = Now, Files = list });
    }
    void Refused(string why)
    {
        Put(New, "impostazioni.json", "{\"A\":1}");
        Assert.Contains(why, Assert.Throws<InvalidDataException>(() => ProfileImport.Inspect(Pack, "0.9.12")).Message);
        Assert.Throws<InvalidDataException>(() => ProfileImport.Stage(Pack, New, "0.9.12", Now));
        Assert.False(Directory.Exists(Waiting)); Assert.Single(Directory.GetFileSystemEntries(New)); Assert.False(File.Exists(Path.Combine(_dir, "x.txt")));
    }

    [Fact]
    public void ArchiviOstiliRifiutatiInteri()
    {
        Forge(new[] { ("dati/a.txt", "a") }); Assert.Equal(1, ProfileImport.Inspect(Pack, "0.9.12").Files);   // quello buono passa
        Forge(new[] { ("dati/a.txt", "a"), ("../x.txt", "x") }); Refused("nome non ammesso");
        Forge(new[] { ("dati/a.exe", "a") }); Refused("nome non ammesso");
        Forge(new[] { ("dati/a.txt", "/etc/passwd") }, attributes: unchecked((int)0xA1FF0000)); Refused("collegamento");
        Forge(new[] { ("dati/a.txt", "a"), ("dati/A.txt", "b") }); Refused("due volte");
        Forge(new[] { ("dati/a.txt", "a") }, (_, _) => null); Refused("non è come dice l'elenco");
        Forge(new[] { ("dati/a.txt", "aaa") }, (n, _) => new { Name = n, Size = 1, Sha256 = "" }); Refused("non è come dice l'elenco");
        Forge(new[] { ("dati/a.txt", "aaa") }, (n, d) => new { Name = n, Size = d.Length, Sha256 = "00" }); Refused("è cambiato o incompleto");
        Forge(new[] { ("impostazioni.json", "{\"A\":1,\"A\":2}") }); Assert.Throws<InvalidDataException>(() => ProfileImport.Stage(Pack, New, "0.9.12", Now)); Assert.False(Directory.Exists(Waiting));
        File.WriteAllText(Pack, "non sono uno zip"); Refused("non si apre");
        using (var z = ZipFile.Open(Pack + "2", ZipArchiveMode.Create)) z.CreateEntry("dati/a.txt"); File.Move(Pack + "2", Pack, true); Refused("manca l'elenco");
    }

    [Fact]
    public void FileTroncato()
    {
        Fill(); Save();
        var b = File.ReadAllBytes(Pack); File.WriteAllBytes(Pack, b[..(b.Length / 2)]);
        Refused("rovinato");
    }

    [Fact]
    public void FattoDaUnaVersionePiuNuova()
    {
        Fill();
        var s = Save(program: "1.0.0");
        Assert.False(s.Newer);   // riletto da chi l'ha scritto
        s = ProfileImport.Inspect(Pack, "0.9.12");
        Assert.True(s.Newer); Assert.Contains("1.0.0, più nuovo di questo (0.9.12)", s.NewerText("0.9.12"));
        Forge(new[] { ("dati/a.txt", "a") }, format: 2); Assert.True(ProfileImport.Inspect(Pack, "0.9.12").Newer);
        Assert.False(ProfileImport.IsNewer("0.9.12", "0.9.12")); Assert.False(ProfileImport.IsNewer("0.9.9", "0.9.12")); Assert.True(ProfileImport.IsNewer("1.0.0-prova", "0.9.12")); Assert.False(ProfileImport.IsNewer("boh", "0.9.12"));
    }

    [Fact]
    public void NomiDiLinuxCheWindowsNonAccetta()
    {
        Assert.Equal("log/a-b-c.yalog", ProfileNames.Clean("log/a:b?c.yalog")); Assert.Equal("dati/_con.txt", ProfileNames.Clean("dati/con.txt")); Assert.Equal("dati/x", ProfileNames.Clean("dati/x. "));
        Assert.StartsWith("YA-CONTEST_IC8TEM-P_20270102", ProfileExport.FileNameFor("IC8TEM/P", Now));
    }
}
