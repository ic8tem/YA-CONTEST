// YA-CONTEST — GPL-3.0-or-later
// «Controlla i messaggi»: a ogni contest nuovo, dopo i dati di base, i messaggi dei modi del contest come sono scritti e
// come verranno trasmessi. Si correggono qui; niente va in onda.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class MacroCheckWindow : Window
{
    readonly Settings _s;
    readonly bool _askLoc, _number;
    readonly Func<Mode, string, string> _expand;
    readonly Func<Mode, string> _exchange;
    readonly Dictionary<string, TextBox> _t = new();
    readonly Dictionary<string, MessagePick> _was = new();   // com'era ogni messaggio, e da quale serie viene
    readonly CheckBox _only = new() { Content = "Le correzioni valgono solo per questo contest" };

    /// <summary>La serie da aprire in «Tutte le macro…».</summary>
    public MessageSource Target => _only.IsChecked == true ? MessageSource.Contest : MessageSource.General;
    readonly List<(string Group, Func<MacroProblem> Look)> _checks = new();
    readonly List<TabItem> _tabs = new();
    readonly TextBlock _sum = Ui.Text("", 13, true);

    /// <summary>Si è chiesta la finestra completa delle macro; il gruppo è quello della linguetta aperta.</summary>
    public string? WantAll { get; private set; }

    /// <param name="modes">Gruppi del contest: CW, SSB, RTTY.</param>
    /// <param name="askLoc">Contest col locatore, con «Manca un pezzo» acceso: anche il messaggio «LOC?» dell'ESM.</param>
    /// <param name="number">In fonia il contest manda un progressivo.</param>
    /// <param name="expand">Il messaggio come va in onda, con un nominativo di esempio e il numero 1.</param>
    public MacroCheckWindow(Settings s, string contest, IReadOnlyList<string> modes, string current, bool askLoc, Func<Mode, string, string> expand, Func<Mode, string> exchange, bool number = true)
    {
        _s = s; _askLoc = askLoc; _number = number; _expand = expand; _exchange = exchange;
        Title = "Controlla i messaggi"; Width = 900; Height = 700; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var head = new StackPanel { Spacing = 4, Margin = new Thickness(16, 14, 16, 4) };
        head.Children.Add(Ui.Text(contest, 16, true));
        var hint = Ui.Text("A destra il messaggio come andrà in onda, con DL1ABC come esempio. Qui non si trasmette niente.", 12, false, "YaMuted"); hint.TextWrapping = TextWrapping.Wrap;
        head.Children.Add(hint); _sum.TextWrapping = TextWrapping.Wrap; head.Children.Add(_sum);
        // acceso da solo se il contest ha già messaggi suoi
        _only.IsVisible = s.InUse.Contest.Length > 0 && s.Messages.ContestsOn; _only.IsChecked = s.Messages.Contest(s.InUse.Contest) != null;
        ToolTip.SetTip(_only, "Spento: si corregge il messaggio dov'è scritto, e vale anche negli altri contest");
        head.Children.Add(_only);

        var tabs = new TabControl { Margin = new Thickness(8, 0) };
        foreach (var g in modes)
        {
            var it = new TabItem { Header = new TextBlock { Text = g, FontSize = 14 }, Tag = g, Content = new ScrollViewer { Content = g == "SSB" ? VoicePage() : TextPage(g) } };
            tabs.Items.Add(it); _tabs.Add(it); if (g == current) tabs.SelectedItem = it;
        }

        var ok = new Button { Content = "Vanno bene, comincia", IsDefault = true };
        ok.Click += (_, _) => { Save(); Close(); };
        var all = new Button { Content = "Tutte le macro…" };
        ToolTip.SetTip(all, "Anche S&P, volume, filtro e compressore della voce");
        all.Click += (_, _) => { Save(); WantAll = (tabs.SelectedItem as TabItem)?.Tag as string ?? current; Close(); };
        var later = new Button { Content = "Chiudi senza cambiare", IsCancel = true }; later.Click += (_, _) => Close();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16, 10, 16, 14) };
        btns.Children.Add(later); btns.Children.Add(all); btns.Children.Add(ok);

        var dp = new DockPanel();
        DockPanel.SetDock(head, Dock.Top); dp.Children.Add(head);
        DockPanel.SetDock(btns, Dock.Bottom); dp.Children.Add(btns);
        dp.Children.Add(tabs); Content = dp;
        Closed += (_, _) => AppServices.StopPreview();
        Opened += (_, _) => ok.Focus();   // se va tutto bene basta Invio
        Recheck();
    }

    /// <summary>F1–F12, e in fondo «LOC?» (messaggio interno, senza tasto) dove serve.</summary>
    IEnumerable<(int Key, int Row)> Keys() => Enumerable.Range(1, 12).Select(i => (i, i)).Concat(_askLoc ? new[] { (EsmFlow.LocKey, 13) } : Array.Empty<(int, int)>());
    const string LocHint = "Con ESM, mentre chiami CQ, Invio lo manda quando manca solo il locatore";

    static Control KeyName(int key)
    {
        var t = Ui.Text(key == EsmFlow.LocKey ? "ESM" : $"F{key}", 13, true);
        if (key == EsmFlow.LocKey) ToolTip.SetTip(t, LocHint);
        return t;
    }

    static string Say(MacroProblem p) => p switch
    {
        MacroProblem.CqEmpty => "F1 è vuoto: il CQ non parte",
        MacroProblem.CqNoCall => "Manca il tuo nominativo: scrivi *",
        MacroProblem.ExchangeEmpty => "F2 è vuoto: lo scambio non parte",
        MacroProblem.ExchangeMissing => "Manca lo scambio: scrivi {EXCH}",
        MacroProblem.UnknownCommand => "Comando tra graffe non riconosciuto",
        MacroProblem.FileMissing => "Il file WAV non c'è più",
        MacroProblem.LettersMissing => "Mancano registrazioni di lettere o cifre: il messaggio non parte",
        MacroProblem.NumberNotSent => "Dice il progressivo, ma questo contest non lo manda: il messaggio non parte",
        _ => "",
    };

    static Grid Table(string columns)
    {
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions(columns), Margin = new Thickness(12, 8) };
        return g;
    }

    static void Put(Grid g, int row, int col, Control c)
    {
        while (g.RowDefinitions.Count <= row) g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        c.Margin = new Thickness(4, 2); c.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetRow(c, row); Grid.SetColumn(c, col); g.Children.Add(c);
    }

    Control TextPage(string group)
    {
        var mode = group == "CW" ? Mode.CW : Mode.RTTY;
        var g = Table("40,90,1.1*,1.3*");
        Put(g, 0, 2, Ui.Text("Come è scritto", 12, true)); Put(g, 0, 3, Ui.Text("Come va in onda", 12, true));
        foreach (var (i, row) in Keys())
        {
            int key = i; var id = $"{group}.F{i}";
            var was = _was[id] = _s.Pick(group, i, true);
            var tb = _t[id] = new TextBox { Text = was.Text, FontFamily = Ui.Mono };
            if (was.From != MessageSource.General) ToolTip.SetTip(tb, $"Messaggio {_s.SourceName(was.From)}");
            var air = Ui.Text("", 14); air.FontFamily = Ui.Mono; air.TextWrapping = TextWrapping.Wrap;
            var why = Ui.Text("", 12, true, "YaMult1"); why.TextWrapping = TextWrapping.Wrap;
            var cell = new StackPanel(); cell.Children.Add(air); cell.Children.Add(why);
            Put(g, row, 0, KeyName(i)); Put(g, row, 1, Ui.Text(group == "RTTY" && i == 10 ? "QTC" : _s.VoiceFor(i)?.Label ?? "", 12, false, "YaMuted"));
            Put(g, row, 2, tb); Put(g, row, 3, cell);
            MacroProblem Look()
            {
                air.Text = _expand(mode, tb.Text ?? "").Replace("{CR}", " ").Trim();
                // {SPOT}, {WIPE} e {LOG} da soli fanno qualcosa nel programma, ma non si sente niente
                if (air.Text.Length == 0 && !string.IsNullOrWhiteSpace(tb.Text)) air.Text = "—";
                if (key == EsmFlow.LocKey && air.Text.Length == 0) air.Text = "vuoto: al suo posto parte AGN";
                var p = MacroCheck.Text(key, tb.Text, _s.Station.Call, _exchange(mode));
                why.Text = Say(p); why.IsVisible = p != MacroProblem.None; return p;
            }
            _checks.Add((group, Look)); tb.TextChanged += (_, _) => Recheck();
        }
        var sp = new StackPanel(); sp.Children.Add(g);
        int own = Enumerable.Range(1, 12).Count(i => _s.Pick(group, i, false).IsSp);
        var note = Ui.Text("* = mio nominativo · ! = suo nominativo · # = progressivo · {EXCH} = scambio · {LOG} = registra il QSO", 11, false, "YaMuted");
        note.Margin = new Thickness(16, 2); note.TextWrapping = TextWrapping.Wrap; sp.Children.Add(note);
        if (own > 0) { var n = Ui.Text($"In S&P hai {own} messaggi diversi da questi: li vedi in «Tutte le macro…».", 12); n.Margin = new Thickness(16, 2); n.TextWrapping = TextWrapping.Wrap; sp.Children.Add(n); }
        return sp;
    }

    /// <summary>La lettera si sente: c'è nella voce di tutti, o l'operatore ha registrato tutte quelle che servono (le cifre per il numero, tutte per un nominativo).</summary>
    bool HasLetter(char c)
    {
        static bool In(string dir, char x) => File.Exists(Path.Combine(dir, YaContest.Core.Audio.VoiceLetters.FileName(x)));
        return In(AppServices.VoiceDir, c) || (_s.StationVoiceNow?.LetterFolders ?? new List<string> { _s.VoiceFolderNow })
            .Any(own => own.Length > 0 && YaContest.Core.Audio.VoiceLetters.All.Where(x => !char.IsDigit(c) || char.IsDigit(x)).All(x => In(own, x)));
    }

    Control VoicePage()
    {
        var g = Table("40,110,1.4*,Auto,1.2*");
        Put(g, 0, 2, Ui.Text("File WAV", 12, true));
        int none = 0;
        foreach (var (i, row) in Keys())
        {
            var v = _s.VoiceFor(i) ?? new VoiceMessage();
            var (file, other) = _s.VoiceFileOf(i);   // con la voce di chi opera, se c'è
            Put(g, row, 0, KeyName(i)); Put(g, row, 1, Ui.Text(v.Label, 12));
            var name = Ui.Text(file.Length > 0 ? Path.GetFileName(file) : v.Composed ? "voce composta" : i == EsmFlow.LocKey ? "— (lo chiedi tu a voce)" : "—", 13, false, file.Length > 0 || v.Composed ? "YaText" : "YaMuted");
            name.TextTrimming = TextTrimming.CharacterEllipsis; Put(g, row, 2, name);
            var p = MacroCheck.Voice(file, f => File.Exists(Settings.WavFile(f)));
            bool whole = p == MacroProblem.None;
            if (whole) p = MacroCheck.Spoken(_s.VoiceNumber ? v.Text : "", v.Composed, _number, HasLetter);
            if (_s.VoiceNumber && YaContest.Core.Audio.SpokenNumber.Has(v.Text)) name.Text = (name.Text is "—" or null ? "" : name.Text + " + ") + "progressivo";
            if (file.Length > 0 && whole)
            {
                var play = new Button { Content = "▶" };
                ToolTip.SetTip(play, "Ascolto di prova sulla scheda audio predefinita, senza PTT");
                play.Click += (_, _) => { try { AppServices.PreviewVoice(file, _s.VoiceVolume, _s.VoiceFilter, _s.VoiceCompDb); } catch (Exception ex) { ToolTip.SetTip(play, "Ascolto non riuscito: " + ex.Message); } };
                Put(g, row, 3, play);
            }
            if (i <= 12 && file.Length == 0 && !v.Composed) none++;
            if (other.Length > 0)
            {   // la voce di un'altra stazione: il tasto non parte
                var o = Ui.Text($"è la voce di {other}: non parte", 12, true, "YaMult1"); o.TextWrapping = TextWrapping.Wrap; Put(g, row, 4, o); _checks.Add(("SSB", () => MacroProblem.FileMissing)); continue;
            }
            if (p != MacroProblem.None) { var w = Ui.Text(Say(p), 12, true, "YaMult1"); w.TextWrapping = TextWrapping.Wrap; Put(g, row, 4, w); _checks.Add(("SSB", () => p)); }
        }
        var sp = new StackPanel(); sp.Children.Add(g);
        if (none == 12) { var n = Ui.Text("Nessun messaggio registrato: in fonia parli tu al microfono. I file si scelgono in «Tutte le macro…».", 12); n.Margin = new Thickness(16, 2); n.TextWrapping = TextWrapping.Wrap; sp.Children.Add(n); }
        return sp;
    }

    void Recheck()
    {
        var groups = _checks.Where(c => c.Look() != MacroProblem.None).Select(c => c.Group).ToList();   // tutti si riguardano: aggiornano anche la colonna a destra
        int bad = groups.Count;
        foreach (var it in _tabs)
            if (it.Header is TextBlock h && it.Tag is string g)
            {
                h.Text = groups.Contains(g) ? g + " ⚠" : g;
                h.Res(TextBlock.ForegroundProperty, groups.Contains(g) ? "YaMult1" : "YaText");
            }
        _sum.Text = bad == 0 ? "Nessun problema trovato. Controllali e premi Invio." : bad == 1 ? "C'è un messaggio da controllare." : $"Ci sono {bad} messaggi da controllare.";
        _sum.Res(TextBlock.ForegroundProperty, bad == 0 ? "YaText" : "YaMult1");
    }

    void Save()
    {
        bool changed = false;
        foreach (var (k, t) in _t) { var v = t.Text ?? ""; if (v != _was[k].Text) { _s.SetText(_only.IsChecked == true ? MessageSource.Contest : _was[k].From, k, v); changed = true; } }
        if (changed) _s.Save();
    }
}
