// YA-CONTEST — GPL-3.0-or-later
// Accanto all'orologio: pausa in corso («Pausa 0:42, valida alle 04:01») e tempi sulla banda («20 m: libero alle 14:13», «cambi 9/10»);
// gli avvisi a chi riprende prima che la pausa valga e a chi cambia banda troppo presto. Si spengono in Ore di attività (Ctrl+O).
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TextBlock _pauseNote = Ui.Text("", 12, true, "YaBarText"), _bandNote = Ui.Text("", 12, true, "YaBarText");
    readonly PauseGuard _pauseGuard = new();
    (string File, string Band, Mode Mode) _timesPlace;

    /// <summary>Ogni secondo, e subito a un cambio di banda da qualunque parte arrivi (tasti, clic, manopola della radio).</summary>
    public void TimesTick()
    {
        var now = DateTime.UtcNow;
        if (Services is { } sv && (sv.Transmitting || sv.RadioOnAir)) _pauseGuard.OnAir(now);
        ShowEnd(now);
        if (_lineInfo.IsVisible != _s.FreeEntry) ShowLine();   // opzione cambiata
        if (!ReferenceEquals(_todoDrawn, _s.UnfinishedList ? _session?.Unfinished : null)) ShowTodo();   // aperto un altro log
        ShowGroup();   // banda, tornata o log cambiati
        var (pause, band) = Services?.TimesNow(now) ?? default;
        if (!_s.PauseNotes) pause = null;
        if (!_s.BandTimeNotes) band = null;
        Note(_pauseNote, pause?.Text(now) ?? "", pause?.Valid(now) == true ? "green" : "orange",
            "Minuti senza QSO: fra due QSO la pausa vale solo se arriva alla durata minima del regolamento. Ctrl+O: ore di attività");
        bool change = band?.IsChange(CurrentBand, _mode) == true;
        Note(_bandNote, band?.Text(now) ?? "", band == null ? "" : band.Locked(now) && (change || band.FreeAtUtc(now) == null) ? "mult1" : band.Locked(now) || band.Tight ? "orange" : "barfore",
            "Regola della tua categoria: da quando puoi cambiare banda, e cambi già fatti in quest'ora d'orologio. Ctrl+O: dettagli");

        // avviso solo quando ci si sposta, mai all'apertura del log; la radio va dove vuole l'operatore
        var place = (_session?.FilePath ?? "", CurrentBand, _mode);
        if (place == _timesPlace) return;
        bool opened = place.Item1 != _timesPlace.File;
        _timesPlace = place;
        if (opened || !_s.BandTimeNotes) return;
        var w = band?.Warning(CurrentBand, _mode, now);
        if (w == null && Services?.BandPausedUntil(CurrentBand, now) is { } until) w = $"{BandTimes.Name(CurrentBand)}: sessione finita, si torna alle {until:HH:mm} UTC";
        if (w != null) Toast("⚠ " + w);
    }

    static void Note(TextBlock t, string text, string color, string tip)
    {
        t.IsVisible = text.Length > 0;
        if (text.Length == 0) { t.Text = ""; return; }
        t.Text = text;
        ToolTip.SetTip(t, tip);
        // la barra in alto è scura anche nei temi chiari: lì i colori dei temi vanno schiariti
        var th = Themes.Current;
        var c = th.Or(color, Color.Parse("#FF6B6B"));
        t.Foreground = new SolidColorBrush(th.IsDark || color == "barfore" ? c : Themes.Mix(c, Colors.White, 0.35));
    }

    /// <summary>Vero se si è in pausa e manca poco perché valga: avvisa e il comando non parte. Ripetuto, parte.</summary>
    bool PauseHold()
    {
        if (PaperOn || !_s.PauseNotes || _session is not { ReadOnly: false }) return false;
        var now = DateTime.UtcNow;
        if (_pauseGuard.Ask(Services?.TimesNow(now).Pause, now) is not { } text) return false;
        Toast("⚠ " + text);
        _info2.Text = "⚠ " + text; _info2.Res(TextBlock.ForegroundProperty, "YaMult");
        return true;
    }
}
