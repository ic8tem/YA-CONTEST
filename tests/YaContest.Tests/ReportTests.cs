// YA-CONTEST — GPL-3.0-or-later
// «Mai provato dal vivo», conferme e segnalazioni: elenco, testo che diventa pubblico, indirizzo di GitHub, file di diagnosi.
using System.IO.Compression;
using System.Text.RegularExpressions;
using Xunit;
using YaContest.Core.Report;

namespace YaContest.Tests;

public class ReportTests
{
    static string Repo { get { var d = AppContext.BaseDirectory; while (d != null && !File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d); return d!; } }
    static string Src(params string[] p) => File.ReadAllText(Path.Combine(new[] { Repo, "src" }.Concat(p).ToArray()));
    static UntestedList Real => UntestedList.Load(Path.Combine(Repo, "data", "mai-provati.json"));
    static readonly UntestedItem Spe = new() { Id = "ampli-spe", Name = "SPE Expert", State = UntestedList.Never, Check = "Con poca potenza." };
    static Confirmation Sample() => new(Spe, new DateTime(2027, 1, 2, 20, 0, 0, DateTimeKind.Utc), "0a1b2c3d") { Works = true, Version = "1.0.0", System = "Windows 11, x64" };

    // ---- elenco

    [Fact]
    public void ElencoVeroEInOrdine()
    {
        var all = Real.All;
        Assert.NotEmpty(all);
        Assert.Equal(all.Count, all.Select(i => i.Id).Distinct().Count());
        foreach (var i in all)
        {
            Assert.Matches(UntestedList.IdShape, i.Id);
            Assert.Contains(i.State, new[] { UntestedList.Never, UntestedList.Unsure, UntestedList.Confirmed });
            Assert.True(i.Name.Length is > 0 and <= 120 && i.Group.Length > 0 && i.Source.Length > 0, i.Id);
            Assert.True(i.Check.Length is > 0 and <= 160 && !i.Check.Contains('\n'), i.Id + ": una riga sola");
        }
    }

    [Fact]
    public void OgniAmplificatoreEOgniRotoreHaLaSuaVoce()
    {
        // YaContest.App non si compila qui: si guardano gli elenchi nel sorgente
        static IEnumerable<string> Keys(string src) => Regex.Matches(Regex.Match(src, @"Dictionary<string, string> Types = new\(\)\s*\{(.*?)\};", RegexOptions.Singleline).Groups[1].Value, @"\[""([^""]+)""\] =").Select(m => m.Groups[1].Value).Where(k => k != "none");
        var ids = Real.All.Select(i => i.Id).ToHashSet();
        var amps = Keys(Src("YaContest.App", "AmpService.cs")).ToList(); var rotors = Keys(Src("YaContest.App", "RotorsDialog.cs")).ToList();
        Assert.NotEmpty(amps); Assert.NotEmpty(rotors);
        Assert.All(amps, a => Assert.Contains("ampli-" + a, ids));
        Assert.All(rotors, r => Assert.Contains("rotore-" + r, ids));
    }

    [Fact]
    public void GliIdentificativiNelCodiceSonoNellElenco()
    {
        var ids = Real.All.Select(i => i.Id).ToHashSet();
        var src = Src("YaContest.App", "Untested.cs") + Src("YaContest.App", "RadioDialog.Untested.cs") + Src("YaContest.App", "SpePanelWindow.cs") + Src("YaContest.App", "SendLogWindow.cs") + Src("YaContest.App", "Dialogs.cs");
        var used = Regex.Matches(src, @"""((?:radio|pan|ampli|rotore|so2r)-[a-z0-9-]*[a-z0-9]|multi-op|qlog|lotw|qrz-logbook|windows-7)""").Select(m => m.Groups[1].Value).Distinct().ToList();
        Assert.True(used.Count > 15);
        Assert.All(used, i => Assert.Contains(i, ids));
        foreach (var k in new[] { "ic7610", "tci", "extio", "if12", "sdrplay" }) Assert.Contains("pan-" + k, ids);
    }

    [Theory]
    [InlineData("mai provato", true)]
    [InlineData("da confermare", false)]
    [InlineData("confermato", false)]
    [InlineData("", false)]
    public void SoloMaiProvatoSiVede(string state, bool shown)
    {
        var l = UntestedList.Parse($$"""{ "voci": [ { "id": "ampli-spe", "nome": "SPE", "stato": "{{state}}" } ] }""");
        Assert.Equal(shown, l.Find("ampli-spe") != null);
        Assert.Null(l.Find("ampli-none")); Assert.Null(l.Find(null)); Assert.Null(l.Find(""));
    }

    [Fact]
    public void ElencoMancanteORovinatoNonFermaNiente()
    {
        Assert.Empty(UntestedList.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json")).All);
        var f = Path.GetTempFileName();
        try { File.WriteAllText(f, "{ rovinato"); Assert.Empty(UntestedList.Load(f).All); File.WriteAllText(f, "null"); Assert.Empty(UntestedList.Load(f).All); }
        finally { File.Delete(f); }
        // un id che non può essere il nome di una cartella non entra
        Assert.Empty(UntestedList.Parse("""{ "voci": [ null, { "id": "../x", "stato": "mai provato" }, { "id": "A B", "stato": "mai provato" } ] }""").All);
    }

    // ---- testo pubblico

    [Theory]
    [InlineData("scrivi a mario.rossi@example.com", "scrivi a (e-mail)")]
    [InlineData(@"file C:\Users\Mario Rossi\YA-CONTEST\log.txt rovinato", "file (percorso) rovinato")]
    [InlineData(@"nel JSON C:\\Users\\Mario\\log.txt fine", "nel JSON (percorso) fine")]
    [InlineData(@"su \\NAS\log\gara.ya qui", "su (percorso) qui")]
    [InlineData("in /home/mario/log e ~/dati", "in (percorso) e (percorso)")]
    [InlineData("password: segreta1 ok", "password: (tolto) ok")]
    [InlineData("la radio è su 192.168.1.50:50001", "la radio è su (indirizzo)")]
    [InlineData("sono in JN70CN55, anche jn70cn", "sono in (locatore), anche (locatore)")]
    [InlineData("grazie @qualcuno", "grazie (at)qualcuno")]
    [InlineData("<script>`x`", "‹script›'x'")]
    public void SiToglieQuelloCheNonDeveEsserePubblico(string text, string expected) => Assert.Equal(expected, PublicText.Clean(text));

    [Fact]
    public void IlQuadratoProprioSiToglieGliAltriTestiRestano()
    {
        Assert.Equal("da (locatore) verso JN61", PublicText.Clean("da JN70 verso JN61", "JN70CN"));
        foreach (var t in new[] { "Con l'IC-7300 a 14/25 WPM su 14.025 kHz, ROS 1:1,2", "DL1ABC 5NN 014, versione 0.9.12", "100 W / 50 ohm", "è andata bene: +3 dB" })
            Assert.Equal(t, PublicText.Clean(t, "JN70CN"));
    }

    [Fact]
    public void NienteCaratteriInvisibiliETaglioPulito()
    {
        Assert.Equal("a b c", PublicText.Clean("a\nb\r\nc", oneLine: true));
        Assert.Equal("ab", PublicText.Clean("a\u202E\u0007b\uD800"));
        Assert.Equal("50 W", PublicText.Clean("50\u00A0W"));
        var cut = PublicText.Clean("1234567\U0001F4FB890", max: 9);   // il taglio cadrebbe in mezzo alla radiolina
        Assert.Equal("1234567…", cut);
    }

    [Theory]
    [InlineData(" ic8tem ", "IC8TEM")]
    [InlineData("IC8/DL1ABC/P", "IC8/DL1ABC/P")]
    [InlineData("Mario", "")]
    [InlineData("JN70CN", "")]
    [InlineData("IC8TEM: note: x", "")]
    [InlineData(null, "")]
    public void NominativoSoloSeLoE(string? s, string expected) => Assert.Equal(expected, PublicText.CallOrEmpty(s));

    [Fact]
    public void SistemaSenzaNomeDelPc()
    {
        Assert.Equal("Windows 11, x64", PublicText.SystemName(true, false, new Version(10, 0, 22631, 0), "x", "X64"));
        Assert.Equal("Windows 7, x86", PublicText.SystemName(true, false, new Version(6, 1, 7601), "x", "X86"));
        Assert.Equal("macOS 14.2, arm64", PublicText.SystemName(false, true, new Version(14, 2, 1), "x", "Arm64"));
        Assert.Equal("Debian GNU/Linux 12 (bookworm), arm64", PublicText.SystemName(false, false, new Version(6, 1), "Debian GNU/Linux 12 (bookworm)", "Arm64"));
    }

    // ---- conferma

    [Fact]
    public void TestoDellaConferma()
    {
        var c = Sample();
        Assert.Equal("conferme/ampli-spe/20270102-0a1b2c3d.txt", c.FilePath);
        Assert.Equal("formato: 1\nvoce: ampli-spe\napparato: SPE Expert\nesito: funziona\nversione: 1.0.0\nsistema: Windows 11, x64\ndata: 2027-01-02\n", c.Text());
        c.Works = false; c.Model = "1.3K-FA"; c.Call = "ik1abc"; c.Notes = "Non cambia banda.\nesito: funziona"; c.OwnLocator = "JN70CN";
        var lines = c.Text().Split('\n');
        Assert.Contains("esito: non funziona", lines); Assert.Contains("modello: 1.3K-FA", lines); Assert.Contains("nominativo: IK1ABC", lines);
        Assert.Contains("note: Non cambia banda. esito: funziona", lines);   // un a capo nelle note non crea un altro campo
        Assert.Single(lines, l => l.StartsWith("esito:"));
    }

    [Fact]
    public void IndirizzoDellaConferma()
    {
        var c = Sample(); c.Notes = "Tutto bene & «veloce»? 100% #1";
        var u = new Uri(c.Url());
        Assert.Equal("github.com", u.Host); Assert.Equal("/ic8tem/YA-CONTEST/new/main", u.AbsolutePath);
        var q = u.Query.TrimStart('?').Split('&').Select(x => x.Split('=', 2)).ToDictionary(x => x[0], x => Uri.UnescapeDataString(x[1]));
        Assert.Equal(new[] { "filename", "value" }, q.Keys);
        Assert.Equal(c.FilePath, q["filename"]); Assert.Equal(c.Text(), q["value"]);
        Assert.Matches(@"^https://github\.com/ic8tem/YA-CONTEST/new/main\?filename=[A-Za-z0-9%._-]+&value=[A-Za-z0-9%._-]+$", c.Url());   // niente che la riga di comando possa interpretare
    }

    [Fact]
    public void NoteItalianeDiCinquecentoCaratteriCiStannoQuelleTroppoLungheSiDice()
    {
        var c = Sample(); c.Model = "Expert 1.3K-FA, firmware 1.1"; c.Call = "IK1ABC";
        c.Notes = string.Concat(Enumerable.Repeat("Provato in CW sui 20 metri, è andata bene. ", 20))[..Confirmation.MaxNotes];
        Assert.True(GitHubPage.Fits(c.Url()), c.Url().Length.ToString());
        c.Notes = new string('я', Confirmation.MaxNotes);
        Assert.False(GitHubPage.Fits(c.Url()));
    }

    [Fact]
    public void DueConfermeNonHannoLoStessoNome()
    {
        Assert.Matches("^[0-9a-f]{8}$", Confirmation.NewToken());
        Assert.NotEqual(Confirmation.NewToken(), Confirmation.NewToken());
    }

    // ---- problema

    [Fact]
    public void ProblemaCompilatoSenzaDatiPrivati()
    {
        var p = new ProblemReport { Doing = "In RUN da JN70CN", Happened = "Si ferma.\nScrivimi a io@example.com", Again = "sì", Version = "1.0.0", System = "Windows 11, x64", Contest = "CQWWCW", Radio = "Icom IC-7300", OwnLocator = "JN70CN" };
        Assert.True(p.Ready);
        Assert.Equal("Si ferma. Scrivimi a (e-mail)", p.Title());
        Assert.Equal("**Che cosa stavo facendo**\nIn RUN da (locatore)\n\n**Che cosa è successo**\nSi ferma.\nScrivimi a (e-mail)\n\n**Succede di nuovo?**\nsì\n\n**Programma**\nYA-CONTEST 1.0.0 · Windows 11, x64 · contest CQWWCW · radio Icom IC-7300\n", p.Body());
        var (url, paste) = p.Page();
        Assert.False(paste); Assert.StartsWith("https://github.com/ic8tem/YA-CONTEST/issues/new?title=Si%20ferma.", url);
        Assert.False(new ProblemReport { Doing = "niente" }.Ready);
    }

    [Fact]
    public void ProblemaLungoSiIncolla()
    {
        var p = new ProblemReport { Happened = new string('è', 1400), Version = "1.0.0" };
        var (url, paste) = p.Page();
        Assert.True(paste); Assert.True(GitHubPage.Fits(url), url.Length.ToString());
        Assert.Contains(new string('è', 1400), p.Body());
    }

    [Fact]
    public void ErroreImprevistoSenzaPercorsi()
    {
        string e;
        try { throw new InvalidOperationException(@"Non trovo C:\Users\Mario Rossi\log.ya"); } catch (Exception ex) { e = ProblemReport.ErrorSummary(new AggregateException(ex)); }
        Assert.StartsWith("InvalidOperationException: Non trovo", e);
        Assert.Contains(nameof(ErroreImprevistoSenzaPercorsi), e); Assert.DoesNotContain("ReportTests.cs", e);
        var p = new ProblemReport { Error = e };
        Assert.True(p.Ready); Assert.StartsWith("Errore imprevisto: InvalidOperationException", p.Title());
        Assert.DoesNotContain("Mario", p.Title() + p.Body());
    }

    // ---- file di diagnosi

    [Fact]
    public void DelFileDiDiagnosiSiVedeTuttoIlContenuto()
    {
        var f = Path.Combine(Path.GetTempPath(), "ya-diagnosi-" + Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            using (var z = ZipFile.Open(f, ZipArchiveMode.Create))
                foreach (var (n, t) in new[] { ("sistema.txt", "Città: sì"), ("errori.log", new string('x', 50)), ("vuoto.log", "") })
                    using (var w = new StreamWriter(z.CreateEntry(n).Open())) w.Write(t);
            var l = DiagnosticZip.Read(f, 20);
            Assert.Equal(new[] { "sistema.txt", "errori.log", "vuoto.log" }, l.Select(e => e.Name));
            Assert.Equal("Città: sì", l[0].Text); Assert.Equal(new string('x', 20) + "\n(continua nel file)", l[1].Text); Assert.Equal("", l[2].Text); Assert.Equal(50, l[1].Bytes);
        }
        finally { File.Delete(f); }
    }

    // ---- regole di GitHub

    [Fact]
    public void IlControlloDelleConfermeLeggeSoltanto()
    {
        var y = File.ReadAllText(Path.Combine(Repo, ".github", "workflows", "conferme.yml"));
        var code = string.Join("\n", y.Split('\n').Where(l => !l.TrimStart().StartsWith("#")));
        Assert.DoesNotContain("pull_request_target", code); Assert.DoesNotContain("secrets.", code); Assert.DoesNotContain("write", code);
        Assert.Contains("contents: read", code); Assert.Contains("persist-credentials: false", code);
        Assert.Contains("ref: ${{ github.event.pull_request.base.sha }}", code);   // il controllo viene dal progetto, non dalla pull request
        Assert.All(Regex.Matches(code, @"run:.*").Select(m => m.Value), r => Assert.DoesNotContain("${{", r));
        Assert.All(Regex.Matches(code, @"uses: *(\S+)").Select(m => m.Groups[1].Value), u => Assert.Matches("@[0-9a-f]{40}$", u));
    }

    [Fact]
    public void IlControlloConosceGliStessiCampi()
    {
        var py = File.ReadAllText(Path.Combine(Repo, "tools", "controlla-conferme.py"));
        var c = Sample(); c.Model = "x"; c.Call = "IK1ABC"; c.Notes = "x";
        foreach (var k in c.Text().TrimEnd().Split('\n').Select(l => l[..l.IndexOf(':')])) Assert.Contains($"\"{k}\"", py);
        Assert.Contains($"\"note\": {Confirmation.MaxNotes}", py); Assert.Contains($"\"modello\": {Confirmation.MaxModel}", py);
    }
}
