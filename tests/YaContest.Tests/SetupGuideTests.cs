// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata delle impostazioni: quando si mostra (nuova installazione, aggiornamento, portatile, interrotta, spenta) e stato dei passi.
using System.Text.Json;
using Xunit;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class SetupGuideTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-guida-" + Guid.NewGuid().ToString("N"));
    public SetupGuideTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, true);

    static string Repo { get { var d = AppContext.BaseDirectory; while (d != null && !File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d); return d!; } }
    static readonly Lazy<CtyDat> Cty = new(() => CtyDat.Load(Path.Combine(Repo, "data", "cty.dat")));

    /// <summary>Le due voci di impostazioni.json, lette e scritte come fa il programma.</summary>
    sealed class Saved { public bool GuideOn { get; set; } = true; public SetupGuideProgress Guide { get; set; } = new(); }
    static Saved Load(string folder)
    {
        var f = Path.Combine(folder, "impostazioni.json");
        if (File.Exists(f)) try { return JsonSerializer.Deserialize<Saved>(File.ReadAllText(f))!; } catch (JsonException) { }
        var d = new Saved(); d.Guide = SetupGuide.OnLoad(d.Guide, File.Exists(f)); return d;
    }
    static void Save(string folder, Saved s) { Directory.CreateDirectory(folder); File.WriteAllText(Path.Combine(folder, "impostazioni.json"), JsonSerializer.Serialize(s)); }
    static bool Shows(Saved s, bool file = false, bool contest = false) => SetupGuide.ShowAtStart(s.Guide, s.GuideOn, file, contest);

    [Fact]
    public void NuovaInstallazioneSiMostraEFinitaNonTorna()
    {
        var s = Load(_dir);
        Assert.True(Shows(s));
        Save(_dir, s);                       // il programma salva subito, all'apertura del contest
        Assert.True(Shows(Load(_dir)));      // chiuso male prima di vederla: torna
        s.Guide.Done(); Save(_dir, s);
        Assert.False(Shows(Load(_dir)));
    }

    [Theory]
    [InlineData("{\"LastContest\":\"CQWWCW\",\"GeneralCall\":\"IC8TEM\"}")]   // versione precedente: niente voci della guida
    [InlineData("{ rovinato")]                                                // file illeggibile: l'installazione non è nuova
    public void ChiAggiornaNonLaVede(string json)
    {
        File.WriteAllText(Path.Combine(_dir, "impostazioni.json"), json);
        Assert.False(Shows(Load(_dir)));
    }

    [Fact]
    public void PortatileContaLaSuaCartella()
    {
        Save(_dir, new Saved());                                     // installazione normale già in uso
        var profilo = Path.Combine(_dir, "chiavetta", "profilo");    // portatile appena scompattata
        Assert.False(Shows(Load(_dir)));
        Assert.True(Shows(Load(profilo)));
        var s = Load(profilo); s.Guide.Done(); Save(profilo, s);
        Assert.False(Shows(Load(profilo)));
    }

    [Fact]
    public void InterrottaRiprendeDalPasso()
    {
        var s = Load(_dir);
        s.Guide.SetNotUsed(GuideStep.Radio, true); s.Guide.Later(GuideStep.Audio); Save(_dir, s);
        var r = Load(_dir);
        Assert.True(Shows(r));
        Assert.Equal(GuideStep.Audio, r.Guide.Current);
        Assert.True(r.Guide.IsNotUsed(GuideStep.Radio));
        r.Guide.Step = "PassoDiUnaVersioneNuova"; Assert.Equal(GuideStep.Language, r.Guide.Current);
        r.Guide.Step = "99"; Assert.Equal(GuideStep.Language, r.Guide.Current);
    }

    [Fact]
    public void ApertaDalMenuEInterrottaNonSiRiproponeDaSola()
    {
        Save(_dir, new Saved());
        var s = Load(_dir); s.Guide.Later(GuideStep.Radio); Save(_dir, s);
        Assert.False(Shows(Load(_dir)));
        Assert.Equal(GuideStep.Radio, Load(_dir).Guide.Current);     // dal menu riprende da lì
    }

    [Fact]
    public void SpentaOConUnLogOInGaraNonSiMostra()
    {
        var s = Load(_dir);
        Assert.False(Shows(s, file: true));
        Assert.False(Shows(s, contest: true));
        Assert.True(Shows(s));                                       // resta da fare
        s.GuideOn = false; Assert.False(Shows(s));
    }

    [Fact]
    public void AperturaConUnFile()
    {
        Assert.True(SetupGuide.OpenedWithFile(new[] { "C:\\log\\prova.yalog" }));
        Assert.False(SetupGuide.OpenedWithFile(new[] { "--verboso", "--render=software" }));
        Assert.False(SetupGuide.OpenedWithFile(Array.Empty<string>()));
    }

    [Fact]
    public void ContestInCorso()
    {
        DateTime a = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc), b = a.AddHours(48);
        Assert.True(SetupGuide.ContestRunning((a, b), a.AddHours(1), a.AddHours(20)));       // pausa lunga, ma dentro la gara
        Assert.False(SetupGuide.ContestRunning((a, b), a.AddHours(47), b.AddDays(1)));
        Assert.True(SetupGuide.ContestRunning(null, a, a.AddMinutes(30)));                    // durata ignota: conta l'ultimo QSO
        Assert.False(SetupGuide.ContestRunning(null, a, a.AddHours(3)));
        Assert.False(SetupGuide.ContestRunning(null, null, a));
    }

    static GuideResult Ev(GuideStep s, SetupFacts f, SetupGuideProgress? p = null) => SetupGuide.Evaluate(s, f, p ?? new());

    [Theory]
    [InlineData("IC8TEM", "JN70CN", GuideState.Ok)]
    [InlineData("", "JN70CN", GuideState.Check)]
    [InlineData("PIPPO", "JN70CN", GuideState.Check)]
    [InlineData("IC8TEM", "", GuideState.Check)]
    [InlineData("IC8TEM", "JN70C", GuideState.Check)]
    [InlineData("IC8TEM", "JN70", GuideState.Check)]       // valido, ma solo 4 caratteri
    [InlineData("IC8TEM", "NJ70CN", GuideState.Check)]     // lettere scambiate
    [InlineData("IC8TEM", "IO91AA", GuideState.Check)]     // Inghilterra
    [InlineData("IC8TEM/MM", "FK52AA", GuideState.Ok)]
    [InlineData("IK2ABC", "JN45OL", GuideState.Ok)]
    [InlineData("K7ABC", "CN87UO", GuideState.Ok)]         // Seattle, lontano dal centro degli USA
    [InlineData("W1AW", "FN31PR", GuideState.Ok)]
    [InlineData("R0AA", "PN53WC", GuideState.Ok)]          // Vladivostok
    [InlineData("LA9XYZ", "KP59AA", GuideState.Ok)]        // Norvegia del nord
    [InlineData("VK6AB", "OF78XA", GuideState.Ok)]
    [InlineData("DL1ABC", "JN70CN", GuideState.Check)]
    public void Stazione(string call, string loc, GuideState atteso) =>
        Assert.Equal(atteso, Ev(GuideStep.Station, new SetupFacts { Call = call, Locator = loc, Cty = Cty.Value }).State);

    [Fact]
    public void Radio()
    {
        var f = new SetupFacts();
        Assert.Equal(GuideState.Check, Ev(GuideStep.Radio, f).State);
        var p = new SetupGuideProgress(); p.SetNotUsed(GuideStep.Radio, true);
        Assert.Equal(GuideState.Unused, Ev(GuideStep.Radio, f, p).State);
        f = f with { RigType = "hamlib", RigName = "Icom IC-7300", RigNeedsPort = true };
        Assert.Contains("porta COM", Ev(GuideStep.Radio, f, p).Text);      // ora la radio c'è: «non ho il CAT» non conta più
        f = f with { RigPort = "COM5", PortExists = _ => false };
        Assert.Contains("COM5", Ev(GuideStep.Radio, f).Text);
        f = f with { PortExists = _ => true, RigError = "timeout" };
        Assert.Contains("timeout", Ev(GuideStep.Radio, f).Text);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Radio, f with { RigConnected = true }).State);
        Assert.Equal(GuideState.Ok, Ev(GuideStep.Radio, f with { RigConnected = true, RigKHz = 14025.5, RigMode = "CW" }).State);
    }

    [Theory]
    [InlineData("none", "", "cat", "", "none", "", "afsk", "", GuideState.Check)]      // appena installato
    [InlineData("hamlib", "COM5", "cat", "", "cat", "", "afsk", "", GuideState.Ok)]
    [InlineData("none", "", "cat", "", "cat", "", "afsk", "", GuideState.Check)]       // CW via CAT senza radio
    [InlineData("none", "", "rts", "", "dtr", "COM2", "afsk", "", GuideState.Ok)]      // PTT sulla porta del CW
    [InlineData("none", "", "rts", "COM2", "dtr", "", "afsk", "", GuideState.Ok)]      // CW sulla porta del PTT
    [InlineData("none", "", "rts", "", "none", "", "afsk", "", GuideState.Check)]      // nessuna porta
    [InlineData("hamlib", "COM5", "cat", "", "winkeyer", "", "afsk", "", GuideState.Check)]
    [InlineData("hamlib", "COM5", "cat", "", "winkeyer", "COM9", "afsk", "", GuideState.Check)]   // COM9 non c'è
    [InlineData("hamlib", "COM5", "cat", "", "none", "", "fsk-uart", "", GuideState.Check)]
    [InlineData("hamlib", "COM5", "cat", "", "none", "", "fsk-dtr", "", GuideState.Ok)]           // porta del CAT
    [InlineData("none", "", "vox", "", "audio", "", "afsk", "", GuideState.Ok)]
    [InlineData("ip-trx-ctrl", "", "cat", "", "none", "", "afsk", "", GuideState.Ok)]
    public void Trasmissione(string rig, string cat, string ptt, string pttPort, string cw, string cwPort, string rtty, string fsk, GuideState atteso) =>
        Assert.Equal(atteso, Ev(GuideStep.Transmit, new SetupFacts { RigType = rig, RigPort = cat, PttMethod = ptt, PttPort = pttPort, CwKeyer = cw, CwPort = cwPort, RttyTx = rtty, RttyFskPort = fsk, PortExists = p => p != "COM9" }).State);

    [Fact]
    public void AudioVuoleUnaSchedaSceltaEProvata()
    {
        var p = new SetupGuideProgress(); var f = new SetupFacts { AudioInputs = 2 };
        p.SetProved(GuideStep.Audio, true);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Audio, f, p).State);                                 // predefinito: può essere il microfono
        Assert.Equal(GuideState.Ok, Ev(GuideStep.Audio, f with { AudioInputChosen = true }, p).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Audio, f with { AudioInputChosen = true }).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Audio, f with { AudioInputs = 0 }, p).State);
        Assert.Equal(GuideState.Ok, Ev(GuideStep.Audio, f with { AudioInputs = 0, AudioFromNetwork = true }).State);
        Assert.True(SetupGuide.AudioLevel(-35, -12).Ok);
        Assert.False(SetupGuide.AudioLevel(-90, -80).Ok);
        Assert.False(SetupGuide.AudioLevel(-6, 0).Ok);
    }

    [Fact]
    public void ReteSpentaNonUsata()
    {
        var f = new SetupFacts { Call = "IC8TEM" };
        var r = Ev(GuideStep.Network, f);
        Assert.Equal(GuideState.Unused, r.State); Assert.Contains("Nessun servizio riceve", r.Text); Assert.Contains("Collegamenti a internet", r.Text);
        Assert.Contains("Club Log", Ev(GuideStep.Network, f with { Outgoing = new[] { "Club Log" } }).Text);
        Assert.Equal(GuideState.Ok, Ev(GuideStep.Network, f with { ClusterOn = true, ClusterHost = "dxc.ve7cc.net:23" }).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Network, f with { ClusterOn = true }).State);
    }

    [Fact]
    public void CopiaBancheDatiERotori()
    {
        var f = new SetupFacts { LogFolder = Path.Combine(_dir, "log"), Cty = Cty.Value, HasMasterDb = true };
        Assert.Equal(GuideState.Check, Ev(GuideStep.Backup, f).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Backup, f with { BackupFolder = Path.Combine(_dir, "log") + Path.DirectorySeparatorChar, BackupFolderExists = true }).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Backup, f with { BackupFolder = _dir, BackupFolderExists = false }).State);
        Assert.Equal(GuideState.Ok, Ev(GuideStep.Backup, f with { BackupFolder = _dir, BackupFolderExists = true }).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Databases, f).State);                                 // ora non controllata
        Assert.Equal(GuideState.Ok, Ev(GuideStep.Databases, f with { ClockOffsetS = 0.3 }).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Databases, f with { ClockOffsetS = -75 }).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.Databases, f with { ClockOffsetS = 0, HasMasterDb = false }).State);
        Assert.Equal(GuideState.Unused, Ev(GuideStep.RotorAmp, f).State);
        Assert.Equal(GuideState.Check, Ev(GuideStep.RotorAmp, f with { Devices = new[] { ("Rotore", "manca la porta COM") } }).State);
    }

    [Fact]
    public void IlRiepilogoElencaSoloQuelloCheResta()
    {
        var p = new SetupGuideProgress();
        foreach (var s in new[] { GuideStep.Radio, GuideStep.Transmit, GuideStep.Audio, GuideStep.Backup }) p.SetNotUsed(s, true);
        var f = new SetupFacts { Call = "IC8TEM", Locator = "JN70CN", Cty = Cty.Value, HasMasterDb = true, ClockOffsetS = 0, AudioInputs = 1 };
        Assert.Empty(SetupGuide.Remaining(f, p));
        Assert.Equal(new[] { GuideStep.Station, GuideStep.Macros }, SetupGuide.Remaining(f with { Locator = "", EmptyMacros = new[] { "CW F1" } }, p).Select(x => x.Step));
    }

    [Fact]
    public void AvantiEIndietroSiFermanoAiBordi()
    {
        Assert.Equal(17, SetupGuide.Steps.Count);
        Assert.Equal(GuideStep.Language, GuideOptions.Move(GuideStep.Language, -1, SetupGuide.Steps));
        Assert.Equal(GuideStep.Summary, GuideOptions.Move(GuideStep.Summary, 1, SetupGuide.Steps));
        Assert.Equal(GuideStep.Station, GuideOptions.Move(GuideStep.Language, 1, SetupGuide.Steps));
        Assert.All(SetupGuide.Steps, s => Assert.NotEmpty(SetupGuide.Title(s)));
    }
}
