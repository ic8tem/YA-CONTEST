// YA-CONTEST — GPL-3.0-or-later
// CAT perso: scritta rossa accanto alla frequenza e, al primo QSO, la domanda «su che banda sei?».
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TextBlock _catText = Ui.Text("CAT perso", 13, true, "YaMult1");
    bool _catShown, _catAsking;

    void ShowCat()
    {
        bool lost = Services?.CatLost == true;
        if (lost == _catShown) return;
        _catShown = lost;
        _freq.Res(TextBlock.ForegroundProperty, lost ? "YaMult1" : "YaText");
        if (_catText.Parent == null && _freq.Parent is Panel p) p.Children.Insert(p.Children.IndexOf(_freq) + 1, _catText);
        ToolTip.SetTip(_catText, "La radio non risponde: questa è l'ultima frequenza letta. Banda, frequenza e modo si cambiano coi comandi soliti");
        _catText.IsVisible = lost;
        _fitStrip();
    }

    /// <summary>
    /// Primo QSO senza CAT, già nel log con la banda sullo schermo: si chiede quella vera. Il messaggio finale è già partito e non si
    /// ripete. Vero = la domanda è aperta e il QSO va in rete e agli altri programmi con la risposta.
    /// </summary>
    bool AskCatBand(Qso q)
    {
        if (_catAsking || _session is not { ReadOnly: false } s || Services?.CatAskBand != true) return false;
        var bands = PickedBands(); if (!bands.Contains(q.Band)) bands.Insert(0, q.Band);
        var modes = ContestModes(); if (!modes.Contains(q.Mode)) modes.Insert(0, q.Mode);
        if (bands.Count == 1 && modes.Count == 1) { Services.CatConfirm(); return false; }
        _catAsking = true;
        // dopo che la riga è stata pulita: il cursore torna nella finestra principale solo alla fine
        Dispatcher.UIThread.Post(() =>
        {
            var d = new CatBandDialog(q.Call, bands, q.Band, modes, q.Mode, StopSending);
            _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() => { _catAsking = false; CatAnswered(s, q, d.Band, d.Mode); }));
        });
        return true;
    }

    void CatAnswered(ContestSession s, Qso q, string band, Mode mode)
    {
        if (_session != s || Services is not { } sv) return;
        sv.CatConfirm();
        if ((band != q.Band || mode != q.Mode) && Core.Model.Band.FromName(band) is { } b)
        {
            double khz = band == q.Band ? q.FreqKHz : sv.FreqOn(b, mode);
            q = CatWatch.Move(q, band, khz, mode, s.Engine);
            s.Update(q);
            if (sv.CatLost)   // se intanto il CAT è tornato lo schermo segue già la radio
            {
                if (mode != _mode) ChangeMode(mode);
                if (band != CurrentBand) sv.SetFrequency(khz);
            }
        }
        sv.OnQsoLogged(q);
        _call.Focus();
        AskCode(q);
    }
}

/// <summary>«CAT perso: su che banda sei?» con la scelta già fatta: frecce per cambiarla, Invio conferma, Esc lascia com'è e ferma la trasmissione.</summary>
public sealed class CatBandDialog : Window
{
    readonly List<string> _bands; readonly List<Mode> _modes;
    readonly WrapPanel _b = new(), _m = new();
    readonly long _opened = Environment.TickCount64;

    public string Band { get; private set; }
    public Mode Mode { get; private set; }

    public CatBandDialog(string call, List<string> bands, string band, List<Mode> modes, Mode mode, Action stop)
    {
        _bands = bands; _modes = modes; Band = band; Mode = mode;
        Title = "CAT perso"; Width = 460; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 10 };
        sp.Children.Add(Ui.Text($"Su che banda era il QSO con {call}?", 15, true));
        sp.Children.Add(_b);
        if (modes.Count > 1) sp.Children.Add(_m);
        var hint = Ui.Text("← → banda · ↑ ↓ modo · Invio conferma. Non lo chiedo più finché il CAT non torna.", 12, false, "YaMuted"); hint.TextWrapping = TextWrapping.Wrap;
        sp.Children.Add(hint);
        var ok = new Button { Content = "Conferma (Invio)", HorizontalAlignment = HorizontalAlignment.Right, MinWidth = 120 };
        ok.Click += (_, _) => Close();
        sp.Children.Add(ok);
        Content = sp;
        AddHandler(KeyDownEvent, (_, e) =>
        {
            int i = _bands.IndexOf(Band), k = _modes.IndexOf(Mode);
            switch (e.Key)
            {
                case Key.Left or Key.Right: Band = _bands[(i + (e.Key == Key.Right ? 1 : _bands.Count - 1)) % _bands.Count]; break;
                case Key.Up or Key.Down: Mode = _modes[(k + (e.Key == Key.Down ? 1 : _modes.Count - 1)) % _modes.Count]; break;
                // l'Invio del QSO tenuto giù o ripetuto non deve rispondere prima che si legga la domanda
                case Key.Enter: if (Environment.TickCount64 - _opened > 400) Close(); break;
                case Key.Escape: stop(); Band = band; Mode = mode; Close(); break;
            }
            e.Handled = true; Show2();
        }, RoutingStrategies.Tunnel);
        Opened += (_, _) => ok.Focus();
        Show2();
    }

    void Show2()
    {
        void Fill<T>(WrapPanel p, List<T> all, T now, Action<T> pick) where T : notnull
        {
            p.Children.Clear();
            foreach (var x in all)
            {
                var v = x; bool on = Equals(x, now);
                var chip = Ui.Chip(x.ToString()!, on ? "YaBg" : "YaText", on ? "YaText" : "YaNewBg");
                chip.Margin = new Thickness(2); chip.Cursor = new Cursor(StandardCursorType.Hand);
                chip.PointerPressed += (_, _) => { pick(v); Show2(); };
                p.Children.Add(chip);
            }
        }
        Fill(_b, _bands, Band, x => Band = x);
        Fill(_m, _modes, Mode, x => Mode = x);
    }
}
