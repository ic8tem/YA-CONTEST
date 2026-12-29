// YA-CONTEST — GPL-3.0-or-later
// I sei temi di NBMODES-IC8TEM (widgets/NbmTheme.cpp, stesso autore, GPL-3): stessi nomi e stessi colori,
// riportati sulle risorse dell'interfaccia di YA-CONTEST (YaBg, YaPanel, YaText…). Cambio dal vivo, senza riavvio.
// Dopo i sei, tre temi propri di YA-CONTEST (Arancione, Verde, Rosso), tutti scuri, con la stessa struttura.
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

    /// <summary>Colore facoltativo del tema (new, newbg, mult1): se manca vale il ricavato standard.</summary>
    public Color Or(string var, Color fallback) => _v.TryGetValue(var, out var c) ? c : fallback;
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
        new UiTheme("Malva", "back:#D8BAD2;panel:#FBF7FA;card:#F6EEF4;head:#CBA6C4;border:#DCC5D7;fore:#000000;fore2:#2A1F28;muted:#66575F;bar:#1E293B;barborder:#2C384F;barfore:#E2E8F0;barmuted:#94A3B8;barbtn:#475569;accent:#8A3F86;accentfore:#FFFFFF;accentsoft:#F3E6F1;pill:#F6EEF4;pillfore:#6E2F6B;pillborder:#DCC5D7;green:#139650;orange:#D97B00;warnbg:#FFF5DC;new:#1F6FD1;newbg:#E9F2FC;dcstd:#000000"),
        new UiTheme("Scia meteorica", "back:#161230;panel:#1C1740;card:#1C1740;head:#221C47;border:#3A3270;fore:#EEEBFA;fore2:#D9D4F0;muted:#B3ADD6;bar:#0E0B22;barborder:#3A3270;barfore:#EEEBFA;barmuted:#B3ADD6;barbtn:#3A3270;accent:#38BDF8;accentfore:#0E0B22;accentsoft:#0B2233;pill:#2B2160;pillfore:#EEEBFA;pillborder:#3A3270;green:#86EFAC;orange:#FB923C;warnbg:#3A2312;dcstd:#EEEBFA"),
        // Temi propri di YA-CONTEST, scuri per le lunghe sessioni. Quando l'accento del tema coincide con un colore
        // di stato, le variabili facoltative new/newbg/mult1 tengono distinti i significati:
        // nuovo (new), molt. (mult1, rosso), molt.2 (green), avvisi e moltiplicatori (orange), doppio (grigio dal muted).
        // Arancione: brace calda; accento arancio per i comandi, avvisi in giallo oro, «nuovo» in celeste.
        new UiTheme("Arancione", "back:#16100B;panel:#20170F;card:#20170F;head:#2C2015;border:#4A3524;fore:#F5E8DA;fore2:#E3D0BC;muted:#B39B86;bar:#0E0905;barborder:#4A3524;barfore:#F5E8DA;barmuted:#B39B86;barbtn:#5C3F25;accent:#FF8C3A;accentfore:#16100B;accentsoft:#3B2413;pill:#2C2015;pillfore:#F5E8DA;pillborder:#4A3524;green:#86E09A;orange:#FFD15C;warnbg:#3F3110;new:#7DD3FC;newbg:#0F2A36;mult1:#FF6B6B;dcstd:#F5E8DA"),
        // Verde: console radar; testo verde-grigio poco saturo, molt.2 in verde acceso (diverso dall'accento), «nuovo» in celeste.
        new UiTheme("Verde", "back:#06110B;panel:#0B1A11;card:#0B1A11;head:#112618;border:#1E3F29;fore:#DCEBE0;fore2:#BFD8C6;muted:#86A891;bar:#030A06;barborder:#1E3F29;barfore:#DCEBE0;barmuted:#86A891;barbtn:#225238;accent:#3DDC84;accentfore:#06110B;accentsoft:#123222;pill:#112618;pillfore:#DCEBE0;pillborder:#1E3F29;green:#74F25C;orange:#FFB547;warnbg:#3E2E10;new:#7FD8FF;newbg:#0E2A38;mult1:#FF6B6B;dcstd:#DCEBE0"),
        // Rosso: notte, poca luce blu; accento rosso scuro per i comandi, molt. in rosso vivo, «nuovo» in celeste, avvisi in arancio.
        new UiTheme("Rosso", "back:#110606;panel:#1A0A0A;card:#1A0A0A;head:#271010;border:#46201C;fore:#F2D6C8;fore2:#E2BCAA;muted:#B48C80;bar:#0A0303;barborder:#46201C;barfore:#F2D6C8;barmuted:#B48C80;barbtn:#5E2622;accent:#EC5446;accentfore:#160606;accentsoft:#3A1310;pill:#271010;pillfore:#F2D6C8;pillborder:#46201C;green:#6FDC6A;orange:#FF9A3C;warnbg:#3E230C;new:#6FB4FF;newbg:#10243A;mult1:#FF4D4D;dcstd:#F2D6C8"),
    };

    /// <summary>Tema di partenza: «Notte», il più vicino al vecchio tema scuro di YA-CONTEST.</summary>
    public const string DefaultKey = "Notte";

    public static UiTheme Current { get; private set; } = Find(DefaultKey);

    /// <summary>Avvisa le finestre (mappe, band map, panadapter disegnati in codice) dopo un cambio di tema.</summary>
    public static event Action? Changed;

    public static UiTheme Find(string key) => All.First(t => t.Key == key);

    /// <summary>Nome del tema salvato → uno dei temi di All; i vecchi «dark»/«light» diventano «Notte»/«Chiaro».</summary>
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

    /// <summary>Grigio neutro della stessa luminosità.</summary>
    static Color Grey(Color c) { var y = (byte)Math.Round(0.299 * c.R + 0.587 * c.G + 0.114 * c.B); return Color.FromRgb(y, y, y); }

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
            // stato dei QSO, colori di N1MM: verde due moltiplicatori, rosso uno, blu da collegare, grigio già collegato
            ["YaMult"] = t["orange"],
            ["YaMultBg"] = t["warnbg"],
            ["YaMult1"] = t.Or("mult1", d ? Color.Parse("#FF6B6B") : Color.Parse("#C62828")),   // NBMODES non ha il rosso: come nel vecchio tema
            ["YaMult2"] = t["green"],
            ["YaNew"] = t.Or("new", t["accent"]),
            ["YaNewBg"] = t.Or("newbg", t["accentsoft"]),
            ["YaDupe"] = Grey(Mix(t["muted"], t["back"], d ? 0.15 : 0.1)),   // già collegato: grigio in ogni tema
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
