// YA-CONTEST — GPL-3.0-or-later
// «Collegamenti a internet»: l'elenco (YaContest.Core/Net/InternetLinks.cs) deve avere tutto quello che il codice apre. Un indirizzo o un
// file nuovo che usa la rete ferma queste prove finché non è dichiarato lì.
using System.Text.RegularExpressions;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class InternetLinksTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static string Name(string file) => Path.GetRelativePath(Path.Combine(Root(), "src"), file).Replace('\\', '/');

    /// <summary>I sorgenti senza commenti (nei commenti ci sono gli indirizzi delle fonti), file → testo.</summary>
    static readonly Lazy<Dictionary<string, string>> Code = new(() =>
        new[] { "*.cs", "*.axaml" }.SelectMany(p => Directory.GetFiles(Path.Combine(Root(), "src"), p, SearchOption.AllDirectories))
            .Where(f => !Regex.IsMatch(f, @"[\\/](obj|bin)[\\/]") && Path.GetFileName(f) != "InternetLinks.cs")
            .ToDictionary(Name, f => f.EndsWith(".cs") ? NoComments(File.ReadAllText(f)) : NoXmlns(File.ReadAllText(f))));

    static string NoComments(string t) => Regex.Replace(t, @"\$?@\$?""(?:[^""]|"""")*""|\$?""(?:\\.|[^""\\\n])*""|'(?:\\.|[^'\\\n])'|//[^\n]*|/\*[\s\S]*?\*/",
        m => m.Value.StartsWith("//") || m.Value.StartsWith("/*") ? " " : m.Value);
    static string NoXmlns(string t) => Regex.Replace(Regex.Replace(t, @"<!--[\s\S]*?-->", ""), @"xmlns(:\w+)?=""[^""]*""", "");

    /// <summary>Scritti nel codice ma mai contattati.</summary>
    static readonly string[] NotLinks =
    {
        "www.w3.org",   // nome del formato SVG (etichette QSL)
        "www.ari.it",   // il sito da non leggere mai (RulesWatcher)
    };

    /// <summary>Qui l'indirizzo lo scrive l'utente o sta nelle definizioni dei contest.</summary>
    static readonly string[] FromOutside =
    {
        "YaContest.App/AppServices.IfPan.cs", "YaContest.App/SubmissionPanel.cs", "YaContest.Radio/Audio/TciAudio.cs", "YaContest.Sdr/TciIq.cs", "YaContest.Vhf/VhfGuide.cs",
    };

    const string Tld = "com|org|net|it|de|info|io|eu|uk|gov|edu|hu|fi|ch|fr|ru|live|run|es|pt|pl|cz|at|be|nl|se|dk|us|ca|jp|dev|fm|me|tv";

    /// <summary>Gli indirizzi di un sorgente: scritti interi, con l'inizio fisso (<c>https://dati-{x}…</c>) o soli fra virgolette.</summary>
    internal static List<(string Host, bool Start)> Hosts(string code, out bool dynamic)
    {
        var l = new List<(string, bool)>(); dynamic = false;
        foreach (Match m in Regex.Matches(code, @"\b(?:https?|wss?|ftps?|telnet)://([^\s""'\\/{}<>()\[\]?#,;]*)(.?)", RegexOptions.IgnoreCase))
        {
            var h = Regex.Replace(m.Groups[1].Value.ToLowerInvariant().Split('@')[^1], @":\d*$", "");
            if (h.Length == 0) dynamic = true;
            else if (Regex.IsMatch(h, "[a-z0-9]")) l.Add((h, m.Groups[2].Value == "{"));   // «http://…» è un esempio in un campo
        }
        foreach (Match m in Regex.Matches(code, $@"""([a-z0-9-]+(?:\.[a-z0-9-]+)*\.(?:{Tld}))(?::\d+)?""", RegexOptions.IgnoreCase)) l.Add((m.Groups[1].Value.ToLowerInvariant(), false));
        return l;
    }

    static readonly List<string> Declared = InternetLinks.All.SelectMany(l => l.Hosts).Distinct().ToList();
    static bool Known((string Host, bool Start) h) => NotLinks.Contains(h.Host) || Declared.Any(d => h.Start ? d.StartsWith(h.Host) : d == h.Host || d.EndsWith("." + h.Host));

    [Fact]
    public void Ogni_indirizzo_del_codice_e_dichiarato()
    {
        var bad = new List<string>();
        foreach (var (f, t) in Code.Value)
        {
            bad.AddRange(Hosts(t, out var dynamic).Where(h => !Known(h)).Select(h => $"{f}: {h.Host} non è in InternetLinks.All"));
            if (dynamic && !FromOutside.Contains(f)) bad.Add($"{f}: indirizzo composto nel codice, da dichiarare");
        }
        Assert.Empty(bad);
    }

    [Theory]
    [InlineData("var u = \"https://nuovo.example.com/x\";", "nuovo.example.com", false)]
    [InlineData("var u = $\"https://dati-{n}.example.com\";", "dati-", true)]
    [InlineData("const string H = \"nodo.example.net:7300\";", "nodo.example.net", false)]
    [InlineData("new Uri(\"ws://utente:parola@casa.example.it:80/\")", "casa.example.it", false)]
    public void La_ricerca_trova_gli_indirizzi(string code, string host, bool start) => Assert.Equal((host, start), Assert.Single(Hosts(NoComments(code), out _)));

    [Fact]
    public void La_ricerca_salta_i_commenti_e_vede_quelli_composti()
    {
        Assert.Empty(Hosts(NoComments("int a; // https://fonte.example.com\n/* https://altra.example.com */"), out var d)); Assert.False(d);
        Hosts(NoComments("var u = \"https://\" + host;"), out d); Assert.True(d);
        Assert.False(Known(("nuovo.example.com", false)));
    }

    [Fact]
    public void Ogni_indirizzo_dichiarato_si_usa_ancora()
    {
        var all = string.Join("\n", Code.Value.Values).ToLowerInvariant();
        Assert.Empty(Declared.Where(d => !all.Contains(d) && !(d.StartsWith("copernicus-dem-") && all.Contains("copernicus-dem-{"))));
    }

    /// <summary>I file che aprono la rete, e il collegamento dell'elenco a cui servono. «-» = solo dentro questo PC o strumento comune.</summary>
    static readonly Dictionary<string, string> Channels = new()
    {
        ["YaContest.App/AppServices.cs"] = "banche-dati", ["YaContest.App/AppServices.IfPan.cs"] = "apparecchi", ["YaContest.App/AppServices.Moon.cs"] = "vento",
        ["YaContest.App/AppUpdate.cs"] = "versione", ["YaContest.App/MainWindow.cs"] = "github kofi iota qrz-pagina", ["YaContest.App/SubmissionPanel.cs"] = "siti-contest",
        ["YaContest.App/MainWindow.Activation.cs"] = "attivazioni", ["YaContest.App/MainWindow.Map.cs"] = "tabellone",
        ["YaContest.App/Untested.cs"] = "github", ["YaContest.App/UpdateTrial.cs"] = "versione",
        ["YaContest.Core/MultiOp/PeerDiscovery.cs"] = "postazioni", ["YaContest.Core/MultiOp/PeerLink.cs"] = "postazioni", ["YaContest.Core/MultiOp/PeerLink.Line.cs"] = "postazioni",
        ["YaContest.Core/MultiOp/PeerProtocol.cs"] = "postazioni",
        ["YaContest.Core/Net/ClubLogClient.cs"] = "clublog", ["YaContest.Core/Net/ClusterClient.cs"] = "cluster", ["YaContest.Core/Net/Https.cs"] = "-",
        ["YaContest.Core/Net/N1mmBroadcaster.cs"] = "udp", ["YaContest.Core/Net/NtpClock.cs"] = "ora", ["YaContest.Core/Net/QrzClient.cs"] = "qrz-cerca",
        ["YaContest.Core/Net/QrzLogbookClient.cs"] = "qrz-log", ["YaContest.Core/Net/QsoRoutes.cs"] = "udp", ["YaContest.Core/Net/RulesWatcher.cs"] = "-",   // solo il lavoro di GitHub
        ["YaContest.Core/Net/ScoreUploader.cs"] = "punteggio", ["YaContest.Core/Net/VhfLink.cs"] = "-", ["YaContest.Core/Net/WsjtxUdp.cs"] = "udp",
        ["YaContest.Radio/Audio/TciAudio.cs"] = "apparecchi", ["YaContest.Radio/Hamlib/HamlibBridge.cs"] = "apparecchi", ["YaContest.Radio/Icom/IcomLanTransport.cs"] = "apparecchi",
        ["YaContest.Radio/Icom/IcomUdpStream.cs"] = "apparecchi", ["YaContest.Radio/IpTrx/IpTrxClient.cs"] = "apparecchi", ["YaContest.Radio/IpTrx/IpTrxSecureChannel.cs"] = "apparecchi",
        ["YaContest.Radio/Kenwood/KenwoodLanAudio.cs"] = "apparecchi", ["YaContest.Radio/Kenwood/KenwoodLanTransport.cs"] = "apparecchi", ["YaContest.Radio/Ports/IPortTransport.cs"] = "apparecchi",
        ["YaContest.Radio/Rig/RigctldRig.cs"] = "apparecchi", ["YaContest.Radio/Rotators/OtherRotators.cs"] = "apparecchi", ["YaContest.Sdr/TciIq.cs"] = "apparecchi",
        ["YaContest.Vhf/Air/AircraftFeed.cs"] = "vhf-aerei vhf-aerei-live vhf-opensky vhf-vrs", ["YaContest.Vhf/Air/AirScoutUdp.cs"] = "vhf-airscout", ["YaContest.Vhf/Dem/CopernicusDem.cs"] = "vhf-terreno",
        ["YaContest.Vhf/Kst/KstClient.cs"] = "vhf-chat", ["YaContest.Vhf/Kst/KstTelnet.cs"] = "vhf-chat", ["YaContest.Vhf/MainLink.cs"] = "-", ["YaContest.Vhf/Tools/VhfTools.Tropo.cs"] = "vhf-tropo",
    };

    [Fact]
    public void Ogni_file_che_apre_la_rete_ha_il_suo_collegamento()
    {
        var found = Code.Value.Where(c => Regex.IsMatch(c.Value, @"new HttpClient|Https\.Client\(|TcpClient|TcpListener|UdpClient|ClientWebSocket|\bDns\.|new Socket\(|LaunchUriAsync")).Select(c => c.Key).ToList();
        Assert.Empty(found.Except(Channels.Keys));
        var ids = InternetLinks.All.Select(l => l.Id).ToHashSet();
        Assert.All(Channels.Values.Where(v => v != "-").SelectMany(v => v.Split(' ')), id => Assert.Contains(id, ids));
    }

    [Fact]
    public void Gli_interruttori_sono_quelli_delle_impostazioni()
    {
        var src = File.ReadAllText(Path.Combine(Root(), "src", "YaContest.App", "Settings.cs"));
        foreach (var l in InternetLinks.All.Where(l => l.Group != LinkGroup.Vhf))
        {
            if (l.Key.Length > 0) Assert.Matches($@"public bool {l.Key} \{{ get; set; \}}", src);
            foreach (var n in l.Needs ?? Array.Empty<string>()) Assert.Matches($@"public string {n} \{{ get; set; \}}", src);
        }
        Assert.Equal(InternetLinks.All.Count, InternetLinks.All.Select(l => l.Id).Distinct().Count());
        Assert.All(InternetLinks.All, l => { Assert.NotEmpty(l.Sends); Assert.NotEmpty(l.To); Assert.NotEmpty(l.When); });
        // «Apri…» porta a una linguetta che c'è
        var dlg = File.ReadAllText(Path.Combine(Root(), "src", "YaContest.App", "Dialogs.cs"));
        Assert.All(InternetLinks.All.Where(l => l.Open.StartsWith("Rete:")), l => Assert.Contains($"Section(\"{l.Open[5..]}", dlg));
    }

    static InternetLink L(string id) => InternetLinks.All.Single(l => l.Id == id);

    [Fact]
    public void Stato_di_un_collegamento()
    {
        var f = new InternetFacts();
        Assert.Equal(LinkState.Off, InternetLinks.State(L("clublog"), f).State);
        Assert.Equal(LinkState.Missing, InternetLinks.State(L("clublog"), f with { On = k => k == "ClubLogEnabled", Filled = k => k == "ClubLogEmail" }).State);
        Assert.Equal(LinkState.On, InternetLinks.State(L("clublog"), f with { On = k => k == "ClubLogEnabled", Filled = _ => true }).State);
        Assert.Equal(LinkState.On, InternetLinks.State(L("punteggio"), f with { Active = new[] { "punteggio" } }).State);
        Assert.Equal(LinkState.Click, InternetLinks.State(L("lotw"), f).State);
        Assert.Equal(LinkState.Missing, InternetLinks.State(L("vhf-tropo"), f with { Vhf = null }).State);
        Assert.True(InternetLinks.Summary(f).Ok);
        Assert.False(InternetLinks.Summary(f with { On = k => k == "QrzLookup" }).Ok);
        Assert.Equal(GuideState.Check, SetupGuide.Evaluate(GuideStep.Internet, new SetupFacts { Internet = () => f with { On = k => k == "QrzLookup" } }, new()).State);
    }

    [Fact]
    public void Scelte_del_modulo_VHF_lette_dal_suo_file()
    {
        var v = VhfInternet.Parse("""{"AdsbFi":false,"KstAutoConnect":true,"KstCall":"IC8TEM","KstPassword":"","CifraKstPassword":"w1:AQ","VrsUrl":"","Altro":{"x":1}}""");
        Assert.False(v.On("AdsbFi")); Assert.True(v.On("TropoDownload")); Assert.False(v.On("DemDownload"));
        Assert.True(v.Filled("KstPassword")); Assert.False(v.Filled("VrsUrl"));
        var f = new InternetFacts { Vhf = v };
        Assert.Equal(LinkState.On, InternetLinks.State(L("vhf-chat"), f).State);
        Assert.Equal(LinkState.Off, InternetLinks.State(L("vhf-vrs"), f).State);

        var dir = Directory.CreateTempSubdirectory("ya-vhf-").FullName;
        try
        {
            Assert.True(VhfInternet.Read(dir)!.On("AdsbFi"));   // mai aperto: valori di serie
            File.WriteAllText(Path.Combine(dir, VhfInternet.FileName), "{ rotto"); Assert.Null(VhfInternet.Read(dir));
        }
        finally { Directory.Delete(dir, true); }
    }
}
