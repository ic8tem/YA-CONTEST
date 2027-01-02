// YA-CONTEST — GPL-3.0-or-later
// Striscia gialla con gli avvisi del modulo VHF, uguale nei due programmi: sked vicini (Vai, Aspetta, chiudi), messaggi scritti a me
// nella chat ON4KST (Rispondi), chat caduta, sked troppo vicini o andati a vuoto, riflesso di un aereo in arrivo (preparano il messaggio). Resta finché non si risponde, non toglie la tastiera e non copre niente (il resto si
// sposta). Dalla tastiera, sulla prima riga: Alt+O (Vai / Rispondi), Alt+P (Aspetta), Alt+X (chiudi).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Net;

namespace YaContest.Panadapter;

public sealed class AlertStrip : Border
{
    List<VhfLinkAlert> _items = new();
    readonly StackPanel _rows = new() { Spacing = 2, Margin = new Thickness(0, 0, 14, 0) };   // a destra il posto della barra di scorrimento
    readonly List<TextBlock> _texts = new();

    /// <summary>«Vai» su uno sked: la riga resta finché il comando non è riuscito.</summary>
    public event Action<VhfLinkAlert>? Go;
    /// <summary>Apre nel modulo la risposta, o il messaggio per spostare o riprovare uno sked. Non manda niente.</summary>
    public event Action<VhfLinkAlert>? Reply;
    public event Action<VhfLinkAlert, int>? Wait;
    public event Action<VhfLinkAlert>? Closed;

    public AlertStrip()
    {
        // tema chiaro qui dentro: sul giallo le scritte chiare dei pulsanti non si leggono
        Child = new ThemeVariantScope { RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light, Child = new ScrollViewer { Content = _rows, MaxHeight = 130, Margin = new Thickness(12, 4, 2, 4) } };
        Background = new SolidColorBrush(Color.Parse("#FFC107"));
        IsVisible = false;
        DockPanel.SetDock(this, Dock.Top);
    }

    /// <summary>Elenco degli avvisi aperti (vuoto = striscia nascosta).</summary>
    public void Show(IEnumerable<VhfLinkAlert> items)
    {
        _items = items.Take(VhfLinkAlerts.Max).ToList();
        _rows.Children.Clear(); _texts.Clear();
        foreach (var a in _items) AddRow(a, a == _items[0]);
        IsVisible = _items.Count > 0;
        Refresh();
    }

    void AddRow(VhfLinkAlert a, bool first)
    {
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(12, 0, 0, 0) };
        void B(string text, Action act, string tip)
        {
            var b = new Button { Content = text, FontSize = 12, Padding = new Thickness(10, 2), Focusable = false };
            ToolTip.SetTip(b, tip); b.Click += (_, _) => act(); btns.Children.Add(b);
        }
        if (a.Kind == VhfLinkAlert.Sked)
        {
            B(first ? "Vai (Alt+O)" : "Vai", () => Go?.Invoke(a), a.Rotate ? "QSY, modo, nominativo e locatore nei campi, rotore" : "QSY, modo, nominativo e locatore nei campi");
            foreach (var m in VhfAlerts.WaitMinutes)
                B(m == VhfAlerts.WaitMinutes[0] ? $"Aspetta {m} min" : first && m == VhfAlerts.KeyWait ? $"{m} min (Alt+P)" : $"{m} min", () => Wait?.Invoke(a, m), "Toglie l'avviso e lo ripete dopo questi minuti");
        }
        if (a.Retry) B("Riprova…", () => Reply?.Invoke(a), "Prepara nella chat il messaggio per riprovare: lo rileggi e lo mandi tu");
        if (a.Kind == VhfLinkAlert.Clash) B(first ? "Sposta " + a.Call + "… (Alt+O)" : "Sposta " + a.Call + "…", () => Reply?.Invoke(a), "Prepara nella chat il messaggio per spostare lo sked: lo rileggi e lo mandi tu");
        if (a.Kind == VhfLinkAlert.Message) B(first ? "Rispondi (Alt+O)" : "Rispondi", () => Reply?.Invoke(a), "Apre la risposta nel modulo VHF, senza mandarla");
        if (a.Kind == VhfLinkAlert.Plane) B(first ? "Scrivi in chat… (Alt+O)" : "Scrivi in chat…", () => Reply?.Invoke(a), "Prepara nella chat il messaggio con l'ora e l'aereo: lo rileggi e lo mandi tu. L'antenna e la radio non si muovono");
        B(first ? "✕ (Alt+X)" : "✕", () => Closed?.Invoke(a), a.Kind == VhfLinkAlert.Sked ? "Chiude questo avviso: quello all'ora dello sked arriva lo stesso" : "Chiude l'avviso");
        var t = new TextBlock { Foreground = Brushes.Black, FontSize = 13, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        // un messaggio si apre anche con un clic sulla riga
        if (a.Kind == VhfLinkAlert.Message) { t.Background = Brushes.Transparent; t.Cursor = new Cursor(StandardCursorType.Hand); t.PointerPressed += (_, _) => Reply?.Invoke(a); }
        _texts.Add(t);
        _rows.Children.Add(new AlertRow { Children = { t, btns } });
    }

    /// <summary>Scritta a sinistra e pulsanti a destra; se la finestra è stretta i pulsanti vanno sotto, così la scritta non si riduce a una colonna.</summary>
    sealed class AlertRow : Panel
    {
        const double MinText = 420;

        protected override Size MeasureOverride(Size available)
        {
            Control text = Children[0], btns = Children[1];
            btns.Measure(Size.Infinity); text.Measure(Size.Infinity);
            if (double.IsInfinity(available.Width)) return new Size(text.DesiredSize.Width + btns.DesiredSize.Width, Math.Max(text.DesiredSize.Height, btns.DesiredSize.Height));
            double free = available.Width - btns.DesiredSize.Width;
            bool below = text.DesiredSize.Width > free && free < MinText;
            text.Measure(new Size(below ? available.Width : free, double.PositiveInfinity));
            return new Size(available.Width, below ? text.DesiredSize.Height + btns.DesiredSize.Height : Math.Max(text.DesiredSize.Height, btns.DesiredSize.Height));
        }

        protected override Size ArrangeOverride(Size final)
        {
            Control text = Children[0], btns = Children[1];
            Size b = btns.DesiredSize, t = text.DesiredSize;
            bool below = final.Height > Math.Max(t.Height, b.Height) + 1;
            text.Arrange(new Rect(0, below ? 0 : (final.Height - t.Height) / 2, below ? final.Width : Math.Max(0, final.Width - b.Width), t.Height));
            btns.Arrange(new Rect(Math.Max(0, final.Width - b.Width), below ? t.Height : (final.Height - b.Height) / 2, b.Width, b.Height));
            return final;
        }
    }

    readonly List<string> _lines = new();

    /// <summary>Ogni secondo: i minuti che mancano.</summary>
    public void Refresh()
    {
        while (_lines.Count < _texts.Count) _lines.Add("");
        for (int i = 0; i < _texts.Count; i++)
        {
            var line = _items[i].Line(DateTime.UtcNow);
            if (_texts[i].Text?.Length > 0 && _lines[i] == line) continue;   // il testo mostrato può essere tradotto: si confronta l'originale
            _lines[i] = line; _texts[i].Text = line;
        }
    }

    /// <summary>La riga va via subito, prima che arrivi l'elenco nuovo.</summary>
    public void Drop(VhfLinkAlert a) => Show(_items.Where(x => x.Id != a.Id).ToList());

    /// <summary>Alt+O, Alt+P e Alt+X, solo con un avviso a video (Alt+V è del rapporto ricevuto: radio e antenna non si muovono con quello).</summary>
    public bool HandleKey(KeyEventArgs e)
    {
        if (e.KeyModifiers != KeyModifiers.Alt || _items.FirstOrDefault() is not { } a) return false;
        if (e.Key == Key.O && a.Kind != VhfLinkAlert.ChatLost) { if (a.Kind == VhfLinkAlert.Sked) Go?.Invoke(a); else Reply?.Invoke(a); return true; }
        if (e.Key == Key.X) { Closed?.Invoke(a); return true; }
        if (e.Key == Key.P && a.Kind == VhfLinkAlert.Sked) { Wait?.Invoke(a, VhfAlerts.KeyWait); return true; }
        return false;
    }
}
