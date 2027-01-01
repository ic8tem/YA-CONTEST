// YA-CONTEST — GPL-3.0-or-later
// File › Prepara il Cabrillo per l'invio: categoria e punteggio dichiarato, controlli (prima gli errori), indirizzo e scadenza, poi
// «Salva». Doppio clic su una segnalazione = corregge il QSO e ricontrolla. Gli errori non impediscono di salvare.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Export;

namespace YaContest.App;

public sealed class CabrilloWindow : Window
{
    readonly MainWindow _w;
    readonly AppServices _svc;
    readonly CategoryPanel _cat;
    readonly TextBlock _status = Ui.Text("", 12), _score = Ui.Text("", 15, true), _scoreNote = Ui.Text("", 12, false, "YaMuted"), _send = Ui.Text("", 12), _sendNote = Ui.Text("", 11, false, "YaMuted");
    readonly Button _open = new() { Content = "Apri", FontSize = 11, Padding = new Thickness(8, 1) };
    readonly ListBox _list = new() { MinHeight = 160 };
    string _url = "";

    static readonly IBrush ErrBrush = new SolidColorBrush(Color.Parse("#E5484D"));

    public CabrilloWindow(MainWindow w, AppServices svc)
    {
        _w = w; _svc = svc; _cat = new CategoryPanel(svc, Rebuild);
        Title = "Cabrillo per l'invio"; Width = 980; Height = 740; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        foreach (var t in new[] { _status, _scoreNote, _send, _sendNote }) t.TextWrapping = TextWrapping.Wrap;
        _open.Click += (_, _) => { try { _ = Launcher.LaunchUriAsync(new Uri(_url)); } catch (UriFormatException) { _w.Toast("Indirizzo non valido: " + _url); } };
        _list.DoubleTapped += (_, _) => { if (_list.SelectedItem is ListBoxItem { Tag: long id }) Edit(id); };

        var send = new DockPanel();
        DockPanel.SetDock(_open, Dock.Right); send.Children.Add(_open); send.Children.Add(_send);
        var head = new StackPanel { Spacing = 8 };
        head.Children.Add(Ui.Text("Categoria", 13, true)); head.Children.Add(_cat);
        head.Children.Add(_score); head.Children.Add(_scoreNote);
        head.Children.Add(send); head.Children.Add(_sendNote); head.Children.Add(_status);
        head.Children.Add(Ui.Text("Segnalazioni (doppio clic = correggi il QSO)", 12, true));

        var hdr = new Button { Content = "Dati e categoria…" }; hdr.Click += (_, _) => _w.OpenContestHeader(Rebuild);
        var again = new Button { Content = "Ricontrolla" }; again.Click += (_, _) => Rebuild();
        var save = new Button { Content = "Salva il Cabrillo…" }; save.Click += async (_, _) => await SaveAsync();
        var close = new Button { Content = "Chiudi", IsCancel = true }; close.Click += (_, _) => Close();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        foreach (var b in new[] { hdr, again, save, _w.SubmittedButton(), close }) btns.Children.Add(b);
        var dp = new DockPanel { Margin = new Thickness(16) };
        DockPanel.SetDock(head, Dock.Top); dp.Children.Add(head);
        DockPanel.SetDock(btns, Dock.Bottom); dp.Children.Add(btns);
        dp.Children.Add(_list);
        Content = dp;
        Opened += (_, _) => Rebuild();
    }

    void Edit(long id)
    {
        if (_w.Session is not { } s || _w.Refused()) return;
        if (s.Log.FirstOrDefault(q => q.Id == id) is not { } q) { _w.Toast("QSO non trovato nel log"); return; }
        _w.SelectQso(id);
        var d = new QsoEditDialog(q, s);
        _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            if (!d.Changed) return;
            if (s.Log.FirstOrDefault(x => x.Id == id) is { } now) _svc.OnQsoUpdated(now);
            Rebuild();
        }));
    }

    /// <summary>Si salva sempre il log di adesso, anche se è cambiato da quando la finestra è aperta.</summary>
    async Task SaveAsync()
    {
        try
        {
            if (Prepare() is not { } p || !await _svc.SaveCabrilloAsync(p, StorageProvider)) return;
            _status.Text = $"Cabrillo salvato con punteggio dichiarato {p.ClaimedScore:N0}." + (p.Submission is { Address.Length: > 0 } ? " Ora mandalo all'indirizzo qui sopra." : "");
        }
        catch (Exception ex) { Diagnostics.Write("Cabrillo", ex); _status.Text = "Salvataggio non riuscito: " + ErrorText.Of(ex); }
    }

    /// <summary>Rifà il Cabrillo dal log attuale e lo ricontrolla.</summary>
    public void Rebuild() => Prepare();

    CabrilloPackage? Prepare()
    {
        CabrilloPackage? p;
        try { p = _w.Session is { Def.IsStationLog: false } ? _svc.BuildCabrillo() : null; }
        catch (Exception ex) { Diagnostics.Write("Cabrillo", ex); _status.Text = "Preparazione non riuscita: " + ErrorText.Of(ex); return null; }
        if (p == null) { _status.Text = "Nessun contest aperto."; return null; }
        Title = "Cabrillo per l'invio — " + p.Title;

        _cat.Show(p.Report);
        if (p.Report == null) _cat.Children.Add(Ui.Text($"{p.Category} — controllo della categoria spento (si accende in Dati e categoria)", 12));
        _score.Text = $"Punteggio dichiarato: {p.ClaimedScore:N0}";
        _scoreNote.Text = p.ClaimedScore == p.LogScore ? "" : $"È quello della tua categoria: con tutto il log sarebbe {p.LogScore:N0}. Se cambi categoria qui sopra cambia anche il punteggio scritto nel file.";
        _scoreNote.IsVisible = _scoreNote.Text.Length > 0;

        var sub = p.Submission;
        _url = sub == null || sub.Address.Length == 0 ? p.RulesUrl : sub.Address;
        if (_url.Contains('@') && !_url.Contains("://")) _url = "mailto:" + _url; else if (_url.Length > 0 && !_url.Contains("://")) _url = "https://" + _url;
        _open.IsVisible = Uri.TryCreate(_url, UriKind.Absolute, out var u) && u.Scheme is "http" or "https" or "mailto" && !_url.Contains(' ');
        bool late = p.DeadlineUtc < DateTime.UtcNow;
        _send.Text = (sub is { Address.Length: > 0 } ? $"Dove si manda: {sub.Address}" : "Dove si manda: la definizione del contest non lo dice, guarda il regolamento.")
            + (p.DeadlineUtc is DateTime d ? $"   Scadenza: {d:dd/MM/yyyy HH:mm} UTC" + (late ? " — PASSATA" : "") : sub?.DeadlineDays is int n ? $"   Scadenza: {n} giorni dalla fine del contest" : "   Scadenza: non indicata");
        if (late) _send.Foreground = ErrBrush; else _send.Res(TextBlock.ForegroundProperty, "YaText");
        _sendNote.Text = (p.DeadlineUtc != null ? "Scadenza calcolata dal regolamento: controllala sul sito del contest. " : "") + (sub?.Notes ?? "");
        _sendNote.IsVisible = _sendNote.Text.Trim().Length > 0;

        int e = p.Findings.Count(x => x.Severity == EdiSeverity.Error), a = p.Findings.Count(x => x.Severity == EdiSeverity.Warning);
        _status.Text = e == 0 && a == 0 ? "Nessun problema trovato: pronto per l'invio." : $"{e} errori e {a} avvisi da guardare prima dell'invio. Il file si può salvare comunque.";
        _list.ItemsSource = p.Findings.Count == 0 ? new List<ListBoxItem> { new() { Content = Ui.Text("Nessun problema trovato.", 13), IsEnabled = false } } : p.Findings.Select(Item).ToList();
        return p;
    }

    static ListBoxItem Item(EdiFinding f)
    {
        var sev = Ui.Text(f.SeverityText, 12, f.Severity == EdiSeverity.Error, f.Severity == EdiSeverity.Warning ? "YaMult" : f.Severity == EdiSeverity.Info ? "YaMuted" : "YaText");
        if (f.Severity == EdiSeverity.Error) sev.Foreground = ErrBrush;
        sev.Width = 64;
        var line = new DockPanel();
        void Left(TextBlock t, double width) { t.Width = width; DockPanel.SetDock(t, Dock.Left); line.Children.Add(t); }
        Left(sev, 64);
        if (f.QsoId != null)
        {
            Left(Ui.Text(f.Time is DateTime t ? t.ToString("dd/MM HH:mm") : "", 12, false, "YaText", mono: true), 92);
            Left(Ui.Text(f.Band, 12, false, "YaText", mono: true), 52);
            Left(Ui.Text(f.Call, 12, true, "YaText", mono: true), 110);
        }
        var msg = Ui.Text(f.Message, 12); msg.TextWrapping = TextWrapping.Wrap; line.Children.Add(msg);
        var it = new ListBoxItem { Content = line, Padding = new Thickness(8, 2) };
        if (f.QsoId is long id) { it.Tag = id; ToolTip.SetTip(it, "Doppio clic: correggi il QSO"); }
        return it;
    }
}
