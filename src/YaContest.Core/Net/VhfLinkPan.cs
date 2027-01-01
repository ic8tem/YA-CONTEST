// YA-CONTEST — GPL-3.0-or-later
// Panadapter nel modulo VHF: messaggi del collegamento locale (vedi VhfLink.cs), compatibili all'indietro (chi non
// conosce un tipo lo ignora).
//
// Proprietà dell'SDR: un solo programma alla volta apre SDRplay o l'IC-7610.
//   ← {"t":"sdrclaim","source"}                  il modulo vuole il panadapter: il principale chiude il suo SDR
//   → {"t":"sdrgrant","ok","source","reason"}    risposta: ok = l'SDR è libero (source = sorgente da aprire)
//   ← {"t":"sdrrelease"}                          il modulo ha chiuso il suo SDR (anche quando si scollega)
//   → {"t":"sdrrevoke","reason"}                  il principale rivuole l'SDR: il modulo chiude e risponde sdrrelease
// Stato della radio e impostazioni (il principale le tiene, il modulo le usa):
//   → {"t":"rig","freqKHz","txKHz","split","mode","band","rigXvtr":{..},"sdrXvtr":{..},"source",...}  a ogni cambio
//   → {"t":"panspots","band","spots":[{freqKHz,call,spotter,comment,time,status,kst,src,text}]}  etichette (cluster,
//                                                 chat ON4KST, skimmer) con lo stato rispetto al log
// Comandi dal panadapter del modulo (li esegue il principale con le sue regole, segmenti dei beacon compresi):
//   ← {"t":"qsy","freqKHz"}   ← {"t":"splittx","freqKHz"}   ← {"t":"splitoff"}
//   ← {"t":"gospot","call","freqKHz","src"}       clic su un'etichetta: come nella band map
//   ← {"t":"skimspot","call","loc","freqKHz","wpm","snr","beacon","repeated"}  nominativo dello skimmer → band map
//   ← {"t":"opensettings","page"}                 apre le impostazioni (page "transverter")
using System.Text.Json;
using System.Text.Json.Serialization;

namespace YaContest.Core.Net;

/// <summary>Transverter: RF = IF + oscillatore (inv: RF = oscillatore − IF).</summary>
public sealed class VhfLinkXvtr
{
    [JsonPropertyName("on")] public bool On { get; set; }
    [JsonPropertyName("loMHz")] public double LoMHz { get; set; }
    [JsonPropertyName("inv")] public bool Inverted { get; set; }
}

/// <summary>Stato della radio e impostazioni del panadapter, dal principale.</summary>
public sealed class VhfLinkRig
{
    public const string SourceSdrplay = "sdrplay", SourceIc7610 = "ic7610", SourceTci = "tci", SourceExtIo = "extio";
    [JsonPropertyName("t")] public string T { get; set; } = "rig";
    /// <summary>Frequenza vera della radio (kHz).</summary>
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    /// <summary>Frequenza vera di trasmissione in split (kHz), 0 senza split.</summary>
    [JsonPropertyName("txKHz")] public double TxKHz { get; set; }
    [JsonPropertyName("split")] public bool Split { get; set; }
    [JsonPropertyName("mode")] public string Mode { get; set; } = "";
    [JsonPropertyName("band")] public string Band { get; set; } = "";
    [JsonPropertyName("rigXvtr")] public VhfLinkXvtr RigXvtr { get; set; } = new();
    /// <summary>Transverter dell'SDRplay già risolto (suo, oppure quello della radio se l'SDR è sulla IF).</summary>
    [JsonPropertyName("sdrXvtr")] public VhfLinkXvtr SdrXvtr { get; set; } = new();
    [JsonPropertyName("source")] public string Source { get; set; } = SourceSdrplay;
    /// <summary>SDR sulla presa IF della radio: IF (Hz) corretta per il modo; 0 = l'SDR è sull'antenna.</summary>
    [JsonPropertyName("tapIf")] public double TapIfHz { get; set; }
    /// <summary>IF senza correzioni: lì l'SDR si sintonizza e resta.</summary>
    [JsonPropertyName("tapBase")] public double TapBaseHz { get; set; }
    [JsonPropertyName("tapSide")] public int TapSide { get; set; }
    /// <summary>La stazione sta trasmettendo (il giro d'ascolto del modulo aspetta).</summary>
    [JsonPropertyName("tx")] public bool Tx { get; set; }
    [JsonPropertyName("rit")] public int RitHz { get; set; }
    [JsonPropertyName("sdrRate")] public double SdrRate { get; set; } = 192000;
    [JsonPropertyName("sdrGr")] public int SdrGainReduction { get; set; } = 40;
    [JsonPropertyName("sdrLna")] public int SdrLna { get; set; } = 2;
    [JsonPropertyName("sdrAgc")] public bool SdrAgc { get; set; }
    [JsonPropertyName("sdrLoLock")] public bool SdrLoLock { get; set; } = true;
    [JsonPropertyName("icomOffsetHz")] public double IcomOffsetHz { get; set; }
    [JsonPropertyName("icomInvert")] public bool IcomInvert { get; set; }
    [JsonPropertyName("icomD3xx")] public string IcomD3xxPath { get; set; } = "";
    [JsonPropertyName("tci")] public string TciAddress { get; set; } = "";
    [JsonPropertyName("tciRx")] public int TciReceiver { get; set; }
    [JsonPropertyName("tciRate")] public int TciRate { get; set; } = 192000;
    [JsonPropertyName("extioDll")] public string ExtIoDll { get; set; } = "";
    [JsonPropertyName("extioGui")] public bool ExtIoGui { get; set; } = true;
    [JsonPropertyName("extioSet")] public string ExtIoSettingsFile { get; set; } = "";
    [JsonPropertyName("skimCh")] public int SkimMaxChannels { get; set; } = 12;
    /// <summary>Il contest ha il CW / la RTTY: se no lo skimmer di quel modo non serve.</summary>
    [JsonPropertyName("skimCw")] public bool SkimCw { get; set; } = true;
    [JsonPropertyName("skimRtty")] public bool SkimRtty { get; set; }
    /// <summary>Accendere lo skimmer CW quando sullo spettro si vedono segnali CW.</summary>
    [JsonPropertyName("skimauto")] public bool SkimAuto { get; set; }
    /// <summary>Segnalare le voci in SSB viste sullo spettro (messaggio "ssb").</summary>
    [JsonPropertyName("ssb")] public bool Ssb { get; set; }
    [JsonPropertyName("skimSnr")] public double SkimMinSnrDb { get; set; } = 10;
    /// <summary>Il principale cede l'SDR al modulo quando lo chiede (impostazione «Panadapter nel modulo VHF»).</summary>
    [JsonPropertyName("lend")] public bool Lend { get; set; } = true;
    /// <summary>Chi ha l'SDR adesso: "main", "vhf" o "" (nessuno).</summary>
    [JsonPropertyName("owner")] public string Owner { get; set; } = "";
}

public sealed class VhfLinkSdrClaim
{
    [JsonPropertyName("t")] public string T { get; set; } = "sdrclaim";
    [JsonPropertyName("source")] public string Source { get; set; } = "";
}

public sealed class VhfLinkSdrGrant
{
    [JsonPropertyName("t")] public string T { get; set; } = "sdrgrant";
    [JsonPropertyName("ok")] public bool Ok { get; set; }
    [JsonPropertyName("source")] public string Source { get; set; } = "";
    /// <summary>Perché no (in italiano, da mostrare così com'è).</summary>
    [JsonPropertyName("reason")] public string Reason { get; set; } = "";
}

public sealed class VhfLinkSdrRevoke
{
    [JsonPropertyName("t")] public string T { get; set; } = "sdrrevoke";
    [JsonPropertyName("reason")] public string Reason { get; set; } = "";
}

/// <summary>Un'etichetta del panadapter (spot del cluster, chat ON4KST, skimmer), con lo stato già calcolato sul log.</summary>
public sealed class VhfLinkPanSpot
{
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("spotter")] public string Spotter { get; set; } = "";
    [JsonPropertyName("comment")] public string Comment { get; set; } = "";
    [JsonPropertyName("time")] public DateTime TimeUtc { get; set; }
    /// <summary>"doppio", "molt.", "molt.2", "nuovo", "beacon".</summary>
    [JsonPropertyName("status")] public string Status { get; set; } = "";
    [JsonPropertyName("kst")] public bool Kst { get; set; }
    /// <summary>"" = cluster, "skim" = skimmer CW, "beacon" = beacon trovato dallo skimmer.</summary>
    [JsonPropertyName("src")] public string Source { get; set; } = "";
    [JsonPropertyName("text")] public string Text { get; set; } = "";
    /// <summary>Ingombro SSB in kHz (0 = non è un segno SSB).</summary>
    [JsonPropertyName("width")] public double WidthKHz { get; set; }
}

public sealed class VhfLinkPanSpots
{
    public const int Max = 150;
    [JsonPropertyName("t")] public string T { get; set; } = "panspots";
    [JsonPropertyName("band")] public string Band { get; set; } = "";
    [JsonPropertyName("spots")] public List<VhfLinkPanSpot> Spots { get; set; } = new();
}

/// <summary>QSY ("qsy") o trasmissione in split ("splittx") su una frequenza vera.</summary>
public sealed class VhfLinkFreq
{
    [JsonPropertyName("t")] public string T { get; set; } = "qsy";
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
}

public sealed class VhfLinkGoSpot
{
    [JsonPropertyName("t")] public string T { get; set; } = "gospot";
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    [JsonPropertyName("src")] public string Source { get; set; } = "";
}

/// <summary>Voce in SSB vista sullo spettro del modulo, fra due frequenze vere.</summary>
public sealed class VhfLinkSsb
{
    [JsonPropertyName("t")] public string T { get; set; } = "ssb";
    [JsonPropertyName("loKHz")] public double LoKHz { get; set; }
    [JsonPropertyName("hiKHz")] public double HiKHz { get; set; }
    [JsonPropertyName("snr")] public double SnrDb { get; set; }
}

/// <summary>Nominativo trovato dallo skimmer CW del modulo, alla frequenza vera della portante.</summary>
public sealed class VhfLinkSkimSpot
{
    [JsonPropertyName("t")] public string T { get; set; } = "skimspot";
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("loc")] public string Loc { get; set; } = "";
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    /// <summary>"CW" o "RTTY".</summary>
    [JsonPropertyName("mode")] public string Mode { get; set; } = "CW";
    [JsonPropertyName("wpm")] public double Wpm { get; set; }
    [JsonPropertyName("snr")] public double SnrDb { get; set; }
    [JsonPropertyName("beacon")] public bool Beacon { get; set; }
    /// <summary>Decodificato più di una volta (una sola decodifica di un nominativo sconosciuto si scarta).</summary>
    [JsonPropertyName("repeated")] public bool Repeated { get; set; } = true;
    /// <summary>Sta chiamando CQ; se no è uno dei due di un collegamento.</summary>
    [JsonPropertyName("cq")] public bool Calling { get; set; }
    /// <summary>Letto una volta sola, senza CQ né DE: si tiene solo se è un nominativo conosciuto.</summary>
    [JsonPropertyName("weak")] public bool Weak { get; set; }
}

public sealed class VhfLinkOpenSettings
{
    public const string Transverter = "transverter";
    [JsonPropertyName("t")] public string T { get; set; } = "opensettings";
    [JsonPropertyName("page")] public string Page { get; set; } = Transverter;
}

/// <summary>Scrittura e lettura dei messaggi del collegamento (una riga JSON ciascuno).</summary>
public static class VhfLinkMsg
{
    public static string Serialize(object msg) => JsonSerializer.Serialize(msg, msg.GetType());

    /// <summary>Tipo del messaggio ("t"), null se la riga non è JSON valido o non ha il tipo.</summary>
    public static string? Kind(string line)
    {
        try
        {
            using var d = JsonDocument.Parse(line);
            return d.RootElement.ValueKind == JsonValueKind.Object && d.RootElement.TryGetProperty("t", out var t) && t.ValueKind == JsonValueKind.String ? t.GetString() : null;
        }
        catch (JsonException) { return null; }
    }

    /// <summary>Messaggio dal JSON (riga o elemento già letto); null se non si legge. I campi sconosciuti si ignorano.</summary>
    public static T? Parse<T>(string line) where T : class
    {
        try { return JsonSerializer.Deserialize<T>(line); } catch (JsonException) { return null; }
    }

    public static T? Parse<T>(JsonElement e) where T : class
    {
        try { return e.Deserialize<T>(); } catch (JsonException) { return null; }
    }
}
