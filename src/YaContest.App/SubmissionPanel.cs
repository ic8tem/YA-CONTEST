// YA-CONTEST — GPL-3.0-or-later
// Dove si manda il log, entro quando e con quali note: lo stesso riquadro nelle finestre del Cabrillo e dei file EDI. «Apri» porta al sito
// o al programma di posta: il log lo manda sempre l'operatore. Se la definizione non ha l'indirizzo lo dice, non se lo inventa.
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed class SubmissionPanel : StackPanel
{
    readonly TextBlock _send = Ui.Text("", 12), _note = Ui.Text("", 11, false, "YaMuted");
    readonly Button _open = new() { Content = "Apri", FontSize = 11, Padding = new Avalonia.Thickness(8, 1) };
    string _url = "";

    static readonly IBrush ErrBrush = new SolidColorBrush(Color.Parse("#E5484D"));

    public SubmissionPanel(Window owner, Action<string> toast)
    {
        Spacing = 8; _send.TextWrapping = _note.TextWrapping = TextWrapping.Wrap;
        _open.Click += (_, _) => { try { _ = owner.Launcher.LaunchUriAsync(new Uri(_url)); } catch (UriFormatException) { toast("Indirizzo non valido: " + _url); } };
        var line = new DockPanel();
        DockPanel.SetDock(_open, Dock.Right); line.Children.Add(_open); line.Children.Add(_send);
        Children.Add(line); Children.Add(_note);
    }

    public void Show(LogSubmission? sub, DateTime? deadlineUtc, string rulesUrl, DateOnly? robot = null, bool perBand = false)
    {
        _url = sub == null || sub.Address.Length == 0 ? rulesUrl : sub.Address;
        if (_url.Contains('@') && !_url.Contains("://")) _url = "mailto:" + _url; else if (_url.Length > 0 && !_url.Contains("://")) _url = "https://" + _url;
        _open.IsVisible = Uri.TryCreate(_url, UriKind.Absolute, out var u) && u.Scheme is "http" or "https" or "mailto" && !_url.Contains(' ');
        bool late = deadlineUtc < DateTime.UtcNow;
        _send.Text = (sub is { Address.Length: > 0 } ? $"Dove si manda: {sub.Address}" : "Dove si manda: la definizione del contest non lo dice, guarda il regolamento.")
            + (deadlineUtc is DateTime d ? $"   Scadenza: {d:dd/MM/yyyy HH:mm} UTC" + (late ? " — PASSATA" : "") : sub?.DeadlineDays is int n ? $"   Scadenza: {n} giorni dalla fine del contest" : "   Scadenza: non indicata");
        if (robot is DateOnly r && r != (deadlineUtc is DateTime x ? DateOnly.FromDateTime(x) : default)) _send.Text += $"   (contest.ari.it accetta i log fino al {r:dd/MM/yyyy})";
        if (perBand) _send.Text += "   Le bande scadono in giorni diversi: guarda «Entro il» di ogni file";
        if (late) _send.Foreground = ErrBrush; else _send.Res(TextBlock.ForegroundProperty, "YaText");
        _note.Text = (deadlineUtc != null ? "Scadenza calcolata dal regolamento: controllala sul sito del contest. " : "") + (sub?.Notes ?? "");
        _note.IsVisible = _note.Text.Trim().Length > 0;
    }
}
