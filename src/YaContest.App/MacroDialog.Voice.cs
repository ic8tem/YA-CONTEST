// YA-CONTEST — GPL-3.0-or-later
// Finestra delle macro, sezione Fonia: progressivo detto dal programma e registrazione guidata, tutti e due da poter escludere.
using Avalonia.Controls;
using Avalonia.Layout;
using YaContest.Core.Audio;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class MacroDialog
{
    public const string NumberTip = "{NR}: dopo il file (e il nominativo, se è «composta») il programma dice il progressivo del QSO, cifra per cifra. Aggiungi {LOC} nel testo per dire anche il tuo locatore";
    CheckBox? _sayNumber, _guideOn;

    /// <summary>Casella «numero» di un tasto: accende e spegne {NR} nel suo testo.</summary>
    CheckBox NumberBox(TextBox txt)
    {
        var c = new CheckBox { IsChecked = SpokenNumber.Has(txt.Text), Content = "numero", IsVisible = _s.VoiceNumber };
        ToolTip.SetTip(c, NumberTip);
        c.IsCheckedChanged += (_, _) => { if (SpokenNumber.Has(txt.Text) != (c.IsChecked == true)) txt.Text = SpokenNumber.Set(txt.Text, c.IsChecked == true); };
        txt.TextChanged += (_, _) => c.IsChecked = SpokenNumber.Has(txt.Text);
        return c;
    }

    void VoiceRows()
    {
        _sayNumber = Row("Progressivo detto", new CheckBox { IsChecked = _s.VoiceNumber, Content = "I messaggi col segno «numero» dicono il progressivo" },
            "Cifra per cifra, con le registrazioni da 0 a 9 e con gli zeri davanti come in CW (comandi LZ e NOLZ). Se manca una registrazione il messaggio non parte e il programma lo dice. Spento: il numero lo dici tu.");
        var rec = new Button { Content = "Registra la voce…", IsVisible = _s.VoiceGuideOn };
        ToolTip.SetTip(rec, "Lettere, cifre, barra e messaggi F1–F12, uno alla volta col microfono del PC. Non trasmette mai");
        rec.Click += async (_, _) =>
        {
            Window? w = this; while (w != null && w is not MainWindow) w = w.Owner as Window;
            if (w is not MainWindow main) return;
            string Now(int i) => _s.Voice.GetValueOrDefault($"F{i}")?.WavPath ?? "";
            var before = Enumerable.Range(1, 12).ToDictionary(i => i, i => Now(i));
            await main.OpenVoiceGuide(this);
            foreach (var (i, was) in before)   // OK non deve rimettere il file di prima: nei campi, o nella copia dei generali se si sta cambiando un'altra serie
            {
                if (Now(i) == was) continue;
                if (_cur.From == MessageSource.General) _v[$"F{i}"].wav.Text = Now(i);
                else if (_genVoice.GetValueOrDefault($"F{i}") is { } g) g.WavPath = Now(i);
                else _genVoice[$"F{i}"] = new VoiceMessage { WavPath = Now(i) };
            }
            ShowUnder();
        };
        _guideOn = new CheckBox { IsChecked = _s.VoiceGuideOn, Content = "Tieni «Registra la voce…» qui e nel menu Impostazioni" };
        var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 }; p.Children.Add(rec); p.Children.Add(_guideOn);
        Row("Registrazione guidata", p);
    }

    void ApplyVoiceRows()
    {
        if (_sayNumber != null) _s.VoiceNumber = _sayNumber.IsChecked == true;
        if (_guideOn != null) _s.VoiceGuideOn = _guideOn.IsChecked == true;
    }
}
