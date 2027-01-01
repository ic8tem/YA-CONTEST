// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore nella finestra principale: riquadro «TX VIETATO», striscia della rete caduta.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TxBanBanner _txBan = new();

    public void ShowTxBan(TxBan? ban) => _txBan.Ban = ban;

    // ------------------------------------------------------------------ striscia della rete
    readonly TextBlock _netText = new() { Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
    readonly StackPanel _netButtons = new() { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(12, 0, 0, 0) };
    Border? _netBar;

    Control NetBar()
    {
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(_netButtons, Dock.Right); dp.Children.Add(_netButtons); dp.Children.Add(_netText);
        _netBar = new Border { Child = dp, Background = new SolidColorBrush(Color.Parse("#B34700")), IsVisible = false };
        DockPanel.SetDock(_netBar, Dock.Top);
        return _netBar;
    }

    /// <summary>Avviso di rete fisso in alto, coi suoi pulsanti (senza azione = non si vede); testo vuoto = niente striscia.</summary>
    public void ShowNetBar(string text, params (string Label, Action? Do)[] buttons)
    {
        if (_netBar == null || (_netText.Text ?? "") == text) return;
        _netText.Text = text; _netBar.IsVisible = text.Length > 0;
        _netButtons.Children.Clear();
        foreach (var (label, act) in buttons)
        {
            if (act == null) continue;
            var b = new Button { Content = label, FontSize = 12, Padding = new Thickness(10, 2), Focusable = false };   // il cursore resta nel nominativo
            b.Click += (_, _) => act();
            _netButtons.Children.Add(b);
        }
    }

    public void AskBecomeMaster(string master, DateTime since, Action yes) => _ = new NoticeDialog("Diventa principale",
        $"{(master.Length > 0 ? "La postazione principale " + master : "La postazione principale")} non risponde dalle {since:HH:mm} UTC.\n\nSe confermi, da adesso:\n"
        + "• i progressivi e i permessi di trasmettere li dà questo PC;\n"
        + "• le altre postazioni della rete locale si collegano qui da sole (fuori dalla rete locale va cambiato l'indirizzo in Impostazioni › Rete);\n"
        + "• i QSO fatti intanto da ognuno si uniscono, senza doppioni;\n"
        + "• i progressivi ripetuti nel frattempo vengono segnalati, mai cambiati;\n"
        + "• quando la principale di prima torna, si accorge che ce n'è già una e chiede che cosa fare.\n\n"
        + "Fallo su un PC solo.", "Diventa principale", yes).ShowDialog(this);

    public void ShowSerialClashes(IReadOnlyList<SerialClash> list) => _ = new NoticeDialog("Progressivi ripetuti",
        "Mentre la rete era caduta questi progressivi sono stati mandati da più postazioni. Nel log restano così: i corrispondenti hanno copiato quelli.\n\n"
        + string.Join("\n", list.Take(30)) + (list.Count > 30 ? $"\n… e altri {list.Count - 30}" : "")).ShowDialog(this);

    /// <summary>Un operatore, due PC: l'altra radio deve mandare un messaggio di QSO, il CQ di questa si ferma (anche quello automatico).</summary>
    public void CqPreempted(string other)
    {
        StopCqLoop();
        Toast($"CQ fermato: l'altra radio ({other}) manda il messaggio di un QSO. F1 per riprendere");
    }
}
