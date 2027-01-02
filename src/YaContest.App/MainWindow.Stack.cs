// YA-CONTEST — GPL-3.0-or-later
// Nominativi in attesa in CW, fonia e RTTY: Alt+A mette in attesa quello scritto; registrato il QSO il prossimo va nel campo.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    /// <summary>Riga «In attesa» sotto i campi, in CW e fonia; in RTTY c'è quella del Testo ricevuto.</summary>
    WrapPanel _waitBar = new() { IsVisible = false };

    /// <summary>Un messaggio solo chiude il QSO e chiama il prossimo: in RTTY sempre, in CW se lo si è scelto, mai in fonia.</summary>
    bool TuNow => _mode == Mode.RTTY || _mode == Mode.CW && _s.CwTuNow;

    void ShowStack()
    {
        if (!_visiting) _digital.ShowStack();
        FillStack(_waitBar, _mode != Mode.RTTY);
    }

    /// <summary>Disegna i nominativi in attesa (clic = nel campo adesso, tasto destro = via).</summary>
    public void FillStack(WrapPanel bar, bool show)
    {
        bar.Children.Clear();
        bar.IsVisible = show && Stack.Count > 0;
        if (!bar.IsVisible) return;
        var head = Ui.Text("In attesa:", 12, false, "YaMuted"); head.Margin = new Thickness(0, 0, 6, 0); head.VerticalAlignment = VerticalAlignment.Center;
        bar.Children.Add(head);
        foreach (var call in Stack.Calls)
        {
            var b = new Button { Content = Ui.Text(call, 13, true, CallColor(call), true), Padding = new Thickness(6, 1), Margin = new Thickness(0, 1, 4, 1), Focusable = false };
            b.Res(Button.BackgroundProperty, "YaBg"); b.Res(Button.BorderBrushProperty, "YaBorder"); b.BorderThickness = new Thickness(1);
            ToolTip.SetTip(b, "Clic: nel campo adesso · tasto destro: via dall'attesa");
            b.Click += (_, _) => { Stack.Remove(call); PutText(call); ShowStack(); };
            b.PointerReleased += (_, e) => { if (e.InitialPressMouseButton == MouseButton.Right) { Stack.Remove(call); ShowStack(); e.Handled = true; } };
            bar.Children.Add(b);
        }
    }

    /// <summary>Alt+A: il nominativo scritto va in attesa e il campo si libera, per lavorare prima un altro. Da 50 MHz in su, se gli si è già
    /// risposto, va fra i QSO da finire.</summary>
    void StackEntry()
    {
        SpreadLine();
        var call = EntryCall;
        if (TodoInstead) { PutAside(); return; }
        _call.Focus();
        if (call.Length == 0) { Toast("Scrivi il nominativo da mettere in attesa, poi Alt+A"); return; }
        if (!_run) { Toast("I nominativi in attesa servono in RUN"); return; }
        if (ExchangeTyped()) { Toast($"{call}: c'è già il suo scambio, resta nel campo"); return; }
        if (!StackAdd(call)) return;
        ClearForNewStation();   // il progressivo già preso resta per il prossimo
        _call.Text = "";
    }
}
