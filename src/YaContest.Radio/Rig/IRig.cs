// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Radio.Rig;

/// <summary>Com'è andato l'accertamento del MAIN: dov'era creduto, su un'altra banda, o non si può fare adesso (la radio trasmette).</summary>
public enum MainCheck { Same, Moved, OnAir }

/// <summary>
/// Una radio controllata dal programma. Tutti i metodi sono asincroni e non bloccano l'interfaccia; gli eventi
/// arrivano da un thread in sottofondo (l'interfaccia deve passare al proprio thread, es. Dispatcher.UIThread.Post).
/// </summary>
public interface IRig : IDisposable
{
    string Name { get; }
    DeviceStatus Status { get; }
    string LastError { get; }

    /// <summary>Frequenza di ricezione del VFO attivo, in kHz (0 se ancora sconosciuta).</summary>
    double FreqKHz { get; }
    /// <summary>Frequenza di trasmissione in split, in kHz (null se non in split o non leggibile).</summary>
    double? TxFreqKHz { get; }
    Mode Mode { get; }
    /// <summary>Modo come lo chiama Hamlib (USB, PKTUSB, CWR…), per la diagnosi.</summary>
    string RawMode { get; }
    bool Split { get; }
    int RitHz { get; }
    /// <summary>PTT comandato dal programma.</summary>
    bool Ptt { get; }
    /// <summary>La radio dice di trasmettere (PTT a mano, pedale, VOX, un altro programma): letto dal CAT, non comandato da qui.</summary>
    bool RadioTx => false;
    /// <summary>
    /// Si sa se la radio trasmette? Falso = non lo dice, o non glielo si chiede. Null = la banda è appena cambiata, o la radio non ha risposto, e manca una lettura
    /// fresca di <see cref="RadioTx"/>: poco dopo diventa vero o falso.
    /// </summary>
    bool? TxKnown => false;
    /// <summary>Due ricevitori (IC-9700): frequenza in kHz del SUB quando sulla radio è scelto lui; 0 = si ascolta il MAIN. Il resto dello stato è sempre quello del MAIN.</summary>
    double ListenKHz => 0;
    /// <summary>Scambia MAIN e SUB. Falso = non c'era niente da scambiare (il MAIN era già su quella banda).</summary>
    Task<bool> SwapMainSubAsync() => Task.FromResult(false);
    /// <summary>Due ricevitori: sul pannello è cambiata la banda e non si sa se del MAIN o passando al SUB. Prima di trasmettere e di registrare serve <see cref="CheckMainAsync"/>.</summary>
    bool MainDoubt => false;
    /// <summary>Accerta la banda del MAIN (se è già certa basta una lettura; senza i due ricevitori niente). Lancia se la radio non risponde.</summary>
    Task<MainCheck> CheckMainAsync() => Task.FromResult(MainCheck.Same);
    bool CanSendMorse { get; }
    /// <summary>Larghezza (Hz) del filtro di ricezione letta dalla radio; 0 = la radio non la dà.</summary>
    int FilterHz { get; }

    event Action<IRig>? FrequencyChanged;
    event Action<IRig>? ModeChanged;
    event Action<IRig>? FilterChanged;
    event Action<DeviceStatus, string>? StatusChanged;

    /// <summary>Collega la radio (ritenta da sola se cade). Lancia se il primo tentativo fallisce, ma continua a ritentare.</summary>
    Task ConnectAsync(CancellationToken ct = default);
    Task DisconnectAsync();
    Task SetFreqAsync(double khz);
    Task SetModeAsync(Mode mode);
    /// <summary>
    /// Larghezza del filtro di ricezione per il modo indicato (nome Hamlib): non fa nulla se nel frattempo la radio ha
    /// cambiato modo. Se la radio ne sceglie una più stretta di quella chiesta si prova la larghezza successiva.
    /// </summary>
    Task SetFilterAsync(string rawMode, int hz);
    /// <summary>Legge adesso dalla radio la larghezza del filtro; 0 se è in un altro modo o non la dà.</summary>
    Task<int> ReadFilterAsync(string rawMode) => Task.FromResult(0);
    /// <summary>Esegue <paramref name="f"/> mentre nessun altro comando parla con la radio (per usare la sua porta a mano).</summary>
    Task<T> ExclusiveAsync<T>(Func<T> f) => Task.Run(f);
    Task SetPttAsync(bool on);
    /// <summary>Split acceso/spento; con txKHz imposta anche la frequenza di trasmissione.</summary>
    Task SetSplitAsync(bool on, double? txKHz = null);
    Task SetRitAsync(int hz);
    /// <summary>Nota (pitch) del CW impostata sulla radio, in Hz (livello CWPITCH di Hamlib); null se la radio non la dà.</summary>
    Task<int?> GetCwPitchAsync();
    /// <summary>CW inviato dalla radio stessa (comando CAT), se la radio e Hamlib lo permettono.</summary>
    Task SendMorseAsync(string text);
    Task StopMorseAsync();
    /// <summary>Velocità (WPM) del keyer della radio; false se la radio o Hamlib non accettano il comando.</summary>
    Task<bool> SetKeySpeedAsync(int wpm) => Task.FromResult(false);
}

/// <summary>Come tradurre i modi tra il contest e la radio.</summary>
public sealed class RigModeOptions
{
    /// <summary>Per RTTY: true = AFSK in LSB-D (PKTLSB), false = FSK con il modo RTTY della radio.</summary>
    public bool RttyAsAfsk { get; set; }
    /// <summary>Per i modi digitali (FT8, FT4, PSK, DIGI): modo dati (PKTUSB) invece di USB.</summary>
    public bool DigitalUsesDataMode { get; set; } = true;
    /// <summary>Come interpretare i modi dati della radio (PKTUSB/PKTLSB) letti: di serie DIGI; per l'RTTY AFSK scegliere RTTY.</summary>
    public Mode DataModeMeans { get; set; } = Mode.DIGI;
    /// <summary>Il DATA della radio adesso è fonia? Si chiede a ogni lettura: dipende dal contest aperto. null = mai.</summary>
    public Func<bool>? DataIsSsb { get; set; }
    /// <summary>L'operatore fa la fonia in DATA: tornando in SSB (dopo un TUNE o dal programma) si rimette DATA, non USB.</summary>
    internal bool SsbInData { get; set; }
    /// <summary>CW reverse (CWR) invece di CW.</summary>
    public bool CwReverse { get; set; }
}

/// <summary>Traduzioni tra Mode del log e i modi di Hamlib (bit rmode_t e nomi di rigctld).</summary>
public static class RigModes
{
    public static Mode FromHamlibName(string name, RigModeOptions o)
    {
        string n = name.Trim().ToUpperInvariant();
        bool data = n is "PKTUSB" or "PKTLSB";
        if (data && o.DataIsSsb?.Invoke() == true) { o.SsbInData = true; return Mode.SSB; }
        if (data || n is "USB" or "LSB") o.SsbInData = false;
        return FromName(n, o);
    }

    static Mode FromName(string name, RigModeOptions o) => name switch
    {
        "CW" or "CWR" => Mode.CW,
        "USB" or "LSB" => Mode.SSB,
        "AM" or "SAM" or "AMS" or "DSB" => Mode.AM,
        "FM" or "WFM" or "FMN" => Mode.FM,
        "RTTY" or "RTTYR" => Mode.RTTY,
        "PKTUSB" or "PKTLSB" or "PKTFM" or "PKTAM" => o.DataModeMeans,
        "PSK" or "PSKR" => Mode.PSK,
        _ => Mode.SSB,
    };

    public static string HamlibName(ulong m) => m switch
    {
        Hamlib.HamlibNative.RIG_MODE_AM => "AM", Hamlib.HamlibNative.RIG_MODE_CW => "CW", Hamlib.HamlibNative.RIG_MODE_USB => "USB",
        Hamlib.HamlibNative.RIG_MODE_LSB => "LSB", Hamlib.HamlibNative.RIG_MODE_RTTY => "RTTY", Hamlib.HamlibNative.RIG_MODE_FM => "FM",
        Hamlib.HamlibNative.RIG_MODE_WFM => "WFM", Hamlib.HamlibNative.RIG_MODE_CWR => "CWR", Hamlib.HamlibNative.RIG_MODE_RTTYR => "RTTYR",
        Hamlib.HamlibNative.RIG_MODE_AMS => "AMS", Hamlib.HamlibNative.RIG_MODE_PKTLSB => "PKTLSB", Hamlib.HamlibNative.RIG_MODE_PKTUSB => "PKTUSB",
        Hamlib.HamlibNative.RIG_MODE_PKTFM => "PKTFM", 0 => "", _ => "0x" + m.ToString("X"),
    };

    public static ulong HamlibBits(string name) => name switch
    {
        "AM" => Hamlib.HamlibNative.RIG_MODE_AM, "CW" => Hamlib.HamlibNative.RIG_MODE_CW, "USB" => Hamlib.HamlibNative.RIG_MODE_USB,
        "LSB" => Hamlib.HamlibNative.RIG_MODE_LSB, "RTTY" => Hamlib.HamlibNative.RIG_MODE_RTTY, "FM" => Hamlib.HamlibNative.RIG_MODE_FM,
        "CWR" => Hamlib.HamlibNative.RIG_MODE_CWR, "RTTYR" => Hamlib.HamlibNative.RIG_MODE_RTTYR, "PKTLSB" => Hamlib.HamlibNative.RIG_MODE_PKTLSB,
        "PKTUSB" => Hamlib.HamlibNative.RIG_MODE_PKTUSB, "PKTFM" => Hamlib.HamlibNative.RIG_MODE_PKTFM, _ => Hamlib.HamlibNative.RIG_MODE_USB,
    };

    /// <summary>Modo della radio (nome Hamlib) per un modo del log alla frequenza data (LSB sotto 10 MHz tranne i 60 m).</summary>
    public static string ToHamlibName(Mode m, double khz, RigModeOptions o)
    {
        bool lower = khz > 0 && khz < 10000 && !(khz >= 5250 && khz <= 5450);
        return m switch
        {
            Mode.CW => o.CwReverse ? "CWR" : "CW",
            Mode.SSB when o.SsbInData && o.DataIsSsb?.Invoke() == true => lower ? "PKTLSB" : "PKTUSB",
            Mode.SSB => lower ? "LSB" : "USB",
            Mode.AM => "AM",
            Mode.FM => "FM",
            Mode.RTTY => o.RttyAsAfsk ? "PKTLSB" : "RTTY",
            Mode.PSK or Mode.FT8 or Mode.FT4 or Mode.DIGI or Mode.MSK144 or Mode.JT6M or Mode.FSK441 => o.DigitalUsesDataMode ? "PKTUSB" : "USB",
            _ => "USB",
        };
    }
}
