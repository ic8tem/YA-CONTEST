// YA-CONTEST — GPL-3.0-or-later
// Riquadro "Sked" del modulo VHF: gli sked riconosciuti nella chat ON4KST (e quelli scritti a mano) con ora UTC,
// frequenza, banda, modo e stato; avviso qualche minuto prima e all'ora (striscia che resta finché non si risponde, qui e
// nel principale; suono facoltativo); doppio clic o «Vai» = QSY, nominativo nel campo e rotore (Maiusc = percorso lungo).
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf;

public sealed class SkedPanel : DockPanel
{
    static readonly IBrush Text = new SolidColorBrush(Color.Parse("#E6EDF3")), Muted = new SolidColorBrush(Color.Parse("#7D8896"));
    static readonly IBrush Confirmed = new SolidColorBrush(Color.Parse("#4BD97A")), Proposed = new SolidColorBrush(Color.Parse("#FFD54F"));
    static readonly IBrush SoonBg = new SolidColorBrush(Color.Parse("#7A4A12")), NowBg = new SolidColorBrush(Color.Parse("#5B2A86"));
    static readonly FontFamily Mono = new("Cascadia Mono, Consolas, DejaVu Sans Mono, monospace");

    readonly VhfSettings _s;
    readonly Func<string, string> _locOf;
    readonly Action<Sked, bool> _go;
    readonly ObservableCollection<Control> _rows = new();
    readonly Dictionary<string, (Border B, TextBlock T)> _byId = new();
    readonly ListBox _list = new() { Background = Brushes.Transparent, SelectionMode = SelectionMode.Single };
    string _path = "";
    KeyModifiers _mods;

    /// <summary>Le impostazioni sono cambiate altrove (procedura guidata).</summary>
    public Action SyncSettings { get; }
    public SkedBook Book { get; private set; } = new();
    /// <summary>Uno sked è stato aggiunto o è cambiato (per il titolo/stato della finestra).</summary>
    public event Action? Changed;

    public SkedPanel(VhfSettings s, Func<string, string> locatorOf, Action<Sked, bool> go)
    {
        _s = s; _locOf = locatorOf; _go = go;
        _list.ItemsSource = _rows;
        // righe fitte: l'elenco sta sotto gli utenti
        _list.Styles.Add(new Style(x => x.OfType<ListBoxItem>())
        {
            Setters = { new Setter(ListBoxItem.PaddingProperty, new Thickness(4, 1)), new Setter(MinHeightProperty, 0.0) },
        });

        var title = new TextBlock { Text = "Sked (dalla chat ON4KST e a mano)", FontWeight = FontWeight.SemiBold, FontSize = 12, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) };
        var goBtn = new Button { Content = "Vai" };
        ToolTip.SetTip(goBtn, "QSY sulla frequenza dello sked, nominativo e locatore nel campo di YA-CONTEST e rotore verso la stazione.\nMaiusc+clic: percorso lungo. Anche doppio clic sulla riga.");
        var add = new Button { Content = "Nuovo…" }; var edit = new Button { Content = "Modifica…" }; var del = new Button { Content = "Elimina" };
        var rot = new CheckBox { Content = "Gira il rotore", IsChecked = s.SkedRotate };
        var snd = new CheckBox { Content = "Suono", IsChecked = s.SkedSound };
        ToolTip.SetTip(rot, "Al clic su «Vai» YA-CONTEST gira anche il rotore verso il locatore (se un rotore è configurato)");
        SyncSettings = () => { rot.IsChecked = _s.SkedRotate; snd.IsChecked = _s.SkedSound; };
        ToolTip.SetTip(snd, "Suono di sistema quando arriva l'avviso di uno sked");
        rot.IsCheckedChanged += (_, _) => { _s.SkedRotate = rot.IsChecked == true; _s.Save(); };
        snd.IsCheckedChanged += (_, _) => { _s.SkedSound = snd.IsChecked == true; _s.Save(); };
        goBtn.AddHandler(PointerPressedEvent, (_, e) => _mods = e.KeyModifiers, RoutingStrategies.Tunnel, true);
        _list.AddHandler(PointerPressedEvent, (_, e) => _mods = e.KeyModifiers, RoutingStrategies.Tunnel, true);
        goBtn.Click += (_, _) => { GoSelected(_mods.HasFlag(KeyModifiers.Shift)); _mods = KeyModifiers.None; };
        _list.DoubleTapped += (_, _) => GoSelected(_mods.HasFlag(KeyModifiers.Shift));
        _list.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { GoSelected(e.KeyModifiers.HasFlag(KeyModifiers.Shift)); e.Handled = true; }
            else if (e.Key == Key.Delete) { DeleteSelected(); e.Handled = true; }
        };
        add.Click += async (_, _) => await EditAsync(null);
        edit.Click += async (_, _) => { if (Selected() is { } k) await EditAsync(k); };
        del.Click += (_, _) => DeleteSelected();

        var menu = new ContextMenu();
        MenuItem Mi(string h, Action a) { var m = new MenuItem { Header = h }; m.Click += (_, _) => a(); return m; }
        menu.Items.Add(Mi("Vai", () => GoSelected(false)));
        menu.Items.Add(Mi("Vai (percorso lungo)", () => GoSelected(true)));
        menu.Items.Add(new Separator());
        foreach (var st in Enum.GetValues<SkedStatus>())
            menu.Items.Add(Mi("Segna " + Sked.StatusText(st), () => SetStatus(st)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Mi("Modifica…", async () => { if (Selected() is { } k) await EditAsync(k); }));
        menu.Items.Add(Mi("Elimina", DeleteSelected));
        _list.ContextMenu = menu;

        var bar = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 6, 8, 4) };
        foreach (var c in new Control[] { title, goBtn, add, edit, del, rot, snd }) { c.Margin = new Thickness(0, 0, 6, 2); bar.Children.Add(c); }
        var head = new TextBlock { FontFamily = Mono, Foreground = Muted, Margin = new Thickness(8, 0, 8, 2), Text = Row("UTC", "Stazione", "Loc", "MHz", "Banda", "Modo", "Stato", "") };
        SetDock(bar, Dock.Top); Children.Add(bar);
        SetDock(head, Dock.Top); Children.Add(head);
        Children.Add(_list);
        Render();
    }

    static string Row(string utc, string call, string loc, string mhz, string band, string mode, string st, string cd) =>
        $"{utc,-5} {Lang.T(call, 9),-9} {loc,-6} {mhz,9} {Lang.T(band, 5),-5} {Lang.T(mode, 6),-6} {Lang.T(st, 10),-10} {cd}";

    /// <summary>Apre l'elenco della sessione (un file per log di YA-CONTEST).</summary>
    public void Load(string path)
    {
        if (path == _path) return;
        _path = path;
        Book = SkedBook.Load(path);
        foreach (var s in Book.Items.Where(x => x.Alerting && DateTime.UtcNow - x.TimeUtc > TimeSpan.FromHours(1))) s.Alerting = false;   // avvisi di ieri
        _rows.Clear(); _byId.Clear();
        Render();
    }

    void Save() { if (_path.Length > 0) Book.Save(_path); Changed?.Invoke(); }

    /// <summary>Messaggio della chat: proposta, conferma o QSO fatto con la stazione.</summary>
    public void OnChat(KstChat c, string myCall, IReadOnlyList<Band>? bands, string currentBand)
    {
        if (myCall.Length < 3) return;
        var now = DateTime.UtcNow;
        if ((now - c.TimeUtc).TotalMinutes > 30) return;   // storico vecchio: niente sked
        var h = SkedParser.Parse(c.Call, c.To, c.Text, myCall, c.TimeUtc, bands is { Count: > 0 } ? bands : null, currentBand);
        if (h == null) return;
        var s = Book.Apply(h, now, _locOf(h.Call));
        if (s == null) return;
        Save(); Render();
    }

    /// <summary>Sked aggiunto da un'altra parte del modulo (aiuto multibanda): non doppio se ce n'è già uno aperto sulla stessa banda.</summary>
    public bool AddManual(Sked s)
    {
        if (Book.Items.Any(x => x.Open && MainLink.Base(x.Call) == MainLink.Base(s.Call) && x.Band == s.Band)) return false;
        s.Manual = true; s.UpdatedUtc = DateTime.UtcNow;
        Book.Items.Add(s); Save(); Render();
        return true;
    }

    /// <summary>QSO registrato in YA-CONTEST: lo sked con la stazione su quella banda è fatto.</summary>
    public void OnQso(string call, string band)
    {
        if (Book.MarkWorked(call, band, DateTime.UtcNow).Count > 0) { Save(); Render(); }
    }

    /// <summary>Log corretto in YA-CONTEST: gli sked chiusi da un QSO che non c'è più si riaprono, quelli di un QSO nuovo sono fatti.</summary>
    public void OnLogChanged(IEnumerable<(string Call, string Band)> added, IEnumerable<(string Call, string Band)> removed)
    {
        var now = DateTime.UtcNow; int n = 0;
        foreach (var (c, b) in removed) n += Book.Reopen(c, b, now);
        foreach (var (c, b) in added) n += Book.MarkWorked(c, b, now).Count;
        if (n > 0) { Save(); Render(); }
    }

    /// <summary>Risposta all'avviso di uno sked: l'elenco è cambiato, si salva.</summary>
    public void Answered() { Save(); Render(); }

    internal Action Sound = Beep;

    /// <summary>Ogni secondo: avvisi, scadenze, conto alla rovescia.</summary>
    public void Tick()
    {
        var now = DateTime.UtcNow;
        var alerts = Book.Tick(now, out var changed, _s.SkedLeadMinutes, _s.SkedRescue);
        if (_s.SkedAlert && alerts.Count > 0)
        {
            _list.SelectedItem = null;   // «Vai» prende quello che avvisa, non la riga scelta chissà quando
            if (_s.SkedSound) Sound();
        }
        if (!_s.SkedAlert) foreach (var s in Book.Items) s.Alerting = false;
        if (changed) Save();
        Render();
    }

    static string Mhz(double khz) => (khz / 1000).ToString("0.000", CultureInfo.InvariantCulture);

    static string Countdown(Sked s, DateTime now)
    {
        if (!s.Open) return "";
        var d = s.TimeUtc - now;
        if (d.TotalSeconds <= 0) return d.TotalMinutes > -2 ? "ORA" : $"da {(int)-d.TotalMinutes} min";
        if (d.TotalHours >= 1) return $"fra {(int)d.TotalHours}h{d.Minutes:00}";
        return $"fra {(int)d.TotalMinutes}:{d.Seconds:00}";
    }

    void Render()
    {
        var now = DateTime.UtcNow;
        var sorted = Book.Sorted().ToList();
        var ids = sorted.Select(x => x.Id).ToList();
        if (!ids.SequenceEqual(_rows.Select(r => (string)r.Tag!)))
        {
            var sel = Selected()?.Id;
            foreach (var gone in _byId.Keys.Except(ids).ToList()) _byId.Remove(gone);
            _rows.Clear();
            foreach (var s in sorted)
            {
                if (!_byId.TryGetValue(s.Id, out var r))
                {
                    var tb = new TextBlock { FontFamily = Mono, FontSize = 13 };
                    r = (new Border { Child = tb, Tag = s.Id, Padding = new Thickness(4, 1), CornerRadius = new CornerRadius(3) }, tb);
                    _byId[s.Id] = r;
                }
                _rows.Add(r.B);
            }
            if (sel != null) _list.SelectedItem = _rows.FirstOrDefault(r => (string)r.Tag! == sel);
        }
        foreach (var s in sorted)
        {
            var (b, t) = _byId[s.Id];
            t.Text = Row(s.TimeUtc.ToString("HH:mm"), s.Call, s.Locator, Mhz(s.FreqKHz), s.Band, s.Mode, s.StateText, Countdown(s, now));
            t.Foreground = s.Status switch { SkedStatus.Confermato => Confirmed, SkedStatus.Proposto => Proposed, SkedStatus.Fatto => Muted, _ => Muted };
            t.TextDecorations = s.Status == SkedStatus.Scaduto ? TextDecorations.Strikethrough : null;
            var d = (s.TimeUtc - now).TotalSeconds;
            b.Background = !s.Open ? Brushes.Transparent : d <= 0 && d > -120 ? NowBg : s.Alerting || d > 0 && d <= 60 ? SoonBg : Brushes.Transparent;
            var tip = (s.Text.Length > 0 ? "Dalla chat: " + s.Text : "Inserito a mano") + (s.Invite ? "\nInvito tuo senza risposta: nessun avviso finché non risponde" : "") + $"\n{s.TimeUtc:dd/MM HH:mm} UTC · {s.FreqKHz:0.0} kHz";
            ToolTip.SetTip(b, tip);
        }
    }

    Sked? Selected() => _list.SelectedItem is Control { Tag: string id } ? Book.Items.FirstOrDefault(x => x.Id == id) : null;

    void GoSelected(bool longPath)
    {
        if (Book.Target(Selected(), DateTime.UtcNow) is { } s) _go(s, longPath);
    }

    void DeleteSelected()
    {
        if (Selected() is not { } s) return;
        Book.Items.Remove(s); Save(); Render();
    }

    void SetStatus(SkedStatus st)
    {
        if (Selected() is not { } s) return;
        s.Status = st; s.UpdatedUtc = DateTime.UtcNow; s.Cancelled = false; s.WasStatus = null; s.Alerting = false;
        if (st is SkedStatus.Proposto or SkedStatus.Confermato && DateTime.UtcNow > s.TimeUtc.AddMinutes(SkedBook.ExpireMinutes))
            s.TimeUtc = DateTime.UtcNow;   // riaperto dopo la scadenza: vale da adesso
        Save(); Render();
    }

    async Task EditAsync(Sked? s)
    {
        if (TopLevel.GetTopLevel(this) is not Window owner) return;
        var d = new SkedDialog(s, _locOf);
        var res = await d.ShowDialog<Sked?>(owner);
        if (res == null) return;
        if (s == null) Book.Items.Add(res);
        Save(); Render();
        _list.SelectedItem = _rows.FirstOrDefault(r => (string)r.Tag! == res.Id);
    }

    [DllImport("user32.dll")] static extern bool MessageBeep(uint type);

    /// <summary>Suono di sistema (Windows: avviso; macOS/Linux: suono del desktop se c'è, altrimenti niente).</summary>
    static void Beep()
    {
        try
        {
            if (OperatingSystem.IsWindows()) { MessageBeep(0x30); return; }
            var (exe, arg) = OperatingSystem.IsMacOS() ? ("afplay", "/System/Library/Sounds/Glass.aiff") : ("canberra-gtk-play", "-i bell");
            using var _ = Process.Start(new ProcessStartInfo(exe, arg) { UseShellExecute = false, CreateNoWindow = true });
        }
        catch { }
    }
}

/// <summary>Nuovo sked o modifica di uno esistente (ora in UTC, frequenza in MHz).</summary>
public sealed class SkedDialog : Window
{
    static readonly string[] Modes = { "", "CW", "SSB", "FM", "FT8", "FT4", "MSK144", "Q65", "JT65", "FSK441" };

    public SkedDialog(Sked? s, Func<string, string> locatorOf)
    {
        Title = s == null ? "Nuovo sked" : "Modifica sked"; Width = 420; SizeToContent = SizeToContent.Height; CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.Parse("#171E27"));
        var now = DateTime.UtcNow;
        TextBox T(string v) => new() { Text = v, MinWidth = 200 };
        var call = T(s?.Call ?? ""); var loc = T(s?.Locator ?? "");
        var time = T((s?.TimeUtc ?? now.AddMinutes(5)).ToString("HH:mm"));
        var freq = T(s != null ? (s.FreqKHz / 1000).ToString("0.000", CultureInfo.InvariantCulture) : "");
        freq.Watermark = "es. 144.360 oppure 144360";
        var mode = new ComboBox { ItemsSource = Modes.Select(m => m.Length == 0 ? "—" : m).ToList(), SelectedIndex = Math.Max(0, Array.IndexOf(Modes, s?.Mode ?? "")), MinWidth = 120 };
        var status = new ComboBox { ItemsSource = Enum.GetValues<SkedStatus>().Select(Sked.StatusText).ToList(), SelectedIndex = (int)(s?.Status ?? SkedStatus.Confermato), MinWidth = 120 };
        var err = new TextBlock { Foreground = Brushes.OrangeRed, TextWrapping = TextWrapping.Wrap };
        call.LostFocus += (_, _) => { if ((loc.Text ?? "").Trim().Length == 0 && locatorOf((call.Text ?? "").Trim().ToUpperInvariant()) is { Length: > 0 } l) loc.Text = l; };

        var ok = new Button { Content = "OK", IsDefault = true }; var cancel = new Button { Content = "Annulla", IsCancel = true };
        ok.Click += (_, _) =>
        {
            var c = (call.Text ?? "").Trim().ToUpperInvariant();
            var l = (loc.Text ?? "").Trim().ToUpperInvariant();
            if (c.Length < 3) { err.Text = "Scrivi il nominativo."; return; }
            if (l.Length > 0 && !YaContest.Core.Geo.Locator.IsValid(l)) { err.Text = "Locatore non valido."; return; }
            if (ParseTime(time.Text ?? "", DateTime.UtcNow) is not DateTime t) { err.Text = "Ora UTC non valida (hh:mm)."; return; }
            if (ParseKHz(freq.Text ?? "") is not double khz || Band.FromKHz(khz) is not { } band) { err.Text = "Frequenza non valida (MHz, es. 144.360)."; return; }
            var r = s ?? new Sked { Manual = true };
            if (r.TimeUtc != t) r.ResetAlerts();
            r.Manual = true;   // toccato a mano: avvisa anche se era solo un mio invito
            r.Call = c; r.Locator = l; r.TimeUtc = t; r.FreqKHz = khz; r.Band = band.Name;
            r.Mode = Modes[Math.Max(0, mode.SelectedIndex)]; r.Status = (SkedStatus)Math.Max(0, status.SelectedIndex); r.UpdatedUtc = DateTime.UtcNow;
            Close(r);
        };
        cancel.Click += (_, _) => Close(null);
        Opened += (_, _) => { call.Focus(); call.SelectAll(); };
        Control L(string label, Control c) => new DockPanel { Children = { new TextBlock { Text = label, Width = 140, VerticalAlignment = VerticalAlignment.Center }, c } };
        Content = new StackPanel
        {
            Margin = new Thickness(16), Spacing = 8,
            Children =
            {
                L("Nominativo", call), L("Locatore", loc), L("Ora UTC (hh:mm)", time), L("Frequenza (MHz)", freq), L("Modo", mode), L("Stato", status), err,
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { ok, cancel } },
            }
        };
    }

    /// <summary>"21:30", "2130", "21.30": un'ora già passata da più di 2 ore vale per domani.</summary>
    internal static DateTime? ParseTime(string text, DateTime nowUtc)
    {
        var d = new string(text.Where(char.IsDigit).ToArray());
        if (d.Length is < 3 or > 4 || !int.TryParse(d[..^2], out var h) || !int.TryParse(d[^2..], out var m) || h > 23 || m > 59) return null;
        var t = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, h, m, 0, DateTimeKind.Utc);
        return t < nowUtc.AddHours(-2) ? t.AddDays(1) : t;
    }

    /// <summary>Frequenza in kHz da "144.360", "144,36", "1296" (MHz) o "144360" (kHz, cinque cifre o più senza decimali).</summary>
    internal static double? ParseKHz(string text)
    {
        text = text.Trim().Replace(',', '.');
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) || v <= 0) return null;
        return Math.Round(text.Contains('.') || v < 50000 ? v * 1000 : v, 1);
    }
}
