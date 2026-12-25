// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Media;

namespace YaContest.Panadapter;

/// <summary>
/// Aiuti per i disegni che si ripetono molte volte al secondo (cascate, spettri, croce di sintonia); thread dell'interfaccia.
/// Comporre un testo costa molto più che disegnarlo: le scritte già composte si tengono e si riusano.
/// </summary>
public static class DrawCache
{
    const int Max = 400;
    static readonly Dictionary<(string, Typeface, double, IBrush), FormattedText> _texts = new();

    /// <summary>Testo composto, da non modificare. Il pennello deve essere sempre lo stesso oggetto, o la memoria non serve a nulla.</summary>
    public static FormattedText Text(string s, Typeface tf, double size, IBrush brush)
    {
        var key = (s, tf, size, brush);
        if (_texts.TryGetValue(key, out var ft)) return ft;
        if (_texts.Count >= Max) _texts.Clear();
        return _texts[key] = new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, size, brush);
    }

    /// <summary>Falso se il controllo è nascosto o la sua finestra è ridotta a icona: inutile ridisegnarlo.</summary>
    public static bool IsShown(Control c) => c.IsEffectivelyVisible && TopLevel.GetTopLevel(c) is { } t && (t as Window)?.WindowState != WindowState.Minimized;
}
