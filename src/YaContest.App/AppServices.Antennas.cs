// YA-CONTEST — GPL-3.0-or-later
// Antenne banda per banda (AntennaSwitch). Il numero d'uscita esce solo da strade che c'erano già: il campo Antenna di RadioInfo, come N1MM, e, se lo
// si sceglie, AUX1/AUX2 del commutatore SO2R al posto del codice di banda. Con la tabella spenta o vuota tutto resta com'era.
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Rig;
using YaContest.Radio.So2r;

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
        _bandOut = new BandOutput(() => _otrsp != null && _s.So2rSendBand, () => OutputsOnAir, SendBand);
        _ant = new AntennaSwitch(() => OutputsOnAir, SendAntenna, m => Ui(() => _w.Toast(m)));
        _ant.Setup(_s.AntennasOn, _s.Antennas, _s.AntennaLast ??= new());
    }

    /// <summary>La tabella è cambiata dalle impostazioni. Se AUX torna al codice di banda, glielo si ridice.</summary>
    public void AntennasChanged()
    {
        _ant?.Setup(_s.AntennasOn, _s.Antennas, _s.AntennaLast ??= new());
        _bandOut?.Again();
        _w.ShowAntenna();
    }

    /// <summary>
    /// Qualcosa è in aria, o non si sa ancora se ha smesso: gli apparecchi che guarda il guardiano, PTT a mano e pedale letti da tutt'e due le radio. I messaggi
    /// del programma li contano AntennaSwitch e BandOutput (Hold, Lock, Release): il TUNE è «acceso» già mentre chiede il permesso, e qui si fermerebbe da solo.
    /// </summary>
    bool OutputsOnAir => AirNow || PttStuck || InTx(_rig) || InTx(_radio2?.Rig);
    /// <summary>Nessuno trasmette: la tabella si può cambiare.</summary>
    public bool AntennaFree => !OutputsOnAir && !OnAir;
    /// <summary>In aria, o manca ancora la lettura che lo dice (TxKnown null). La prima frequenza arriva quando la radio è ancora «in collegamento».</summary>
    static bool InTx(IRig? r) => r?.Status switch
    {
        DeviceStatus.Connected => r.RadioTx || r.Ptt || r.TxKnown == null,
        DeviceStatus.Connecting => r.TxKnown == null || r.TxKnown == true && r.RadioTx,
        _ => false,
    };

    /// <summary>La prima radio, che abbia il fuoco o no.</summary>
    IRig? FirstRig => So2rFocusRadio == 2 ? _radio2?.Rig : _rig;

    /// <summary>Uscite comandate senza sapere se questa radio è in aria: col pedale premuto cambierebbero lo stesso. Senza CAT il programma muove solo le antenne con un numero.</summary>
    bool TxBlind(IRig? r)
    {
        bool ant = _ant?.Numbered == true && (_n1mm != null || AntennaOnAux && _otrsp != null);
        return r == null ? ant && _s.RigType == "none" : (ant || _otrsp != null && _s.So2rSendBand) && r.Status == DeviceStatus.Connected && r.TxKnown == false;
    }

    readonly bool[] _blindTold = new bool[2];
    /// <summary>Lo si dice una volta per collegamento; accanto al nome della radio resta scritto.</summary>
    void TellTxBlind()
    {
        for (int n = 1; n <= (TwoRadios ? 2 : 1); n++)
        {
            var r = n == 1 ? FirstRig : So2rFocusRadio == 2 ? _rig : _radio2?.Rig;
            bool blind = TxBlind(r);
            if (blind == _blindTold[n - 1]) continue;
            _blindTold[n - 1] = blind;
            if (!blind) continue;
            var who = TwoRadios ? $"la radio {n}" : "la radio";
            Ui(() => { _w.Toast($"Il programma non sa se {who} sta trasmettendo: col PTT premuto a mano non cambiare banda né antenna, l'uscita del commutatore cambierebbe in aria" + (r != null && !_s.ReadRadioTx ? ". Accendi «Trasmissione letta dalla radio» in Impostazioni › Radio" : "")); _w.RefreshAll(); });
        }
    }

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

    /// <summary>Prima del PTT: antenna e uscita della banda, e da qui non si muovono. Con la radio ancora in aria, o finché non lo si accerta, si aspetta fino a due secondi.</summary>
    /// <returns>Perché non si può trasmettere, o null.</returns>
    async Task<string?> OutputsBeforeTxAsync()
    {
        AntennaBand(So2rTxRadio, _w.FreqKHz);
        if (_rig != null) _bandOut?.Follow(So2rTxRadio, _w.FreqKHz);   // senza CAT la banda al commutatore non va, come sempre
        for (int i = 0; i < 40; i++)
        {
            bool ant = _ant?.Hold(So2rTxRadio) != false, band = _bandOut?.Hold(So2rTxRadio) != false;
            if (ant && band) return null;
            await Task.Delay(50).ConfigureAwait(false);
        }
        _ant?.Release(); _bandOut?.Release();
        return "la radio è ancora in trasmissione con l'antenna di un'altra banda";
    }

    /// <summary>Tempo ai relè, se antenna o banda sono appena cambiate.</summary>
    async Task OutputsReadyAsync()
    {
        long now = Environment.TickCount64, left = _bandOut is { } b ? RelayMs - (now - b.SwitchedAt) : 0;
        if (_ant is { Numbered: true } a) left = Math.Max(left, (_n1mm != null ? NetRelayMs : AntennaOnAux && _otrsp != null ? RelayMs : 0) - (now - a.SwitchedAt));
        if (left > 0) await Task.Delay((int)left).ConfigureAwait(false);
    }
}
