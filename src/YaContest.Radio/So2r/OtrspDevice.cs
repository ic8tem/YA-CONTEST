// YA-CONTEST — GPL-3.0-or-later
// Dispositivo SO2R con il protocollo OTRSP (Open Two Radio Switching Protocol).
// Fonte: "Open Two Radio Switching Protocol (OTRSP)", versione 0.9 del 19-03-2022, Paul Young (K1XM),
// https://www.k1xm.org/OTRSP/OTRSP_Protocol.pdf (licenza CC BY 3.0; il protocollo è aperto, qui sono presi solo i
// fatti di protocollo). Provato anche contro il sottoinsieme di SO2R MINI di YO3HEX (firmware CC0: TX1/TX2, RX1/RX2,
// RX1S/RX2S, ?NAME, ?FW).
//
// Riassunto: porta 9600 8N1. Ogni comando, risposta ed evento termina con CR (13). Comandi:
//   TXn          fuoco di trasmissione sulla radio n (1 o 2): da mandare PRIMA del PTT, mai durante la trasmissione
//                (il dispositivo risponderebbe con l'evento $AB e il programma deve interrompere la trasmissione);
//   RXn          cuffie: radio n in tutte e due le orecchie; RXnS stereo (radio 1 a sinistra, radio 2 a destra),
//                RXnR stereo invertito; se il dispositivo non sa fare lo stereo resta la radio n;
//   AUXxn        porta ausiliaria x (0…9) al valore n (0…255); per convenzione AUX1 = banda/antenna della radio 1,
//                AUX2 = della radio 2;
//   BANDxn       banda della radio x come frequenza in MHz dell'inizio banda (es. 3.5, 144);
//   ?            "ping": il dispositivo risponde «?»;  ?NAME, ?FW: nome e versione del firmware;
//   ?TX, ?RX     fuoco attuale (può essere diverso se è stato forzato dal pannello del dispositivo);
//   ETX1 / ERX1  abilitano gli eventi $TXn / $RXn; l'evento $AB chiede di interrompere la trasmissione.
// Una query sconosciuta torna indietro uguale («?ABC»). Il dispositivo risponde entro 250 ms. Comandi lunghi al
// massimo 16 caratteri; il buffer del dispositivo può essere di soli 64 caratteri, quindi niente raffiche.
// PTT e CW possono stare su RTS e DTR della stessa porta (facoltativo): YA-CONTEST li gestisce con le impostazioni
// del PTT e del CW già esistenti (stessa porta, linea RTS per il PTT, DTR per il CW).
using System.Globalization;
using System.Text;
using YaContest.Radio.Ports;

namespace YaContest.Radio.So2r;

/// <summary>Come la radio senza fuoco arriva nelle cuffie.</summary>
public enum OtrspHeadphones
{
    /// <summary>Solo la radio col fuoco in tutte e due le orecchie (RX1 / RX2).</summary>
    Mono,
    /// <summary>Stereo: radio 1 a sinistra, radio 2 a destra (RX1S / RX2S).</summary>
    Stereo,
    /// <summary>Stereo invertito: radio 1 a destra, radio 2 a sinistra (RX1R / RX2R).</summary>
    ReverseStereo,
}

/// <summary>Impostazioni del dispositivo OTRSP.</summary>
public sealed record OtrspSettings
{
    public string PortName { get; init; } = "";
    public int Baud { get; init; } = 9600;
    /// <summary>Attesa per le risposte alle query (ms); il protocollo chiede al dispositivo di rispondere entro 250 ms.</summary>
    public int QueryTimeoutMs { get; init; } = 400;
    public SerialSettings Serial => new(Baud > 0 ? Baud : 9600);
}

/// <summary>Comandi OTRSP come testo (senza il CR finale).</summary>
public static class Otrsp
{
    public const char Cr = '\r';

    public static string Tx(int radio) => "TX" + CheckRadio(radio);

    public static string Rx(int radio, OtrspHeadphones mode) => "RX" + CheckRadio(radio) + mode switch
    {
        OtrspHeadphones.Stereo => "S",
        OtrspHeadphones.ReverseStereo => "R",
        _ => "",
    };

    /// <summary>AUXxn: porta 0…9, valore 0…255 in decimale.</summary>
    public static string Aux(int port, int value)
    {
        if (port is < 0 or > 9) throw new ArgumentOutOfRangeException(nameof(port), "porta AUX 0…9");
        if (value is < 0 or > 255) throw new ArgumentOutOfRangeException(nameof(value), "valore AUX 0…255");
        return "AUX" + port + value.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>BANDxn con l'inizio banda in MHz (es. 3.5, 14, 144); null se la frequenza non è in una banda nota.</summary>
    public static string? Band(int radio, double khz) =>
        BandStartMHz(khz) is { } mhz ? "BAND" + CheckRadio(radio) + mhz.ToString("0.###", CultureInfo.InvariantCulture) : null;

    static int CheckRadio(int radio) => radio is 1 or 2 ? radio : throw new ArgumentOutOfRangeException(nameof(radio), "OTRSP comanda la radio 1 o la radio 2");

    static readonly (double LowKhz, double HighKhz, double StartMHz, int Bcd)[] Bands =
    {
        (1800, 2000, 1.8, 1), (3500, 4000, 3.5, 2), (5250, 5450, 5.3, 0), (7000, 7300, 7, 3), (10100, 10150, 10.1, 4),
        (14000, 14350, 14, 5), (18068, 18168, 18, 6), (21000, 21450, 21, 7), (24890, 24990, 24.9, 8), (28000, 29700, 28, 9),
        (50000, 54000, 50, 10), (70000, 71000, 70, 0), (144000, 148000, 144, 0), (430000, 440000, 430, 0), (1240000, 1300000, 1240, 0),
    };

    public static double? BandStartMHz(double khz) => Bands.FirstOrDefault(b => khz >= b.LowKhz && khz <= b.HighKhz) is { StartMHz: > 0 } x ? x.StartMHz : null;

    /// <summary>
    /// Codice di banda BCD dello standard Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8,
    /// 10 = 9, 6 m = 10), quello che leggono quasi tutti i decodificatori di banda; 0 fuori da queste bande.
    /// </summary>
    public static int YaesuBcd(double khz) => Bands.FirstOrDefault(b => khz >= b.LowKhz && khz <= b.HighKhz).Bcd;
}

/// <summary>
/// Dispositivo SO2R OTRSP su una <see cref="SharedPort"/> (seriale, o di rete per le prove). Comandi senza attesa,
/// query con risposta, eventi spontanei. Il fuoco di trasmissione non si cambia mai mentre il programma trasmette
/// (<see cref="Transmitting"/>): il comando viene rifiutato con un errore.
/// </summary>
public sealed class OtrspDevice : IDisposable
{
    readonly Func<SharedPort> _portFactory;
    readonly object _lock = new();
    readonly StringBuilder _line = new();
    readonly List<(string Prefix, TaskCompletionSource<string> Tcs)> _waiting = new();
    SharedPort? _port;

    public OtrspDevice(OtrspSettings settings, Func<SharedPort>? portFactory = null)
    {
        Settings = settings;
        _portFactory = portFactory ?? (() => SerialPortManager.Default.Acquire(settings.PortName, settings.Serial));
    }

    public OtrspSettings Settings { get; }
    public bool IsOpen => _port?.IsOpen == true;
    /// <summary>Nome dato dal dispositivo (?NAME), vuoto se non ancora letto.</summary>
    public string Name { get; private set; } = "";
    /// <summary>Versione del firmware (?FW), vuota se non ancora letta.</summary>
    public string Firmware { get; private set; } = "";
    /// <summary>Radio con il fuoco di trasmissione (1, 2; 0 = non ancora impostato).</summary>
    public int TxRadio { get; private set; }
    /// <summary>Ultima scelta delle cuffie mandata (es. «RX1S»), vuota se nessuna.</summary>
    public string RxSelection { get; private set; } = "";
    /// <summary>Il programma sta trasmettendo: TXn è rifiutato. Lo imposta chi comanda il PTT.</summary>
    public bool Transmitting { get; set; }

    /// <summary>Ogni riga mandata («→ TX1») e ricevuta («← NAME …»), per il registro e il pannello di prova.</summary>
    public event Action<string>? Log;
    /// <summary>Evento spontaneo del dispositivo senza il «$» (es. «TX2», «RX1S», «AB», «CR01»).</summary>
    public event Action<string>? DeviceEvent;
    /// <summary>Il dispositivo chiede di interrompere la trasmissione (evento $AB).</summary>
    public event Action? Abort;
    /// <summary>La porta è caduta.</summary>
    public event Action<string>? Faulted;

    /// <summary>Apre la porta (non manda nulla).</summary>
    public void Open()
    {
        if (_port != null) return;
        var p = _portFactory();
        p.DataReceived += OnData;
        p.Faulted += OnFault;
        _port = p;
    }

    public void Close()
    {
        var p = _port; _port = null;
        if (p == null) return;
        p.DataReceived -= OnData;
        p.Faulted -= OnFault;
        lock (_lock) { foreach (var w in _waiting) w.Tcs.TrySetCanceled(); _waiting.Clear(); }
        try { p.Release(); } catch { }
    }

    public void Dispose() => Close();

    /// <summary>Manda una riga di comando (aggiunge il CR).</summary>
    public void Send(string command)
    {
        var p = _port ?? throw new IOException("porta del dispositivo SO2R non aperta");
        if (command.Length == 0 || command.Length > 15) throw new ArgumentException("comando OTRSP vuoto o più lungo di 15 caratteri");
        p.Write(Encoding.UTF8.GetBytes(command + Otrsp.Cr));
        try { Log?.Invoke("→ " + command); } catch { }
    }

    /// <summary>Fuoco di trasmissione sulla radio 1 o 2. Mai durante la trasmissione.</summary>
    public void SetTx(int radio)
    {
        if (Transmitting) throw new InvalidOperationException("SO2R: il fuoco di trasmissione non si cambia mentre si trasmette");
        Send(Otrsp.Tx(radio));
        TxRadio = radio;
    }

    /// <summary>Porta il fuoco di trasmissione sulla radio indicata se non c'è già; vero se il comando è partito.</summary>
    public bool EnsureTx(int radio)
    {
        if (TxRadio == radio) return false;
        SetTx(radio);
        return true;
    }

    /// <summary>Cuffie: radio col fuoco e modo (mono, stereo, stereo invertito).</summary>
    public void SetRx(int radio, OtrspHeadphones mode)
    {
        var c = Otrsp.Rx(radio, mode);
        Send(c);
        RxSelection = c;
    }

    public void SetAux(int port, int value) => Send(Otrsp.Aux(port, value));

    /// <summary>Banda della radio (BANDxn); falso se la frequenza non è in una banda nota.</summary>
    public bool SetBand(int radio, double khz)
    {
        var c = Otrsp.Band(radio, khz);
        if (c == null) return false;
        Send(c);
        return true;
    }

    /// <summary>
    /// Query (senza «?» e senza CR, es. «NAME»): risposta senza il CR (es. «NAME SO2R MINI»), «?NAME» se il dispositivo
    /// non conosce il comando, null se non risponde in tempo.
    /// </summary>
    public async Task<string?> QueryAsync(string keyword, int timeoutMs = 0)
    {
        var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var prefix = keyword.Length == 0 ? "?" : keyword;
        lock (_lock) _waiting.Add((prefix, tcs));
        try
        {
            Send("?" + keyword);
            var done = await Task.WhenAny(tcs.Task, Task.Delay(timeoutMs > 0 ? timeoutMs : Settings.QueryTimeoutMs)).ConfigureAwait(false);
            return done == tcs.Task && tcs.Task.Status == TaskStatus.RanToCompletion ? tcs.Task.Result : null;
        }
        finally { lock (_lock) _waiting.RemoveAll(w => w.Tcs == tcs); }
    }

    /// <summary>Il dispositivo c'è? (query vuota «?», risposta «?»).</summary>
    public async Task<bool> PingAsync() => await QueryAsync("").ConfigureAwait(false) != null;

    /// <summary>Legge nome e firmware (?NAME, ?FW); vero se ha risposto almeno a uno dei due.</summary>
    public async Task<bool> IdentifyAsync()
    {
        var n = await QueryAsync("NAME").ConfigureAwait(false);
        var f = await QueryAsync("FW").ConfigureAwait(false);
        if (n != null && n.StartsWith("NAME", StringComparison.Ordinal)) Name = n[4..].Trim();
        if (f != null && f.StartsWith("FW", StringComparison.Ordinal)) Firmware = f[2..].Trim();
        return Name.Length > 0 || Firmware.Length > 0;
    }

    void OnFault(string msg) { try { Faulted?.Invoke(msg); } catch { } }

    void OnData(byte[] data)
    {
        var lines = new List<string>();
        lock (_lock)
        {
            foreach (var b in data)
            {
                if (b == 13 || b == 10)
                {
                    if (_line.Length > 0) { lines.Add(_line.ToString()); _line.Clear(); }
                    continue;
                }
                if (_line.Length < 80) _line.Append((char)b);   // risposte < 40 caratteri secondo il protocollo
            }
        }
        foreach (var l in lines) Handle(l);
    }

    void Handle(string line)
    {
        try { Log?.Invoke("← " + line); } catch { }
        if (line.StartsWith('$'))
        {
            var ev = line[1..];
            if (ev.StartsWith("TX", StringComparison.Ordinal) && ev.Length >= 3 && ev[2] is '1' or '2') TxRadio = ev[2] - '0';
            else if (ev.StartsWith("RX", StringComparison.Ordinal)) RxSelection = ev;
            try { DeviceEvent?.Invoke(ev); } catch { }
            if (ev == "AB") try { Abort?.Invoke(); } catch { }
            return;
        }
        TaskCompletionSource<string>? hit = null;
        lock (_lock)
        {
            // risposta «KEYWORD…», oppure «?KEYWORD» per un comando sconosciuto, oppure «?» al ping
            int i = _waiting.FindIndex(w => w.Prefix == "?" ? line == "?" : line.StartsWith(w.Prefix, StringComparison.Ordinal) || line == "?" + w.Prefix);
            if (i >= 0) { hit = _waiting[i].Tcs; _waiting.RemoveAt(i); }
        }
        hit?.TrySetResult(line);
    }
}
