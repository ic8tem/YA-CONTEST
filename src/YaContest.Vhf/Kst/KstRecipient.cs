// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Vhf.Kst;

/// <summary>
/// A chi va il messaggio diretto: il nominativo scritto accanto alla casella. Lo cambia l'operatore quando sceglie una stazione;
/// il nominativo nel campo di YA-CONTEST lo cambia solo se è nuovo e se qui non si sta scrivendo. La stazione scelta (aerei,
/// rotore) può intanto essere un'altra.
/// </summary>
public sealed class KstRecipient
{
    string _seen = "", _wait = "";

    /// <summary>Nominativo del destinatario («» = nessuno).</summary>
    public string Call { get; private set; } = "";

    /// <summary>Scelta fatta qui dall'operatore.</summary>
    public void Pick(string call) { Call = call; _wait = ""; }

    /// <summary>Qualcosa è cambiato in YA-CONTEST: la stazione da scegliere, o null se resta quella di prima.</summary>
    /// <param name="dx">Nominativo nel campo, anche se è lo stesso di prima.</param>
    /// <param name="inChat">La stazione è nella chat: se non c'è ancora si aspetta che entri.</param>
    /// <param name="writing">C'è del testo nella casella, o il cursore è lì: il destinatario non cambia.</param>
    public string? FromMain(string dx, Func<string, bool> inChat, bool writing)
    {
        if (dx != _seen) _seen = _wait = dx;
        if (_wait.Length == 0 || !inChat(_wait)) return null;
        var c = _wait; _wait = "";
        if (!writing) Call = c;
        return c;
    }
}
