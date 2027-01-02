using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using YaContest.Core.Data;
using YaContest.Core.Diag;
using Xunit;

namespace YaContest.Tests;

/// <summary>Password e chiavi cifrate nel file delle impostazioni: passaggio dalla 0.9.x e ritorno, altro PC, sistema che non cifra. Solo valori finti.</summary>
public class SettingsSecretsTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "yac_pwd_" + Guid.NewGuid().ToString("N"));
    string F => Path.Combine(_dir, "impostazioni.json");
    public SettingsSecretsTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, true);

    /// <summary>Un sistema finto: ogni PC apre solo le sue cifre, e come DPAPI non dà mai due volte la stessa.</summary>
    sealed class Fake : ISecretProtector
    {
        readonly string _pc; static int _n;
        public Fake(string pc) => _pc = pc;
        public bool Off, Liar;
        public SecretGuard Guard => SecretGuard.Windows;
        public string? Protect(string plain) => Off ? null : "t1:" + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{(Liar ? "?" : _pc)}|{Interlocked.Increment(ref _n)}|{plain}"));
        public string? Unprotect(string e)
        {
            if (!e.StartsWith("t1:", StringComparison.Ordinal)) return null;
            var t = Encoding.UTF8.GetString(Convert.FromBase64String(e[3..])).Split('|', 3);
            return t[0] == _pc ? t[2] : null;
        }
    }
    static SettingsSecrets On(string pc) => new(new Fake(pc));
    static JsonNode J(string t) => JsonNode.Parse(t)!;
    static string S(JsonNode n, string k) => (string?)n[k] ?? "(manca)";

    const string Clear = """
        {"Theme":"Notte","QrzUser":"IC8TEM","QrzPassword":"segreta-1","RigLanPassword":"segreta 2 \"è\"","RemoteKey":"c2VncmV0YS0z","MultiOpKey":"c2VncmV0YS00","MultiOpSecret":"segreta-5",
         "QrzOperators":[{"Call":"IK8AAA","LogbookKey":"segreta-6"},{"Call":"IK8BBB","LogbookKey":"segreta-7"}],
         "MultiOpTrusted":[{"Station":"RUN","PublicKey":"pubblica"}],"ClubLogPassword":"",
         "OnlineScore":{"CosbPassword":"segreta-8","CustomUrls":["https://ok.example/post","https://u:segreta-9@altro.example/p","https://terzo.example/p?key=segreta-10"]},"Macros":{"CW.F1":"CQ TEST"}}
        """;

    [Fact]
    public void Nel_file_non_resta_niente_in_chiaro_e_si_rilegge_uguale()
    {
        var disk = On("A").Seal(Clear);
        Assert.DoesNotContain("segreta", disk); Assert.DoesNotContain("c2VncmV0YS", disk);
        var d = J(disk);
        Assert.Equal("", S(d, "QrzPassword")); Assert.StartsWith("t1:", S(d, "CifraQrzPassword")); Assert.Equal("", S(d["QrzOperators"]![0]!, "LogbookKey"));
        Assert.Equal("IC8TEM", S(d, "QrzUser")); Assert.Equal("pubblica", S(d["MultiOpTrusted"]![0]!, "PublicKey"));
        Assert.Equal("https://ok.example/post", (string)d["OnlineScore"]!["CustomUrls"]!.AsArray().Single()!);   // solo quelli con una password dentro
        Assert.Null(d["CifraClubLogPassword"]);   // vuota da sempre
        var back = On("A"); var open = back.Open(disk);
        Assert.DoesNotContain(SettingsSecrets.Mark, open); Assert.Empty(back.Lost);
        Assert.Equal(J(Clear).ToJsonString(), J(open).ToJsonString());
    }

    [Fact]
    public void Senza_modifiche_il_testo_non_cambia()
    {
        var a = On("A"); var disk = a.Seal(Clear);
        Assert.Equal(disk, a.Seal(Clear));
        var b = On("A"); Assert.Equal(disk, b.Seal(b.Open(disk)));   // anche riletto da un'altra copia del programma: niente da scrivere
    }

    [Fact]
    public void Dalla_0_9_al_primo_salvataggio_e_se_si_spegne_a_meta_resta_il_file_di_prima()
    {
        File.WriteAllText(F, Clear);
        SettingsFile New() => new(F, t => JsonNode.Parse(t) is JsonObject);
        var f = New(); var x = On("A");
        var open = x.Open(f.Load(TimeSpan.Zero, DateTime.UtcNow)!);
        Assert.Equal("segreta-1", S(J(open), "QrzPassword"));
        Directory.CreateDirectory(F + ".tmp");   // la scrittura non arriva in fondo
        Assert.NotNull(f.SaveNow(x.Seal(open)));
        Assert.Equal(Clear, File.ReadAllText(F));
        Directory.Delete(F + ".tmp");
        Assert.Null(f.SaveNow(x.Seal(open)));
        Assert.DoesNotContain("segreta", File.ReadAllText(F));
        Assert.Contains("segreta-1", File.ReadAllText(f.GoodCopy));   // la copia dell'ultimo avvio è ancora quella vecchia…
        New().Load(TimeSpan.Zero, DateTime.UtcNow);
        Assert.DoesNotContain("segreta", File.ReadAllText(f.GoodCopy));   // …e si rifà all'avvio dopo
    }

    // ------------------------------------------------------------------ ritorno alla 0.9.x
    sealed class OldSettings { public string Theme { get; set; } = ""; public string QrzPassword { get; set; } = "x"; public string RigLanPassword { get; set; } = "x"; public Dictionary<string, string> Macros { get; set; } = new(); }

    [Fact]
    public void Una_versione_vecchia_trova_i_campi_vuoti_e_tutto_il_resto()
    {
        var old = JsonSerializer.Deserialize<OldSettings>(On("A").Seal(Clear))!;
        Assert.Equal(("Notte", "", "", "CQ TEST"), (old.Theme, old.QrzPassword, old.RigLanPassword, old.Macros["CW.F1"]));
        // riscritta là, e poi di nuovo la versione nuova: vale quella in chiaro
        old.QrzPassword = "segreta-nuova";
        var x = On("A"); var open = x.Open(JsonSerializer.Serialize(old));
        Assert.Equal("segreta-nuova", S(J(open), "QrzPassword")); Assert.DoesNotContain("segreta", x.Seal(open));
        // anche se nel file fosse rimasta la cifra di prima
        var mixed = J(On("A").Seal("""{"QrzPassword":"vecchia"}""")); mixed["QrzPassword"] = "nuova";
        Assert.Equal("nuova", S(J(On("A").Open(mixed.ToJsonString())), "QrzPassword"));
    }

    // ------------------------------------------------------------------ altro PC
    [Fact]
    public void Su_un_altro_PC_campi_vuoti_con_avviso_e_tornando_valgono_ancora()
    {
        var b = On("B"); var open = b.Open(On("A").Seal(Clear)); var o = J(open);
        Assert.Equal("", S(o, "QrzPassword")); Assert.Equal("", S(o, "MultiOpKey")); Assert.Equal("Notte", S(o, "Theme"));
        Assert.Single(o["OnlineScore"]!["CustomUrls"]!.AsArray());
        Assert.DoesNotContain("t1:", open);   // la cifra non arriva mai dove qualcuno la userebbe come password
        foreach (var n in new[] { "QrzPassword", "RigLanPassword", "RemoteKey", "MultiOpKey", "LogbookKey", "CosbPassword", "CustomUrls" }) Assert.True(b.IsLost(n), n);
        Assert.False(b.IsLost("ClubLogPassword"));

        // qui se ne riscrive una; il resto si salva senza perdere le altre
        o["QrzPassword"] = "di-B"; var disk = b.Seal(o.ToJsonString());
        var b2 = On("B"); Assert.Equal("di-B", S(J(b2.Open(disk)), "QrzPassword")); Assert.False(b2.IsLost("QrzPassword")); Assert.True(b2.IsLost("RemoteKey"));
        var a = On("A"); var home = J(a.Open(disk));
        Assert.Empty(a.Lost); Assert.Equal("segreta-1", S(home, "QrzPassword")); Assert.Equal("c2VncmV0YS0z", S(home, "RemoteKey")); Assert.Equal(3, home["OnlineScore"]!["CustomUrls"]!.AsArray().Count);
        Assert.Equal("di-B", S(J(On("B").Open(a.Seal(home.ToJsonString()))), "QrzPassword"));
    }

    [Fact]
    public void Le_cifre_di_altri_PC_non_crescono_senza_fine()
    {
        var disk = """{"QrzPassword":"p"}""";
        foreach (var pc in "ABCDEFGH") { var x = On(pc.ToString()); var o = J(x.Open(disk)); o["QrzPassword"] = "p" + pc; disk = x.Seal(o.ToJsonString()); }
        Assert.Equal(4, S(J(disk), "CifraQrzPassword").Split(' ').Length);
    }

    [Fact]
    public void L_operatore_ritrova_la_sua_chiave_anche_se_l_elenco_cambia_ordine()
    {
        var b = On("B"); var o = J(b.Open(On("A").Seal(Clear))); var l = o["QrzOperators"]!.AsArray();
        var first = l[0]!; l.RemoveAt(0); l.Add(first);
        Assert.Equal("segreta-6", S(J(On("A").Open(b.Seal(o.ToJsonString())))["QrzOperators"]!.AsArray().Single(x => S(x!, "Call") == "IK8AAA")!, "LogbookKey"));
    }

    [Fact]
    public void L_avviso_si_da_una_volta_per_PC()
    {
        var disk = On("A").Seal(Clear); var told = new List<string>();
        var b = On("B"); b.Open(disk);
        var t = b.LostNotice(told, "PC-B")!;
        Assert.Contains("QRZ.com (password)", t); Assert.Contains("va accettato una volta", t); Assert.DoesNotMatch("segreta[- ]?[0-9]", t);   // le password; «parola segreta» è il nome di una voce
        Assert.Null(b.LostNotice(told, "PC-B"));
        var again = On("B"); again.Open(disk); Assert.Null(again.LostNotice(told, "PC-B"));
        var c = On("C"); c.Open(disk); Assert.NotNull(c.LostNotice(told, "PC-C"));
        var a = On("A"); a.Open(disk); Assert.Null(a.LostNotice(told, "PC-A"));
    }

    // ------------------------------------------------------------------ password tolte, due copie aperte
    [Fact]
    public void Una_password_tolta_non_ritorna_neanche_con_due_copie_aperte()
    {
        File.WriteAllText(F, On("A").Seal("""{"QrzPassword":"p1","ClubLogPassword":"p2","Vol":1}"""));
        (SettingsFile, SettingsSecrets, JsonNode) Start() { var f = new SettingsFile(F, _ => true); var x = On("A"); return (f, x, J(x.Open(f.Load(TimeSpan.Zero, DateTime.UtcNow)!))); }
        var (f1, x1, o1) = Start(); var (f2, x2, o2) = Start();
        o1["QrzPassword"] = ""; f1.SaveNow(x1.Seal(o1.ToJsonString()));
        o2["Vol"] = 5; f2.SaveNow(x2.Seal(o2.ToJsonString()));   // la seconda ha ancora la password in mano, ma non l'ha cambiata lei
        o1["ClubLogPassword"] = "p3"; f1.SaveNow(x1.Seal(o1.ToJsonString()));
        o2["Vol"] = 6; f2.SaveNow(x2.Seal(o2.ToJsonString()));
        var d = J(On("A").Open(File.ReadAllText(F)));
        Assert.Equal(("", "p3", 6), (S(d, "QrzPassword"), S(d, "ClubLogPassword"), (int)d["Vol"]!));
    }

    [Fact]
    public void Un_indirizzo_senza_piu_password_resta_in_chiaro()
    {
        var x = On("A"); var o = J(x.Open(x.Seal("""{"VrsUrl":"https://u:p4ss@vrs.example/","L":["https://a.example/?token=zzz"]}""")));
        Assert.Equal("https://u:p4ss@vrs.example/", S(o, "VrsUrl")); Assert.Equal("https://a.example/?token=zzz", (string)o["L"]![0]!);
        o["VrsUrl"] = "https://vrs.example/"; o["L"] = new JsonArray("https://a.example/");
        var d = J(x.Seal(o.ToJsonString()));
        Assert.Equal("https://vrs.example/", S(d, "VrsUrl")); Assert.Equal("", S(d, "CifraVrsUrl")); Assert.Equal("", S(d, "CifraL"));
        Assert.Equal("https://a.example/", (string)J(On("A").Open(d.ToJsonString()))["L"]!.AsArray().Single()!);
    }

    // ------------------------------------------------------------------ il sistema non cifra
    [Fact]
    public void Se_il_sistema_non_cifra_la_password_non_si_perde_e_lo_si_dice()
    {
        foreach (var p in new[] { new Fake("A") { Off = true }, new Fake("A") { Liar = true } })   // rifiuta, o dà una cifra che poi non si riapre
        {
            var x = new SettingsSecrets(p);
            Assert.DoesNotContain("in chiaro", x.Describe());
            var d = J(x.Seal(Clear));
            Assert.Equal("segreta-1", S(d, "QrzPassword")); Assert.Equal(3, d["OnlineScore"]!["CustomUrls"]!.AsArray().Count);
            Assert.True(x.LeftClear); Assert.Contains("in chiaro", x.Describe());
        }
    }

    [Theory]
    [InlineData("QrzPassword", true)] [InlineData("RemoteKey", true)] [InlineData("LogbookKey", true)] [InlineData("MultiOpKey", true)] [InlineData("MultiOpSecret", true)] [InlineData("OpenSkyClientSecret", true)]
    [InlineData("PublicKey", false)] [InlineData("CifraQrzPassword", false)] [InlineData("QrzUser", false)] [InlineData("Email", false)] [InlineData("CwKeyer", false)] [InlineData("RemoteFingerprint", false)]
    public void Nomi(string name, bool secret) => Assert.Equal(secret, SettingsSecrets.IsSecret(name));

    /// <summary>Se nasce una voce segreta che sfugge, o una voce qualsiasi che finisce in «Key», questa prova lo dice.</summary>
    [Fact]
    public void Tutte_le_voci_di_oggi()
    {
        var root = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(root, "YaContest.sln"))) root = Path.GetDirectoryName(root.TrimEnd(Path.DirectorySeparatorChar)) ?? throw new DirectoryNotFoundException();
        var names = new[] { "src/YaContest.App/Settings.cs", "src/YaContest.Vhf/VhfSettings.cs", "src/YaContest.Core/Net/ScoreUploader.cs", "src/YaContest.Core/MultiOp/PeerTrust.cs" }
            .SelectMany(f => Regex.Matches(File.ReadAllText(Path.Combine(root, f)), @"public string\??\s+(\w+)\s*\{ get; set; \}").Select(m => m.Groups[1].Value)).Distinct().ToList();
        var want = new[] { "RigLanPassword", "RemoteKey", "ClubLogPassword", "ClubLogApiKey", "QrzPassword", "QrzLogbookKey", "LogbookKey", "MultiOpSecret", "MultiOpKey",
            "CosbPassword", "ContestRunPassword", "CustomPassword", "Password", "KstPassword", "VrsPassword", "AirplanesLiveKey", "OpenSkyClientSecret" };
        Assert.Equal(want.OrderBy(x => x, StringComparer.Ordinal), names.Where(SettingsSecrets.IsSecret).OrderBy(x => x, StringComparer.Ordinal));
        Assert.All(names.Where(n => Regex.IsMatch(n, "pass|pwd|secret|token|credential", RegexOptions.IgnoreCase)), n => Assert.True(SettingsSecrets.IsSecret(n), n));
    }

    // ------------------------------------------------------------------ i sistemi veri
    [Fact]
    public void Windows_cifra_e_riapre()
    {
        if (!OperatingSystem.IsWindows()) return;
        var p = new WindowsProtector(); var e = p.Protect("prova è €")!;
        Assert.StartsWith("w1:", e); Assert.DoesNotContain(' ', e); Assert.Equal("prova è €", p.Unprotect(e));
        var b = Convert.FromBase64String(e[3..]); b[^1] ^= 1;
        Assert.Null(p.Unprotect("w1:" + Convert.ToBase64String(b))); Assert.Null(p.Unprotect("w1:AAAA")); Assert.Null(p.Unprotect("w1:??")); Assert.Null(p.Unprotect("k1:AAAA"));
    }

    string KeyPath => Path.Combine(_dir, "profilo", SystemProtector.KeyFileName);

    [Fact]
    public void Chiave_in_un_file_legata_alla_macchina_e_all_utente()
    {
        var e = new KeyProtector("m1|io", new SecretKeyFile(KeyPath)).Protect("prova è")!;
        Assert.StartsWith("k1:", e); Assert.DoesNotContain(' ', e);
        Assert.Equal("prova è", new KeyProtector("m1|io", new SecretKeyFile(KeyPath)).Unprotect(e));
        Assert.Null(new KeyProtector("m2|io", new SecretKeyFile(KeyPath)).Unprotect(e));      // tutto il profilo copiato su un altro PC, chiave compresa
        Assert.Null(new KeyProtector("m1|altro", new SecretKeyFile(KeyPath)).Unprotect(e));
        var b = Convert.FromBase64String(e[3..]); b[^1] ^= 1;
        Assert.Null(new KeyProtector("m1|io", new SecretKeyFile(KeyPath)).Unprotect("k1:" + Convert.ToBase64String(b))); Assert.Null(new KeyProtector("m1|io", new SecretKeyFile(KeyPath)).Unprotect("k1:AAAA"));
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(KeyPath)!));   // niente file provvisori
#if NET7_0_OR_GREATER
        if (!OperatingSystem.IsWindows()) Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(KeyPath));
#endif
    }

    [Fact]
    public void Chiave_rovinata_si_mette_da_parte_e_chiave_che_non_si_scrive_non_ferma()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(KeyPath)!); File.WriteAllText(KeyPath, "rotta");
        var p = new KeyProtector("m", new SecretKeyFile(KeyPath));
        Assert.Equal("x", p.Unprotect(p.Protect("x")!));
        Assert.Equal("rotta", File.ReadAllText(Directory.GetFiles(Path.GetDirectoryName(KeyPath)!, "*.rovinata-*").Single()));
        var no = new KeyProtector("m", new SecretKeyFile(Path.Combine(KeyPath, "sotto", "k")));   // dentro un file: non si può
        Assert.Null(no.Protect("x")); Assert.Equal(SecretGuard.None, no.Guard); Assert.Contains("in chiaro", new SettingsSecrets(no).Describe());
    }

    /// <summary>Il comando security finto.</summary>
    sealed class Chain
    {
        public string? Key; public bool Locked; public readonly List<string> Args = new();
        public (int, string) Run(string args, string? input)
        {
            Args.Add(args);
            if (Locked) return (36, "");
            if (args.StartsWith("find", StringComparison.Ordinal)) return Key == null ? (44, "") : (0, Key + "\n");
            Key = input!.Split("-w ")[1].Trim(); return (0, "");
        }
    }

    [Fact]
    public void Portachiavi_del_Mac()
    {
        var c = new Chain(); KeyProtector New() => new("|io", new MacKeychain(c.Run), new SecretKeyFile(KeyPath));
        var e = New().Protect("prova")!;
        Assert.Equal("prova", New().Unprotect(e)); Assert.Equal(SecretGuard.Keychain, New().Guard); Assert.False(File.Exists(KeyPath));
        Assert.All(c.Args, a => Assert.DoesNotContain(c.Key!, a));   // mai fra gli argomenti, che vedono tutti
        // chiuso: non si tocca la chiave che c'è, si ripiega sul file, e quando si riapre si leggono tutte e due
        var had = c.Key; c.Locked = true;
        Assert.Null(New().Unprotect(e)); var f = New().Protect("altra")!; Assert.True(File.Exists(KeyPath));
        c.Locked = false; Assert.Equal(had, c.Key); Assert.Equal("prova", New().Unprotect(e)); Assert.Equal("altra", New().Unprotect(f));
    }

    // ------------------------------------------------------------------ indirizzi e registro dettagliato
    [Theory]
    [InlineData("https://ok.example/postxml/", "")] [InlineData("http://192.168.1.5:8080/a?contest=CQWW&loc=JN70CN", "")] [InlineData("niente", "")] [InlineData("https://IC8TEM@ok.example/", "")]
    [InlineData("https://IC8TEM:p%40ss@ok.example/x", "p%40ss")] [InlineData("https://mario:abcd@ok.example/", "abcd|mario")] [InlineData("https://ok.example/p?call=IC8TEM&api_key=K9&x=1", "K9")]
    [InlineData("https://ok.example/gancio/a1b2c3d4e5f6a7b8c9d0e1/log", "a1b2c3d4e5f6a7b8c9d0e1")] [InlineData("https://ok.example/p?a1b2c3d4e5f6a7b8", "a1b2c3d4e5f6a7b8")] [InlineData("https://ok.example/p?login=mario", "mario")]
    public void Segreti_dentro_un_indirizzo(string url, string parts)
    {
        Assert.Equal(parts, string.Join("|", UrlSecrets.Parts(url))); Assert.Equal(parts.Length > 0, UrlSecrets.Has(url));
        foreach (var p in UrlSecrets.Parts(url)) Assert.DoesNotContain(p, UrlSecrets.Hide(url));
    }

    [Fact]
    public void Il_registro_toglie_le_password_degli_indirizzi_negli_elenchi()
    {
        var (sec, _) = DetailLog.FindPrivate(Clear);
        Assert.Contains("segreta-9", sec); Assert.Contains("segreta-10", sec); Assert.Contains("segreta-6", sec); Assert.DoesNotContain("https://ok.example/post", sec);
        Assert.Contains("p@ss", DetailLog.FindPrivate("""{"CustomUrls":["https://u1:p%40ss@x.example/"]}""").Secrets);   // anche come la scriverebbe un altro messaggio
        using var d = new DetailLog(Path.Combine(_dir, "mai.log"));
        Assert.Equal("POST https://(tolto)@x.example/p non riuscito", d.Scrub("POST https://u:abc@x.example/p non riuscito"));
        Assert.Equal("scrive (e-mail) a tutti", d.Scrub("scrive op@example.org a tutti"));
        var n = J(Clear); UrlSecrets.Hide(n);
        Assert.Equal("https://ok.example/post", (string)n["OnlineScore"]!["CustomUrls"]![0]!); Assert.DoesNotContain("segreta-9", n.ToJsonString()); Assert.DoesNotContain("segreta-10", n.ToJsonString());
    }

    [Fact]
    public void Il_registro_non_si_confonde_con_le_cifre() =>
        Assert.All(new[] { "CifraQrzPassword", "CifraRemoteKey", "CifraMultiOpSecret" }, n => Assert.True(DetailLog.IsPrivateName(n), n));
}
