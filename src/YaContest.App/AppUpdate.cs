// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;

namespace YaContest.App;

/// <summary>
/// Aggiornamento dell'applicazione: legge le release di GitHub (anche le prerelease), al massimo una volta al giorno all'avvio
/// o a mano dal menu. Su Windows scarica il setup giusto (win-x64 o win7-x86) e lo avvia; altrove apre la pagina della release.
/// </summary>
public sealed partial class AppServices
{
    const string ReleasesApi = "https://api.github.com/repos/ic8tem/YA-CONTEST/releases?per_page=15";

    public sealed record AppRelease(System.Version Version, string Tag, string PageUrl, string? SetupUrl, string? SetupName, string Notes);

    /// <summary>Versione più alta tra le release pubblicate (bozze escluse); null se non si legge.</summary>
    public static AppRelease? PickLatest(string json, string setupSuffix)
    {
        using var doc = JsonDocument.Parse(json);
        AppRelease? best = null;
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var d) && d.GetBoolean()) continue;
            var tag = r.GetProperty("tag_name").GetString() ?? "";
            if (!System.Version.TryParse(tag.TrimStart('v', 'V'), out var v)) continue;
            string? url = null, name = null;
            if (r.TryGetProperty("assets", out var assets))
                foreach (var a in assets.EnumerateArray())
                {
                    var n = a.GetProperty("name").GetString() ?? "";
                    if (n.EndsWith(setupSuffix, StringComparison.OrdinalIgnoreCase)) { name = n; url = a.GetProperty("browser_download_url").GetString(); }
                }
            var rel = new AppRelease(v, tag, r.GetProperty("html_url").GetString() ?? "", url, name, r.TryGetProperty("body", out var b) ? b.GetString() ?? "" : "");
            if (best == null || v > best.Version) best = rel;
        }
        return best;
    }

    static string SetupSuffix() =>
        RuntimeInformation.ProcessArchitecture == Architecture.X86 || Environment.OSVersion.Version.Major < 10 ? "-win7-x86-setup.exe" : "-win-x64-setup.exe";

    /// <summary>All'avvio: controlla se l'ultimo controllo ha più di un giorno (si può spegnere nelle impostazioni).</summary>
    /// <summary>
    /// All'avvio (dopo 15 s) e poi ogni 6 ore finché il programma resta aperto: una versione uscita in giornata si vede
    /// subito al riavvio. Si spegne in Aiuto › Controllo automatico degli aggiornamenti.
    /// </summary>
    void ScheduleAppUpdateCheck()
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(15)).ConfigureAwait(false);
            while (true)
            {
                if (_s.AutoCheckAppUpdates) { try { await CheckAppUpdateAsync(false).ConfigureAwait(false); } catch { } }
                await Task.Delay(TimeSpan.FromHours(6)).ConfigureAwait(false);
            }
        });
    }

    string _offered = "";

    public async Task CheckAppUpdateAsync(bool manual)
    {
        AppRelease? rel;
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST/" + Version);
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            rel = PickLatest(await http.GetStringAsync(ReleasesApi), SetupSuffix());
            _s.LastAppUpdateCheck = DateTime.UtcNow; try { _s.Save(); } catch { }
        }
        catch (Exception ex)
        {
            Diagnostics.Write("Controllo aggiornamenti", ex);
            if (manual) _w.Toast("Controllo aggiornamenti non riuscito: " + ErrorText.Of(ex));
            return;
        }
        var mine = System.Version.TryParse(Version, out var mv) ? mv : new System.Version(0, 0, 0);
        if (rel == null || rel.Version <= mine)
        {
            if (manual) _w.Toast($"YA-CONTEST {Version} è l'ultima versione");
            return;
        }
        if (!manual && (_s.SkipAppVersion == rel.Tag || _offered == rel.Tag)) return;   // «Più tardi»: non di nuovo nella stessa sessione
        _offered = rel.Tag;
        Dispatcher.UIThread.Post(() => ShowUpdateDialog(rel));
    }

    void ShowUpdateDialog(AppRelease rel)
    {
        bool win = OperatingSystem.IsWindows() && rel.SetupUrl != null;
        var w = new Window { Title = "Aggiornamento di YA-CONTEST", Width = 520, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var status = new TextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var go = new Button { Content = win ? "Scarica e installa" : "Apri la pagina della release", IsDefault = true };
        var later = new Button { Content = "Più tardi", IsCancel = true };
        var skip = new Button { Content = "Salta questa versione" };
        later.Click += (_, _) => w.Close();
        skip.Click += (_, _) => { _s.SkipAppVersion = rel.Tag; try { _s.Save(); } catch { } w.Close(); };
        go.Click += async (_, _) =>
        {
            if (!win) { _ = w.Launcher.LaunchUriAsync(new Uri(rel.PageUrl)); w.Close(); return; }
            go.IsEnabled = skip.IsEnabled = false;
            status.Text = "Scarico " + rel.SetupName + "…";
            try
            {
                var path = Path.Combine(Path.GetTempPath(), rel.SetupName!);
                using (var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) })
                {
                    http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST/" + Version);
                    var data = await http.GetByteArrayAsync(rel.SetupUrl);
                    await File.WriteAllBytesAsync(path, data);
                }
                status.Text = "Avvio l'installazione: YA-CONTEST si chiude.";
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                await Task.Delay(800);
                w.Close(); _w.Close();
            }
            catch (Exception ex)
            {
                Diagnostics.Write("Scaricamento aggiornamento", ex);
                status.Text = "Non riuscito: " + ErrorText.Of(ex) + ". Puoi scaricarlo dalla pagina della release.";
                go.Content = "Apri la pagina della release"; go.IsEnabled = true; win = false;
            }
        };
        var notes = rel.Notes.Length > 600 ? rel.Notes[..600] + "…" : rel.Notes;
        w.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20), Spacing = 12,
            Children =
            {
                new TextBlock { Text = $"È disponibile YA-CONTEST {rel.Version.ToString(3)} (tu hai la {Version}).", FontWeight = Avalonia.Media.FontWeight.Bold, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                new TextBlock { Text = notes, TextWrapping = Avalonia.Media.TextWrapping.Wrap, IsVisible = notes.Length > 0 },
                new TextBlock { Text = win ? "Il log e le impostazioni restano: l'installazione sostituisce solo il programma." : "Scarica il pacchetto del tuo sistema dalla pagina della release.", TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                status,
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { skip, later, go } },
            },
        };
        _ = w.ShowDialog(_w);
    }
}
