// YA-CONTEST — GPL-3.0-or-later
// Impostazioni del modulo VHF, nella stessa cartella del profilo di YA-CONTEST (modulo-vhf.json).
// Contengono credenziali (ON4KST, server VRS, OpenSky, chiave airplanes.live): restano solo su questo computer,
// non vanno nei log né nei file di diagnosi; su Linux/macOS il file è leggibile solo dall'utente (600).
using System.Text.Json;

namespace YaContest.Vhf;

public sealed class VhfSettings : YaContest.Panadapter.IPanadapterSettings
{
    /// <summary>Procedura guidata: dove si è arrivati, e la riga che la propone.</summary>
    public VhfGuideProgress Guide { get; set; } = new();
    // ON4KST
    public string KstCall { get; set; } = "";
    public string KstPassword { get; set; } = "";
    public int KstRoom { get; set; } = 0;            // 0 = automatica dalla banda
    public bool KstAutoConnect { get; set; }
    /// <summary>"telnet" = porta 23000 come NBMODES-IC8TEM (predefinito); "23001" = protocollo a campi di KST4Contest.</summary>
    public string KstMode { get; set; } = "telnet";
    /// <summary>Riconosce le frequenze scritte nei messaggi della chat e le manda a YA-CONTEST (panadapter e band map).</summary>
    public bool KstReadFreqs { get; set; } = true;
    // elenco utenti
    /// <summary>"nominativo", "azimut" o "distanza".</summary>
    public string UserSort { get; set; } = "nominativo";
    public int UserMaxKm { get; set; }               // 0 = nessun limite
    public bool UserHideAway { get; set; }
    /// <summary>Nasconde chi nel nome dichiara solo altre bande.</summary>
    public bool UserOnlyBand { get; set; }

    // aerei: fonti in ordine di prova
    public string VrsUrl { get; set; } = "";
    public string VrsUser { get; set; } = "";
    public string VrsPassword { get; set; } = "";
    public bool VrsUseGeoAlt { get; set; } = true;
    public bool AdsbFi { get; set; } = true;           // opendata.adsb.fi, senza chiave, uso personale
    public string AirplanesLiveKey { get; set; } = ""; // airplanes.live ora chiede una chiave (piano a pagamento)
    public string OpenSkyClientId { get; set; } = "";
    public string OpenSkyClientSecret { get; set; } = "";
    public int AirPollSeconds { get; set; } = 30;

    // AirScout
    public bool AirScout { get; set; } = true;
    public string AirScoutHost { get; set; } = "127.0.0.1";
    public int AirScoutPort { get; set; } = 9872;
    public string AirScoutClient { get; set; } = "KST";

    // terreno
    public bool DemDownload { get; set; }              // scaricare le tessere Copernicus (chiesto la prima volta)
    public bool DemGlo30 { get; set; }
    public double AntennaM { get; set; } = 10;
    public double KFactor { get; set; } = 4.0 / 3;
    public double CorridorKm { get; set; } = 25;
    /// <summary>Anche gli aerei fuori dalla linea diretta visti da tutti e due (beta).</summary>
    public bool SideScatter { get; set; }

    // sked
    /// <summary>Al clic su «Vai» il principale gira anche il rotore verso la stazione (se un rotore è configurato).</summary>
    public bool SkedRotate { get; set; } = true;
    /// <summary>Suono di sistema agli avvisi degli sked.</summary>
    public bool SkedSound { get; set; } = true;
    /// <summary>Avviso a video degli sked, che resta finché non si risponde.</summary>
    public bool SkedAlert { get; set; } = true;
    /// <summary>Primo avviso tanti minuti prima (il secondo è sempre all'ora).</summary>
    public int SkedLeadMinutes { get; set; } = 3;
    /// <summary>Avviso a video, senza suono, dei messaggi scritti a me e della chat caduta.</summary>
    public bool KstAlert { get; set; } = true;
    /// <summary>Avviso se due sked sono a meno di 5 minuti, e 5 minuti dopo l'ora se il QSO non c'è.</summary>
    public bool SkedRescue { get; set; } = true;
    /// <summary>Avviso a video, senza suono, un minuto prima del riflesso proposto per la stazione scelta.</summary>
    public bool PlaneAlert { get; set; } = true;
    /// <summary>Pulsanti coi messaggi pronti, uno per riga: «scritta | testo».</summary>
    public string KstButtons { get; set; } = YaContest.Core.Net.KstQuick.Default;
    /// <summary>Gli stessi avvisi anche nella finestra principale di YA-CONTEST.</summary>
    public bool MainAlerts { get; set; } = true;
    /// <summary>In contest, un messaggio con rapporto e numero (o locatore) chiede un secondo Invio.</summary>
    public bool KstExchangeCheck { get; set; } = true;

    // strumenti VHF (linguette Tropo, Nel fascio, Multibanda, MS/EME)
    /// <summary>Larghezza del fascio a −3 dB per banda (gradi).</summary>
    public Dictionary<string, double> BeamWidths { get; set; } = new() { ["6"] = 60, ["4"] = 50, ["2"] = 30, ["70cm"] = 20, ["23cm"] = 12, ["13cm"] = 8, ["3cm"] = 4 };
    public double BeamMaxKm { get; set; } = 1500;
    /// <summary>Nel fascio anche le stazioni delle banche dati dei locatori (non solo chat e cluster).</summary>
    public bool BeamUseDb { get; set; } = true;
    /// <summary>Linguetta «Puntamento» anche a 50 e 70 MHz (da 144 MHz in su c'è sempre).</summary>
    public bool Pointing50 { get; set; }
    /// <summary>Tappe del giro d'ascolto: azimut/secondi, separate da virgole (come i percorsi di YA-ROT).</summary>
    public string TourSteps { get; set; } = "0/60, 90/60, 180/60, 270/60";
    /// <summary>Raggio (km) entro cui si cercano i quadratini più popolati.</summary>
    public int TourKm { get; set; } = 750;
    /// <summary>Il giro d'ascolto gira anche mentre si chiama CQ. Spento di serie: durante il CQ l'antenna non si muove da sola.</summary>
    public bool TourCq { get; set; }
    /// <summary>CQ per ogni direzione, con la voce qui sopra accesa.</summary>
    public int TourCqCount { get; set; } = 3;
    /// <summary>La previsione tropo pesa sulla direzione consigliata.</summary>
    public bool PointingTropo { get; set; } = true;
    /// <summary>Scaricare i dati tropo: profili GFS della previsione propria, mappe Hepburn e F5LEN.</summary>
    public bool TropoDownload { get; set; } = true;
    /// <summary>Regioni delle mappe (chiavi di LIVETROPOVHF, separate da virgola).</summary>
    public string TropoRegions { get; set; } = "hep_eur,f5_eu";
    /// <summary>"media", "hepburn", "f5len" (come in LIVETROPOVHF) o "propria" (calcolata qui dal GFS: è quella di base).</summary>
    public string TropoSource { get; set; } = "propria";
    /// <summary>La sorgente di base è diventata la previsione propria: chi aveva «media», la base di prima, ci passa una volta sola.</summary>
    public bool TropoOwnBase { get; set; }
    /// <summary>Pulsante «Mappa tropo» in alto nella finestra.</summary>
    public bool TropoMap { get; set; } = true;
    /// <summary>Aprendo la mappa tropo i condotti si verificano da soli.</summary>
    public bool TropoDuctAuto { get; set; } = true;
    /// <summary>Quota del terreno alla stazione (m sul mare) per i condotti; null = dal terreno già scaricato o dal modello.</summary>
    public double? TropoGroundM { get; set; }
    public double TropoMapWidth { get; set; } = 700;
    public double TropoMapHeight { get; set; } = 860;
    public int TropoMapX { get; set; } = int.MinValue;
    public int TropoMapY { get; set; } = int.MinValue;
    /// <summary>Cartella di un LIVETROPOVHF installato (portatile): se ha mappe recenti in Dati si usano quelle.</summary>
    public string LiveTropoDir { get; set; } = "";
    /// <summary>Messaggio di QSY dell'aiuto multibanda ({freq} in MHz, {call}, {band}).</summary>
    public string QsyTemplate { get; set; } = "QSY {freq}?";
    /// <summary>Frequenze di QSY per banda, es. "70cm=432.200;23cm=1296.200" (vuoto = valori tipici).</summary>
    public string QsyFreqs { get; set; } = "";
    /// <summary>Gli sked multibanda partono fra questi minuti, uno ogni banda.</summary>
    public int MultibandSkedMinutes { get; set; } = 3;
    public double EmeMinEl { get; set; } = 5;
    /// <summary>Ultimo locatore scelto per MS/EME.</summary>
    public string MsEmeLocator { get; set; } = "";
    // panadapter (la sorgente e i transverter arrivano da YA-CONTEST; qui solo l'aspetto e lo skimmer)
    public int PanWfRowsPerSec { get; set; } = 12;
    public int PanAvg { get; set; } = 3;
    public string PanPalette { get; set; } = "blu notte";
    public bool PanSpots { get; set; } = true;
    public double PanFloorDb { get; set; } = -100;
    public double PanRangeDb { get; set; } = 50;
    public bool PanAutoFloor { get; set; }
    public double PanSpanHz { get; set; }                // larghezza mostrata intorno alla radio (Hz); 0 = tutta la banda
    public bool SkimmerOn { get; set; } = true;
    public bool RttySkimmerOn { get; set; } = true;
    public bool ScopeSkimmerOn { get; set; }          // il modulo non riceve lo scopio della radio

    // finestra
    public double Width { get; set; } = 1400;
    public double Height { get; set; } = 900;
    public int X { get; set; } = int.MinValue;
    public int Y { get; set; } = int.MinValue;

    public static string ConfigDir
    {
        get
        {
            // stessa regola di YA-CONTEST: portable.txt accanto all'eseguibile = profilo nella cartella del programma
            if (File.Exists(Path.Combine(AppContext.BaseDirectory, "portable.txt"))) return Path.Combine(AppContext.BaseDirectory, "profilo");
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YA-CONTEST");
        }
    }
    static string FilePath => Path.Combine(ConfigDir, "modulo-vhf.json");
    public static string DemDir => Path.Combine(ConfigDir, "dem");
    /// <summary>Elenchi degli sked, un file per sessione (log) di YA-CONTEST.</summary>
    public static string SkedDir => Path.Combine(ConfigDir, "sked");
    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public static VhfSettings Load()
    {
        try { if (File.Exists(FilePath)) return Parse(File.ReadAllText(FilePath)); }
        catch { }
        return Parse("{}");
    }

    internal static VhfSettings Parse(string json)
    {
        var s = JsonSerializer.Deserialize<VhfSettings>(json, Opts) ?? new();
        if (!s.TropoOwnBase) { s.TropoOwnBase = true; if (s.TropoSource == "media") s.TropoSource = Tools.VhfTools.OwnSource; }
        return s;
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(ConfigDir);
            var tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(this, Opts));
#if NET7_0_OR_GREATER
            if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(tmp, UnixFileMode.UserRead | UnixFileMode.UserWrite);
#endif
            File.Move(tmp, FilePath, true);
        }
        catch { }
    }
}
