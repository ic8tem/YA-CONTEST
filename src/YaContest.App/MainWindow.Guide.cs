// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata delle impostazioni: apertura all'avvio in una nuova installazione, voci di menu, un avviso alla volta.
// Prima della guida viene «Bande di questa postazione», la prima volta su ogni PC (MainWindow.StationBands.cs).
using Avalonia.Controls;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    SetupGuideWindow? _guide;
    bool _guideWaiting;
    readonly List<Action> _afterGuide = new();

    /// <summary>La verifica guidata è aperta, o sta per aprirsi; oppure è in corso un'altra fila di finestre (<see cref="HoldNotices"/>).</summary>
    public bool GuideOpen => _guideWaiting || _guide != null || _holds > 0;

    /// <summary>C'è una domanda o un avviso aperto. Le finestre che restano aperte mentre si lavora (lo spettro «sempre visibile», le postazioni
    /// in rete, le tabelle) non contano: con quelle la guida e le bande non arriverebbero mai.</summary>
    bool DialogOpen => Questions().Any();
    IEnumerable<Window> Questions() => OwnedWindows.Where(w => w.IsVisible && w is not (PanadapterWindow or NetWindow or RateWindow or OffTimeWindow or OpeningsWindow or HeardWindow
        or MultWindow or StatsWindow or ManualWindow or EdiPackageWindow or CabrilloWindow or CategoryWindow or QtcWindow));

    int _holds;
    sealed class Hold : IDisposable { public Action? End; public void Dispose() { var e = End; End = null; e?.Invoke(); } }

    /// <summary>Finestre in fila (contest nuovo: dati, poi messaggi): fino alla fine gli altri avvisi aspettano, come con la guida.</summary>
    IDisposable HoldNotices() { _holds++; return new Hold { End = () => { _holds--; RunWaiting(); } }; }

    /// <summary>Per gli altri avvisi d'avvio (novità, aggiornamenti): subito se la guida non c'è, altrimenti quando si chiude.</summary>
    public void AfterGuide(Action show) { if (GuideOpen) _afterGuide.Add(show); else show(); }

    /// <summary>L'avviso che si vede adesso nella barra in basso («» = nessuno).</summary>
    public string ToastNow => _toastTimer?.IsEnabled == true ? _toastShown : "";

    /// <summary>All'avvio: vero se si aprono le bande della postazione o la guida, una dopo l'altra. Aspetta gli avvisi già aperti.
    /// <paramref name="station"/>: la finestra «Stazione», se manca il nominativo e la guida non c'è.</summary>
    bool GuideAtStart(Action station)
    {
        bool file = SetupGuide.OpenedWithFile(Environment.GetCommandLineArgs().Skip(1)), running = ContestRunningNow();
        bool guide = SetupGuide.ShowAtStart(_s.Guide, _s.GuideOn, file, running), news = !guide && SetupGuide.ShowNews(_s.Guide, file, running), bands = StationBands.AskAtStart(_s.StationBandsOn, SavedBands, file, running);
        if (!guide && !news && !bands) return false;
        _guideWaiting = true;
        Action next = guide ? OpenGuide : news ? () => OpenGuide(true, station) : () => { GuideEnded(); station(); };
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        t.Tick += (_, _) => { if (_bandsOpen || _holds > 0 || DialogOpen) return; t.Stop(); if (bands && SavedBands == null) OpenStationBands(true, next); else next(); };
        t.Start();
        return true;
    }

    bool ContestRunningNow()
    {
        if (_session is not { } s || s.Def.IsStationLog || PracticeLog.Active || s.Log.Count == 0) return false;
        try { return SetupGuide.ContestRunning(s.Def, _s.Category, s.Log.ToList(), DateTime.UtcNow, s.StartOverrideUtc); }
        catch (Exception ex) { Diagnostics.Write("Verifica guidata", ex); return true; }   // nel dubbio non si disturba
    }

    /// <summary>Aiuto › Verifica guidata delle impostazioni.</summary>
    void OpenGuide() => OpenGuide(false, null);

    /// <summary>La guida intera, o quella breve con le sole opzioni nuove: da sola si apre una volta, poi sta in Aiuto › Opzioni nuove di questa versione.</summary>
    void OpenGuide(bool news, Action? then)
    {
        if (_guide != null) { _guide.Activate(); return; }
        if (news) { _s.Guide.NewsSeen(); _s.Save(); }
        _guide = new SetupGuideWindow(this, _s, news);
        var g = _guide;
        _ = g.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(async () =>
        {
            // gli altri avvisi aspettano anche la scelta del log
            using (HoldNotices()) { GuideEnded(); _call.Focus(); if (!news || g.Choice != StartChoice.None) await BeginAsync(g.Choice); }
            then?.Invoke();
        }));
    }

    void GuideEnded()
    {
        _guide = null; _guideWaiting = false;
        RunWaiting();
    }

    void RunWaiting()
    {
        if (GuideOpen) return;
        var next = _afterGuide.ToList(); _afterGuide.Clear();
        foreach (var a in next) try { a(); } catch (Exception ex) { Diagnostics.Write("Avviso d'avvio", ex); }
    }

    /// <summary>Dopo «Stazione» e «Macro» aperte dalla guida: come dal menu Impostazioni.</summary>
    internal void GuideStationSaved() => HeaderChanged();
    internal void GuideMacrosSaved() => RefreshRadio();
    /// <summary>Dopo ogni voce cambiata nella guida: band map, tasto ESM e rotori si ridisegnano; il resto legge le impostazioni quando serve.</summary>
    internal void GuideOptionsChanged() { SpotsPanel.Render(CurrentBand); Services?.BandmapFiltersChanged(); Services?.RotorSetupChanged(); ShowEsm(); }
    /// <summary>Il contest aperto è solo da 50 MHz in su.</summary>
    internal bool VhfContest => _session is { Def: { IsStationLog: false, Bands.Count: > 0 } d } && d.Bands.All(StationBands.IsVhf);

    MenuItem NewsToggleItem()
    {
        string Label() => $"Opzioni nuove dopo un aggiornamento: {(_s.Guide.NewsOn ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) => { _s.Guide.NewsOn = !_s.Guide.NewsOn; _s.Save(); it.Header = Label(); };
        it.AttachedToVisualTree += (_, _) => it.Header = Label();
        return it;
    }

    MenuItem GuideToggleItem()
    {
        string Label() => $"Verifica guidata al primo avvio: {(_s.GuideOn ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) => { _s.GuideOn = !_s.GuideOn; _s.Save(); it.Header = Label(); };
        it.AttachedToVisualTree += (_, _) => it.Header = Label();   // può averla spenta la guida
        return it;
    }
}
