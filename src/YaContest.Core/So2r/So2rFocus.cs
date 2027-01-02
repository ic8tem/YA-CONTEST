// YA-CONTEST — GPL-3.0-or-later
// SO2R (un operatore, due radio, un PC): su quale delle due radio scrive la tastiera e quale si ascolta in cuffia.
namespace YaContest.Core.So2r;

/// <summary>
/// Il fuoco: la radio (1 o 2) a cui vanno tastiera, clic e cuffie. La radio che trasmette è un'altra cosa: un messaggio resta di quella
/// da cui è partito anche se intanto il fuoco cambia. Con la seconda radio spenta il fuoco è sempre sulla 1. Dal solo thread dell'interfaccia.
/// </summary>
public sealed class So2rFocus
{
    public static int Other(int radio) => radio == 1 ? 2 : 1;

    bool _two;
    /// <summary>C'è la seconda riga (SO2R o SO2V). Spegnendola si torna alla radio 1.</summary>
    public bool Two { get => _two; set { _two = value; if (!value) Set(1); } }

    /// <summary>Radio col fuoco, 1 o 2.</summary>
    public int Radio { get; private set; } = 1;
    /// <summary>Il fuoco è passato a questa radio (anche le cuffie).</summary>
    public event Action<int>? Changed;

    /// <returns>Vero se il fuoco è cambiato.</returns>
    public bool Set(int radio)
    {
        if (radio is not (1 or 2) || radio == Radio || radio == 2 && !Two) return false;
        Radio = radio; Changed?.Invoke(radio);
        return true;
    }

    public bool Toggle() => Set(Other(Radio));

    /// <summary>
    /// CQ alternato: parte un CQ su <paramref name="radio"/>, che da adesso non si ascolta; il fuoco va all'altra. Mai se nella riga col fuoco
    /// c'è scritto qualcosa: le lettere finirebbero sulla radio sbagliata.
    /// </summary>
    public bool FollowCq(int radio, bool lineEmpty) => lineEmpty && radio == Radio && Set(Other(radio));
}
