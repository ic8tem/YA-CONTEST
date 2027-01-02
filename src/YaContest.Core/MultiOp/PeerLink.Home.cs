// YA-CONTEST — GPL-3.0-or-later
// In rete: le stazioni viste in casa (spots) e i paesi corretti a mano (ctry, ctrysync). Una versione vecchia ignora questi messaggi: lo si dice
// quando si collega. Agli altri li gira solo la principale, a tutti meno chi li ha mandati: chi li riceve non li rimanda.
using YaContest.Core.Geo;

namespace YaContest.Core.MultiOp;

/// <summary>I messaggi «ctry» e «ctrysync».</summary>
public sealed class CountriesBody { public List<LogCountry> Items { get; set; } = new(); }

public sealed partial class PeerLink
{
    /// <summary>Stazioni viste da un'altra postazione: vanno nella band map e basta.</summary>
    public event Action<IReadOnlyList<HomeSpot>>? SpotsReceived;
    /// <summary>Paesi corretti su un'altra postazione, già messi in <see cref="PeerLog.Countries"/>.</summary>
    public event Action<IReadOnlyList<CountryChange>>? CountriesChanged;

    volatile bool _masterShares;   // secondaria: la principale sa che farsene
    string _noShare = "";

    /// <summary>In fondo a «collegato», dopo le altre cose che una versione vecchia non sa fare.</summary>
    static string OldShare(string others) => others.Length > 0 ? ". Non condivide nemmeno le stazioni sentite e i paesi corretti" : ", ma con una versione vecchia che non condivide le stazioni sentite e i paesi corretti: i punti possono non coincidere, aggiornala";

    // ------------------------------------------------------------------ stazioni viste in casa
    /// <summary>C'è qualcuno a cui dirle, e il log è già sincronizzato.</summary>
    public bool SpotsWanted
    {
        get
        {
            if (!IsMaster) return _joined && _masterShares && _conn is { Synced: true };
            lock (_lock) return _clients.Values.Any(c => c.Shares && c.Synced);
        }
    }

    /// <summary>Manda le stazioni viste su questo PC. Non aspetta, e se la linea è occupata quelle sentite dagli skimmer si saltano.</summary>
    public void PublishSpots(IReadOnlyList<HomeSpot> spots)
    {
        var mine = spots.Where(HomeSpot.IsValid).Select(s => s with { By = Station }).ToList();
        if (mine.Count == 0) return;
        if (IsMaster) ForwardSpots(mine, null);
        else if (SpotsWanted) _conn?.SendSpots(mine);
    }

    void ForwardSpots(List<HomeSpot> spots, PeerConnection? except)
    {
        PeerConnection[] all;
        lock (_lock) all = _clients.Values.Where(c => c != except && c.Shares && c.Synced).ToArray();
        foreach (var c in all) c.SendSpots(spots);
    }

    void OnSpots(HomeSpotsBody? body, PeerConnection conn, string station)
    {
        var l = (body?.Spots ?? new()).Where(HomeSpot.IsValid).Take(HomeSpotBox.PerMessage).ToList();
        if (IsMaster)
        {
            l = l.Take(conn.SpotsIn.Take(l.Count, DateTime.UtcNow)).Select(s => s with { By = station }).ToList();
            if (l.Count > 0) ForwardSpots(l, conn);
        }
        else l.RemoveAll(s => s.By.Length == 0 || Same(s.By, Station));   // le proprie non tornano indietro
        if (l.Count > 0) Raise(SpotsReceived, (IReadOnlyList<HomeSpot>)l);
    }

    // ------------------------------------------------------------------ paesi corretti a mano
    /// <summary>Correzioni appena fatte qui, già in <see cref="PeerLog.Countries"/>; a chi è scollegato le porta la prossima sincronizzazione.</summary>
    public void PublishCountries(IReadOnlyList<LogCountry> items)
    {
        if (items.Count == 0) return;
        var body = new CountriesBody { Items = items.ToList() };
        if (IsMaster) Broadcast(PeerProtocol.Countries, body, null);
        else _ = LogConn?.SendAsync(PeerProtocol.Countries, body);
    }

    Task SendCountriesAsync(PeerConnection conn) => conn.SendAsync(PeerProtocol.CountrySync, new CountriesBody { Items = Log.Countries.All });

    void OnCountries(CountriesBody? body, PeerConnection? from)
    {
        var changed = Log.Countries.Apply(body?.Items ?? new());
        if (changed.Count == 0) return;
        if (IsMaster) Broadcast(PeerProtocol.Countries, new CountriesBody { Items = changed.Select(c => c.Now).ToList() }, from);
        Raise(CountriesChanged, (IReadOnlyList<CountryChange>)changed);
    }
}
