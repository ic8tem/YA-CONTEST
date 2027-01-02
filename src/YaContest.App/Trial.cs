// YA-CONTEST — GPL-3.0-or-later
// La versione di prova vista dall'operatore: scritta fissa, avviso quando è aperto l'altro YA-CONTEST, copia delle impostazioni e dei log,
// conferma prima di ogni invio a nome suo. Le regole stanno in YaContest.Core (TrialProfile, OtherVersion). Senza il file «profilo-di-prova»
// accanto al programma non succede niente di tutto questo.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Diag;

namespace YaContest.App;

static class Trial
{
    /// <summary>La cartella della prova non si può scrivere: da dire appena si apre.</summary>
    public static string? Problem;

    public static string Titled(string title) => TrialProfile.On ? $"{TrialProfile.Name} — {title}" : title;

    /// <summary>Le copie di sicurezza della prova in una cartella loro: là accanto possono esserci quelle vere, con lo stesso nome.</summary>
    public static string Backup(string folder) => TrialProfile.On && folder.Length > 0 ? Path.Combine(folder, TrialProfile.Name) : folder;

    /// <summary>Invio chiesto a mano: la prima volta la prova chiede, perché arriva davvero e a nome dell'operatore. Fuori dalla prova: sempre sì.</summary>
    /// <param name="what">Che cosa si riaccende, come nell'avviso: «LoTW», «Club Log», «gli spot al cluster».</param>
    public static async Task<bool> MaySend(Window owner, Settings s, string what)
    {
        if (!TrialProfile.On || s.TrialSends.Contains(what)) return true;
        bool yes = false;
        await new NoticeDialog(TrialProfile.Name, $"Nella versione di prova gli invii sono spenti: {what}.\n\nSe li riaccendi partono davvero, a nome tuo, e quello che arriva là non si riprende da qui. Vale da adesso in poi, solo per questo.", "Riaccendi e manda", () => yes = true, actionDefault: false).ShowDialog(owner);
        if (yes) { s.TrialSends.Add(what); s.Save(); }
        return yes;
    }
}

public sealed partial class AppServices
{
    OtherVersion? _otherVersion;
    System.Threading.Timer? _otherTimer;
    int _otherBusy;
    bool _yielded;   // radio, porte e rete lasciate all'altro programma

    /// <summary>La prima occhiata si aspetta: le porte si aprono subito dopo.</summary>
    void StartTrial()
    {
        if (!TrialProfile.On) return;
        var mine = Path.GetDirectoryName(Updater.ProgramPath(Environment.ProcessId) ?? "");
        _otherVersion = new OtherVersion(string.IsNullOrEmpty(mine) ? AppContext.BaseDirectory : mine);   // scritta come la scrive il sistema per gli altri
        LookForOther();
        _yielded = PracticeLog.Held; _w.ShowOtherProgram(_otherVersion.Folder);
        _otherTimer = new System.Threading.Timer(_ => { if (LookForOther()) Ui(OtherChanged); }, null, 1000, 1000);
    }

    bool LookForOther()
    {
        if (_otherVersion is not { } o || Interlocked.Exchange(ref _otherBusy, 1) == 1) return false;
        try
        {
            if (!o.Look(Updater.RunningCopies(), Environment.ProcessId)) return false;
            if (o.Folder != null) PracticeLog.Held = true;   // da subito: la finestra può metterci un attimo
            return true;
        }
        catch (Exception ex) { Diagnostics.Write("Altro YA-CONTEST", ex); return false; }
        finally { Volatile.Write(ref _otherBusy, 0); }
    }

    /// <summary>L'altro si è aperto: la prova molla tutto. Si è chiuso: riprende da sola.</summary>
    void OtherChanged()
    {
        var folder = _otherVersion?.Folder; bool held = folder != null;
        _w.ShowOtherProgram(folder);
        PracticeLog.Held = held;
        if (held == _yielded) return;
        _yielded = held;
        Diagnostics.Write(held ? $"Aperto l'altro YA-CONTEST ({folder}): radio, porte e rete lasciate" : "L'altro YA-CONTEST si è chiuso: radio, porte e rete riprese", null);
        if (held)
        {
            _w.ClosePanadapterWindow(); ClosePanadapter();
            // il modulo VHF della prova si chiude col collegamento e lascia SDR e rete
            Safe(() => _vhf?.Send(new { t = "quit" })); Safe(() => _vhf?.Dispose()); _vhf = null; _sdrLentToVhf = false;
        }
        Restart();
        if (!held) _w.OpenKeptPanadapter();
    }
}

public sealed partial class MainWindow
{
    Border? _otherBar;
    readonly TextBlock _otherText = new() { Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(12, 4) };

    Control TrialMark()
    {
        var b = new Border
        {
            Background = new SolidColorBrush(Color.Parse("#E65100")), CornerRadius = new CornerRadius(3), Padding = new Thickness(8, 2), Margin = new Thickness(6, 0), VerticalAlignment = VerticalAlignment.Center, Cursor = new Cursor(StandardCursorType.Hand),
            Child = new TextBlock { Text = TrialProfile.Name, Foreground = Brushes.White, FontSize = 12, FontWeight = FontWeight.Bold },
        };
        ToolTip.SetTip(b, "Versione di prova: dove stanno programma e profilo, e come toglierla");
        b.PointerPressed += (_, _) => _ = ShowTrial(false);
        DockPanel.SetDock(b, Dock.Right);
        return b;
    }

    Control OtherBar()
    {
        _otherBar = new Border { Child = _otherText, Background = new SolidColorBrush(Color.Parse("#AD1457")), IsVisible = false };
        DockPanel.SetDock(_otherBar, Dock.Top);
        return _otherBar;
    }

    /// <param name="folder">Cartella dell'altro YA-CONTEST aperto; "" se non si sa; null se non c'è.</param>
    internal void ShowOtherProgram(string? folder)
    {
        if (_otherBar == null) return;
        _otherText.Text = "È APERTO L'ALTRO YA-CONTEST" + (folder is { Length: > 0 } ? $" ({folder})" : "") + " — radio, PTT, porte e rete sono sue: qui riprendono da sole quando lo chiudi";
        ToolTip.SetTip(_otherBar, _otherText.Text);
        _otherBar.IsVisible = folder != null;
    }

    /// <summary>Un log fuori dal profilo della prova è uno vero: si apre una copia. Null (e lo dice) se non ci riesce.</summary>
    string? TrialLog(string file)
    {
        try
        {
            var own = TrialProfile.Log(file, Settings.ConfigDir);
            if (own != file) Toast($"Prova: aperta una copia ({Path.GetFileName(own)}), il log vero non si tocca");
            return own;
        }
        catch (Exception ex) { Diagnostics.Write("Copia del log per la prova", ex); Toast("Il log non si riesce a copiare nella prova, e quello vero da qui non si apre: " + ErrorText.Of(ex)); return null; }
    }

    /// <summary>All'apertura. Vero se il programma si chiude per mettere a posto il profilo copiato.</summary>
    async Task<bool> TrialAtStart()
    {
        if (!TrialProfile.On) return false;
        if (Trial.Problem is { } bad) await new NoticeDialog(TrialProfile.Name, bad).ShowDialog(this);
        if (_s.TrialAsked || Trial.Problem != null) return false;
        _s.TrialAsked = true; _s.Save();
        // chi non ha mai avuto YA-CONTEST non vede nessuna domanda: comincia come con un'installazione nuova
        return TrialProfile.HasProfile(TrialProfile.Real()) && await ShowTrial(true);
    }

    bool _trialOpen;
    /// <summary>Vero se il programma si sta chiudendo.</summary>
    async Task<bool> ShowTrial(bool first)
    {
        if (_trialOpen) return false;
        _trialOpen = true;
        try
        {
            var d = new TrialWindow(first, () => MoveHold(true));
            await d.ShowDialog(this);
            if (!d.CloseProgram) return false;
            if (first) HoldNotices();   // gli altri avvisi d'avvio aspettano per sempre: il programma si chiude
            CloseNow();
            return true;
        }
        catch (Exception ex) { Diagnostics.Write(TrialProfile.Name, ex); Toast(ErrorText.Of(ex)); return false; }
        finally { _trialOpen = false; }
    }
}

/// <summary>Dove sta la prova, come si toglie, e la copia di impostazioni e log dal YA-CONTEST vero.</summary>
public sealed class TrialWindow : Window
{
    public bool CloseProgram { get; private set; }

    readonly Func<string?> _hold;
    readonly SelectableTextBlock _text = new() { TextWrapping = TextWrapping.Wrap, FontSize = 14 }, _warn = new() { TextWrapping = TextWrapping.Wrap, FontSize = 14, FontWeight = FontWeight.SemiBold, IsVisible = false };
    readonly ProgressBar _bar = new() { Minimum = 0, Maximum = 100, IsVisible = false };
    readonly Button _go = new() { Content = "Copia impostazioni e log", MinWidth = 120, IsDefault = true }, _other = new() { Content = "Altra cartella…", MinWidth = 110 }, _no = new() { MinWidth = 110, IsCancel = true };
    string _from = TrialProfile.Real();
    bool _busy, _ready;

    public TrialWindow(bool first, Func<string?> hold)
    {
        _hold = hold;
        Title = TrialProfile.Name; Width = 660; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        _text.Res(TextBlock.ForegroundProperty, "YaText"); _warn.Res(TextBlock.ForegroundProperty, "YaMult");
        _no.Content = first ? "No, parto da zero" : "Chiudi";
        Content = new StackPanel
        {
            Margin = new Thickness(18), Spacing = 12,
            Children = { _text, _warn, _bar, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { _no, _other, _go } } },
        };
        _no.Click += (_, _) => Close();
        _other.Click += async (_, _) => await Pick();
        _go.Click += async (_, _) => { if (_ready) { CloseProgram = true; Close(); } else await Copy(); };
        // mentre copia non si chiude; chiusa senza «Chiudi YA-CONTEST», la copia preparata si lascia perdere
        Closing += (_, e) => { if (_busy) e.Cancel = true; else if (_ready && !CloseProgram) ProfileArrival.Cancel(Settings.ConfigDir); };
        Describe();
    }

    void Describe()
    {
        bool has = TrialProfile.HasProfile(_from);
        _text.Text = "Questa è la versione di prova di YA-CONTEST. Ha una sua cartella e un suo profilo: il YA-CONTEST che usi di solito, con le sue impostazioni e i suoi log, non viene toccato.\n\n"
            + $"Programma: {AppContext.BaseDirectory}\nProfilo (impostazioni e log): {Settings.ConfigDir}\nPer togliere la prova chiudila e cancella la cartella del programma: il profilo è lì dentro. Prima salva altrove i log che vuoi tenere.\n\n"
            + (has ? $"Puoi copiare qui impostazioni, messaggi e log da:\n{_from}\nDa lì si legge e basta, anche se il programma è aperto. Nella copia restano spenti: {TrialProfile.QuietText}. Li riaccendi tu, uno per uno."
                : "Per copiare qui impostazioni e log di un altro YA-CONTEST scegli la sua cartella.");
        _go.IsEnabled = has;
    }

    void Warn(string t) { _warn.Text = t; _warn.IsVisible = t.Length > 0; }

    async Task Pick()
    {
        Warn("");
        var l = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella del tuo YA-CONTEST, o del suo profilo") });
        if (l.FirstOrDefault()?.TryGetLocalPath() is not { } path) return;
        if (TrialProfile.Find(path) is { } p) { _from = p; Describe(); } else Warn("Lì non c'è un profilo di YA-CONTEST: " + path);
    }

    async Task Copy()
    {
        if (_busy) return;
        if (_hold() is { } why) { Warn(why); return; }
        Warn(""); _busy = true; _go.IsEnabled = _other.IsEnabled = _no.IsEnabled = false; _bar.Value = 0; _bar.IsVisible = true;
        try
        {
            var r = await Task.Run(() => TrialProfile.Stage(_from, Settings.ConfigDir, DateTime.UtcNow, p => Dispatcher.UIThread.Post(() => _bar.Value = p)));
            _ready = true;
            _text.Text = r.Text + (r.Notes.Count > 0 ? "\n\n" + string.Join("\n\n", r.Notes) : "") + "\n\nPer metterli al loro posto la prova deve chiudersi. Poi riaprila tu, dalla sua cartella. Con «Annulla» si lascia perdere.";
            _go.Content = "Chiudi la prova"; _no.Content = "Annulla"; _other.IsVisible = false;
        }
        catch (Exception ex) { Diagnostics.Write("Copia nella prova", ex); Warn("Non copiato: " + ErrorText.Of(ex) + "\nIl tuo YA-CONTEST è com'era. Se sta scrivendo proprio adesso, riprova fra poco."); }
        finally { _busy = false; _go.IsEnabled = _other.IsEnabled = _no.IsEnabled = true; _bar.IsVisible = false; }
    }
}
