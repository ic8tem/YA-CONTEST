// YA-CONTEST — GPL-3.0-or-later
// Collegamenti a internet: l'elenco completo di quello che il programma e il modulo VHF aprono, con che cosa mandano, a chi e quando.
// Un collegamento nuovo si dichiara qui: una prova (InternetLinksTests) legge il codice e si ferma su un indirizzo che non c'è.
// Gli interruttori sono quelli di sempre, nelle impostazioni: qui c'è solo il loro nome.
using System.Text.Json;
using YaContest.Core.Data;

namespace YaContest.Core.Net;

public enum LinkGroup { Automatic, Service, Station, Vhf, Browser }

public enum LinkState { Off, On, Missing, Click }

/// <param name="Sends">Che cosa esce dal PC.</param>
/// <param name="To">A chi arriva.</param>
/// <param name="Hosts">Gli indirizzi scritti nel codice.</param>
/// <param name="Key">L'interruttore: nome della proprietà sì/no in Settings (o in VhfSettings per il modulo VHF); vuoto = non ne ha uno solo.</param>
/// <param name="Needs">Impostazioni di testo senza le quali, anche acceso, non si collega. Senza <paramref name="Key"/>: è acceso se ci sono.</param>
/// <param name="Open">Dove si cambia: «Finestra:linguetta»; vuoto = basta l'interruttore.</param>
/// <param name="OffText">Che cosa resta possibile da spento.</param>
public sealed record InternetLink(string Id, LinkGroup Group, string Name, string To, string Sends, string When, string[] Hosts,
    string Key = "", string[]? Needs = null, string Open = "", string OffText = "");

/// <summary>Le scelte di adesso, lette dalla finestra. Di password e chiavi si sa solo se ci sono.</summary>
public sealed record InternetFacts
{
    public Func<string, bool> On { get; init; } = _ => false;
    public Func<string, bool> Filled { get; init; } = _ => false;
    /// <summary>Collegamenti accesi che non hanno un interruttore solo (punteggio, rete fra PC, apparecchi, UDP).</summary>
    public IReadOnlyCollection<string> Active { get; init; } = Array.Empty<string>();
    /// <summary>Le scelte del modulo VHF; null = il suo file non si legge.</summary>
    public VhfInternet? Vhf { get; init; } = new();
}

public static class InternetLinks
{
    public static readonly IReadOnlyList<InternetLink> All = new InternetLink[]
    {
        // ---- da soli
        new("versione", LinkGroup.Automatic, "Versione nuova del programma", "GitHub", "Niente di tuo: solo nome e versione del programma.",
            "All'avvio e ogni 6 ore, mai in gara.", new[] { "api.github.com" }, "AutoCheckAppUpdates", Open: "Rete:Aggiornamento automatico", OffText: "Puoi cercarla tu da Aiuto › Aggiornamenti."),
        new("regole", LinkGroup.Automatic, "Regole dei contest", "GitHub", "Niente di tuo: solo nome e versione del programma.",
            "All'avvio e ogni 6 ore, mai in gara.", new[] { "api.github.com" }, "RulesAutoUpdate", Open: "Rete:Regole dei contest", OffText: "Puoi cercarle tu da Aiuto › Controlla adesso le regole dei contest."),
        new("banche-dati", LinkGroup.Automatic, "Paesi e nominativi (cty.dat, MASTER.SCP)", "country-files.com e supercheckpartial.com", "Niente di tuo: scarica due file.",
            "All'avvio, se sono passati 7 giorni dall'ultima volta.", new[] { "www.country-files.com", "www.supercheckpartial.com" }, "AutoUpdateDatabases", OffText: "Puoi scaricarli tu da Impostazioni › Banche dati."),
        new("ora", LinkGroup.Automatic, "Ora esatta", "pool.ntp.org e time.google.com", "Niente di tuo: chiede che ora è.",
            "All'avvio e ogni ora.", new[] { "pool.ntp.org", "time.google.com" }, "ClockCheckNtp", OffText: "Se l'orologio del PC sbaglia, il programma non lo sa."),
        new("vento", LinkGroup.Automatic, "Vento forte sull'antenna", "open-meteo.com", "Il centro del tuo quadrato a 4 caratteri (per esempio JN70), non la tua posizione.",
            "Ogni 15 minuti, solo se c'è un rotore.", new[] { "api.open-meteo.com" }, "WindWarn", Open: "Rotori"),

        // ---- servizi che scegli tu
        new("cluster", LinkGroup.Service, "Cluster e RBN", "Il nodo scelto", "Il tuo nominativo, e gli spot e i comandi che mandi tu.",
            "All'avvio, e resta collegato.", new[] { "dxc.ve7cc.net", "telnet.reversebeacon.net" }, "ClusterAutoConnect", new[] { "ClusterHost", "GeneralCall" }, "Rete:Cluster"),
        new("punteggio", LinkGroup.Service, "Punteggio in linea", "contestonlinescore.com, contest.run e i server che aggiungi tu", "Nominativo, categoria, QSO, moltiplicatori e punti, e il tuo accesso al servizio. A contest.run la password viaggia in chiaro.",
            "Ogni pochi minuti, nei contest in cui l'hai acceso.", new[] { "contestonlinescore.com", "contest.run", "hamscore.com", "contestscope.com" }, Open: "Rete:Punteggio online"),
        new("clublog", LinkGroup.Service, "Club Log", "clublog.org", "I QSO, il nominativo e il tuo accesso a Club Log.",
            "A ogni QSO in modalità DXpedition, o in tutti i contest se lo scegli.", new[] { "clublog.org" }, "ClubLogEnabled", new[] { "ClubLogEmail", "ClubLogPassword", "ClubLogApiKey" }, "Rete:Club Log"),
        new("qrz-cerca", LinkGroup.Service, "Ricerca su QRZ.com", "qrz.com", "I nominativi che scrivi e il tuo accesso a QRZ.",
            "Mentre scrivi un nominativo.", new[] { "xmldata.qrz.com" }, "QrzLookup", new[] { "QrzUser", "QrzPassword" }, "Rete:QRZ.com"),
        new("qrz-log", LinkGroup.Service, "Logbook di QRZ.com", "qrz.com", "I QSO e la chiave del tuo logbook.",
            "A ogni QSO nel log di stazione e in DXpedition; in gara solo se lo scegli.", new[] { "logbook.qrz.com" }, "QrzLogbookUpload", new[] { "QrzLogbookKey" }, "Rete:QRZ.com", "Puoi mandarli tu da «Invia i QSO a LoTW e QRZ»."),
        new("lotw", LinkGroup.Service, "LoTW", "ARRL, col programma TQSL", "I QSO firmati col tuo certificato. Li manda TQSL, non YA-CONTEST.",
            "Solo quando premi «Invia» in «Invia i QSO a LoTW e QRZ».", Array.Empty<string>()),

        // ---- indirizzi tuoi: di solito restano in casa, ma possono uscire su internet
        new("postazioni", LinkGroup.Station, "Rete fra postazioni", "I PC della tua stazione", "Log, frequenze e messaggi.",
            "Finché è acceso. Esce su internet solo se scrivi un indirizzo fuori casa o accendi «Da altre case».", Array.Empty<string>(), Open: "Rete:Multi-operatore"),
        new("apparecchi", LinkGroup.Station, "Radio, rotori e amplificatori in rete", "L'indirizzo che scrivi tu", "Comandi, audio e l'accesso all'apparecchio.",
            "Finché l'apparecchio è scelto nelle impostazioni.", Array.Empty<string>(), Open: "Radio"),
        new("udp", LinkGroup.Station, "Altri programmi (UDP: N1MM, WSJT-X, QLog)", "L'indirizzo che scrivi tu; di serie solo questo PC", "I QSO e la frequenza.",
            "A ogni QSO e a ogni cambio di frequenza.", Array.Empty<string>(), Open: "Rete:Altri programmi"),

        // ---- modulo VHF
        new("vhf-aerei", LinkGroup.Vhf, "Aerei da adsb.fi", "adsb.fi", "Il punto a metà fra te e il corrispondente, e un raggio.",
            VhfOpen + "quando guardi gli aerei verso una stazione.", new[] { "opendata.adsb.fi" }, "AdsbFi", Open: "VHF:Planes"),
        new("vhf-aerei-live", LinkGroup.Vhf, "Aerei da airplanes.live", "airplanes.live", "Il punto a metà fra te e il corrispondente, un raggio e la tua chiave.",
            VhfOpen + "quando guardi gli aerei verso una stazione.", new[] { "api.airplanes.live" }, Needs: new[] { "AirplanesLiveKey" }, Open: "VHF:Planes"),
        new("vhf-opensky", LinkGroup.Vhf, "Aerei da OpenSky", "opensky-network.org", "Il rettangolo fra te e il corrispondente e il tuo accesso.",
            VhfOpen + "quando guardi gli aerei verso una stazione.", new[] { "opensky-network.org", "auth.opensky-network.org" }, Needs: new[] { "OpenSkyClientId" }, Open: "VHF:Planes"),
        new("vhf-vrs", LinkGroup.Vhf, "Aerei da un server VRS", "Il server che scrivi tu", "Il rettangolo fra te e il corrispondente e l'accesso a quel server.",
            VhfOpen + "quando guardi gli aerei verso una stazione.", Array.Empty<string>(), Needs: new[] { "VrsUrl" }, Open: "VHF:Planes"),
        new("vhf-airscout", LinkGroup.Vhf, "AirScout (UDP)", "L'indirizzo che scrivi tu; di serie solo questo PC", "I due nominativi e i due locatori.",
            VhfOpen + "quando guardi gli aerei verso una stazione.", Array.Empty<string>(), "AirScout", Open: "VHF:Planes"),
        new("vhf-chat", LinkGroup.Vhf, "Chat ON4KST", "on4kst.org e chi è in chat", "Nominativo e password, e i messaggi che scrivi tu. Viaggiano in chiaro.",
            VhfOpen + "da solo all'apertura se acceso.", new[] { "www.on4kst.org" }, "KstAutoConnect", new[] { "KstCall", "KstPassword" }, "VHF:Chat", "Ti colleghi tu con «Collega ON4KST»."),
        new("vhf-tropo", LinkGroup.Vhf, "Previsioni tropo", "NOAA, open-meteo.com, f5len.org e dxinfocentre.com", "I riquadri e i punti della zona intorno a te per cui servono i dati.",
            VhfOpen + "al massimo ogni 6 ore.", new[] { "nomads.ncep.noaa.gov", "api.open-meteo.com", "tropo.f5len.org", "www.dxinfocentre.com" }, "TropoDownload", Open: "VHF:Terrain", OffText: "Puoi aggiornarle tu col loro pulsante."),
        new("vhf-terreno", LinkGroup.Vhf, "Terreno Copernicus", "Amazon (dati pubblici Copernicus)", "I nomi dei quadrati di un grado lungo il percorso.",
            VhfOpen + "quando serve un quadrato che non c'è ancora sul PC.", new[] { "copernicus-dem-30m.s3.amazonaws.com", "copernicus-dem-90m.s3.amazonaws.com" }, "DemDownload", Open: "VHF:Terrain"),

        // ---- solo con un clic, nel browser
        new("github", LinkGroup.Browser, "Pagina del programma e segnalazioni", "GitHub", "Quello che scrivi e controlli tu prima di mandarlo.",
            "Quando lo apri dal menu Aiuto.", new[] { "github.com" }),
        new("kofi", LinkGroup.Browser, "Ko-fi", "ko-fi.com", "Niente dal programma.", "Quando lo apri tu.", new[] { "ko-fi.com" }),
        new("iota", LinkGroup.Browser, "Elenco IOTA", "iota-world.org", "Niente dal programma.", "Quando lo apri tu.", new[] { "www.iota-world.org" }),
        new("qrz-pagina", LinkGroup.Browser, "Pagina di una stazione su QRZ.com", "qrz.com", "Il nominativo della stazione.", "Quando la apri tu.", new[] { "www.qrz.com" }),
        new("attivazioni", LinkGroup.Browser, "Siti di POTA, SOTA, WWFF e castelli", "pota.app, sotadata.org.uk, wwff.co e diplomaradio.it", "Niente dal programma: il file lo carichi tu.", "Quando premi il pulsante del sito dopo l'esportazione.",
            new[] { "pota.app", "www.sotadata.org.uk", "wwff.co", "www.diplomaradio.it" }),
        new("tabellone", LinkGroup.Browser, "Tabellone dei punteggi", "contestonlinescore.com, contest.run o il server che hai aggiunto tu", "Niente dal programma.", "Quando la apri tu.", new[] { "contestonlinescore.com", "contest.run" }),
        new("siti-contest", LinkGroup.Browser, "Regolamenti e invio del log", "Il sito o la posta del contest", "Niente dal programma: il log lo carichi tu.", "Quando premi «Apri».", Array.Empty<string>()),
    };

    const string VhfOpen = "Solo col modulo VHF aperto: ";

    public static string Title(LinkGroup g) => g switch
    {
        LinkGroup.Automatic => "Partono da soli",
        LinkGroup.Service => "Servizi che scegli tu",
        LinkGroup.Station => "Indirizzi tuoi (di solito in casa)",
        LinkGroup.Vhf => "Modulo VHF",
        _ => "Solo con un clic, nel browser",
    };

    public static (LinkState State, string Text) State(InternetLink l, InternetFacts f)
    {
        if (l.Group == LinkGroup.Browser || l.Id == "lotw") return (LinkState.Click, "Solo quando lo chiedi tu.");
        if (l.Group == LinkGroup.Vhf && f.Vhf == null) return (LinkState.Missing, "Le impostazioni del modulo VHF non si leggono: guarda nella sua finestra.");
        Func<string, bool> on = l.Group == LinkGroup.Vhf ? f.Vhf!.On : f.On, filled = l.Group == LinkGroup.Vhf ? f.Vhf!.Filled : f.Filled;
        var needs = l.Needs ?? Array.Empty<string>();
        bool isOn = l.Key.Length > 0 ? on(l.Key) : needs.Length > 0 ? needs.All(filled) : f.Active.Contains(l.Id);
        if (!isOn) return (LinkState.Off, l.OffText.Length > 0 ? "Spento. " + l.OffText : "Spento.");
        return needs.All(filled) ? (LinkState.On, "Acceso.") : (LinkState.Missing, "Acceso, ma mancano dei dati: non si collega.");
    }

    /// <summary>Stato della pagina nella verifica guidata.</summary>
    public static (bool Ok, string Text) Summary(InternetFacts f)
    {
        var l = All.Select(x => (Link: x, State(x, f).State)).ToList();
        var miss = l.Where(x => x.State == LinkState.Missing).Select(x => x.Link.Name).ToList();
        if (miss.Count > 0) return (false, "Da guardare: " + string.Join(", ", miss) + ".");
        int on = l.Count(x => x.State == LinkState.On);
        return (true, on == 0 ? "Tutto spento." : on == 1 ? "Un collegamento acceso." : $"{on} collegamenti accesi.");
    }
}

/// <summary>Gli interruttori del modulo VHF che riguardano internet, letti dal suo file senza cambiarlo. I valori di serie sono quelli di VhfSettings.</summary>
public sealed class VhfInternet
{
    public const string FileName = "modulo-vhf.json";
    /// <summary>Accesi di serie.</summary>
    public static readonly string[] DefaultOn = { "AdsbFi", "AirScout", "TropoDownload" };

    readonly Dictionary<string, bool> _on = new();
    readonly HashSet<string> _filled = new();

    public bool On(string key) => _on.TryGetValue(key, out var v) ? v : DefaultOn.Contains(key);
    public bool Filled(string key) => _filled.Contains(key);

    /// <summary>Il file manca: valori di serie. Non si legge: null.</summary>
    public static VhfInternet? Read(string profile)
    {
        var path = Path.Combine(profile, FileName);
        try { return File.Exists(path) ? Parse(File.ReadAllText(path)) : new(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return null; }
    }

    public static VhfInternet Parse(string json)
    {
        var r = new VhfInternet();
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new JsonException("modulo VHF");
        foreach (var p in doc.RootElement.EnumerateObject())
            if (p.Value.ValueKind is JsonValueKind.True or JsonValueKind.False) r._on[p.Name] = p.Value.GetBoolean();
            // una password cifrata sta sotto «CifraNome», e il suo campo è vuoto
            else if (p.Value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(p.Value.GetString()))
                r._filled.Add(p.Name.StartsWith(SettingsSecrets.Mark, StringComparison.Ordinal) ? p.Name[SettingsSecrets.Mark.Length..] : p.Name);
        return r;
    }
}
