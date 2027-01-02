// YA-CONTEST — GPL-3.0-or-later
// WAE con più postazioni: i QTC li manda una postazione sola, scelta sulla principale, perché il numero di serie e i QSO da passare
// sono di tutta la stazione. Riceverli possono tutte: lì la serie la numera chi la manda, e da una stazione ne arriva una alla volta.
namespace YaContest.Core.MultiOp;

/// <summary>Chi può mandare i QTC: chiunque (gara senza QTC, o regola spenta), una postazione sola, o non si sa perché la principale è di una versione vecchia.</summary>
public enum QtcTurnRule { Free, One, OldMaster }

/// <param name="Text">Se non può: il perché, e chi è la postazione scelta. Se può: un avviso, o vuoto.</param>
/// <param name="Choose">Nessuna è ancora scelta, e si sceglie da qui.</param>
/// <param name="Net">Ci sono altre postazioni collegate allo stesso log.</param>
public sealed record QtcTurn(bool Allowed, string Text = "", bool Choose = false, bool Net = true)
{
    /// <summary>Stazione singola: niente da controllare.</summary>
    public static readonly QtcTurn Alone = new(true, Net: false);

    static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>Questa postazione può cominciare una serie? Una già cominciata si finisce sempre: il suo numero è andato in aria.</summary>
    /// <param name="connected">Secondaria: collegata alla principale.</param>
    /// <param name="sender">La postazione scelta; vuoto = nessuna ancora.</param>
    /// <param name="peers">Le postazioni collegate, compresa questa.</param>
    public static QtcTurn Of(QtcTurnRule rule, string me, bool master, bool connected, string sender, IReadOnlyList<StationStatus> peers)
    {
        if (rule == QtcTurnRule.Free) return new(true);
        if (rule == QtcTurnRule.OldMaster)
            return new(true, "La postazione principale ha una versione vecchia e non fa scegliere chi manda i QTC: mettetevi d'accordo a voce, uno solo li manda");
        if (sender.Length == 0)
            return master ? new(false, "Non è ancora scelta la postazione che manda i QTC: premi «Trasmetti QTC» per sceglierla", Choose: true)
                : new(false, connected ? "Non è ancora scelta la postazione che manda i QTC: si sceglie sulla postazione principale"
                    : "Questa postazione non è collegata alla principale: non si sa quale manda i QTC");
        if (!Same(sender, me))
        {
            bool away = (master || connected) && !peers.Any(p => Same(p.Station, sender));
            return new(false, $"I QTC li manda solo {sender}" + (away ? ", che adesso è scollegata" : "") + ": da qui si possono soltanto ricevere. "
                + (master ? "Per cambiarla: «Postazioni in rete» (Alt+J)" : "Si cambia sulla postazione principale"));
        }
        // appena scelta, mentre quella di prima ha ancora una serie in aria: il numero sarebbe lo stesso
        if (peers.FirstOrDefault(p => !Same(p.Station, me) && p.QtcTo is { Length: > 0 }) is { } busy)
            return new(false, $"{busy.Station} ha ancora una serie QTC in corso con {busy.QtcTo}: aspetta che la salvi o la cancelli");
        return master || connected ? new(true) : new(true, "Rete caduta: la postazione principale può averne scelta un'altra per mandare i QTC, sentitevi a voce");
    }

    /// <summary>Perché non si può dare il compito a <paramref name="next"/>; null = si può.</summary>
    public static string? WhyNotChange(string sender, string next, IReadOnlyList<StationStatus> peers)
    {
        if (!peers.Any(p => Same(p.Station, next))) return $"{next} non è collegata";
        if (Same(sender, next)) return null;
        return peers.FirstOrDefault(p => p.QtcTo is { Length: > 0 } && !Same(p.Station, next)) is { } busy
            ? $"{busy.Station} ha una serie QTC in corso con {busy.QtcTo}: si cambia quando l'ha salvata o cancellata" : null;
    }

    /// <summary>Riga per la finestra delle postazioni: chi manda i QTC; vuota = la regola non c'è.</summary>
    public static string Line(QtcTurnRule rule, string me, string sender, IReadOnlyList<StationStatus> peers)
    {
        if (rule == QtcTurnRule.Free) return "";
        if (rule == QtcTurnRule.OldMaster) return "QTC: la principale ha una versione vecchia, mettetevi d'accordo a voce su chi li manda";
        var old = string.Join(", ", peers.Where(p => p.QtcTo == null && !Same(p.Station, sender)).Select(p => p.Station));
        var tail = old.Length > 0 ? $". Versione vecchia, non bloccata: {old}" : "";
        if (sender.Length == 0) return "QTC: non è scelta la postazione che li manda" + tail;
        var now = peers.FirstOrDefault(x => Same(x.Station, sender));
        return $"QTC: li manda {sender}" + (Same(sender, me) ? " (questa postazione)" : "") + (now == null ? ", scollegata" : now.QtcTo is { Length: > 0 } to ? $", serie in corso con {to}" : "") + tail;
    }

    /// <summary>Principale: l'avviso da mettere in alto col pulsante per scegliere; vuoto = va tutto bene.</summary>
    public static string Notice(QtcTurnRule rule, string sender, IReadOnlyList<StationStatus> peers) =>
        rule != QtcTurnRule.One ? ""
        : sender.Length == 0 ? peers.Count > 1 ? "Scegli quale postazione manda i QTC: finché non è scelta non li manda nessuno" : ""
        : peers.Any(p => Same(p.Station, sender)) ? "" : $"{sender}, che manda i QTC, è scollegata: finché non torna non li manda nessuno";
}
