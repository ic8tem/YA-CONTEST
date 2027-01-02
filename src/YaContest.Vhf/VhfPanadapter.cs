// YA-CONTEST — GPL-3.0-or-later
// Panadapter nel modulo VHF (linguetta, staccabile in una finestra): SDRplay o IC-7610 aperti QUI, dopo che YA-CONTEST
// ha chiuso il suo SDR (un solo programma alla volta). Frequenza, split, transverter e impostazioni della sorgente
// arrivano dal principale; i clic (QSY, split, spot) e i nominativi dello skimmer CW tornano al principale, che li
// esegue con le sue regole e li mette nella band map. Etichette: cluster, chat ON4KST e skimmer, con lo stato sul log.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Net;
using YaContest.Panadapter;

namespace YaContest.Vhf;

/// <summary>Il panadapter visto dal modulo: radio e log stanno nel principale, l'SDR qui.</summary>
sealed class VhfPanadapterHost : IPanadapterHost
{
    readonly PanadapterEngine _e; readonly MainLink _link;
    public VhfPanadapterHost(PanadapterEngine e, MainLink link) { _e = e; _link = link; }
    public string SourceName => _e.SourceName;
    public string WaitText => _e.WaitText;
    public string? ScaleWarning => _e.ScaleWarning;
    public bool CenterFollowsRig => _e.CenterFollowsRig;
    public double? SourceCenterHz => _e.SourceCenterHz;
    public bool FromScope => false;
    public double RigKHz => _e.Rig.FreqKHz;
    public double? SplitTxKHz => _e.Rig.Split && _e.Rig.TxKHz > 0 ? _e.Rig.TxKHz : null;
    public double IfToRfKHz(double ifHz) => _e.IfToRfKHz(ifHz);
    public double RfToIfHz(double rfKHz) => _e.RfToIfHz(rfKHz);
    public IReadOnlyList<PanLabel> Labels(double loKHz, double hiKHz) => VhfPanadapter.ToLabels(_link.PanSpots, loKHz, hiKHz);
    public void GoToLabel(PanLabel l) => _link.GoSpot(l.Call, l.FreqKHz, l.Source);
    public void SetZoom(double offsetHz, double spanHz) => _e.SetZoom(offsetHz, spanHz);
    public void SetFrequency(double rfKHz) => _link.Qsy(rfKHz);
    public void SetSplitTx(double rfKHz) => _link.SplitTx(rfKHz);
    public void SplitOff() => _link.SplitOff();
    public string SkimmerStatus => _e.SkimmerStatus;
    public Action? ByHand;
    public void SkimmerChanged(bool cw) { if (cw) ByHand?.Invoke(); }   // lo skimmer si aggiorna col timer del pannello
    public void ApplySettings() { }
    public void OpenSettingsForWarning() => _link.OpenSettings(VhfLinkOpenSettings.Transverter);
}

public sealed class VhfPanadapter : UserControl
{
    enum State { Closed, Claiming, Open }
    static readonly IBrush Muted = new SolidColorBrush(Color.Parse("#7D8896"));

    readonly VhfSettings _s;
    readonly MainLink _link;
    readonly PanadapterEngine _engine = new();
    readonly VhfPanadapterHost _host;
    readonly Button _open = new() { Content = "Apri il panadapter" };
    readonly Button _detach = new() { Content = "Stacca in una finestra", IsEnabled = false };
    readonly TextBlock _status = new() { Foreground = Muted, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
    readonly Border _holder = new();
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    PanadapterPanel? _panel;
    Window? _float;
    State _state;
    DateTime _claimAt;
    string _source = "";
    int _tick;
    bool _skimOffByHand;   // spento a mano: i segnali CW non lo riaccendono fino al prossimo avvio

    public VhfPanadapter(VhfSettings s, MainLink link)
    {
        _s = s; _link = link;
        _host = new VhfPanadapterHost(_engine, link);
        ToolTip.SetTip(_open, "Apre SDRplay o IC-7610 (la sorgente scelta in YA-CONTEST, Impostazioni › Radio) qui nel modulo VHF: YA-CONTEST chiude il suo panadapter, perché un solo programma alla volta può usare l'SDR");
        ToolTip.SetTip(_detach, "Porta il panadapter in una finestra a parte (chiudendola torna qui)");
        _open.Click += (_, _) => { if (_state == State.Closed) Claim(); else CloseSdr(release: true, "Panadapter chiuso: l'SDR è di nuovo libero per YA-CONTEST"); };
        _detach.Click += (_, _) => Detach();
        var bar = new DockPanel { Margin = new Thickness(0, 0, 0, 4) };
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { _open, _detach } };
        DockPanel.SetDock(btns, Dock.Left); bar.Children.Add(btns);
        _status.Margin = new Thickness(10, 0, 0, 0); bar.Children.Add(_status);
        var dock = new DockPanel { Margin = new Thickness(6) };
        DockPanel.SetDock(bar, Dock.Top); dock.Children.Add(bar); dock.Children.Add(_holder);
        Content = dock;
        SetStatus("Il panadapter usa l'SDR di YA-CONTEST (SDRplay o IC-7610): aprendolo qui, nel principale si chiude.");

        _link.SdrGrant += g => Dispatcher.UIThread.Post(() => OnGrant(g));
        _link.SdrRevoke += r => Dispatcher.UIThread.Post(() => CloseSdr(release: true, r.Length > 0 ? r : "YA-CONTEST ha ripreso l'SDR"));
        _link.RigChanged += r => Dispatcher.UIThread.Post(() => OnRig(r));
        _link.PanSpotsChanged += () => Dispatcher.UIThread.Post(() => _panel?.View.RefreshSpots());
        _engine.Row += (row, c, rate) => _panel?.PostRow(row, c, rate);
        _engine.ZoomRow += (row, c, rate) => _panel?.PostZoomRow(row, c, rate);
        _engine.SkimmerSpot += (sp, mode, rf) => _link.SkimSpot(new VhfLinkSkimSpot { Mode = mode, Call = sp.Call, Loc = sp.Locator, FreqKHz = rf, Wpm = sp.Wpm, SnrDb = sp.SnrDb, Beacon = sp.Beacon, Repeated = sp.Repeated, Calling = sp.Calling, Weak = sp.Weak });
        _engine.SsbHeard += (lo, hi, snr) => _link.SsbHeard(new VhfLinkSsb { LoKHz = lo, HiKHz = hi, SnrDb = snr });
        _engine.StatusChanged += st => VhfLog.Write(YaContest.Core.Diag.LogTopic.Pan, _engine.SourceName, st, true);
        _engine.StatusChanged += st => Dispatcher.UIThread.Post(() => { if (_state == State.Open) SetStatus(_engine.SourceName + ": " + st); });
        _host.ByHand = () => _skimOffByHand = !_s.SkimmerOn;
        _engine.CwSeen += () => Dispatcher.UIThread.Post(() => { if (_s.SkimmerOn || _skimOffByHand) return; _s.SkimmerOn = true; _s.Save(); SetStatus("Segnali CW sullo spettro: ho acceso lo skimmer"); });
        _timer.Tick += (_, _) => OnTick();
        _timer.Start();
    }

    /// <summary>Quello che, se cambia, vuole la sorgente riaperta: tipo e presa IF.</summary>
    static string Key(VhfLinkRig r) => r.Source + (r.TapIfHz > 0 ? "|" + r.TapBaseHz.ToString("0") : "");

    void SetStatus(string t) => _status.Text = t;

    /// <summary>Etichette del principale fra due frequenze vere.</summary>
    internal static IReadOnlyList<PanLabel> ToLabels(VhfLinkPanSpots ps, double loKHz, double hiKHz) =>
        ps.Spots.Where(x => x.FreqKHz >= loKHz && x.FreqKHz <= hiKHz && x.Call.Length > 0)
            .Select(x => new PanLabel(x.FreqKHz, x.Call, x.Spotter, x.Comment, x.TimeUtc, x.Status, x.Kst, x.Source, x.Text) { WidthKHz = x.WidthKHz }).ToList();

    void Claim()
    {
        if (!_link.Connected) { SetStatus("YA-CONTEST non è collegato: il panadapter non si può aprire."); return; }
        var rig = _link.Rig;
        if (rig == null) { SetStatus("YA-CONTEST non manda lo stato della radio: aggiorna il programma principale per usare il panadapter qui."); return; }
        _state = State.Claiming; _claimAt = DateTime.UtcNow; _source = Key(rig);
        _open.IsEnabled = false;
        SetStatus($"Chiedo l'SDR ({IqSources.Name(rig.Source)}) a YA-CONTEST…");
        _link.ClaimSdr(rig.Source);
    }

    void OnGrant(VhfLinkSdrGrant g)
    {
        if (_state != State.Claiming) { if (g.Ok && _state == State.Closed) _link.ReleaseSdr(); return; }   // risposta tardiva: l'SDR torna libero
        _open.IsEnabled = true;
        if (!g.Ok) { _state = State.Closed; SetStatus(g.Reason.Length > 0 ? g.Reason : "YA-CONTEST non cede l'SDR."); return; }
        var rig = _link.Rig ?? new VhfLinkRig();
        if (g.Source.Length > 0) rig.Source = g.Source;
        bool opened = _engine.Open(rig, out var err);
        VhfLog.Write(YaContest.Core.Diag.LogTopic.Pan, "Panadapter", _engine.SourceName + (opened ? " aperto" : " NON aperto: " + err));
        if (!opened)
        {
            _state = State.Closed; _link.ReleaseSdr();
            SetStatus(err.Length > 0 ? err : "Panadapter: la sorgente non parte.");
            return;
        }
        _state = State.Open; _source = Key(rig);
        _open.Content = "Chiudi il panadapter";
        _panel = new PanadapterPanel(_host, _s);
        _engine.SetRowsPerSecond(_s.PanWfRowsPerSec);
        _engine.UpdateSkimmer(_s.SkimmerOn, _s.RttySkimmerOn);
        _holder.Child = _panel;
        _detach.IsEnabled = true;
        SetStatus($"{_engine.SourceName} aperto qui (YA-CONTEST ha chiuso il suo panadapter) · clic = QSY · destro = split TX");
    }

    void OnRig(VhfLinkRig r)
    {
        if (_state != State.Open) return;
        if (Key(r) != _source)
        {   // sorgente cambiata nelle impostazioni del principale: si chiude la vecchia e si chiede la nuova
            CloseSdr(release: true, "Sorgente cambiata in YA-CONTEST: riapro il panadapter…");
            Claim();
            return;
        }
        _engine.Follow(r);
        _panel?.RigMoved();
    }

    void OnTick()
    {
        _tick++;
        if (_state == State.Claiming && (DateTime.UtcNow - _claimAt).TotalSeconds > 5)
        {
            _state = State.Closed; _open.IsEnabled = true;
            SetStatus("YA-CONTEST non risponde alla richiesta dell'SDR (versione vecchia del programma principale?).");
        }
        if (_state != State.Open || _panel == null) return;
        _engine.SetRowsPerSecond(_s.PanWfRowsPerSec);
        if (_tick % 2 == 0) _engine.UpdateSkimmer(_s.SkimmerOn, _s.RttySkimmerOn, !_skimOffByHand);
        _panel.Refresh();
        if (_float != null) _float.Title = "YA-CONTEST VHF — panadapter " + _engine.SourceName;
    }

    void CloseSdr(bool release, string why)
    {
        bool was = _state != State.Closed;
        _state = State.Closed;
        _engine.Close();
        if (_float != null) { var f = _float; _float = null; f.Content = null; f.Close(); }
        _panel = null; _holder.Child = null;
        _open.Content = "Apri il panadapter"; _open.IsEnabled = true; _detach.IsEnabled = false;
        if (release && was) _link.ReleaseSdr();
        SetStatus(why);
    }

    /// <summary>Il panadapter in una finestra a parte; chiudendola torna nella linguetta.</summary>
    void Detach()
    {
        if (_panel == null || _float != null) return;
        var p = _panel;
        _holder.Child = new TextBlock { Text = "Il panadapter è in una finestra a parte (chiudila per riportarlo qui).", Foreground = Muted, Margin = new Thickness(8) };
        _float = new Window { Title = "YA-CONTEST VHF — panadapter " + _engine.SourceName, Width = 1200, Height = 460, Background = new SolidColorBrush(Color.Parse("#11161D")), Content = p };
        var me = _float;
        me.Closed += (_, _) =>
        {
            if (_float != me) return;
            _float = null; me.Content = null;
            if (_panel == p) _holder.Child = p;
        };
        _detach.IsEnabled = false;
        me.Show();
        me.Closed += (_, _) => _detach.IsEnabled = _panel != null;
    }

    /// <summary>Collegamento caduto: il programma si è già ripreso l'SDR.</summary>
    public void LinkLost() { if (_state != State.Closed) CloseSdr(release: false, "Collegamento con YA-CONTEST interrotto: premi «Apri il panadapter» per riaprirlo qui"); }

    /// <summary>Chiusura del modulo: l'SDR si chiude e torna libero per YA-CONTEST.</summary>
    public void Shutdown()
    {
        _timer.Stop();
        CloseSdr(release: true, "");
    }
}
