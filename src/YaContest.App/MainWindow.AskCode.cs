// YA-CONTEST — GPL-3.0-or-later
// «NL» da una stazione del Labrador, nei contest dove Labrador e Terranova sono due moltiplicatori: una riga sotto i campi chiede quale. Il QSO è
// già nel log e il cursore resta dov'era: quello che si scrive va nei campi come sempre. Si sceglie col clic o con Alt+1 / Alt+2; non scegliendo,
// il QSO resta fra quelli da rivedere.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    readonly CodeAsks _codeAsks = new();
    readonly TextBlock _codeText = Ui.Text("", 13, true, "YaMult");
    readonly StackPanel _codeBtns = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
    readonly Border _codeBar = new() { IsVisible = false, BorderThickness = new Thickness(2), Padding = new Thickness(8, 2), CornerRadius = new CornerRadius(3) };
    long _codeId, _codeAt;   // QSO della domanda a video, e da quando

    Control CodeBar()
    {
        _codeText.VerticalAlignment = VerticalAlignment.Center; _codeText.Margin = new Thickness(0, 0, 12, 0);
        var wrap = new WrapPanel(); wrap.Children.Add(_codeText); wrap.Children.Add(_codeBtns);
        _codeBar.Child = wrap; _codeBar.Res(Border.BorderBrushProperty, "YaMult");
        ToolTip.SetTip(_codeBar, "In questo contest sono due moltiplicatori. Il QSO è già nel log: finché non scegli non dà il moltiplicatore ed è fra quelli da rivedere");
        return _codeBar;
    }

    /// <summary>QSO appena registrato: se ha una sigla da chiarire, la domanda va nella riga.</summary>
    void AskCode(Qso q)
    {
        if (_session is not { ReadOnly: false } s || !q.Counts || s.Engine.QuestionFor(q) is not { Open: true }) return;
        if (!_s.CodeAsk) { Toast(CodeQuestion.Pending(s.Engine, new[] { q })); return; }
        _codeAsks.Add(s, q.Id);
        ShowCode();
    }

    /// <summary>La prima domanda aperta; la riga sparisce se il QSO è stato corretto o cancellato, da qui o da un'altra postazione.</summary>
    void ShowCode()
    {
        if (_codeAsks.Now(_session, _session?.Engine, _session?.Log) is not { } now) { _codeBar.IsVisible = false; _codeId = 0; return; }
        if (_codeId == now.Id && _codeBar.IsVisible) return;
        _codeId = now.Id; _codeAt = Environment.TickCount64;
        _codeText.Text = now.Ask.Text;
        _codeBtns.Children.Clear();
        for (int i = 0; i < now.Ask.Choices.Count; i++)
        {
            var code = now.Ask.Choices[i].Code;
            Btn($"{now.Ask.Choices[i].Name} (Alt+{i + 1})", () => CodeAnswered(now.Id, code));
        }
        Btn("Decido dopo", () =>
        {
            _codeAsks.Done(now.Id); ShowCode();
            Toast($"{now.Ask.Call}: {now.Ask.Rule.Value} da decidere, è fra i QSO da rivedere. Si sceglie con Ctrl+tasto destro sul QSO");
        });
        _codeBar.IsVisible = true;

        void Btn(string text, Action click)
        {
            var b = new Button { Content = text, FontSize = 12, Padding = new Thickness(10, 2), Focusable = false };   // il cursore resta nel nominativo
            b.Click += (_, _) => click();
            _codeBtns.Children.Add(b);
        }
    }

    /// <summary>Alt+1, Alt+2 con la domanda a video. Appena comparsa non vale: il tasto tenuto giù risponderebbe anche alla domanda dopo.</summary>
    bool CodeKey(KeyEventArgs e)
    {
        if (!_codeBar.IsVisible || _codeAsks.Now(_session, _session?.Engine, _session?.Log) is not { } now || now.Id != _codeId) return false;
        if (now.Ask.ByShortcut(e.Key.ToString(), e.KeyModifiers == KeyModifiers.Alt) is not { } c) return false;
        if (Environment.TickCount64 - _codeAt > 400) CodeAnswered(now.Id, c.Code);
        return true;
    }

    void CodeAnswered(long id, string code)
    {
        _codeAsks.Done(id);
        if (_session is { } s && s.Log.FirstOrDefault(x => x.Id == id) is { } now && s.Engine.QuestionFor(now) is { } ask && ask.Answer != code && !Refused())
        {
            var q = CodeQuestion.With(now, code);
            s.Update(q); Services?.OnQsoUpdated(q);
            Toast(ask.Done(code));
        }
        ShowCode();
    }

    /// <summary>Voce del menu del log, con le risposte: per scegliere dopo o cambiare idea. Null se su questo QSO non c'è niente da chiedere.</summary>
    MenuItem? CodeItem(Qso q)
    {
        if (_session?.Engine.QuestionFor(q) is not { } ask) return null;
        var it = new MenuItem { Header = ask.Text + (ask.Answer is { } now ? $" (ora: {now})" : " (da decidere)") };
        foreach (var c in ask.Choices)
        {
            var m = new MenuItem { Header = c.Name }; m.Click += (_, _) => CodeAnswered(q.Id, c.Code); it.Items.Add(m);
        }
        return it;
    }
}
