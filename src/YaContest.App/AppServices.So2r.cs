// YA-CONTEST — GPL-3.0-or-later
// SO2R: dispositivo OTRSP (YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI…). Oggi YA-CONTEST comanda una
// radio sola: il dispositivo segue la radio col fuoco (1), TXn parte prima di ogni PTT e mai durante la
// trasmissione, le cuffie seguono il fuoco (mono, stereo o stereo invertito). Il pannello di prova (Impostazioni ›
// Radio, keyer e audio › SO2R) manda a mano TX1/TX2/RX…; le due righe d'inserimento e la seconda radio non ci sono
// ancora.
using YaContest.Radio.So2r;

namespace YaContest.App;

public sealed partial class AppServices
{
    OtrspDevice? _otrsp;
    double _so2rBandKhz, _so2rLate;

    /// <summary>Il dispositivo SO2R acceso (null se non configurato o non aperto).</summary>
    public OtrspDevice? So2rDevice => _otrsp;

    /// <summary>Radio col fuoco: riceve in cuffia. Con una radio sola è sempre la 1.</summary>
    public int So2rFocusRadio { get; private set; } = 1;

    public static OtrspHeadphones So2rHeadphones(string key) => key switch
    {
        "stereo" => OtrspHeadphones.Stereo,
        "reverse" => OtrspHeadphones.ReverseStereo,
        _ => OtrspHeadphones.Mono,
    };

    void StartSo2r()
    {
        if (_s.So2rDevice != "otrsp" || string.IsNullOrWhiteSpace(_s.So2rPort)) return;
        var d = new OtrspDevice(new OtrspSettings { PortName = _s.So2rPort.Trim(), Baud = _s.So2rBaud > 0 ? _s.So2rBaud : 9600 });
        d.Abort += () => Ui(() => { AbortTx(); _w.Toast("SO2R: il dispositivo ha chiesto di interrompere la trasmissione"); });
        d.Log += Diagnostics.Tap(LogTopic.Radio, "SO2R");
        d.Faulted += m => Ui(() => _w.Toast("SO2R: " + m));
        int gen = _startGen;
        _ = Task.Run(async () =>
        {
            try
            {
                d.Open();
                if (gen != _startGen) { d.Dispose(); return; }
                _otrsp = d;
                bool known = await d.IdentifyAsync().ConfigureAwait(false);
                d.SetTx(So2rTxRadio);
                d.SetRx(So2rFocusRadio, So2rHeadphones(_s.So2rHeadphones));
                So2rBand2Again();
                _ant?.Resend();
                Ui(() => _w.Toast(known ? $"SO2R: {d.Name}{(d.Firmware.Length > 0 ? " (firmware " + d.Firmware + ")" : "")} pronto"
                                        : "SO2R: il dispositivo non risponde a ?NAME/?FW (alcuni non rispondono): comandi mandati comunque"));
            }
            catch (Exception ex)
            {
                Diagnostics.Write("SO2R", ex);
                if (ReferenceEquals(_otrsp, d)) _otrsp = null;
                d.Dispose();
                Ui(() => _w.Toast("SO2R: " + ErrorText.Of(ex)));
            }
        });
    }

    void StopSo2r()
    {
        var d = _otrsp; _otrsp = null; _so2rBandKhz = 0;
        if (d != null) Safe(d.Dispose);
    }

    /// <summary>Prima del PTT: fuoco di trasmissione sulla radio che trasmette (mai durante la trasmissione).</summary>
    async Task So2rBeforeTransmitAsync()
    {
        var d = _otrsp; if (d == null || d.Transmitting) return;
        try { if (d.EnsureTx(So2rTxRadio)) await Task.Delay(20).ConfigureAwait(false); }   // tempo dei relè del dispositivo
        catch (Exception ex) { Diagnostics.Write("SO2R", ex); Ui(() => _w.Toast("SO2R: " + ErrorText.Of(ex))); }
    }

    void So2rSetTransmitting(bool tx)
    {
        if (_otrsp is not { } d) return;
        d.Transmitting = tx;
        if (!tx && _so2rLate > 0) So2rFrequency(_so2rLate);
        if (!tx) So2rBand2Again();
    }

    /// <summary>Cambia la radio col fuoco: le cuffie la seguono subito.</summary>
    public void So2rSetFocus(int radio)
    {
        if (radio is not (1 or 2)) return;
        So2rFocusRadio = radio;
        try { _otrsp?.SetRx(radio, So2rHeadphones(_s.So2rHeadphones)); } catch (Exception ex) { _w.Toast("SO2R: " + ErrorText.Of(ex)); }
    }

    /// <summary>Frequenza della radio 1: con l'opzione, banda al dispositivo (BAND1 e AUX1 in BCD Yaesu), non in trasmissione.</summary>
    /// <param name="silent">La radio non la ridirà (transverter con la stessa IF). Una banda cambiata in trasmissione va comunque al dispositivo alla fine.</param>
    void So2rFrequency(double khz, bool silent = false)
    {
        AntennaBand(1, khz);
        var d = _otrsp;
        _so2rLate = d is { Transmitting: true } ? khz : 0;
        if (d == null || !_s.So2rSendBand || d.Transmitting || khz <= 0) return;
        if (_so2rBandKhz > 0 && Otrsp.BandStartMHz(_so2rBandKhz) == Otrsp.BandStartMHz(khz)) return;
        _so2rBandKhz = khz;
        try { d.SetBand(1, khz); if (!AntennaOnAux) d.SetAux(1, Otrsp.YaesuBcd(khz)); } catch (Exception ex) { Diagnostics.Write("SO2R", ex); }
    }
}
