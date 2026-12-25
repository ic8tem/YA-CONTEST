// YA-CONTEST — GPL-3.0-or-later
// Traduzione automatica delle scritte (metodo di IP-TRX-CTRL e YA-NEC): pulsanti, menu, suggerimenti, intestazioni ed elenchi
// mostrano sempre il testo con un TextBlock, quindi basta seguire quello e il titolo delle finestre. Gli oggetti che contengono il
// testo (voci degli elenchi, Content, Header) restano in italiano: il codice che li confronta non cambia.
using Avalonia;
using Avalonia.Controls;

namespace YaContest.Core;

public static class LangUi
{
    static bool _installed;
    [ThreadStatic] static bool _busy;

    /// <summary>Da chiamare una volta all'avvio, dopo Lang.Init e prima di creare le finestre. In italiano non aggancia niente.</summary>
    public static void Install()
    {
        if (_installed || !Lang.Active) return;
        _installed = true;
        TextBlock.TextProperty.Changed.AddClassHandler<TextBlock>((o, e) => Replace(o, TextBlock.TextProperty, e.NewValue as string));
        Window.TitleProperty.Changed.AddClassHandler<Window>((o, e) => Replace(o, Window.TitleProperty, e.NewValue as string));
    }

    static void Replace(AvaloniaObject o, AvaloniaProperty p, string? text)
    {
        if (_busy || Lang.Try(text) is not { } t || t == text) return;
        _busy = true;
        try { o.SetCurrentValue(p, t); }   // non SetValue: il collegamento (binding) della scritta resta
        finally { _busy = false; }
    }
}
