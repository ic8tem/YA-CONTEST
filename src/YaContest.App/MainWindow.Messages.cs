// YA-CONTEST — GPL-3.0-or-later
// Messaggi del contest e dell'operatore: seguono il log aperto e OPON, mai a metà di un messaggio.
using Avalonia.Threading;
using YaContest.Core.Contest;

namespace YaContest.App;

public partial class MainWindow
{
    bool _followWait;
    int _wpmSet;

    /// <summary>Mette in uso i messaggi, la voce e la velocità del log aperto e di chi opera; durante un messaggio aspetta che finisca e riprova.</summary>
    void FollowMessages()
    {
        bool sending = Services?.SendingMessage == true;
        bool wait = _s.InUse.Follow(_session?.Def.Id ?? "", _session?.Def.Name ?? "", _s.MessageOperator, sending);
        // velocità: anche dopo aver cambiato il profilo nella finestra dei messaggi
        if (!sending && Services is { } v && _wpmSet != _s.WpmNow) { _wpmSet = _s.WpmNow; v.ApplyCwSpeed(); }
        if (!wait && !(sending && _wpmSet != _s.WpmNow) || _followWait) return;
        _followWait = true;
        DispatcherTimer.RunOnce(() => { _followWait = false; RefreshRadio(); }, TimeSpan.FromMilliseconds(250));
    }

    /// <summary>Da quale serie viene il messaggio che parte col tasto.</summary>
    MessageSource SourceOf(int key, bool run) => MacroGroup() != "SSB" ? _s.Pick(MacroGroup(), key, run).From : _s.VoicePick(_s.VoiceKey(key, run)).From;

    /// <summary>Che cosa cambia col profilo di chi opera adesso, in coda all'avviso; "" se non ne ha uno.</summary>
    string ProfileNote()
    {
        if (_s.Messages.Operator(_s.MessageOperator) is not { } p) return "";
        var what = new List<string>();
        if (p.Macros.Count > 0) what.Add("messaggi");
        if (!string.IsNullOrWhiteSpace(p.VoiceFolder)) what.Add("voce");
        if (p.CwWpm > 0) what.Add($"CW {p.CwWpm} WPM");
        return " · dal suo profilo: " + string.Join(", ", what) + (Services?.SendingMessage == true ? " (dal prossimo messaggio)" : "");
    }
}
