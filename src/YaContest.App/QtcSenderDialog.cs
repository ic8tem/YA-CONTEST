// YA-CONTEST — GPL-3.0-or-later
// Sulla principale: quale postazione manda i QTC del WAE (le altre possono solo riceverli).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed class QtcSenderDialog : Window
{
    /// <summary>Scelta fatta.</summary>
    public bool Done { get; private set; }

    public QtcSenderDialog(PeerLink link)
    {
        Title = "Chi manda i QTC"; Width = 520; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 10 };
        static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        static TextBlock T(string text, string color = "YaText") { var t = Ui.Text(text, 14, false, color); t.TextWrapping = TextWrapping.Wrap; return t; }
        var peers = link.Peers; var now = link.QtcSender;
        sp.Children.Add(T("I QTC li manda una postazione sola: il numero di serie e i QSO da passare sono di tutta la stazione. Le altre possono solo riceverli. Si può cambiare durante la gara, mai con una serie in corso."));
        if (now.Length > 0 && !peers.Any(p => Same(p.Station, now)))
            sp.Children.Add(T($"{now} è scollegata. Se aveva una serie in corso, qui non si vede: entra nel log quando torna, e fino ad allora il suo numero può essere usato di nuovo.", "YaDupeText"));
        var picks = new List<(RadioButton Radio, string Station)>();
        foreach (var p in peers)
        {
            var r = new RadioButton
            {
                GroupName = "qtc-sender", IsChecked = Same(p.Station, now),
                Content = p.Station + (Same(p.Station, link.Station) ? " (questa postazione)" : "") + (p.Band.Length > 0 ? $", {TxBan.BandName(p.Band)}" : "")
                    + (p.QtcTo == null ? ", versione vecchia" : p.QtcTo.Length > 0 ? $", serie in corso con {p.QtcTo}" : ""),
            };
            picks.Add((r, p.Station)); sp.Children.Add(r);
        }
        var note = T("", "YaDupeText"); note.IsVisible = false; sp.Children.Add(note);
        var ok = new Button { Content = "Li manda questa", IsDefault = true, MinWidth = 120 };
        var no = new Button { Content = "Annulla", IsCancel = true, MinWidth = 90 };
        no.Click += (_, _) => Close();
        ok.Click += (_, _) =>
        {
            var why = picks.FirstOrDefault(x => x.Radio.IsChecked == true).Station is { } s ? link.ChooseQtcSender(s) : "Scegli una postazione";
            if (why == null) { Done = true; Close(); return; }
            note.Text = why; note.IsVisible = true;
        };
        sp.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { ok, no } });
        Content = sp;
    }
}
