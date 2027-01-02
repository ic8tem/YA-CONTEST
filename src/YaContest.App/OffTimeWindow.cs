// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;

namespace YaContest.App;

/// <summary>
/// Visualizza › Ore di attività e pause (Ctrl+O): regole del contest per la categoria scelta, ore usate e che restano,
/// linea del tempo del contest con attività e pause, pause del log e pause dichiarate, consigli, regola dei 10 minuti e
/// cambi di banda per i multi. Si aggiorna da sola ogni 5 secondi.
/// </summary>
public sealed class OffTimeWindow : Window
{
    readonly MainWindow _w;
    readonly StackPanel _body = new() { Spacing = 10, Margin = new Thickness(14, 10) };
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(5) };
    readonly Timeline _line = new() { Height = 64 };
    TimeReport? _last;

    public OffTimeWindow(MainWindow w)
    {
        _w = w;
        Title = "Ore di attività e pause";
        Width = 920; Height = 720; MinWidth = 640; MinHeight = 420;
        this.Res(BackgroundProperty, "YaPanel");
        Content = new ScrollViewer { Content = _body };
        _timer.Tick += (_, _) => Fill();
        Opened += (_, _) => _timer.Start();
        Closed += (_, _) => _timer.Stop();
        Fill();
    }

    static string Hm(int m) => TimeReport.Hm(m);
    static string Dt(DateTime t) => t.ToString("ddd dd/MM HH:mm", Lang.Culture);

    static TextBlock Wrap(string s, double size = 12, bool bold = false, string color = "YaText")
    {
        var t = Ui.Text(s, size, bold, color);
        t.TextWrapping = TextWrapping.Wrap;
        return t;
    }

    static Border Box(Control c) => new Border { Child = c, Padding = new Thickness(10, 8), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1) }
        .Res(Border.BorderBrushProperty, "YaBorder").Res(Border.BackgroundProperty, "YaBack");

    static StackPanel Big(string label, string value, string color, string sub = "")
    {
        var sp = new StackPanel { Spacing = 0, Margin = new Thickness(0, 0, 28, 0) };
        sp.Children.Add(Ui.Text(label, 12, false, "YaMuted"));
        sp.Children.Add(Ui.Text(value, 34, true, color));
        if (sub.Length > 0) sp.Children.Add(Ui.Text(sub, 11, false, "YaMuted"));
        return sp;
    }

    Button Btn(string text, Action a, string tip = "")
    {
        var b = new Button { Content = text, Padding = new Thickness(12, 4) };
        b.Click += (_, _) => { a(); Fill(); };
        if (tip.Length > 0) ToolTip.SetTip(b, tip);
        return b;
    }

    public void Fill()
    {
        var s = _w.Session;
        _body.Children.Clear();
        if (s == null || _w.Services == null) { _body.Children.Add(Ui.Text("Nessun contest aperto", 13)); return; }
        TimeReport r;
        try { r = _w.Services.OffTimeReport()!; }
        catch (Exception ex) { Diagnostics.Write("Ore di attività", ex); _body.Children.Add(Ui.Text("Calcolo non riuscito: " + ex.Message, 13)); return; }
        _last = r;
        var lim = r.Limits;

        // ---- regolamento
        _body.Children.Add(Ui.Text($"{s.Def.Name} · categoria {_w.Services.RulesCategory(s)}" + (lim.PerBand && lim.Bands.Count == 1 ? " · " + YaContest.Core.Model.AmpBandPolicy.Label(lim.Bands[0]) : ""), 15, true));
        var rules = new StackPanel { Spacing = 2 };
        foreach (var l in lim.Summary()) rules.Children.Add(Wrap("• " + l, 12, false, l.StartsWith("Limiti provvisori") ? "YaMult" : "YaText"));
        if (lim.Notes.Length > 0) rules.Children.Add(Wrap(lim.Notes, 11, false, "YaMuted"));
        if (lim.CategoryNotes.Length > 0) rules.Children.Add(Wrap("Categoria: " + lim.CategoryNotes, 11, false, "YaMuted"));
        if (lim.Source.Length > 0) rules.Children.Add(Wrap("Fonte: " + lim.Source, 11, false, "YaMuted"));
        if (s.Def.Rules == null) rules.Children.Add(Wrap("Questo contest non ha ancora il regolamento nella definizione: le ore si contano ma senza limiti.", 12, false, "YaMult"));
        _body.Children.Add(Box(rules));

        // ---- numeri grandi
        var big = new WrapPanel();
        big.Children.Add(Big("Attività usata", Hm(r.OnMinutes), "YaText", lim.HasHourLimit ? $"su {lim.MaxOperatingHours:0.#} ore" : "nessun limite"));
        if (r.RemainingMinutes is int rem)
            big.Children.Add(Big("Restano", Hm(Math.Max(rem, 0)), rem <= 0 ? "YaMult1" : rem <= 30 ? "YaMult" : "YaMult2",
                rem < 0 ? $"superate di {Hm(-rem)}" : r.StopAtIfContinuousUtc is DateTime st ? $"senza pause finiscono alle {st:HH:mm} UTC" : "bastano fino alla fine"));
        if (r.Current is { } cur)
            big.Children.Add(Big("Pausa in corso", Hm(cur.Minutes), cur.Counted && !cur.Extra ? "YaMult2" : "YaMult", cur.Extra ? $"oltre le {lim.MaxOffPeriods} pause ammesse" : cur.Counted ? "già valida" : $"valida alle {cur.FromUtc.AddMinutes(lim.MinOffMinutes):HH:mm} UTC"));
        big.Children.Add(Big("Pause valide", r.CountedOffPeriods + (lim.MaxOffPeriods is int mo ? $"/{mo}" : ""), "YaText", $"almeno {lim.MinOffMinutes} min"));
        if (r.MandatoryOffMinutes is int mand && mand > 0 && !r.Ended)
            big.Children.Add(Big("Pausa ancora da fare", Hm(mand), "YaMult", "per arrivare alla fine"));
        var left = r.Ended ? 0 : (int)Math.Max(0, (r.EndUtc - (r.NowUtc > r.StartUtc ? r.NowUtc : r.StartUtc)).TotalMinutes);
        big.Children.Add(Big("Al termine del contest", r.Ended ? "finito" : Hm(left), "YaMuted", r.Started ? "" : $"inizia {Dt(r.StartUtc)}"));
        _body.Children.Add(big);

        // ---- linea del tempo
        _line.Report = r; _line.InvalidateVisual();
        var period = new DockPanel();
        var change = new Button { Content = "Cambia inizio…", Padding = new Thickness(8, 2), FontSize = 11 };
        change.Click += async (_, _) =>
        {
            var d = new TextPromptDialog("Inizio del contest", "Inizio del contest in UTC (gg/mm/aaaa hh:mm). Vuoto = stimato dal regolamento e dal primo QSO.",
                s.StartOverrideUtc is DateTime so ? so.ToString("dd/MM/yyyy HH:mm") : r.StartUtc.ToString("dd/MM/yyyy HH:mm"));
            await d.ShowDialog(this);
            if (d.Result == null) return;
            if (d.Result.Length == 0) s.SetStartOverride(null);
            else if (ParseUtc(d.Result, r.StartUtc) is DateTime v) s.SetStartOverride(v);
            else { _w.Toast("Data non valida: usa gg/mm/aaaa hh:mm"); return; }
            Fill();
        };
        DockPanel.SetDock(change, Dock.Right); period.Children.Add(change);
        period.Children.Add(Ui.Text($"Contest: {Dt(r.StartUtc)} → {Dt(r.EndUtc)} UTC" + (s.StartOverrideUtc == null ? " (inizio stimato)" : " (inizio scelto a mano)"), 12, false, "YaMuted"));
        _body.Children.Add(period);
        _body.Children.Add(_line);
        var legend = new WrapPanel();
        foreach (var (txt, col) in new[] { ("attività", "YaAccent"), ("pausa valida", "YaMult2"), ("buco che conta come attività", "YaMult"), ("pausa dichiarata", "YaText"), ("adesso", "YaMult1") })
        {
            var sw = new Border { Width = 12, Height = 12, Margin = new Thickness(0, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center }.Res(Border.BackgroundProperty, col);
            var it = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 14, 0) };
            it.Children.Add(sw); it.Children.Add(Ui.Text(txt, 11, false, "YaMuted"));
            legend.Children.Add(it);
        }
        _body.Children.Add(legend);

        // ---- avvisi e consigli
        if (r.Warnings.Count > 0 || r.Hints.Count > 0 || r.QuietHours.Count > 0)
        {
            var wsp = new StackPanel { Spacing = 3 };
            foreach (var x in r.Warnings) wsp.Children.Add(Wrap("⚠ " + x, 12, true, "YaMult1"));
            foreach (var x in r.Hints) wsp.Children.Add(Wrap("• " + x, 12));
            if (r.QuietHours.Count > 0)
                wsp.Children.Add(Wrap("• Ore con meno QSO finora, buone per le pause: " + string.Join(", ", r.QuietHours.Select(q => $"{q.Hour:00}–{(q.Hour + 1) % 24:00} UTC ({q.QsoPerHour:0} QSO/h)")) + ".", 12));
            _body.Children.Add(Box(wsp));
        }

        // ---- pause dichiarate
        var open = s.OpenPause;
        var bar = new WrapPanel();
        bar.Children.Add(Ui.Text("Pause dichiarate", 13, true));
        var startBtn = Btn(open == null ? "Inizio pausa" : "Fine pausa", () =>
        {
            var now = DateTime.UtcNow;
            if (s.OpenPause is { } p) { p.EndUtc = now; s.SavePause(p); _w.Toast($"Pausa finita: {Hm((int)Math.Round((now - p.StartUtc).TotalMinutes))}"); }
            else { s.SavePause(new DeclaredPause { StartUtc = now }); _w.Toast($"Pausa iniziata alle {now:HH:mm} UTC: vale dopo {lim.MinOffMinutes} minuti senza QSO"); }
        }, "La pausa che conta è quella del log (minuti senza QSO): dichiararla serve a seguirla e a vedere se è abbastanza lunga.");
        startBtn.Margin = new Thickness(14, 0, 6, 0);
        bar.Children.Add(startBtn);
        bar.Children.Add(Btn("Aggiungi pausa…", () => _ = EditPause(s, null)));
        _body.Children.Add(bar);
        if (s.Pauses.Count == 0) _body.Children.Add(Ui.Text("Nessuna pausa dichiarata. Le pause si ricavano comunque dai buchi fra un QSO e l'altro.", 12, false, "YaMuted"));
        else
        {
            var g = Table("Inizio", "Fine", "Durata", "Stato", "");
            int row = 1;
            foreach (var c in r.Pauses)
            {
                var p = c.Pause;
                Cell(g, row, 0, Dt(p.StartUtc)); Cell(g, row, 1, p.EndUtc is DateTime e ? Dt(e) : "in corso"); Cell(g, row, 2, Hm(c.Minutes));
                Cell(g, row, 3, c.Message + (p.Note.Length > 0 ? " — " + p.Note : ""), c.QsosInside > 0 ? "YaMult1" : c.Valid ? "YaMult2" : "YaMult");
                var acts = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
                var ed = new Button { Content = "Modifica", FontSize = 11, Padding = new Thickness(6, 1) }; ed.Click += (_, _) => _ = EditPause(s, p);
                var del = new Button { Content = "Elimina", FontSize = 11, Padding = new Thickness(6, 1) }; del.Click += (_, _) => { s.DeletePause(p.Id); Fill(); };
                acts.Children.Add(ed); acts.Children.Add(del);
                Grid.SetRow(acts, row); Grid.SetColumn(acts, 4); g.Children.Add(acts);
                row++;
            }
            _body.Children.Add(g);
        }

        // ---- pause ricavate dal log
        _body.Children.Add(Ui.Text("Tratti senza QSO nel log", 13, true));
        var offs = r.OffPeriods.Where(p => p.Kind != "in corso").ToList();
        if (offs.Count == 0) _body.Children.Add(Ui.Text("Nessuno.", 12, false, "YaMuted"));
        else
        {
            var g = Table("Dalle", "Alle", "Durata", "Conta come", "");
            int row = 1;
            foreach (var p in offs)
            {
                Cell(g, row, 0, Dt(p.FromUtc)); Cell(g, row, 1, Dt(p.ToUtc)); Cell(g, row, 2, Hm(p.Minutes));
                Cell(g, row, 3, p.Counted ? (p.Kind == "pausa" ? "pausa valida" : "pausa — " + p.Note) : "attività — " + p.Note, p.Counted ? "YaMult2" : "YaMult");
                row++;
            }
            _body.Children.Add(g);
        }

        // ---- multi-operatore
        if (lim.HasBandRules)
        {
            _body.Children.Add(Ui.Text("Cambi di banda" + (lim.TenMinuteRule ? " e regola dei 10 minuti" : ""), 13, true));
            if (r.Transmitters.Count == 0) _body.Children.Add(Ui.Text("Nessun QSO ancora.", 12, false, "YaMuted"));
            foreach (var t in r.Transmitters)
            {
                var txt = (lim.PerTransmitter ? $"Trasmettitore {t.Radio}: " : "") + $"{t.Band} m {t.Mode} dalle {t.SinceUtc:HH:mm}";
                string color = "YaText";
                if (t.FreeChangeAtUtc is DateTime fc)
                {
                    var wait = (int)Math.Ceiling((fc - r.NowUtc).TotalMinutes);
                    txt += wait > 0 ? $" · cambio di banda{(lim.TenMinuteIncludesMode ? " o modo" : "")} libero alle {fc:HH:mm} (fra {wait} min)" : " · cambio libero";
                    if (wait > 0) color = "YaMult";
                }
                if (t.MaxChangesPerHour is int mx)
                {
                    txt += $" · cambi di banda{(lim.TenMinuteIncludesMode ? " o modo" : "")} in quest'ora: {t.ChangesThisHour}/{mx}";
                    if (t.ChangesThisHour >= mx) color = "YaMult1";
                }
                if (t.TenMinuteViolations > 0) txt += $" · {t.TenMinuteViolations} QSO prima dei 10 minuti";
                _body.Children.Add(Wrap(txt, 12, false, color));
            }
        }

        // ---- opzioni e orologio
        var opt = new StackPanel { Spacing = 4, Margin = new Thickness(0, 6, 0, 0) };
        var toasts = new CheckBox { Content = "Avviso quando restano 30 e 10 minuti di attività", IsChecked = _w.Settings.OperatingTimeToasts };
        toasts.IsCheckedChanged += (_, _) => { _w.Settings.OperatingTimeToasts = toasts.IsChecked == true; _w.Settings.Save(); };
        var ntp = new CheckBox { Content = "Controlla l'orologio del PC con un server NTP all'avvio e ogni ora (avviso se sbaglia di più di 2 secondi)", IsChecked = _w.Settings.ClockCheckNtp };
        ntp.IsCheckedChanged += (_, _) => { _w.Settings.ClockCheckNtp = ntp.IsChecked == true; _w.Settings.Save(); };
        var clk = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var now = new Button { Content = "Controlla adesso", FontSize = 11, Padding = new Thickness(8, 2) };
        now.Click += async (_, _) => { now.IsEnabled = false; await _w.Services!.CheckClockAsync(true); now.IsEnabled = true; Fill(); };
        clk.Children.Add(now); clk.Children.Add(Ui.Text(_w.Services.ClockCheckStatus, 11, false, "YaMuted"));
        var pn = new CheckBox { Content = "Pausa in corso accanto all'orologio, e avviso se riprendi negli ultimi 20 minuti prima che valga", IsChecked = _w.Settings.PauseNotes };
        pn.IsCheckedChanged += (_, _) => { _w.Settings.PauseNotes = pn.IsChecked == true; _w.Settings.Save(); _w.TimesTick(); };
        var bn = new CheckBox { Content = "Tempi sulla banda accanto all'orologio (10 minuti, cambi all'ora), e avviso se cambi troppo presto", IsChecked = _w.Settings.BandTimeNotes };
        bn.IsCheckedChanged += (_, _) => { _w.Settings.BandTimeNotes = bn.IsChecked == true; _w.Settings.Save(); _w.TimesTick(); };
        var aw = new CheckBox { Content = "Durante la gara il PC non va in sospensione e lo schermo resta acceso", IsChecked = _w.Settings.KeepAwake };
        aw.IsCheckedChanged += (_, _) => { _w.Settings.KeepAwake = aw.IsChecked == true; _w.Settings.Save(); _w.Services?.AwakeTick(); };
        var ah = new CheckBox { Content = "Superate le ore ammesse in HF, accanto al totale il punteggio delle sole ore ammesse, da scegliere nel Cabrillo", IsChecked = _w.Settings.AllowedHoursScore };
        ah.IsCheckedChanged += (_, _) => { _w.Settings.AllowedHoursScore = ah.IsChecked == true; _w.Settings.Save(); _w.RefreshAll(); };
        opt.Children.Add(toasts); opt.Children.Add(ah); opt.Children.Add(pn); opt.Children.Add(bn); opt.Children.Add(aw); opt.Children.Add(ntp); opt.Children.Add(clk);
        opt.Children.Add(Wrap("Come si contano le ore: ogni minuto con almeno un QSO (o QTC nel WAE) è attività; una serie di minuti senza QSO è una pausa valida solo se arriva alla durata minima, altrimenti conta come attività. Fra due QSO lascia quindi un minuto in più del minimo (12:00 → 13:01 per una pausa di 60 minuti). Il tempo prima del primo QSO e dopo l'ultimo è pausa. I log checker contano dal log, non dalle pause dichiarate.", 11, false, "YaMuted"));
        _body.Children.Add(opt);
    }

    static Grid Table(params string[] heads)
    {
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("150,150,70,*,Auto"), RowDefinitions = new RowDefinitions(string.Join(",", Enumerable.Repeat("Auto", 400))) };
        for (int i = 0; i < heads.Length; i++) Cell(g, 0, i, heads[i], "YaMuted", true);
        return g;
    }

    static void Cell(Grid g, int r, int c, string text, string color = "YaText", bool head = false)
    {
        var tb = Ui.Text(text, 12, head, color);
        tb.Margin = new Thickness(2, 1, 8, 1);
        if (c == 3) tb.TextWrapping = TextWrapping.Wrap;
        Grid.SetRow(tb, r); Grid.SetColumn(tb, c); g.Children.Add(tb);
    }

    /// <summary>«gg/mm/aaaa hh:mm», «gg/mm hh:mm» o solo «hh:mm» (nel giorno del contest più vicino).</summary>
    static DateTime? ParseUtc(string s, DateTime near)
    {
        s = s.Trim();
        var inv = CultureInfo.InvariantCulture;
        string[] full = { "dd/MM/yyyy HH:mm", "d/M/yyyy H:mm", "dd/MM/yyyy HHmm", "yyyy-MM-dd HH:mm" };
        if (DateTime.TryParseExact(s, full, inv, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var d)) return DateTime.SpecifyKind(d, DateTimeKind.Utc);
        if (DateTime.TryParseExact(s, new[] { "dd/MM HH:mm", "d/M H:mm" }, inv, DateTimeStyles.None, out d))
            return new DateTime(near.Year, d.Month, d.Day, d.Hour, d.Minute, 0, DateTimeKind.Utc);
        if (DateTime.TryParseExact(s, new[] { "HH:mm", "H:mm", "HHmm" }, inv, DateTimeStyles.None, out d))
        {
            var c = new DateTime(near.Year, near.Month, near.Day, d.Hour, d.Minute, 0, DateTimeKind.Utc);
            if ((c - near).TotalHours > 12) c = c.AddDays(-1); else if ((near - c).TotalHours > 12) c = c.AddDays(1);
            return c;
        }
        return null;
    }

    async Task EditPause(ContestSession s, DeclaredPause? p)
    {
        var near = DateTime.UtcNow;
        var init = p == null ? $"{near.AddMinutes(-60):dd/MM HH:mm} - {near:dd/MM HH:mm}" : $"{p.StartUtc:dd/MM HH:mm} - {(p.EndUtc is DateTime e ? e.ToString("dd/MM HH:mm") : "")}";
        var d = new TextPromptDialog(p == null ? "Aggiungi pausa" : "Modifica pausa",
            "Inizio e fine in UTC, separati da un trattino: «gg/mm hh:mm - gg/mm hh:mm» (anche solo «hh:mm - hh:mm»). Fine vuota = pausa in corso. Dopo un punto e virgola una nota facoltativa.", init + (p?.Note is { Length: > 0 } n ? "; " + n : ""));
        await d.ShowDialog(this);
        if (string.IsNullOrWhiteSpace(d.Result)) return;
        var text = d.Result;
        var note = "";
        var sc = text.IndexOf(';');
        if (sc >= 0) { note = text[(sc + 1)..].Trim(); text = text[..sc]; }
        var parts = text.Split(new[] { " - ", "–", " -", "- " }, 2, StringSplitOptions.None);
        if (parts.Length == 1 && text.Count(ch => ch == '-') == 1 && !text.Contains("-0")) parts = text.Split('-', 2);
        var from = ParseUtc(parts[0], _last?.StartUtc ?? near);
        DateTime? to = parts.Length > 1 && parts[1].Trim().Length > 0 ? ParseUtc(parts[1], from ?? near) : null;
        if (from == null || parts.Length > 1 && parts[1].Trim().Length > 0 && to == null) { _w.Toast("Pausa non valida: scrivi «gg/mm hh:mm - gg/mm hh:mm»"); return; }
        if (to is DateTime t && t < from) to = t.AddDays(1);   // a cavallo della mezzanotte con solo le ore
        var np = p ?? new DeclaredPause();
        np.StartUtc = from.Value; np.EndUtc = to; np.Note = note;
        s.SavePause(np);
        Fill();
    }

    /// <summary>Linea del tempo del contest: attività, pause, buchi che contano come attività, pause dichiarate, adesso.</summary>
    sealed class Timeline : Control
    {
        public TimeReport? Report { get; set; }

        public override void Render(DrawingContext ctx)
        {
            var r = Report;
            var w = Bounds.Width; var h = Bounds.Height;
            if (r == null || w < 50) return;
            double total = (r.EndUtc - r.StartUtc).TotalMinutes;
            double X(DateTime t) => Math.Clamp((t - r.StartUtc).TotalMinutes / total, 0, 1) * (w - 2) + 1;
            double top = 14, barH = h - 34;
            ctx.FillRectangle(Themes.Brush("YaDupe"), new Rect(1, top, w - 2, barH));
            foreach (var p in r.OffPeriods)
            {
                var br = p.Counted ? Themes.Brush("YaMult2", 0.55) : Themes.Brush("YaMult", 0.75);
                ctx.FillRectangle(br, new Rect(X(p.FromUtc), top, Math.Max(1, X(p.ToUtc) - X(p.FromUtc)), barH));
            }
            foreach (var (f, t) in r.OnPeriods)
                ctx.FillRectangle(Themes.Brush("YaAccent"), new Rect(X(f), top, Math.Max(1, X(t) - X(f)), barH));
            // pause dichiarate: riga sopra la barra
            foreach (var c in r.Pauses)
            {
                var e = c.Pause.EndUtc ?? r.NowUtc;
                ctx.FillRectangle(Themes.Brush(c.QsosInside > 0 ? "YaMult1" : "YaText", 0.8), new Rect(X(c.Pause.StartUtc), 3, Math.Max(2, X(e) - X(c.Pause.StartUtc)), 7));
            }
            ctx.DrawRectangle(new Pen(Themes.Brush("YaBorder"), 1), new Rect(1, top, w - 2, barH));
            // tacche delle ore
            int step = total > 36 * 60 ? 6 : total > 12 * 60 ? 3 : 1;
            var text = Themes.Brush("YaMuted");
            for (var t = r.StartUtc; t <= r.EndUtc; t = t.AddHours(1))
            {
                bool major = (t - r.StartUtc).TotalHours % step == 0;
                var x = X(t);
                ctx.DrawLine(new Pen(Themes.Brush("YaBorder"), 1), new Point(x, top + barH), new Point(x, top + barH + (major ? 6 : 3)));
                if (!major) continue;
                var ft = new FormattedText(t.ToString("HH") + (t.Hour == 0 ? " " + t.ToString("ddd", Lang.Culture) : ""), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(Ui.Sans), 10, text);
                ctx.DrawText(ft, new Point(Math.Min(Math.Max(0, x - ft.Width / 2), w - ft.Width), top + barH + 6));
            }
            if (r.NowUtc > r.StartUtc && r.NowUtc < r.EndUtc)
            {
                var x = X(r.NowUtc);
                ctx.DrawLine(new Pen(Themes.Brush("YaMult1"), 2), new Point(x, 0), new Point(x, top + barH + 2));
            }
        }
    }
}
