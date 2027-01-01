// YA-CONTEST — GPL-3.0-or-later
// Regole di tempo sulla banda accanto all'orologio («20 m: libero alle 14:13», «cambi 9/10») e avviso a chi cambia troppo presto.
// Le regole sono quelle della categoria (InterlockDefinition), lo stato quello del permesso di trasmettere (InterlockEngine):
// vale anche con un PC solo e per i singoli operatori (EUHFC, Balkan, Russian WW, IG-RY, Triathlon).
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Core.Contest;

public sealed record BandTimes(InterlockRules Rules, TxBandState State)
{
    public static bool Applies(InterlockRules r) =>
        r.Category != InterlockCategory.Unlimited && (r.MinTimeOnBand > TimeSpan.Zero || r.MaxBandChangesPerClockHour > 0);

    /// <summary>Stato del trasmettitore <paramref name="tx"/>; null senza regole di tempo o senza QSO.</summary>
    public static BandTimes? Of(InterlockRules r, IEnumerable<Qso> log, int tx, DateTime nowUtc) =>
        Applies(r) && InterlockEngine.BandState(r, TxLogEntry.FromLog(log), r.TxGroupOf(tx), nowUtc) is { } s ? new BandTimes(r, s) : null;

    /// <summary>Da quando si può cambiare banda (il log inviato ha solo i minuti: si conta dal minuto del primo QSO); null se non c'è da aspettare.</summary>
    public DateTime? FreeAtUtc(DateTime nowUtc)
    {
        if (Rules.MinTimeOnBand <= TimeSpan.Zero || !Rules.MinTimeAppliesToMult && Rules.RoleOf(State.Tx) == TxRole.Mult) return null;
        var t = State.BandSinceUtc;
        var at = new DateTime(t.Ticks - t.Ticks % TimeSpan.TicksPerMinute, DateTimeKind.Utc) + Rules.MinTimeOnBand;
        return nowUtc < at ? at : null;
    }

    /// <summary>Cambi fatti nell'ora d'orologio in cui è stato letto il log.</summary>
    int Changes => State.ChangesThisHour;
    int Max => Rules.MaxBandChangesPerClockHour;

    /// <summary>Un QSO su questa banda (e in questo modo, dove conta) sarebbe un cambio?</summary>
    public bool IsChange(string band, Mode mode) =>
        !State.Band.Equals(band, StringComparison.OrdinalIgnoreCase) || Rules.ModeIsChange && !InterlockEngine.SameMode(State.Mode, mode);

    /// <summary>Un cambio adesso è fuori regola.</summary>
    public bool Locked(DateTime nowUtc) => FreeAtUtc(nowUtc) != null || Max > 0 && Changes >= Max;
    /// <summary>Resta al massimo un cambio, o nessuno.</summary>
    public bool Tight => Max > 0 && Changes >= Max - 1;

    public static string Name(string band) => band.Length > 0 && band.All(char.IsDigit) ? band + " m" : band;
    string Place(string band, Mode? mode) => Name(band) + (Rules.ModeIsChange && mode is { } m ? " " + m : "");

    /// <summary>Riga breve accanto all'orologio; vuota se non c'è nulla da sapere.</summary>
    public string Text(DateTime nowUtc)
    {
        var l = new List<string>();
        if (FreeAtUtc(nowUtc) is { } f) l.Add($"{Place(State.Band, State.Mode)}: libero alle {f:HH:mm}");
        if (Max > 0 && Changes > 0) l.Add($"cambi {Changes}/{Max}");
        return string.Join(" · ", l);
    }

    /// <summary>Avviso per chi si è spostato su una banda (o in un modo) dove adesso un QSO sarebbe fuori regola; null se va bene. Non blocca niente.</summary>
    public string? Warning(string band, Mode mode, DateTime nowUtc)
    {
        if (!IsChange(band, mode) || !Locked(nowUtc)) return null;
        var what = Rules.ModeIsChange ? "banda o modo" : "banda";
        var why = FreeAtUtc(nowUtc) is { } f
            ? $"sui {Place(State.Band, State.Mode)} dalle {State.BandSinceUtc:HH:mm}, cambio di {what} libero alle {f:HH:mm} UTC"
            : $"già {Changes} cambi di {what} su {Max} in quest'ora, il prossimo dalle {nowUtc.AddHours(1):HH}:00 UTC";
        return $"Troppo presto: {why}. Un QSO adesso sui {Place(band, mode)} è fuori regola";
    }
}
