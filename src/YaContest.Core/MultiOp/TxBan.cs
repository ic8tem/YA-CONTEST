// YA-CONTEST — GPL-3.0-or-later
// Perché adesso non si può trasmettere, da mostrare all'operatore prima che prema («TX VIETATO»).
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>Che cosa ferma la trasmissione: un altro segnale in aria, o una regola della categoria.</summary>
public enum TxBlock { None, Signal, MinTime, BandChanges, RunBand, OnlyNewMults, Other }

/// <summary>Trasmissione vietata a questa postazione sulla banda e nel modo in cui si trova.</summary>
public sealed record TxBan(TxBlock Block, string Place, DateTime? FreeAtUtc, string Reason)
{
    /// <summary>È il regolamento a vietarlo, non solo chi trasmette in questo momento: un QSO fatto adesso è da rivedere.</summary>
    public bool BreaksRule => Block is TxBlock.MinTime or TxBlock.BandChanges or TxBlock.RunBand or TxBlock.OnlyNewMults;

    /// <summary>
    /// Divieto da una risposta dell'interlock; null se si può trasmettere. Il singolo operatore con due PC sa che cosa fa l'altra
    /// radio: lì un segnale già in aria non è un divieto, è il suo turno che arriva. Nemmeno un CQ di un altro operatore: a un QSO lascia il posto.
    /// </summary>
    public static TxBan? From(InterlockRules rules, TxDecision d, string band, Mode mode) =>
        d.Allowed || d.Block == TxBlock.Signal && (rules.SingleOperator || d.ByCq) ? null
        : new TxBan(d.Block, BandName(band) + (rules.ModeIsChange ? " " + mode : ""), d.RetryAtUtc,
            d.Block == TxBlock.Signal && d.ByBand.Length > 0 ? $"trasmette {d.By} su {BandName(d.ByBand)}" : d.Reason);

    /// <summary>La riga sotto «TX VIETATO», col conto alla rovescia se si sa quando finisce.</summary>
    public string Text(DateTime nowUtc)
    {
        if (FreeAtUtc is not { } free)
            return Block switch
            {
                TxBlock.RunBand => $"{Place}: è la banda della run",
                TxBlock.OnlyNewMults => "stazione mult: solo nuovi moltiplicatori",
                _ => Reason,
            };
        int left = Math.Max(0, (int)Math.Ceiling((free - nowUtc).TotalSeconds));
        var at = free.ToString("HH:mm", CultureInfo.InvariantCulture);
        return (Block == TxBlock.BandChanges ? $"cambi finiti: libera alle {at}" : $"{Place} libera alle {at}") + $" · mancano {left / 60}:{left % 60:00}";
    }

    /// <summary>«20» → «20 m»; «70cm» e simili restano.</summary>
    public static string BandName(string band) => band.Length > 0 && char.IsDigit(band[^1]) ? band + " m" : band;
}
