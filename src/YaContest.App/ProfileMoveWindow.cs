// YA-CONTEST — GPL-3.0-or-later
// «Porta tutto su un altro PC» e «Riprendi da un altro PC»: riepilogo, poi il file. La logica sta in YaContest.Core (ProfileExport,
// ProfileImport, ProfileArrival): qui si sceglie il file, si avvisa e si mostra. Riprendendo, il profilo in uso non si tocca finché il
// programma non si chiude: lo scambio si fa alla prossima apertura.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YaContest.Core.Data;

namespace YaContest.App;

/// <summary>Il profilo arrivato da un altro PC va al suo posto qui, prima che si leggano le impostazioni.</summary>
static class ProfileStart
{
    public static ArrivalResult? Result { get; private set; }
    public static void Apply()
    {
        try { Result = ProfileArrival.Apply(Settings.ConfigDir, DateTime.UtcNow); }
        catch (Exception ex) { Result = new(ArrivalState.Failed, "Il profilo dell'altro PC non si riesce a mettere al suo posto: " + ErrorText.Of(ex), Array.Empty<string>(), ""); }
    }
}

public sealed partial class MainWindow
{
    /// <summary>Per riprendere conta un log con dei QSO: su un PC appena installato è aperto un contest vuoto, e quello non è una gara.</summary>
    string? MoveHold(bool take) => ProfileArrival.Hold(take ? ContestRunningNow() : ContestForUpdate(), Services is { } v && (v.Transmitting || v.RadioOnAir), _s.ReadOnly);

    /// <param name="take">Falso = prepara il file; vero = riprende da un file.</param>
    internal async Task MoveProfile(Window owner, bool take)
    {
        try
        {
            if (MoveHold(take) is { } why) { await new NoticeDialog(ProfileMoveWindow.Heading(take), why).ShowDialog(owner); return; }
            if (!take) _s.SaveNow();
            var d = new ProfileMoveWindow(_s, take, () => MoveHold(take));
            await d.ShowDialog(owner);
            if (d.CloseProgram) Close();   // con le domande di sempre, se c'è un QSO scritto a metà
        }
        catch (Exception ex) { Diagnostics.Write("Profilo su un altro PC", ex); Toast(ErrorText.Of(ex)); }
    }

    /// <summary>All'avvio: com'è andato lo scambio, e che cosa va scelto di nuovo su questo PC.</summary>
    async Task TellProfileMove()
    {
        if (ProfileStart.Result is not { } r) return;
        Diagnostics.Write("Profilo da un altro PC: " + r.Text, null);
        var text = r.Text;
        if (r.Trial) text += r.Notes.Count > 0 ? "\n\n" + string.Join("\n\n", r.Notes) : "";
        else if (r.State == ArrivalState.Done)
            text += "\n\nPorte COM, schede audio, programmi e cartelle su ogni PC sono diversi: scegli di nuovo quelli che usi." + (r.Notes.Count > 0 ? "\n\n" + string.Join("\n", r.Notes.Take(12).Select(n => "• " + n)) : "")
                + $"\n\nL'elenco resta nel file {ProfileArrival.NotesFile} del profilo. " + (_s.GuideOn ? "Ti aiuta la verifica guidata, che si apre dopo questo avviso e resta nel menu Aiuto." : "Ti aiuta Aiuto › Verifica guidata delle impostazioni.");
        await new NoticeDialog(r.Trial ? TrialProfile.Name : r.State == ArrivalState.Done ? "Ripreso da un altro PC" : "Riprendi da un altro PC", text).ShowDialog(this);
    }
}

public sealed class ProfileMoveWindow : Window
{
    /// <summary>Il profilo è pronto e l'operatore ha scelto di chiudere il programma.</summary>
    public bool CloseProgram { get; private set; }

    readonly Settings _s;
    readonly Func<string?> _hold;
    readonly SelectableTextBlock _text = new() { TextWrapping = TextWrapping.Wrap, FontSize = 14 }, _warn = new() { TextWrapping = TextWrapping.Wrap, FontSize = 14, FontWeight = FontWeight.SemiBold, IsVisible = false };
    readonly CheckBox _secrets = new() { Content = "Comprendi password e chiavi", IsVisible = false }, _rec = new() { IsVisible = false };
    readonly ProgressBar _bar = new() { Minimum = 0, Maximum = 100, IsVisible = false };
    readonly Button _go = new() { MinWidth = 120, IsDefault = true }, _no = new() { Content = "Annulla", MinWidth = 110, IsCancel = true };
    ProfileExport? _plan;
    string _file = "";
    Func<Task>? _act;
    bool _busy, _ready;

    public static string Heading(bool take) => take ? "Riprendi da un altro PC" : "Porta tutto su un altro PC";

    public ProfileMoveWindow(Settings s, bool take, Func<string?> hold)
    {
        _s = s; _hold = hold;
        Title = Heading(take); Width = 620; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        _text.Res(TextBlock.ForegroundProperty, "YaText"); _warn.Res(TextBlock.ForegroundProperty, "YaMult");
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { _no, _go } };
        Content = new StackPanel { Margin = new Thickness(18), Spacing = 12, Children = { _text, _rec, _secrets, _warn, _bar, row } };
        _no.Click += (_, _) => Close();
        _go.Click += async (_, _) => { if (_act is { } a) await Work(a); };
        // mentre lavora non si chiude; chiusa senza dire «Chiudi YA-CONTEST», il profilo preparato si lascia perdere
        Closing += (_, e) => { if (_busy) e.Cancel = true; else if (_ready && !CloseProgram) ProfileArrival.Cancel(Settings.ConfigDir); };
        if (take) { if (ProfileArrival.IsWaiting(Settings.ConfigDir)) Ready("Un profilo di un altro PC è già pronto."); else Pick(); }
        else
        {
            _secrets.IsCheckedChanged += async (_, _) => await Work(Look); _rec.IsCheckedChanged += async (_, _) => await Work(Look);
            _text.Text = "Guardo che cosa c'è nel profilo…"; _go.IsEnabled = false;
            Opened += async (_, _) => await Work(Look);
        }
    }

    void Warn(string t) { _warn.Text = t; _warn.IsVisible = t.Length > 0; }
    void Percent(int p) => Dispatcher.UIThread.Post(() => _bar.Value = p);

    async Task Work(Func<Task> what)
    {
        if (_busy) return;
        if (_hold() is { } why) { Warn(why); return; }
        _busy = true; _go.IsEnabled = _no.IsEnabled = _secrets.IsEnabled = _rec.IsEnabled = false; _bar.Value = 0; _bar.IsVisible = true;
        try { await what(); }
        catch (Exception ex) { Diagnostics.Write(Title!, ex); Warn("Non riuscito: " + ErrorText.Of(ex)); }
        finally { _busy = false; _go.IsEnabled = _no.IsEnabled = _secrets.IsEnabled = _rec.IsEnabled = true; _bar.IsVisible = false; }
    }

    // ------------------------------------------------------------------ porta
    async Task Look()
    {
        bool sec = _secrets.IsChecked == true, rec = _rec.IsChecked == true;
        _act = Look; _go.Content = "Riprova";
        var p = _plan = await Task.Run(() => new ProfileExport(Settings.ConfigDir, AppServices.Version, sec, rec));
        _text.Text = "Un file solo con tutto quello che serve su un altro PC. Questo PC resta com'è.\n\n" + p.Summary.Text()
            + (p.Left.Count > 0 ? $"\n\nFile che non si possono portare: {string.Join(", ", p.Left.Take(8))}{(p.Left.Count > 8 ? "…" : "")}" : "")
            + "\n\nNon partono: porte COM e schede audio (si scelgono sul PC nuovo), la parola segreta e i PC di fiducia del multi-operatore (il PC nuovo si presenta alla rete da solo), mappe e terreno già scaricati.";
        _secrets.IsVisible = true;
        _rec.Content = $"Comprendi le registrazioni dei QSO ({ProfileSummary.Size(p.RecordingsHere)})"; _rec.IsVisible = p.RecordingsHere > 0;
        Warn(sec ? "⚠ Password e chiavi saranno scritte in chiaro: chi apre il file le legge. Non mandarlo per e-mail e non lasciarlo su un disco condiviso; cancellalo quando hai finito."
            : "Nel file ci sono i tuoi dati personali (nome, e-mail, indirizzo, log): non darlo ad altri.");
        _go.Content = "Salva il file…"; _act = Save;
    }

    async Task Save()
    {
        var f = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = Lang.T("Salva il profilo per l'altro PC"), SuggestedFileName = ProfileExport.FileNameFor(_s.GeneralCall, DateTime.UtcNow), DefaultExtension = "yaprofilo", ShowOverwritePrompt = true,
            FileTypeChoices = new[] { Kind() },
        });
        if (f?.TryGetLocalPath() is not { } path || _plan is not { } p) return;
        if (_hold() is { } why) { Warn(why); return; }
        var sum = await Task.Run(() => p.Write(path, DateTime.UtcNow, Percent));
        _text.Text = $"Fatto. Il file è stato riletto ed è a posto:\n{path}\n\n{sum.Text()}\n\nCopialo sull'altro PC (chiavetta o rete di casa), installa lì YA-CONTEST e scegli File › Riprendi da un altro PC…";
        _secrets.IsVisible = _rec.IsVisible = false; _no.IsVisible = false;
        if (!sum.Secrets) Warn("");
        _go.Content = "Chiudi"; _act = () => { Dispatcher.UIThread.Post(() => Close()); return Task.CompletedTask; };
    }

    static FilePickerFileType Kind() => new(Lang.T("Profilo di YA-CONTEST")) { Patterns = new[] { "*.yaprofilo" } };

    // ------------------------------------------------------------------ riprendi
    void Pick()
    {
        _text.Text = "Sull'altro PC apri File › Porta tutto su un altro PC… e salva il file. Poi sceglilo qui: prima di fare qualsiasi cosa vedi che cosa contiene.";
        _go.Content = "Scegli il file…"; _act = Open;
    }

    async Task Open()
    {
        Warn("");
        var l = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = Lang.T("Profilo di un altro PC"), FileTypeFilter = new[] { Kind(), FilePickerFileTypes.All } });
        if (l.FirstOrDefault()?.TryGetLocalPath() is not { } path) return;
        var sum = await Task.Run(() => ProfileImport.Inspect(path, AppServices.Version, Percent));
        _file = path;
        _text.Text = $"{Path.GetFileName(path)}\nFatto da YA-CONTEST {sum.Program}{(sum.CreatedUtc is { } d ? $" il {d:dd/MM/yyyy} alle {d:HH:mm} UTC" : "")}.\n\n{sum.Text()}\n\n"
            + "Le impostazioni e le macro dell'altro PC prendono il posto di quelle di qui. I log si tengono tutti, anche quelli con lo stesso nome. Il profilo che c'è adesso su questo PC si mette da parte intero: non si cancella niente.\n\n"
            + "Riprendi solo un file fatto da te.";
        Warn(sum.Newer ? "⚠ " + sum.NewerText(AppServices.Version) : "");
        _go.Content = "Riprendi"; _act = Take;
    }

    async Task Take()
    {
        await Task.Run(() => ProfileImport.Stage(_file, Settings.ConfigDir, AppServices.Version, DateTime.UtcNow, Percent));
        Warn(""); Ready("Il profilo dell'altro PC è pronto.");
    }

    void Ready(string what)
    {
        _ready = true;
        _text.Text = what + "\n\nPer metterlo al suo posto YA-CONTEST deve chiudersi. Poi riaprilo tu: alla prima apertura trovi tutto. Se è aperta un'altra copia del programma o il modulo VHF, chiudi anche quella.\n\nCon «Annulla» si lascia perdere e resta tutto com'è.";
        _go.Content = "Chiudi YA-CONTEST"; _act = () => { CloseProgram = true; Dispatcher.UIThread.Post(() => Close()); return Task.CompletedTask; };
    }
}
