// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Radio;
using YaContest.Radio.Amplifier;

namespace YaContest.App;

/// <summary>
/// Pannello dell'SPE Expert: comandi e strumenti. Un comando alla volta; quelli che adesso non si possono dare sono spenti e il
/// suggerimento dice perché. Chi decide davvero è l'amplificatore (SpeExpertAmplifier), che ricontrolla prima di ogni tasto.
/// </summary>
public sealed class SpePanelWindow : Window
{
    readonly AppServices _sv;
    readonly List<(Button B, SpeAction A, Func<SpeExpertStatus, bool>? On)> _keys = new();
    readonly TextBlock _model = Ui.Text("", 15, true), _state = Ui.Text("", 13, false, "YaMuted"), _msg = Ui.Text("", 12, false, "YaMuted");
    readonly TextBlock _ant = Ui.Text("", 13), _in = Ui.Text("", 13);
    readonly Dictionary<string, TextBlock> _val = new();
    readonly ProgressBar _bar = new() { Minimum = 0, Maximum = 1, MinWidth = 0, Height = 10 };
    readonly Button _powerOn;
    bool _busy;
    // finché nessuno conferma (data/mai-provati.json); qui la casella che toglie le scritte non conta: è un avviso di sicurezza
    static bool NeverTried => Untested.List.Find("ampli-spe-accensione") != null;
    static string PowerOnTip => NeverTried ? "Accensione dal PC con il cavo USB: mai provata su un amplificatore vero" : "Accensione dal PC con il cavo USB";

    public SpePanelWindow(AppServices sv)
    {
        _sv = sv; Title = "Pannello SPE Expert"; Width = 470; SizeToContent = SizeToContent.Height; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var body = new StackPanel { Margin = new Thickness(14), Spacing = 10 };
        body.Children.Add(_model); body.Children.Add(_state);

        body.Children.Add(Row("", Key("OPER", SpeAction.Operate, a => a.PanelOperate(), s => s.Operate), Key("STBY", SpeAction.Standby, a => a.Standby(), s => !s.Operate),
            Key("TUNE", SpeAction.Tune, a => a.PanelTune(), null, "Accordo dell'ATU: dopo il tasto l'Expert aspetta la portante della radio")));
        body.Children.Add(Row("Antenna", _ant, Key("Cambia", SpeAction.Antenna, a => a.PanelAntenna(), null, "Passa all'antenna successiva della banda")));
        body.Children.Add(Row("Ingresso", _in, Key("Cambia", SpeAction.Input, a => a.PanelInput(), null, "Passa all'altro ingresso (1 o 2)")));
        body.Children.Add(Row("Potenza", Key("L", SpeAction.PowerLevel, a => a.PanelPower('L'), s => s.PowerLevel == 'L', "Bassa"), Key("M", SpeAction.PowerLevel, a => a.PanelPower('M'), s => s.PowerLevel == 'M', "Media"),
            Key("H", SpeAction.PowerLevel, a => a.PanelPower('H'), s => s.PowerLevel == 'H', "Alta")));
        body.Children.Add(Row("Luce del display", Key("Accesa", SpeAction.Backlight, a => a.PanelBacklight(true)), Key("Spenta", SpeAction.Backlight, a => a.PanelBacklight(false))));

        body.Children.Add(_bar);
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto,*") };
        string[] names = { "Potenza d'uscita", "ROS d'antenna", "ROS prima dell'ATU", "Tensione", "Corrente", "Dissipatore sopra", "Dissipatore sotto", "Combinatore" };
        for (int i = 0; i < names.Length; i++)
        {
            if (i % 2 == 0) g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var n = Ui.Text(names[i], 12, false, "YaMuted"); n.Margin = new Thickness(0, 3, 8, 3);
            var v = _val[names[i]] = Ui.Text("–", 15, true); v.Margin = new Thickness(0, 3, 14, 3);
            Grid.SetRow(n, i / 2); Grid.SetColumn(n, i % 2 * 2); Grid.SetRow(v, i / 2); Grid.SetColumn(v, i % 2 * 2 + 1);
            g.Children.Add(n); g.Children.Add(v);
        }
        body.Children.Add(g);

        _powerOn = Btn("Accendi…", PowerOnTip); _powerOn.Click += (_, _) => AskPowerOn();
        var off = Key("Spegni…", SpeAction.PowerOff, null, null, "Spegne l'amplificatore (chiede conferma)");
        off.Click += (_, _) => new NoticeDialog("Spegnere l'Expert?", "L'amplificatore si spegne. Per riaccenderlo serve il suo interruttore, o «Accendi…» col cavo USB" + (NeverTried ? " (mai provato su un amplificatore vero)." : "."), "Spegni", () => Do("Spegni", a => a.PanelPowerOff())).Show(this);
        body.Children.Add(Row("", _powerOn, off));
        _msg.TextWrapping = TextWrapping.Wrap; _msg.MinHeight = 34; body.Children.Add(_msg);
        Content = body;

        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) }; t.Tick += (_, _) => Fill();
        Opened += (_, _) => { Fill(); t.Start(); }; Closed += (_, _) => t.Stop();
    }

    readonly Dictionary<(Control, AvaloniaProperty), string> _paint = new();
    /// <summary>Colore dal tema, rimesso solo quando cambia (Fill gira quattro volte al secondo).</summary>
    void Paint(Control c, AvaloniaProperty p, string key)
    {
        if (_paint.TryGetValue((c, p), out var k) && k == key) return;
        _paint[(c, p)] = key; c.Res(p, key);
    }

    static Button Btn(string text, string? tip = null)
    {
        var b = new Button { Content = text, MinWidth = 64, HorizontalContentAlignment = HorizontalAlignment.Center };
        ToolTip.SetShowOnDisabled(b, true); if (tip != null) ToolTip.SetTip(b, tip);
        return b;
    }

    Button Key(string text, SpeAction action, Func<SpeExpertAmplifier, Task>? run, Func<SpeExpertStatus, bool>? on = null, string? tip = null)
    {
        var b = Btn(text, tip); b.Tag = tip;
        if (run != null) b.Click += (_, _) => Do(text, run);
        _keys.Add((b, action, on));
        return b;
    }

    static Control Row(string label, params Control[] items)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        if (label.Length > 0) { var l = Ui.Text(label, 13, false, "YaMuted"); l.Width = 110; sp.Children.Add(l); }
        foreach (var c in items) { if (c is TextBlock t) t.Width = 90; sp.Children.Add(c); }
        return sp;
    }

    void Do(string what, Func<SpeExpertAmplifier, Task> run)
    {
        if (_sv.Spe is not { } a) return;
        _busy = true; _msg.Text = what + "…"; Fill();
        Task t; try { t = run(a); } catch (Exception ex) { t = Task.FromException(ex); }
        _ = t.ContinueWith(x => Dispatcher.UIThread.Post(() =>
        {
            _busy = false;
            var ex = x.Exception?.InnerException;
            _msg.Text = x.IsCanceled ? what + ": annullato" : ex == null ? what + ": fatto" : what + ": " + ex.Message;
            Paint(_msg, TextBlock.ForegroundProperty, ex == null ? "YaMuted" : "YaDupe");
            Fill();
        }), TaskScheduler.Default);
    }

    void AskPowerOn()
    {
        if (_sv.Spe is not { } a) return;
        new NoticeDialog("Accendere l'Expert dal PC?",
            (NeverTried ? "L'accensione dal PC non è mai stata provata da noi su un amplificatore vero: la sequenza viene dagli appunti di un radioamatore (M9XDT), che l'ha vista funzionare su un 2K-FA.\n\n" : "") +
            "• Solo col cavo USB fra PC e amplificatore: non per rete, non con la RS-232.\n" +
            "• Non con il vecchio Expert 1K-FA (il suo tasto OFF può smettere di rispondere) e non con il Taurus 1.0K.\n" +
            $"• Controlla che {a.Port.Name} sia la porta dell'amplificatore: su quella di una radio lo stesso impulso può mandarla in trasmissione.\n" +
            "• L'impulso parte una volta sola. Se l'amplificatore non risponde, guarda se si è acceso prima di riprovare.",
            "Accendi", () => Do("Accensione", x => x.PowerOnAsync())).Show(this);
    }

    void Fill()
    {
        if (!_sv.SpePanelAvailable) { Close(); return; }
        var a = _sv.Spe; bool ok = a?.Connection == DeviceStatus.Connected;
        var s = ok ? a!.Current : new SpeExpertStatus();
        _model.Text = s.Model.Length > 0 ? s.Model : "SPE Expert";
        _state.Text = !ok ? (a == null || a.LastError.Length == 0 ? "non collegato" : a.LastError)
            : (s.Transmitting ? "TX" : s.Operate ? "OPER" : "STBY") + (s.Band.Length > 0 ? " · " + s.Band + " m" : "") + (s.Fault.Length > 0 ? " · ⚠ " + s.Fault : "") + (s.Warning.Length > 0 ? " · " + s.Warning : "");
        Paint(_state, TextBlock.ForegroundProperty, s.Fault.Length > 0 ? "YaDupe" : "YaText2");
        _ant.Text = s.TxAntenna is "" or "0" ? "–" : s.TxAntenna + (s.AtuState == 'a' ? " · ATU" : s.AtuState == 'b' ? " · senza ATU" : "");
        _in.Text = s.Input > 0 ? s.Input.ToString() : "–";
        foreach (var (b, act, on) in _keys)
        {
            var why = !ok ? "amplificatore non collegato" : SpePanelRules.WhyNot(act, s, a!.OnAir);
            b.IsEnabled = why.Length == 0 && (!_busy || act == SpeAction.Standby);
            var tip = why.Length > 0 ? why : b.Tag as string;
            if (ToolTip.GetTip(b) as string != tip) ToolTip.SetTip(b, tip);
            bool lit = ok && on?.Invoke(s) == true;
            Paint(b, BackgroundProperty, lit ? "YaAccent" : "YaInput"); Paint(b, ForegroundProperty, lit ? "YaAccentFore" : "YaText");
        }
        var no = a == null ? "amplificatore non avviato" : ok ? "è già acceso" : a.WhyNoPowerOn;
        _powerOn.IsEnabled = no.Length == 0 && !_busy;
        ToolTip.SetTip(_powerOn, no.Length > 0 ? no : PowerOnTip);
        _bar.Value = Math.Clamp((s.ForwardW ?? 0) / SpePanelRules.RatedW(s.Model), 0, 1);
        string N(double? v, string f, string u) => v is double d ? d.ToString(f, CultureInfo.InvariantCulture) + u : "–";
        _val["Potenza d'uscita"].Text = N(s.ForwardW, "0", " W"); _val["ROS d'antenna"].Text = N(s.Swr, "0.00", ""); _val["ROS prima dell'ATU"].Text = N(s.SwrAtu, "0.00", "");
        _val["Tensione"].Text = N(s.VoltageV, "0.0", " V"); _val["Corrente"].Text = N(s.CurrentA, "0.0", " A");
        _val["Dissipatore sopra"].Text = N(s.TemperatureUpperC, "0", " °C"); _val["Dissipatore sotto"].Text = N(s.TemperatureLowerC, "0", " °C"); _val["Combinatore"].Text = N(s.TemperatureCombinerC, "0", " °C");
    }
}
