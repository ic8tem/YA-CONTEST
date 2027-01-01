// YA-CONTEST — GPL-3.0-or-later
// Segni «SSB?» della band map: presenze in SSB viste sul panadapter, senza nominativo. Svaniscono dopo qualche secondo di
// silenzio e tornano se qualcuno riparla; non si legano mai alle stazioni collegate (su quella frequenza può esserci un altro).
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>WidthKHz = ingombro visto sullo spettro: da <see cref="SsbMarks.OccupiedKHz"/> in su la frequenza è occupata in SSB.</summary>
public sealed record SsbMark(double FreqKHz, DateTime LastHeard, double SnrDb, double WidthKHz = 0)
{
    public bool Occupied => WidthKHz >= SsbMarks.OccupiedKHz;
}

public sealed class SsbMarks
{
    public const double SameKHz = 0.8;
    /// <summary>Ingombro oltre il quale la frequenza si assegna alla SSB, senza punto di domanda.</summary>
    public const double OccupiedKHz = 1.5;
    /// <summary>Distanza tipica fra la portante soppressa e il bordo vicino della voce.</summary>
    public const double VoiceEdgeKHz = 0.2;
    readonly List<SsbMark> _marks = new();

    /// <summary>Frequenza da leggere sulla radio dai bordi del segnale (kHz veri): LSB sotto i 10 MHz (non sui 60 m), USB sopra.</summary>
    public static double Dial(double loKHz, double hiKHz)
    {
        if (loKHz > hiKHz) (loKHz, hiKHz) = (hiKHz, loKHz);
        bool lsb = hiKHz < 10000 && Band.FromKHz(loKHz)?.Name != "60";
        return Math.Round(lsb ? hiKHz + VoiceEdgeKHz : loKHz - VoiceEdgeKHz, 1);
    }

    /// <summary>Tratto occupato (kHz veri) dalla frequenza della radio e dall'ingombro: il contrario di <see cref="Dial"/>.</summary>
    public static (double Lo, double Hi) Extent(double dialKHz, double widthKHz)
    {
        bool lsb = dialKHz < 10000 && Band.FromKHz(dialKHz)?.Name != "60";
        return lsb ? (dialKHz - VoiceEdgeKHz - widthKHz, dialKHz - VoiceEdgeKHz) : (dialKHz + VoiceEdgeKHz, dialKHz + VoiceEdgeKHz + widthKHz);
    }

    static readonly Dictionary<string, double> PhoneFrom = new()
    {
        ["160"] = 1840, ["80"] = 3600, ["60"] = 5250, ["40"] = 7050, ["20"] = 14100, ["17"] = 18110, ["15"] = 21150, ["12"] = 24930, ["10"] = 28300,
        ["6"] = 50100, ["4"] = 70100, ["2"] = 144140, ["70cm"] = 432090, ["23cm"] = 1296140,
    };
    static readonly double[] Ft8 = { 1840, 3573, 7074, 14074, 18100, 21074, 24915, 28074, 50313, 50318, 50323, 70154, 144174, 432174, 1296174 };

    /// <summary>Lì si può trovare la fonia? Fuori dal tratto CW, dai 30 m e dalle finestre FT8.</summary>
    public static bool PhoneSegment(double khz)
    {
        var b = Band.FromKHz(khz);
        if (b == null || b.Name == "30") return false;
        if (PhoneFrom.TryGetValue(b.Name, out var from) && khz < from) return false;
        return !Ft8.Any(f => khz > f - 0.6 && khz < f + 2.5);
    }

    /// <summary>Sentita adesso; vero se il segno è nuovo.</summary>
    public bool Heard(double khz, double snrDb, DateTime now, double widthKHz = 0)
    {
        int i = -1;
        for (int k = 0; k < _marks.Count; k++) if (Math.Abs(_marks[k].FreqKHz - khz) < SameKHz && (i < 0 || Math.Abs(_marks[k].FreqKHz - khz) < Math.Abs(_marks[i].FreqKHz - khz))) i = k;
        if (i < 0) { _marks.Add(new(khz, now, snrDb, widthKHz)); return true; }
        // la stima balla di qualche decina di Hz con le parole: si media, così il segno non trema
        _marks[i] = new(_marks[i].FreqKHz + 0.2 * (khz - _marks[i].FreqKHz), now, snrDb,
            widthKHz > _marks[i].WidthKHz ? widthKHz : _marks[i].WidthKHz + 0.02 * (widthKHz - _marks[i].WidthKHz));   // le parole strette non restringono la stazione
        return false;
    }

    /// <summary>Toglie i segni muti da più di <paramref name="keepSeconds"/>; vero se ne è sparito qualcuno.</summary>
    public bool Expire(DateTime now, int keepSeconds) => _marks.RemoveAll(m => (now - m.LastHeard).TotalSeconds > keepSeconds) > 0;

    public bool Remove(Predicate<SsbMark> match) => _marks.RemoveAll(match) > 0;
    public IReadOnlyList<SsbMark> All => _marks;
}
