// YA-CONTEST — GPL-3.0-or-later
// Messaggi vocali composti (nominativo, progressivo, locatore) e registrazione della propria voce: quali cartelle e quali file,
// che cosa c'è da dire, quando la registrazione si può aprire, e il riascolto che non va mai verso la radio.
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    // ------------------------------------------------------------------ di chi è la voce: questi tre punti scelgono cartelle e file per tutto il resto
    /// <summary>Cartella con la voce di chi opera, per esteso; "" = la voce di tutti.</summary>
    string VoiceFolderNow => _s.VoiceFolderNow;
    /// <summary>Cartella delle lettere e delle cifre con cui dire questo testo.</summary>
    string LettersDir(string text) => OperatorVoice.LettersDir(text, VoiceFolderNow, VoiceDir, File.Exists);
    /// <summary>File WAV del tasto vocale, per esteso; "" se non ne ha.</summary>
    string VoicePath(int k) => _s.VoicePath(k);

    static int KeyOf(VoiceItem i) => int.Parse(i.Id.AsSpan(1));

    /// <summary>
    /// Dove va una registrazione. Lettere e cifre: nella cartella dell'operatore, se ne ha una, o in quella di tutti. Messaggio di un
    /// tasto: un file nuovo nella cartella WAV, o nella cartella dell'operatore col nome di quello generale, che così lo sostituisce.
    /// </summary>
    public string VoiceRecordPath(VoiceItem i)
    {
        var own = VoiceFolderNow;
        if (i.Letter) return Path.Combine(own.Length > 0 ? own : VoiceDir, VoiceLetters.FileName(i.Id[0]));
        var general = Path.GetFileName((_s.VoiceFor(KeyOf(i))?.WavPath ?? "").Trim());
        return own.Length == 0 ? Settings.WavFile($"voce_{i.Id}.wav") : Path.Combine(own, general.Length > 0 ? general : i.Id + ".wav");
    }

    /// <summary>La registrazione che c'è già, per esteso; "" se non c'è.</summary>
    public string VoiceRecorded(VoiceItem i)
    {
        // senza la cartella dell'operatore si registra il messaggio generale, anche se il contest ne ha uno suo
        var f = i.Letter || VoiceFolderNow.Length > 0 ? VoiceRecordPath(i) : Settings.WavFile((_s.Voice.GetValueOrDefault(i.Id)?.WavPath ?? "").Trim());
        return f.Length > 0 && File.Exists(f) ? f : "";
    }

    /// <summary>Salva una registrazione e, per un messaggio della voce di tutti, la mette sul suo tasto.</summary>
    public void KeepVoice(VoiceItem i, VoiceTake t)
    {
        var path = VoiceRecordPath(i);
        VoiceStore.Save(path, t, DateTime.Now);
        if (i.Letter || VoiceFolderNow.Length > 0) return;
        if (!_s.Voice.TryGetValue(i.Id, out var v)) _s.Voice[i.Id] = v = new VoiceMessage();
        v.WavPath = Path.GetFileName(path);
        _s.Stations.Recorded(path, _s.Station.Call);
    }

    // ------------------------------------------------------------------ che cosa dice un messaggio
    /// <summary>Il messaggio del tasto dice il progressivo.</summary>
    public bool SaysNumber(int k) => _s.VoiceNumber && SpokenNumber.Has(_s.VoiceFor(k)?.Text);

    VoiceSay SayFor(string call, int nr)
    {
        var loc = (_s.Station.Locator ?? "").Trim().ToUpperInvariant();
        return new(call, SpokenNumber.Text(nr, _s.CwSerialLeadingZeros), loc.Length > 6 ? loc[..6] : loc);
    }

    VoicePlan Plan(int[] keys, VoiceSay say)
    {
        var p = new VoicePlan(LettersDir, File.Exists);
        foreach (var k in keys)
            if (k == 0) p.Spell(say.Call);
            else if (_s.VoiceFor(k) is { } v) p.Message(VoicePath(k), v.Text, v.Composed, say, _s.VoiceNumber);
        return p;
    }

    /// <summary>Perché il messaggio non parte, detto anche a schermo; "" se c'è tutto.</summary>
    string VoiceLack(int[] keys, VoicePlan plan)
    {
        var names = MacroSeries.KeyNames(keys); var why = plan.Why(names);
        if (why.Length > 0) _w.Toast(why == VoicePlan.NoFile(names) ? names + ": nessun file WAV (tasto destro sul pulsante per le impostazioni)" : $"{names} non trasmesso: {why}");
        return why;
    }

    // ------------------------------------------------------------------ registrazione guidata
    /// <summary>Perché adesso la voce non si registra; "" se si può. Vale anche a finestra aperta.</summary>
    public string VoiceGuideBlocked() => VoiceGuide.Blocked(Transmitting || RadioOnAir, _w.CqLoopOn);

    /// <summary>Riascolto finito da solo: lo si segna subito, così fermarlo dopo non può fermare un messaggio vero.</summary>
    public void TakeHeard() { if (_replaying && !RttyEngine.IsPlaying) { _replaying = false; _hearing = null; } }

    /// <summary>Riascolto di una registrazione sull'uscita per l'ascolto: mai sulla scheda verso la radio (col VOX andrebbe in aria) e mai in trasmissione.</summary>
    /// <returns>Perché non si sente; "" se è partito.</returns>
    public string PlayTake(float[] x, int rate)
    {
        try
        {
            if (VoiceGuideBlocked() is { Length: > 0 } no) return no;
            if (RttyEngine.IsPlaying) { if (!_replaying) return "L'uscita audio è occupata: riprova fra poco"; RttyEngine.StopPlaying(); }
            var (dev, why) = ListenOutput.Pick(RttyEngine.PlaybackDevices(), _s.DenoiseOutDevice, _s.AudioOutDevice);
            if (dev < 0) return why;
            _hearing = null; _replaying = true;   // come il riascolto dei QSO: se parte una trasmissione si ferma da solo
            RttyEngine.Play(x, rate, dev);
            return "";
        }
        catch (Exception ex) { _replaying = false; return "Riascolto non riuscito: " + ErrorText.Of(ex); }
    }
}
