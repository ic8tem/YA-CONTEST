// YA-CONTEST — GPL-3.0-or-later
// Bande di questa postazione nella finestra principale: apertura della finestra, voci di menu e striscia «… non è fra le bande».
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    bool _bandsOpen;
    readonly HashSet<string> _bandTold = new();   // avvisati una volta, finché il programma è aperto
    string _bandBarFor = "", _bandSeen = "";
    Border? _bandBar;
    readonly TextBlock _bandText = new() { Foreground = Brushes.White, FontSize = 13, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };

    /// <summary>Le bande scelte per questo PC; null = tutte (mai scelte, o funzione spenta).</summary>
    public List<string>? ChosenBands => _s.StationBandsOn ? SavedBands : null;
    /// <summary>La scelta fatta su questo PC, anche se le altre bande non si nascondono: decide per il modulo VHF, che ha la sua voce.</summary>
    public List<string>? SavedBands => StationBands.Chosen(_s.StationBands, Environment.MachineName);

    /// <summary>Banda fuori dalla scelta e dove la radio non è: i suoi avvisi non si mostrano.</summary>
    public bool BandHidden(string band) => band != CurrentBand && StationBands.IsHidden(band, ChosenBands);

    /// <summary>Le bande da mostrare in una tabella: quelle scelte, quella della radio e quelle con QSO a log.</summary>
    public List<string> ShownBands(IEnumerable<string> bands)
    {
        if (ChosenBands is not { } c) return bands.ToList();
        List<string> logged = new();
        if (_session is { } s) lock (s.Log) logged = s.Log.Select(q => q.Band).Distinct().ToList();
        return StationBands.Visible(bands, c, CurrentBand, logged);
    }

    // ------------------------------------------------------------------ finestra
    /// <summary>Le bande già segnate: la scelta fatta, o la proposta da log e radio (i log si leggono in sottofondo).</summary>
    async Task<List<string>> BandsToTick()
    {
        if (SavedBands is { } have) return have;
        var folder = Settings.LogDir; var rig = Services?.RigNameNow ?? "";
        var logs = await Task.Run(() => StationBands.FromLogs(folder, DateTime.UtcNow));
        var now = Services?.RigNow;
        // la tabella per banda prende il posto del transverter unico di prima, che resta nelle impostazioni ma non vale più
        return StationBands.Propose(logs.Concat(StationBands.FromTable(_s.BandRows)), rig, now is { Connected: true } r ? Services!.RigToRf(r.KHz) : 0,
            _s.BandRows == null && _s.RigXvtrOn ? _s.RigXvtrLoMHz : null, _s.RigXvtrInverted);
    }

    /// <summary>Apre la finestra; <paramref name="then"/> parte quando si chiude, comunque si sia risposto.</summary>
    async void OpenStationBands(bool firstTime, Action? then)
    {
        if (_bandsOpen) return;
        _bandsOpen = true;
        var old = then == null ? Questions().ToList() : new();   // chiesta dall'operatore: gli avvisi già aperti («Log da mandare») non la fermano
        using var hold = then == null ? HoldNotices() : null;   // all'avvio trattiene già la guida
        try
        {
            var tick = await BandsToTick();
            while (Questions().Except(old).Any() || _holds > (then == null ? 1 : 0)) await Task.Delay(300);   // aperta intanto un'altra finestra (un contest nuovo): prima finisce quella
            await AskBands(this, tick, firstTime);
        }
        catch (Exception ex) { Diagnostics.Write("Bande della postazione", ex); }
        finally { _bandsOpen = false; then?.Invoke(); }
        if (!_guideWaiting && _guide == null) _call.Focus();
    }

    async Task AskBands(Window owner, List<string> tick, bool firstTime)
    {
        var w = new StationBandsWindow(tick, _s.VhfModuleAuto, firstTime);
        await w.ShowDialog(owner);
        if (w.Result is not { } bands) return;
        _s.VhfModuleAuto = w.OpenModule; _s.StationBandsOn = true;
        SaveBands(bands);
    }

    /// <summary>Dalla verifica guidata: la stessa finestra, davanti alla guida.</summary>
    internal async Task AskBands(Window guide) => await AskBands(guide, await BandsToTick(), false);
    internal void GuideBandsChanged() => BandsChanged();

    void SaveBands(List<string> bands)
    {
        (_s.StationBands ??= new())[StationBands.PcKey(Environment.MachineName)] = bands;
        _s.Save();
        BandsChanged();
    }

    void BandsChanged()
    {
        CheckStationBand(); SetBandStatus(_lastEv);
        Services?.CheckVhfModule();
    }

    MenuItem StationBandsToggleItem()
    {
        string Label() => $"Nascondi le bande che questa postazione non usa: {(_s.StationBandsOn ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) =>
        {
            _s.StationBandsOn = !_s.StationBandsOn; _s.Save(); it.Header = Label();
            BandsChanged();
            if (_s.StationBandsOn && SavedBands == null) OpenStationBands(true, null);
        };
        it.AttachedToVisualTree += (_, _) => it.Header = Label();
        return it;
    }

    MenuItem VhfModuleToggleItem()
    {
        string Label() => $"Modulo VHF da solo nei contest VHF: {(_s.VhfModuleAuto ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) => { _s.VhfModuleAuto = !_s.VhfModuleAuto; _s.Save(); it.Header = Label(); if (_s.VhfModuleAuto) Services?.CheckVhfModule(); };
        it.AttachedToVisualTree += (_, _) => it.Header = Label();
        return it;
    }

    /// <summary>La tastiera torna alla finestra che l'aveva (il modulo VHF appena aperto l'ha presa).</summary>
    internal void TakeKeyboardBack(Window? last) { if (last is { IsVisible: true } && last != this) last.Activate(); else { Activate(); _call.Focus(); } }

    // ------------------------------------------------------------------ striscia
    Control StationBandBar()
    {
        // non prendono i tasti: il cursore resta nel nominativo
        var add = new Button { Content = "Aggiungila", FontSize = 12, Padding = new Thickness(10, 2), Focusable = false };
        var hide = new Button { Content = "Nascondi", FontSize = 12, Padding = new Thickness(10, 2), Focusable = false };
        add.Click += (_, _) => { if (_bandBarFor.Length > 0 && SavedBands is { } have) SaveBands(StationBands.Sort(have.Append(_bandBarFor))); };
        hide.Click += (_, _) => HideBandBar();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(12, 0, 0, 0), Children = { add, hide } };
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(btns, Dock.Right); dp.Children.Add(btns); dp.Children.Add(_bandText);
        _bandBar = new Border { Child = new ThemeVariantScope { RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark, Child = dp }, Background = new SolidColorBrush(Color.Parse("#2F4B6E")), IsVisible = false };
        DockPanel.SetDock(_bandBar, Dock.Top);
        return _bandBar;
    }

    void HideBandBar() { _bandBarFor = ""; if (_bandBar != null) _bandBar.IsVisible = false; }

    /// <summary>La radio (o l'utente) è su una banda non scelta: si dice una volta per banda, e si va avanti come sempre.</summary>
    void CheckStationBand()
    {
        if (PaperOn) return;   // la banda è quella della carta, non della radio
        var b = CurrentBand;
        if (b != _bandSeen) { _bandSeen = b; if (StationBands.IsVhf(b)) Services?.CheckVhfModule(); }   // contest con HF e VHF: il modulo serve da adesso
        if (!StationBands.IsHidden(b, ChosenBands)) { if (_bandBarFor.Length > 0) HideBandBar(); return; }
        if (_bandBarFor.Length > 0 && _bandBarFor != b) HideBandBar();
        if (_bandBar == null || !_bandTold.Add(b)) return;
        _bandBarFor = b; _bandText.Text = StationBands.HiddenText(b); _bandBar.IsVisible = true;
    }
}
