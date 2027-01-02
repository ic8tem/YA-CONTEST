// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata: le pagine con le opzioni nuove (quali, quando, con che valori di serie) e la guida breve di chi aggiorna.
using System.Text.RegularExpressions;
using Xunit;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class GuideOptionsTests
{
    static string Repo { get { var d = AppContext.BaseDirectory; while (d != null && !File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d); return d!; } }
    static SetupFacts Station(params string[] bands) => new() { Bands = bands.ToList() };
    static readonly SetupFacts Hf = Station("80", "40", "20"), V144 = Station("20", "2");

    [Fact]
    public void OgniVoceEsisteNelleImpostazioniEIValoriDiSerieNonCambiano()
    {
        // YaContest.App non si compila qui: si guarda il sorgente
        var src = File.ReadAllText(Path.Combine(Repo, "src", "YaContest.App", "Settings.cs"));
        foreach (var o in GuideOptions.All)
        {
            var m = Regex.Match(src, $@"public bool {o.Key} \{{ get; set; \}}( = true;)?");
            Assert.True(m.Success, o.Key);
            Assert.Equal(o.Page != GuideStep.Options, m.Groups[1].Success);   // spente di serie = «Funzioni facoltative»
            Assert.NotEmpty(o.Text); Assert.NotEmpty(o.Title);
        }
        Assert.Equal(GuideOptions.All.Count, GuideOptions.All.Select(o => o.Key).Distinct().Count());
    }

    [Fact]
    public void SoloLePagineCheServonoEMostraTutto()
    {
        Assert.DoesNotContain(GuideStep.Vhf, GuideOptions.Pages(Hf, false, false));
        Assert.Contains(GuideStep.Vhf, GuideOptions.Pages(Hf, false, true));
        Assert.Contains(GuideStep.Vhf, GuideOptions.Pages(V144, false, false));
        Assert.Contains(GuideStep.Vhf, GuideOptions.Pages(Hf with { VhfContest = true }, false, false));
        Assert.Contains(GuideStep.Vhf, GuideOptions.Pages(new SetupFacts(), false, false));       // bande mai scelte: valgono tutte
        Assert.Equal(SetupGuide.Steps, GuideOptions.Pages(V144, false, false));                   // niente da mostrare in più
        Assert.Equal(SetupGuide.Steps, GuideOptions.Pages(Hf, true, true));
    }

    [Fact]
    public void GuidaBreveSoloNovita()
    {
        Assert.Equal(new[] { GuideStep.Alerts, GuideStep.Options, GuideStep.Summary }, GuideOptions.Pages(Hf, true, false));
        Assert.Equal(new[] { GuideStep.Alerts, GuideStep.Vhf, GuideStep.RotorAmp, GuideStep.Options, GuideStep.Summary }, GuideOptions.Pages(V144 with { Rotors = 1 }, true, false));
        Assert.Equal(GuideStep.Bands, GuideOptions.Pages(new SetupFacts(), true, false)[0]);
    }

    [Fact]
    public void RiprendeDallaPaginaOdaQuellaDopo()
    {
        var p = GuideOptions.Pages(Hf, true, false);
        Assert.Equal(GuideStep.Alerts, GuideOptions.Resume(GuideStep.Language, p));
        Assert.Equal(GuideStep.Options, GuideOptions.Resume(GuideStep.Vhf, p));                   // bande cambiate: la pagina VHF non c'è più
        Assert.Equal(GuideStep.Options, GuideOptions.Move(GuideStep.Alerts, 1, p));
        Assert.Equal(GuideStep.Alerts, GuideOptions.Move(GuideStep.Options, -1, p));
    }

    [Fact]
    public void VociSecondoBandeEApparati()
    {
        string[] Keys(GuideStep s, SetupFacts f, bool all = false) => GuideOptions.For(s, f, all).Select(o => o.Key).ToArray();
        Assert.Equal(new[] { "FreeEntry", "SpaceSkipsRst", "HeardOn" }, Keys(GuideStep.Options, Hf));
        Assert.Contains("BandmapHideFar", Keys(GuideStep.Options, V144));
        Assert.Contains("BandmapHideFar", Keys(GuideStep.Options, Hf, all: true));
        Assert.DoesNotContain("SsbWorkedGrey", Keys(GuideStep.Alerts, Hf));
        Assert.Contains("SsbWorkedGrey", Keys(GuideStep.Alerts, Hf with { VoiceMarks = true }));
        Assert.Empty(Keys(GuideStep.RotorAmp, V144));
    }

    [Fact]
    public void StatoDellePagine()
    {
        GuideResult Ev(GuideStep s, SetupFacts f) => SetupGuide.Evaluate(s, f, new());
        Assert.Equal("Tutte spente, come di serie.", Ev(GuideStep.Options, V144).Text);
        Assert.Contains("Spazio", Ev(GuideStep.Options, V144 with { On = k => k == "SpaceSkipsRst" }).Text);
        Assert.Equal("Tutto acceso, come di serie.", Ev(GuideStep.Vhf, V144 with { On = _ => true }).Text);
        Assert.Equal("Spento: Locatore mai sentito.", Ev(GuideStep.Vhf, V144 with { On = k => k != "MarkUnconfirmedLoc" }).Text);
        Assert.Equal("20 m, 144 MHz.", Ev(GuideStep.Bands, V144).Text);
        // una scelta non è mai «da controllare»: il riepilogo non la ricorda
        foreach (var s in new[] { GuideStep.Bands, GuideStep.Alerts, GuideStep.Vhf, GuideStep.Options })
            foreach (var f in new[] { new SetupFacts(), V144, V144 with { On = _ => true } }) Assert.NotEqual(GuideState.Check, Ev(s, f).State);
    }

    // ------------------------------------------------------------------ chi aggiorna
    [Fact]
    public void ChiAggiornaVedeLeNovitaUnaVoltaSola()
    {
        var p = SetupGuide.OnLoad(new(), settingsFileExisted: true);
        Assert.False(SetupGuide.ShowAtStart(p, true, false, false));
        Assert.False(SetupGuide.ShowNews(p, openedWithFile: false, contestRunning: true));        // mai in gara: resta per la volta dopo
        Assert.False(SetupGuide.ShowNews(p, openedWithFile: true, contestRunning: false));
        Assert.True(SetupGuide.ShowNews(p, false, false));
        p.NewsSeen(); p.NewsStep = "Vhf";                                                         // aperta e rimandata
        Assert.False(SetupGuide.ShowNews(p, false, false));
        Assert.Equal(GuideStep.Vhf, p.CurrentNews);
        p.News = SetupGuide.NewsVersion - 1; p.NewsOn = false;
        Assert.False(SetupGuide.ShowNews(p, false, false));
    }

    [Fact]
    public void InstallazioneNuovaHaSoloLaGuidaIntera()
    {
        var p = SetupGuide.OnLoad(null, settingsFileExisted: false);
        Assert.True(SetupGuide.ShowAtStart(p, true, false, false));
        Assert.False(SetupGuide.ShowNews(p, false, false));
        p.Done();
        Assert.False(SetupGuide.ShowNews(p, false, false));
        // guida intera mai finita in una versione di prima: torna quella, e finita vale anche per le novità
        var old = new SetupGuideProgress { Pending = true };
        Assert.False(SetupGuide.ShowNews(old, false, false));
        old.Done(); Assert.False(SetupGuide.ShowNews(old, false, false));
    }
}
