// YA-CONTEST — GPL-3.0-or-later
// I sei temi di NBMODES-IC8TEM (widgets/NbmTheme.cpp, stesso autore, GPL-3): stessi nomi e stessi colori,
// riportati sulle risorse dell'interfaccia di YA-CONTEST (YaBg, YaPanel, YaText…). Cambio dal vivo, senza riavvio.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;

namespace YaContest.App;

public sealed class UiTheme
{
    public string Key { get; }
    public bool IsDark { get; }
    readonly Dictionary<string, Color> _v = new();

    public UiTheme(string key, string vars)
    {
        Key = key;
        foreach (var kv in vars.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            int i = kv.IndexOf(':');
            if (i > 0) _v[kv[..i]] = Color.Parse(kv[(i + 1)..]);
        }
        IsDark = Themes.Lightness(this["back"]) < 0.5;
    }

    /// <summary>Colore di NBMODES per nome di variabile (back, panel, fore, accent…).</summary>
    public Color this[string var] => _v.TryGetValue(var, out var c) ? c : Colors.Magenta;
}

public static class Themes
{
    // Colori copiati da NBMODES-IC8TEM widgets/NbmTheme.cpp (bozzetti Main.dc / Colori.dc), stessi nomi di variabile.
    // «WSJT-X classico» di NBMODES non ha colori propri (lascia l'aspetto di WSJT-X) e qui non serve.
    public static readonly IReadOnlyList<UiTheme> All = new[]
    {
        new UiTheme("Chiaro", "back:#F0F0F0;panel:#FFFFFF;card:#FFFFFF;head:#E6E8F0;border:#D5DCEA;fore:#000000;fore2:#1B2430;muted:#6D6D6D;bar:#1E293B;barborder:#2C384F;barfore:#E2E8F0;barmuted:#94A3B8;barbtn:#475569;accent:#1F6FD1;accentfore:#FFFFFF;accentsoft:#EBF5FF;pill:#FFFFFF;pillfore:#2554A0;pillborder:#D5DCEA;green:#139650;orange:#D97B00;warnbg:#FFF5DC;dcstd:#000000"),
        new UiTheme("Notte", "back:#0B1220;panel:#121B2E;card:#121B2E;head:#1A2640;border:#24314F;fore:#DBE4F5;fore2:#C3CEE3;muted:#7F8DB0;bar:#060B16;barborder:#24314F;barfore:#DBE4F5;barmuted:#7F8DB0;barbtn:#2E4870;accent:#5FA8FF;accentfore:#0B1220;accentsoft:#162846;pill:#1C2842;pillfore:#DBE4F5;pillborder:#24314F;green:#3DDC84;orange:#FFB340;warnbg:#4A3A1A;dcstd:#DBE4F5"),
        new UiTheme("Nero", "back:#000000;panel:#121212;card:#121212;head:#222222;border:#343434;fore:#EBEBEB;fore2:#D0D0D0;muted:#8C8C8C;bar:#0C0C0C;barborder:#343434;barfore:#EBEBEB;barmuted:#8C8C8C;barbtn:#444444;accent:#50B4FF;accentfore:#000000;accentsoft:#0E1E38;pill:#202020;pillfore:#EBEBEB;pillborder:#343434;green:#3CEB82;orange:#FFAA28;warnbg:#46340E;dcstd:#EBEBEB"),
        new UiTheme("Pastello azzurro", "back:#D3E6F9;panel:#F6FAFE;card:#F0F7FD;head:#C0DBF6;border:#C7E0F8;fore:#000000;fore2:#1B2430;muted:#5E6670;bar:#1E293B;barborder:#2C384F;barfore:#E2E8F0;barmuted:#94A3B8;barbtn:#475569;accent:#1F6FD1;accentfore:#FFFFFF;accentsoft:#E9F2FC;pill:#F0F7FD;pillfore:#2554A0;pillborder:#C7E0F8;green:#139650;orange:#D97B00;warnbg:#FFF5DC;dcstd:#000000"),
        new UiTheme("Malva", "back:#D8BAD2;panel:#FBF7FA;card:#F6EEF4;head:#CBA6C4;border:#DCC5D7;fore:#000000;fore2:#2A1F28;muted:#66575F;bar:#1E293B;barborder:#2C384F;barfore:#E2E8F0;barmuted:#94A3B8;barbtn:#475569;accent:#8A3F86;accentfore:#FFFFFF;accentsoft:#F3E6F1;pill:#F6EEF4;pillfore:#6E2F6B;pillborder:#DCC5D7;green:#139650;orange:#D97B00;warnbg:#FFF5DC;dcstd:#000000"),
        new UiTheme("Scia meteorica", "back:#161230;panel:#1C1740;card:#1C1740;head:#221C47;border:#3A3270;fore:#EEEBFA;fore2:#D9D4F0;muted:#B3ADD6;bar:#0E0B22;barborder:#3A3270;barfore:#EEEBFA;barmuted:#B3ADD6;barbtn:#3A3270;accent:#38BDF8;accentfore:#0E0B22;accentsoft:#0B2233;pill:#2B2160;pillfore:#EEEBFA;pillborder:#3A3270;green:#86EFAC;orange:#FB923C;warnbg:#3A2312;dcstd:#EEEBFA"),
    };

    /// <summary>Tema di partenza: «Notte», il più vicino al vecchio tema scuro di YA-CONTEST.</summary>
    public const string DefaultKey = "Notte";

    public static UiTheme Current { get; private set; } = Find(DefaultKey);

    /// <summary>Avvisa le finestre (mappe, band map, panadapter disegnati in codice) dopo un cambio di tema.</summary>
    public static event Action? Changed;

    public static UiTheme Find(string key) => All.First(t => t.Key == key);

    /// <summary>Nome del tema salvato → uno dei sei; i vecchi «dark»/«light» diventano «Notte»/«Chiaro».</summary>
    public static string Normalize(string? saved)
    {
        var s = (saved ?? "").Trim();
        if (s.Equals("light", StringComparison.OrdinalIgnoreCase)) return "Chiaro";
        if (s.Equals("dark", StringComparison.OrdinalIgnoreCase)) return "Notte";
        return All.FirstOrDefault(t => t.Key.Equals(s, StringComparison.OrdinalIgnoreCase))?.Key ?? DefaultKey;
    }

    public static double Lightness(Color c) => (Math.Max(c.R, Math.Max(c.G, c.B)) + Math.Min(c.R, Math.Min(c.G, c.B))) / 510.0;

    /// <summary>Mescola a con b (t = quota di b).</summary>
    public static Color Mix(Color a, Color b, double t) => Color.FromRgb(
        (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));

    public static Color WithAlpha(Color c, byte a) => Color.FromArgb(a, c.R, c.G, c.B);

    /// <summary>Colori dell'interfaccia di YA-CONTEST ricavati dal tema (nome risorsa → colore).</summary>
    public static Dictionary<string, Color> Resources(UiTheme t)
    {
        bool d = t.IsDark;
        return new Dictionary<string, Color>
        {
            // superfici e testi: corrispondenza diretta con NBMODES
            ["YaBg"] = t["back"],
            ["YaPanel"] = t["panel"],
            ["YaCard"] = t["card"],
            ["YaHead"] = t["head"],
            ["YaStrip"] = t["head"],          // striscia della radio = intestazioni delle sezioni in NBMODES
            ["YaBorder"] = t["border"],
            ["YaText"] = t["fore"],
            ["YaText2"] = t["fore2"],
            ["YaMuted"] = t["muted"],
            ["YaInput"] = t["panel"],         // campi come QLineEdit in NBMODES (fondo panel)
            // barra in alto e barra di stato: la barra blu scura di NBMODES, con i suoi testi chiari
            ["YaBar"] = t["bar"],
            ["YaBarBorder"] = t["barborder"],
            ["YaBarText"] = t["barfore"],
            ["YaBarMuted"] = t["barmuted"],
            ["YaBarBtn"] = t["barbtn"],
            ["YaBarAccent"] = d ? t["orange"] : Mix(t["orange"], Colors.White, 0.25),
            ["YaAccent"] = t["accent"],
            ["YaAccentFore"] = t["accentfore"],
            ["YaAccentSoft"] = t["accentsoft"],
            // stato dei QSO (moltiplicatori, nuovi, doppi)
            ["YaMult"] = t["orange"],
            ["YaMultBg"] = t["warnbg"],
            ["YaMult1"] = d ? Color.Parse("#FF6B6B") : Color.Parse("#C62828"),   // NBMODES non ha il rosso: come nel vecchio tema
            ["YaMult2"] = t["green"],
            ["YaNew"] = t["accent"],
            ["YaNewBg"] = t["accentsoft"],
            ["YaDupe"] = Mix(t["muted"], t["back"], d ? 0.15 : 0.1),
            // mappe (locatori, zone, stati USA): mare appena tinto dall'accento, linee e scritte dal tema
            ["YaMapBg"] = Mix(d ? t["bar"] : t["panel"], t["accent"], d ? 0.10 : 0.07),
            ["YaMapGrid"] = Mix(t["border"], t["accent"], d ? 0.10 : 0.05),
            ["YaMapLine"] = Mix(t["muted"], t["accent"], 0.25),
            ["YaMapLine2"] = Mix(t["muted"], d ? t["back"] : t["panel"], 0.25),
            ["YaMapText"] = t["muted"],
            ["YaMapTextStrong"] = t["fore"],
            ["YaMapWorked"] = Mix(d ? t["bar"] : t["panel"], t["green"], d ? 0.30 : 0.28),
        };
    }

    /// <summary>Applica il tema a tutta l'applicazione (risorse, variante chiara/scura di Fluent, finestre aperte).</summary>
    public static void Apply(string key)
    {
        var t = Find(Normalize(key));
        Current = t;
        if (Application.Current is not { } app) return;
        foreach (var (k, c) in Resources(t))
        {
            if (app.Resources.TryGetValue(k, out var o) && o is SolidColorBrush b && b.Color == c) continue;
            app.Resources[k] = new SolidColorBrush(c);
        }
        // controlli Fluent (menu, finestre di dialogo, DataGrid, schede…): variante chiara/scura e colori del tema
        var variant = t.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
        if (app.Styles.OfType<FluentTheme>().FirstOrDefault() is { } fluent)
        {
            var p = new ColorPaletteResources
            {
                Accent = t["accent"],
                RegionColor = t["back"],
                AltHigh = t["panel"],
                BaseHigh = t["fore"],
                ChromeMediumLow = t["panel"],
                ChromeLow = t["panel"],
                ChromeMedium = t["head"],
                ChromeHigh = t["border"],
                ChromeAltLow = t["fore2"],
                ListLow = t["accentsoft"],
                ListMedium = Mix(t["accentsoft"], t["accent"], 0.25),
            };
            fluent.Palettes[variant] = p;
        }
        app.RequestedThemeVariant = variant;
        Changed?.Invoke();
        // i controlli disegnati in codice leggono i colori in Render: si ridisegnano tutti
        if (app.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime dl)
            foreach (var w in dl.Windows)
                foreach (var v in w.GetVisualDescendants().Prepend(w))
                    v.InvalidateVisual();
    }

    /// <summary>Pennello del tema corrente (per i controlli disegnati in codice).</summary>
    public static IBrush Brush(string key, double opacity = 1) =>
        Application.Current is { } app && app.Resources.TryGetValue(key, out var o) && o is SolidColorBrush b
            ? (opacity >= 1 ? b : new SolidColorBrush(b.Color, opacity))
            : Brushes.Magenta;

    public static Color Col(string key) =>
        Application.Current is { } app && app.Resources.TryGetValue(key, out var o) && o is SolidColorBrush b ? b.Color : Colors.Magenta;
}
