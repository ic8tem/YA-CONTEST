// YA-CONTEST — GPL-3.0-or-later
// Impostazioni e stato del collegamento di rete Icom (protocollo UDP di RS-BA1 / wfview).
namespace YaContest.Radio.Icom;

/// <summary>Impostazioni per collegarsi a una radio Icom sulla LAN (IC-7610, IC-9700, IC-705, IC-7851, IC-R8600, IC-905…).</summary>
public sealed record IcomLanSettings
{
    /// <summary>Indirizzo IP o nome della radio (o del server RS-BA1 Remote Utility / wfview server).</summary>
    public string Host { get; init; } = "";
    /// <summary>Porta di controllo UDP impostata sulla radio (menu Network: "Control Port", di solito 50001).</summary>
    public int ControlPort { get; init; } = 50001;
    /// <summary>Utente di rete impostato sulla radio (menu Network User).</summary>
    public string User { get; init; } = "";
    public string Password { get; init; } = "";
    /// <summary>
    /// Indirizzo CI-V della radio da usare quando il server ne offre più d'una (wfview server, Remote Utility):
    /// null = la prima. Con una radio sola non serve.
    /// </summary>
    public byte? CivAddress { get; init; }
    /// <summary>Nome del computer mostrato dalla radio ("in uso da …"). Al massimo 15 caratteri ASCII.</summary>
    public string ClientName { get; init; } = "YA-CONTEST";

    /// <summary>Tempo massimo per Open() (accesso + apertura del flusso CI-V).</summary>
    public int OpenTimeoutMs { get; init; } = 10000;
    /// <summary>Senza pacchetti dalla radio per questo tempo il collegamento è considerato perso e si ricollega.</summary>
    public int LinkTimeoutMs { get; init; } = 5000;
    /// <summary>Attesa prima di ogni nuovo tentativo dopo una caduta (raddoppia fino a 4 volte questo valore).</summary>
    public int ReconnectDelayMs { get; init; } = 2000;

    public override string ToString() => $"{User}@{Host}:{ControlPort}";
}

public enum IcomLanState
{
    /// <summary>Chiuso (prima di Open o dopo Close).</summary>
    Closed,
    /// <summary>Accesso in corso (are-you-there, login, token, richiesta del flusso CI-V).</summary>
    Connecting,
    /// <summary>Flusso CI-V aperto: i comandi passano.</summary>
    Connected,
    /// <summary>Collegamento perso, nuovo tentativo in corso o in attesa.</summary>
    Reconnecting,
    /// <summary>Errore che non si risolve da solo (utente/password errati): serve correggere le impostazioni.</summary>
    Error,
}
