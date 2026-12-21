// YA-CONTEST — GPL-3.0-or-later
// Impostazioni del modulo VHF, nella stessa cartella del profilo di YA-CONTEST (modulo-vhf.json).
// Contengono credenziali (ON4KST, server VRS, OpenSky, chiave airplanes.live): restano solo su questo computer,
// non vanno nei log né nei file di diagnosi; su Linux/macOS il file è leggibile solo dall'utente (600).
using System.Text.Json;

namespace YaContest.Vhf;

public sealed class VhfSettings : YaContest.Panadapter.IPanadapterSettings
{
    // ON4KST
    public string KstCall { get; set; } = "";
    public string KstPassword { get; set; } = "";
    public int KstRoom { get; set; } = 0;            // 0 = automatica dalla banda
    public bool KstAutoConnect { get; set; }
    /// <summary>"telnet" = porta 23000 come NBMODES-IC8TEM (predefinito); "23001" = protocollo a campi di KST4Contest.</summary>
    public string KstMode { get; set; } = "telnet";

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

    // sked
    /// <summary>Al clic su «Vai» il principale gira anche il rotore verso la stazione (se un rotore è configurato).</summary>
    public bool SkedRotate { get; set; } = true;
    /// <summary>Suono di sistema agli avvisi (un minuto prima e all'ora).</summary>
    public bool SkedSound { get; set; } = true;

    // panadapter (la sorgente e i transverter arrivano da YA-CONTEST; qui solo l'aspetto e lo skimmer)
    public int PanWfRowsPerSec { get; set; } = 12;
    public int PanAvg { get; set; } = 3;
    public string PanPalette { get; set; } = "blu notte";
    public bool PanSpots { get; set; } = true;
    public double PanFloorDb { get; set; } = -100;
    public double PanRangeDb { get; set; } = 50;
    public bool PanAutoFloor { get; set; }
    public bool SkimmerOn { get; set; } = true;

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
        try { if (File.Exists(FilePath)) return JsonSerializer.Deserialize<VhfSettings>(File.ReadAllText(FilePath), Opts) ?? new(); }
        catch { }
        return new();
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
