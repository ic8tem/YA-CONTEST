// YA-CONTEST — GPL-3.0-or-later
// Ordine e filtri dell'elenco utenti della chat ON4KST (come in wtKST: nominativo, azimut o distanza).
namespace YaContest.Vhf.Kst;

public sealed record KstUserRow(KstUser User, int? Km, int? Az, bool Worked)
{
    public KstQrv Qrv { get; } = KstBands.FromName(User.Name);
}

public sealed record KstListOptions
{
    /// <summary>"nominativo", "azimut" o "distanza".</summary>
    public string Sort { get; init; } = "nominativo";
    public int MaxKm { get; init; }          // 0 = nessun limite
    public bool HideWorked { get; init; }
    public bool HideAway { get; init; }
    /// <summary>Nasconde chi dichiara altre bande (o non è QRV); chi non dichiara niente resta.</summary>
    public bool OnlyBand { get; init; }
}

public static class KstUserList
{
    /// <summary>L'elenco è in fondo (o quasi: una riga e mezza): solo allora un messaggio nuovo lo fa scorrere.</summary>
    public static bool AtEnd(double offset, double viewport, double extent) => extent - viewport - offset <= 30;

    /// <summary>Righe da mostrare; la stazione scelta resta sempre, chi è già nel log va in fondo.</summary>
    public static List<KstUserRow> Apply(IEnumerable<KstUserRow> rows, KstListOptions o, string band, string selected) =>
        rows.Where(r => r.User.Call == selected || !(o.HideWorked && r.Worked || o.HideAway && r.User.Away
                || o.MaxKm > 0 && r.Km > o.MaxKm || o.OnlyBand && r.Qrv.Has(band) == false))
            .OrderBy(r => r.Worked)
            .ThenBy(r => o.Sort switch { "azimut" => r.Az ?? int.MaxValue, "distanza" => r.Km ?? int.MaxValue, _ => 0 })
            .ThenBy(r => r.User.Call, StringComparer.Ordinal).ToList();
}
