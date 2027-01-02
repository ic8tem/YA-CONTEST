// YA-CONTEST — GPL-3.0-or-later
// Prove della procedura guidata: chat ON4KST, fonti degli aerei, AirScout. Partono solo da un pulsante, non scrivono in chat,
// non muovono niente e non trasmettono. Le risposte sono in parole semplici e non contengono mai password o chiavi.
using System.Text.RegularExpressions;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Vhf.Air;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf;

public static class VhfGuideTrials
{
    static GuideResult Ok(string t) => new(GuideState.Ok, t);
    static GuideResult Check(string t) => new(GuideState.Check, t);

    /// <summary>
    /// Entra nella chat, aspetta l'elenco degli utenti (è la prova che la password va bene) ed esce. <paramref name="c"/> è un client
    /// nuovo, che qui si chiude.
    /// </summary>
    public static async Task<GuideResult> ChatAsync(IKstClient c, string call, string password, int room, string clientName, TimeSpan timeout, CancellationToken ct = default)
    {
        var end = new TaskCompletionSource<GuideResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        bool answered = false; int users = 0;
        GuideResult In() => Ok($"La chat risponde: nominativo e password vanno bene. Stanza {KstRooms.Name(room)}" + (users > 0 ? $", {users} utenti." : "."));
        c.Status += m =>
        {
            if (m.Contains(KstProtocol.LoginText(114))) end.TrySetResult(Check("La chat dice che la password è sbagliata: riscrivila."));
            else if (m.Contains(KstProtocol.LoginText(101))) end.TrySetResult(Check("Questo nominativo non è iscritto alla chat: l'iscrizione si fa su on4kst.org."));
            else if (m.Contains(KstProtocol.LoginText(102))) end.TrySetResult(Check("Questo nominativo è già in chat da un altro programma o da un altro PC: chiudi quello e riprova."));
            else if (m.Contains(KstProtocol.LoginText(103))) end.TrySetResult(Check("La chat ha rifiutato l'accesso: ricontrolla nominativo e password."));
            else if (m.Contains("nuovo tentativo"))
                end.TrySetResult(users > 0 ? In() : Check(answered ? "La chat risponde ma chiude subito: ricontrolla nominativo e password." : "La chat non si raggiunge: controlla Internet, o riprova fra qualche minuto. Un firewall può bloccarla."));
            else if (m.Contains("accesso come") || m == "ON4KST: collegato") answered = true;
        };
        c.Frame += f =>
        {
            if (f.Kind is KstFrameKind.UserList) Interlocked.Increment(ref users);
            else if (f.Kind is KstFrameKind.UserListEnd) end.TrySetResult(In());
        };
        try
        {
            c.Start(call, password, room, clientName);
            return await end.Task.WaitAsync(timeout, ct);
        }
        catch (TimeoutException)
        {
            return users > 0 ? In() : Check(answered ? "La chat risponde ma non fa entrare: ricontrolla nominativo e password." : "La chat non risponde: riprova fra qualche minuto.");
        }
        finally { c.Dispose(); }
    }

    /// <summary>Chiede gli aerei intorno alla stazione a ogni fonte accesa, una per volta.</summary>
    public static async Task<List<GuideResult>> PlanesAsync(VhfSettings s, string myLoc, HttpClient? http = null, CancellationToken ct = default)
    {
        var l = new List<GuideResult>();
        if (!Locator.IsValid(myLoc)) { l.Add(Check("Manca il locatore della stazione in YA-CONTEST: non so dove cercare gli aerei.")); return l; }
        var me = Geo.FromLocator(myLoc); var dx = Geo.Destination(me, 0, 200);
        var one = new List<(string Name, VhfSettings S)>();
        if (s.VrsUrl.Length > 0) one.Add(("Server VRS", new() { AdsbFi = false, VrsUrl = s.VrsUrl, VrsUser = s.VrsUser, VrsPassword = s.VrsPassword, VrsUseGeoAlt = s.VrsUseGeoAlt }));
        if (s.AirplanesLiveKey.Length > 0) one.Add(("airplanes.live", new() { AdsbFi = false, AirplanesLiveKey = s.AirplanesLiveKey }));
        if (s.AdsbFi) one.Add(("adsb.fi", new()));
        if (s.OpenSkyClientId.Length > 0) one.Add(("OpenSky", new() { AdsbFi = false, OpenSkyClientId = s.OpenSkyClientId, OpenSkyClientSecret = s.OpenSkyClientSecret }));
        foreach (var (name, set) in one)
        {
            var feed = new AircraftFeed(set, http);
            var planes = await feed.FetchAsync(me, dx, ct);
            l.Add(feed.LastSource.Length == 0 ? Check($"{name}: {Plain(feed.LastError)}") : Ok(planes.Count > 0 ? $"{name}: risponde, {planes.Count} aerei in zona." : $"{name}: risponde, adesso nessun aereo in zona."));
        }
        if (l.Count == 0) l.Add(Check("Nessuna fonte accesa: scegline una qui sopra."));
        return l;
    }

    /// <summary>L'errore di una fonte in parole semplici (senza indirizzi né credenziali).</summary>
    internal static string Plain(string error)
    {
        var m = Regex.Match(error, @"\b([45]\d\d)\b");
        if (error.Contains("crediti")) return "hai finito le richieste di oggi.";
        return m.Success ? m.Value switch
        {
            "401" or "403" => "non fa entrare: ricontrolla utente, password o chiave.",
            "404" => "a quell'indirizzo non c'è: ricontrollalo.",
            "429" => "troppe richieste: riprova fra qualche minuto.",
            _ when m.Value[0] == '5' => "ha un guasto: riprova più tardi.",
            _ => "ha rifiutato la richiesta: ricontrolla l'indirizzo.",
        }
        : error.Contains("JSON", StringComparison.OrdinalIgnoreCase) || error.Contains("invalid start", StringComparison.OrdinalIgnoreCase) ? "risponde qualcosa che non si capisce: l'indirizzo è quello giusto?"
        : "non si raggiunge: controlla Internet e l'indirizzo.";
    }

    /// <summary>Chiede un percorso ad AirScout e aspetta la risposta.</summary>
    public static async Task<GuideResult> AirScoutAsync(VhfSettings s, string band, string myCall, string myLoc, TimeSpan timeout, CancellationToken ct = default)
    {
        if (!Locator.IsValid(myLoc)) return Check("AirScout: manca il locatore della stazione in YA-CONTEST.");
        var to = Geo.Destination(Geo.FromLocator(myLoc), 0, 300);
        var far = myCall.Contains('/') ? myCall : myCall + "/P";   // corrispondente finto: se AirScout lo annota non rovina nessun nominativo vero
        try
        {
            using var a = new AirScoutClient(s.AirScoutHost, s.AirScoutPort, s.AirScoutClient);
            var heard = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            a.Nearest += _ => heard.TrySetResult();
            var until = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < until)
            {
                a.AskPath(band, myCall, myLoc, far, Locator.FromLonLat(to.Lon, to.Lat));
                if (await Task.WhenAny(heard.Task, Task.Delay(1000, ct)) == heard.Task) return Ok("AirScout: risponde.");
                ct.ThrowIfCancellationRequested();
            }
        }
        catch (System.Net.Sockets.SocketException) { return Check($"AirScout: la porta {s.AirScoutPort} è occupata da un altro programma."); }
        return Check($"AirScout: non risponde. È aperto? Nelle sue opzioni il server va attivato, sulla porta {s.AirScoutPort}. Intanto gli aerei si calcolano qui.");
    }
}
