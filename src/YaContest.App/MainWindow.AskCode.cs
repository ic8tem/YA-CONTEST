// YA-CONTEST — GPL-3.0-or-later
// «NL» da una stazione del Labrador, nei contest dove Labrador e Terranova sono due moltiplicatori: si chiede quale. Il QSO è già nel
// log e il messaggio finale è già partito: la domanda non ferma niente, e chiudendola resta fra i QSO da rivedere.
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
    readonly Queue<(ContestSession Session, long Id, bool Again)> _codeAsks = new();   // SO2R: un altro QSO può entrare mentre si risponde
    bool _codeAsking;

    /// <summary>QSO appena registrato, o scelto col tasto destro (<paramref name="again"/>: anche se si è già risposto).</summary>
    void AskCode(Qso q, bool again = false)
    {
        if (_session is not { ReadOnly: false } s || !again && !q.Counts || s.Engine.QuestionFor(q) is not { } ask || !again && !ask.Open) return;
        if (!again && !_s.CodeAsk) { Toast(CodeQuestion.Pending(s.Engine, new[] { q })); return; }
        _codeAsks.Enqueue((s, q.Id, again));
        if (_codeAsking) return;
        _codeAsking = true;
        Dispatcher.UIThread.Post(NextCode);   // dopo che la riga è stata pulita
    }

    void NextCode()
    {
        while (_codeAsks.TryDequeue(out var a))
        {
            if (_session != a.Session || a.Session.Log.FirstOrDefault(x => x.Id == a.Id) is not { } q || a.Session.Engine.QuestionFor(q) is not { } ask || !a.Again && !ask.Open) continue;
            var back = FocusManager?.GetFocusedElement() as Control;
            var d = new CodeQuestionDialog(ask);
            _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
            {
                if (d.Code is { } code) CodeAnswered(a.Session, a.Id, code);
                else if (ask.Open) Toast($"{ask.Call}: {ask.Rule.Value} da decidere, è fra i QSO da rivedere. Si sceglie con Ctrl+tasto destro sul QSO");
                (back ?? _call).Focus();
                NextCode();
            }));
            return;
        }
        _codeAsking = false;
    }

    void CodeAnswered(ContestSession s, long id, string code)
    {
        // mentre la domanda era aperta il QSO può essere stato corretto o cancellato (multi-operatore)
        if (_session != s || s.Log.FirstOrDefault(x => x.Id == id) is not { } now || s.Engine.QuestionFor(now) is not { } ask || ask.Answer == code || Refused()) return;
        var q = CodeQuestion.With(now, code);
        s.Update(q); Services?.OnQsoUpdated(q);
        Toast(ask.Done(code));
    }

    /// <summary>Voce del tasto destro sul log; null se su questo QSO non c'è niente da chiedere.</summary>
    MenuItem? CodeItem(Qso q)
    {
        if (_session?.Engine.QuestionFor(q) is not { } ask) return null;
        var it = new MenuItem { Header = ask.Text + (ask.Answer is { } now ? $" (ora: {now})" : " (da decidere)") };
        it.Click += (_, _) => { if (!Refused()) AskCode(q, again: true); };
        return it;
    }
}

/// <summary>Una domanda, un tasto per risposta. Invio e spazio non rispondono; Esc decide dopo e non ferma la trasmissione.</summary>
public sealed class CodeQuestionDialog : Window
{
    long _typing = Environment.TickCount64;   // ultimo tasto che non era una risposta

    /// <summary>La sigla scelta; null = da decidere.</summary>
    public string? Code { get; private set; }

    public CodeQuestionDialog(CodeQuestion ask)
    {
        Title = $"{ask.Call} ha mandato {ask.Rule.Value}"; Width = 480; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 10 };
        sp.Children.Add(Ui.Text(ask.Text, 16, true));
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        foreach (var c in ask.Choices)
        {
            var b = new Button { Content = $"{c.Name} ({CodeQuestion.Key(c)})", MinWidth = 150 };
            b.Click += (_, _) => { Code = c.Code; Close(); };
            row.Children.Add(b);
        }
        sp.Children.Add(row);
        var hint = Ui.Text("Il QSO è già nel log. Esc: decidi dopo, intanto non dà il moltiplicatore.", 12, false, "YaMuted"); hint.TextWrapping = TextWrapping.Wrap;
        sp.Children.Add(hint);
        Content = sp; Focusable = true;
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.KeyModifiers is not (KeyModifiers.None or KeyModifiers.Shift)) return;
            e.Handled = true;
            if (e.Key == Key.Escape) { Close(); return; }
            // la L di un nominativo che si stava già scrivendo non è una risposta
            if (Environment.TickCount64 - _typing > 400 && ask.ByKey(e.Key.ToString()) is { } c) { Code = c.Code; Close(); }
            else _typing = Environment.TickCount64;
        }, RoutingStrategies.Tunnel);
        Opened += (_, _) => Focus();
    }
}
