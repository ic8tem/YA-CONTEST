// YA-CONTEST — GPL-3.0-or-later
// Antenne banda per banda (AntennaSwitch). Il numero d'uscita esce solo da strade che c'erano già: il campo Antenna di RadioInfo, come N1MM, e, se lo
// si sceglie, AUX1/AUX2 del commutatore SO2R al posto del codice di banda. Con la tabella spenta o vuota tutto resta com'era.
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Rig;

namespace YaContest.App;

public sealed partial class AppServices
{
    AntennaSwitch? _ant;
    const int RelayMs = 30;        // relè del commutatore SO2R
    const int NetRelayMs = 400;    // RadioInfo parte entro 300 ms, poi i relè di chi lo legge

    /// <summary>Antenna della radio col fuoco; null = tabella spenta.</summary>
    public AntennaView? Antenna => _ant?.View(FocusRadioNr);

    /// <summary>AUX1/AUX2 portano il numero dell'antenna, non il codice di banda.</summary>
    bool AntennaOnAux => _s.AntennaAux && _ant?.On == true;

    /// <summary>Prima della radio, che dice subito la sua banda.</summary>
    void StartAntennas()
    {
        _ant = new AntennaSwitch(() => AntennaOnAir, SendAntenna, m => Ui(() => _w.Toast(m)));
        _ant.Setup(_s.AntennasOn, _s.Antennas, _s.AntennaLast ??= new());
    }

    /// <summary>La tabella è cambiata dalle impostazioni. Se AUX torna al codice di banda, glielo si ridice.</summary>
    public void AntennasChanged()
    {
        _ant?.Setup(_s.AntennasOn, _s.Antennas, _s.AntennaLast ??= new());
        _so2rBandKhz = 0;
        var first = So2rFocusRadio == 2 ? _radio2?.Rig : _rig;
        So2rFrequency(first is { FreqKHz: > 0 } r ? RigToRf(r.FreqKHz) : _w.FreqKHz, true);
        _band2KHz = 0; So2rBand2Again();
        _w.ShowAntenna();
    }

    /// <summary>
    /// Qualcosa è in aria, o non si sa ancora se ha smesso: gli apparecchi che guarda il guardiano, PTT a mano e pedale letti da tutt'e due le radio. I messaggi
    /// del programma li conta AntennaSwitch (Hold, Lock, Release): il TUNE è «acceso» già mentre chiede il permesso, e qui si fermerebbe da solo.
    /// </summary>
    bool AntennaOnAir => AirNow || PttStuck || InTx(_rig) || InTx(_radio2?.Rig);
    /// <summary>Nessuno trasmette: la tabella si può cambiare.</summary>
    public bool AntennaFree => !AntennaOnAir && !OnAir;
    static bool InTx(IRig? r) => r is { Status: DeviceStatus.Connected } && (r.RadioTx || r.Ptt);

    void AntennaBand(int radio, double khz) { if (Band.FromKHz(khz) is { } b) _ant?.Follow(radio, b.Name); }

    /// <summary>Senza CAT, o col CAT perso, la banda è quella scelta a mano nella finestra.</summary>
    void AntennaByHand()
    {
        if (_rig == null || _rig.Status != DeviceStatus.Connected && _cat?.Lost(DateTime.UtcNow) == true) _ant?.Follow(FocusRadioNr, _w.RadioBand);
    }

    void SendAntenna(int radio, AntennaRow? a)
    {
        if (Diagnostics.On(LogTopic.Radio)) Diagnostics.Trace(LogTopic.Radio, "Antenna", $"radio {radio}: {a?.Name ?? "nessuna"}{(a?.Output is { } n ? $", uscita {n}" : "")}");
        if (AntennaOnAux && _otrsp is { } d)
            try { d.SetAux(radio, a?.Output ?? 0); }
            catch (Exception ex) { Diagnostics.Write("Antenna", ex); Ui(() => _w.Toast("Antenna non cambiata, commutatore SO2R: " + ErrorText.Of(ex))); }
        Ui(_w.ShowAntenna);
    }

    /// <summary>La prossima antenna della banda per la radio col fuoco. Vuoto = fatto, altrimenti perché no.</summary>
    public string NextAntenna() => Chosen(_ant?.Next(FocusRadioNr));
    public string ChooseAntenna(string name) => Chosen(_ant?.Choose(FocusRadioNr, name));
    string Chosen(string? no) { if (no == null) _s.Save(); return no ?? ""; }

    /// <summary>Prima del PTT: l'antenna della banda, e da qui non si muove. Con la radio ancora in aria si aspetta fino a un secondo.</summary>
    /// <returns>Perché non si può trasmettere, o null.</returns>
    async Task<string?> AntennaBeforeTxAsync()
    {
        if (_ant is not { On: true } a) return null;
        AntennaBand(So2rTxRadio, _w.FreqKHz);
        for (int i = 0; !a.Hold(So2rTxRadio); i++)
        {
            if (i == 20) return "la radio è ancora in trasmissione con l'antenna di un'altra banda";
            await Task.Delay(50).ConfigureAwait(false);
        }
        return null;
    }

    /// <summary>Tempo ai relè, se l'antenna è appena cambiata.</summary>
    async Task AntennaReadyAsync()
    {
        if (_ant is not { Numbered: true } a) return;
        int need = _n1mm != null ? NetRelayMs : AntennaOnAux && _otrsp != null ? RelayMs : 0;
        long left = need - (Environment.TickCount64 - a.SwitchedAt);
        if (left > 0) await Task.Delay((int)left).ConfigureAwait(false);
    }
}
