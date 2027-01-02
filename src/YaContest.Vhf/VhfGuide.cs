// YA-CONTEST — GPL-3.0-or-later
// Procedura guidata del modulo VHF, parte senza finestre: quali pagine servono, valori, stato e riepilogo. La finestra
// (VhfGuideWindow.cs) lavora su una copia delle impostazioni: «Avanti» conferma la pagina e la scrive in quelle vere,
// «Annulla» rimette tutto com'era all'apertura. Le password non compaiono in nessun testo.
using System.Globalization;
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Vhf.Kst;
using YaContest.Vhf.Tools;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf;

public enum VhfGuidePage { Link, Chat, Alerts, Planes, Antenna, Tour, Terrain, Panadapter, Extras }

/// <summary>A che punto è la procedura guidata: si salva nelle impostazioni del modulo. La pagina è scritta per nome.</summary>
public sealed class VhfGuideProgress
{
    /// <summary>La riga che la propone in cima alla finestra: finché non si toglie o non si arriva in fondo.</summary>
    public bool Offer { get; set; } = true;
    /// <summary>Pagina da cui riprendere (vuoto = la prima).</summary>
    public string Page { get; set; } = "";
    /// <summary>«Mostra tutto».</summary>
    public bool All { get; set; }
}

/// <summary>Quello che la guida guarda del collegamento con YA-CONTEST.</summary>
public sealed record VhfGuideFacts
{
    public bool Linked { get; init; }
    public string MyCall { get; init; } = "";
    public string MyLoc { get; init; } = "";
    public string Contest { get; init; } = "";
    public string Band { get; init; } = "";
    /// <summary>Bande del contest da 50 MHz in su; vuoto = nessun contest, valgono tutte.</summary>
    public IReadOnlyList<string> Bands { get; init; } = Array.Empty<string>();
    /// <summary>YA-CONTEST dice dove punta l'antenna.</summary>
    public bool Rotor { get; init; }
    /// <summary>YA-CONTEST può passare il suo SDR al modulo.</summary>
    public bool Panadapter { get; init; }
    /// <summary>Stanza della chat in cui si è adesso (0 = non collegato).</summary>
    public int Room { get; init; }
    public bool Eme => MoonEphemeris.IsEmeContest(Contest);
}

public sealed class VhfGuide
{
    /// <summary>Bande con la larghezza del fascio nelle impostazioni (le stesse della finestra «Impostazioni…»).</summary>
    public static readonly string[] BeamBands = { "6", "4", "2", "70cm", "23cm", "13cm", "3cm" };

    readonly VhfSettings _live, _start;
    readonly HashSet<VhfGuidePage> _done = new();
    /// <summary>I valori che si vedono nelle pagine, non ancora confermati.</summary>
    public VhfSettings Draft { get; }

    public VhfGuide(VhfSettings live) { _live = live; _start = Clone(live); Draft = Clone(live); }

    static VhfSettings Clone(VhfSettings s) => JsonSerializer.Deserialize<VhfSettings>(JsonSerializer.Serialize(s))!;

    public static string Title(VhfGuidePage p) => p switch
    {
        VhfGuidePage.Link => "Collegamento",
        VhfGuidePage.Chat => "Chat ON4KST",
        VhfGuidePage.Alerts => "Avvisi",
        VhfGuidePage.Planes => "Aerei",
        VhfGuidePage.Antenna => "Antenna",
        VhfGuidePage.Tour => "Giro d'ascolto",
        VhfGuidePage.Terrain => "Terreno e tropo",
        VhfGuidePage.Panadapter => "Panadapter",
        _ => "Funzioni facoltative",
    };

    // ------------------------------------------------------------------ pagine
    static double MHz(string band) => (Band.FromName(band)?.LowKHz ?? 0) / 1000;
    static bool Any(VhfGuideFacts f, Func<double, bool> which) => f.Bands.Count == 0 || f.Bands.Any(b => which(MHz(b)));
    /// <summary>Da 144 MHz in su e non via Luna: aerei, tropo, terreno e puntamento servono.</summary>
    static bool Ground144(VhfGuideFacts f) => !f.Eme && Any(f, m => m >= 100);

    /// <summary>Le pagine utili alle bande e agli apparati che ci sono; con <paramref name="all"/> tutte.</summary>
    public static List<VhfGuidePage> Pages(VhfGuideFacts f, bool all) => Enum.GetValues<VhfGuidePage>().Where(p => all || p switch
    {
        VhfGuidePage.Planes or VhfGuidePage.Terrain => Ground144(f),
        VhfGuidePage.Tour => f.Rotor && Ground144(f),
        VhfGuidePage.Panadapter => f.Panadapter,
        _ => true,
    }).ToList();

    public static List<string> Beams(VhfGuideFacts f, bool all) => BeamBands.Where(b => all || f.Bands.Count == 0 || f.Bands.Contains(b)).ToList();

    /// <summary>Pagina da cui riprendere, fra quelle che si vedono.</summary>
    public static VhfGuidePage Resume(VhfGuideProgress p, IReadOnlyList<VhfGuidePage> pages) =>
        Enum.TryParse<VhfGuidePage>(p.Page, out var at) && pages.Contains(at) ? at : pages[0];

    /// <summary>Funzioni facoltative utili qui: nome, spiegazione, valore. Di serie sono tutte spente.</summary>
    public static List<(string Name, string Text, Func<VhfSettings, bool> Get, Action<VhfSettings, bool> Set)> Extras(VhfGuideFacts f, bool all)
    {
        var l = new List<(string, string, Func<VhfSettings, bool>, Action<VhfSettings, bool>)>();
        if (all || Ground144(f))
        {
            l.Add(("Riflessi laterali (beta)", "Conta anche gli aerei fuori dalla linea diretta: tutti e due puntano l'aereo.", s => s.SideScatter, (s, v) => s.SideScatter = v));
            l.Add(("Terreno in alta risoluzione", "File circa 10 volte più grandi. Serve il terreno acceso e vale dalla prossima apertura del modulo.", s => s.DemGlo30, (s, v) => s.DemGlo30 = v));
        }
        if (all || !f.Eme && Any(f, m => m is >= 50 and < 100))
            l.Add(("Puntamento anche a 50 e 70 MHz", "Di serie i consigli di puntamento e il giro d'ascolto valgono da 144 MHz in su.", s => s.Pointing50, (s, v) => s.Pointing50 = v));
        return l;
    }

    // ------------------------------------------------------------------ valori
    /// <summary>Copia i valori di una pagina da <paramref name="a"/> a <paramref name="b"/>; il resto non si tocca.</summary>
    static void Copy(VhfGuidePage p, VhfSettings a, VhfSettings b)
    {
        switch (p)
        {
            case VhfGuidePage.Chat:
                b.KstCall = a.KstCall; b.KstPassword = a.KstPassword; b.KstRoom = a.KstRoom; b.KstAutoConnect = a.KstAutoConnect; b.KstReadFreqs = a.KstReadFreqs; break;
            case VhfGuidePage.Alerts:
                b.SkedAlert = a.SkedAlert; b.SkedLeadMinutes = a.SkedLeadMinutes; b.SkedRescue = a.SkedRescue; b.SkedSound = a.SkedSound; b.SkedRotate = a.SkedRotate;
                b.KstAlert = a.KstAlert; b.PlaneAlert = a.PlaneAlert; b.MainAlerts = a.MainAlerts; break;
            case VhfGuidePage.Planes:
                b.AdsbFi = a.AdsbFi; b.VrsUrl = a.VrsUrl; b.VrsUser = a.VrsUser; b.VrsPassword = a.VrsPassword;
                b.AirScout = a.AirScout; b.AirScoutHost = a.AirScoutHost; b.AirScoutPort = a.AirScoutPort; break;
            case VhfGuidePage.Antenna: b.BeamWidths = new(a.BeamWidths); b.AntennaM = a.AntennaM; b.BeamMaxKm = a.BeamMaxKm; break;
            case VhfGuidePage.Tour: b.TourKm = a.TourKm; b.TourSteps = a.TourSteps; b.TourCq = a.TourCq; b.TourCqCount = a.TourCqCount; break;
            case VhfGuidePage.Terrain: b.DemDownload = a.DemDownload; b.TropoDownload = a.TropoDownload; b.PointingTropo = a.PointingTropo; break;
            case VhfGuidePage.Panadapter: b.PanSpots = a.PanSpots; b.SkimmerOn = a.SkimmerOn; b.RttySkimmerOn = a.RttySkimmerOn; break;
            case VhfGuidePage.Extras: foreach (var e in Extras(new(), true)) e.Set(b, e.Get(a)); break;
        }
    }

    static bool Same(VhfGuidePage p, VhfSettings a, VhfSettings b)
    {
        VhfSettings x = new(), y = new(); Copy(p, a, x); Copy(p, b, y);
        return JsonSerializer.Serialize(x) == JsonSerializer.Serialize(y);
    }

    /// <summary>Scritta ma non ancora confermata con «Avanti».</summary>
    public bool Pending(VhfGuidePage p) => !Same(p, Draft, _live);
    /// <summary>Qualche pagina confermata ha cambiato le impostazioni.</summary>
    public bool Changed => _done.Any(p => !Same(p, _start, _live));

    /// <summary>«Avanti»: la pagina passa nelle impostazioni vere. Con un errore non cambia niente e torna la frase che lo spiega.</summary>
    public string? Confirm(VhfGuidePage p, VhfGuideFacts f)
    {
        Tidy(p, f);
        if (Problem(p, Draft) is { } bad) return bad;
        Copy(p, Draft, _live); _done.Add(p);
        return null;
    }

    /// <summary>«Salta»: quello che si è scritto in questa pagina si butta.</summary>
    public void Skip(VhfGuidePage p) => Copy(p, _live, Draft);

    /// <summary>«Annulla»: anche le pagine già confermate tornano com'erano all'apertura.</summary>
    public void Cancel()
    {
        foreach (var p in _done) Copy(p, _start, _live);
        _done.Clear();
    }

    public void Tidy(VhfGuidePage p, VhfGuideFacts f)
    {
        var d = Draft;
        if (p == VhfGuidePage.Chat)
        {
            d.KstCall = d.KstCall.Trim().ToUpperInvariant();
            if (d.KstCall.Length == 0 && d.KstPassword.Length > 0) d.KstCall = f.MyCall;   // lo dice il suggerimento nella casella vuota
        }
        else if (p == VhfGuidePage.Planes) { d.VrsUrl = d.VrsUrl.Trim(); d.AirScoutHost = d.AirScoutHost.Trim(); if (d.AirScoutHost.Length == 0) d.AirScoutHost = "127.0.0.1"; }
        else if (p == VhfGuidePage.Tour) d.TourSteps = d.TourSteps.Trim();
    }

    /// <summary>Che cosa non va nei valori della pagina; null = vanno bene.</summary>
    public static string? Problem(VhfGuidePage p, VhfSettings s)
    {
        switch (p)
        {
            case VhfGuidePage.Chat when s.KstPassword.Length > 0 && s.KstCall.Length == 0: return "Scrivi anche il nominativo con cui sei iscritto alla chat.";
            case VhfGuidePage.Chat when s.KstCall.Length > 0 && !LocatorDatabase.LooksLikeCall(s.KstCall.Trim().ToUpperInvariant()): return $"«{s.KstCall}» non sembra un nominativo: ricontrollalo.";
            case VhfGuidePage.Planes when s.VrsUrl.Length > 0 && !(Uri.TryCreate(s.VrsUrl, UriKind.Absolute, out var u) && u.Scheme is "http" or "https"): return "L'indirizzo del server VRS comincia con http:// o https://.";
            case VhfGuidePage.Planes when s.AirScout && s.AirScoutHost != "localhost" && !System.Net.IPAddress.TryParse(s.AirScoutHost, out _): return "Per AirScout scrivi l'indirizzo IP del PC dove gira: 127.0.0.1 è questo PC.";
            case VhfGuidePage.Tour when ListenTour.Parse(s.TourSteps, out var ok).Count == 0 || !ok: return "Tappe: scrivi azimut/secondi separati da virgole, es. 325/60, 0/60";
        }
        return null;
    }

    // ------------------------------------------------------------------ stato e riepilogo
    public static GuideResult State(VhfGuidePage p, VhfSettings s, VhfGuideFacts f, bool all = false)
    {
        if (Problem(p, s) is { } bad) return Check(bad);
        switch (p)
        {
            case VhfGuidePage.Link:
                if (!f.Linked) return Check("YA-CONTEST non risponde.");
                if (!Locator.IsValid(f.MyLoc)) return Check("Collegato, ma in YA-CONTEST manca il locatore della stazione: senza, niente distanze e direzioni.");
                return Ok($"{f.MyCall}, {f.MyLoc}" + (f.Contest.Length > 0 ? $", {f.Contest}" : ", nessun contest aperto") + (MHz(f.Band) >= 50 ? $", banda {TropoOutlook.BandLabel(f.Band)} MHz." : "."));
            case VhfGuidePage.Chat:
                if (s.KstCall.Length == 0 && s.KstPassword.Length == 0) return Off("Senza nominativo e password la chat resta spenta.");
                if (s.KstPassword.Length == 0) return Check("Manca la password.");
                return Ok($"{s.KstCall}, stanza {(s.KstRoom > 0 ? KstRooms.Name(s.KstRoom) : "automatica")}, " + (s.KstAutoConnect ? "si collega da sola all'avvio." : "si collega quando premi «Collega ON4KST»."));
            case VhfGuidePage.Alerts:
                if (!s.SkedAlert) return Off((s.KstAlert, s.PlaneAlert) switch
                {
                    (true, true) => "Solo chat e riflessi degli aerei: gli sked non avvisano.",
                    (true, false) => "Solo i messaggi della chat: gli sked non avvisano.",
                    (false, true) => "Solo i riflessi degli aerei: gli sked non avvisano.",
                    _ => "Nessun avviso a video.",
                });
                return Ok($"Sked: avviso {(s.SkedLeadMinutes == 1 ? "un minuto" : s.SkedLeadMinutes + " minuti")} prima e all'ora, " + (s.SkedSound ? "col suono." : "senza suono."));
            case VhfGuidePage.Planes:
                var src = new List<string>();
                if (s.AirScout) src.Add("AirScout");
                if (s.VrsUrl.Length > 0) src.Add("server VRS");
                if (s.AirplanesLiveKey.Length > 0) src.Add("airplanes.live");
                if (s.AdsbFi) src.Add("adsb.fi");
                if (s.OpenSkyClientId.Length > 0) src.Add("OpenSky");
                return src.Count == 0 ? Off("Nessuna fonte accesa: gli aerei non si vedono.") : Ok("In ordine: " + string.Join(", ", src) + ".");
            case VhfGuidePage.Antenna:
                var b = Beams(f, all).Select(x => $"{TropoOutlook.BandLabel(x)} MHz {BeamLobe.Beamwidth(s.BeamWidths, x).ToString("0", CultureInfo.InvariantCulture)}°").ToList();
                return Ok((b.Count > 0 ? "Fascio " + string.Join(", ", b) + "; " : "") + $"altezza {s.AntennaM:0} m; fino a {s.BeamMaxKm:0} km.");
            case VhfGuidePage.Tour:
                return Ok($"{ListenTour.Parse(s.TourSteps, out _).Count} tappe; " + (s.TourCq ? $"mentre chiami CQ gira ogni {s.TourCqCount} chiamate." : "mentre chiami CQ l'antenna sta ferma."));
            case VhfGuidePage.Terrain:
                return Ok($"Terreno {OnOff(s.DemDownload)}, mappe tropo {(s.TropoDownload ? "accese" : "spente")}.");
            case VhfGuidePage.Panadapter:
                return Ok($"Si apre quando vuoi tu. Skimmer CW {OnOff(s.SkimmerOn)}, RTTY {OnOff(s.RttySkimmerOn)}.");
            default:
                var on = Extras(f, all).Where(e => e.Get(s)).Select(e => e.Name).ToList();
                return on.Count == 0 ? Off("Tutte spente.") : Ok("Accese: " + string.Join(", ", on) + ".");
        }
    }

    static string OnOff(bool on) => on ? "acceso" : "spento";
    static GuideResult Ok(string t) => new(GuideState.Ok, t);
    static GuideResult Check(string t) => new(GuideState.Check, t);
    static GuideResult Off(string t) => new(GuideState.Unused, t);

    /// <summary>Riepilogo di quello che vale davvero (le pagine scritte ma non confermate lo dicono), tranne l'ultima pagina.</summary>
    public List<(VhfGuidePage Page, bool Pending, GuideResult Result)> Summary(VhfGuideFacts f, bool all) =>
        Pages(f, all).Where(p => p != VhfGuidePage.Extras).Select(p => (p, Pending(p), State(p, _live, f, all))).ToList();

    // ------------------------------------------------------------------ la riga che la propone
    /// <summary>
    /// C'è un contest in corso? QSO nell'ultima ora, o le date del regolamento. Se le date non si sanno, con dei QSO nel log
    /// si dice di sì: nel dubbio non si disturba.
    /// </summary>
    public static bool ContestRunning(ContestDefinition? def, string contest, int qsos, DateTime? lastQsoUtc, DateTime nowUtc)
    {
        if (lastQsoUtc is { } q && Math.Abs((nowUtc - q).TotalMinutes) < 60) return true;
        if (contest.Length == 0 || def?.IsStationLog == true) return false;
        return (def == null ? null : ContestPeriod.Running(def, "", Array.Empty<Qso>(), nowUtc, TimeSpan.Zero)) ?? qsos > 0;
    }
}

/// <summary>Stanza della chat ON4KST adatta alla banda: si propone, non si cambia mai da sola.</summary>
public static class KstRooms
{
    const int Microwave = 3;
    public static string Name(int id) => KstProtocol.Rooms.FirstOrDefault(r => r.Id == id).Name ?? "";

    /// <summary>Stanza giusta adesso: «Microonde» se il contest è tutto in microonde, se no quella della banda; 0 = in HF nessuna.</summary>
    public static int Wanted(string band, IReadOnlyCollection<string> contestBands) =>
        contestBands.Count > 0 && contestBands.All(b => KstProtocol.RoomForBand(b) == Microwave) ? Microwave
        : Band.FromName(band)?.LowKHz >= 50000 ? KstProtocol.RoomForBand(band) : 0;

    /// <summary>Stanza da proporre al posto di <paramref name="current"/>; null = va bene questa. EME e stanze HF scelte apposta non si discutono.</summary>
    public static int? Better(int current, string band, IReadOnlyCollection<string> contestBands, bool eme)
    {
        int now = current switch { 1 or 6 or 7 => 1, 2 or 8 or 9 => 2, Microwave => Microwave, _ => 0 };   // stesse bande, altre regioni
        int want = Wanted(band, contestBands);
        return eme || now == 0 || want == 0 || want == now ? null : want;
    }
}
