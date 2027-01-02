// YA-CONTEST — GPL-3.0-or-later
// Filtri della band map e delle etichette del panadapter: doppi, già collegati, solo moltiplicatori, punti minimi, fonte.
// I filtri tolgono gli spot solo dalla vista: per gli spazi liberi dove chiamare CQ (BandGaps.Free) contano sempre tutti.
namespace YaContest.Core.Contest;

/// <summary>Da dove arriva uno spot.</summary>
public enum SpotSource
{
    /// <summary>Cluster DX (spot dati da operatori).</summary>
    Cluster,
    /// <summary>RBN e skimmer CW/RTTY dei nodi del cluster.</summary>
    Rbn,
    /// <summary>Skimmer di questo PC (SDR o audio della radio), beacon compresi.</summary>
    Skimmer,
    /// <summary>Frequenza annunciata nella chat ON4KST (modulo VHF).</summary>
    Kst,
    /// <summary>Stazione già collegata, tenuta sulla sua frequenza (si accende e si spegne a parte, non è una fonte da nascondere).</summary>
    Log,
    /// <summary>Segnata o sentita da un'altra postazione del multi-operatore.</summary>
    Net,
}

/// <summary>Quello che serve sapere di uno spot per filtrarlo.</summary>
public readonly record struct SpotFacts(SpotSource Source, bool IsDupe, bool IsWorkedBandMode, bool IsMult, int? Points, bool IsBeacon = false, double? Km = null);

public sealed class SpotFilter
{
    public bool HideDupes { get; set; }
    /// <summary>Nasconde le stazioni già nel log su questa banda e in questo modo (anche se il regolamento le lascia ricollegare).</summary>
    public bool HideWorked { get; set; }
    public bool OnlyMults { get; set; }
    /// <summary>Punti minimi del QSO (0 = nessun limite).</summary>
    public int MinPoints { get; set; }
    /// <summary>Distanza massima da 50 MHz in su (0 = nessun limite); chi non ha un locatore noto resta.</summary>
    public int MaxKm { get; set; }
    public HashSet<SpotSource> HiddenSources { get; } = new();

    public SpotFilter WithSources(IEnumerable<SpotSource> hidden) { HiddenSources.Clear(); HiddenSources.UnionWith(hidden); return this; }

    public bool IsActive => HideDupes || HideWorked || OnlyMults || MinPoints > 0 || MaxKm > 0 || HiddenSources.Count > 0;

    /// <summary>Lo spot si vede? Le stazioni grigie non collegabili restano, salvo che un filtro le tolga.</summary>
    public bool Passes(in SpotFacts f)
    {
        if (HiddenSources.Contains(f.Source)) return false;
        if (TooFar(f.Source, f.Km)) return false;
        if (HideDupes && f.IsDupe) return false;
        if (HideWorked && (f.IsWorkedBandMode || f.IsDupe)) return false;
        if (OnlyMults && !f.IsMult) return false;
        if (MinPoints > 0 && !f.IsBeacon && (f.Points ?? 0) < MinPoints) return false;
        return true;
    }

    /// <summary>Solo gli spot ricevuti da altri: chi è sentito qui, o da un'altra postazione della stessa stazione, o è già nel log non è «troppo lontano».</summary>
    public bool TooFar(SpotSource source, double? km) => MaxKm > 0 && km > MaxKm && source is not (SpotSource.Skimmer or SpotSource.Log or SpotSource.Net);

    /// <summary>Nominativo sentito dallo skimmer: chi chiama CQ e i beacon entrano sempre nella band map; chi risponde a un altro solo se
    /// richiesto, con una scelta per l'HF e una per il VHF.</summary>
    public static bool SkimmerShows(bool calling, bool beacon, bool vhf, bool inQsoHf, bool inQsoVhf) => calling || beacon || (vhf ? inQsoVhf : inQsoHf);

    // ---------- salvataggio nelle impostazioni ("rbn,kst") ----------

    public static string Key(SpotSource s) => s switch { SpotSource.Cluster => "cluster", SpotSource.Rbn => "rbn", SpotSource.Skimmer => "skimmer", SpotSource.Log => "log", SpotSource.Net => "net", _ => "kst" };

    public static HashSet<SpotSource> ParseSources(string? text)
    {
        var res = new HashSet<SpotSource>();
        foreach (var t in (text ?? "").Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            foreach (SpotSource s in Enum.GetValues(typeof(SpotSource)))
                if (string.Equals(Key(s), t.Trim(), StringComparison.OrdinalIgnoreCase)) res.Add(s);
        return res;
    }

    public static string FormatSources(IEnumerable<SpotSource> sources) => string.Join(",", sources.Distinct().OrderBy(s => (int)s).Select(Key));
}
