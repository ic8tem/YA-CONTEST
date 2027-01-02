// YA-CONTEST — GPL-3.0-or-later
// Derivato da PC Controller 1K di IC8TEM (MainWindow.cs: decodifica dei messaggi, potenze e ROS), riusato con il
// permesso dell'autore. Stato dell'amplificatore Italab, impostazioni e decodifica dei messaggi testuali.
using System.Globalization;

namespace YaContest.Radio.Amplifier;

/// <summary>Spie dell'amplificatore (numero = cifra del messaggio P&lt;n&gt;&lt;0|1&gt;).</summary>
public enum ItalabIndicator
{
    /// <summary>P2: spia RESET (protezione intervenuta / reset richiesto).</summary>
    Reset = 2,
    /// <summary>P3: ON AIR (amplificatore in trasmissione). Non è un allarme.</summary>
    OnAir = 3,
    /// <summary>P4: allarme ROS.</summary>
    SwrAlarm = 4,
    /// <summary>P5: allarme potenza (pilotaggio/uscita eccessivi).</summary>
    PwrAlarm = 5,
    /// <summary>P6: allarme corrente.</summary>
    CurrAlarm = 6,
    /// <summary>P7: allarme temperatura.</summary>
    TempAlarm = 7,
}

/// <summary>Taratura dei wattmetri: P = fondo scala × (valore/255)².</summary>
public sealed record ItalabCalibration(double ForwardFullScaleW = ItalabCalibration.DefaultForwardFs,
                                       double ReflectedFullScaleW = ItalabCalibration.DefaultReflectedFs)
{
    /// <summary>Fondo scala della diretta (W al valore 255): corretto anche nello sketch originale.</summary>
    public const double DefaultForwardFs = 1200;
    /// <summary>Fondo scala della riflessa tarato da IC8TEM il 14/11/2026 (347 W con ROS 1,58 misurato).</summary>
    public const double DefaultReflectedFs = 103;
    /// <summary>Valori dello sketch Processing originale (Silent Remote Control ITB 2023).</summary>
    public const double OriginalForwardFs = 1200, OriginalReflectedFs = 300;

    public static ItalabCalibration Default { get; } = new();
    public static ItalabCalibration Original { get; } = new(OriginalForwardFs, OriginalReflectedFs);

    public double ForwardW(double raw) => ToWatt(raw, ForwardFullScaleW);
    public double ReflectedW(double raw) => ToWatt(raw, ReflectedFullScaleW);

    public static double ToWatt(double raw, double fs)
    {
        double x = Math.Clamp(raw, 0, 255) / 255.0;
        return fs * x * x;
    }
}

/// <summary>Impostazioni dell'amplificatore (da salvare nella configurazione di YA-CONTEST).</summary>
public sealed record ItalabSettings
{
    /// <summary>Porta seriale dell'amplificatore (COM5, /dev/ttyUSB0…).</summary>
    public string Port { get; init; } = "";
    /// <summary>Velocità: 115200 nel firmware Silent Remote Control ITB.</summary>
    public int Baud { get; init; } = ItalabAmplifier.DefaultBaud;
    /// <summary>Alza DTR e RTS all'apertura come jssc/il programma originale (serve all'interfaccia dell'amplificatore).</summary>
    public bool RaiseDtrRts { get; init; } = true;
    /// <summary>Ricollegamento automatico dopo un errore della porta.</summary>
    public bool AutoReconnect { get; init; } = true;
    /// <summary>Tentativi di riapertura dopo un errore (0 = senza limite; nel programma originale 12, cioè circa un minuto).</summary>
    public int MaxReconnectAttempts { get; init; }
    /// <summary>Il cambio banda segue la frequenza della radio (FollowFrequency).</summary>
    public bool FollowBand { get; init; } = true;
    /// <summary>Tabella banda radioamatoriale (ordine di <see cref="ItalabBands.HamBands"/>) → posizione 0..6, -1 = non commutare.</summary>
    public int[] BandMap { get; init; } = ItalabBands.DefaultMap();
    public ItalabCalibration Calibration { get; init; } = ItalabCalibration.Default;
    /// <summary>ROS da segnalare come alto (come il registro dell'originale).</summary>
    public double SwrWarning { get; init; } = 2.0;
}

/// <summary>Tempi del protocollo. I valori predefiniti sono quelli del programma originale; le prove li accorciano.</summary>
public sealed record ItalabTiming
{
    /// <summary>Attesa dopo l'apertura della porta (l'Arduino si resetta e riparte) prima delle richieste di stato.</summary>
    public int StartupDelayMs { get; init; } = 2000;
    /// <summary>Pausa tra le richieste "nominativo", "banda", "auto".</summary>
    public int QueryGapMs { get; init; } = 1500;
    /// <summary>Durata dell'impulso "reset" → "reset_off".</summary>
    public int ResetPulseMs { get; init; } = 1000;
    /// <summary>Periodo del controllo del cambio banda in attesa.</summary>
    public int BandTickMs { get; init; } = 200;
    /// <summary>La banda della radio deve restare la stessa per questo tempo prima di commutare (VFO che scorre).</summary>
    public int BandSettleMs { get; init; } = 400;
    /// <summary>Intervallo minimo tra due comandi B&lt;n&gt; e tra un tentativo e il successivo.</summary>
    public int BandRetryMs { get; init; } = 1500;
    /// <summary>Intervallo minimo tra due commutazioni AUTO/MANUALE automatiche.</summary>
    public int AutoToggleGuardMs { get; init; } = 3000;
    /// <summary>Attesa dopo una commutazione AUTO→MANUALE prima del comando banda.</summary>
    public int AfterAutoToggleMs { get; init; } = 1000;
    /// <summary>Tentativi del comando banda senza conferma prima di rinunciare.</summary>
    public int BandMaxTries { get; init; } = 3;
    /// <summary>Prima riapertura dopo un errore della porta.</summary>
    public int FirstReconnectMs { get; init; } = 1500;
    /// <summary>Riaperture successive.</summary>
    public int ReconnectMs { get; init; } = 5000;
    /// <summary>Le letture di potenza più vecchie di così valgono zero (ROS non calcolato).</summary>
    public int PowerStaleMs { get; init; } = 2000;

    public static ItalabTiming Default { get; } = new();
}

/// <summary>Istantanea dello stato dell'amplificatore (immutabile: si può passare al thread grafico).</summary>
public sealed record ItalabStatus
{
    public bool Connected { get; init; }
    public string PortName { get; init; } = "";
    /// <summary>Come è stata aperta la porta ("Win32, jssc", ".NET", ".NET (senza DTR/RTS)"…).</summary>
    public string LinkMode { get; init; } = "";
    /// <summary>OPERATE (T11) o STANDBY (T10); null finché l'amplificatore non lo dice.</summary>
    public bool? Operate { get; init; }
    /// <summary>Lo stato qui sopra l'ha detto l'amplificatore (T1x), non è solo il comando appena mandato.</summary>
    public bool OperateConfirmed { get; init; }
    /// <summary>AUTO (A1: l'amplificatore sceglie la banda da sé) o MANUALE (A0); null se non noto.</summary>
    public bool? Auto { get; init; }
    /// <summary>Posizione del filtro 0..6 riportata dall'amplificatore (B&lt;n&gt;), -1 se non nota.</summary>
    public int Band { get; init; } = -1;
    public string BandName => ItalabBands.PositionName(Band);
    /// <summary>Testo inviato dall'amplificatore con N&lt;testo&gt; (nominativo configurato nel firmware).</summary>
    public string Callsign { get; init; } = "";

    public bool OnAir { get; init; }
    public bool ResetIndicator { get; init; }
    public bool SwrAlarm { get; init; }
    public bool PwrAlarm { get; init; }
    public bool CurrAlarm { get; init; }
    public bool TempAlarm { get; init; }
    /// <summary>Almeno un allarme (RESET, SWR, PWR, CURR, TEMP) acceso.</summary>
    public bool HasFault => ResetIndicator || SwrAlarm || PwrAlarm || CurrAlarm || TempAlarm;

    /// <summary>Lettura grezza 0..255 della potenza diretta (S1) e riflessa (S2).</summary>
    public double RawForward { get; init; }
    public double RawReflected { get; init; }
    public double ForwardW { get; init; }
    public double ReflectedW { get; init; }
    /// <summary>ROS calcolato da diretta e riflessa; NaN sotto i 5 W, +∞ se il coefficiente di riflessione ≥ 0,99.</summary>
    public double Swr { get; init; } = double.NaN;
    /// <summary>ROS sopra la soglia di avviso (2,0 come nel registro dell'originale), indipendente dall'allarme P4.</summary>
    public bool SwrHigh { get; init; }

    /// <summary>Temperatura in °C (U&lt;n&gt;), NaN se non nota o non numerica.</summary>
    public double TemperatureC { get; init; } = double.NaN;
    /// <summary>Testo della temperatura così come arrivato, se non numerico.</summary>
    public string TemperatureText { get; init; } = "";

    /// <summary>Cambio banda in attesa (posizione 0..6) chiesto da FollowFrequency/SetBand, -1 se nessuno.</summary>
    public int PendingBand { get; init; } = -1;
    /// <summary>La radio sta trasmettendo (comunicato con SetTransmitting): il cambio banda aspetta.</summary>
    public bool RadioTx { get; init; }
    /// <summary>Frequenza seguita (kHz), 0 se nessuna.</summary>
    public double FollowKHz { get; init; }
    public DateTime LastMessageUtc { get; init; }

    /// <summary>Testo compatto per la barra di stato: "OPER 20 m 850 W SWR 1,35 41,5 °C".</summary>
    public string Compact()
    {
        if (!Connected) return "AMP scollegato";
        var ci = CultureInfo.InvariantCulture;
        var parts = new List<string> { Operate == true ? "OPER" : Operate == false ? "STBY" : "----", Band >= 0 ? BandName + " m" : "banda ?" };
        if (Auto == true) parts.Add("AUTO");
        if (OnAir) parts.Add("ON AIR");
        parts.Add($"{Math.Round(ForwardW).ToString("0", ci)} W");
        parts.Add("SWR " + SwrText(Swr));
        if (!double.IsNaN(TemperatureC)) parts.Add(TemperatureC.ToString("0.0", ci).Replace('.', ',') + " °C");
        if (ResetIndicator) parts.Add("RESET");
        if (SwrAlarm) parts.Add("ALL. SWR");
        if (PwrAlarm) parts.Add("ALL. PWR");
        if (CurrAlarm) parts.Add("ALL. CURR");
        if (TempAlarm) parts.Add("ALL. TEMP");
        return string.Join("  ", parts);
    }

    public static string SwrText(double swr) =>
        double.IsNaN(swr) ? "--" : double.IsPositiveInfinity(swr) ? "---" : swr.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    /// <summary>ROS da diretta e riflessa in watt, come nel programma originale.</summary>
    public static double ComputeSwr(double fwdW, double refW, double minW = ItalabProtocol.SwrMinW)
    {
        if (fwdW < minW) return double.NaN;
        double g = Math.Sqrt(Math.Max(0, refW) / fwdW);
        return g >= 0.99 ? double.PositiveInfinity : (1 + g) / (1 - g);
    }
}

/// <summary>Un messaggio dell'amplificatore decodificato.</summary>
public abstract record ItalabMessage
{
    public sealed record Indicator(ItalabIndicator Which, bool On) : ItalabMessage;
    /// <summary>S1 (Forward=true) o S2: valore 0..255.</summary>
    public sealed record Power(bool Forward, double Raw) : ItalabMessage;
    public sealed record AutoMode(bool Auto) : ItalabMessage;
    /// <summary>B&lt;n&gt;: posizione 0..6, -1 se il carattere non è valido.</summary>
    public sealed record Band(int Position) : ItalabMessage;
    public sealed record Callsign(string Text) : ItalabMessage;
    public sealed record Operate(bool On) : ItalabMessage;
    /// <summary>U&lt;n&gt;: gradi (NaN se non numerico) e testo originale.</summary>
    public sealed record Temperature(double Celsius, string Text) : ItalabMessage;
}

/// <summary>Comandi e decodifica del protocollo testuale (vedi la documentazione di <see cref="ItalabAmplifier"/>).</summary>
public static class ItalabProtocol
{
    /// <summary>Sotto questa potenza diretta il ROS non si calcola.</summary>
    public const double SwrMinW = 5;

    // Comandi (terminati da '\n' all'invio)
    public const string OperateOn = "OP_ON", OperateOff = "OP_OFF", Reset = "reset", ResetOff = "reset_off", ToggleAuto = "A0";
    public static string Band(int position) =>
        position is >= 0 and < ItalabBands.PositionCount ? "B" + position.ToString(CultureInfo.InvariantCulture)
        : throw new ArgumentOutOfRangeException(nameof(position), "posizione 0..6");
    // Richieste di stato all'apertura: inviate SENZA '\n', esattamente come lo sketch originale
    public const string QueryCallsign = "nominativo", QueryBand = "banda", QueryAuto = "auto";

    /// <summary>Decodifica una riga (senza '\n'); null se non riconosciuta.</summary>
    public static ItalabMessage? Parse(string line)
    {
        var s = line.Trim();
        if (s.Length < 2) return null;
        switch (s[0])
        {
            case 'P':
                if (s.Length < 3 || s[1] < '2' || s[1] > '7') return null;
                return new ItalabMessage.Indicator((ItalabIndicator)(s[1] - '0'), s[2] == '1');
            case 'S':
                if (s[1] != '1' && s[1] != '2') return null;
                if (!double.TryParse(s[2..].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return null;
                return new ItalabMessage.Power(s[1] == '1', Math.Clamp(v, 0, 255));
            case 'A':
                return new ItalabMessage.AutoMode(s[1] == '1');
            case 'B':
                return new ItalabMessage.Band(s[1] >= '0' && s[1] <= '6' ? s[1] - '0' : -1);
            case 'N':
                return new ItalabMessage.Callsign(s[1..]);
            case 'T':
                if (s.Length < 3 || s[1] != '1' || (s[2] != '0' && s[2] != '1')) return null;
                return new ItalabMessage.Operate(s[2] == '1');
            case 'U':
                var ts = s[1..].Trim();
                return double.TryParse(ts.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var t)
                    ? new ItalabMessage.Temperature(t, ts) : new ItalabMessage.Temperature(double.NaN, ts);
        }
        return null;
    }
}
