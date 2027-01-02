// YA-CONTEST — GPL-3.0-or-later
// Le regole dei contest si aggiornano da sole da GitHub: un pacchetto firmato dall'autore, mai durante una gara (docs/PUBBLICARE.md).
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using YaContest.Core.Diag;
using YaContest.Core.Update;

namespace YaContest.App;

public sealed partial class AppServices
{
    static RulesFolder RulesPacks => new(Path.Combine(Settings.ConfigDir, "regole"));
    static System.Version ProgramVersion => System.Version.TryParse(Version, out var v) ? v : new System.Version(0, 0, 0);

    /// <summary>Le regole del programma, o il pacchetto scaricato se è più nuovo e supera i controlli; sopra, le definizioni dell'utente.</summary>
    public static RulesSource LoadRules(Settings s)
    {
        var data = Path.Combine(AppContext.BaseDirectory, "data");
        RulesData? pack = null;
        try { pack = RulesPacks.Best(Updater.BuiltInKey(), ProgramVersion, Math.Max(s.SkipRules, RulesData.FromFolder(data).Manifest.Number), m => Diagnostics.Trace(LogTopic.All, "Regole", m)); }
        catch (Exception ex) { Diagnostics.Write("Regole scaricate", ex); }   // restano quelle del programma
        return new RulesSource(data, pack, Path.Combine(Settings.ConfigDir, "contest"));
    }

    bool _rulesBusy;

    void ScheduleRulesUpdate() => _ = Task.Run(async () =>
    {
        await Task.Delay(TimeSpan.FromSeconds(45)).ConfigureAwait(false);   // dopo il controllo del programma
        await UpdateLoop.Run(() => _s.RulesAutoUpdate, InContestAsync, () => UpdateRulesAsync(false), Task.Delay).ConfigureAwait(false);
    });

    /// <summary>Cerca un pacchetto di regole più nuovo, lo controlla e lo mette in uso. Da solo parla soltanto se qualcosa è cambiato.</summary>
    /// <returns>Com'è andata, da scrivere accanto al pulsante.</returns>
    public async Task<string> UpdateRulesAsync(bool manual)
    {
        string Say(string t, bool always = false) { if (manual || always) _w.Toast(t); return t; }
        if (_rulesBusy) return Say("Controllo delle regole già in corso");
        if (Updater.BuiltInKey() is not { } key) return Say("Questa versione non ha la chiave dell'autore: le regole nuove arrivano con le versioni del programma");
        if (await InContestAsync().ConfigureAwait(false)) return Say("C'è un contest in corso: le regole si aggiornano quando è finito");
        _rulesBusy = true;
        try
        {
            int have = await Dispatcher.UIThread.InvokeAsync(() => _w.Rules.Active.Manifest.Number);
            if (!manual) have = Math.Max(have, _s.SkipRules);   // tornato alle regole del programma: si aspetta il pacchetto dopo
            using var http = Http(TimeSpan.FromMinutes(3));
            using var stop = new CancellationTokenSource();
            using var watch = new Timer(async _ => { if (await InContestAsync().ConfigureAwait(false)) try { stop.Cancel(); } catch (ObjectDisposedException) { } }, null, 10000, 10000);
            var got = await Task.Run(() => RulesFeed.UpdateAsync(http, Updater.RulesApi, RulesPacks, key, ProgramVersion, have, stop.Token)).ConfigureAwait(false);
            _s.LastRulesCheck = DateTime.UtcNow;
            if (got == null) { try { _s.Save(); } catch { } return Say("Le regole dei contest sono già le ultime"); }
            if (await InContestAsync().ConfigureAwait(false)) return Say("Regole nuove scaricate: si usano dal prossimo avvio, adesso c'è un contest in corso");
            return await Dispatcher.UIThread.InvokeAsync(() =>
            {
                _s.SkipRules = 0;
                var names = _w.ReloadRules();
                _s.RulesNews = $"{_w.Rules.Active.Manifest.Title}: " + (names.Count == 0 ? "nessun contest cambiato" : string.Join(", ", names));
                try { _s.Save(); } catch { }
                Diagnostics.Trace(LogTopic.All, "Regole", _s.RulesNews);
                var few = string.Join(", ", names.Take(4)) + (names.Count > 4 ? $" e altri {names.Count - 4}" : "");
                return Say("Regole dei contest aggiornate" + (few.Length > 0 ? $": {few}. " : ". ") + "Aiuto › Regole dei contest", true);
            });
        }
        catch (OperationCanceledException) { return Say("Controllo delle regole interrotto: è cominciato un contest, o la rete non risponde"); }
        catch (Exception ex)
        {
            Diagnostics.Write("Regole dei contest", ex);
            return Say((ex is UpdateRefusedException ? "Le regole nuove non si usano: " : "Controllo delle regole non riuscito: ") + ErrorText.Of(ex) + ". Restano quelle di prima");
        }
        finally { _rulesBusy = false; }
    }

    /// <summary>Lascia da parte il pacchetto scaricato: si torna alle regole dentro il programma finché non ne esce un altro, o finché non lo si chiede.</summary>
    public string UseProgramRules()
    {
        if (!_w.Rules.Downloaded) { _w.Toast("Sono già in uso le regole del programma"); return "Sono già in uso le regole del programma"; }
        _s.SkipRules = _w.Rules.Active.Manifest.Number; _s.RulesNews = "";
        try { _s.Save(); } catch { }
        _w.ReloadRules();
        var t = $"Di nuovo le regole del programma. Il pacchetto {_s.SkipRules} non torna da solo: per riprenderlo, «Controlla adesso»";
        _w.Toast(t); return t;
    }

    /// <summary>Che regole sono in uso, in poche righe.</summary>
    internal static string RulesSummary(Settings s, RulesSource r)
    {
        var t = r.Downloaded ? $"In uso: {r.Active.Manifest.Title}, scaricato. Nel programma c'è il {r.Program.Manifest.Title}." : $"In uso: quelle del programma, {r.Program.Manifest.Title}.";
        t += "\nUltimo controllo riuscito: " + (s.LastRulesCheck is { } d ? d.ToString("dd/MM/yyyy HH:mm") + " UTC" : "mai") + ".";
        if (r.Downloaded && s.RulesNews.Length > 0) t += "\nCambiati nell'ultimo aggiornamento, " + s.RulesNews + ".";
        if (r.Own.Count > 0) t += "\nDefinizioni tue, che vincono sempre: " + string.Join(", ", r.Own.OrderBy(x => x)) + ".";
        return t;
    }

    /// <summary>Impostazioni › Rete › Regole dei contest: stato e pulsanti.</summary>
    internal Control RulesPanel()
    {
        var text = new SelectableTextBlock { Text = RulesSummary(_s, _w.Rules), TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var said = new SelectableTextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var now = new Button { Content = "Controlla adesso" };
        var back = new Button { Content = "Torna alle regole del programma", IsEnabled = _w.Rules.Downloaded };
        void Done(string t) { said.Text = t; text.Text = RulesSummary(_s, _w.Rules); back.IsEnabled = _w.Rules.Downloaded; }
        now.Click += async (_, _) => { now.IsEnabled = false; said.Text = "Controllo…"; try { Done(await UpdateRulesAsync(true)); } finally { now.IsEnabled = true; } };
        back.Click += (_, _) => Done(UseProgramRules());
        return new StackPanel { Spacing = 6, Children = { text, new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { now, back } }, said } };
    }
}
