// YA-CONTEST — GPL-3.0-or-later
// CW in HF: (A) i nominativi nel testo del decodificatore (la stazione al pitch), anche quando il testo arriva
// sporco («CQCQW3RJ W3R J»); (B) lo skimmer audio: tutti i CW nella banda passante del ricevitore (~3 kHz)
// decodificati insieme, con i nominativi che chiamano CQ/TEST (o ripetuti) nella band map come spot «SKM».
using YaContest.Core.Model;
using YaContest.Rtty.Cw;

namespace YaContest.App;

public sealed partial class AppServices
{
    CwCallPicker? _cwPick;
    double _cwPickKHz;
    CwSkimmer? _askim;
    double _askimKHz;
    DateTime _askimRetuned;
    int _askimDecodes;

    /// <summary>Si trasmette: né il decodificatore né lo skimmer audio devono prendere la propria eco.</summary>
    bool CwTxNow => _cw?.IsSending == true || _rig?.Ptt == true;

    /// <summary>Stato dello skimmer audio per la riga del testo ricevuto ("" se spento).</summary>
    string AudioSkimmerStatus => _askim is { } a ? $" · skimmer audio {a.Channels().Count} canali, {_askimDecodes} spot" : "";

    /// <summary>Il nominativo è nei database (MASTER.SCP/Master.dta) o nel log del contest; null se non c'è un database.</summary>
    bool? KnownForPicker(string call)
    {
        var s = _w.Session;
        if (s != null) { lock (s.Log) if (s.Log.Any(q => q.Call.Equals(call, StringComparison.OrdinalIgnoreCase))) return true; }
        if (HistoryFor(call) != null) return true;
        return KnowsCall(call);
    }

    /// <summary>Prefisso esistente (cty.dat caricato); true se non si può controllare.</summary>
    bool PrefixExists(string call)
    {
        if (_w.Cty is not { } cty) return true;
        try { return cty.Lookup(call) != null; } catch { return true; }
    }

    /// <summary>Radio spostata (QSY): parole e canali sentiti prima appartengono ad altre stazioni.</summary>
    void CheckCwQsy()
    {
        double f = _w.FreqKHz;
        // il riferimento resta dov'era l'ultima volta: anche girando la manopola a piccoli passi, oltre 150 Hz si riparte
        if (Math.Abs(f - _cwPickKHz) > 0.15)
        {
            if (_cwPick != null) { _cwPick.Reset(); _w.Digital.ClearMarkedCalls(); _w.ClearDecodedCall(); }
            _cwPickKHz = f;
        }
        if (_askim != null && Math.Abs(f - _askimKHz) > 0.02) { _askim.Retune(); _askimRetuned = DateTime.UtcNow; }
        _askimKHz = f;
    }

    // ------------------------------------------------------------------ (A) decodificatore al pitch

    /// <summary>Testo appena decodificato (thread dell'interfaccia, dopo che è comparso nel riquadro).</summary>
    void OnCwDecodedText(string text)
    {
        _cwPick ??= new CwCallPicker { Known = KnownForPicker };
        // decodifica guidata (MASTER.SCP, call history, log, band map): si può accendere e spegnere mentre si riceve
        _cwPick.Resolve = _s.CallResolverOn ? c => ResolveCalls(c, YaContest.Core.Data.ConfusionMode.CW) : null;
        foreach (var p in _cwPick.AddText(text))
        {
            if (!PrefixExists(p.Call) || p.Call.Equals(_s.Station.Call, StringComparison.OrdinalIgnoreCase)) continue;
            // evidenziato nel testo così come è arrivato (il testo non si riscrive); proposto il nominativo del resolver
            _w.Digital.MarkCall(p.Decoded.Length > 0 ? p.Decoded : p.Call);
            // da solo nel campo (S&P) se è sicuro, oppure se non è in nessun elenco ma è arrivato uguale più volte e non è
            // stato corretto (stazione nuova); una correzione incerta solo con un clic
            _w.OfferDecodedCall(p.Call, WhyWithNote(p.Why, p.Decoded), p.Uncertain, allowAuto: !p.Uncertain || p.Decoded.Length == 0 && p.Count >= 2);
            // spot «SKM» alla frequenza della stazione che il decodificatore sta seguendo
            if (_cwRx is { } rx && _w.FreqKHz > 0)
            {
                double rf = Math.Round(CwAudioToKHz(rx.DecodeHz), 2);
                NoteSkimUncertain(p.Call, p.Uncertain, p.Uncertain ? ResolveCalls(new[] { p.Decoded.Length > 0 ? p.Decoded : p.Call }, YaContest.Core.Data.ConfusionMode.CW) : null);
                var note = SpotNote(p.Decoded, p.Uncertain);
                if (VerifySkimCall(p.Call, "CW", rf, p.Count >= 2, true, ref note)) PublishSkimSpot(rf, p.Call, "SKM", $"{rx.Wpm:0} WPM decodificatore ({p.Why})" + note, false);
            }
        }
    }

    // ------------------------------------------------------------------ (B) skimmer audio

    /// <summary>Accende lo skimmer audio sul decodificatore CW appena aperto (se l'impostazione lo vuole).</summary>
    void StartAudioSkimmer(CwAudioDecoder d)
    {
        StopAudioSkimmer();
        if (!_s.AudioSkimmerOn || _if12 != null) return;   // con la IF 12 kHz ci pensa lo skimmer del panadapter
        try
        {
            var sk = CwSkimmer.ForAudio(8000, Math.Clamp(_s.AudioSkimmerMaxChannels, 1, 16), Math.Clamp(_s.AudioSkimmerMinSnrDb, 4, 30));
            // i database si leggono sul thread dell'interfaccia: lo skimmer chiede da un altro thread, quindi
            // si guarda solo il MASTER.SCP (thread-safe in lettura) e il log si controlla allo spot
            sk.Known = c => KnowsCall(c);
            sk.Resolve = c => ResolveCalls(c, YaContest.Core.Data.ConfusionMode.CW);
            sk.Spot += sp => Ui(() => AddAudioSkimSpot(sk, sp));
            _askim = sk; _askimKHz = _w.FreqKHz; _askimDecodes = 0;
            d.AudioTap = (x, n, rate) => { if (_askim == sk && !CwTxNow) sk.PushAudio(x, n, rate); };
        }
        catch (Exception ex) { Diagnostics.Write("Skimmer audio", ex); }
    }

    void StopAudioSkimmer()
    {
        var sk = _askim; _askim = null;
        if (_cwRx != null) _cwRx.AudioTap = null;
        if (sk != null) Safe(sk.Dispose);
    }

    /// <summary>Impostazioni cambiate: lo skimmer audio si riaccende o si spegne.</summary>
    public void UpdateAudioSkimmer()
    {
        if (_cwRx == null) { StopAudioSkimmer(); return; }
        if (!_s.AudioSkimmerOn) { StopAudioSkimmer(); return; }
        if (_askim == null) { StartAudioSkimmer(_cwRx); return; }
        _askim.MaxChannels = Math.Clamp(_s.AudioSkimmerMaxChannels, 1, 16);
        _askim.MinSnrDb = Math.Clamp(_s.AudioSkimmerMinSnrDb, 4, 30);
    }

    /// <summary>Un nominativo dallo skimmer audio (thread dell'interfaccia): spot alla frequenza RF della sua nota.</summary>
    void AddAudioSkimSpot(CwSkimmer sk, SkimmerSpot sp)
    {
        if (_askim != sk || _w.FreqKHz <= 0) return;
        // appena spostata la radio, uno spot ancora in coda avrebbe la frequenza sbagliata
        if ((DateTime.UtcNow - _askimRetuned).TotalSeconds < 2) return;
        if (sp.Call.Equals(_s.Station.Call, StringComparison.OrdinalIgnoreCase) || !PrefixExists(sp.Call)) return;
        if (!sp.Repeated && KnownForPicker(sp.Call) == false) return;
        double rf = Math.Round(CwAudioToKHz(sp.OffsetHz), 2); string note = SpotNote(sp.Decoded, sp.Uncertain);
        if (!sp.Beacon && !VerifySkimCall(sp.Call, "CW", rf, sp.Repeated, true, ref note)) return;
        if (!sp.Beacon) _callers.Heard(new(sp.Call, rf, sp.SnrDb, note.Contains('?'), "CW", DateTime.UtcNow), sp.Calling);
        if (!SkimmerShown(rf, sp.Calling, sp.Beacon)) return;   // in HF chi è in QSO non va nella band map (menu Filtri)
        NoteSkimUncertain(sp.Call, sp.Uncertain, sp.Uncertain ? ResolveCalls(new[] { sp.Decoded.Length > 0 ? sp.Decoded : sp.Call }, YaContest.Core.Data.ConfusionMode.CW) : null);
        if (PublishSkimSpot(rf, sp.Call, "SKM", $"{sp.Wpm:0} WPM {sp.SnrDb:0} dB" + (sp.Why.Length > 0 ? $" ({sp.Why})" : "") + note, sp.Beacon)) _askimDecodes++;
    }

    /// <summary>
    /// Spot di uno skimmer (SDR, audio o decodificatore) nella band map: solo sulle bande del contest; la stessa stazione
    /// altrove sulla banda (portante scivolata, immagine) lascia il posto all'ultima. False se non è cambiato niente.
    /// </summary>
    bool PublishSkimSpot(double rf, string call, string spotter, string comment, bool beacon)
    {
        if (!beacon) NoteAssistance("lo skimmer");
        var band = Band.FromKHz(rf);
        var session = _w.Session;
        if (band == null || session != null && session.Def.Bands.Count > 0 && !session.Def.Bands.Contains(band.Name)) return false;
        var now = DateTime.UtcNow;
        var old = _w.SpotsPanel.Spots.Where(x => x.Source is SpotItem.Skimmer or SpotItem.Beacon && x.Call == call && Band.FromKHz(x.FreqKHz)?.Name == band.Name).ToList();
        // già in band map da meno di un minuto, alla stessa frequenza e con lo stesso spotter: niente da ridisegnare
        if (old.Any(x => Math.Abs(x.FreqKHz - rf) < 0.3 && (now - x.Time).TotalSeconds < 60 && x.Spotter == spotter)) return false;
        _w.SpotsPanel.Remove(x => old.Contains(x));
        _w.SpotsPanel.Add(new SpotItem(rf, call, spotter, comment, now, "CW", beacon ? SpotItem.Beacon : SpotItem.Skimmer));
        if (!beacon) ShareSpot(call, rf, "CW", true, comment);
        return true;
    }
}
