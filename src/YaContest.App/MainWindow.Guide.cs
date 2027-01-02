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
    bool DialogOpen => OwnedWindows.Any(w => w.IsVisible && w is not (PanadapterWindow or NetWindow or RateWindow or OffTimeWindow or OpeningsWindow or HeardWindow
        or MultWindow or StatsWindow or ManualWindow or EdiPackageWindow or CabrilloWindow or CategoryWindow));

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
        bool guide = SetupGuide.ShowAtStart(_s.Guide, _s.GuideOn, file, running), bands = StationBands.AskAtStart(_s.StationBandsOn, SavedBands, file, running);
        if (!guide && !bands) return false;
        _guideWaiting = true;
        Action next = guide ? OpenGuide : () => { GuideEnded(); station(); };
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
        t.Tick += (_, _) => { if (_bandsOpen || _holds > 0 || DialogOpen) return; t.Stop(); if (bands && SavedBands == null) OpenStationBands(true, next); else next(); };
        t.Start();
        return true;
    }

    bool ContestRunningNow()
    {
        if (_session is not { } s || s.Def.IsStationLog || s.Log.Count == 0) return false;
        try { return SetupGuide.ContestRunning(ContestPeriod.Find(s.Def, _s.Category, s.Log.ToList(), s.StartOverrideUtc), s.Log.Max(q => q.TimeUtc), DateTime.UtcNow); }
        catch (Exception ex) { Diagnostics.Write("Verifica guidata", ex); return true; }   // nel dubbio non si disturba
    }

    /// <summary>Aiuto › Verifica guidata delle impostazioni.</summary>
    void OpenGuide()
    {
        if (_guide != null) { _guide.Activate(); return; }
        _guide = new SetupGuideWindow(this, _s);
        _ = _guide.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            GuideEnded();
            _call.Focus();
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

    MenuItem GuideToggleItem()
    {
        string Label() => $"Verifica guidata al primo avvio: {(_s.GuideOn ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) => { _s.GuideOn = !_s.GuideOn; _s.Save(); it.Header = Label(); };
        it.AttachedToVisualTree += (_, _) => it.Header = Label();   // può averla spenta la guida
        return it;
    }
}
