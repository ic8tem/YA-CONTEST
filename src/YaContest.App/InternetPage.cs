// YA-CONTEST — GPL-3.0-or-later
// «Collegamenti a internet»: la stessa pagina nel menu Impostazioni e nella verifica guidata. Elenco e testi in YaContest.Core/Net/
// InternetLinks.cs. Le caselle sono gli interruttori di sempre (Settings), non copie: cambiarli qui o nella loro finestra è la stessa cosa.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed class InternetPage : StackPanel
{
    readonly Settings _s;
    readonly MainWindow _w;
    readonly Window _owner;
    readonly List<(InternetLink Link, TextBlock State, CheckBox? Box)> _rows = new();
    bool _showing;

    /// <summary>Qualcosa è cambiato: chi la ospita aggiorna il suo stato.</summary>
    public event Action? Changed;

    public InternetPage(Settings s, MainWindow w, Window owner)
    {
        _s = s; _w = w; _owner = owner; Spacing = 10;
        Children.Add(Line("Tutto quello che il programma e il modulo VHF aprono su internet. Chi riceve un collegamento vede sempre anche il tuo indirizzo IP.", 14));
        foreach (var g in InternetLinks.All.GroupBy(l => l.Group))
        {
            Children.Add(new Border { Height = 1, Margin = new Thickness(0, 6, 0, 0) }.Res(Border.BackgroundProperty, "YaBorder"));
            Children.Add(Line(InternetLinks.Title(g.Key), 15, true));
            if (g.Key == LinkGroup.Vhf) Children.Add(Line("Si accendono e si spengono nella finestra del modulo VHF. Qui vedi le scelte salvate.", 12, false, "YaMuted"));
            foreach (var l in g) Add(l);
        }
        Show();
    }

    static TextBlock Line(string text, double size, bool bold = false, string color = "YaText") { var t = Ui.Text(text, size, bold, color); t.TextWrapping = TextWrapping.Wrap; return t; }

    /// <summary>Le caselle del programma principale; quelle del modulo VHF si cambiano da lui.</summary>
    static bool Switchable(InternetLink l) => l.Key.Length > 0 && l.Group != LinkGroup.Vhf;

    void Add(InternetLink l)
    {
        var text = new StackPanel { Spacing = 1 };
        CheckBox? box = null;
        if (Switchable(l))
        {
            box = new CheckBox { Content = Line(l.Name, 14, true), MinHeight = 28 };
            box.IsCheckedChanged += (_, _) => { if (!_showing) Set(l, box.IsChecked == true); };
            text.Children.Add(box);
        }
        else text.Children.Add(Line(l.Name, 14, true));
        var more = new StackPanel { Spacing = 1, Margin = new Thickness(box == null ? 0 : 28, 0, 0, 0) };
        var state = Line("", 12, true); more.Children.Add(state);
        more.Children.Add(Line(Lang.T("Manda:") + " " + Lang.T(l.Sends), 12, false, "YaMuted"));
        more.Children.Add(Line(Lang.T("A:") + " " + Lang.T(l.To), 12, false, "YaMuted"));
        more.Children.Add(Line(Lang.T("Quando:") + " " + Lang.T(l.When), 12, false, "YaMuted"));
        text.Children.Add(more);

        var row = new DockPanel();
        if (l.Open.Length > 0)
        {
            var b = new Button { Content = l.Group == LinkGroup.Vhf ? "Apri il modulo VHF…" : "Apri…", FontSize = 12, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10, 2, 0, 0) };
            b.Click += async (_, _) => { try { await Open(l); } catch (Exception ex) { Diagnostics.Write("Collegamenti a internet", ex); } Show(); Changed?.Invoke(); };
            DockPanel.SetDock(b, Dock.Right); row.Children.Add(b);
        }
        row.Children.Add(text);
        Children.Add(row); _rows.Add((l, state, box));
    }

    void Set(InternetLink l, bool on)
    {
        typeof(Settings).GetProperty(l.Key)!.SetValue(_s, on);
        _s.Save(); _w.Services?.InternetChanged(l.Key);
        Show(); Changed?.Invoke();
    }

    /// <summary>Rilegge le impostazioni: possono essere cambiate nella loro finestra.</summary>
    public void Show()
    {
        var f = Facts(_s);
        _showing = true;
        foreach (var (l, state, box) in _rows)
        {
            var (st, text) = InternetLinks.State(l, f);
            state.Text = text;
            state.Res(TextBlock.ForegroundProperty, st switch { LinkState.On => "YaMult2", LinkState.Missing => "YaMult", _ => "YaMuted" });
            if (box != null) box.IsChecked = f.On(l.Key);
        }
        _showing = false;
    }

    public static InternetFacts Facts(Settings s)
    {
        object? Value(string key) => typeof(Settings).GetProperty(key)?.GetValue(s);
        var on = new List<string>();
        if (s.OnlineScore?.AnyEnabled == true) on.Add("punteggio");
        if (s.MultiOpEnabled) on.Add("postazioni");
        if (s.RigType is "icom-lan" or "kenwood-lan" or "ip-trx-ctrl" || s.AmpType != "none" && s.AmpHost.Length > 0
            || (s.Rotors ?? new()).Any(r => r.Enabled && r.Type is not ("none" or "") && r.Host.Length > 0)) on.Add("apparecchi");
        if (s.N1mmUdp || s.WsjtxUdp || s.QsoRoutes?.Any(r => r.Enabled) == true || s.QLog is { Enabled: true, Method: "udp" }) on.Add("udp");
        return new() { On = k => Value(k) is true, Filled = k => Value(k) is string t && t.Trim().Length > 0, Active = on, Vhf = VhfInternet.Read(Settings.ConfigDir) };
    }

    async Task Open(InternetLink l)
    {
        var p = l.Open.Split(':', 2); var sv = _w.Services; bool changed = false;
        switch (p[0])
        {
            case "Rete":
                changed = await new NetworkDialog(_s, _w.Session?.Def, sv?.ScoreUploadStatus, sv == null ? null : sv.SendScoreNowAsync, sv?.RulesPanel()) { InitialTab = p[1] }.ShowDialog<bool>(_owner); break;
            case "Rotori": changed = await new RotorsDialog(_s).ShowDialog<bool>(_owner); break;
            case "Radio": changed = await new RadioDialog(_s, _w).ShowDialog<bool>(_owner); break;
            case "VHF": if (sv?.OpenVhfGuide(p[1]) is { Length: > 0 } said) _w.Toast(said); break;
        }
        if (changed) sv?.Restart();
    }
}

/// <summary>La pagina da sola, da Impostazioni › Collegamenti a internet.</summary>
public sealed class InternetWindow : Window
{
    public InternetWindow(Settings s, MainWindow w)
    {
        Title = "Collegamenti a internet"; Width = 720; Height = 720; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var page = new InternetPage(s, w, this) { Margin = new Thickness(18, 12) };
        var close = new Button { Content = "Chiudi", Width = 100, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16, 10) };
        close.Click += (_, _) => Close();
        var dp = new DockPanel();
        DockPanel.SetDock(close, Dock.Bottom); dp.Children.Add(close);
        dp.Children.Add(new ScrollViewer { Content = page });
        Content = dp;
        Activated += (_, _) => page.Show();   // il modulo VHF è un altro programma: al ritorno si rileggono le sue scelte
    }
}
