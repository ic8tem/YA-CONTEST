// YA-CONTEST — GPL-3.0-or-later
// Stato di trasmissione e RadioInfo UDP (formato N1MM) subito a ogni cambio, per i band decoder di rete
// (StationLink, HRS e simili commutano antenne e filtri leggendo <Freq> e <RadioNr>); band map ferma mentre si trasmette.
using Avalonia.Threading;
using YaContest.Core.Net;
using YaContest.Radio;

namespace YaContest.App;

public sealed partial class AppServices
{
    volatile bool _txOn;   // dal controllo prima del PTT (TxGate) fino a TxDone
    DispatcherTimer? _radioInfoTimer;

    /// <summary>
    /// Vero mentre si trasmette: messaggi CW/RTTY/voce in corso, tastiera CW aperta, keyer che manda, PTT chiuso dal
    /// programma, oppure la radio che dice di essere in TX (PTT a pedale letto dal CAT).
    /// </summary>
    public bool Transmitting
    {
        get
        {
            try
            {
                bool tx = _txOn || _cwKbd || _cw?.IsSending == true || _ptt?.IsOn == true || _rig is { Status: DeviceStatus.Connected } r && (r.Ptt || PttStuck);   // a CAT perso si lavora a mano
                if (tx) Volatile.Write(ref _ownTxAt, Environment.TickCount64);
                return tx;
            }
            catch { return false; }
        }
    }

    /// <summary>Un messaggio è in aria o in coda (non il microfono col pedale): i messaggi e la velocità di un altro operatore aspettano la fine.</summary>
    public bool SendingMessage { get { try { return _txOn || _cwKbd || _cw?.IsSending == true || _fsk?.IsSending == true; } catch { return false; } } }

    long _ownTxAt = long.MinValue / 2;   // ultima volta che trasmetteva il programma

    /// <summary>
    /// La radio dice di trasmettere e non è il programma: PTT a mano, pedale, VOX, un altro programma. Ferma giro d'ascolto, rotazione
    /// automatica e QSY; per keyer, CQ, CW e SO2R il programma non sta trasmettendo. La lettura è ogni mezzo secondo: per un attimo
    /// dopo un messaggio nostro può dire ancora «in trasmissione» e non conta.
    /// </summary>
    public bool RadioOnAir => _rig is { Status: DeviceStatus.Connected, RadioTx: true } && !Transmitting && Environment.TickCount64 - Volatile.Read(ref _ownTxAt) > 1200;

    /// <summary>Radio attiva (in SO2R quella che trasmette); oggi una sola radio.</summary>
    public int ActiveRadioNr { get; set; } = 1;
    /// <summary>Radio su cui scrive la tastiera (SO2R); oggi una sola radio.</summary>
    public int FocusRadioNr { get; set; } = 1;

    /// <summary>
    /// QSY dalla band map, dal panadapter o con Ctrl+Su/Giù chiesto durante la trasmissione: si rifiuta con un avviso breve
    /// (un clic distratto non deve spostare la radio, né l'ampli o il band decoder, mentre esce RF). Vero = bloccato.
    /// </summary>
    public bool QsyBlockedByTx()
    {
        if (!Transmitting && !RadioOnAir) return false;
        _w.Toast(Transmitting ? "In trasmissione: QSY bloccato" : "La radio è in trasmissione: QSY bloccato");
        return true;
    }

    /// <summary>Stato della radio per RadioInfo, con i campi della documentazione di N1MM (frequenze in decine di Hz nel pacchetto).</summary>
    N1mmRadioInfo BuildRadioInfo()
    {
        double f = _w.FreqKHz;
        var rig = _rig;
        double tx = rig?.TxFreqKHz is double t && t > 0 && rig.Split ? RigToRf(t) : f;
        bool connected = rig != null && rig.Status == DeviceStatus.Connected;
        return new N1mmRadioInfo
        {
            StationName = Environment.MachineName,
            RadioNr = ActiveRadioNr,
            FreqKHz = f,
            TxFreqKHz = tx,
            Mode = N1mmBroadcaster.ModeName(_w.CurrentMode, f),
            MyCall = _s.Station.Call,
            OpCall = _s.OperatorNow,
            IsRunning = _w.IsRunMode,
            FocusRadioNr = FocusRadioNr,
            ActiveRadioNr = ActiveRadioNr,
            IsSplit = rig?.Split ?? false,
            IsTransmitting = Transmitting,
            FunctionKeyCaption = _w.LastFKeyCaption,
            RadioName = rig?.Name ?? "",
            Rotors = RotorNow?.Name ?? "",
            Antenna = _ant?.Output(ActiveRadioNr) ?? 0,
            IsConnected = connected,
        };
    }

    /// <summary>Ogni 100 ms (thread dell'interfaccia): istantanea della radio e invio di RadioInfo se è cambiato qualcosa.</summary>
    void StartRadioInfoTimer()
    {
        if (_radioInfoTimer != null) return;
        _radioInfoTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _radioInfoTimer.Tick += (_, _) => RadioInfoTick();
        _radioInfoTimer.Start();
    }

    void RadioInfoTick()
    {
        var n = _n1mm;
        if (n == null) return;
        try
        {
            var r = BuildRadioInfo();
            _radioSnapshot = r;
            n.RadioInfoThresholdKHz = Math.Clamp(_s.N1mmRadioInfoThresholdHz, 10, 100000) / 1000.0;
            n.OfferRadioInfo(r);
        }
        catch { /* mai eccezioni dal timer */ }
    }
}
