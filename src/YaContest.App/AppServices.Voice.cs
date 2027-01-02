// YA-CONTEST — GPL-3.0-or-later
// Messaggi vocali composti (nominativo, progressivo, locatore) e registrazione della propria voce: quali cartelle e quali file,
// che cosa c'è da dire, quando la registrazione si può aprire, e il riascolto che non va mai verso la radio.
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    // ------------------------------------------------------------------ di chi è la voce: questi tre punti scelgono cartelle e file da suonare
    /// <summary>Cartella con la voce di chi opera, per esteso; "" = la voce di tutti.</summary>
    string VoiceFolderNow => _s.VoiceFolderNow;
    /// <summary>Cartella delle lettere e delle cifre con cui dire questo testo.</summary>
    string LettersDir(string text) => _s.StationVoiceNow is { } st ? st.LettersDir(text, VoiceDir) : OperatorVoice.LettersDir(text, VoiceFolderNow, VoiceDir, File.Exists);
    /// <summary>File WAV del tasto vocale, per esteso; "" se non ne ha.</summary>
    string VoicePath(int k) => _s.VoicePath(k);

    // ------------------------------------------------------------------ dove va una registrazione (i messaggi: VoiceTarget)
    /// <summary>La scelta della procedura, col contest e la voce di adesso: restano quelli fino alla fine, anche se intanto cambia chi opera.</summary>
    public VoiceTarget VoiceTargetFor(bool contest)
    {
        var st = _s.StationVoiceNow;
        return new(contest ? MessageSource.Contest : MessageSource.General, _s.InUse.Contest, _s.InUse.ContestName, st?.Write ?? VoiceFolderNow) { Station = st is { Own: true } ? st.Call : "" };
    }

    ContestMessages? SeriesOf(VoiceTarget to) => _s.Messages.Contests.GetValueOrDefault(to.Contest);
    static string LetterPath(VoiceItem i, VoiceTarget to) => Path.Combine(to.Folder.Length > 0 ? to.Folder : VoiceDir, VoiceLetters.FileName(i.Id[0]));

    public string VoiceLabel(string key, VoiceTarget to) => to.Label(key, _s.Voice, SeriesOf(to));

    /// <summary>La registrazione che c'è già, per esteso; "" se non c'è.</summary>
    public string VoiceRecorded(VoiceItem i, VoiceTarget to) =>
        !i.Letter ? to.Recorded(i.Id, _s.Voice, SeriesOf(to), Settings.WavFile, File.Exists) : LetterPath(i, to) is var f && File.Exists(f) ? f : "";

    /// <summary>Salva una registrazione e, se serve, la mette sul suo tasto.</summary>
    /// <returns>Vero se il messaggio del tasto è cambiato.</returns>
    public bool KeepVoice(VoiceItem i, VoiceTake t, VoiceTarget to)
    {
        if (i.Letter) { VoiceStore.Save(LetterPath(i, to), t, DateTime.Now); return false; }
        var p = to.Place(i.Id, _s.Voice, SeriesOf(to), Settings.WavFile);
        VoiceStore.Save(p.Path, t, DateTime.Now);
        _s.VoiceRecorded(p.Path);
        if (p.Common.Length > 0 && !File.Exists(p.Common))
        {   // chi non ha una voce sua continua a sentire il file di prima
            Directory.CreateDirectory(Path.GetDirectoryName(p.Common)!);
            var from = File.Exists(p.CommonFrom) ? p.CommonFrom : p.Path;
            File.Copy(from, p.Common); _s.VoiceCopied(from, p.Common);
        }
        if (p.Message is not { } m) return false;
        // copie intere, messe in uso alla fine: la voce legge i messaggi da un altro thread
        if (to.To == MessageSource.Contest) { var all = _s.Messages.Clone(); all.SetVoice(to.Contest, to.ContestName, i.Id, m); _s.Messages = all; }
        else _s.Voice = new(_s.Voice) { [i.Id] = m };
        return true;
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
            else if (_s.VoiceFor(k) is { } v)
            {
                var f = _s.VoiceFileOf(k);
                if (f.Of.Length > 0) p.Deny($"è la voce di {f.Of} e qui la stazione è {_s.VoiceCall}. Registralo in Impostazioni › Registra la voce… oppure, se non dice il nominativo, segnalo in Impostazioni › Stazione › Messaggi vocali…");
                else p.Message(f.Path, v.Text, v.Composed, say, _s.VoiceNumber);
            }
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
