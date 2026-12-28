// YA-CONTEST — GPL-3.0-or-later
// Vetrina delle traduzioni: apre tutte le finestre senza schermo (Avalonia.Headless) nella lingua chiesta, le fotografa e scrive
//  - i testi con parole italiane rimasti in italiano (IT), da cercare nel codice o in tools/lingue/escludi.txt;
//  - i pulsanti e le intestazioni in cui il testo non entra (STRETTO).
// Uso: XDG_CONFIG_HOME=<cartella di prova> dotnet run -c Release -- <lingua> <cartella delle foto> [log.yalog contestId]
//      variabile TUTTI=1: elenca tutti i testi mostrati; NONTRAD=1: solo quelli che la traduzione non ha riconosciuto.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Avalonia.VisualTree;
using YaContest.App;
using YaContest.Core;
using YaContest.Core.Contest;
using YaContest.Core.Model;

string code = args[0], outDir = args[1];
Directory.CreateDirectory(outDir);
AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();

var chiavi = new HashSet<string>(File.ReadAllLines(Path.Combine(Lang.DataDir, "chiavi.txt")));
var tradotti = code == "it" ? new() : new HashSet<string>(File.ReadAllLines(Path.Combine(Lang.DataDir, code + ".txt")).Where(l => l.Contains('\t')).Select(l => l.Split('\t')[1].Replace("\\n", "\n")));
var visti = new HashSet<string>(); int cattivi = 0, stretti = 0;
var italiano = new Regex(@"\b(il|lo|la|gli|le|un|una|di|del|della|dei|delle|che|non|con|per|nel|nella|sul|sulla|dal|dalla|alla|allo|al|ai|si|da|senza|ogni|dopo|prima|tutt[oiae]|quest[oa]|nessun[oa]?|solo|anche|scegli|apri|chiudi|modo|banda|bande|punti|ora|ore|inizio|fine|nuov[oa])\b", RegexOptions.IgnoreCase);

void Esamina(string dove, string? s, Control? c)
{
    if (string.IsNullOrWhiteSpace(s) || !visti.Add(s)) return;
    if (Environment.GetEnvironmentVariable("TUTTI") == "1") Console.WriteLine($"  {dove}: {s.Replace("\n", "\\n")}");
    if (code == "it" || tradotti.Contains(s)) return;
    if (Environment.GetEnvironmentVariable("NONTRAD") == "1" && Lang.Try(s) == null && Regex.IsMatch(s, "[a-zà-ù]{3}")) Console.WriteLine($"NONTRAD {dove}: {s.Replace("\n", "\\n")}");
    if (chiavi.Contains(s.Replace("\n", "\\n")) && Lang.Try(s) is { } t && t != s || italiano.Matches(s).Count >= 2 || italiano.IsMatch(s) && code is not ("es" or "pt" or "pt-br" or "fr" or "ro"))
    { cattivi++; Console.WriteLine($"IT      {dove}: {s.Replace("\n", "\\n")}"); }
}

void Giro() { for (int i = 0; i < 6; i++) { Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(); } }

void Testi(string nome, Window w)
{
    Esamina(nome, w.Title, null);
    foreach (var v in w.GetVisualDescendants().OfType<Control>())
    {
        if (v is TextBlock tb && tb.IsEffectivelyVisible)
        {
            Esamina(nome, tb.Text, tb);
            // pulsanti, linguette e intestazioni: lo spazio che serve contro quello che c'è
            var host = tb.FindAncestorOfType<Button>() as Control ?? (Control?)tb.FindAncestorOfType<TabItem>() ?? tb.FindAncestorOfType<DataGridColumnHeader>();
            if (host != null && !string.IsNullOrEmpty(tb.Text) && tb.TextWrapping == Avalonia.Media.TextWrapping.NoWrap)
            {
                var prova = new TextBlock { FontFamily = tb.FontFamily, FontSize = tb.FontSize, FontWeight = tb.FontWeight };
                prova.SetValue(TextBlock.TextProperty, tb.Text); prova.Measure(Size.Infinity);
                if (prova.DesiredSize.Width > tb.Bounds.Width + 1.5 || tb.Bounds.Width > host.Bounds.Width + 1.5)
                { stretti++; Console.WriteLine($"STRETTO {nome}: «{tb.Text}» serve {prova.DesiredSize.Width:0}, c'è {Math.Min(tb.Bounds.Width, host.Bounds.Width):0}"); }
            }
        }
        if (ToolTip.GetTip(v) is string tip) Esamina(nome + " (sugg.)", Lang.T(tip), null);
        if (v is ComboBox cb && cb.ItemsSource != null) foreach (var x in cb.ItemsSource) if (x is string sx) Esamina(nome + " (elenco)", Lang.T(sx), null);
        if (v is Avalonia.Controls.Menu m) Menu(nome, m.ItemsSource);
        if (v is Button { Flyout: MenuFlyout mf }) Menu(nome, mf.ItemsSource ?? mf.Items);
    }
}
void Menu(string nome, System.Collections.IEnumerable? voci)
{
    if (voci == null) return;
    foreach (var o in voci) if (o is MenuItem mi) { if (mi.Header is string h) Esamina(nome + " (menu)", Lang.T(h), null); if (mi.ItemsSource != null) Menu(nome, mi.ItemsSource); }
}

void Foto(string nome, Window w, string suff = "")
{
    Giro();
    Testi(nome, w);
    w.CaptureRenderedFrame()?.Save(Path.Combine(outDir, $"{code}-{nome}{suff}.png"));
}

void Finestra(string nome, Func<Window> crea)
{
    try
    {
        var w = crea(); w.Show(); Giro();
        var tabs = w.GetVisualDescendants().OfType<TabControl>().FirstOrDefault();
        if (tabs is { Items.Count: > 1 }) for (int i = 0; i < tabs.Items.Count; i++) { tabs.SelectedIndex = i; Foto(nome, w, "-" + (i + 1)); }
        else Foto(nome, w);
        w.Close(); Giro();
    }
    catch (Exception ex) { Console.WriteLine($"ERRORE  {nome}: {ex.GetType().Name} {ex.Message} {ex.StackTrace?.Split('\n').FirstOrDefault()}"); }
}

var s = Settings.Load();
if (s.Station.Call.Length == 0) { s.Station.Call = "IK8ABC"; s.Station.Locator = "JN70FQ"; s.Station.CqZone = 15; s.Station.ItuZone = 28; }
if (args.Length > 3) { s.LastLogFile = args[2]; s.LastContest = args[3]; }
var main = new MainWindow(s) { Width = 1600, Height = 900, WindowState = WindowState.Normal };
main.Show(); Giro(); Thread.Sleep(500); Giro();
main.Width = 1600; main.Height = 900; Foto("principale", main);
foreach (var tc in main.GetVisualDescendants().OfType<TabControl>().ToList()) for (int i = 0; i < tc.Items.Count; i++) { tc.SelectedIndex = i; Giro(); Testi("principale", main); }
Foto("principale", main, "-b");
var ses = main.Session!; var svc = main.Services!;
Finestra("stazione", () => new StationDialog(s, main.Cty));
Finestra("dati-contest", () => new ContestHeaderDialog(s, ses.Def.Id, ses.Def.Name, ses.Def, true, main.Cty));
Finestra("radio", () => new RadioDialog(s, main));
Finestra("rete", () => new NetworkDialog(s, ses.Def, svc.ScoreUploadStatus));
Finestra("macro", () => new MacroDialog(s));
Finestra("nuovo-contest", () => new ContestPicker(main.Definitions));
if (ses.Log.Count > 0) Finestra("modifica-qso", () => new QsoEditDialog(ses.Log[^1], ses));
Finestra("tasti", () => new HelpDialog());
Finestra("crediti", () => new AboutDialog());
Finestra("regolamenti", () => new RulesChangedDialog());
Finestra("caratteri", () => new FontDialog(s));
Finestra("disposizione", () => new LayoutDialog(s));
// la tastiera CW si chiude da sola senza un keyer: non si può fotografare qui
Finestra("invio-log", () => new SendLogWindow(ses, s));
Finestra("rate", () => new RateWindow(main));
Finestra("ore", () => new OffTimeWindow(main));
Finestra("moltiplicatori", () => new MultWindow(main));
Finestra("edi", () => new EdiPackageWindow(main, svc));
Finestra("panadapter", () => new PanadapterWindow(svc, main));
Finestra("manuale", () => new ManualWindow());
Finestra("rumore", () => new NoticeDialog("Riduzione del rumore in SSB", MainWindow.DenoiseNotice));
Finestra("rotori", () => new RotorsDialog(s));
Finestra("qso-prova", () => new TestQsosDialog(DateTime.UtcNow, 3, () => { }));
Finestra("vhf-impostazioni", () => new YaContest.Vhf.VhfSettingsDialog(new YaContest.Vhf.VhfSettings()));
Finestra("vhf-sked", () => new YaContest.Vhf.SkedDialog(null, _ => ""));
Finestra("vhf", () => new YaContest.Vhf.VhfWindow());
Console.WriteLine($"{code}: {visti.Count} testi, {cattivi} da guardare, {stretti} stretti");
Environment.Exit(0);
