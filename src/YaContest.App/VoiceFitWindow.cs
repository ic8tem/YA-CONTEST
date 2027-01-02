// YA-CONTEST — GPL-3.0-or-later
// Messaggi vocali registrati per un'altra stazione di questo PC: non si trasmettono, perché dal file non si sa se dicono il nominativo.
// Qui si riascoltano, e l'operatore spunta quelli che vanno bene anche adesso. Non trasmette mai.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Radio.Audio;
using YaContest.Rtty;

namespace YaContest.App;

public sealed class VoiceFitWindow : Window
{
    /// <param name="list">Da <see cref="Settings.OtherVoices"/>.</param>
    public VoiceFitWindow(Settings s, IReadOnlyList<(string Key, string File, string Path, string Of)> list, AppServices? sv)
    {
        var call = s.VoiceCall;
        Title = "Messaggi vocali di un'altra stazione"; Width = 600; SizeToContent = SizeToContent.Height; MaxHeight = 700; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 8 };
        var what = Ui.Text($"Adesso la stazione è {call}. Questi messaggi sono stati registrati per un'altra e non partono, perché potrebbero dire il nominativo sbagliato. "
            + "Registrali con Impostazioni › Registra la voce…: quelli dell'altra stazione restano. Se in un messaggio il nominativo non si sente, spuntalo qui e parte anche adesso.", 13);
        what.TextWrapping = TextWrapping.Wrap; sp.Children.Add(what);
        var said = Ui.Text("", 12, false, "YaMult1"); said.TextWrapping = TextWrapping.Wrap;
        var ticks = new List<(CheckBox Box, string File)>();
        // un file su più tasti è una riga sola
        foreach (var g in list.GroupBy(x => x.File))
        {
            var one = g.First();
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            var play = new Button { Content = "▶" }; ToolTip.SetTip(play, "Sull'uscita per l'ascolto, mai su quella verso la radio");
            play.Click += (_, _) =>
            {
                try { var (x, rate) = Wav.Read(one.Path); said.Text = sv?.PlayTake(x, rate) ?? ""; }
                catch (Exception ex) { said.Text = "Ascolto non riuscito: " + ErrorText.Of(ex); }
            };
            var box = new CheckBox { Content = $"{string.Join(", ", g.Select(x => KeyName(x.Key)))}: voce di {one.Of}, {one.File}" };
            ticks.Add((box, one.File)); row.Children.Add(play); row.Children.Add(box); sp.Children.Add(row);
        }
        sp.Children.Add(said);
        var no = new Button { Content = "Annulla", IsCancel = true, MinWidth = 100 }; no.Click += (_, _) => Close();
        var ok = new Button { Content = "Quelli spuntati vanno bene", IsEnabled = false };
        foreach (var (box, _) in ticks) box.IsCheckedChanged += (_, _) => ok.IsEnabled = ticks.Any(x => x.Box.IsChecked == true);
        ok.Click += (_, _) => { s.Stations.VoicesFit(ticks.Where(x => x.Box.IsChecked == true).Select(x => x.File), call); s.Save(); Close(); };
        sp.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { no, ok } });
        Content = new ScrollViewer { Content = sp };
        Opened += (_, _) => no.Focus();
        Closed += (_, _) => sv?.StopReplay();
    }

    /// <summary>«F2», «F2 in S&amp;P», «QTC: pronto a ricevere».</summary>
    static string KeyName(string key)
    {
        bool sp = key.StartsWith(MacroSeries.Sp, StringComparison.Ordinal); var k = sp ? key[MacroSeries.Sp.Length..] : key;
        var name = int.TryParse(k.AsSpan(1), out int n) ? QtcMsg.Name(n) : k;
        return sp ? name + " in S&P" : name;
    }
}
