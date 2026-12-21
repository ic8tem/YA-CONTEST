// YA-CONTEST — GPL-3.0-or-later
// Caratteri per porzione di finestra (Impostazioni › Caratteri e dimensione): ogni sezione della finestra principale
// (log, bandmap, check partial, testo ricevuto, punti, QTC, mappa, riga di inserimento) può avere la sua famiglia e
// la sua dimensione. La sezione si marca con PanelFontScope.SetKey sul suo contenitore; tutti i testi al suo interno
// (anche quelli creati dopo, come le righe del log o i nominativi del check) vengono ingranditi in proporzione al
// disegno originale e prendono la famiglia scelta. I controlli disegnati a mano (bandmap, mappa) leggono Factor/Family.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace YaContest.App;

/// <summary>Carattere scelto per una sezione: famiglia vuota = come il resto, dimensione 0 = automatica (quella di serie).</summary>
public sealed class PanelFont
{
    public string Family { get; set; } = "";
    public double Size { get; set; }
}

public static class PanelFontScope
{
    /// <summary>Sezioni personalizzabili: chiave, nome mostrato, dimensione di riferimento (il testo principale della sezione).</summary>
    public static readonly (string Key, string Name, double RefSize)[] Sections =
    {
        ("log", "Log", 13), ("spots", "Bandmap e cluster", 13), ("check", "Check partial", 14), ("digital", "Testo ricevuto (RTTY/CW)", 14),
        ("score", "Punti", 12), ("qtc", "QTC", 12), ("map", "Mappa", 12), ("entry", "Riga di inserimento (nominativo e scambio)", 22),
    };

    /// <summary>Sezione a cui appartiene un controllo (proprietà ereditata dai figli).</summary>
    public static readonly AttachedProperty<string?> KeyProperty =
        AvaloniaProperty.RegisterAttached<Control, string?>("Key", typeof(PanelFontScope), null, inherits: true);

    /// <summary>Valori di disegno originali di un controllo, presi la prima volta che lo si incontra.</summary>
    sealed class Orig
    {
        public bool HasSize; public double Size;
        public bool HasFamily, FamilyLocal; public FontFamily? Family;
        public double Width = double.NaN, Height = double.NaN, MinWidth = double.NaN;
    }
    static readonly AttachedProperty<Orig?> OrigProperty =
        AvaloniaProperty.RegisterAttached<Control, Orig?>("Orig", typeof(PanelFontScope));

    static Dictionary<string, PanelFont> _fonts = new();
    static bool _installed;

    public static void SetKey(Control c, string key) => c.SetValue(KeyProperty, key);
    public static string? GetKey(Control c) => c.GetValue(KeyProperty);

    /// <summary>Collega le scelte delle impostazioni; la prima volta aggancia anche i controlli che compaiono dopo.</summary>
    public static void Init(Settings s)
    {
        _fonts = s.PanelFonts ??= new();
        if (_installed) return;
        _installed = true;
        Control.LoadedEvent.AddClassHandler<Control>((c, _) => Apply(c));
        // i testi del log (DataGrid) cambiano contenuto senza ricaricarsi: basta averli presi al primo caricamento
    }

    public static double RefSize(string key) => Sections.FirstOrDefault(x => x.Key == key).RefSize is var r and > 0 ? r : 12;

    /// <summary>Fattore di ingrandimento della sezione (1 = come di serie).</summary>
    public static double FactorFor(string? key) =>
        key != null && _fonts.TryGetValue(key, out var f) && f.Size > 0 ? Math.Clamp(f.Size / RefSize(key), 0.4, 4) : 1;

    public static FontFamily? FamilyFor(string? key) =>
        key != null && _fonts.TryGetValue(key, out var f) && !string.IsNullOrWhiteSpace(f.Family) ? Ui.Family(f.Family) : null;

    /// <summary>Fattore per un controllo disegnato a mano (bandmap, mappa).</summary>
    public static double Factor(Visual v) => v is Control c ? FactorFor(GetKey(c)) : 1;
    public static FontFamily? Family(Visual v) => v is Control c ? FamilyFor(GetKey(c)) : null;

    /// <summary>Riapplica a tutta la finestra dopo un cambio di impostazioni (senza riavvio).</summary>
    public static void Refresh(Visual root)
    {
        foreach (var v in root.GetVisualDescendants().Prepend(root))
            if (v is Control c)
            {
                Apply(c);
                c.InvalidateMeasure(); c.InvalidateVisual();
            }
    }

    /// <summary>Contenitore di una sezione: dimensione e famiglia ereditate dai figli che non ne hanno una propria.</summary>
    static void ApplyRoot(Control c, string key)
    {
        double k = FactorFor(key);
        var fam = FamilyFor(key);
        c.ClearValue(TextElement.FontSizeProperty);
        c.ClearValue(TextElement.FontFamilyProperty);
        if (Math.Abs(k - 1) > 0.001) c.SetValue(TextElement.FontSizeProperty, c.GetValue(TextElement.FontSizeProperty) * k);
        if (fam != null) c.SetValue(TextElement.FontFamilyProperty, fam);
    }

    static void Apply(Control c)
    {
        var key = GetKey(c);
        var o = c.GetValue(OrigProperty);
        if (key == null && o == null) return;
        if (key != null && c.IsSet(KeyProperty)) { ApplyRoot(c, key); return; }
        if (c is not (TextBlock or TemplatedControl)) return;
        if (o == null)
        {
            // prima volta: si ricordano solo i valori propri (non ereditati), che sono il disegno della sezione
            o = new Orig();
            var sizeProp = c is TextBlock ? TextBlock.FontSizeProperty : TemplatedControl.FontSizeProperty;
            var famProp = c is TextBlock ? TextBlock.FontFamilyProperty : TemplatedControl.FontFamilyProperty;
            if (c.IsSet(sizeProp)) { o.HasSize = true; o.Size = c.GetValue(sizeProp); }
            if (c.IsSet(famProp))
            {
                o.HasFamily = true; o.Family = c.GetValue(famProp);
                o.FamilyLocal = c.GetDiagnosticPriority(famProp) == Avalonia.Data.BindingPriority.LocalValue;
            }
            if (c is TextBox)
            {
                if (c.IsSet(Avalonia.Layout.Layoutable.WidthProperty)) o.Width = c.Width;
                if (c.IsSet(Avalonia.Layout.Layoutable.HeightProperty)) o.Height = c.Height;
                if (c.IsSet(Avalonia.Layout.Layoutable.MinWidthProperty)) o.MinWidth = c.MinWidth;
            }
            if (!o.HasSize && !o.HasFamily && double.IsNaN(o.Width) && double.IsNaN(o.Height) && double.IsNaN(o.MinWidth)) return;
            c.SetValue(OrigProperty, o);
        }
        double k = FactorFor(key);
        var fam = FamilyFor(key);
        var sp = c is TextBlock ? TextBlock.FontSizeProperty : TemplatedControl.FontSizeProperty;
        var fp = c is TextBlock ? TextBlock.FontFamilyProperty : TemplatedControl.FontFamilyProperty;
        if (o.HasSize) c.SetValue(sp, Math.Round(o.Size * k, 1));
        if (o.HasFamily)
        {
            if (fam != null) c.SetValue(fp, fam);
            else if (o.FamilyLocal) c.SetValue(fp, o.Family!);
            else c.ClearValue(fp);   // veniva da uno stile (.mono): torna a seguirlo
        }
        if (!double.IsNaN(o.Width)) c.Width = Math.Round(o.Width * k);
        if (!double.IsNaN(o.Height)) c.Height = Math.Round(o.Height * Math.Max(1, k));
        if (!double.IsNaN(o.MinWidth)) c.MinWidth = Math.Round(o.MinWidth * k);
    }

    static Avalonia.Data.BindingPriority GetDiagnosticPriority(this AvaloniaObject o, AvaloniaProperty p) =>
        Avalonia.Diagnostics.AvaloniaObjectExtensions.GetDiagnostic(o, p).Priority;
}
