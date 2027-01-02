// YA-CONTEST — GPL-3.0-or-later
// Traduzione dell'interfaccia: testi interi, testi composti con dati, pezzi in coda, italiano intatto, file completi.
using Xunit;
using YaContest.Core;

namespace YaContest.Tests;

// la lingua è unica per tutto il programma: queste prove non girano insieme alle altre
[CollectionDefinition("Lang", DisableParallelization = true)]
public class LangCollection { }

[Collection("Lang")]
public class LangTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-lang-" + Guid.NewGuid().ToString("N"));
    static string Repo
    {
        get { var d = AppContext.BaseDirectory; while (d != null && !File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d); return d!; }
    }

    public LangTests()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(Path.Combine(_dir, "en.txt"), "# prova\nTrovati {0} QSO in {1}\tFound {0} QSOs in {1}\nsì\tyes\nMappa: {0} — cambia\tMap: {0} — change\n"
            + " (percorso lungo)\t (long path)\nrotore → {0}°{1}\trotator → {0}°{1}\nin collegamento…\tconnecting…\nDue\\nrighe\tTwo\\nlines\n{0} inviat{1}\tsent: {0}\n#colore\t#colour\nvuota\t\nnessun QSO (già inviati {0})\tno QSOs ({0} already sent)\n");
        Lang.DataDir = _dir; Lang.Load("en");
    }

    public void Dispose()
    {
        Lang.Load("it"); Lang.DataDir = Path.Combine(AppContext.BaseDirectory, "data", "lingue");
        Directory.Delete(_dir, true);
    }

    [Theory]
    [InlineData("sì", "yes")]
    [InlineData("Trovati 12 QSO in 20m", "Found 12 QSOs in 20m")]
    [InlineData("Mappa: sì — cambia", "Map: yes — change")]                       // anche il dato è una chiave
    [InlineData("rotore → 45° (percorso lungo)", "rotator → 45° (long path)")]
    [InlineData("IK8XXX (percorso lungo)", "IK8XXX (long path)")]                   // pezzo in coda a un testo qualsiasi
    [InlineData("Radio: in collegamento…", "Radio: connecting…")]
    [InlineData("⚠ in collegamento…", "⚠ connecting…")]
    [InlineData("Due\nrighe", "Two\nlines")]
    [InlineData("3 inviati", "sent: 3")]
    [InlineData("QRZ.com: nessun QSO (già inviati 5)", "QRZ.com: no QSOs (5 already sent)")]
    [InlineData("#colore", "#colour")]
    [InlineData("vuota", "vuota")]                                                  // traduzione vuota: resta l'italiano
    [InlineData("Testo nuovo mai tradotto con 5 dati", "Testo nuovo mai tradotto con 5 dati")]
    [InlineData("IK8ABC 599 001", "IK8ABC 599 001")]
    public void Traduce(string it, string en)
    {
        Assert.Equal(en, Lang.T(it));
        Assert.Equal(en, Lang.T(en));     // il testo già tradotto non si ritocca
    }

    [Fact]
    public void ItalianoIntatto()
    {
        Lang.Load("it");
        Assert.False(Lang.Active);
        Assert.Equal("Trovati 12 QSO in 20m", Lang.T("Trovati 12 QSO in 20m"));
    }

    [Fact]
    public void LinguaSenzaFileOIgnota() { Lang.Load("de"); Assert.Equal("sì", Lang.T("sì")); Lang.Load("xx"); Assert.Equal("it", Lang.Code); }

    /// <summary>Ogni file del programma: tutte le chiavi, nessuna di troppo, e una frase coi dati riconosciuta in ogni lingua.</summary>
    [Fact]
    public void FileCompleti()
    {
        var dir = Path.Combine(Repo, "data", "lingue");
        static List<string> Righe(string f) => File.ReadAllLines(f).Where(l => l.Length > 0 && !l.StartsWith("# ")).ToList();
        var chiavi = Righe(Path.Combine(dir, "chiavi.txt"));
        Lang.DataDir = dir;
        foreach (var (code, _) in Lang.Available().Where(l => l.Code != "it"))
        {
            var voci = Righe(Path.Combine(dir, code + ".txt")).Select(l => l.Split('\t')[0]).ToList();
            Assert.Equal(chiavi, voci);
            Lang.Load(code);
            Assert.NotEqual("QLog: invio di 7 QSO…", Lang.T("QLog: invio di 7 QSO…"));
            Assert.Contains("7", Lang.T("QLog: invio di 7 QSO…"));
        }
    }

    /// <summary>« per {0}» e simili si attaccano in coda ad altri testi: una frase che non si sa tradurre resta intera in italiano, non mescolata.</summary>
    [Fact]
    public void FraseNonTradotta_NonSiMescola()
    {
        Lang.DataDir = Path.Combine(Repo, "data", "lingue");
        foreach (var code in new[] { "de", "ja", "ru" })
        {
            Lang.Load(code);
            foreach (var s in new[] { "LOCATION: DX per le stazioni non USA", "Vietata qualsiasi assistenza per trovare QSO durante la gara", "le antenne delle stazioni ospiti restano montate" }) Assert.Equal(s.Split(": ")[^1], Lang.T(s).Split(": ")[^1]);
            var note = Lang.T("Nella casella c'è già un messaggio per IK2ABC: mandalo o cancellalo, poi rispondi a 9A2AA");
            Assert.DoesNotContain(" per ", note); Assert.Contains("IK2ABC", note); Assert.Contains("9A2AA", note);
            Assert.NotEqual("IK2ABC delle 12:30", Lang.T("IK2ABC delle 12:30"));
        }
    }
}
