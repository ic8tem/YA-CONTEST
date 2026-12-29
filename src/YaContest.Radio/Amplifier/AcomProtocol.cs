// YA-CONTEST — GPL-3.0-or-later
// Protocollo binario RS-232 degli amplificatori ACOM a stato solido: trame, somma di controllo, decodifica dei messaggi
// e costruzione dei comandi. Fonte principale: documento ufficiale ACOM "RS-232 Serial Communication Protocol
// Description for ACOM solid-state amplifiers" (seconda edizione R01, gennaio 2026). Decodificatore di flusso,
// costruttori dei comandi e decodifica del messaggio 0x2F portati da danohman/acom-controller, src/protocol/frame.rs,
// commands.rs, messages.rs, bands.rs (GPL-3.0-or-later, https://github.com/danohman/acom-controller, commit ad1e38e).
// Nessuna I/O qui: logica pura, provata in tests/YaContest.Tests/AcomTests.cs.
namespace YaContest.Radio.Amplifier;

/// <summary>Modello (codice "Amplifier Type" del messaggio 0x11; 100 = ACOM 2000A a valvole, protocollo diverso).</summary>
public enum AcomModel
{
    Unknown = 0,
    Acom600S = 1,
    Acom1200S = 2,
    Acom700S = 3,
    Acom600SNewLpf = 4,
    Acom2020S = 5,
    Acom500S = 6,
    Acom1400S = 7,
    Acom2000A = 100,
}

/// <summary>Stato operativo (nibble alto del byte "Amp_State" del 0x2F; per il 2000A dai messaggi O/S/1…4).</summary>
public enum AcomMode
{
    Unknown, Off, Reset, Init, Debug, Service, Standby, OperateRx, OperateTx,
    /// <summary>Procedura ATAC: accordo dell'ATU / cambio d'antenna.</summary>
    Tuning,
    /// <summary>Menu "Set System Parameters".</summary>
    Setup,
    /// <summary>Spegnimento in corso (anche raffreddamento supplementare).</summary>
    TurningOff,
}

/// <summary>Una banda dell'amplificatore (numero come sul filo).</summary>
public sealed record AcomBand(int Number, string Name, int LowKhz, int HighKhz);

public static class AcomInfo
{
    public static string Name(AcomModel m) => m switch
    {
        AcomModel.Acom600S => "ACOM 600S",
        AcomModel.Acom1200S => "ACOM 1200S",
        AcomModel.Acom700S => "ACOM 700S",
        AcomModel.Acom600SNewLpf => "ACOM 600S (nuovi LPF)",
        AcomModel.Acom2020S => "ACOM 2020S",
        AcomModel.Acom500S => "ACOM 500S",
        AcomModel.Acom1400S => "ACOM 1400S",
        AcomModel.Acom2000A => "ACOM 2000A",
        _ => "ACOM",
    };

    public static string ModeText(AcomMode m) => m switch
    {
        AcomMode.Off => "spento",
        AcomMode.Reset => "riavvio",
        AcomMode.Init => "avvio",
        AcomMode.Debug => "debug",
        AcomMode.Service => "servizio",
        AcomMode.Standby => "STANDBY",
        AcomMode.OperateRx => "OPERATE",
        AcomMode.OperateTx => "TX",
        AcomMode.Tuning => "accordo ATU",
        AcomMode.Setup => "menu impostazioni",
        AcomMode.TurningOff => "spegnimento",
        _ => "?",
    };

    /// <summary>Bande degli S (1…11 per tutti, 12 = 4 m solo sul 500S).</summary>
    public static readonly AcomBand[] SolidStateBands =
    {
        new(1, "160 m", 1800, 2000), new(2, "80 m", 3500, 4000), new(3, "60 m", 5060, 5450), new(4, "40 m", 7000, 7300),
        new(5, "30 m", 10100, 10150), new(6, "20 m", 14000, 14350), new(7, "17 m", 18068, 18168), new(8, "15 m", 21000, 21450),
        new(9, "12 m", 24890, 24990), new(10, "10 m", 28000, 29700), new(11, "6 m", 50000, 54000), new(12, "4 m", 69900, 70500),
    };

    /// <summary>Bande dell'ACOM 2000A (numero "b" del messaggio W1: 1…9, niente 60 m e 6 m).</summary>
    public static readonly AcomBand[] Acom2000ABands =
    {
        new(1, "160 m", 1800, 2000), new(2, "80 m", 3500, 4000), new(3, "40 m", 7000, 7300), new(4, "30 m", 10100, 10150),
        new(5, "20 m", 14000, 14350), new(6, "17 m", 18068, 18168), new(7, "15 m", 21000, 21450), new(8, "12 m", 24890, 24990),
        new(9, "10 m", 28000, 29700),
    };

    public static int MaxBand(AcomModel m) => m == AcomModel.Acom500S ? 12 : 11;

    public static AcomBand? Band(AcomModel m, int number)
    {
        var t = m == AcomModel.Acom2000A ? Acom2000ABands : SolidStateBands;
        foreach (var b in t) if (b.Number == number && (m == AcomModel.Acom2000A || number <= MaxBand(m))) return b;
        return null;
    }

    /// <summary>Banda che contiene la frequenza (kHz), tra quelle del modello; tolleranza di 25 kHz ai bordi.</summary>
    public static AcomBand? BandForFrequency(AcomModel m, double khz)
    {
        var t = m == AcomModel.Acom2000A ? Acom2000ABands : SolidStateBands;
        foreach (var b in t)
            if ((m == AcomModel.Acom2000A || b.Number <= MaxBand(m)) && khz >= b.LowKhz - 25 && khz <= b.HighKhz + 25) return b;
        return null;
    }

    /// <summary>Le frequenze dei 4 m viaggiano 10 MHz più basse per stare in 16 bit: sopra 54005 kHz si aggiungono 10000.</summary>
    public static int FixFrequency(int raw) => raw > 54005 ? raw + 10000 : raw;

    /// <summary>Fondo scala (W) della diretta e della riflessa per il modello, per le barre dell'interfaccia.</summary>
    public static (int Forward, int Reflected) MeterFullScale(AcomModel m) => m switch
    {
        AcomModel.Acom600S or AcomModel.Acom600SNewLpf => (700, 150),
        AcomModel.Acom700S => (800, 170),
        AcomModel.Acom500S => (600, 100),
        AcomModel.Acom1400S => (1400, 250),
        AcomModel.Acom2020S => (2000, 300),
        AcomModel.Acom2000A => (2000, 300),
        _ => (1200, 250),
    };
}

/// <summary>Trama verificata: indirizzo e dati (i byte fra la lunghezza e la somma di controllo).</summary>
public readonly record struct AcomFrame(byte Address, byte[] Data);

/// <summary>Trame degli S: 0x55 | indirizzo | lunghezza (tutta la trama) | dati… | somma. La somma di tutti i byte vale 0 mod 256.</summary>
public static class AcomWire
{
    public const byte Start = 0x55;
    public const int MinLength = 4;

    public static byte Checksum(ReadOnlySpan<byte> bytes)
    {
        byte s = 0;
        foreach (var b in bytes) s += b;
        return (byte)(0 - s);
    }

    public static byte[] Encode(byte address, ReadOnlySpan<byte> data)
    {
        int len = data.Length + MinLength;
        if (len > 255) throw new ArgumentException("trama ACOM troppo lunga");
        var o = new byte[len];
        o[0] = Start; o[1] = address; o[2] = (byte)len;
        data.CopyTo(o.AsSpan(3));
        o[len - 1] = Checksum(o.AsSpan(0, len - 1));
        return o;
    }

    /// <summary>Vero se la trama intera (con la somma) è valida.</summary>
    public static bool IsValid(ReadOnlySpan<byte> frame) =>
        frame.Length >= MinLength && frame[0] == Start && frame[2] == frame.Length && Checksum(frame) == 0;
}

/// <summary>
/// Decodificatore a flusso: riceve pezzi qualsiasi di byte, restituisce le trame con somma giusta e si risincronizza
/// dopo un errore scartando un byte alla volta. Non è thread-safe: lo usa un solo thread.
/// </summary>
public sealed class AcomFrameDecoder
{
    readonly List<byte> _buf = new();
    /// <summary>Trame scartate per somma o lunghezza sbagliate.</summary>
    public long Errors { get; private set; }

    /// <summary>Scarta una trama a metà (dopo una pausa sulla linea più lunga dei 20 ms fra i messaggi).</summary>
    public void Reset() => _buf.Clear();
    public int Pending => _buf.Count;

    /// <summary>
    /// Pausa sulla linea con byte in sospeso: il 0x55 in testa era un falso inizio (rumore) con una lunghezza che non
    /// arriverà mai. Lo si scarta e si rilegge il resto, così una trama valida rimasta dietro non va persa; quello che
    /// resta incompleto alla fine viene buttato.
    /// </summary>
    public List<AcomFrame> Flush()
    {
        var o = new List<AcomFrame>();
        while (_buf.Count > 0)
        {
            _buf.RemoveAt(0); Errors++;
            o.AddRange(Push(ReadOnlySpan<byte>.Empty));
        }
        return o;
    }

    public List<AcomFrame> Push(ReadOnlySpan<byte> chunk)
    {
        foreach (var b in chunk) _buf.Add(b);
        var o = new List<AcomFrame>();
        while (true)
        {
            int s = _buf.IndexOf(AcomWire.Start);
            if (s < 0) { _buf.Clear(); break; }
            if (s > 0) _buf.RemoveRange(0, s);
            if (_buf.Count < 3) break;
            int len = _buf[2];
            if (len < AcomWire.MinLength) { Errors++; _buf.RemoveAt(0); continue; }
            if (_buf.Count < len) break;
            byte sum = 0;
            for (int i = 0; i < len; i++) sum += _buf[i];
            if (sum == 0)
            {
                o.Add(new AcomFrame(_buf[1], _buf.GetRange(3, len - 4).ToArray()));
                _buf.RemoveRange(0, len);
            }
            else { Errors++; _buf.RemoveAt(0); }
        }
        return o;
    }
}

/// <summary>Indirizzi dei messaggi degli S.</summary>
public static class AcomAddr
{
    public const byte BadMessage = 0x01, Ok = 0x03, Err = 0x04;
    public const byte SystemInfo = 0x11, Settings = 0x12, Serial = 0x13, Hello1 = 0x14, Hello2 = 0x15;
    public const byte ErrorCodes = 0x21, BandInfo = 0x27, CatFromAmp = 0x2C, RfPowers = 0x2D, Telemetry = 0x2F;
    public const byte HardFault1 = 0x31, HardFault2 = 0x32;
    // computer → amplificatore
    public const byte Command = 0x81, HelloSet1 = 0x83, HelloSet2 = 0x84, Ack = 0x86;
    public const byte TelemetryOff = 0x91, TelemetryOn = 0x92, CyclicMessage = 0xAA, CatToAmp = 0xB0;
}

/// <summary>Comandi computer → amplificatore (trame complete pronte da spedire).</summary>
public static class AcomCommands
{
    static byte[] Management(byte cmd, byte hi, byte lo) => AcomWire.Encode(AcomAddr.Command, new byte[] { cmd, hi, lo, 0 });

    /// <summary>Conferma di un messaggio ricevuto (va mandata per ognuno, altrimenti l'amplificatore lo ripete fino a 5 volte).</summary>
    public static byte[] Ack(byte receivedAddress) => AcomWire.Encode(AcomAddr.Ack, new[] { receivedAddress });
    /// <summary>Chiede un messaggio una volta (es. 0x11 configurazione, 0x27 banda, 0x21 errori).</summary>
    public static byte[] Request(byte address) => Management(0x01, 0, address);
    public static byte[] Standby() => Management(0x02, 0, 0x05);
    public static byte[] Operate() => Management(0x02, 0, 0x06);
    /// <summary>Spegnimento (procedura di spegnimento dell'amplificatore, con raffreddamento se serve).</summary>
    public static byte[] PowerOff() => Management(0x02, 0, 0x0A);
    public static byte[] ProhibitTx() => Management(0x02, 0, 0x40);
    public static byte[] AllowTx() => Management(0x02, 0, 0x80);
    /// <summary>Azzera i guasti lievi (SOFT FAULT) e il segnale "ultimo spegnimento per guasto grave".</summary>
    public static byte[] ClearSoftFaults() => Management(0x08, 0, 0);
    /// <summary>Banda esatta (1…11, 1…12 sul 500S).</summary>
    public static byte[] SetBand(int band) => Management(0x09, (byte)band, 0x8F);
    public static byte[] NextBand() => Management(0x09, 0, 0x80);
    public static byte[] PreviousBand() => Management(0x09, 0, 0x40);
    /// <summary>Antenna esatta 1…4 (ASEL/ATU).</summary>
    public static byte[] SetAntenna(int antenna) => Management(0x09, (byte)antenna, 0x3F);
    /// <summary>Accordo completo dell'ATU.</summary>
    public static byte[] AtuFullTune() => Management(0x0E, 0, 0x01);
    public static byte[] TelemetryEnable(bool on) => AcomWire.Encode(on ? AcomAddr.TelemetryOn : AcomAddr.TelemetryOff, ReadOnlySpan<byte>.Empty);

    /// <summary>
    /// Frequenza della radio passata all'amplificatore (messaggio 0xB0, CAT_Set_Freq, kHz, byte più significativo
    /// prima). Il costruttore lo dichiara sperimentale: di serie YA-CONTEST cambia banda con <see cref="SetBand"/>.
    /// </summary>
    public static byte[] CatFrequency(int khz)
    {
        int v = khz > 54005 ? khz - 10000 : khz;
        v = Math.Clamp(v, 0, 0xFFFF);
        return AcomWire.Encode(AcomAddr.CatToAmp, new byte[] { 0x04, 0, 0, (byte)(v >> 8), (byte)v });
    }
}

/// <summary>Contenuto del messaggio ciclico 0x2F (72 byte), la telemetria principale.</summary>
public sealed record AcomTelemetry
{
    public byte StateByte { get; init; }
    public AcomMode Mode { get; init; }
    public ushort Flags1 { get; init; }
    public ushort Flags2 { get; init; }
    public uint ClockSeconds { get; init; }
    public double Temp1C { get; init; }
    public double Temp2C { get; init; }
    public double InputW { get; init; }
    public int ForwardW { get; init; }
    public int ReflectedW { get; init; }
    public double Swr { get; init; }
    public double Dissipation1W { get; init; }
    public double Vcc5V { get; init; }
    public double Vcc26V { get; init; }
    public double Hv1V { get; init; }
    /// <summary>Valore grezzo di ID1: mA per tutti, mA/10 sul 2020S (vedi <see cref="DrainCurrentA"/>).</summary>
    public int Id1Raw { get; init; }
    public int FrequencyKhz { get; init; }
    public int AlarmCode { get; init; }
    public int AlarmParameter { get; init; }
    /// <summary>Velocità della ventola 0…4.</summary>
    public int FanSpeed { get; init; }
    /// <summary>Canale del filtro passa-basso attivo (0 = nessuno).</summary>
    public int LpfChannel { get; init; }
    public byte SystemFlags { get; init; }

    /// <summary>OPR/TX consentito (FLAG_TX_ACCESS).</summary>
    public bool TxAccess => (Flags2 & (1 << 4)) != 0;
    /// <summary>Corrente di drain in A secondo il modello (il 2020S la manda in decine di mA).</summary>
    public double DrainCurrentA(AcomModel m) => Id1Raw * (m == AcomModel.Acom2020S ? 0.01 : 0.001);

    public static AcomMode ModeFromState(byte b) => (b >> 4) switch
    {
        1 => AcomMode.Reset, 2 => AcomMode.Init, 3 => AcomMode.Debug, 4 => AcomMode.Service, 5 => AcomMode.Standby,
        6 => AcomMode.OperateRx, 7 => AcomMode.OperateTx, 8 => AcomMode.Tuning, 9 => AcomMode.Setup, 0xA => AcomMode.TurningOff,
        _ => AcomMode.Unknown,
    };

    static ushort U16(byte[] d, int i) => (ushort)(d[i] | d[i + 1] << 8);

    /// <summary>Decodifica i dati del 0x2F (indice nei dati = byte della trama − 3); null se troppo corti.</summary>
    public static AcomTelemetry? Decode(byte[] d)
    {
        if (d.Length < 68) return null;
        return new AcomTelemetry
        {
            StateByte = d[0],
            Mode = ModeFromState(d[0]),
            Flags1 = U16(d, 1),
            Flags2 = U16(d, 3),
            ClockSeconds = (uint)(U16(d, 9) << 16 | U16(d, 11)),
            Temp1C = U16(d, 13) == 0 ? 0 : U16(d, 13) - 273.15,
            Temp2C = U16(d, 15) == 0 ? 0 : U16(d, 15) - 273.15,
            InputW = U16(d, 17) / 10.0,
            ForwardW = U16(d, 19),
            ReflectedW = U16(d, 21),
            Swr = U16(d, 23) / 100.0,
            Dissipation1W = U16(d, 25) / 10.0,
            Vcc5V = U16(d, 33) / 1000.0,
            Vcc26V = U16(d, 35) / 10.0,
            Hv1V = U16(d, 37) / 10.0,
            Id1Raw = U16(d, 41),
            FrequencyKhz = AcomInfo.FixFrequency(U16(d, 45)),
            AlarmCode = d[63],
            AlarmParameter = U16(d, 64),
            FanSpeed = d[66] >> 4,
            LpfChannel = d[66] & 0x0F,
            SystemFlags = d[67],
        };
    }
}

/// <summary>Configurazione dal messaggio 0x11.</summary>
public sealed record AcomSystemInfo(AcomModel Model, string Firmware, string Serial, int HardFaultCount)
{
    public static AcomSystemInfo? Decode(byte[] d)
    {
        if (d.Length < 26) return null;
        var model = Enum.IsDefined(typeof(AcomModel), (int)d[0]) && d[0] != 0 && d[0] < 100 ? (AcomModel)d[0] : AcomModel.Unknown;
        var sn = new System.Text.StringBuilder();
        for (int i = 13; i < 25 && d[i] != 0; i++) sn.Append(d[i] is >= 0x20 and < 0x7F ? (char)d[i] : '?');
        return new AcomSystemInfo(model, $"{d[1]}.{d[2]}", sn.ToString().Trim(), d[25]);
    }
}

/// <summary>Banda e antenna dal messaggio 0x27 (mandato a ogni cambio di banda o segmento).</summary>
public sealed record AcomBandInfo(int Antenna, int Band, int Segment, int LowKhz, int HighKhz)
{
    public static AcomBandInfo? Decode(byte[] d)
    {
        if (d.Length < 9) return null;
        return new AcomBandInfo(d[0], d[2], d[4], AcomInfo.FixFrequency(d[5] | d[6] << 8), AcomInfo.FixFrequency(d[7] | d[8] << 8));
    }
}
