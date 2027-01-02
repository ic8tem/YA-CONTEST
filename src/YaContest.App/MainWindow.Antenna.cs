// YA-CONTEST — GPL-3.0-or-later
// Antenna in uso accanto alla frequenza. Se per la banda ce n'è più d'una è un pulsante: clic = la prossima, tasto destro = elenco. Con la tabella
// spenta non compare niente.
using Avalonia.Controls;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    readonly Button _antBtn = new() { IsVisible = false };
    readonly TextBlock _antText = Ui.Text("", 13, true);
    string _antShown = "";

    public void ShowAntenna()
    {
        var v = Services?.Antenna;
        var text = v == null || v.Band.Length == 0 ? "" : (v.Name.Length > 0 ? "Ant. " + Short(v.Name) : "senza antenna") + (v.After is not { } to ? "" : " → " + (to.Length > 0 ? Short(to) : "nessuna"));
        var tip = text.Length == 0 ? "" : AntennaTip(v!);
        if (text + tip == _antShown || _freq.Parent is not Panel p) return;
        _antShown = text + tip;
        if (_antText.Parent == null)
        {
            p.Children.Insert(p.Children.IndexOf(_freq) + 1, _antBtn); p.Children.Insert(p.Children.IndexOf(_freq) + 1, _antText);
            _antBtn.Click += (_, _) => AntennaDone(Services?.NextAntenna());
            _antBtn.ContextRequested += (_, e) => { e.Handled = true; AntennaMenu(); };
        }
        bool button = text.Length > 0 && v!.CanChange;
        _antBtn.Content = _antText.Text = text;
        _antBtn.IsVisible = button; _antText.IsVisible = text.Length > 0 && !button;
        _antText.Res(TextBlock.ForegroundProperty, v is { Name.Length: 0 } ? "YaMult1" : "YaText");
        ToolTip.SetTip(_antBtn, tip); ToolTip.SetTip(_antText, tip);
        _fitStrip();
    }

    static string AntennaTip(AntennaView v) =>
        $"Antenne per {StationBands.Label(v.Band)}: " + (v.All.Count == 0 ? "nessuna nella tabella (Impostazioni › Antenne per banda)" : string.Join(" · ", v.All.Select(a => a.Name + (a.Busy ? " (in uso all'altra radio)" : ""))))
        + (v.CanChange ? "\nClic: la prossima · tasto destro: scegli. In trasmissione non si cambia" : "") + (v.After != null ? "\nLa banda è cambiata in trasmissione: l'antenna cambia alla fine" : "");

    void AntennaMenu()
    {
        if (Services?.Antenna is not { } v) return;
        var menu = new ContextMenu();
        foreach (var (name, busy) in v.All)
        {
            var it = new MenuItem { Header = (name == v.Name ? "● " : "   ") + name + (busy ? "   (in uso all'altra radio)" : ""), IsEnabled = !busy };
            it.Click += (_, _) => AntennaDone(Services?.ChooseAntenna(name));
            menu.Items.Add(it);
        }
        menu.Open(_antBtn);
    }

    void AntennaDone(string? no)
    {
        if (no is { Length: > 0 }) Toast(no);
        ShowAntenna(); _call.Focus();
    }

    async void OpenAntennas()
    {
        if (await new AntennasDialog(_s, ChosenBands, () => Services?.AntennaFree != false).ShowDialog<bool>(this)) Services?.AntennasChanged();
    }
}
