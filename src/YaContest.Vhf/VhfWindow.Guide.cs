// YA-CONTEST — GPL-3.0-or-later
// Finestra del modulo VHF: la procedura guidata (pulsante, riga che la propone la prima volta) e la stanza della chat ON4KST,
// sempre scritta; se la banda o il contest ne vogliono un'altra si propone, decide l'operatore.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf;

public sealed partial class VhfWindow
{
    int _kstRoom;                            // stanza chiesta all'ultimo collegamento
    bool _kstAgain;                          // la chat è ferma per poco (cambio stanza, prova nella guida): si rientra da soli
    int _kstPause;
    readonly Button _roomBtn = new() { IsVisible = false };
    readonly TextBlock _guideText = new() { Foreground = Text, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
    Border? _guideRow;
    DateTime? _lastQsoUtc;
    (string Name, ContestDefinition? Def)? _guideDef;
    bool _guideOpen, _guideLoading;

    /// <summary>Un client della chat, del tipo scelto nelle impostazioni. YA_KST_SERVER=host:porta solo per le prove con un server finto (mai il server vero durante i test).</summary>
    IKstClient NewKst()
    {
        var test = Environment.GetEnvironmentVariable("YA_KST_SERVER") is { Length: > 0 } t && t.Split(':') is [var th, var tp] && int.TryParse(tp, out var tport) ? (th, tport) : ((string, int)?)null;
        return _s.KstMode == "23001"
            ? (test is { } a ? new KstClient(a.Item1, a.Item2) : new KstClient())
            : (test is { } b ? new KstTelnetClient(b.Item1, b.Item2) : new KstTelnetClient());
    }

    static string KstClientName { get { var v = typeof(VhfWindow).Assembly.GetName().Version; return $"YA-CONTEST-VHF {v?.Major}.{v?.Minor}.{v?.Build}"; } }

    void StartKst(int room)
    {
        _kstAgain = false; _kstPause++;
        _kstRoom = room; _users.Clear(); RenderUsers();
        _kst.Start(_s.KstCall, _s.KstPassword, room, KstClientName);
    }

    // ------------------------------------------------------------------ stanza della chat
    string RoomText => _kst.Connected && _kstRoom > 0 ? $", stanza {KstRooms.Name(_kstRoom)}" : "";

    void RenderRoom()
    {
        var to = _kst.Connected ? KstRooms.Better(_kstRoom, Band, GuideFacts().Bands, GuideFacts().Eme) : null;
        _roomBtn.IsVisible = to != null;
        if (to is not { } r) return;
        _roomBtn.Content = $"Passa a {KstRooms.Name(r)}"; _roomBtn.Tag = r;
        ToolTip.SetTip(_roomBtn, $"Sei nella stanza {KstRooms.Name(_kstRoom)}: per questa banda ce n'è un'altra. Si esce e si rientra, vale finché resti collegato");
    }

    /// <summary>Esce dalla chat e rientra in un'altra stanza; le impostazioni non cambiano.</summary>
    void SwitchRoom(int room)
    {
        if (!_kst.Connected || room == _kstRoom) return;
        PauseKst(); _kstRoom = room; _kstUp = false; _alerts.Back(); _kstState = "ON4KST: cambio stanza…"; UpdateStatus();
        ResumeKst();
    }

    /// <summary>Ferma la chat; se era collegata, o stava riprovando, <see cref="ResumeKst"/> la fa ripartire.</summary>
    void PauseKst() { _kstAgain |= _kst.Active; _kstPause++; _kst.Stop(); }

    /// <summary>Rientra nella stanza di prima, se intanto non ha già provveduto l'operatore e non è cominciata un'altra pausa.</summary>
    async void ResumeKst()
    {
        if (!_kstAgain) return;
        int pause = _kstPause;
        await Task.Delay(1500);   // il server deve chiudere la sessione di prima, se no il nominativo risulta già collegato
        if (pause == _kstPause && _timer.IsEnabled) StartKst(_kstRoom);
    }

    // ------------------------------------------------------------------ guida
    VhfGuideFacts GuideFacts() => new()
    {
        Linked = _link.Connected, MyCall = _link.Hello.MyCall, MyLoc = _link.Hello.MyLoc, Contest = _link.Hello.Contest, Band = Band,
        Bands = ContestBands().Select(b => b.Name).ToList(), Rotor = _link.RotorAz != null, Panadapter = _link.Rig is { Lend: true }, Room = _kst.Connected ? _kstRoom : 0,
    };

    async Task OpenGuide(VhfGuidePage? at = null)
    {
        if (_guideOpen) return;
        _guideOpen = true;
        try
        {
            var w = new VhfGuideWindow(_s, new VhfGuideHost(GuideFacts, SwitchRoom, () => { PauseKst(); return NewKst(); }, ResumeKst, KstClientName), at);
            await w.ShowDialog(this);
            if (w.Changed) SettingsApplied();
        }
        finally { _guideOpen = false; }
        RenderGuideRow();
    }

    /// <summary>La guida chiesta da YA-CONTEST: la finestra viene davanti. Se qui è già aperta una domanda resta quella.</summary>
    async void GuideFromMain(string page)
    {
        for (int i = 0; i < 50 && !IsVisible; i++) await Task.Delay(100);   // modulo appena partito
        if (!IsVisible) return;
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        if (OwnedWindows.FirstOrDefault(w => w.IsVisible) is { } open) { open.Activate(); return; }
        await OpenGuide(Enum.TryParse<VhfGuidePage>(page, out var p) ? p : null);
    }

    /// <summary>Dopo «Impostazioni…» o la guida: chi tiene una copia dei valori la rinfresca.</summary>
    void SettingsApplied() { _s.Save(); _dem.AllowDownload = _s.DemDownload; RestartAirScout(); _tools.SettingsChanged(); _sked.SyncSettings(); if (!_s.KstAlert) _alerts.ClearChat(); PushAlerts(); BuildQuick(); }

    /// <summary>La riga sotto cui sta la barra in alto: propone la guida, non apre niente da sola e si toglie con un clic.</summary>
    Control WithGuideRow(Control top)
    {
        _roomBtn.Click += (_, _) => { if (_roomBtn.Tag is int r) SwitchRoom(r); };
        var go = new Button { Content = "Comincia" }; go.Click += (_, _) => _ = OpenGuide();
        var no = new Button { Content = "Togli questa riga" };
        ToolTip.SetTip(no, "Non torna più. La guida resta nel pulsante «Procedura guidata»");
        no.Click += (_, _) => { _s.Guide.Offer = false; _s.Save(); RenderGuideRow(); };
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(12, 0, 0, 0), Children = { go, no } };
        var row = new DockPanel(); DockPanel.SetDock(btns, Dock.Right); row.Children.Add(btns); row.Children.Add(_guideText);
        _guideRow = new Border { Child = row, IsVisible = false, Background = new SolidColorBrush(Color.Parse("#22324A")), Padding = new Thickness(10, 6) };
        _link.QsoLogged += (_, _) => Dispatcher.UIThread.Post(() => { _lastQsoUtc = DateTime.UtcNow; RenderGuideRow(); });
        _link.Changed += () => Dispatcher.UIThread.Post(RenderGuideRow);
        var t = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };   // la gara comincia a riga aperta: la riga sparisce
        t.Tick += (_, _) => RenderGuideRow(); t.Start(); Closed += (_, _) => t.Stop();
        return new StackPanel { Children = { _guideRow, top } };
    }

    async void RenderGuideRow()
    {
        if (_guideRow == null || _guideLoading) return;
        if (!_s.Guide.Offer || !_link.Connected) { _guideRow.IsVisible = false; return; }
        var name = _link.Hello.Contest;
        if (_guideDef?.Name != name)
        {
            _guideLoading = true; _guideRow.IsVisible = false;
            var def = name.Length == 0 ? null : await Task.Run(() => ContestDefinition.LoadFolder(Path.Combine(AppContext.BaseDirectory, "data", "contests"))
                .Concat(ContestDefinition.LoadFolder(Path.Combine(VhfSettings.ConfigDir, "contest"))).LastOrDefault(d => d.Name == name));
            _guideLoading = false;
            if (_link.Hello.Contest != name) { RenderGuideRow(); return; }
            _guideDef = (name, def);
        }
        bool running; try { running = VhfGuide.ContestRunning(_guideDef?.Def, name, _link.Hello.Qsos.Count, _lastQsoUtc, DateTime.UtcNow); } catch { running = true; }
        _guideText.Text = _s.Guide.Page.Length > 0 ? "La procedura guidata è rimasta a metà: si riprende da dov'eri." : "Chat, aerei, antenna: la procedura guidata imposta il modulo VHF una pagina alla volta.";
        _guideRow.IsVisible = _s.Guide.Offer && !running;
    }
}
