// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata, pagine con le voci da scegliere: bande della postazione, avvisi in gara, contest VHF, funzioni facoltative.
// Testi e condizioni in YaContest.Core/Model/GuideOptions.cs. I valori sono quelli di adesso e ogni clic vale subito.
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class SetupGuideWindow
{
    static PropertyInfo Prop(string key) => typeof(Settings).GetProperty(key) ?? throw new InvalidOperationException("Settings." + key);
    bool IsOn(string key) => Prop(key).GetValue(_s) is true;

    /// <summary>Casella con sotto, rientrata, la riga che spiega.</summary>
    CheckBox Option(string title, string text, bool on, Action<bool> set)
    {
        var c = new CheckBox { Content = Line(title, 14, true), IsChecked = on, MinHeight = 28 };
        c.IsCheckedChanged += (_, _) => { set(c.IsChecked == true); _s.Save(); Refresh(); };
        var t = Line(text, 13, false, "YaMuted"); t.Margin = new Thickness(28, 0, 0, 0);
        _body.Children.Add(new StackPanel { Spacing = 0, Children = { c, t } });
        return c;
    }

    static TextBlock Line(string text, double size, bool bold = false, string color = "YaText") { var t = Ui.Text(text, size, bold, color); t.TextWrapping = TextWrapping.Wrap; return t; }

    /// <summary>Le voci di questa pagina che servono qui (tutte con «Mostra tutto»).</summary>
    void Choices()
    {
        foreach (var o in GuideOptions.For(_step, Facts(), _all.IsChecked == true))
        {
            Option(o.Title, o.Text, IsOn(o.Key), v => { Prop(o.Key).SetValue(_s, v); _w.GuideOptionsChanged(); });
            if (o.Key == "BandmapHideFar") Numbers(("Oltre", _s.BandmapFarKm, 50, 20000, 50, "km", v => _s.BandmapFarKm = (int)v));
        }
    }

    /// <summary>Una riga di numeri, rientrata come le spiegazioni.</summary>
    void Numbers(params (string Before, double Value, double Min, double Max, double Step, string Unit, Action<double> Set)[] l)
    {
        var p = new WrapPanel { Margin = new Thickness(28, 0, 0, 0) };
        foreach (var (before, value, min, max, step, unit, set) in l)
        {
            var n = new NumericUpDown { Value = (decimal)value, Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)step, FormatString = step < 1 ? "0.#" : "0", MinWidth = 130 };
            n.ValueChanged += (_, _) => { if (n.Value is not { } v) return; set((double)v); _s.Save(); _w.GuideOptionsChanged(); };
            p.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 0, 20, 4), Children = { Mid(before), n, Mid(unit) } });
        }
        _body.Children.Add(p);
        static TextBlock Mid(string t) { var b = Ui.Text(t, 13); b.VerticalAlignment = VerticalAlignment.Center; return b; }
    }

    void BandsPage()
    {
        Say("Le bande che puoi usare da questo PC. Le altre non si vedono nelle tabelle e nei pulsanti, ma non sono bloccate: se la radio ci va, il programma la segue e te lo dice.");
        Actions(Btn("Scegli le bande…", () => _w.AskBands(this)));
        Option("Nascondi le bande non scelte", "Spento: si vedono sempre tutte le bande del contest.", _s.StationBandsOn, v => { _s.StationBandsOn = v; _w.GuideBandsChanged(); });
        Option("Apri da solo il modulo VHF", "Chat ON4KST, aerei e sked: si apre nei contest che usano una delle tue bande da 50 MHz in su. In quelli HF resta chiuso.", _s.VhfModuleAuto, v => { _s.VhfModuleAuto = v; _w.GuideBandsChanged(); });
    }

    void VhfPage()
    {
        Say("Valgono nei contest col locatore e dai 50 MHz in su.");
        Choices();
        _body.Children.Add(Line("Spazio libero per il CQ in fonia", 14, true));
        _body.Children.Add(new Border { Margin = new Thickness(28, -8, 0, 0), Child = Line("Distanza dalle altre voci secondo la forza vista sullo spettro. Senza spettro vale la prima.", 13, false, "YaMuted") });
        Numbers(("Da una voce debole", _s.CqGapVhfMinHz / 1000.0, 0.5, 20, 0.5, "kHz", v => _s.CqGapVhfMinHz = (int)Math.Round(v * 1000)),
            ("Da una fortissima", _s.CqGapVhfMaxHz / 1000.0, 0.5, 30, 0.5, "kHz", v => _s.CqGapVhfMaxHz = (int)Math.Round(v * 1000)));
        _body.Children.Add(new Border { Height = 1 }.Res(Border.BackgroundProperty, "YaBorder"));
        _body.Children.Add(Line("Chat, sked, aerei e giro d'ascolto", 14, true));
        Say("Stanno nel modulo VHF, che ha la sua procedura guidata. Lì scegli gli avvisi a video per gli sked e per chi ti scrive in chat, e se l'antenna fa il giro d'ascolto mentre chiami CQ (di serie no).");
        var note = Note();
        Button Open(string text, string page) { var b = new Button { Content = text }; b.Click += (_, _) => { StopTune(); note.Text = _w.Services?.OpenVhfGuide(page) ?? ""; }; return b; }
        Actions(Open("Procedura guidata del modulo VHF…", ""), Open("Solo gli avvisi di sked e chat…", "Alerts"));
        _body.Children.Add(note);
    }

    void OptionsPage()
    {
        Say("Di serie sono tutte spente: accendi solo quelle che ti servono.");
        Choices();
    }

    /// <summary>Le bande che un rotore serve: cambiando banda si comanda quello giusto.</summary>
    void RotorBands(YaContest.Radio.Rotators.RotorConfig c, string title)
    {
        _body.Children.Add(Line($"{title}: quali bande serve?", 14, true));
        var wrap = new WrapPanel();
        foreach (var b in StationBands.Everything.Where(b => _w.ChosenBands is not { } mine || mine.Contains(b) || c.Bands.Contains(b)))
        {
            var cb = new CheckBox { Content = StationBands.Label(b), IsChecked = c.Bands.Contains(b), Margin = new Thickness(0, 0, 14, 0), MinHeight = 28 };
            cb.IsCheckedChanged += (_, _) =>
            {
                c.Bands = StationBands.Sort(cb.IsChecked == true ? c.Bands.Append(b) : c.Bands.Where(x => x != b));
                _s.Save(); _w.Services?.RotorSetupChanged();
            };
            wrap.Children.Add(cb);
        }
        _body.Children.Add(wrap);
        _body.Children.Add(Line("Nessuna segnata = tutte. Se nessun rotore serve la banda in uso non si muove niente, e il programma lo dice.", 12, false, "YaMuted"));
    }
}
