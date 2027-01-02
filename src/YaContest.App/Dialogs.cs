// YA-CONTEST — GPL-3.0-or-later
using YaContest.Rtty.Cw;
using Avalonia;
using Avalonia.Platform.Storage;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Radio.Audio;
using Avalonia.Threading;

namespace YaContest.App;

/// <summary>Base per le finestre di impostazione: un modulo a due colonne con OK/Annulla.</summary>
public abstract class FormDialog : Window
{
    protected readonly Grid Form = new() { ColumnDefinitions = new ColumnDefinitions("220,*"), Margin = new Thickness(16) };
    int _row;

    protected FormDialog(string title, double w = 620, double h = 560)
    {
        Title = title; Width = w; Height = h; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var ok = new Button { Content = "OK", Width = 100, IsDefault = true };
        var cancel = new Button { Content = "Annulla", Width = 100, IsCancel = true };
        var error = Ui.Text("", 12, true, "YaMult1"); error.TextWrapping = TextWrapping.Wrap; error.Margin = new Thickness(16, 8, 16, 0); error.IsVisible = false;
        ok.Click += (_, _) =>
        {
            if (Check() is { } why) { error.Text = why; error.IsVisible = true; return; }
            Apply(); Close(true);
        };
        cancel.Click += (_, _) => Close(false);
        OkButton = ok;
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16) };
        btns.Children.Add(cancel); btns.Children.Add(ok);
        var dp = new DockPanel();
        DockPanel.SetDock(btns, Dock.Bottom); dp.Children.Add(btns);
        DockPanel.SetDock(error, Dock.Bottom); dp.Children.Add(error);
        var scroll = new ScrollViewer { Content = Form };
        dp.Children.Add(scroll);
        Content = dp;
        // finestre lunghe: ogni sezione diventa una linguetta (le righe prima della prima sezione vanno in «Generale»)
        Opened += (_, _) => { if (_sections.Count >= 3 && !SinglePage) MakeTabs(dp, scroll); };
    }

    protected Button OkButton { get; }
    /// <summary>Tutto in una pagina sola, senza linguette.</summary>
    protected bool SinglePage { get; set; }
    /// <summary>Controllo prima di accettare: il motivo per cui non va bene, null se va bene.</summary>
    protected virtual string? Check() => null;

    readonly List<(int Row, string Title)> _sections = new();

    /// <summary>Linguetta da mostrare all'apertura (inizio del titolo della sezione, es. «Transverter»).</summary>
    public string? InitialTab { get; set; }

    void MakeTabs(DockPanel dp, ScrollViewer scroll)
    {
        var tabs = new TabControl { Margin = new Thickness(8, 4, 8, 0) };
        var starts = _sections.ToList();
        if (starts[0].Row > 0) starts.Insert(0, (0, "Generale"));
        var all = Form.Children.ToList();
        Form.Children.Clear();
        for (int i = 0; i < starts.Count; i++)
        {
            int from = starts[i].Row, to = i + 1 < starts.Count ? starts[i + 1].Row : int.MaxValue;
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("220,*"), Margin = new Thickness(16, 8) };
            int r = 0;
            foreach (var grp in all.Where(c => Grid.GetRow(c) >= from && Grid.GetRow(c) < to).GroupBy(Grid.GetRow).OrderBy(x => x.Key))
            {
                if (_sections.Any(x => x.Row == grp.Key)) continue;   // il titolo della sezione è ora la linguetta
                g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                foreach (var c in grp) { Grid.SetRow(c, r); g.Children.Add(c); }
                r++;
            }
            if (r == 0) continue;
            var full = Lang.T(starts[i].Title); var cut = full.IndexOfAny(new[] { '(', ':', ';', '·' });
            var head = (cut > 0 ? full[..cut] : full).Trim(); if (head.Length > 26) head = head[..25] + "…";
            // due sezioni con lo stesso inizio (Fonia in RUN e in S&P): la seconda prende il titolo fino al «·»
            if (tabs.Items.OfType<TabItem>().Any(x => x.Header is TextBlock b && b.Text == head)) head = full.Split('·')[0].Trim();
            var ht = new TextBlock { Text = head, FontSize = 13 }; if (head != full) ToolTip.SetTip(ht, full);
            var tab = new TabItem { Header = ht, Content = new ScrollViewer { Content = g } };
            tabs.Items.Add(tab);
            if (InitialTab is { Length: > 0 } it && starts[i].Title.StartsWith(it, StringComparison.OrdinalIgnoreCase)) tabs.SelectedItem = tab;
        }
        dp.Children.Remove(scroll);
        dp.Children.Add(tabs);
    }

    protected abstract void Apply();

    protected T Row<T>(string label, T c, string? hint = null) where T : Control
    {
        Form.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var l = Ui.Text(label, 12); l.Margin = new Thickness(0, 6, 8, 6); l.TextWrapping = TextWrapping.Wrap;
        Grid.SetRow(l, _row); Form.Children.Add(l);
        var right = new StackPanel { Spacing = 2, Margin = new Thickness(0, 3) };
        right.Children.Add(c);
        if (hint != null) { var h = Ui.Text(hint, 11, false, "YaMuted"); h.TextWrapping = TextWrapping.Wrap; right.Children.Add(h); }
        Grid.SetRow(right, _row); Grid.SetColumn(right, 1); Form.Children.Add(right);
        _row++;
        return c;
    }

    /// <summary>Riga a tutta larghezza (tabelle).</summary>
    protected T Wide<T>(T c) where T : Control
    {
        Form.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Grid.SetRow(c, _row); Grid.SetColumnSpan(c, 2); Form.Children.Add(c);
        _row++;
        return c;
    }

    protected void Section(string title)
    {
        _sections.Add((_row, title));
        Form.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var t = Ui.Text(title, 13, true, "YaMult"); t.Margin = new Thickness(0, 14, 0, 4);
        Grid.SetRow(t, _row); Grid.SetColumnSpan(t, 2); Form.Children.Add(t);
        _row++;
    }

    protected static TextBox Tb(string? v, bool upper = false) { var t = new TextBox { Text = v ?? "" }; if (upper) Ui.Upper(t); return t; }
    protected static ComboBox Combo(IEnumerable<string> items, string sel)
    {
        var l = items.ToList();
        // valore salvato non presente ora (radio o WinKeyer spenti): si mantiene, così OK non lo cancella
        if (!string.IsNullOrEmpty(sel) && !l.Contains(sel)) l.Add(sel);
        return new ComboBox { ItemsSource = l, SelectedIndex = Math.Max(0, l.IndexOf(sel)), MinWidth = 220 };
    }
    protected static NumericUpDown Num(double v, double min, double max) => new() { Value = (decimal)v, Minimum = (decimal)min, Maximum = (decimal)max, FormatString = "0", MinWidth = 140 };
}

public sealed class StationDialog : FormDialog
{
    readonly Settings _s;
    readonly TextBox _call, _loc, _sec, _prov, _asc, _member, _iota, _ant;
    readonly NumericUpDown _licYear;
    readonly NumericUpDown _cq, _itu, _pwr;
    const string None = "—";
    // più stazioni sullo stesso PC: una nuova, o una dell'elenco che non è quella in uso
    readonly bool _add;
    readonly string? _other;
    readonly TextBox? _name, _email, _club, _ops, _addr;
    /// <summary>La stazione appena aggiunta (con OK in una finestra aperta per aggiungerla).</summary>
    public string? Added { get; private set; }

    /// <param name="station">Una stazione dell'elenco; null = quella in uso.</param>
    public StationDialog(Settings s, YaContest.Core.Geo.CtyDat? cty = null, string? station = null, bool add = false) : base(add ? "Aggiungi una stazione" : "Stazione", 640, 640)
    {
        _add = add; _other = add || station == s.Stations.Now ? null : station; bool many = add || s.ManyStations;
        _s = s; var st = add ? new StationInfo { PowerW = s.GeneralStation().PowerW } : _other != null ? s.Stations.Stations[_other].Info : s.GeneralStation();   // i dati generali: quelli del log aperto possono essere diversi
        Section(add ? "La stazione nuova" : "La tua stazione");
        _call = Row("Nominativo", Tb(st.Call, true), many ? "Vale nei contest che fai con questa stazione; un contest può averne uno suo (Impostazioni › Dati e categoria di questo contest)."
            : "Generale: vale in ogni contest; un contest può averne uno suo (Impostazioni › Dati e categoria di questo contest).");
        _loc = Row("Locatore (6 caratteri)", Tb(st.Locator, true), "Serve per distanze, azimut e contest VHF. Anche questo si può cambiare per un solo contest.");
        _cq = Row("Zona CQ", Num(st.CqZone, 0, 40), "Ricavata dal nominativo (cty.dat); cambiala solo se operi da un'altra zona.");
        _itu = Row("Zona ITU", Num(st.ItuZone, 0, 90));
        // zone dal nominativo, subito e a ogni cambio del nominativo
        void Zones(bool onlyIfEmpty)
        {
            var m = cty?.Lookup((_call.Text ?? "").Trim().ToUpperInvariant());
            if (m == null) return;
            if (!onlyIfEmpty || (_cq.Value ?? 0) == 0) _cq.Value = m.CqZone;
            if (!onlyIfEmpty || (_itu.Value ?? 0) == 0) _itu.Value = m.ItuZone;
        }
        Zones(true);
        _call.TextChanged += (_, _) => { if ((_call.Text ?? "").Trim().Length >= 3) Zones(false); };
        _sec = Row("Sezione / stato (ARRL, RAC…)", Tb(st.Section, true), "Stato o sezione per USA e Canada; tutti gli altri «DX» (CQ WW RTTY, contest ARRL). Si compila da solo.");
        // fuori da USA (con Alaska e Hawaii) e Canada la sezione è «DX»
        void Sec()
        {
            var m = cty?.Lookup((_call.Text ?? "").Trim().ToUpperInvariant());
            if (m == null) return;
            bool wve = m.Entity.MainPrefix is "K" or "KL" or "KH6" or "VE";
            var cur = (_sec.Text ?? "").Trim().ToUpperInvariant();
            if (!wve && cur.Length == 0) _sec.Text = "DX";
            else if (wve && cur == "DX") _sec.Text = "";
        }
        Sec();
        _call.TextChanged += (_, _) => { if ((_call.Text ?? "").Trim().Length >= 3) Sec(); };
        _prov = Row("Provincia", Tb(st.Province, true), "Sigla della provincia da cui operi (es. NA): ARI DX, 40/80, contest italiani.");
        _asc = Row("Codice ASC Sezione ARI", Tb(st.AriAsc, true), "Es. C08. Va nel campo LOCATION per ARI Sezioni e 40/80; vuoto = non socio (NM).");
        _member = Row("Club e numero socio", Tb(st.MemberNr, true), "Per i contest di club (es. INORC 123, MF 456); vuoto = progressivo.");
        _licYear = Row("Anno della prima licenza", Num(st.LicenseYear, 0, 2100), "Per l'EU HF Championship (si inviano le ultime due cifre); 0 = non indicato.");
        _iota = Row("Riferimento IOTA", Tb(st.IotaRef, true), "Solo se trasmetti da un'isola (es. EU-031).");
        _pwr = Row("Potenza (W)", Num(st.PowerW, 0, 2000));
        _ant = Row("Antenna", Tb(st.Antenna));
        if (many)
        {
            Section("Per l'intestazione dei log");
            _name = Row("Nome", Tb(st.Name)); _email = Row("Email", Tb(st.Email)); _club = Row("Club", Tb(st.Club)); _ops = Row("Operatori (multi-op)", Tb(st.Operators, true));
            _addr = Row("Indirizzo", Tb(st.Address), "Va nell'intestazione del Cabrillo e dell'EDI; puoi lasciarlo vuoto.");
            if (!add) Note("I log già fatti restano com'erano, anche quello aperto: quello si corregge in Impostazioni › Dati e categoria di questo contest.");
        }
        if (!add && !many)
        {
            var more = Row("Altre stazioni", new Button { Content = "Aggiungi una stazione…" }, AddHint);
            void Ready() => more.IsEnabled = (_call.Text ?? "").Trim().Length > 0;   // prima la tua, poi le altre
            Ready(); _call.TextChanged += (_, _) => Ready();
            more.Click += async (_, _) => { Apply(); await new StationDialog(s, cty, add: true).ShowDialog<bool>(this); Close(true); };
        }
    }

    internal const string AddHint = "Se su questo PC trasmetti anche con un altro nominativo (quello di sezione, uno speciale). Radio, messaggi, finestre e password restano le stesse.";
    void Note(string text) { var t = Wide(Ui.Text(text, 12, false, "YaMuted")); t.TextWrapping = TextWrapping.Wrap; t.Margin = new Thickness(0, 10, 0, 0); }

    protected override string? Check()
    {
        if (!_add && !_s.ManyStations) return null;
        var c = (_call.Text ?? "").Trim(); var l = (_loc.Text ?? "").Trim().ToUpperInvariant();
        if (c.Length == 0) return "Scrivi il nominativo della stazione.";
        if (_add && _s.Stations.IsDefault && _s.GeneralCall.Trim().Length == 0) return "Scrivi prima la tua stazione in Impostazioni › Stazione, poi aggiungi le altre.";
        if (l.Length > 0 && !YaContest.Core.Geo.Locator.IsValid(l)) return $"«{l}» non è un locatore: scrivilo di 4 o 6 caratteri, es. JN70CN.";
        if (_add && _s.Stations.IsDefault && c.Equals(_s.GeneralCall.Trim(), StringComparison.OrdinalIgnoreCase)) return $"{c.ToUpperInvariant()} è già la tua stazione.";
        return _s.Stations.CannotUse(c, _add ? null : _other ?? _s.Stations.Now);
    }

    protected override void Apply()
    {
        if (_add) { var n = new StationInfo(); Read(n); Added = _s.AddStation(n); _s.Save(); return; }
        if (_other != null) { var o = _s.Stations.Stations[_other].Info.Copy(); Read(o); _s.Stations.Edit(_other, o); _s.Save(); return; }
        var st = _s.GeneralStation();
        // con più stazioni un log tiene i dati con cui è nato, anche quello aperto; il log di stazione non ne ha di suoi
        bool open = _s.LastContest.Length > 0 && _s.LastLogFile.Length > 0;
        var keep = _s.ManyStations && open && _s.LastContest != ContestDefinition.StationLogId ? _s.HeaderForLog(_s.LastContest) : null;
        foreach (var h in _s.ContestHeaders.Values) h.Unpin(st);   // dove il contest usava i dati generali, segue quelli nuovi
        if (keep != null) _s.ContestHeaders[_s.LastContest] = keep;
        Read(st);
        _s.Station.LicenseYear = st.LicenseYear; _s.Station.Country = ""; _s.Station.Continent = "";
        _s.GeneralCall = st.Call; _s.GeneralLocator = st.Locator; _s.Stations.Edit(_s.Stations.Now, st);
        if (open) _s.UseContest(_s.LastContest);   // il contest aperto può avere nominativo e locatore suoi
        else new ContestHeader { Name = _s.Station.Name, Email = _s.Station.Email, Club = _s.Station.Club, Operators = _s.Station.Operators }.ApplyTo(_s.Station, st);
        _s.Save();
    }

    void Read(StationInfo st)
    {
        st.Call = (_call.Text ?? "").Trim().ToUpperInvariant(); st.Locator = (_loc.Text ?? "").Trim().ToUpperInvariant();
        st.CqZone = (int)(_cq.Value ?? 0); st.ItuZone = (int)(_itu.Value ?? 0);
        st.Section = (_sec.Text ?? "").Trim(); st.Province = (_prov.Text ?? "").Trim().ToUpperInvariant(); st.AriAsc = (_asc.Text ?? "").Trim().ToUpperInvariant();
        st.IotaRef = (_iota.Text ?? "").Trim(); st.MemberNr = (_member.Text ?? "").Trim().ToUpperInvariant(); st.LicenseYear = (int)(_licYear.Value ?? 0); st.IsIsland = st.IotaRef.Length > 0; st.PowerW = (double)(_pwr.Value ?? 100);
        st.Antenna = _ant.Text ?? "";
        if (_name != null) { st.Name = (_name.Text ?? "").Trim(); st.Email = (_email!.Text ?? "").Trim(); st.Club = (_club!.Text ?? "").Trim(); st.Operators = (_ops!.Text ?? "").Trim().ToUpperInvariant(); st.Address = (_addr!.Text ?? "").Trim(); }
    }
}

/// <summary>
/// Dati di base di un log: nominativo, locatore, intestazione Cabrillo ed EDI, categoria. Si apre da sola prima di un contest
/// nuovo (<c>start</c>), su una pagina, e poi da Impostazioni › Dati e categoria di questo contest.
/// </summary>
public sealed class ContestHeaderDialog : FormDialog
{
    readonly Settings _s;
    readonly string _id;
    readonly TextBox _name, _email, _club, _ops, _hCall, _hLoc, _ant, _addr;
    readonly TextBox? _sec, _prov, _asc, _iota, _member, _refs;
    readonly NumericUpDown _cq, _itu, _pwr;
    readonly ContestDefinition? _def;
    readonly bool _start;
    readonly List<CheckBox> _bandChecks = new(), _modeChecks = new();
    readonly ComboBox _cOp, _cAss, _cBand, _cPow, _cMode, _cTx, _cStation, _cOverlay, _cTime;
    readonly ComboBox? _cEdi;
    readonly CheckBox _score, _catCheck, _remind, _perStage;
    readonly List<CategoryRule> _ediCats = new();
    const string None = "—";
    readonly string? _stationId;
    /// <summary>Si è scelta un'altra stazione, o se ne è aggiunta una: la finestra si riapre coi suoi dati.</summary>
    public string? OtherStation { get; private set; }

    /// <param name="station">Solo per un contest nuovo: la stazione con cui lo si fa. Va in uso con «Apri il contest»; null = quella in uso.</param>
    public ContestHeaderDialog(Settings s, string contestId, string contestName, ContestDefinition? def = null, bool start = false, YaContest.Core.Geo.CtyDat? cty = null, string? station = null)
        : base((start ? "Nuovo contest — " : "Dati e categoria — ") + contestName, 680, start ? 680 : 640)
    {
        _s = s; _id = contestId; _def = def; _start = start;
        _stationId = start && station != null && s.Stations.Stations.ContainsKey(station) ? station : null;
        var h = start ? s.StartHeader(contestId, _stationId) : s.HeaderFor(contestId); var g = _stationId != null ? s.Stations.Stations[_stationId].Info : s.GeneralStation(); var now = h.Resolved(g);
        if (start) { SinglePage = true; OkButton.Content = "Apri il contest"; OkButton.Width = 140; }
        var st = new { Name = h.Name, Email = h.Email, Club = h.Club, Operators = h.Operators };
        Section("Stazione in questo contest");
        if (start) StationRows(cty);
        _hCall = Row("Nominativo", Tb(now.Call, true), s.ManyStations ? $"Di serie quello della stazione ({g.Call}); cambiato qui vale solo in questo contest." : $"Di serie quello generale ({g.Call}); cambiato qui vale solo in questo contest.");
        _hLoc = Row("Locatore", Tb(now.Locator, true), s.ManyStations ? $"Di serie quello della stazione ({g.Locator}); es. in portatile da un altro quadrato." : $"Di serie quello generale ({g.Locator}); es. in portatile da un altro quadrato.");
        if (start)
        {
            var file = Row("File del log", new TextBlock { TextWrapping = TextWrapping.Wrap, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center },
                "Contest, nominativo, locatore, data e ora: così i log si distinguono. Anche Cabrillo, ADIF ed EDI portano nominativo e locatore nel nome.");
            void Name() => file.Text = LogNames.NewLog(contestId, _hCall.Text ?? "", _hLoc.Text ?? "", DateTime.UtcNow);
            Name(); _hCall.TextChanged += (_, _) => Name(); _hLoc.TextChanged += (_, _) => Name();
        }
        // quello che cambia col posto; lo scambio chiede solo ciò che questo contest manda
        bool Sends(params string[] f) => def == null || def.Sent.Values.Any(l => l.Any(x => f.Contains(x)));
        if (Sends("section", "state") || now.Section is { Length: > 0 } and not "DX")
            _sec = Row("Sezione / stato (ARRL, RAC…)", Tb(now.Section, true), "Stato o sezione per USA e Canada; tutti gli altri «DX».");
        if (Sends("province")) _prov = Row("Provincia", Tb(now.Province, true), "Sigla della provincia da cui operi (es. NA).");
        if (Sends("asc") || def?.Cabrillo is "ARI-SEZ" or "ARI-40-80") _asc = Row("Codice ASC Sezione ARI", Tb(now.AriAsc, true), "Es. C08; vuoto = non socio (NM).");
        if (Sends("iota") || def?.Cabrillo == "RSGB-IOTA") _iota = Row("Riferimento IOTA", Tb(now.IotaRef, true), "Solo se trasmetti da un'isola (es. EU-031).");
        if (def != null && Activation.Is(def))
        {
            var refs = _refs = Row("Le mie referenze", Tb(h.MyRefs, true), "Anche più d'una, separate da virgola: IT-1234 (POTA), I/LO-001 (SOTA), IFF-0001 (WWFF), DCI-CN001 e I-00001 (castello DCI e WCA). Se cambi posto, cambiale qui: i QSO già fatti tengono quelle di prima.");
            var odd = Wide(Ui.Text("", 12, true, "YaMult1")); odd.TextWrapping = TextWrapping.Wrap; odd.Margin = new Thickness(220, 0, 0, 4);
            void Look() { var w = Activation.Warnings(refs.Text, mine: true); odd.Text = w.Count == 0 ? "" : "⚠ " + string.Join("; ", w) + ". Si può continuare lo stesso."; odd.IsVisible = w.Count > 0; }
            Look(); refs.TextChanged += (_, _) => Look();
        }
        if (Sends("member", "memberOpt", "memberNm")) _member = Row("Club e numero socio", Tb(now.MemberNr, true), "Come lo manda questo contest (es. INORC 123, MF 456).");
        _cq = Row("Zona CQ", Num(now.CqZone ?? 0, 0, 40), "Ricavata dal nominativo; cambiala solo se operi da un'altra zona.");
        _itu = Row("Zona ITU", Num(now.ItuZone ?? 0, 0, 90));
        _pwr = Row("Potenza (W)", Num(now.PowerW ?? 0, 0, 2000));
        _ant = Row("Antenna", Tb(now.Antenna));
        _addr = Row("Indirizzo", Tb(now.Address), "Va nell'intestazione del Cabrillo e dell'EDI; puoi lasciarlo vuoto.");
        // nominativo cambiato (es. EA8/IC8XYZ): zone e «DX» si ricalcolano
        _hCall.TextChanged += (_, _) =>
        {
            var c = (_hCall.Text ?? "").Trim().ToUpperInvariant();
            if (c.Length < 3) return;
            if (c == g.Call.ToUpperInvariant() && g.CqZone > 0) { _cq.Value = g.CqZone; _itu.Value = g.ItuZone; if (_sec != null) _sec.Text = g.Section; return; }
            if (cty?.Lookup(c) is not { } m) return;
            _cq.Value = m.CqZone; _itu.Value = m.ItuZone;
            if (_sec == null) return;
            bool wve = m.Entity.MainPrefix is "K" or "KL" or "KH6" or "VE"; var cur = (_sec.Text ?? "").Trim().ToUpperInvariant();
            if (!wve) _sec.Text = "DX"; else if (cur == "DX") _sec.Text = "";
        };
        var reset = Row("", new Button { Content = "Rimetti i dati di Impostazioni › Stazione" });
        reset.Click += (_, _) =>
        {
            _hCall.Text = g.Call; _hLoc.Text = g.Locator; _cq.Value = g.CqZone; _itu.Value = g.ItuZone; _pwr.Value = (decimal)g.PowerW; _ant.Text = g.Antenna; _addr.Text = g.Address;
            if (_sec != null) _sec.Text = g.Section; if (_prov != null) _prov.Text = g.Province; if (_asc != null) _asc.Text = g.AriAsc; if (_iota != null) _iota.Text = g.IotaRef; if (_member != null) _member.Text = g.MemberNr;
        };
        if (def != null && (def.Bands.Count > 1 || MainWindow.AllContestModes(def).Count > 1))
        {
            // bande e modi che usi: i pulsanti delle bande e il cambio di modo propongono solo questi
            Section("Bande e modi che usi");
            WrapPanel Checks(IEnumerable<string> items, List<string> picked, List<CheckBox> into)
            {
                var wp = new WrapPanel();
                foreach (var it in items)
                {
                    var cb = new CheckBox { Content = it, Tag = it, IsChecked = picked.Count == 0 || picked.Contains(it, StringComparer.OrdinalIgnoreCase), Margin = new Thickness(0, 0, 12, 0) };
                    into.Add(cb); wp.Children.Add(cb);
                }
                return wp;
            }
            Row("Bande", Checks(def.Bands, h.Bands, _bandChecks), "Tutte spuntate = tutte quelle del regolamento.");
            Row("Modi", Checks(MainWindow.AllContestModes(def).Select(m => m.ToString()), h.Modes, _modeChecks),
                "Nei contest VHF «DIGI» comprende FT8, FT4 e il meteor scatter (MSK144, JT6M, FSK441); se il regolamento ammette i modi digitali solo a 50 MHz, sulle altre bande il QSO viene segnalato.");
        }
        if (def != null && def.Sent.Values.Any(l => l.Contains("serial")))
        {
            // solo informazione: la scelta viene dal regolamento (campo serialPerBand della definizione)
            bool pb = def.IsSerialPerBandIn(h.Category);
            Row("Progressivo", new TextBlock
            {
                Text = pb ? "Da 001 su ogni banda (dal regolamento)" : "Unico per tutto il contest (dal regolamento)",
                TextWrapping = Avalonia.Media.TextWrapping.Wrap, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            }, pb && !def.IsSerialPerBand ? "Per la categoria scelta: in multi-single e singolo operatore la numerazione è unica." : pb ? "Come nei contest IARU R1 VHF/UHF/µW: ogni banda ha il suo log e la sua numerazione."
                  : (def.Bands.Count > 1 ? "Il numero continua cambiando banda." : null));
        }
        Section("Per l'intestazione dei log");
        _name = Row("Nome", Tb(st.Name)); _email = Row("Email", Tb(st.Email)); _club = Row("Club", Tb(st.Club)); _ops = Row("Operatori (multi-op)", Tb(st.Operators, true));
        // contest con log EDI (VHF in Europa): la sezione è quella del regolamento, scritta nel campo PSect
        if (def != null && string.Equals(def.LogFormat, "edi", StringComparison.OrdinalIgnoreCase) && def.Rules?.Categories is { Count: > 0 } cats)
        {
            Section("Sezione del contest (file EDI)");
            _ediCats.AddRange(cats);
            var items = new List<string> { None }; items.AddRange(cats.Select(x => $"{x.Id} – {x.Label}"));
            var cur = cats.FirstOrDefault(x => string.Equals(x.Id, h.EdiSection, StringComparison.OrdinalIgnoreCase));
            _cEdi = Row("Sezione", Combo(items, cur != null ? $"{cur.Id} – {cur.Label}" : None),
                "Va nel campo PSect del file EDI e nel controllo del regolamento. Se fai più bande, quella delle altre si propone da sola e si cambia in File › Prepara i log EDI. Le scelte qui sotto servono solo al punteggio online.");
        }
        Section(_cEdi != null ? "Categoria per il punteggio online" : "Categoria (intestazione Cabrillo, EDI e punteggio online)");
        var c = YaContest.Core.Export.ContestCategory.Parse(h.Category);
        static string Or(string v) => v.Length > 0 ? v : None;
        _cOp = Row("Operatore", Combo(new[] { "SINGLE-OP", "MULTI-OP", "CHECKLOG" }, c.Operator));
        _cAss = Row("Assistenza", Combo(new[] { "NON-ASSISTED", "ASSISTED" }, c.Assisted), "ASSISTED se usi cluster, RBN o skimmer.");
        _cBand = Row("Banda", Combo(YaContest.Core.Export.ContestCategory.Bands, c.Band), "ALL = tutte le bande; per una banda sola (es. 20M, 2M, 432).");
        _cPow = Row("Potenza", Combo(new[] { "HIGH", "LOW", "QRP" }, c.Power), "I limiti di LOW e QRP sono nel regolamento del contest.");
        var powWarn = Wide(Ui.Text("", 12, true, "YaMult1")); powWarn.TextWrapping = TextWrapping.Wrap; powWarn.Margin = new Thickness(220, 0, 0, 4);
        void PowerNote()
        {
            var edi = _cEdi != null && _cEdi.SelectedIndex > 0 && _cEdi.SelectedIndex <= _ediCats.Count ? _ediCats[_cEdi.SelectedIndex - 1].Id + " " : "";
            var w = PowerCheck.Warning(def, edi + CategoryText(), (double)(_pwr.Value ?? 0));
            powWarn.Text = w == null ? "" : "⚠ " + w + ": correggi la categoria o i watt, se è un errore."; powWarn.IsVisible = w != null;
        }
        _cMode = Row("Modo", Combo(new[] { "MIXED", "CW", "SSB", "RTTY", "DIGI", "FM" }, c.Mode), "Nei contest di un solo modo si usa comunque quello del contest.");
        _cTx = Row("Trasmettitori", Combo(new[] { "ONE", "TWO", "LIMITED", "UNLIMITED", "SWL" }, c.Transmitter), "Per i multi-op: ONE (multi-single), TWO (multi-two), UNLIMITED (multi-multi).");
        _cStation = Row("Stazione", Combo(new[] { "FIXED", "PORTABLE", "MOBILE", "ROVER", "ROVER-LIMITED", "ROVER-UNLIMITED", "EXPEDITION", "HQ", "SCHOOL", "EXPLORER" }, c.Station));
        _cOverlay = Row("Overlay", Combo(new[] { None, "CLASSIC", "ROOKIE", "YOUTH", "TB-WIRES", "NOVICE-TECH", "OVER-50" }, Or(c.Overlay)));
        _cTime = Row("Tempo", Combo(new[] { None, "6-HOURS", "8-HOURS", "12-HOURS", "24-HOURS" }, Or(c.Time)), "Solo se il regolamento prevede categorie a tempo.");
        _catCheck = Row("Controllo della categoria", new CheckBox { IsChecked = s.CategoryCheck, Content = "Prima dell'invio controlla i QSO fuori dalla categoria" },
            "Vale per tutti i contest. Acceso: il punteggio dichiarato nel Cabrillo è quello della categoria scelta (File › Quale categoria?). Spento: è quello di tutto il log.");
        PowerNote();
        _pwr.ValueChanged += (_, _) => PowerNote();
        foreach (var cb in new[] { _cOp, _cAss, _cBand, _cPow, _cMode, _cTx, _cStation, _cOverlay, _cTime, _cEdi }) if (cb != null) cb.SelectionChanged += (_, _) => PowerNote();
        _remind = Row("Promemoria d'invio", new CheckBox { IsChecked = s.LogReminder, Content = "All'avvio ricordami i log ancora da mandare" },
            "Vale per tutti i contest: dopo la gara, finché non segni «Log inviato», all'avvio compaiono la scadenza e il tempo che resta.");
        _perStage = Row("Contest a tappe", new CheckBox { IsChecked = s.NewLogPerStage, Content = "All'avvio apri un log nuovo se ne comincia un'altra" },
            "Vale per tutti i contest a tappe o a serate: solo all'avvio, e solo se la tappa del log aperto è finita e un'altra è in corso o comincia entro 6 ore. Il log di prima resta intatto.");
        Section("Punteggio online");
        var os = s.OnlineScore ??= new OnlineScoreSettings();
        _score = Row("Invia il punteggio", new CheckBox
        {
            IsChecked = os.Contests.Contains(contestId, StringComparer.OrdinalIgnoreCase),
            Content = os.AllContests ? "Già acceso per tutti i contest (Impostazioni › Rete)" : "Pubblica il punteggio di questo contest durante la gara",
            IsEnabled = !os.AllContests,
        }, "Spento di serie. Manda ogni pochi minuti nominativo, categoria e punteggio (QSO, punti e moltiplicatori per banda) ai server scelti in Impostazioni › Rete › Punteggio online. Il log non viene inviato.");
    }

    /// <summary>Contest nuovo: la stazione con cui lo si fa, se ce n'è più d'una, e il pulsante per aggiungerne.</summary>
    void StationRows(YaContest.Core.Geo.CtyDat? cty)
    {
        if (_s.ManyStations)
        {
            var all = _s.Stations.InOrder.ToList(); int at = Math.Max(0, all.FindIndex(x => x.Id == (_stationId ?? _s.Stations.Now)));
            var pick = Row("Stazione", new ComboBox { ItemsSource = all.Select(x => StationsWindow.Describe(x.Station.Info)).ToList(), SelectedIndex = at, MinWidth = 260 },
                "Con quale nominativo fai questo contest. Cambiandola, i campi qui sotto si riempiono coi suoi dati.");
            pick.SelectionChanged += (_, _) => { if (pick.SelectedIndex >= 0 && pick.SelectedIndex != at) { OtherStation = all[pick.SelectedIndex].Id; Dispatcher.UIThread.Post(() => Close(false)); } };
        }
        var add = Row("", new Button { Content = "Aggiungi una stazione…" }, _s.ManyStations ? null : StationDialog.AddHint);
        add.Click += async (_, _) =>
        {
            var d = new StationDialog(_s, cty, add: true);
            if (await d.ShowDialog<bool>(this) && d.Added is { } id) { OtherStation = id; Close(false); }
        };
    }

    string CategoryText()
    {
        string V(ComboBox cb) => cb.SelectedItem as string is { } v && v != None ? v : "";
        var parts = new[] { V(_cOp), V(_cAss), V(_cBand), V(_cPow), V(_cMode), V(_cTx), V(_cStation), V(_cOverlay), V(_cTime) };
        return string.Join(" ", parts.Where(p => p.Length > 0));
    }

    protected override string? Check()
    {
        var c = (_hCall.Text ?? "").Trim().ToUpperInvariant(); var l = (_hLoc.Text ?? "").Trim().ToUpperInvariant();
        if (c.Length == 0) return "Scrivi il nominativo con cui fai il contest.";
        if (!_start && _def != null && YaContest.Core.Contest.OwnCalls.For(_def, c) != null && _s.HeaderFor(_id).Operator(c) is { Unknown: false }) return $"{c} è già un operatore del gruppo: per farlo operare usa Operatore nella finestra principale.";
        if (l.Length > 0 && !System.Text.RegularExpressions.Regex.IsMatch(l, "^[A-R]{2}[0-9]{2}([A-X]{2}([0-9]{2})?)?$")) return $"«{l}» non è un locatore: scrivilo di 4 o 6 caratteri, es. JN70DN.";
        if (_def != null && l.Length < 6 && _def.Sent.Values.Any(x => x.Contains("locator"))) return "In questo contest si manda il locatore di 6 caratteri: scrivilo per intero, es. JN70DN.";
        if (_def != null && l.Length == 0 && (_def.Distance != null || _def.Sent.Values.Any(x => x.Contains("locator4")))) return "In questo contest serve il locatore: scrivilo, es. JN70.";
        return null;
    }

    protected override void Apply()
    {
        if (_start && _s.ManyStations) { _s.PutInUse(_stationId); _s.ContestHeaders[_id] = _s.StartHeader(_id); }
        var before = _s.HeaderForLog(_id);
        var h = _s.HeaderFor(_id); string oldSection = h.EdiSection, oldOperators = h.Operators;
        static string Up(TextBox t) => (t.Text ?? "").Trim().ToUpperInvariant();
        h.Call = Up(_hCall); h.Locator = Up(_hLoc); if (_start) h.TakeOver(h.Call, before); h.CqZone = (int)(_cq.Value ?? 0); h.ItuZone = (int)(_itu.Value ?? 0); h.PowerW = (double)(_pwr.Value ?? 0);
        h.Antenna = (_ant.Text ?? "").Trim(); h.Address = (_addr.Text ?? "").Trim();
        if (_sec != null) h.Section = Up(_sec); if (_prov != null) h.Province = Up(_prov); if (_asc != null) h.AriAsc = Up(_asc); if (_iota != null) h.IotaRef = Up(_iota); if (_member != null) h.MemberNr = Up(_member);
        if (_refs != null) h.MyRefs = Activation.Clean(_refs.Text);
        h.Unpin(_s.GeneralStation());   // uguale a quello generale = segue quello generale
        static List<string> Picked(List<CheckBox> cbs) => cbs.All(c => c.IsChecked == true) ? new() : cbs.Where(c => c.IsChecked == true).Select(c => (string)c.Tag!).ToList();
        if (_bandChecks.Count > 0) h.Bands = Picked(_bandChecks);
        if (_modeChecks.Count > 0) h.Modes = Picked(_modeChecks);
        h.Name = _name.Text ?? ""; h.Email = _email.Text ?? ""; h.Club = _club.Text ?? ""; h.Operators = (_ops.Text ?? "").Trim().ToUpperInvariant();
        // parole non gestite qui (es. DXPEDITION per l'IOTA) restano nella categoria salvata
        var keep = h.Category.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.Contains("DXPEDITION")).ToList();
        h.Category = string.Join(" ", new[] { CategoryText() }.Concat(keep)).Trim();
        if (_cEdi != null) { var i = _cEdi.SelectedIndex - 1; h.EdiSection = i >= 0 && i < _ediCats.Count ? _ediCats[i].Id : ""; }
        _s.CategoryCheck = _catCheck.IsChecked == true; _s.LogReminder = _remind.IsChecked == true; _s.NewLogPerStage = _perStage.IsChecked == true;
        if (_score.IsEnabled) (_s.OnlineScore ??= new OnlineScoreSettings()).SetEnabledFor(_id, _score.IsChecked == true);
        h.DropBandChoices(_start, oldSection, oldOperators);
        if (!_start) _s.UseContest(_id);   // un contest nuovo si mette in uso quando si apre
        _s.Save();
    }
}

public sealed partial class RadioDialog : FormDialog
{
    readonly Settings _s;
    readonly ComboBox _rigType, _port, _ptt, _pttPort, _cw, _cwPort, _rtty, _fskPort, _audIn, _audOut, _cut;
    static readonly Dictionary<string, string> CutLabels = new() { [""] = "solo 5NN", ["T"] = "5NN, 0 → T", ["TN"] = "5NN, 0 → T, 9 → N" };
    readonly CheckBox _rfOn; readonly NumericUpDown _rfCw, _rfCwW, _rfRy, _rfRyW, _rfPh, _rfPhW, _rfDg;
    static readonly Dictionary<string, string> CwPacings = new() { ["auto"] = "automatico (secondo la radio)", ["letters"] = "lettera per lettera", ["words"] = "a parole intere" };
    readonly ComboBox _cwPacing;
    readonly CheckBox _verbose;
    readonly CheckBox _readTx, _followMain;
    readonly NumericUpDown _tune, _pttLead, _rttyLead, _pttTail, _cwFilter, _cwWeight, _baud, _wpm, _mark, _shift, _cwPitch;
    readonly CheckBox _tci; readonly TextBox _tciAddr;
    readonly ComboBox _enter;
    static readonly Dictionary<string, string> IncompleteModes = new() { ["warn"] = "Avvisa che il QSO non è valido", ["save"] = "Salva e consuma il numero" };
    readonly ComboBox _incomplete;
    static readonly Dictionary<string, string> EnterModes = new() { ["esm"] = "ESM (come N1MM)", ["ct"] = "Stile CT/QARTest" };
    readonly CheckBox _nrOn; readonly ComboBox _nrOut; readonly NumericUpDown _nrMix, _nrBuf, _recBef, _recAft, _recGb; readonly CheckBox _recOn, _heardOn;
    readonly CheckBox _autoRun, _clearQsy, _tuNow, _spaceSkips, _freeEntry, _workDupes, _askMissing, _codeAsk, _ruleBanner, _lateZero, _todo, _opBar, _markLoc, _locCty, _unkCty, _variant, _bridge, _cwDec, _cwDeep, _cutNr, _swRender, _cwAutoCall, _askOn, _callRes, _catWarn;
    readonly NumericUpDown _askCh, _askSnr;
    readonly TextBox _rigctld, _hamlibPath;
    readonly CheckBox _sdrOn, _sdrDiv, _sdrAgc, _sdrXvtr, _sdrXvtrInv, _sdrSameXvtr, _sdrLoLock, _txBeacons;
    // panadapter
    readonly ComboBox _panSrc; readonly CheckBox _panVhf; readonly TextBox _d3xxPath; readonly NumericUpDown _icomOffset; readonly CheckBox _icomInvert;
    static readonly Dictionary<string, string> PanSources = new() { [Settings.PanSourceSdrplay] = "SDRplay", [Settings.PanSourceIc7610] = "IC-7610 (USB 3 I/Q)", [Settings.PanSourceTci] = "TCI (SunSDR e compatibili)", [Settings.PanSourceExtIo] = "ExtIO (DLL di Winrad/HDSDR, solo Windows)", [Settings.PanSourceRig] = "Spettro della radio (scopio Icom, Kenwood, Yaesu, IP-TRX-CTRL)",
        [Settings.PanSourceIf12] = "IF 12 kHz di una Icom sul cavo USB (beta)", [Settings.PanSourceAudio] = "Audio della radio (circa 3 kHz)" };
    readonly CheckBox _ifTap, _if12Inv, _if12Ry; readonly NumericUpDown _ifKHz, _ifCw, _ifSsb, _ifRy, _if12Corr; readonly ComboBox _ifSide;
    static readonly string[] IfSides = { "diritto", "rovesciato", "rovesciato in HF, diritto dai 50 MHz (Elecraft K3)", "diritto in HF, rovesciato dai 50 MHz" };
    readonly ComboBox _yaePort; readonly TextBox _ftPath;
    readonly NumericUpDown _tciRx; readonly ComboBox _tciRate; readonly TextBox _extDll; readonly CheckBox _extGui, _skimRy, _skimSc;
    readonly NumericUpDown _panSpeed, _panAvg, _panFloor, _panRange; readonly ComboBox _panPal; readonly CheckBox _panSpots, _panSide, _panAuto, _skimOn, _skimAuto; readonly NumericUpDown _skimCh, _skimSnr;
    readonly NumericUpDown _sdrGr, _sdrLna, _sdrXvtrLo;

    public RadioDialog(Settings s, MainWindow w) : base("Radio, keyer e audio", 680, 720)
    {
        _s = s;
        var ports = new List<string> { "" }; ports.AddRange(SafePorts());
        Section("Radio (CAT con Hamlib)");
        _rigType = Row("Collegamento", Combo(RigTypes.Values, RigTypes.GetValueOrDefault(s.RigType, RigTypes["none"])),
            "Porta COM/USB con Hamlib dentro YA-CONTEST; rete LAN per Icom (protocollo RS-BA1) e Kenwood TS-890/TS-990 (KNS); rigctld = demone Hamlib esterno.");
        _rigs = RigCatalog.Load(s.HamlibPath);
        var cur = _rigs.FirstOrDefault(r => r.Model == s.HamlibModel);
        _modelCb = Row("Radio", Combo(_rigs.Select(r => r.Label), cur?.Label ?? ""), "Scrivi le prime lettere per cercare (es. «Icom IC-7»). Elenco della libreria Hamlib.");
        _modelCb.MaxDropDownHeight = 420;
        _port = Row("Porta COM del CAT", Combo(ports, s.RigPort), "Solo per il collegamento su porta COM/USB.");
        _lanHost = Row("Indirizzo IP della radio", Tb(s.RigLanHost), "Solo per la rete LAN (es. 192.168.1.50).");
        _lanPort = Row("Porta di rete", Num(s.RigLanPort, 0, 65535), "0 = standard (Icom 50001, Kenwood 60000).");
        _lanUser = Row("Utente della radio", Tb(s.RigLanUser), "Icom: utente impostato nel menu Rete della radio. Kenwood: ID dell'amministratore o di un utente KNS.");
        _lanPass = Row("Password della radio", SecretUi.Box(s.RigLanPassword, nameof(s.RigLanPassword)), Settings.SecretsNote);
        _lanAudio = Row("Audio dalla rete", new CheckBox { IsChecked = s.RigLanAudio, Content = "Ricezione (CW, RTTY, cascata) e AFSK in trasmissione via LAN, senza scheda audio" },
            "Icom: flusso audio della radio (porta 50003). Kenwood: VoIP KNS (porta UDP 60001; nel menu della radio la sorgente di modulazione va su LAN).");
        _lanAdmin = Row("Account Kenwood", new CheckBox { IsChecked = s.RigLanAdmin, Content = "Amministratore (TS-890S; il TS-990S ha un solo account)" }, "Tolto = utente registrato KNS. Se un altro programma (ARCP-890) è collegato alla radio, la radio rifiuta la connessione.");
        _baud = Row("Velocità", Num(s.RigBaud, 1200, 115200));
        _bridge = Row("Porta condivisa (ponte interno)", new CheckBox { IsChecked = s.RigShareThroughBridge, Content = "YA-CONTEST apre la porta e Hamlib passa dal ponte" }, "Necessario quando CAT, PTT e keying stanno sulla stessa porta (es. IC-7300).");
        _rigctld = Row("Indirizzo rigctld", Tb(s.RigctldHost));
        _hamlibPath = Row("Cartella di Hamlib", Tb(s.HamlibPath), "Vuoto = cerca libhamlib nella cartella del programma e nei percorsi standard.");
        _dataMeans = Row("DATA significa", Combo(DataMeans.Select(a => a.Label), DataMeans.FirstOrDefault(a => a.Key == s.RigDataMeans).Label ?? DataMeans[0].Label),
            "Il modo DATA della radio (USB-D, LSB-D). Secondo il contest: SSB nei contest con la fonia e senza RTTY né digitali, negli altri RTTY. Con SSB la radio resta in DATA, per i messaggi vocali dal PC.");
        _catWarn = Row("Se il CAT cade", new CheckBox { IsChecked = s.CatLostWarn, Content = "Frequenza in rosso, conferma della banda al primo QSO e QSO segnati da rivedere" },
            "Senza CAT il log continua con l'ultima frequenza letta. Al ritorno lo schermo si riallinea alla radio in ogni caso.");
        BuildRemoteSection(s, w);
        Section("Tasto Invio");
        _enter = Row("Con Invio", Combo(EnterModes.Values, EnterModes.GetValueOrDefault(s.EnterMode, EnterModes["esm"])),
            "ESM (come N1MM): Invio manda il messaggio giusto per il punto del QSO e registra alla fine. Stile CT/QARTest: Invio registra quando lo scambio è completo; + manda TU e registra.");
        _freeEntry = Row("Scrittura libera", new CheckBox { IsChecked = s.FreeEntry, Content = "Scrittura libera come TACLog: tutto nel campo del nominativo, in qualsiasi ordine" },
            "Es. IK1ABC JN45OM 59R 014. Lì Spazio separa i pezzi, Tab passa ai campi, Invio mette ogni pezzo nel suo campo. Sotto si vede dove va ciascuno; quello che non si capisce resta nella riga e il QSO non si registra.");
        _spaceSkips = Row("Con Spazio", new CheckBox { IsChecked = s.SpaceSkipsRst, Content = "Salta i rapporti già scritti (59, 599)" },
            "Spento: Spazio passa per tutti i campi, come Tab. Acceso: va subito al numero o al locatore.");
        _tuNow = Row("Nominativi in attesa in CW", new CheckBox { IsChecked = s.CwTuNow, Content = "Invio chiude il QSO e chiama il prossimo in un messaggio solo" },
            "In RUN, Alt+A mette in attesa il nominativo scritto: registrato il QSO, il prossimo va da solo nel campo.\nAcceso: «DL1ABC TU NOW OK2XYZ 5NN 124». Spento: parte il solito TU e al prossimo rispondi tu con Invio. In RTTY il messaggio unico c'è sempre, in fonia mai.");
        _autoRun = Row("Run/S&P automatico", new CheckBox { IsChecked = s.AutoRunSp, Content = "F1 mette in RUN, girando il VFO via dal CQ si passa in S&P" },
            "Solo in HF. Ctrl+Q, o un clic sul segno «CQ» nella band map, riporta alla frequenza di CQ.");
        _clearQsy = Row("Cambio di stazione in S&P", new CheckBox { IsChecked = s.ClearOnQsy, Content = "Girando il VFO il nominativo non ancora chiamato si toglie dal campo" },
            "Solo in HF, oltre 300 Hz in CW e RTTY e 1 kHz in fonia. Resta come segno tenue nella band map, dov'era; con lo scambio già scritto non si tocca niente.");
        _unkCty = Row("Paese sconosciuto", new CheckBox { IsChecked = s.UnknownCountryWarn, Content = "Avvisa se cty.dat non conosce il nominativo" },
            "Il paese giusto si dà col tasto destro sullo spot, o con Ctrl+tasto destro sul QSO nel log: «… è di…».");
        _variant = Row("Con e senza /P", new CheckBox { IsChecked = s.CallVariantWarn, Content = "Avvisa se la stazione è già a log con o senza /P, /QRP, /M, /A" });
        _askMissing = Row("Manca un pezzo", new CheckBox { IsChecked = s.EsmAskMissing, Content = "Con ESM Invio chiede solo quello: LOC? o NR?" },
            "In RUN, nei contest col locatore. Spento, o se mancano tutt'e due: AGN. I testi si cambiano in Messaggi.");
        _codeAsk = Row("NL dal Labrador", new CheckBox { IsChecked = s.CodeAsk, Content = "Chiede sotto i campi se vale Labrador (Alt+1) o Terranova (Alt+2)" },
            "Nei contest che li contano separati (CQ 160, ARRL DX, ARRL 10, ARRL RTTY, CQ WW RTTY). Spento: avvisa soltanto, e il QSO resta senza moltiplicatore finché non scegli con Ctrl+tasto destro sul QSO.");
        _workDupes = Row("Doppi in RUN", new CheckBox { IsChecked = s.WorkDupes, Content = "Lavora i doppi in RUN" },
            "Con ESM Invio fa il giro normale anche con un doppio: spesso chi richiama non ti ha nel suo log. Spento: Invio manda il tasto con «QSO B4» (di serie F7).");
        _ruleBanner = Row("Modo o banda non ammessi", new CheckBox { IsChecked = s.RuleBanner, Content = "Avviso sotto i campi, guardando la banda in uso" }, "Solo un avviso: il QSO si registra lo stesso.");
        _lateZero = Row("Fine della gara", new CheckBox { IsChecked = s.LateZero, Content = "Conto negli ultimi 15 minuti; i QSO fatti dopo valgono 0" },
            "Solo dove date e durata del contest sono certe. I QSO dopo la fine restano nel log e fra quelli da rivedere.");
        _todo = Row("QSO a metà in VHF", new CheckBox { IsChecked = s.UnfinishedList, Content = "Alt+A li mette nell'elenco «Da finire»" },
            "Da 50 MHz in su, se hai già risposto alla stazione o copiato qualcosa. Il numero torna libero; un clic rimette frequenza e campi.");
        _opBar = Row("Operatori in gruppo", new CheckBox { IsChecked = s.OperatorBar, Content = "Riga «Operatore» sotto i campi, dove ognuno usa il suo nominativo" },
            "Nell'IAC: chi opera adesso e le stazioni dell'operatore di prima da rifare. Gli operatori sono in Impostazioni › Operatori.");
        _markLoc = Row("Locatore mai sentito", new CheckBox { IsChecked = s.MarkUnconfirmedLoc, Content = "Segna i QSO col locatore proposto e non confermato" },
            "In VHF. Si conferma passando dal campo con Spazio, Tab o Invio, oppure dopo, col tasto destro sul QSO. Il segno resta nel log e non esce nei file da inviare.");
        _locCty = Row("Locatore e paese", new CheckBox { IsChecked = s.LocatorCountryWarn, Content = "Avvisa se in quel quadrato non si conoscono stazioni di quel paese" }, "In VHF, mai nei contest via Luna. Non ferma Invio.");
        _incomplete = Row("QSO incompleto", Combo(IncompleteModes.Values, IncompleteModes.GetValueOrDefault(s.IncompleteQso, IncompleteModes["warn"])), IncompleteQso.Help);
        Section("Trasmissione");
        _ptt = Row("PTT", Combo(new[] { "cat", "dtr", "rts", "vox" }, s.PttMethod));
        _pttLead = Row("Ritardo PTT → CW (ms)", Num(s.PttLeadMs, 0, 1000), "Attesa tra la chiusura del PTT e il primo segno CW, per non perdere le prime lettere (radio e relè dell'ampli; es. 50–100 ms).");
        _rttyLead = Row("Ritardo PTT → RTTY (ms)", Num(s.RttyLeadMs, 0, 2000), "Prima del primo carattere RTTY: in AFSK la nota del mark, in FSK il PTT chiuso sul mark, così chi riceve si aggancia (es. 150–300 ms).");
        _pttTail = Row("Coda del PTT (ms)", Num(s.PttTailMs, 0, 2000), "Il PTT resta chiuso per questo tempo dopo la fine del messaggio.");
        _readTx = Row("Trasmissione letta dalla radio", new CheckBox { IsChecked = s.ReadRadioTx, Content = "chiedi alla radio se sta trasmettendo" },
            "Vale con la radio via CAT: se premi il PTT del microfono o il pedale si fermano il giro d'ascolto e la rotazione automatica, e un clic su uno spot non sposta la radio. Serve anche al commutatore SO2R e alle antenne, che cambiano solo in ricezione. Se la radio non lo dice il programma smette di chiederlo. Spegnilo se la radio risulta sempre in trasmissione.");
        _followMain = Row("IC-9700: MAIN e SUB", new CheckBox { IsChecked = s.FollowMain, Content = "log, numeri e rotore sempre sul MAIN" },
            "Il SUB si vede accanto come «ascolto»: un clic li scambia. Spento: il programma segue il ricevitore scelto sulla radio.");
        _txMax = Row("Tempo massimo di trasmissione (s)", Num(s.TxMaxSeconds, 0, 3600), "Ferma messaggi e PTT comandati dal programma se restano in aria più a lungo; avvisa 10 s prima. Riparte a ogni messaggio e a ogni carattere scritto in diretta. 0 = nessun limite; sotto i 15 vale 15. Non tocca il microfono né il tasto della radio.");
        _pttPort = Row("Porta PTT (DTR/RTS)", Combo(ports, s.PttPort), "Vuoto = la porta del CW se il CW è su DTR/RTS (es. interfaccia su COM2: DTR = CW, RTS = PTT), altrimenti la porta del CAT.");
        _cw = Row("Manipolazione CW", Combo(new[] { "none", "winkeyer", "dtr", "rts", "audio", "cat" }, s.CwKeyer), "audio = tono CW verso la radio (in USB/AM/FM); cat = CW inviato dalla radio via CAT, se supportato.");
        _cwPacing = Row("Tastiera CW via CAT", Combo(CwPacings.Values, CwPacings.GetValueOrDefault(s.CwCatPacing, CwPacings["auto"])), "Vale con CW = cat. Le Yaesu trasmettono solo parole intere: ogni parola parte allo spazio o dopo una breve pausa. Le Icom, Kenwood ed Elecraft prendono anche una lettera alla volta.");
        _verbose = Row("Registro dettagliato", new CheckBox { IsChecked = s.VerboseLog, Content = "Scrivi cosa fa il programma, con tempi ed errori" }, "File dettaglio.log nella cartella diagnosi: serve per capire un problema. Di solito spento; gli argomenti si scelgono in Aiuto › Registro dettagliato.");
        _cwPort = Row("Porta CW / Winkeyer", Combo(ports, s.CwPort), "Vuoto = la porta del PTT se il PTT è su DTR/RTS di un'altra porta (es. interfaccia su COM5: DTR = CW, RTS = PTT), altrimenti la porta del CAT.");
        _wpm = Row("Velocità CW (WPM)", Num(s.CwWpm, 10, 60), "Resta fissa: si cambia con PagSu/PagGiù (±2 WPM)." + (s.ProfileNow is { CwWpm: > 0 } ? $" Adesso vale quella di {s.InUse.Operator}: {s.WpmNow} WPM." : ""));
        _cwWeight = Row("Peso del CW", Num(s.CwWeight, 25, 75), "50 = normale (linea = 3 punti); più alto = segni più pesanti. Vale per DTR/RTS, WinKeyer e audio.");
        _tci = Row("Audio e PTT via TCI", new CheckBox { IsChecked = s.TxAudioTci, Content = "SunSDR / ExpertSDR (come WavPTT)" }, "Messaggi vocali, AFSK e TUNE in RTTY vanno alla radio via TCI, PTT compreso, invece che dalla scheda audio.");
        _tciAddr = Row("Indirizzo TCI (host:porta)", Tb(s.TciAddress), "ExpertSDR ascolta il TCI sulla porta 40001.");
        _tune = Row("TUNE (secondi)", Num(s.TuneSeconds, 1, 60), "Durata della portante del pulsante TUNE: CW/SSB in CW col tasto giù, RTTY solo la nota del mark.");
        _cut = Row("Numeri tagliati in CW", Combo(CutLabels.Values, CutLabels.GetValueOrDefault(s.CwCutNumbers, CutLabels[""])), "Nel progressivo inviato in CW (es. 001 → TT1). 599 diventa sempre 5NN.");
        _rtty = Row("Trasmissione RTTY", Combo(new[] { "afsk", "fsk-dtr", "fsk-rts", "fsk-uart" }, s.RttyTx), "FSK su DTR/RTS della porta CAT o di un'altra porta; UART = porta a 45,45 baud.");
        _fskPort = Row("Porta FSK", Combo(ports, s.RttyFskPort), "Vuoto = stessa porta del CAT.");
        _mark = Row("Tono mark (Hz)", Num(s.RttyMark, 300, 3000), "Standard 2125; per radio vecchie si può usare 1275.");
        _shift = Row("Shift (Hz)", Num(s.RttyShift, 50, 1000));
        Section("Filtri della radio");
        _rfOn = Row("Filtro per ogni modo", new CheckBox { IsChecked = s.RigFilterOn, Content = "la radio prende il filtro del modo a ogni cambio di modo" },
            "Via Hamlib, rigctld o IP-TRX-CTRL. La radio usa la larghezza più vicina fra le sue. Ctrl+Maiusc+F passa dallo stretto al largo e viceversa.");
        _rfCw = Row("CW, stretto (Hz)", Num(s.RigFilterCw, 50, 3000)); _rfCwW = Row("CW, largo (Hz)", Num(s.RigFilterCwWide, 50, 3000));
        _rfRy = Row("RTTY, stretto (Hz)", Num(s.RigFilterRtty, 200, 3000), "Attorno ai toni (Tono mark e Shift qui sopra). In FSK il filtro lo centra la radio: il mark del suo menu deve essere uguale al Tono mark. In AFSK il filtro della radio è centrato a 1500 Hz: con mark 2125 si allarga da solo per non tagliare i toni; con mark 1415 resta stretto.");
        _rfRyW = Row("RTTY, largo (Hz)", Num(s.RigFilterRttyWide, 200, 3000));
        _rfPh = Row("SSB, stretto (Hz)", Num(s.RigFilterSsb, 1000, 4000)); _rfPhW = Row("SSB, largo (Hz)", Num(s.RigFilterSsbWide, 1000, 4000));
        _rfDg = Row("FT8, FT4, PSK (Hz)", Num(s.RigFilterData, 500, 4000));
        Section("Ricezione CW");
        _cwDec = Row("Decodificatore CW", new CheckBox { IsChecked = s.CwDecoder, Content = "Decodifica il CW dall'ingresso audio" }, "Decodificatore di CWKey (IZ0JNY): in modo CW il testo ricevuto compare nel riquadro «Testo ricevuto».");
        _cwDeep = Row("DeepCW", new CheckBox { IsChecked = s.CwDeep && CwAudioDecoder.DeepAvailable, IsEnabled = CwAudioDecoder.DeepAvailable,
                Content = CwAudioDecoder.DeepAvailable ? "Testo CW dalla rete neurale DeepCW (segnali deboli, QSB)" : "DeepCW " + CwAudioDecoder.DeepUnavailableReason },
            "DeepCW di e04 (porting di IZ0JNY): copia molto meglio i segnali deboli e con QSB, con circa 2 secondi di ritardo sul testo. Velocità e aggancio restano del decodificatore classico.");
        _cutNr = Row("Numeri abbreviati", new CheckBox { IsChecked = s.CutNumbers, Content = "Nel progressivo N = 9, T = 0, A = 1 (es. 1TN → 109)" },
            "Abbreviazioni del CW per i numeri: si possono scrivere nel campo del progressivo ricevuto, il log registra le cifre.");
        _cwFilter = Row("Filtro CW della radio (Hz)", Num(s.CwFilterHz, 100, 3000), "Larghezza del filtro impostato sulla radio (es. 500), usata quando la radio non la comunica: il decodificatore aggancia il segnale dentro questa banda e la cascata la mostra.");
        _cwPitch = Row("Pitch CW (Hz)", Num(s.CwPitchHz, 200, 1500), "Tono del CW in ricezione impostato sulla radio; il decodificatore aggancia il segnale più vicino entro ±100 Hz.");
        _cwAutoCall = Row("Nominativo dal decodificatore", new CheckBox { IsChecked = s.CwDecoderAutoCall, Content = "in S&P il nominativo riconosciuto va da solo nel campo vuoto" },
            "Il nominativo che chiama CQ/TEST (o ripetuto) viene evidenziato nel testo ricevuto e proposto sotto il campo («Dal decodificatore: W3RJ (CQ)») e nella band map come spot SKM. In RUN il campo non si tocca mai: basta un clic.");
        _callRes = Row("Decodifica guidata da MASTER.SCP e call history", new CheckBox { IsChecked = s.CallResolverOn, Content = "nominativi del decodificatore e dello skimmer confrontati con quelli attesi (CW e RTTY)" },
            "I nominativi decodificati (CW, RTTY, skimmer) si confrontano con MASTER.SCP, call history, log del contest e band map tenendo conto degli errori tipici del modo (in CW punti e linee scambiati, persi o caratteri spezzati; in RTTY il cambio lettere/cifre perso e i bit sbagliati). Una correzione sicura viene proposta con il testo letto accanto («letto DL1A8C»); un nominativo incerto o che non è in nessun elenco si mostra con «?». Il testo ricevuto non viene mai riscritto.");
        _askOn = Row("Skimmer audio (banda passante del ricevitore)", new CheckBox { IsChecked = s.AudioSkimmerOn, Content = "decodifica insieme tutti i CW dentro il filtro della radio (~3 kHz)" },
            "Oltre alla stazione sul pitch, i nominativi che chiamano CQ o TEST (o ripetuti) nell'audio della radio vanno nella band map come spot SKM alla loro frequenza vera. Per vederne di più conviene il filtro largo (2,4–3 kHz).");
        _askCh = Row("Canali dello skimmer audio", Num(s.AudioSkimmerMaxChannels, 1, 16), "Segnali decodificati insieme, i più forti per primi.");
        _askSnr = Row("SNR minimo dello skimmer audio (dB)", Num(s.AudioSkimmerMinSnrDb, 4, 30), "Un segnale si decodifica solo se supera il rumore di tanto (canale di circa 30 Hz). Più basso = più segnali deboli ma più decodifiche sbagliate.");
        Section("SDRplay in ricezione CW (facoltativo, come NBMODES)");
        var api = AppServices.SdrplayInstalled;
        _sdrOn = Row("Usa un RSP SDRplay", new CheckBox { IsChecked = s.SdrplayOn, IsEnabled = api || s.SdrplayOn, Content = api ? "l'SDR segue la frequenza della radio" : "API SDRplay non installata (si scarica dal sito di SDRplay)" },
            "Serve il decodificatore CW acceso. L'API SDRplay non è inclusa in YA-CONTEST.");
        _sdrDiv = Row("Diversity", new CheckBox { IsChecked = s.SdrplayDiversity, Content = "radio + SDR: a ogni istante il ricevitore migliore" }, "Spenta: il decodificatore ascolta solo l'SDR.");
        _sdrGr = Row("Riduzione di guadagno (dB)", Num(s.SdrplayGainReduction, 20, 59));
        _sdrLna = Row("Stato LNA", Num(s.SdrplayLna, 0, 9), "0 = guadagno massimo; più alto = più attenuazione (dipende dal modello di RSP).");
        _sdrAgc = Row("AGC dell'SDR", new CheckBox { IsChecked = s.SdrplayAgc });
        _sdrLoLock = Row("LO lock", new CheckBox { IsChecked = s.SdrplayLoLock, Content = "centro dell'SDR fermo, si sposta solo il canale (come LO LOCK di SDRuno)" }, "Si ricentra solo se la frequenza esce dalla banda ricevuta.");
        Section("Panadapter (spettro e cascata)");
        _panSrc = Row("Sorgente I/Q", Combo(PanSources.Values, PanSources.GetValueOrDefault(s.PanSource, PanSources[Settings.PanSourceSdrplay])),
            "SDRplay: l'RSP della scheda «SDRplay in ricezione CW». TCI: SunSDR con ExpertSDR. ExtIO: la DLL del tuo ricevitore, come in HDSDR. IC-7610: uscita I/Q della presa USB 3 posteriore (1,92 MS/s, circa ±960 kHz intorno alla frequenza della radio; con il transverter della radio si vedono le frequenze vere). " +
            "L'IC-7610 riceve fino a 60 MHz: sopra i 6 m (144 MHz e oltre) serve il transverter della radio (linguetta «Transverter»), altrimenti il panadapter mostra un avviso al posto della scala. " +
            "Se la sorgente scelta non parte, il panadapter si apre lo stesso: con lo scopio della radio se c'è, altrimenti con il suo audio.");
        _ifTap = Row("SDR sulla presa IF della radio", new CheckBox { IsChecked = s.PanIfTap, Content = "l'SDR ascolta l'uscita IF e resta fermo lì (Elecraft K3 e simili)" },
            "Per SDRplay ed ExtIO. L'SDR si sintonizza una volta sola sulla IF; le frequenze vere si calcolano da quella della radio. Un clic sullo spettro sposta la radio, mai l'SDR, e gli spot dello skimmer hanno la frequenza vera. Le stazioni si vedono intorno alla frequenza della radio.");
        _ifKHz = Row("IF della radio (kHz)", new NumericUpDown { Value = (decimal)s.PanIfKHz, Minimum = 10, Maximum = 200000, Increment = 1, FormatString = "0.0##", MinWidth = 140 },
            "Elecraft K3: 8215. Per le altre radio il valore è nel manuale o nello schema a blocchi (uscita IF OUT).");
        _ifSide = Row("Verso dello spettro sulla IF", Combo(IfSides, IfSides[Math.Clamp(s.PanIfSide, 0, 3)]), "Se una stazione più in alto della radio si vede sotto, scegli il verso opposto.");
        _ifCw = Row("Correzione IF in CW (Hz)", Num(s.PanIfCorrCwHz, -20000, 20000), "La radio sposta un po' la IF con il modo e con il filtro. Sintonizza una stazione nota: se sullo spettro sta spostata rispetto alla linea della radio, premi «Tara qui» nel panadapter, o scrivi qui la differenza.");
        _ifSsb = Row("Correzione IF in SSB (Hz)", Num(s.PanIfCorrSsbHz, -20000, 20000));
        _ifRy = Row("Correzione IF in RTTY e digitali (Hz)", Num(s.PanIfCorrRttyHz, -20000, 20000));
        _if12Corr = Row("Icom IF 12 kHz: correzione (Hz)", Num(s.PanIf12CorrHz, -5000, 5000),
            "Sorgente «IF 12 kHz»: IC-7300, IC-7300MK2, IC-705 e IC-9700 sul cavo USB. La radio riceve in AM (10 kHz di banda) e torna in CW per ogni messaggio; il CW si ascolta dalle cuffie del PC. Alla chiusura la radio torna com'era.");
        _if12Inv = Row("Icom IF 12 kHz: spettro invertito", new CheckBox { IsChecked = s.PanIf12Invert, Content = "scambia sopra e sotto" });
        _if12Ry = Row("Icom IF 12 kHz: anche in RTTY (beta)", new CheckBox { IsChecked = s.PanIf12Rtty, Content = "la radio riceve in AM e torna in RTTY per ogni messaggio" });
        _panVhf = Row("Panadapter nel modulo VHF", new CheckBox { IsChecked = s.PanLendToVhf, Content = "cedi l'SDR al modulo YA-CONTEST-VHF quando apre il suo panadapter" },
            "Un solo programma alla volta apre l'SDRplay o l'IC-7610. Spuntato: quando il modulo VHF apre il panadapter, qui si chiude (anche la ricezione CW dall'SDR); riaprirlo qui lo riprende dal modulo. Spento: il modulo riceve un no.");
        var d3xx = AppServices.D3xxInstalled(s.Ic7610D3xxPath);
        _d3xxPath = Row("IC-7610: libreria D3XX", Tb(s.Ic7610D3xxPath),
            (d3xx ? "Libreria D3XX trovata. " : "Libreria D3XX di FTDI NON trovata: installa il driver D3XX dal sito FTDI (non è incluso in YA-CONTEST). ") +
            "Vuoto = cerca FTD3XX.dll (Windows), libftd3xx.so (Linux) o libftd3xx.dylib (macOS) nei percorsi standard; altrimenti il file o la cartella.");
        _ftPath = Row("Yaesu FT-710: librerie FTDI", Tb(s.Ft4222Path),
            (YaContest.Radio.Yaesu.Ft4222Transport.Installed(s.Ft4222Path) ? "Librerie FTDI trovate. " : "Librerie FTDI NON trovate: scarica D2XX e LibFT4222 dal sito FTDI (non sono incluse in YA-CONTEST). ") +
            "Per lo «Spettro della radio» dell'FT-710. Vuoto = percorsi standard e cartella del programma; altrimenti la cartella che le contiene. Nella radio: OPERATION SETTING › GENERAL › SCU-LAN10 su ON, poi spegnila, riaccendila e riattacca il cavo USB.");
        _yaePort = Row("Yaesu: porta dell'adattatore", Combo(ports, s.YaesuScopePort),
            "FTDX10 e FTDX101 non mandano lo spettro sul cavo USB: serve un adattatore sulla presa ACC posteriore (progetto Yaesu_ACC_Spectrum di MM5AGM). È una porta diversa da quella del CAT.");
        _tciRx = Row("TCI: ricevitore", Num(s.TciIqReceiver, 0, 7), "0 = il primo. L'indirizzo è quello di «Indirizzo TCI»; in ExpertSDR il TCI va abilitato.");
        _tciRate = Row("TCI: larghezza dell'I/Q", Combo(TciRates.Values, TciRates.GetValueOrDefault(s.TciIqRate, TciRates[192000])), "Quanta banda si vede e si decodifica intorno al centro del ricevitore.");
        _extDll = Row("ExtIO: DLL del ricevitore", Tb(s.ExtIoDll), "Percorso della DLL ExtIO data dal costruttore del ricevitore (per esempio C:\\HDSDR\\ExtIO_xxx.dll), a 32 o 64 bit. Non è inclusa in YA-CONTEST. Solo Windows.");
        _extGui = Row("ExtIO: finestra della DLL", new CheckBox { IsChecked = s.ExtIoShowGui, Content = "mostrala all'apertura (guadagno, antenna, campionamento)" });
        _icomOffset = Row("IC-7610: spostamento del centro (Hz)", Num(s.Ic7610CenterOffsetHz, -200000, 200000),
            "Da verificare alla prima prova: 0 = il centro dell'I/Q è la frequenza della radio. Se una portante nota appare spostata, metti qui la differenza.");
        _icomInvert = Row("IC-7610: spettro invertito", new CheckBox { IsChecked = s.Ic7610InvertIq, Content = "scambia sopra e sotto il centro" },
            "Da verificare alla prima prova: se una portante sopra la frequenza della radio appare sotto, spunta qui.");
        _panSpeed = Row("Velocità della cascata (righe/s)", Num(s.PanWfRowsPerSec, 2, 40), "Righe nuove al secondo: più alta = la cascata scorre più in fretta (anche dalla barra del panadapter).");
        _panAvg = Row("Media dello spettro", Num(s.PanAvg, 1, 20), "1 = nessuna media; N = media esponenziale su circa N righe: linea più calma, segnali deboli più visibili.");
        _panPal = Row("Colori della cascata", Combo(YaContest.Sdr.WaterfallPalette.Names, YaContest.Sdr.WaterfallPalette.Names.Contains(s.PanPalette) ? s.PanPalette : "classica"));
        _panFloor = Row("Livello di base (dB)", Num(s.PanFloorDb, -160, 0), "Scala fissa: sotto questo livello la cascata è del colore più scuro. Più alto = rumore più scuro (anche Maiusc + rotella e «base −/+» nel panadapter).");
        _panRange = Row("Dinamica (dB)", Num(s.PanRangeDb, 20, 100), "Dal livello di base al colore più chiaro (anche la rotella nel panadapter).");
        _panAuto = Row("Livello di base automatico", new CheckBox { IsChecked = s.PanAutoFloor, Content = "segue il rumore (di serie spento: scala fissa)" });
        _panSpots = Row("Spot sul panadapter", new CheckBox { IsChecked = s.PanSpots, Content = "nominativi del cluster e della chat ON4KST sopra lo spettro" }, "Clic sul nominativo = QSY e nominativo nel campo, come nella band map. In viola le stazioni annunciate nella chat ON4KST (modulo VHF).");
        _panSide = Row("Elenco laterale (VHF)", new CheckBox { IsChecked = s.PanSideList, Content = "nei contest VHF: colonna con i messaggi ON4KST con frequenza e gli spot della banda" });
        _skimOn = Row("Skimmer CW", new CheckBox { IsChecked = s.SkimmerOn, Content = "decodifica il CW di tutta la banda ricevuta (SDRplay, IC-7610, TCI, ExtIO)" },
            "Con l'SDR acceso (panadapter o ricezione CW) i nominativi decodificati vanno nella band map con la sigla SKM: chi chiama CQ col rombo pieno e «CQ», chi è dentro un collegamento col rombo vuoto e «in QSO» (letto una volta sola vale se è un nominativo conosciuto). Quelli che finiscono in /B e quelli nei segmenti dei beacon sono segnati «beacon»: clic = si va ad ascoltare, senza nominativo nel campo.");
        _skimAuto = Row("Skimmer CW da solo", new CheckBox { IsChecked = s.SkimmerAuto, Content = "si accende quando sullo spettro si vedono segnali CW" }, "Solo nei contest che hanno il CW. Se lo spegni a mano dal panadapter resta spento fino al prossimo avvio.");
        _skimRy = Row("Skimmer RTTY", new CheckBox { IsChecked = s.RttySkimmerOn, Content = "decodifica le stazioni RTTY di tutta la banda ricevuta (SDRplay, IC-7610, TCI, ExtIO)" },
            "45,45 Bd e 170 Hz, nei contest che hanno la RTTY. Gli spot SKM hanno la frequenza del mark; con un clic la radio va al posto giusto sia in FSK sia in AFSK su LSB.");
        _skimSc = Row("Skimmer CW dallo scopio (beta)", new CheckBox { IsChecked = s.ScopeSkimmerOn, Content = "legge il CW dallo scopio della radio (Icom, Kenwood, Yaesu), senza SDR" },
            "Lavora da solo quando lo spettro della radio è aperto e più largo di 3 kHz. Con la rete DeepCW la velocità massima in parole al minuto è circa pari alle righe al secondo dello scopio (30 righe/s = 30 WPM); senza rete circa la metà. Conviene lo scopio su «Fast».");
        _skimCh = Row("Canali dello skimmer CW", Num(s.SkimmerMaxChannels, 4, 64), "Portanti decodificate insieme, le più forti per prime (più canali = più lavoro per il PC).");
        _skimSnr = Row("SNR minimo dello skimmer (dB)", Num(s.SkimmerMinSnrDb, 4, 30), "Una portante si decodifica solo se supera il rumore di tanto (misurato nel canale di circa 100 Hz). Più basso = più segnali deboli ma più decodifiche sbagliate.");
        Section("Transverter");
        _txBeacons = Row("Beacon", new CheckBox { IsChecked = s.TxBlockBeacons, Content = "niente trasmissione nei segmenti beacon (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz)" }, "Si può andare ad ascoltare i beacon per collaudare la frequenza; la trasmissione lì viene bloccata.");
        var bandBtn = new Button { Content = "Tabella per banda…", HorizontalAlignment = HorizontalAlignment.Left };
        bandBtn.Click += async (_, _) => { if (await new BandTableDialog(s).ShowDialog<bool>(this)) w.Services?.Restart(); };
        Row("Transverter, ampli e PTT", bandBtn, "Per ogni banda: radio diretta o col transverter e il suo oscillatore, amplificatore sì o no, potenza massima, ritardo e coda del PTT, preamplificatore sul palo. Log, cluster e bandmap usano la frequenza vera: RF = IF + oscillatore (es. 144 MHz da 28 MHz con 116 MHz).");
        _sdrSameXvtr = Row("SDR sulla IF della radio", new CheckBox { IsChecked = s.SdrXvtrSameAsRig, Content = "l'SDR usa il transverter della radio (RF − oscillatore)" }, "Per un SDR collegato sulla IF del transverter: es. 144,350 MHz con oscillatore 116 MHz → l'SDR va a 28,350 MHz. Vale se sotto non è attivo un transverter dell'SDR.");
        _sdrXvtr = Row("Sull'SDR", new CheckBox { IsChecked = s.SdrXvtrOn, Content = "l'SDR riceve dietro un suo transverter" });
        _sdrXvtrLo = Row("Oscillatore dell'SDR (MHz)", new NumericUpDown { Value = (decimal)s.SdrXvtrLoMHz, Minimum = 0, Maximum = 250000, Increment = 1, FormatString = "0.000###", MinWidth = 140 });
        _sdrXvtrInv = Row("", new CheckBox { IsChecked = s.SdrXvtrInverted, Content = "oscillatore sopra (RF = oscillatore − IF)" });
        Section("Audio");
        var ins = new List<string> { "predefinito" }; var outs = new List<string> { "predefinito" };
        try { ins.AddRange(YaContest.Rtty.RttyEngine.CaptureDevices().Select(d => d.Name)); outs.AddRange(YaContest.Rtty.RttyEngine.PlaybackDevices().Select(d => d.Name)); } catch { }
        _audIn = Row("Ingresso (dalla radio)", Combo(ins, s.AudioInDevice >= 0 && s.AudioInDevice + 1 < ins.Count ? ins[s.AudioInDevice + 1] : "predefinito"));
        _audOut = Row("Uscita (verso la radio)", Combo(outs, s.AudioOutDevice >= 0 && s.AudioOutDevice + 1 < outs.Count ? outs[s.AudioOutDevice + 1] : "predefinito"));
        // riduzione del rumore in SSB (RNNoise): l'audio pulito esce dal PC, non dalla radio
        bool nrLib = YaContest.Radio.Audio.Denoiser.Available;
        _nrOn = Row("Riduzione del rumore in SSB (rete neurale RNNoise)",
            new CheckBox { IsChecked = s.DenoiseOn, IsEnabled = nrLib, Content = nrLib ? "Ascolta la ricezione ripulita sulle cuffie del PC (prova; spenta di serie)" : "non disponibile: manca la libreria yadenoise" },
            "IMPORTANTE: l'audio ripulito si sente SOLO dalle cuffie o dagli altoparlanti COLLEGATI AL PC (l'uscita qui sotto), NON dall'altoparlante o dalla presa cuffie della radio, " +
            "che danno sempre l'audio originale col rumore. Prende l'audio dall'ingresso qui sopra (o dall'audio di rete della radio). Lavora solo in SSB, AM e FM: in CW, RTTY e digitali " +
            "l'audio passa com'è. Ritardo circa 60–70 ms, CPU circa 1–2 % di un core. Con segnali deboli (sotto circa 5 dB S/N) toglie anche parte della voce. Ctrl+Maiusc+N la accende e la spegne.");
        _nrOn.IsCheckedChanged += (_, _) => { if (_nrOn.IsChecked == true) MainWindow.ShowDenoiseNoticeOnce(this, s); };
        var pcOuts = new List<string> { "predefinito" };
        try { pcOuts.AddRange(YaContest.Radio.Audio.Denoiser.PlaybackDevices()); } catch { }
        _nrOut = Row("Uscita per l'ascolto (cuffie del PC)", Combo(pcOuts, string.IsNullOrEmpty(s.DenoiseOutDevice) ? "predefinito" : s.DenoiseOutDevice),
            "Scheda o cuffie del PC su cui ascoltare. Non la scheda audio collegata alla radio (quella è l'uscita verso la radio, per la trasmissione). Per riascoltare non può restare su «predefinito» insieme all'uscita verso la radio.");
        _nrMix = Row("Miscela (% di audio ripulito)", Num(s.DenoiseMix, 0, 100),
            "100 = solo audio ripulito (rumore tra le parole −20…−25 dB, ma con segnali deboli si perde voce); 70 (consigliato) = rumore −10 dB senza perdere comprensibilità; 50 = −6 dB.");
        _nrBuf = Row("Riserva audio (ms)", Num(s.DenoiseBufferMs, 20, 300), "Più alta = meno buchi nell'audio ma più ritardo. 30 ms va bene quasi sempre.");
        _heardOn = Row("Riascolto degli ultimi 30 secondi", new CheckBox { IsChecked = s.HeardOn, Content = "tiene in memoria gli ultimi 30 secondi ricevuti, da riascoltare" },
            "Alt+Y li riascolta sulle cuffie del PC (ripremuto, smette), Alt+Maiusc+Y li salva in un file. In memoria, circa 0,5 MB: sul disco non va niente finché non salvi. Prende l'audio dall'ingresso qui sopra (o dall'audio di rete della radio). Con una trasmissione si ferma da solo.");
        _recOn = Row("Registratore dei QSO", new CheckBox { IsChecked = s.RecOn, Content = "salva l'audio di ogni QSO, da riascoltare dal log" },
            "Prende l'audio dall'ingresso qui sopra (o dall'audio di rete della radio). I file WAV stanno in una cartella accanto al log, circa 0,4 MB per QSO. Ctrl+tasto destro sul QSO nel log: Riascolta questo QSO.");
        _recBef = Row("Da quanti secondi prima", Num(s.RecBeforeS, 1, 120), "Secondi di audio prima della registrazione del QSO nel log.");
        _recAft = Row("Fino a quanti secondi dopo", Num(s.RecAfterS, 0, 120));
        _recGb = Row("Spazio massimo per ogni log (GB)", new NumericUpDown { Value = (decimal)s.RecMaxGB, Minimum = 0.1m, Maximum = 500, Increment = 0.5m, FormatString = "0.0", MinWidth = 140 }, "Oltre questo spazio si cancellano le registrazioni più vecchie di quel log.");
        Section("Schermo");
        _swRender = Row("Disegno software", new CheckBox { IsChecked = s.RenderMode == "software", Content = "Disegno software (PC/schede video vecchie)" }, "Per finestra nera, sfarfallio o blocchi con driver video vecchi. Vale dal prossimo avvio del programma.");
        BuildSo2r(s, ports);
        Section("Amplificatore");
        _ampType = Row("Modello", Combo(AmpAdapter.Types.Values, AmpAdapter.Types.GetValueOrDefault(s.AmpType, AmpAdapter.Types["none"])),
            "Stato nella barra in basso (clic = OPER/STBY, Ctrl+clic = reset). Elenco e protocolli in docs/AMPLIFICATORI.md.");
        _ampPort = Row("Porta COM dell'ampli", Combo(ports, s.AmpPort), "Una porta solo per l'ampli (Italab: 115200; ACOM S: 9600; 2000A: 1200; SPE: 115200; Elecraft: 38400).");
        _ampBaud = Row("Velocità (0 = standard)", Num(s.AmpBaud, 0, 921600));
        _ampHost = Row("Indirizzo IP (ampli in rete)", Tb(s.AmpHost), "PowerGenius XL, KPA1500 o SPE via rete; vuoto = porta COM.");
        _ampTcp = Row("Porta di rete (0 = standard)", Num(s.AmpTcpPort, 0, 65535));
        _ampFollow = Row("Banda automatica", new CheckBox { IsChecked = s.AmpFollowBand, Content = "L'ampli segue la banda della radio (mai durante la trasmissione)" });
        // bande dell'amplificatore: quelle coperte dal modello si possono escludere una per una
        _ampExcluded = new HashSet<string>(s.AmpExcludedBands, StringComparer.OrdinalIgnoreCase);
        _ampBandsPanel = new WrapPanel();
        Row("Bande escluse per l'ampli", _ampBandsPanel, "Spunta le bande su cui l'ampli non deve lavorare (es. 6 m senza antenna, 60 m). Le bande che il modello non copre sono già escluse. " +
            "Le bande del contest non bloccano mai: fuori contest si lavora anche per i diplomi.");
        _ampType.SelectionChanged += (_, _) => FillAmpBands();
        FillAmpBands();
        _ampAction = Row("Fuori dalle bande ammesse", Combo(AmpActions.Select(a => a.Label), AmpActions.FirstOrDefault(a => a.Key == s.AmpOutOfBand).Label ?? AmpActions[0].Label),
            "STBY: l'ampli va in standby e si trasmette senza (prima del PTT il programma aspetta la conferma). Mai comandi mentre si trasmette.");
        _ampAuto = Row("", new CheckBox { IsChecked = s.AmpAutoOperate, Content = "Rimetti OPER al ritorno su una banda ammessa (solo se lo STBY l'aveva messo il programma e senza allarmi)" });
        _ampContestWarn = Row("", new CheckBox { IsChecked = s.AmpContestBandWarn, Content = "Avvisa quando la banda non è del contest aperto (solo avviso)" });
        _ampPanel = Row("Pannello SPE Expert", new CheckBox { IsChecked = s.AmpPanel, Content = "Pannello con comandi e strumenti dell'Expert" }, "Dal menu Impostazioni › Pannello SPE Expert, o col tasto destro sullo stato dell'ampli in basso. Solo per gli SPE Expert.");
        Section("Rotore");
        var rotBtn = new Button { Content = "Rotori d'antenna…", HorizontalAlignment = HorizontalAlignment.Left };
        rotBtn.Click += (_, _) => w.OpenRotorSettings(this);
        Row("Rotori", rotBtn, "Da uno a quattro rotori, con bande, settori vietati, overlap e pannello nella finestra principale. Anche dal menu Impostazioni › Rotori d'antenna.");
        BuildUntested(s, bandBtn, rotBtn);
    }

    static readonly Dictionary<string, string> RigTypes = new()
    {
        ["none"] = "nessuna radio", ["hamlib"] = "porta COM / USB (Hamlib)", ["icom-lan"] = "Icom in rete LAN",
        ["kenwood-lan"] = "Kenwood TS-890 / TS-990 in rete LAN", ["rigctld"] = "rigctld esterno",
        ["ip-trx-ctrl"] = "IP-TRX-CTRL (server remoto)",
    };

    // ------------------------------------------------------------------ IP-TRX-CTRL (server remoto)
    TextBox _rmHost = null!, _rmCode = null!;
    NumericUpDown _rmCtl = null!, _rmAud = null!, _rmBuf = null!;
    ComboBox _rmWide = null!, _rmOut = null!, _rmMic = null!;
    CheckBox _rmMicOn = null!;
    TextBlock _rmPairInfo = null!;
    string? _rmNewKey, _rmNewFp;   // abbinamento fatto in questa finestra (vale con OK)
    static readonly Dictionary<string, string> WideModes = new()
    {
        ["auto"] = "Automatico (solo con collegamento stabile)", ["always"] = "Sempre", ["never"] = "Mai (solo comandi e audio in cuffia)",
    };

    void BuildRemoteSection(Settings s, MainWindow w)
    {
        Section("IP-TRX-CTRL (radio remota attraverso il server accanto alla radio)");
        _rmHost = Row("Indirizzo del server", Tb(s.RemoteHost),
            "Collegamento «IP-TRX-CTRL (server remoto)»: YA-CONTEST fa da client di IP-TRX-CTRL (di IC8TEM). IP o nome del PC con il server: in rete locale, con una VPN, " +
            "oppure l'IP pubblico della stazione con le due porte inoltrate sul router. Il ritrovo automatico sui broker MQTT del client IP-TRX-CTRL qui non c'è.");
        _rmCtl = Row("Porta di controllo (TCP)", Num(s.RemoteControlPort, 0, 65535), "Sul server: Impostazioni › PORTE APERTE SUL ROUTER › Controllo, poi «Usa queste porte» (le porte automatiche cambiano a ogni avvio).");
        _rmAud = Row("Porta audio (TCP)", Num(s.RemoteAudioPort, 0, 65535), "La seconda porta scelta sul server (Audio).");
        var pairRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        _rmCode = new TextBox { Width = 170, Watermark = "482 913 0571" };
        var pairBtn = new Button { Content = "Abbina" };
        var forgetBtn = new Button { Content = "Dimentica" };
        pairRow.Children.Add(_rmCode); pairRow.Children.Add(pairBtn); pairRow.Children.Add(forgetBtn);
        Row("Numero di abbinamento", pairRow,
            "Una volta sola: sul server apri «Abbina un nuovo client» e scrivi qui il numero di 10 cifre (vale 10 minuti), oppure il codice fisso di 12 cifre se sul server è attivo " +
            "(i client abbinati col codice fisso di solito partono in solo ascolto: si cambia sul server). La chiave resta nelle impostazioni di YA-CONTEST come una password.");
        _rmPairInfo = Row("Abbinamento", Ui.Text(s.RemoteKey.Length > 0 ? "abbinato · impronta " + s.RemoteFingerprint : Settings.SecretLost(nameof(s.RemoteKey)) ? "da rifare: la chiave era cifrata per un altro PC" : "non abbinato", 12));
        pairBtn.Click += async (_, _) =>
        {
            string host = (_rmHost.Text ?? "").Trim(); int port = (int)(_rmCtl.Value ?? 0);
            if (host.Length == 0 || port <= 0) { _rmPairInfo.Text = "scrivi prima indirizzo e porta di controllo del server"; return; }
            pairBtn.IsEnabled = false;
            _rmPairInfo.Text = "abbinamento in corso (calcolo delle chiavi, qualche secondo)…";
            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60));
                var key = await YaContest.Radio.IpTrx.IpTrxClient.PairAsync(host, port, _rmCode.Text ?? "", cts.Token);
                _rmNewKey = Convert.ToBase64String(key);
                _rmNewFp = YaContest.Radio.IpTrx.IpTrxCrypto.Fingerprint(key);
                System.Security.Cryptography.CryptographicOperations.ZeroMemory(key);
                _rmCode.Text = "";
                _rmPairInfo.Text = "abbinato · impronta " + _rmNewFp + " (confrontala con quella del server; vale con OK)";
            }
            catch (Exception ex) { _rmPairInfo.Text = "abbinamento non riuscito: " + ErrorText.Of(ex); }
            finally { pairBtn.IsEnabled = true; }
        };
        forgetBtn.Click += (_, _) => { _rmNewKey = ""; _rmNewFp = ""; _rmPairInfo.Text = "abbinamento tolto (vale con OK)"; };
        _rmWide = Row("Flusso a banda larga", Combo(WideModes.Values, WideModes.GetValueOrDefault(s.RemoteWideband, WideModes["auto"])),
            "Banda larga = panadapter dal server (e audio verso la radio un po' migliore). Automatico: passa solo se la linea è stabile (perdita < 1 %, jitter < 20 ms, " +
            "ritardo < 250 ms per 10 s) e si sospende se peggiora (perdita > 3 %, jitter > 40 ms o ritardo > 400 ms): restano comandi e audio in cuffia. " +
            "Lo stato è nella barra in basso («Remoto: banda larga» / «Remoto: solo comandi e audio») e nel panadapter.");
        var pcOuts = new List<string> { "predefinito" };
        try { pcOuts.AddRange(YaContest.Radio.Audio.Denoiser.PlaybackDevices()); } catch { }
        _rmOut = Row("Cuffie del PC", Combo(pcOuts, string.IsNullOrEmpty(s.RemoteAudioOut) ? "predefinito" : s.RemoteAudioOut),
            "L'audio della radio remota si ascolta dalle cuffie o dagli altoparlanti COLLEGATI AL PC (non dalla radio, che è lontana). Con la riduzione del rumore accesa passa per RNNoise.");
        _rmBuf = Row("Riserva audio in cuffia (ms)", Num(s.RemoteAudioBufferMs, 60, 500), "Su internet l'audio arriva a raffiche: 150 ms va bene quasi sempre; più alta = meno buchi ma più ritardo.");
        var mics = new List<string> { "predefinito" };
        try { mics.AddRange(YaContest.Rtty.RttyEngine.CaptureDevices().Select(d => d.Name)); } catch { }
        _rmMic = Row("Microfono del PC", Combo(mics, string.IsNullOrEmpty(s.RemoteMicIn) ? "predefinito" : s.RemoteMicIn));
        _rmMicOn = Row("", new CheckBox { IsChecked = s.RemoteMicOn, Content = "Manda il microfono alla radio durante il PTT (solo SSB, AM, FM)" },
            "I messaggi vocali (WAV), l'AFSK e il TUNE passano comunque dall'audio di rete. Il PTT e il CW passano sempre dal server: il metodo CW (keyer della radio o DTR/RTS) si sceglie sul server.");
        if (w.Services?.RemoteClient is { } rc)
        {
            var t = rc.Telemetry;
            Row("Stato", Ui.Text($"{rc.Status}" + (t.PttInfo.Length > 0 ? $" · sul server: {t.PttInfo}" : "") + (t.RigName.Length > 0 ? $" · radio {t.RigName}" : ""), 12));
        }
    }
    readonly List<RigCatalog.Entry> _rigs;
    readonly ComboBox _modelCb;
    readonly TextBox _lanHost, _lanUser, _lanPass, _ampHost;
    readonly ComboBox _ampType, _ampPort;
    readonly NumericUpDown _ampBaud, _ampTcp;
    readonly CheckBox _ampFollow, _ampAuto, _ampContestWarn, _ampPanel;
    readonly ComboBox _ampAction;
    readonly WrapPanel _ampBandsPanel;
    HashSet<string> _ampExcluded;
    readonly ComboBox _dataMeans; readonly NumericUpDown _txMax;
    static readonly (string Key, string Label)[] DataMeans = { ("contest", "secondo il contest"), ("rtty", "RTTY"), ("ssb", "SSB") };
    static readonly (string Key, string Label)[] AmpActions = { ("stby", "STBY automatico"), ("block", "blocca la trasmissione del programma"), ("warn", "solo avviso") };

    void FillAmpBands()
    {
        _ampBandsPanel.Children.Clear();
        var type = AmpAdapter.Types.FirstOrDefault(kv => kv.Value == _ampType.SelectedItem as string).Key ?? "none";
        var covered = YaContest.Core.Model.AmpBandPolicy.CoveredBands(type);
        if (covered.Count == 0) { _ampBandsPanel.Children.Add(new TextBlock { Text = "(scegli il modello)", Opacity = 0.6 }); return; }
        foreach (var b in covered)
        {
            var cb = new CheckBox { Content = YaContest.Core.Model.AmpBandPolicy.Label(b), IsChecked = _ampExcluded.Contains(b), Margin = new Thickness(0, 0, 10, 0) };
            var band = b;
            cb.IsCheckedChanged += (_, _) => { if (cb.IsChecked == true) _ampExcluded.Add(band); else _ampExcluded.Remove(band); };
            _ampBandsPanel.Children.Add(cb);
        }
    }
    readonly CheckBox _lanAdmin, _lanAudio;
    readonly NumericUpDown _lanPort;

    static readonly Dictionary<int, string> TciRates = new() { [48000] = "48 kHz", [96000] = "96 kHz", [192000] = "192 kHz", [384000] = "384 kHz" };

    internal static IEnumerable<string> SafePorts() { try { return System.IO.Ports.SerialPort.GetPortNames().OrderBy(p => p); } catch { return Array.Empty<string>(); } }

    protected override void Apply()
    {
        _s.RigType = RigTypes.FirstOrDefault(kv => kv.Value == _rigType.SelectedItem as string).Key ?? "none";
        _s.SpaceSkipsRst = _spaceSkips.IsChecked == true; _s.FreeEntry = _freeEntry.IsChecked == true;
        _s.EnterMode = EnterModes.FirstOrDefault(kv => kv.Value == _enter.SelectedItem as string).Key ?? "esm";
        _s.IncompleteQso = IncompleteModes.FirstOrDefault(kv => kv.Value == _incomplete.SelectedItem as string).Key ?? "warn";
        _s.AutoRunSp = _autoRun.IsChecked == true; _s.ClearOnQsy = _clearQsy.IsChecked == true; _s.CwTuNow = _tuNow.IsChecked == true; _s.WorkDupes = _workDupes.IsChecked == true; _s.CatLostWarn = _catWarn.IsChecked == true;
        _s.TxMaxSeconds = (int)(_txMax.Value ?? 120);
        _s.RigDataMeans = DataMeans.FirstOrDefault(a => a.Label == _dataMeans.SelectedItem as string).Key ?? "contest";
        _s.EsmAskMissing = _askMissing.IsChecked == true; _s.CodeAsk = _codeAsk.IsChecked == true; _s.RuleBanner = _ruleBanner.IsChecked == true; _s.LateZero = _lateZero.IsChecked == true;
        _s.UnfinishedList = _todo.IsChecked == true; _s.OperatorBar = _opBar.IsChecked == true; _s.MarkUnconfirmedLoc = _markLoc.IsChecked == true; _s.LocatorCountryWarn = _locCty.IsChecked == true;
        _s.UnknownCountryWarn = _unkCty.IsChecked == true; _s.CallVariantWarn = _variant.IsChecked == true;
        if (_rigs.FirstOrDefault(r => r.Label == _modelCb.SelectedItem as string) is { } rig) _s.HamlibModel = rig.Model;
        _s.RigPort = _port.SelectedItem as string ?? "";
        _s.RemoteHost = (_rmHost.Text ?? "").Trim(); _s.RemoteControlPort = (int)(_rmCtl.Value ?? 0); _s.RemoteAudioPort = (int)(_rmAud.Value ?? 0);
        if (_rmNewKey != null) { _s.RemoteKey = _rmNewKey; _s.RemoteFingerprint = _rmNewFp ?? ""; }
        _s.RemoteWideband = WideModes.FirstOrDefault(kv => kv.Value == _rmWide.SelectedItem as string).Key ?? "auto";
        _s.RemoteAudioOut = _rmOut.SelectedItem as string is { } ro && ro != "predefinito" ? ro : "";
        _s.RemoteMicIn = _rmMic.SelectedItem as string is { } rm && rm != "predefinito" ? rm : "";
        _s.RemoteMicOn = _rmMicOn.IsChecked == true; _s.RemoteAudioBufferMs = (int)(_rmBuf.Value ?? 150);
        _s.RigLanHost = (_lanHost.Text ?? "").Trim(); _s.RigLanPort = (int)(_lanPort.Value ?? 0); _s.RigLanUser = (_lanUser.Text ?? "").Trim(); _s.RigLanPassword = _lanPass.Text ?? ""; _s.RigLanAdmin = _lanAdmin.IsChecked == true; _s.RigLanAudio = _lanAudio.IsChecked == true;
        _s.AmpType = AmpAdapter.Types.FirstOrDefault(kv => kv.Value == _ampType.SelectedItem as string).Key ?? "none"; _s.AmpPort = _ampPort.SelectedItem as string ?? "";
        _s.AmpBaud = (int)(_ampBaud.Value ?? 0); _s.AmpHost = (_ampHost.Text ?? "").Trim(); _s.AmpTcpPort = (int)(_ampTcp.Value ?? 0); _s.AmpFollowBand = _ampFollow.IsChecked == true;
        _s.AmpExcludedBands = _ampExcluded.OrderBy(b => b).ToList(); _s.AmpAutoOperate = _ampAuto.IsChecked == true; _s.AmpContestBandWarn = _ampContestWarn.IsChecked == true; _s.AmpPanel = _ampPanel.IsChecked == true;
        _s.AmpOutOfBand = AmpActions.FirstOrDefault(a => a.Label == _ampAction.SelectedItem as string).Key ?? "stby";
        ApplySo2r();
        _s.RigBaud = (int)(_baud.Value ?? 19200); _s.RigShareThroughBridge = _bridge.IsChecked == true; _s.RigctldHost = _rigctld.Text ?? ""; _s.HamlibPath = _hamlibPath.Text ?? "";
        _s.ReadRadioTx = _readTx.IsChecked == true; _s.FollowMain = _followMain.IsChecked == true;
        _s.PttMethod = _ptt.SelectedItem as string ?? "cat"; _s.PttPort = _pttPort.SelectedItem as string ?? ""; _s.PttLeadMs = (int)(_pttLead.Value ?? 50); _s.RttyLeadMs = (int)(_rttyLead.Value ?? 150); _s.PttTailMs = (int)(_pttTail.Value ?? 30); _s.CwKeyer = _cw.SelectedItem as string ?? "none"; _s.CwPort = _cwPort.SelectedItem as string ?? "";
        _s.CwCatPacing = CwPacings.FirstOrDefault(kv => kv.Value == _cwPacing.SelectedItem as string).Key ?? "auto"; _s.VerboseLog = _verbose.IsChecked == true;
        _s.CwWpm = (int)(_wpm.Value ?? 28); _s.CwWeight = (int)(_cwWeight.Value ?? 50); _s.CwFilterHz = (int)(_cwFilter.Value ?? 500); _s.TuneSeconds = (int)(_tune.Value ?? 5); _s.TxAudioTci = _tci.IsChecked == true; _s.TciAddress = string.IsNullOrWhiteSpace(_tciAddr.Text) ? YaContest.Radio.Audio.TciAudio.DefaultAddress : _tciAddr.Text.Trim(); _s.CwCutNumbers = CutLabels.FirstOrDefault(kv => kv.Value == _cut.SelectedItem as string).Key ?? ""; _s.RttyTx = _rtty.SelectedItem as string ?? "afsk"; _s.RttyFskPort = _fskPort.SelectedItem as string ?? "";
        _s.RigFilterOn = _rfOn.IsChecked == true; _s.RigFilterData = (int)(_rfDg.Value ?? 3000);
        _s.RigFilterCw = (int)(_rfCw.Value ?? 600); _s.RigFilterCwWide = (int)(_rfCwW.Value ?? 1200);
        _s.RigFilterRtty = (int)(_rfRy.Value ?? 250); _s.RigFilterRttyWide = (int)(_rfRyW.Value ?? 500);
        _s.RigFilterSsb = (int)(_rfPh.Value ?? 2400); _s.RigFilterSsbWide = (int)(_rfPhW.Value ?? 3000);
        _s.RttyMark = (int)(_mark.Value ?? 2125); _s.RttyShift = (int)(_shift.Value ?? 170);
        var oldRender = _s.RenderMode;
        _s.RenderMode = _swRender.IsChecked == true ? "software" : oldRender == "software" ? "auto" : oldRender;
        if (_s.RenderMode != oldRender && Owner is MainWindow mw) mw.Toast("Disegno " + (_s.RenderMode == "software" ? "software" : "automatico") + ": vale dal prossimo avvio");
        _s.CwDecoder = _cwDec.IsChecked == true; _s.CutNumbers = _cutNr.IsChecked == true; if (CwAudioDecoder.DeepAvailable) _s.CwDeep = _cwDeep.IsChecked == true; _s.CwPitchHz = (int)(_cwPitch.Value ?? 600);
        _s.CwDecoderAutoCall = _cwAutoCall.IsChecked == true; _s.AudioSkimmerOn = _askOn.IsChecked == true; _s.CallResolverOn = _callRes.IsChecked == true;
        _s.AudioSkimmerMaxChannels = (int)(_askCh.Value ?? 8); _s.AudioSkimmerMinSnrDb = (double)(_askSnr.Value ?? 10);
        _s.SdrplayOn = _sdrOn.IsChecked == true; _s.SdrplayDiversity = _sdrDiv.IsChecked == true; _s.SdrplayAgc = _sdrAgc.IsChecked == true;
        _s.SdrplayGainReduction = (int)(_sdrGr.Value ?? 40); _s.SdrplayLna = (int)(_sdrLna.Value ?? 2);
        _s.PanWfRowsPerSec = (int)(_panSpeed.Value ?? 12); _s.PanAvg = (int)(_panAvg.Value ?? 3); _s.PanPalette = _panPal.SelectedItem as string ?? "classica"; _s.PanSpots = _panSpots.IsChecked == true; _s.PanSideList = _panSide.IsChecked == true; _s.PanFloorDb = (double)(_panFloor.Value ?? -100); _s.PanRangeDb = (double)(_panRange.Value ?? 50); _s.PanAutoFloor = _panAuto.IsChecked == true;
        _s.PanSource = PanSources.FirstOrDefault(kv => kv.Value == _panSrc.SelectedItem as string).Key ?? Settings.PanSourceSdrplay;
        _s.PanIfTap = _ifTap.IsChecked == true; _s.PanIfKHz = (double)(_ifKHz.Value ?? 8215); _s.PanIfSide = Math.Max(0, _ifSide.SelectedIndex);
        _s.PanIfCorrCwHz = (double)(_ifCw.Value ?? 0); _s.PanIfCorrSsbHz = (double)(_ifSsb.Value ?? 0); _s.PanIfCorrRttyHz = (double)(_ifRy.Value ?? 0);
        _s.PanIf12CorrHz = (double)(_if12Corr.Value ?? 0); _s.PanIf12Invert = _if12Inv.IsChecked == true; _s.PanIf12Rtty = _if12Ry.IsChecked == true;
        _s.PanLendToVhf = _panVhf.IsChecked == true;
        _s.TciIqReceiver = (int)(_tciRx.Value ?? 0); _s.TciIqRate = TciRates.FirstOrDefault(kv => kv.Value == _tciRate.SelectedItem as string).Key is > 0 and var tr ? tr : 192000;
        _s.ExtIoDll = (_extDll.Text ?? "").Trim().Trim('"'); _s.ExtIoShowGui = _extGui.IsChecked == true;
        _s.RttySkimmerOn = _skimRy.IsChecked == true; _s.ScopeSkimmerOn = _skimSc.IsChecked == true;
        _s.YaesuScopePort = _yaePort.SelectedItem as string ?? ""; _s.Ft4222Path = (_ftPath.Text ?? "").Trim().Trim('"');
        _s.Ic7610D3xxPath = (_d3xxPath.Text ?? "").Trim(); _s.Ic7610CenterOffsetHz = (double)(_icomOffset.Value ?? 0); _s.Ic7610InvertIq = _icomInvert.IsChecked == true;
        _s.SkimmerOn = _skimOn.IsChecked == true; _s.SkimmerAuto = _skimAuto.IsChecked == true; _s.SkimmerMaxChannels = (int)(_skimCh.Value ?? 12); _s.SkimmerMinSnrDb = (double)(_skimSnr.Value ?? 10);
        _s.SdrXvtrSameAsRig = _sdrSameXvtr.IsChecked == true; _s.SdrplayLoLock = _sdrLoLock.IsChecked == true; _s.TxBlockBeacons = _txBeacons.IsChecked == true; _s.SdrXvtrOn = _sdrXvtr.IsChecked == true; _s.SdrXvtrLoMHz = (double)(_sdrXvtrLo.Value ?? 116); _s.SdrXvtrInverted = _sdrXvtrInv.IsChecked == true;
        _s.AudioInDevice = _audIn.SelectedIndex - 1; _s.AudioOutDevice = _audOut.SelectedIndex - 1;
        _s.DenoiseOn = _nrOn.IsChecked == true; _s.DenoiseMix = (int)(_nrMix.Value ?? 70); _s.DenoiseBufferMs = (int)(_nrBuf.Value ?? 30);
        _s.HeardOn = _heardOn.IsChecked == true; _s.RecOn = _recOn.IsChecked == true; _s.RecBeforeS = (int)(_recBef.Value ?? 10); _s.RecAfterS = (int)(_recAft.Value ?? 15); _s.RecMaxGB = (double)(_recGb.Value ?? 2);
        _s.DenoiseOutDevice = _nrOut.SelectedItem as string is { } nro && nro != "predefinito" ? nro : "";
        _s.Save();
    }
}

public sealed class NetworkDialog : FormDialog
{
    readonly Settings _s;
    const string Custom1 = "✎ indirizzo tuo n. 1", Custom2 = "✎ indirizzo tuo n. 2";
    readonly List<ClusterCatalog.Entry> _clusters;
    readonly ComboBox _clusterCb;
    readonly TextBox _cluster2;
    readonly TextBox _cluster, _udp, _servers, _backup, _cosbUser, _cosbPass, _runUser, _runPass, _custUser, _custPass, _clEmail, _clCall, _clKey, _wmc;
    readonly TextBox _clPass, _qUser, _qPass, _qKey, _moStation, _moHost, _moSecret;
    readonly TextBox? _qCall;   // con più stazioni
    readonly MultiOpTrustRows _moTrust;
    readonly MultiOpLineRows _moLine;
    readonly MultiOpShareRows _moShare;
    readonly List<QsoRoute> _routes = new();
    readonly StackPanel _routePanel;
    void FillRoutes()
    {
        _routePanel.Children.Clear();
        foreach (var r in _routes.ToList())
        {
            var on = new CheckBox { IsChecked = r.Enabled, VerticalAlignment = VerticalAlignment.Center };
            var name = new TextBox { Text = r.Name, Width = 230, Watermark = "Nome" };
            var fmt = new ComboBox { ItemsSource = RouteFormats.Select(f => f.Label).ToList(), SelectedIndex = Math.Max(0, Array.FindIndex(RouteFormats, f => f.Key == r.Format)), Width = 150 };
            var target = new TextBox { Text = r.Target, Width = 205, Watermark = "host:porta (più destinazioni con ;)" };
            var call = new TextBox { Text = r.StationCall, Width = 140, Watermark = "nominativo di stazione" };
            ToolTip.SetTip(call, "Nominativo di stazione per questa via (es. stazione speciale di un Award); vuoto = il tuo");
            var del = new Button { Content = "✕" };
            on.IsCheckedChanged += (_, _) => r.Enabled = on.IsChecked == true;
            name.TextChanged += (_, _) => r.Name = name.Text ?? "";
            fmt.SelectionChanged += (_, _) => { if (fmt.SelectedIndex >= 0) r.Format = RouteFormats[fmt.SelectedIndex].Key; };
            target.TextChanged += (_, _) => r.Target = (target.Text ?? "").Trim();
            call.TextChanged += (_, _) => r.StationCall = (call.Text ?? "").Trim().ToUpperInvariant();
            del.Click += (_, _) => { _routes.Remove(r); FillRoutes(); };
            // due righe: il riquadro delle impostazioni è stretto
            _routePanel.Children.Add(new Border
            {
                BorderThickness = new Thickness(0, 0, 0, 1), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 128, 128, 128)), Padding = new Thickness(0, 2, 0, 6),
                Child = new StackPanel
                {
                    Spacing = 4,
                    Children =
                    {
                        new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { on, name, fmt } },
                        new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(28, 0, 0, 0), Children = { target, call, del } },
                    }
                }
            });
        }
    }

    static readonly (string Key, string Label)[] QLogMethods = { ("sqlite", "Database (qlog.db)"), ("udp", "UDP (WSJT-X Logged ADIF)") };
    readonly CheckBox _qlOn, _qlBackup, _qlNewer, _backupAsk, _newerLog;
    readonly ComboBox _qlMethod;
    readonly TextBox _qlPath, _qlUdp;
    YaContest.Core.Export.QLogSettings ReadQLog(YaContest.Core.Export.QLogSettings q)
    {
        q.Enabled = _qlOn.IsChecked == true;
        q.Method = _qlMethod.SelectedIndex >= 0 ? QLogMethods[_qlMethod.SelectedIndex].Key : "sqlite";
        q.DbPath = (_qlPath.Text ?? "").Trim(); q.UdpTarget = (_qlUdp.Text ?? "").Trim();
        q.Backup = _qlBackup.IsChecked == true; q.AllowNewerSchema = _qlNewer.IsChecked == true;
        return q;
    }
    static readonly (string Key, string Label)[] RouteFormats = { ("n1mm", "N1MM (XML)"), ("wsjtx", "WSJT-X ADIF"), ("adif", "ADIF") };
    readonly CheckBox _bmDesc, _bmGaps, _ssbOn, _cqCall;
    readonly TextBox _bmColor;
    readonly NumericUpDown _bmNarrow, _bmWide, _bmVhfMin, _bmVhfMax, _bmFar, _ssbSec, _bmPeople, _bmAuto;
    readonly CheckBox _updOn, _updAuto, _rulesAuto;
    readonly CheckBox _auto, _n1mm, _vhfLink, _wsjt, _wsjtOther, _upload, _upThis, _upCosb, _upRun, _upScope, _upBoard, _clOn, _clAll, _qOn, _qLog, _qAll, _moOn, _moBan, _moYield, _moQtc, _moDown;
    readonly ComboBox _moRole, _moRules, _moTx;
    readonly NumericUpDown _moPort;
    readonly NumericUpDown _wport, _mins, _riThr;
    readonly string? _contestId;

    public NetworkDialog(Settings s, YaContest.Core.Contest.ContestDefinition? contest = null, string? scoreStatus = null, Func<Task<string>>? sendScoreNow = null, Control? rules = null) : base("Rete", 680, 760)
    {
        _s = s;
        Section("Cluster / RBN / skimmer");
        _clusters = ClusterCatalog.Load();
        var items = _clusters.Select(c => c.Label).ToList();
        items.Add(Custom1); items.Add(Custom2);
        string sel = _clusters.FirstOrDefault(c => c.Address.Equals(s.ClusterHost, StringComparison.OrdinalIgnoreCase))?.Label
                     ?? (s.ClusterHost == s.ClusterCustom2 && s.ClusterCustom2.Length > 0 ? Custom2 : Custom1);
        _clusterCb = Row("Cluster", Combo(items, sel), "Nodi pubblici con skimmer CW/RTTY (elenco in data/clusters.csv, guida in docs/CLUSTER.md), oppure uno dei due indirizzi tuoi.");
        _clusterCb.MaxDropDownHeight = 420;
        _cluster = Row("Indirizzo tuo n. 1", Tb(s.ClusterCustom1.Length > 0 ? s.ClusterCustom1 : (_clusters.Any(c => c.Address == s.ClusterHost) ? "" : s.ClusterHost)), "host:porta, es. il nodo del tuo club.");
        _cluster2 = Row("Indirizzo tuo n. 2", Tb(s.ClusterCustom2), "host:porta.");
        _auto = Row("Connetti all'avvio", new CheckBox { IsChecked = s.ClusterAutoConnect });
        Section("Band map");
        _bmDesc = Row("Ordine", new CheckBox { IsChecked = s.BandmapDescending, Content = "Frequenze dall'alto verso il basso decrescenti" }, "Spento: la frequenza cresce scendendo (come QARTest). Il righello a sinistra si clicca per portare la radio su quella frequenza.");
        _bmGaps = Row("Spazi liberi", new CheckBox { IsChecked = s.BandmapShowGaps, Content = "Mostra gli spazi senza spot dove chiamare CQ" }, "Calcolati dagli spot ricevuti: uno spazio senza spot non è per forza libero in aria.");
        _bmColor = Row("Colore degli spazi", Tb(s.BandmapGapColor), "#AARRGGBB oppure #RRGGBB, es. #3338B000 (verde trasparente).");
        _bmNarrow = Row("Spazio minimo CW/RTTY/digitali (Hz)", Num(s.BandmapGapNarrowHz, 100, 10000));
        _bmWide = Row("Spazio minimo SSB/AM/FM (Hz)", Num(s.BandmapGapWideHz, 500, 20000));
        _bmVhfMin = Row("Dai 50 MHz in su, da una voce debole (Hz)", Num(s.CqGapVhfMinHz, 500, 20000), "In fonia la distanza cresce con la forza vista sullo spettro; senza spettro vale questa.");
        _bmVhfMax = Row("Dai 50 MHz in su, da una voce fortissima (Hz)", Num(s.CqGapVhfMaxHz, 500, 30000), "Uguale a quella sopra = distanza sempre la stessa.");
        _cqCall = Row("Frequenza di chiamata", new CheckBox { IsChecked = s.CqCallingWarn, Content = "avvisa se il CQ automatico parte lì vicino" }, "Entro 3 kHz da 144,300 (in CW 1 kHz da 144,050) e dalle altre frequenze di chiamata: è solo un avviso.");
        _bmFar = Row("Distanza per «Nascondi oltre… km»", Num(s.BandmapFarKm, 50, 20000), "Si accende nel menu «Filtri» della band map e vale dai 50 MHz in su; chi non ha un locatore noto resta.");
        _bmPeople = Row("Tieni gli spot scritti da persone (minuti)", Num(s.SpotMinutesPeople, YaContest.Core.Contest.SpotAge.Min, YaContest.Core.Contest.SpotAge.Max), "Cluster e chat. Non c'è un limite di numero: uno spot sparisce solo quando scade.");
        _bmAuto = Row("Tieni gli spot automatici (minuti)", Num(s.SpotMinutesAuto, YaContest.Core.Contest.SpotAge.Min, YaContest.Core.Contest.SpotAge.Max), "RBN e skimmer. Con l'RBN sono centinaia l'ora: se la band map è troppo piena abbassa questo numero.");
        _ssbOn = Row("Voci in SSB", new CheckBox { IsChecked = s.SsbPresenceOn, Content = "segnala «SSB?» dove il panadapter vede una voce" }, "Guarda solo lo spettro, senza ascoltare: serve il panadapter aperto. Un clic sul segno porta la radio su quella frequenza.");
        _ssbSec = Row("Il segno SSB? svanisce dopo (s)", Num(s.SsbPresenceSeconds, 3, 600), "Secondi dall'ultima voce; torna se qualcuno riparla.");
        Section("Altri programmi");
        _n1mm = Row("Messaggi UDP come N1MM", new CheckBox { IsChecked = s.N1mmUdp, Content = "RadioInfo e spot (i QSO partono dalle vie d'invio qui sotto)" });
        _udp = Row("Destinazione", Tb(s.N1mmUdpTarget), "Es. 127.0.0.1:12060 (programmi come HamContestMap). Per un band decoder di rete (StationLink, HRS) aggiungi il suo indirizzo, es. 192.168.1.50:12060, o il broadcast della rete, es. 192.168.1.255:12060.");
        _riThr = Row("RadioInfo subito oltre (Hz)", Num(s.N1mmRadioInfoThresholdHz, 10, 100000), "RadioInfo parte subito a ogni cambio di banda, modo, trasmissione e split, e quando la frequenza si sposta di più di questo valore (al massimo 5 pacchetti al secondo, e comunque ogni 10 s). <Freq> è in decine di Hz, come in N1MM (in StationLink «Hz per unit» = 10).");
        _vhfLink = Row("Collegamento modulo VHF", new CheckBox { IsChecked = s.VhfLink, Content = "YA-CONTEST-VHF (chat ON4KST, aircraft scatter)" }, "Solo su questo computer (127.0.0.1:12071). Il modulo VHF parte solo se questa casella è attiva.");
        _wsjt = Row("WSJT-X / JTDX / MSHV / NBMODES", new CheckBox { IsChecked = s.WsjtxUdp, Content = "Ricevi decodifiche e QSO" });
        _wsjtOther = Row("Da un altro PC", new CheckBox { IsChecked = s.WsjtxOtherPcs, Content = "Accetta anche WSJT-X che gira su un altro computer" }, "Spento: contano solo i programmi di questo PC, e i QSO di un'altra postazione non entrano due volte. Accendilo se il tuo WSJT-X è su un PC diverso da questo.");
        _wport = Row("Porta UDP", Num(s.WsjtxPort, 1024, 65535));
        _wmc = Row("Indirizzo multicast", Tb(s.WsjtxMulticast), "Facoltativo, es. 224.0.0.1: lo stesso va messo in WSJT-X (Impostazioni › Reporting › UDP Server). Serve se anche JTAlert o GridTracker ricevono da WSJT-X.");
        Section("Vie d'invio dei QSO (UDP)");
        _routes = (s.QsoRoutes ?? new()).Select(r => new QsoRoute { Name = r.Name, Enabled = r.Enabled, Format = r.Format, Target = r.Target, StationCall = r.StationCall }).ToList();
        _routePanel = new StackPanel { Spacing = 4 };
        var addRoute = new Button { Content = "Aggiungi una via" };
        addRoute.Click += (_, _) => { _routes.Add(new QsoRoute { Name = "Altro log", Enabled = true, Format = "wsjtx", Target = "127.0.0.1:2238" }); FillRoutes(); };
        Row("Vie", new StackPanel { Spacing = 6, Children = { _routePanel, addRoute } },
            "Ogni QSO registrato parte su tutte le vie accese. N1MM: HamConnect di HamAward (127.0.0.1:12060) e programmi come N1MM, con correzioni e cancellazioni. " +
            "WSJT-X ADIF: log di stazione che ricevono da WSJT-X (es. 127.0.0.1:2237). ADIF: testo ADIF di un QSO. Nominativo di stazione: per un Award (stazione speciale); vuoto = il tuo. " +
            "Non mandare alla stessa porta su cui YA-CONTEST riceve da WSJT-X.");
        FillRoutes();
        Section("Password e chiavi");
        Row("Su questo PC", SecretUi.Note());
        Section("Punteggio online");
        var os = s.OnlineScore ??= new OnlineScoreSettings();
        _contestId = contest?.Id;
        Row("Cosa si invia", new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Text = "Di serie non si invia niente. Se lo accendi, ogni pochi minuti YA-CONTEST manda ai server che scegli il punteggio dichiarato: " +
                   "nominativo, operatori, club, categoria (anche ASSISTED o NON-ASSISTED), zone, sezione/provincia, locatore e, per banda, QSO, punti e moltiplicatori. " +
                   "Non manda il log, né i nominativi collegati, né e-mail o indirizzo. Il punteggio appare in classifiche pubbliche durante la gara.",
        });
        _upThis = Row("Questo contest", new CheckBox
        {
            IsChecked = contest != null && os.Contests.Contains(contest.Id, StringComparer.OrdinalIgnoreCase),
            IsEnabled = contest != null,
            Content = contest != null ? $"Invia il punteggio di {contest.Name}" : "Apri prima un contest",
        }, "Si può accendere anche da Impostazioni › Dati e categoria di questo contest.");
        _upload = Row("Tutti i contest", new CheckBox { IsChecked = os.AllContests, Content = "Invia il punteggio in ogni contest che apro" });
        _mins = Row("Ogni (minuti)", Num(os.Minutes, 2, 60), "Minimo 2 minuti. Se un invio non riesce, si ritenta dopo 1, 2, 4… minuti, mai più spesso dell'intervallo scelto.");
        _upCosb = Row("contestonlinescore.com", new CheckBox { IsChecked = os.Cosb, Content = "Contest Online ScoreBoard (COSB)" },
            "Profilo gratuito su contestonlinescore.com/profile: nominativo e password qui sotto (autenticazione HTTP Basic). COSB inoltra i punteggi agli altri tabelloni.");
        _cosbUser = Row("Nominativo COSB", Tb(os.CosbUser, true), "Il nominativo principale del profilo: autentica anche gli altri nominativi del profilo.");
        _cosbPass = Row("Password COSB", SecretUi.Box(os.CosbPassword, nameof(os.CosbPassword)));
        _upScope = Row("contestscope.com", new CheckBox { IsChecked = os.ContestScope, Content = "ContestScope (riceve da contestonlinescore.com)" },
            "ContestScope non ha un indirizzo d'invio: mostra i punteggi arrivati a contestonlinescore.com. Spuntarlo accende l'invio a COSB.");
        _upRun = Row("contest.run", new CheckBox { IsChecked = os.ContestRun, Content = "Live Score di contest.run (R4WW)" },
            "Senza utente e password l'invio è anonimo e il nominativo appare in parte nascosto; con un utente registrato (gratuito) il punteggio è protetto. " +
            "Indirizzo documentato: http://contest.run (non cifrato: la password viaggia in chiaro).");
        _runUser = Row("Utente contest.run", Tb(os.ContestRunUser, true), "Di solito il nominativo; deve coincidere con quello del contest.");
        _runPass = Row("Password contest.run", SecretUi.Box(os.ContestRunPassword, nameof(os.ContestRunPassword)));
        _servers = Row("Altri server (uno per riga)", new TextBox { Text = string.Join("\n", os.CustomUrls), AcceptsReturn = true, Height = 60, Watermark = "es. https://hamscore.com/postxml/" },
            "Server che accettano lo stesso XML <dynamicresults> (POST text/xml).");
        _custUser = Row("Utente altri server", Tb(os.CustomUser));
        _custPass = Row("Password altri server", SecretUi.Box(os.CustomPassword, nameof(os.CustomPassword)));
        _upBoard = Row("Tabellone", new CheckBox { IsChecked = s.ScoreboardButton, Content = "Pulsante «Apri il tabellone» nel riquadro Punteggio" },
            "Apre nel browser la pagina principale del sito scelto qui sopra (senza scelte contestonlinescore.com), anche se non mandi il tuo punteggio. Resta anche in Visualizza.");
        var stTxt = new TextBlock { Text = scoreStatus ?? "", TextWrapping = TextWrapping.Wrap };
        var now = new Button { Content = "Invia ora", IsEnabled = sendScoreNow != null };
        now.Click += async (_, _) =>
        {
            if (sendScoreNow == null) return;
            now.IsEnabled = false; stTxt.Text = "Invio…";
            try { stTxt.Text = await sendScoreNow(); } catch (Exception ex) { stTxt.Text = ErrorText.Of(ex); }
            finally { now.IsEnabled = true; }
        };
        Row("Ultimo invio", new StackPanel { Spacing = 4, Children = { stTxt, now } }, "«Invia ora» usa le impostazioni già salvate: dopo una modifica premi prima OK.");
        Section("Aggiornamento automatico");
        _updOn = Row("Aggiornamento automatico", new CheckBox { IsChecked = s.AutoCheckAppUpdates, Content = "Cerca da solo le versioni nuove di YA-CONTEST" },
            "All'avvio e ogni 6 ore. Spento: nessun controllo e nessuno scaricamento; resta Aiuto › Aggiornamenti del programma › Controlla adesso.");
        _updAuto = Row("Versione nuova", new CheckBox { IsChecked = s.AppUpdateAuto, IsEnabled = s.AutoCheckAppUpdates, Content = "Scaricala e installala quando chiudo il programma" },
            "Mai durante il contest. Senza questa spunta il programma ti avvisa e chiede cosa fare.");
        _updOn.IsCheckedChanged += (_, _) => { _updAuto.IsEnabled = _updOn.IsChecked == true; if (_updOn.IsChecked == true) _updAuto.IsChecked = true; };
        Row("Questa installazione", new SelectableTextBlock { Text = AppServices.UpdateSummary(s), TextWrapping = TextWrapping.Wrap });
        Section("Regole dei contest");
        _rulesAuto = Row("Regole dei contest", new CheckBox { IsChecked = s.RulesAutoUpdate, Content = "Scarica da solo le regole nuove" },
            "All'avvio e ogni 6 ore, mai durante un contest. Un log già cominciato tiene le regole con cui è nato. Spento: le regole cambiano solo con una versione nuova del programma.");
        if (rules != null) Row("Regole in uso", rules);
        Section("Backup");
        _backup = Tb(s.BackupFolder);
        var bkPick = new Button { Content = "Sfoglia…", Margin = new Thickness(6, 0, 0, 0) };
        bkPick.Click += async (_, _) =>
        {
            try
            {
                // si parte dalla cartella già scritta; se non c'è più (chiavetta staccata) decide il sistema
                var now = (_backup.Text ?? "").Trim();
                var start = now.Length > 0 ? await StorageProvider.TryGetFolderFromPathAsync(now) : null;
                var f = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella per le copie di sicurezza del log"), SuggestedStartLocation = start });
                if (f.FirstOrDefault()?.TryGetLocalPath() is { } d) _backup.Text = d;
            }
            catch (Exception ex) { Diagnostics.Write("Cartella di copia", ex); }
        };
        // il pulsante resta a destra e la casella prende il posto che avanza, anche con un percorso lungo
        var bkRow = new DockPanel();
        DockPanel.SetDock(bkPick, Dock.Right); bkRow.Children.Add(bkPick); bkRow.Children.Add(_backup);
        Row("Cartella di copia (anche cloud)", bkRow, "Es. la cartella di OneDrive o Dropbox, o una chiavetta. Una copia ogni 10 QSO e ogni 10 minuti, con data e ora nel nome: restano le ultime 5 di ogni log.");
        _backupAsk = Row("Senza cartella", new CheckBox { IsChecked = s.BackupAsk, Content = "Proponila quando apro un contest nuovo" });
        _newerLog = Row("Log di una versione più nuova", new CheckBox { IsChecked = s.NewerLogWarn, Content = "Avvisami quando ne apro uno" },
            "La copia del log com'era si fa comunque, accanto al log, una volta per ogni versione.");
        Section("Club Log");
        _clOn = Row("Invia i QSO a Club Log", new CheckBox { IsChecked = s.ClubLogEnabled, Content = "In tempo reale nella modalità DXpedition" }, "Ogni QSO appena registrato va a clublog.org; senza rete restano in coda e partono quando torna.");
        _clAll = Row("Anche nei contest", new CheckBox { IsChecked = s.ClubLogAllContests, Content = "Non solo in DXpedition" });
        _clEmail = Row("E-mail Club Log", Tb(s.ClubLogEmail));
        _clPass = Row("Password Club Log", SecretUi.Box(s.ClubLogPassword, nameof(s.ClubLogPassword)), "Meglio la «Application Password» creata nelle impostazioni di Club Log.");
        _clCall = Row("Nominativo del log", Tb(s.ClubLogCallsign), "Vuoto = il nominativo della stazione (es. quello della DXpedition).");
        _clKey = Row("Chiave API", SecretUi.Mark(Tb(s.ClubLogApiKey), nameof(s.ClubLogApiKey)), "Club Log dà una chiave per ogni programma, su richiesta al suo helpdesk.");
        Section("QRZ.com");
        _qOn = Row("Cerca i nominativi su QRZ", new CheckBox { IsChecked = s.QrzLookup, Content = "Nome, città, locatore e QSL sotto il campo del nominativo" }, "Dati completi con l'abbonamento XML di QRZ; senza, solo una parte. Spento nei contest che vietano le banche dati (WRTC).");
        _qUser = Row("Utente QRZ", Tb(s.QrzUser));
        _qPass = Row("Password QRZ", SecretUi.Box(s.QrzPassword, nameof(s.QrzPassword)));
        _qLog = Row("Invia i QSO al logbook QRZ", new CheckBox { IsChecked = s.QrzLogbookUpload, Content = "In tempo reale, nel log di stazione e in DXpedition" });
        Untested.Attach(_qLog, s, () => "qrz-logbook");
        _qAll = Row("Anche nei contest", new CheckBox { IsChecked = s.QrzAllContests, Content = "In tempo reale anche durante i contest" }, "Spento: a contest finito c'è File › Invia i QSO a LoTW e QRZ.");
        _qKey = Row("Chiave API del logbook", SecretUi.Mark(Tb(s.QrzLogbookKey), nameof(s.QrzLogbookKey)), "Si copia dalle impostazioni del proprio logbook su qrz.com; il logbook deve essere dello stesso nominativo.");
        if (s.QrzPerStation) _qCall = Row("Nominativo del logbook", Tb(s.QrzOwner, true), "Di quale stazione è questa chiave: qui vanno solo i suoi QSO. Le chiavi delle altre stazioni si scrivono in File › Invia i QSO a LoTW e QRZ, col loro log aperto.");
        Section("QLog");
        var ql = s.QLog ?? new YaContest.Core.Export.QLogSettings();
        _qlOn = Row("Invia i QSO a QLog", new CheckBox { IsChecked = ql.Enabled, Content = "Ogni QSO registrato va anche nel log di QLog" },
            "Solo i QSO nuovi: le correzioni e le cancellazioni fatte in YA-CONTEST non arrivano a QLog. Per il log intero: File › Invia tutto il log a QLog (salta i QSO già presenti).");
        Untested.Attach(_qlOn, s, () => "qlog");
        _qlMethod = Row("Metodo", Combo(QLogMethods.Select(m => m.Label).ToList(), QLogMethods.FirstOrDefault(m => m.Key == ql.Method).Label ?? QLogMethods[0].Label),
            "Database: scrive direttamente in qlog.db (solo aggiunte, mai modifiche alle righe di QLog). Con QLog aperto i QSO nuovi compaiono nella sua tabella solo quando QLog la rilegge " +
            "(cambio di filtro o riavvio): QLog non si accorge da solo delle scritture di altri programmi. UDP: più sicuro con QLog aperto, QLog li registra come quelli di WSJT-X.");
        _qlPath = Tb(ql.DbPath);
        _qlPath.Watermark = YaContest.Core.Export.QLogPaths.Default();
        _qlPath.Width = 300;
        var browse = new Button { Content = "Sfoglia…" };
        browse.Click += async (_, _) =>
        {
            var f = await StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions { Title = Lang.T("qlog.db di QLog"), FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("QLog") { Patterns = new[] { "qlog.db", "*.db" } } } });
            if (f.Count > 0 && f[0].TryGetLocalPath() is { } lp) _qlPath.Text = lp;
        };
        Row("File qlog.db", new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { _qlPath, browse } }, "Vuoto = quello di serie di QLog (Windows: %LOCALAPPDATA%\\hamradio\\QLog\\qlog.db; Linux: ~/.local/share/hamradio/QLog/qlog.db; macOS: ~/Library/Application Support/hamradio/QLog/qlog.db).");
        _qlBackup = Row("Copia di sicurezza", new CheckBox { IsChecked = ql.Backup, Content = "Copia qlog.db prima della prima scrittura di ogni sessione" }, "Accanto a qlog.db, come qlog.db.yacontest-data-ora.bak; si tengono le ultime 5.");
        _qlNewer = Row("Schemi più recenti", new CheckBox { IsChecked = ql.AllowNewerSchema, Content = $"Accetta schemi più recenti del {YaContest.Core.Export.QLogDatabase.MaxTestedSchema} (a tuo rischio)" });
        _qlUdp = Row("Indirizzo UDP di QLog", Tb(ql.UdpTarget), "host:porta, di serie 127.0.0.1:2237 (QLog: Impostazioni › WSJT-X). Se anche YA-CONTEST riceve da WSJT-X sulla 2237, cambia una delle due porte.");
        var qlStatus = new TextBlock { TextWrapping = TextWrapping.Wrap };
        var qlTest = new Button { Content = "Prova" };
        qlTest.Click += (_, _) =>
        {
            try { qlStatus.Text = YaContest.Core.Export.QLogSender.Test(ReadQLog(new YaContest.Core.Export.QLogSettings())); }
            catch (Exception ex) { qlStatus.Text = ex is YaContest.Core.Export.QLogException ? ex.Message : ErrorText.Of(ex); }
        };
        Row("Verifica", new StackPanel { Spacing = 4, Children = { qlTest, qlStatus } }, "Apre qlog.db in sola lettura e ne controlla lo schema, senza scrivere.");
        Section("Multi-operatore (più PC in rete)");
        _moOn = Row("Collega più postazioni", new CheckBox { IsChecked = s.MultiOpEnabled, Content = "Log condiviso, chat e interlock di trasmissione" }, "Tutte le postazioni aprono lo stesso contest. Una fa da principale, le altre si collegano al suo indirizzo.");
        Untested.Attach(_moOn, s, () => "multi-op");
        _moRole = Row("Questa postazione", Combo(new[] { "principale", "secondaria" }, s.MultiOpMaster ? "principale" : "secondaria"));
        _moStation = Row("Nome della postazione", Tb(s.MultiOpStation, true), "Es. RUN1, MULT; vuoto = nome del PC. Deve essere diverso su ogni postazione.");
        _moHost = Row("Indirizzo della principale", Tb(s.MultiOpHost), "Solo per le secondarie: IP o nome del PC principale (es. 192.168.1.10). Da un'altra casa: l'indirizzo internet della principale, e sotto la sua porta per internet.");
        _moPort = Row("Porta TCP", Num(s.MultiOpPort, 1024, 65535));
        _moSecret = new TextBox { Text = s.MultiOpSecret, PasswordChar = '•', MinWidth = 220 }; _moTrust = new MultiOpTrustRows(s, _moSecret);
        Row("Parola segreta", _moTrust.Word, "La crea da sola la postazione principale e la passa ai PC che accetti: non c'è da scriverla. Va scritta a mano solo sui PC con una versione più vecchia. Chi non la conosce non può mandare QSO.");
        Row("PC di fiducia", _moTrust.List, "I PC già entrati in rete: si riconoscono dalla loro chiave. «Togli» sulla principale cambia anche la parola: gli altri PC di fiducia ricevono quella nuova da soli.");
        _moLine = new MultiOpLineRows(s, Num(s.MultiOpInternetPort, 1024, 65535));
        Row("Collegamento", _moLine.CipherOnly, MultiOpLineRows.CipherHelp);
        Row("Da altre case", _moLine.Internet, MultiOpLineRows.InternetHelp);
        Row("Porta per internet", _moLine.Port, MultiOpLineRows.PortHelp);
        Row("Linea caduta", _moLine.Alone, MultiOpLineRows.AloneHelp);
        Row("Linea in vista", _moLine.Show, MultiOpLineRows.ShowHelp);
        _moShare = new MultiOpShareRows(s);
        Row("Stazioni viste in casa", _moShare.Spots, MultiOpShareRows.SpotsHelp);
        Row("Paesi corretti a mano", _moShare.Notice, MultiOpShareRows.NoticeHelp);
        var ruleNames = new List<string> { AppServices.AutoRules };
        ruleNames.AddRange(YaContest.Core.MultiOp.InterlockPresets.All.Select(r => r.Name));
        string auto = "";
        if (contest != null)
        {
            var r = AppServices.RulesForContest(contest, (s.EdiSectionFor(contest.Id) + " " + s.Category).Trim());   // come all'avvio del collegamento
            auto = $" Per {contest.Name} con la categoria «{s.Category}»: {r.Name}.";
        }
        _moRules = Row("Regole di trasmissione", Combo(ruleNames, ruleNames.Contains(s.MultiOpRules) ? s.MultiOpRules : AppServices.AutoRules),
            "Automatica = secondo il regolamento del contest aperto e la categoria (multi-single, multi-two, multi-multi)." + auto + " Le altre voci forzano un regolamento.");
        _moTx = Row("Trasmettitore", Combo(new[] { "1 (run)", "2 (mult / TX2)" }, s.MultiOpTx == 2 ? "2 (mult / TX2)" : "1 (run)"));
        _moDown = Row("Rete caduta", new CheckBox { IsChecked = s.NetDownBar, Content = "Striscia in alto con l'ora e il pulsante «Diventa principale»" },
            "Solo sulle secondarie, quando la postazione principale non risponde. Le altre trovano da sole quella nuova, se sono nella stessa rete locale.");
        _moBan = Row("TX VIETATO", new CheckBox { IsChecked = s.TxBanBanner, Content = "Riquadro rosso sopra il log quando la regola vieta di trasmettere" },
            "Dice il motivo e quanto manca. In fonia il microfono resta a te; messaggi, CW, RTTY e TUNE restano bloccati anche senza il riquadro.");
        _moYield = Row("CQ automatico e QSO degli altri", new CheckBox { IsChecked = s.CqYields, Content = "Il CQ automatico aspetta il QSO di un'altra postazione sulla stessa banda" },
            "Il QSO vince sul CQ: quello in aria si ferma, la riga della trasmissione dice chi si aspetta, e riprende da solo. Il QSO dell'altra postazione vale finché ha il nominativo nel campo, e per 45 secondi dall'ultima trasmissione. Con un operatore solo su due PC il CQ si ferma comunque e lo riprendi tu.");
        _moQtc = Row("QTC del WAE", new CheckBox { IsChecked = s.QtcOneStation, Content = "Li manda una postazione sola, scelta sulla principale" },
            "Vale quello della postazione principale. Le altre possono riceverli, non mandarli: così due postazioni non usano lo stesso numero di serie né gli stessi QSO. Si sceglie in «Postazioni in rete» (Alt+J).");
    }
    protected override void Apply()
    {
        _s.ClusterCustom1 = (_cluster.Text ?? "").Trim(); _s.ClusterCustom2 = (_cluster2.Text ?? "").Trim();
        var pick = _clusterCb.SelectedItem as string;
        _s.ClusterHost = pick == Custom1 ? _s.ClusterCustom1 : pick == Custom2 ? _s.ClusterCustom2
                       : _clusters.FirstOrDefault(c => c.Label == pick)?.Address ?? _s.ClusterHost; _s.ClusterAutoConnect = _auto.IsChecked == true; _s.BandmapDescending = _bmDesc.IsChecked == true; _s.BandmapShowGaps = _bmGaps.IsChecked == true; _s.SsbPresenceOn = _ssbOn.IsChecked == true; _s.SsbPresenceSeconds = (int)(_ssbSec.Value ?? 20); _s.BandmapGapColor = (_bmColor.Text ?? "").Trim(); _s.BandmapGapNarrowHz = (int)(_bmNarrow.Value ?? 500); _s.BandmapGapWideHz = (int)(_bmWide.Value ?? 3500); _s.CqGapVhfMinHz = (int)(_bmVhfMin.Value ?? 3000); _s.CqGapVhfMaxHz = (int)(_bmVhfMax.Value ?? 10000); _s.CqCallingWarn = _cqCall.IsChecked == true; _s.BandmapFarKm = (int)(_bmFar.Value ?? 800); _s.SpotMinutesPeople = (int)(_bmPeople.Value ?? 30); _s.SpotMinutesAuto = (int)(_bmAuto.Value ?? 30); _s.N1mmUdp = _n1mm.IsChecked == true; _s.VhfLink = _vhfLink.IsChecked == true; _s.QsoRoutes = _routes.Where(r => r.Target.Trim().Length > 0).ToList(); _s.N1mmUdpTarget = _udp.Text ?? ""; _s.N1mmRadioInfoThresholdHz = (int)(_riThr.Value ?? 1000);
        _s.WsjtxUdp = _wsjt.IsChecked == true; _s.WsjtxOtherPcs = _wsjtOther.IsChecked == true; _s.WsjtxPort = (int)(_wport.Value ?? 2237); _s.WsjtxMulticast = (_wmc.Text ?? "").Trim(); 
        var os = _s.OnlineScore ??= new OnlineScoreSettings();
        os.AllContests = _upload.IsChecked == true; os.Minutes = (int)(_mins.Value ?? 5);
        if (_contestId != null) os.SetEnabledFor(_contestId, _upThis.IsChecked == true);
        os.ContestScope = _upScope.IsChecked == true; os.Cosb = _upCosb.IsChecked == true || os.ContestScope; os.ContestRun = _upRun.IsChecked == true;
        _s.ScoreboardButton = _upBoard.IsChecked == true;
        os.CosbUser = (_cosbUser.Text ?? "").Trim().ToUpperInvariant(); os.CosbPassword = _cosbPass.Text ?? "";
        os.ContestRunUser = (_runUser.Text ?? "").Trim(); os.ContestRunPassword = _runPass.Text ?? "";
        os.CustomUrls = (_servers.Text ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        os.CustomUser = (_custUser.Text ?? "").Trim(); os.CustomPassword = _custPass.Text ?? "";
        _s.AutoCheckAppUpdates = _updOn.IsChecked == true; _s.AppUpdateAuto = _updAuto.IsChecked == true; _s.RulesAutoUpdate = _rulesAuto.IsChecked == true;
        _s.BackupFolder = (_backup.Text ?? "").Trim(); _s.BackupAsk = _backupAsk.IsChecked == true; _s.NewerLogWarn = _newerLog.IsChecked == true;
        _s.ClubLogEnabled = _clOn.IsChecked == true; _s.ClubLogAllContests = _clAll.IsChecked == true; _s.ClubLogEmail = (_clEmail.Text ?? "").Trim();
        _s.ClubLogPassword = _clPass.Text ?? ""; _s.ClubLogCallsign = (_clCall.Text ?? "").Trim().ToUpperInvariant(); _s.ClubLogApiKey = (_clKey.Text ?? "").Trim();
        _s.QrzLookup = _qOn.IsChecked == true; _s.QrzUser = (_qUser.Text ?? "").Trim(); _s.QrzPassword = _qPass.Text ?? "";
        _s.QrzLogbookUpload = _qLog.IsChecked == true; _s.QrzAllContests = _qAll.IsChecked == true; _s.QrzLogbookKey = (_qKey.Text ?? "").Trim(); if (_qCall != null) _s.QrzLogbookCall = (_qCall.Text ?? "").Trim().ToUpperInvariant(); ReadQLog(_s.QLog ??= new YaContest.Core.Export.QLogSettings());
        _s.MultiOpEnabled = _moOn.IsChecked == true; _s.MultiOpMaster = (_moRole.SelectedItem as string) != "secondaria";
        _s.MultiOpStation = (_moStation.Text ?? "").Trim().ToUpperInvariant(); _s.MultiOpHost = (_moHost.Text ?? "").Trim();
        _s.MultiOpPort = (int)(_moPort.Value ?? 12070); _moTrust.Save(); _moLine.Save(); _moShare.Save();
        _s.MultiOpRules = _moRules.SelectedItem as string ?? _s.MultiOpRules; _s.MultiOpTx = (_moTx.SelectedItem as string ?? "1").StartsWith("2") ? 2 : 1;
        _s.TxBanBanner = _moBan.IsChecked == true; _s.CqYields = _moYield.IsChecked == true; _s.QtcOneStation = _moQtc.IsChecked == true; _s.NetDownBar = _moDown.IsChecked == true;
        _s.Save();
    }
}

public sealed partial class MacroDialog : FormDialog
{
    readonly Settings _s;
    readonly Dictionary<string, TextBox> _t = new();
    readonly Dictionary<string, (TextBox label, TextBox text, TextBox wav, CheckBox comp)> _v = new();
    readonly Slider _vol; readonly ComboBox _filter, _compDb; readonly NumericUpDown _lead;
    CheckBox? _autoCrLf, _live;

    static readonly string[] CompNames = { "Spento", "3 dB", "5 dB", "7 dB", "9 dB", "11 dB", "13 dB" };
    static int CompIndex(int db) => db <= 0 ? 0 : Math.Clamp((db - 1) / 2, 1, 6);
    static int CompDb(int index) => index <= 0 ? 0 : 1 + 2 * index;

    /// <param name="group">CW, RTTY o SSB: la finestra si apre su quel tasto (tasto destro sul pulsante della macro).</param>
    /// <param name="run">Falso: sulla versione S&amp;P di quel tasto.</param>
    /// <param name="from">Serie da cui si comincia; quella del contest e quella dell'operatore sono quelle in uso.</param>
    public MacroDialog(Settings s, string? group = null, int key = 0, bool run = true, MessageSource from = MessageSource.General) : base("Macro e messaggi vocali", 1100, 800)
    {
        _s = s;
        _gen = new(s.Macros); _genVoice = new(s.Voice); _store = s.Messages.Clone();
        foreach (var g in new[] { "CW", "RTTY" })
        {
            Section($"Macro {g}  ·  * = mio nominativo, ! = suo nominativo, # = progressivo, {{EXCH}} = scambio, {{LOG}} = registra il QSO, {{WIPE}}, {{SPOT}}" + (g == "CW" ? ", < più veloce, > più lento" : ""));
            if (g == "RTTY")
                _autoCrLf = Row("A capo automatico", new CheckBox { IsChecked = s.RttyAutoCrLf, Content = "A capo prima e dopo ogni macro RTTY (consigliato)" },
                    "Come MMTTY e i programmi da contest: ogni passaggio comincia su una riga nuova da chi riceve. {CR} nel testo = a capo in quel punto.");
            if (g == "RTTY")
                _live = Row("Riquadro del testo libero", new CheckBox { IsChecked = s.RttyLiveTyping, Content = "Trasmetti mentre scrivo" },
                    "Il PTT si chiude al primo carattere e le lettere partono subito; Invio chiude dopo l'ultima, Esc ferma. Spento: si scrive e poi si manda con Invio.");
            for (int i = 1; i <= 12; i++) _t[$"{g}.F{i}"] = Row($"{g} F{i}", Tb(null));
            _t[$"{g}.F{EsmFlow.LocKey}"] = Row($"{g} ESM: manca il locatore", Tb(null), "Con ESM, in RUN, Invio lo manda quando manca solo il locatore; se manca solo il numero manda il tasto con «NR?». Vuoto = AGN.");
            Section($"Macro {g} in S&P  ·  facoltative: vuoto = lo stesso messaggio di RUN");
            for (int i = 1; i <= 12; i++)
                _t[$"{MacroSeries.Sp}{g}.F{i}"] = Row($"{g} S&P F{i}", Tb(null));
        }
        foreach (var t in _t.Values) t.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty && !_loading) ShowUnder(); };

        Section("Fonia (SSB) come in WavPTT: un file WAV per tasto; premuto durante la trasmissione va in coda (50 ms, PTT chiuso); Esc interrompe");
        var volLabel = Ui.Text(VoiceChain.GainText(s.VoiceVolume), 12, false, "YaMuted");
        _vol = new Slider { Minimum = 0, Maximum = 100, Value = s.VoiceVolume, Width = 300, SmallChange = 1, LargeChange = 5, IsSnapToTickEnabled = true, TickFrequency = 1 };
        _vol.PropertyChanged += (_, e) => { if (e.Property == Slider.ValueProperty) volLabel.Text = VoiceChain.GainText((int)_vol.Value); };
        var vp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 }; vp.Children.Add(_vol); vp.Children.Add(volLabel);
        Row("Volume", vp, "Logaritmico: 0 = silenzio, 1 ≈ file così com'è, 50 ≈ ×32, 100 = ×1000; i picchi oltre il massimo vengono limitati.");
        _filter = Row("Filtro", Combo(VoiceChain.FilterNames, VoiceChain.FilterNames[Math.Clamp(s.VoiceFilter, 0, 3)]), "Passa banda Butterworth del 4° ordine, dopo il compressore.");
        _compDb = Row("Compressore", Combo(CompNames, CompNames[CompIndex(s.VoiceCompDb)]), "2:1: i picchi più forti scendono di quei dB, poi altrettanti dB di recupero (più potenza media).");
        _lead = Row("Ritardo PTT → voce (ms)", Num(s.VoiceLeadMs, 0, 300), "Attesa tra la chiusura del PTT e l'inizio del messaggio, per non tagliare la prima sillaba.");

        foreach (var pre in new[] { "", MacroSeries.Sp })
        foreach (int i in Enumerable.Range(1, 12).Concat(pre.Length == 0 ? new[] { EsmFlow.LocKey } : Array.Empty<int>()))
        {
            if (pre.Length > 0 && i == 1) Section("Fonia (SSB) in S&P  ·  facoltativi: senza file WAV vale il messaggio di RUN");
            var id = pre + $"F{i}";
            var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 }; _voiceRows.Add(p);
            var lab = new TextBox { Width = 100, Watermark = "Etichetta" };
            var txt = new TextBox { Width = 120, Watermark = "Testo" };
            var wav = new TextBox { Width = 160, Watermark = "File WAV" };
            wav.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty && !_loading) { LikeGeneral(id); ShowUnder(); } };
            ToolTip.SetTip(wav, "Il file scelto viene copiato nella cartella WAV: " + Settings.WavDir);
            var comp = new CheckBox { IsChecked = false, Content = "composta" };
            ToolTip.SetTip(comp, "Voce composta: dopo il file, il nominativo detto lettera per lettera con le registrazioni della cartella «voce»");
            var log = new CheckBox { IsChecked = false, Content = "registra" };
            ToolTip.SetTip(log, "{LOG}: il tasto manda il messaggio e registra il QSO (anche senza file WAV, se il saluto lo dici a voce)");
            log.IsCheckedChanged += (_, _) => txt.Text = MacroActions.SetLog(txt.Text, log.IsChecked == true);
            txt.TextChanged += (_, _) => log.IsChecked = MacroActions.HasLog(txt.Text);
            var num = NumberBox(txt);
            var browse = new Button { Content = "…" };
            ToolTip.SetTip(browse, "Scegli il file WAV");
            browse.Click += async (_, _) =>
            {
                var f = await StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions { Title = "File WAV", FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("WAV") { Patterns = new[] { "*.wav" } } } });
                var path = f.FirstOrDefault()?.TryGetLocalPath(); if (path == null) return;
                try
                {
                    // come WavPTT: il file sta nella cartella WAV dei dati, così le impostazioni restano valide
                    if (_s.TakeWav(path, _cur.From == MessageSource.Contest ? _cur.Id : "", id) is { } name) wav.Text = name;
                    else _ = new NoticeDialog("File WAV", StationVoiceNote(_s)).ShowDialog(this);
                }
                catch (Exception ex) when (_s.StationVoiceNow is { Own: true }) { _ = new NoticeDialog("File WAV", "File non copiato: " + ErrorText.Of(ex)).ShowDialog(this); }   // il messaggio è anche delle altre stazioni: non si tocca
                catch { wav.Text = path; }
            };
            var play = new Button { Content = "▶" };
            ToolTip.SetTip(play, "Ascolto di prova sulla scheda audio predefinita, senza PTT, con volume, filtro e compressore scelti qui");
            play.Click += (_, _) =>
            {
                try { AppServices.PreviewVoice(_s.StationWav(_cur.From == MessageSource.Contest ? _cur.Id : "", id) is { Length: > 0 } mine ? mine : wav.Text ?? "", (int)_vol.Value, _filter.SelectedIndex, CompDb(_compDb.SelectedIndex)); }
                catch (Exception ex) { ToolTip.SetTip(play, "Ascolto non riuscito: " + ex.Message); }
            };
            var stop = new Button { Content = "■" };
            ToolTip.SetTip(stop, "Ferma l'ascolto");
            stop.Click += (_, _) => AppServices.StopPreview();
            p.Children.Add(lab); p.Children.Add(txt); p.Children.Add(wav); p.Children.Add(browse); p.Children.Add(play); p.Children.Add(stop); p.Children.Add(comp); p.Children.Add(num); p.Children.Add(log);
            _v[id] = (lab, txt, wav, comp);
            Row(pre.Length > 0 ? $"SSB S&P F{i}" : i == EsmFlow.LocKey ? "SSB ESM: manca il locatore" : $"SSB F{i}", p);
        }
        var openVoice = new Button { Content = "Apri la cartella" };
        openVoice.Click += (_, _) =>
        {
            try { Directory.CreateDirectory(AppServices.VoiceDir); _ = Launcher.LaunchDirectoryInfoAsync(new DirectoryInfo(AppServices.VoiceDir)); } catch { }
        };
        var vrow = new StackPanel { Spacing = 6 };
        var vtext = Ui.Text($"Lettere e cifre registrate per il nominativo detto lettera per lettera: {AppServices.VoiceDir} (file a.wav … z.wav, 0.wav … 9.wav).", 11, false, "YaMuted"); vtext.TextWrapping = TextWrapping.Wrap;
        vrow.Children.Add(vtext);
        vrow.Children.Add(openVoice);
        Row("Voce composta", vrow);
        VoiceRows();
        Closed += (_, _) => AppServices.StopPreview();
        SeriesBar(from);

        // aperta dal tasto destro su un pulsante: si va al campo di quel tasto
        var series = run ? "" : MacroSeries.Sp;
        Control? target = group == "SSB" ? (_v.TryGetValue(series + $"F{key}", out var vv) ? vv.wav : null) : _t.GetValueOrDefault($"{series}{group}.F{key}");
        if (target != null)
            Opened += (_, _) => Dispatcher.UIThread.Post(() => { target.BringIntoView(); target.Focus(); }, DispatcherPriority.Background);
    }
    protected override void Apply()
    {
        Keep();
        _s.Macros = _gen; _s.Voice = _genVoice; _s.Messages = _store;
        if (_live != null) _s.RttyLiveTyping = _live.IsChecked == true;
        if (_autoCrLf != null) _s.RttyAutoCrLf = _autoCrLf.IsChecked == true;
        _s.VoiceVolume = (int)_vol.Value; _s.VoiceFilter = Math.Max(0, _filter.SelectedIndex); _s.VoiceCompDb = CompDb(_compDb.SelectedIndex); _s.VoiceLeadMs = (int)(_lead.Value ?? 100);
        ApplyVoiceRows();
        _s.Save();
    }
}

/// <summary>
/// Scelta del contest: una tabella che si ordina per data, nome, nome nel file (Cabrillo o titolo dell'EDI), modo o banda.
/// La data è la prossima volta che si corre; la regola per esteso sta nel suggerimento della riga.
/// </summary>
public sealed class ContestPicker : Window
{
    static int _scope, _when;   // l'ultima scelta resta finché il programma è aperto
    internal static readonly HashSet<string> VhfBands = new(StringComparer.OrdinalIgnoreCase) { "6", "4", "2", "1.25m", "70cm", "33cm", "23cm", "13cm", "9cm", "6cm", "3cm", "1.2cm", "6mm", "4mm", "2.5mm", "2mm", "1.2mm" };
    /// <summary>HF se ha almeno una banda HF (anche con in più 6 m o VHF); altrimenti VHF/UHF/SHF.</summary>
    static bool IsHf(ContestDefinition d) => d.Bands.Count == 0 || d.Bands.Any(b => !VhfBands.Contains(b));

    /// <summary>Motivo per cui la mia stazione non può partecipare (contest riservati a un paese: «solo stazioni in Belgio»),
    /// dal paese del mio nominativo in Stazione; null = può partecipare o paese sconosciuto.</summary>
    internal static string? NotEligible(ContestDefinition d, string? myCall, YaContest.Core.Geo.CtyDat? cty)
    {
        if (d.EligibleCountries.Count == 0 && d.EligibleContinents.Count == 0) return null;
        if (string.IsNullOrWhiteSpace(myCall) || cty == null) return null;
        var m = cty.Lookup(myCall.Trim().ToUpperInvariant());
        return m == null ? null : d.NotEligibleReason(m.Entity.MainPrefix, m.Continent);
    }

    /// <summary>Il nome del contest com'è scritto nel file del log: TName nell'EDI, CONTEST nel Cabrillo.</summary>
    static string FileTitle(ContestDefinition d) => d.IsStationLog ? "ADIF" : Activation.Is(d) ? "ADIF, CSV"
        : string.Equals(d.LogFormat, "edi", StringComparison.OrdinalIgnoreCase) ? "EDI: " + d.Name : d.Cabrillo.Length > 0 ? d.Cabrillo : d.Id;

    static string DateHint(DateKind k) => k switch
    {
        DateKind.Published => "Data scritta nel regolamento o nel calendario degli organizzatori.",
        DateKind.Computed => "Data calcolata dalla regola del contest: controllala prima di partecipare.",
        DateKind.MonthOnly => "Si sa solo il mese: il giorno va controllato sul sito degli organizzatori.",
        DateKind.Past => "Ultima edizione conosciuta: la prossima data non si sa ancora.",
        _ => "Nessuna data.",
    };

    /// <param name="next30">L'elenco si apre sui prossimi 30 giorni.</param>
    public ContestPicker(IReadOnlyList<ContestDefinition> defs, Settings? settings = null, YaContest.Core.Geo.CtyDat? cty = null, bool next30 = false)
    {
        if (next30) _when = 2;
        // contest riservati alle stazioni di un altro paese: in grigio con il motivo, ma selezionabili
        var notOk = new Dictionary<ContestDefinition, string?>(ReferenceEqualityComparer.Instance);
        var dates = new Dictionary<ContestDefinition, ContestDate>(ReferenceEqualityComparer.Instance);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        foreach (var d in defs) { notOk[d] = NotEligible(d, settings?.Station.Call, cty); dates[d] = ContestDates.Next(d, today); }
        Title = "Nuovo contest"; Width = 1000; Height = 660; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var filter = new TextBox { Watermark = "Cerca (nome o codice Cabrillo)" };
        // ambito: HF (anche quelli con in più i 6 m o le VHF) oppure solo VHF/UHF/microonde, come in docs/CONTEST.md
        var scope = new ComboBox { ItemsSource = new[] { "Tutti", "HF", "VHF / UHF / SHF" }, SelectedIndex = _scope, Width = 150, Margin = new Thickness(8, 0, 0, 0) };
        var when = new ComboBox { ItemsSource = new[] { "Tutte le date", "Solo date accertate", "Prossimi 30 giorni" }, SelectedIndex = _when, Width = 180, Margin = new Thickness(8, 0, 0, 0) };
        var top = new DockPanel { Margin = new Thickness(12) };
        DockPanel.SetDock(when, Dock.Right); top.Children.Add(when);
        DockPanel.SetDock(scope, Dock.Right); top.Children.Add(scope); top.Children.Add(filter);
        var list = new ListBox { Margin = new Thickness(12, 0) };
        const string Cols = "200,3*,2.2*,1.1*,1.5*,50";
        string[] heads = { "Data", "Contest", "Cabrillo / titolo EDI", "Modi", "Bande", "Ore" };
        var header = new Grid { ColumnDefinitions = new ColumnDefinitions(Cols), Margin = new Thickness(24, 0, 30, 4) };
        static double Hours(ContestDefinition d) => d.Rules?.Timing?.DurationHours ?? 0;
        Func<ContestDefinition, string>[] text =
        {
            d => dates[d].ToString(), d => d.ListName, FileTitle, d => string.Join("/", d.Modes), d => string.Join(" ", d.Bands),
            d => Hours(d) > 0 ? Hours(d).ToString("0.#") : "",
        };
        int col = Math.Clamp(settings?.ContestSortColumn ?? 0, 0, heads.Length - 1); bool down = settings?.ContestSortDown ?? false;
        IOrderedEnumerable<ContestDefinition> Sorted(IEnumerable<ContestDefinition> l)
        {
            if (col == 0)
            {
                // chi non ha una prossima data sta sempre in fondo; quelli con il solo mese dopo gli altri dello stesso mese
                int Rank(ContestDefinition d) => dates[d].Kind switch { DateKind.None => 2, DateKind.Past => 1, _ => 0 };
                int Day(ContestDefinition d) => (dates[d].Kind == DateKind.MonthOnly ? dates[d].End : dates[d].Start).DayNumber;
                var r = l.OrderBy(Rank);
                return (down ? r.ThenByDescending(Day) : r.ThenBy(Day)).ThenBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase);
            }
            if (col == 5) return (down ? l.OrderByDescending(Hours) : l.OrderBy(Hours)).ThenBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase);
            var o = down ? l.OrderByDescending(text[col], StringComparer.CurrentCultureIgnoreCase) : l.OrderBy(text[col], StringComparer.CurrentCultureIgnoreCase);
            return o.ThenBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase);
        }
        var count = Ui.Text("", 11, false, "YaMuted");
        void Fill()
        {
            var f = (filter.Text ?? "").Trim();
            int sc = Math.Max(0, scope.SelectedIndex), wh = Math.Max(0, when.SelectedIndex);
            var sel = defs.Where(d => sc == 0 || (sc == 1) == IsHf(d))
                .Where(d => wh == 0 || dates[d].Kind == DateKind.Published || wh == 2 && dates[d].Kind == DateKind.Computed)
                .Where(d => wh != 2 || dates[d].Start.DayNumber - today.DayNumber <= 30)
                .Where(d => f.Length == 0 || d.ListName.Contains(f, StringComparison.OrdinalIgnoreCase) || d.Cabrillo.Contains(f, StringComparison.OrdinalIgnoreCase));
            var keep = (list.SelectedItem as ListBoxItem)?.Tag as string;
            var rows = Sorted(sel).Select(d =>
            {
                var g = new Grid { ColumnDefinitions = new ColumnDefinitions(Cols) };
                var why = notOk.GetValueOrDefault(d); var dt = dates[d];
                for (int i = 0; i < heads.Length; i++)
                {
                    var t = new TextBlock { Text = i == 1 && why != null ? $"{d.ListName} ({why})" : text[i](d), FontSize = 12, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 0, 8, 0) };
                    if (i == 0 && dt.Kind != DateKind.Published) { t.Opacity = 0.7; if (dt.Kind != DateKind.Computed) t.FontStyle = FontStyle.Italic; }
                    Grid.SetColumn(t, i); g.Children.Add(t);
                }
                var tip = $"{d.ListName}\n{dt} — {DateHint(dt.Kind)}\n\n{d.When}\n{d.RulesVersion}".TrimEnd() + (why != null ? $"\n\n{why} — puoi aprirlo lo stesso" : "");
                var row = new ListBoxItem { Tag = d.Id, Content = g, Padding = new Thickness(12, 3) };
                ToolTip.SetTip(row, new TextBlock { Text = tip, TextWrapping = TextWrapping.Wrap, MaxWidth = 560, FontSize = 12 });
                if (why != null) row.Opacity = 0.5;   // testo attenuato, ma si può aprire (es. per un controllo, o da portatile)
                return row;
            }).ToList();
            list.ItemsSource = rows;
            list.SelectedItem = rows.FirstOrDefault(r => (string?)r.Tag == keep);
            count.Text = rows.Count == 1 ? "1 contest" : $"{rows.Count} contest";
        }
        void Heads()
        {
            header.Children.Clear();
            for (int i = 0; i < heads.Length; i++)
            {
                int c = i;
                var hb = new Button { Content = heads[i] + (c == col ? (down ? " ▼" : " ▲") : ""), FontSize = 12, FontWeight = FontWeight.Bold, Background = Brushes.Transparent, Padding = new Thickness(0, 2), HorizontalAlignment = HorizontalAlignment.Left };
                ToolTip.SetTip(hb, "Ordina per questa colonna; un altro clic inverte l'ordine");
                hb.Click += (_, _) =>
                {
                    if (col == c) down = !down; else { col = c; down = false; }
                    if (settings != null) { settings.ContestSortColumn = col; settings.ContestSortDown = down; settings.Save(); }
                    Heads(); Fill();
                };
                Grid.SetColumn(hb, i); header.Children.Add(hb);
            }
        }
        Heads();
        filter.TextChanged += (_, _) => Fill();
        scope.SelectionChanged += (_, _) => { _scope = Math.Max(0, scope.SelectedIndex); Fill(); };
        when.SelectionChanged += (_, _) => { _when = Math.Max(0, when.SelectedIndex); Fill(); };
        Fill();
        Opened += (_, _) => filter.Focus();
        var ok = new Button { Content = "Avanti", IsDefault = true, Width = 100 };
        void Done() { if ((list.SelectedItem as ListBoxItem)?.Tag is string id) Close(id); }
        ok.Click += (_, _) => Done();
        list.DoubleTapped += (_, _) => Done();
        var dp = new DockPanel();
        DockPanel.SetDock(top, Dock.Top); dp.Children.Add(top);
        DockPanel.SetDock(header, Dock.Top); dp.Children.Add(header);
        var foot = new DockPanel { Margin = new Thickness(12) };
        var legend = Ui.Text("≈ data calcolata dalla regola, da confermare. In corsivo: giorno non fissato o edizione già passata. Ferma il mouse su una riga per il regolamento.", 11, false, "YaMuted");
        legend.TextWrapping = TextWrapping.Wrap; legend.VerticalAlignment = VerticalAlignment.Center; count.VerticalAlignment = VerticalAlignment.Center; count.Margin = new Thickness(12, 0);
        DockPanel.SetDock(ok, Dock.Right); foot.Children.Add(ok);
        DockPanel.SetDock(count, Dock.Right); foot.Children.Add(count);
        foot.Children.Add(legend);
        DockPanel.SetDock(foot, Dock.Bottom); dp.Children.Add(foot);
        dp.Children.Add(list);
        Content = dp;
    }
}

public sealed class QtcEditDialog : FormDialog
{
    readonly Qtc _t; readonly ContestSession _s;
    readonly TextBox _other, _group, _time, _call, _nr; readonly CheckBox _sent;
    public QtcEditDialog(Qtc t, ContestSession s) : base("Modifica QTC", 520, 380)
    {
        _t = System.Text.Json.JsonSerializer.Deserialize<Qtc>(System.Text.Json.JsonSerializer.Serialize(t))!; _s = s;
        _other = Row("Stazione", Tb(YaContest.Core.Contest.QtcRules.OtherOf(t), true));
        _sent = Row("Mandato da me", new CheckBox { IsChecked = t.Sent });
        _group = Row("Serie (es. 12/7)", Tb(t.Group));
        _time = Row("Ora del QSO (hhmm)", Tb(t.QsoTime));
        _call = Row("Nominativo del QSO", Tb(t.QsoCall, true));
        _nr = Row("Numero del QSO", Tb(t.QsoNr));
    }
    protected override void Apply()
    {
        var other = (_other.Text ?? "").Trim().ToUpperInvariant();
        _t.Sent = _sent.IsChecked == true;
        _t.ReceiverCall = _t.Sent ? other : _s.Me.Call; _t.SenderCall = _t.Sent ? _s.Me.Call : other;
        _t.Group = (_group.Text ?? "").Trim(); _t.QsoTime = (_time.Text ?? "").Trim();
        _t.QsoCall = (_call.Text ?? "").Trim().ToUpperInvariant(); _t.QsoNr = (_nr.Text ?? "").Trim();
        _s.UpdateQtc(_t);
    }
}

public sealed class QsoEditDialog : FormDialog
{
    readonly Qso _orig; readonly Qso _q; readonly ContestSession _s;
    readonly string? _time0, _freq0;
    readonly TextBox _call, _freq, _time, _sentExch, _sentNr, _sentRst;
    readonly List<(TextBox Box, string Kind)> _rcvd = new();
    readonly TextBox? _rcvdExtra, _myRefs;
    readonly ComboBox _mode;
    readonly ComboBox? _tx, _as;
    readonly CheckBox _xqso; readonly CheckBox? _noCat, _locUnc;
    public QsoEditDialog(Qso q, ContestSession s) : base("Modifica QSO", 600, 470)
    {
        // si modifica una copia: il QSO nel log resta intatto finché non si conferma, e l'annulla ritrova l'originale
        _orig = q; _q = System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(q))!; _s = s;
        _time = Row("Ora UTC (aaaa-mm-gg hh:mm:ss)", Tb(q.TimeUtc.ToString("yyyy-MM-dd HH:mm:ss")));
        _freq = Row("Frequenza (kHz)", Tb(q.FreqKHz.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)));
        _time0 = _time.Text; _freq0 = _freq.Text;
        _mode = Row("Modo", Combo(Enum.GetNames<Mode>(), q.Mode.ToString()));
        _call = Row("Nominativo", Tb(q.Call, true));
        _xqso = Row("Non contare (X-QSO)", new CheckBox { IsChecked = q.XQso }, "Il QSO resta nel log e nel Cabrillo come X-QSO: 0 punti, ma il corrispondente lo trova. Nel file EDI esce come riga ERROR.");
        if (s.TxRules is { LogsTransmitter: true } tr)
        {
            var names = tr.MultStationAllowed ? new[] { "TX1 (run)", "TX2 (mult)" } : new[] { "TX1", "TX2" };
            _tx = Row("Trasmettitore", Combo(names, names[q.Radio > 1 ? 1 : 0]), "Chi ha fatto il QSO: nel Cabrillo è l'ultima colonna (0 o 1).");
        }
        if (q.NoCat) _noCat = Row("Registrato col CAT perso", new CheckBox { IsChecked = true, Content = "Banda e frequenza da rivedere" }, "Togli il segno dopo averle controllate; cambiando la frequenza si toglie da solo.");
        // scambio ricevuto: un campo per voce del regolamento (RST, locatore, numero…), come i campi separati dell'ADIF
        var fields = s.Engine.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            var label = "Ricevuto: " + (f.Label.Length > 0 ? f.Label : f.Id);
            _rcvd.Add((Row(label, Tb(i < q.RcvdExch.Length ? q.RcvdExch[i] : "", true)), f.Kind));
        }
        if (q.RcvdExch.Length > fields.Count || fields.Count == 0)
            _rcvdExtra = Row("Ricevuto: altro (separato da spazi)", Tb(string.Join(" ", q.RcvdExch.Skip(fields.Count)), true));
        if (Activation.Is(s.Def)) _myRefs = Row("Le mie referenze", Tb(q.MyRefs ?? s.Header?.MyRefs, true), "Dove ero in questo QSO; più d'una separate da virgola.");
        if (s.Engine.QuestionFor(q) is { } ask)
        {
            var names = ask.Choices.Select(c => c.Name).Prepend("da decidere").ToArray();
            _as = Row($"{ask.Rule.Value} vale", Combo(names, names[1 + ask.Choices.ToList().FindIndex(c => c.Code == ask.Answer)]), "Quale moltiplicatore conta. Lo scambio ricevuto resta quello scritto sopra.");
        }
        if (q.LocUnconfirmed) _locUnc = Row("Locatore non confermato", new CheckBox { IsChecked = true, Content = "Viene da una banca dati, non sentito" }, "Togli il segno se l'hai sentito davvero; cambiando il locatore si toglie da solo.");
        _sentRst = Row("RST inviato", Tb(q.SentRst));
        _sentNr = Row("Progressivo inviato", Tb(q.SentNr.ToString()));
        _sentExch = Row("Scambio inviato", Tb(q.SentExch, true), "Come compare nel Cabrillo (es. 599 015); cambiando l'RST inviato si aggiorna anche qui.");
        var mode = q.Mode;
        _mode.SelectionChanged += (_, _) =>
        {
            if (!Enum.TryParse<Mode>(_mode.SelectedItem as string, out var now) || now == mode) return;
            // il rapporto di serie segue il modo (599 ↔ 59), anche dentro lo scambio inviato se il contest lo manda
            foreach (var (box, kind) in _rcvd) if (kind == "rst") box.Text = QsoEdit.RstForMode(box.Text, mode, now);
            if ((_sentRst.Text ?? "").Trim() is { Length: > 0 } r && (_sentExch.Text ?? "").Trim().Split(' ')[0] == r) _sentExch.Text = QsoEdit.SentForMode(_sentExch.Text, mode, now);
            _sentRst.Text = QsoEdit.RstForMode(_sentRst.Text, mode, now);
            mode = now;
        };
        foreach (var b in _rcvd.Select(x => x.Box).Append(_call).Append(_freq)) b.TextChanged += (_, _) => { if (_warned.Length > 0) { _warned = ""; OkButton.Content = "OK"; OkButton.Width = 100; } };
    }

    string _warned = "";   // dato impossibile già segnalato: con «Salva lo stesso» passa

    /// <summary>Il QSO è stato salvato con qualcosa di diverso da prima.</summary>
    public bool Changed { get; private set; }

    /// <summary>Ora e frequenza illeggibili non si ignorano: la finestra resta aperta e dice cosa non va. Un campo non toccato resta com'è.</summary>
    protected override string? Check()
    {
        if (QsoEdit.Conflict(_orig, _s.Log.FirstOrDefault(x => x.Id == _orig.Id)) is { } other) return other;
        if (_time.Text != _time0) { if (QsoEdit.Time(_time.Text, _orig.TimeUtc) is not DateTime t) return "Ora non valida: scrivila come 2026-10-24 18:05 (con la sola ora, 18:05, resta la data di prima)."; _q.TimeUtc = t; }
        else _q.TimeUtc = _orig.TimeUtc;
        if (_freq.Text != _freq0) { if (QsoEdit.Freq(_freq.Text, _orig.Band, _s.Def.Bands) is not { } f) return "Frequenza non valida: scrivila in kHz (14025.0) o in MHz (14.025), dentro una banda."; _q.FreqKHz = f.KHz; _q.Band = f.Band; }
        else { _q.FreqKHz = _orig.FreqKHz; _q.Band = _orig.Band; }
        if ((_call.Text ?? "").Trim().Length == 0) return "Scrivi il nominativo.";
        if (!int.TryParse((_sentNr.Text ?? "").Trim(), out var nr) || nr < 0) return "Progressivo inviato non valido: scrivi un numero, 0 se non c'è.";
        if (_warned.Length == 0 && ExchangeCheck.Invalid(_s.Engine, (_call.Text ?? "").Trim().ToUpperInvariant(), _rcvd.Select(r => r.Box.Text ?? "").ToArray(), _q.Band, false, (Owner as MainWindow ?? (Owner as Window)?.Owner as MainWindow)?.Lists) is { } bad)
        {
            _warned = bad.Message; OkButton.Content = "Salva lo stesso"; OkButton.Width = 140;
            _rcvd[bad.Index].Box.Focus();
            return bad.Message + " — correggi, o «Salva lo stesso».";
        }
        return null;
    }

    protected override void Apply()
    {
        _q.Mode = Enum.Parse<Mode>(_mode.SelectedItem as string ?? "CW");
        _q.Call = (_call.Text ?? "").Trim().ToUpperInvariant();
        _q.XQso = _xqso.IsChecked == true;
        if (_tx != null && _tx.SelectedIndex >= 0 && _tx.SelectedIndex != (_orig.Radio > 1 ? 1 : 0)) _q.Radio = _tx.SelectedIndex + 1;
        _q.NoCat = _noCat?.IsChecked == true && _freq.Text == _freq0;
        var rc = _rcvd.Select(r => (r.Box.Text ?? "").Trim().ToUpperInvariant()).ToList();
        if (_rcvdExtra != null) rc.AddRange((_rcvdExtra.Text ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(x => x.ToUpperInvariant()));
        while (rc.Count > 0 && rc[^1].Length == 0) rc.RemoveAt(rc.Count - 1);
        _q.RcvdExch = rc.ToArray();
        if (_myRefs != null && Activation.Clean(_myRefs.Text) is var mr && mr != (_orig.MyRefs ?? _s.Header?.MyRefs ?? "")) _q.MyRefs = mr;
        if (_as != null) _q.RcvdAs = _s.Engine.QuestionFor(_q)?.Choices.ElementAtOrDefault(_as.SelectedIndex - 1)?.Code;   // nominativo o sigla corretti: non serve più
        int li = _rcvd.FindIndex(r => r.Kind is "locator" or "locator4");
        _q.LocUnconfirmed = _locUnc?.IsChecked == true && li >= 0 && _q.Exch(li) == _orig.Exch(li).ToUpperInvariant();
        int ri = _rcvd.FindIndex(r => r.Kind == "rst");
        if (ri >= 0) _q.RcvdRst = ri < _q.RcvdExch.Length ? _q.RcvdExch[ri] : "";
        var newRst = (_sentRst.Text ?? "").Trim();
        if (newRst != _orig.SentRst)
        {
            // lo scambio inviato contiene il vecchio RST: si aggiorna insieme (se non l'hai già cambiato a mano)
            var se0 = (_sentExch.Text ?? "").Trim().ToUpperInvariant();
            if (se0 == _orig.SentExch && _orig.SentRst.Length > 0)
                _sentExch.Text = string.Join(" ", se0.Split(' ').Select((t, k) => k == 0 && t == _orig.SentRst ? newRst : t));
            _q.SentRst = newRst;
        }
        if (int.TryParse((_sentNr.Text ?? "").Trim(), out var nr) && nr >= 0)
        {
            // se lo scambio inviato contiene il vecchio progressivo e non è stato toccato, si aggiorna insieme
            var oldNr = _orig.SentNr.ToString("000"); var se = (_sentExch.Text ?? "").Trim().ToUpperInvariant();
            if (nr != _orig.SentNr && se == _orig.SentExch && oldNr.Length > 0)
                se = string.Join(" ", se.Split(' ').Select(t => t == oldNr ? nr.ToString("000") : t));
            _q.SentNr = nr; _q.SentExch = se;
        }
        static string Json(Qso x) => System.Text.Json.JsonSerializer.Serialize(x);
        Changed = Json(_q) != Json(_orig);
        if (Changed) _s.Update(_q);
    }
}

public sealed class HelpDialog : Window
{
    // una riga per comando: tasto a sinistra, cosa fa a destra ("" = titolo di sezione)
    static readonly (string Key, string What)[] Rows =
    {
        ("", "INSERIMENTO"),
        ("Invio (ESM, come N1MM)", "Run: campo vuoto = CQ (F1); nominativo = suo call + scambio; scambio completo = TU (F3) e registra; doppio = come gli altri (F7, QSO B4, a mano)"),
        ("", "S&P: cursore sul nominativo = mio call (F4); nello scambio completo = scambio (F2) e registra"),
        ("Invio (stile CT/QARTest)", "registra il QSO"),
        ("Ins", "suo call + scambio (stile CT)"),
        ("tasto destro su F1–F12", "modifica il messaggio; in S&P quello di S&P, facoltativo: vuoto = come in RUN"),
        ("F2 o Ins a campo vuoto", "ripete lo scambio dell'ultimo QSO, a chi chiede «NR?»"),
        ("+", "TU e registra (stile CT)"),
        ("Ctrl+Invio", "registra anche se un campo dello scambio non passa il controllo (locatore, numero, zona, elenco) o se il messaggio non parte; con lo scambio incompleto avvisa o salva (Impostazioni › Radio › Tasto Invio)"),
        ("Spazio / Tab", "campo successivo, rapporti compresi: nel rapporto è scelta la seconda cifra (2 → 52)"),
        ("Maiusc+Tab", "campo precedente"),
        ("Alt+W", "cancella la riga"),
        ("Alt+U", "Run / S&P"),
        ("Ctrl+Q", "torna alla frequenza di CQ, in Run"),
        ("Alt+N", "nota del QSO in corso"),
        ("Alt+J o Alt+I", "multi-operatore: postazioni in rete e messaggi, apre e chiude"),
        ("Alt+G", "multi-operatore: scrive un messaggio a tutte le postazioni o a una sola"),
        ("Alt+A", "in RUN mette in attesa il nominativo scritto e libera il campo; registrato il QSO, il primo in attesa va nel campo"),
        ("", "da 50 MHz in su, se gli hai già risposto: fra i QSO «Da finire», col numero di nuovo libero; un clic rimette tutto"),
        ("Alt+D", "in gruppo (IAC), con «Copia dal log precedente» aperto: la prima stazione da rifare va nei campi"),
        ("Alt+V / Alt+Maiusc+V", "rapporto ricevuto / inviato: scrivi la seconda cifra (2 → 52); Invio o Spazio torna dov'eri"),
        ("Alt+1 / Alt+2", "con la domanda «NL da VO2…» sotto i campi: Labrador / Terranova"),
        ("Ctrl+Maiusc+Z", "annulla l'ultima modifica al log"),
        ("", "TRASMISSIONE"),
        ("F1–F12", "macro (CW, RTTY) o messaggi vocali (SSB)"),
        ("Esc", "ferma la trasmissione (anche TUNE e CQ automatico)"),
        ("Alt+Y / Alt+Maiusc+Y", "riascolta gli ultimi 30 secondi ricevuti (ripremuto, smette) / li salva in un file; si accende in Impostazioni › Radio, keyer e audio"),
        ("Ctrl+T", "tune (solo CW)"),
        ("PagSu / PagGiù", "velocità CW +2 / −2 WPM (col mouse: − e + accanto a TUNE, o la rotella)"),
        ("Alt+F9 / Alt+F10", "velocità CW −2 / +2 WPM"),
        ("Ctrl+K o Alt+K", "in CW tastiera CW (Invio chiude, Esc ferma); in RTTY il riquadro del testo libero"),
        ("Ctrl+Z", "QTC (WAE): apre la ricezione, poi passa alla trasmissione, poi chiude; la stazione è quella nel campo del nominativo"),
        ("Invio sul numero di un QTC", "ricezione: riga a posto, in CW e SSB parte il roger; trasmissione: manda quella riga"),
        ("Alt+Q", "finestra QTC (WAE) per il nominativo nel campo o l'ultimo QSO: ricezione, o invio da fuori Europa"),
        ("Maiusc+Alt+Q", "chiede «QTC?» in CW o RTTY (WAE)"),
        ("", "RADIO, BANDA E MODO"),
        ("Ctrl+F1 / Ctrl+F2", "modo avanti / indietro"),
        ("Alt+F1 / Alt+F2", "banda avanti / indietro"),
        ("Ctrl+PagSu / Ctrl+PagGiù", "RIT"),
        ("Ctrl+Maiusc+F", "filtro della radio stretto / largo in CW, RTTY e SSB"),
        ("Ctrl+Maiusc+N", "riduzione del rumore in SSB (RNNoise): accende / spegne — si sente solo dalle cuffie collegate al PC"),
        ("Ctrl+B", "gira il rotore verso la stazione"),
        ("Ctrl+Maiusc+B", "ferma tutti i rotori"),
        ("Alt+L / Alt+Maiusc+L", "rotori della banda verso la stazione / percorso lungo"),
        ("", "CLUSTER E BAND MAP"),
        ("Ctrl+A", "band map: appare / scompare"),
        ("Ctrl+Su / Ctrl+Giù", "spot precedente / successivo non doppio (passa in S&P)"),
        ("Alt+F3", "spot al cluster"),
        ("Ctrl+Alt+F3", "self-spot (controlla che il regolamento lo ammetta)"),
        ("Alt+T", "comando al cluster"),
        ("", "AVVISI DEL MODULO VHF (con la striscia gialla aperta, sulla prima riga)"),
        ("Alt+O", "sked: Vai (QSY, modo, nominativo, rotore); messaggio della chat: prepara la risposta"),
        ("Alt+P", "sked: aspetta 5 minuti, poi riavvisa"),
        ("Alt+X", "chiude l'avviso"),
        ("", "LOG E RIQUADRI"),
        ("Ctrl+Home / Ctrl+Fine", "primo / ultimo QSO"),
        ("Clic destro su una riga", "modifica del QSO (OK / Annulla), il punteggio si ricalcola"),
        ("Clic destro sul log vuoto", "quante righe del log vedere"),
        ("Doppio clic", "modifica il QSO"),
        ("Canc", "cancella il QSO selezionato"),
        ("Ctrl+Maiusc+S", "modifica il QSO selezionato o l'ultimo (progressivo)"),
        ("Alt+R / S / Z / M", "riquadro Punti (rate, sommario, zone, moltiplicatori)"),
        ("Ctrl+O", "ore di attività e pause: ore usate e che restano, pause valide, inizio/fine pausa"),
        ("Ctrl+R", "finestra «Andamento del rate» (grafico per ora, migliori 60/10 minuti, proiezione, obiettivo)"),
        ("Ctrl+M", "moltiplicatori per banda e per modo"),
        ("Alt+H", "questa finestra"),
        ("Alt+E", "esce dal programma"),
        ("", "COMANDI NEL CAMPO NOMINATIVO (+ Invio)"),
        ("14025.3 / 025.3", "QSY alla frequenza"),
        ("CW SSB RTTY FT8 FT4 PSK", "cambio modo"),
        ("BM", "band map: appare / scompare"),
        ("RPT / RPTn / NORPT", "CQ automatico acceso (n = pausa in secondi) / spento"),
        ("CWA / NOCWA", "numeri abbreviati nel progressivo CW / cifre"),
        ("LZ / NOLZ", "progressivo CW con / senza zeri iniziali"),
        ("RUN / MULT", "multi-operatore: questo PC è RUN / MULT"),
        ("OPON", "cambia l'operatore"),
        ("IMPORTCAB", "importa un log Cabrillo, ADIF o EDI"),
        ("SAVELOGX", "copia del log nell'unità X (Windows)"),
        ("CLEARLOG", "cancella tutto il log (conferma con CANCELLA)"),
        ("", "TESTO RICEVUTO (RTTY, CW, PSK)"),
        ("Clic su una parola", "nominativo"),
        ("Maiusc+clic o un numero", "campo dello scambio"),
        ("Ctrl+clic su un nominativo", "in attesa: si lavora dopo il QSO in corso (RTTY)"),
        ("Trascina", "seleziona"),
        ("", "ALTRO"),
        ("Lettere, cifre, Invio", "dopo un clic su log, schede o mappa tornano nel campo nominativo"),
    };

    public HelpDialog()
    {
        Title = "Tasti rapidi"; Width = 760; Height = 680; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("230,*"), Margin = new Thickness(16, 10) };
        int r = 0;
        foreach (var (key, what) in Rows)
        {
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            if (key.Length == 0 && what.ToUpperInvariant() == what)
            {
                // titolo di sezione su tutta la riga
                var h = new TextBlock { Text = what, FontWeight = FontWeight.Bold, FontSize = 13, Margin = new Thickness(0, r == 0 ? 0 : 12, 0, 4) };
                h.Res(TextBlock.ForegroundProperty, "YaMult");
                Grid.SetRow(h, r); Grid.SetColumnSpan(h, 2); g.Children.Add(h);
            }
            else
            {
                var k = new SelectableTextBlock { Text = key, FontFamily = Ui.Mono, FontWeight = FontWeight.Bold, FontSize = 13, Margin = new Thickness(0, 2, 12, 2), TextWrapping = TextWrapping.Wrap };
                var w = new SelectableTextBlock { Text = what, FontSize = 13, Margin = new Thickness(0, 2), TextWrapping = TextWrapping.Wrap };
                k.Res(TextBlock.ForegroundProperty, "YaText"); w.Res(TextBlock.ForegroundProperty, "YaText");
                Grid.SetRow(k, r); Grid.SetRow(w, r); Grid.SetColumn(w, 1);
                g.Children.Add(k); g.Children.Add(w);
            }
            r++;
        }
        Content = new ScrollViewer { Content = g };
    }
}

public sealed class AboutDialog : Window
{
    public AboutDialog()
    {
        Title = "Informazioni e crediti"; Width = 680; Height = 620; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var v = typeof(AboutDialog).Assembly.GetName().Version;
        Content = new ScrollViewer { Content = new SelectableTextBlock { Margin = new Thickness(16), FontSize = 13, TextWrapping = TextWrapping.Wrap, Text =
$@"YA-CONTEST {v} — logger per contest HF e VHF.
Software libero: GNU General Public License v3.0 o successiva. Nessuna garanzia.

CREDITI
• Motore RTTY: IonoTTY di OK2ZAW (GPL-3). Decoder C: DeepRTTY di e04, eseguito come in IonoSpotter (GPL-3).
• Decoder CW: CWKey di IZ0JNY (GPL-3), co-sviluppo IC8TEM; rete DeepCW di e04 (MIT).
• Rotori e CALL3: idee e driver da YA-ROT di IC8TEM (GPL-3).
• CAT e rotori: Hamlib (LGPL-2.1).
• Audio: miniaudio (pubblico dominio / MIT-0).
• Riduzione del rumore in SSB: RNNoise 0.1.1 di Jean-Marc Valin, Xiph.Org e Mozilla (BSD-3-Clause, file RNNOISE-BSD.txt).
• cty.dat: AD1C, www.country-files.com.
• Mappe: Natural Earth (pubblico dominio). Call area: YA-PROP di IC8TEM (GPL-3) e sito di Tim Makins EI8IC.
• Interfaccia: Avalonia (MIT). Caratteri: Inter e Roboto Mono (SIL Open Font License).
• Regole dei contest: dai regolamenti ufficiali degli organizzatori (vedi docs/CONTEST.md).
• Ispirazione: QARTest (IK3QAR), N1MM Logger+, CT (K1EA).
• Grazie per prove e segnalazioni: IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran.
• Grazie a IU1DOF Mario per l'idea.

Le definizioni contrassegnate 'da verificare' vanno confrontate con il regolamento ufficiale prima dell'uso in gara." } };
    }
}

/// <summary>Elenco delle radio: dalla libreria Hamlib caricata, altrimenti da data/hamlib_rigs.csv.</summary>
public static class RigCatalog
{
    public sealed record Entry(int Model, string Manufacturer, string Name)
    {
        public string Label => $"{Manufacturer} {Name}  ({Model})";
    }

    static List<Entry>? _cache;

    public static List<Entry> Load(string hamlibPath)
    {
        if (_cache != null) return _cache;
        var list = new List<Entry>();
        try
        {
            if (YaContest.Radio.Hamlib.HamlibNative.Load(string.IsNullOrWhiteSpace(hamlibPath) ? null : hamlibPath))
                list = YaContest.Radio.Hamlib.HamlibNative.RigModels().Select(m => new Entry(m.Model, m.Manufacturer, m.Name)).ToList();
        }
        catch { }
        if (list.Count == 0)
        {
            try
            {
                var f = Path.Combine(AppContext.BaseDirectory, "data", "hamlib_rigs.csv");
                foreach (var line in File.ReadLines(f))
                {
                    if (line.StartsWith("#") || line.StartsWith("model;")) continue;
                    var p = line.Split(';');
                    if (p.Length >= 3 && int.TryParse(p[0], out var n)) list.Add(new Entry(n, p[1].Trim(), p[2].Trim()));
                }
            }
            catch { }
        }
        if (list.Count == 0) list.Add(new Entry(1, "Hamlib", "Dummy"));
        // le marche più usate nei contest in cima, poi le altre in ordine alfabetico
        string[] top = { "Icom", "Kenwood", "Yaesu", "Elecraft", "FlexRadio", "Apache", "Hamlib" };
        _cache = list.GroupBy(e => e.Model).Select(g => g.First())
            .OrderBy(e => Array.IndexOf(top, e.Manufacturer) is var i && i >= 0 ? i : top.Length)
            .ThenBy(e => e.Manufacturer, StringComparer.OrdinalIgnoreCase).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();
        return _cache;
    }
}

/// <summary>Cluster pubblici (data/clusters.csv: nome;indirizzo;software;skimmer;zona;note).</summary>
public static class ClusterCatalog
{
    public sealed record Entry(string Name, string Address, string Software, string Skimmer, string Zone, string Note)
    {
        public string Label => $"{Name} — {Address}" + (Skimmer is "" or "no" ? "" : $"  [skimmer {Skimmer}]");
    }

    public static List<Entry> Load()
    {
        var list = new List<Entry>();
        try
        {
            var f = Path.Combine(AppContext.BaseDirectory, "data", "clusters.csv");
            foreach (var line in File.ReadLines(f))
            {
                if (line.StartsWith("#") || line.StartsWith("nome;") || line.Trim().Length == 0) continue;
                var p = line.Split(';');
                if (p.Length >= 2 && p[1].Contains(':')) list.Add(new Entry(p[0].Trim(), p[1].Trim(), p.ElementAtOrDefault(2)?.Trim() ?? "", p.ElementAtOrDefault(3)?.Trim() ?? "", p.ElementAtOrDefault(4)?.Trim() ?? "", p.ElementAtOrDefault(5)?.Trim() ?? ""));
            }
        }
        catch { }
        if (list.Count == 0)
        {
            list.Add(new Entry("RBN CW/RTTY", "telnet.reversebeacon.net:7000", "RBN", "cw+rtty", "", ""));
            list.Add(new Entry("RBN digitali", "telnet.reversebeacon.net:7001", "RBN", "ft8", "", ""));
            list.Add(new Entry("VE7CC", "dxc.ve7cc.net:23", "CC Cluster", "cw+rtty", "NA", ""));
        }
        return list;
    }
}

/// <summary>
/// Impostazioni › Caratteri e dimensione: carattere dell'interfaccia, carattere a spaziatura fissa, dimensione di tutta la
/// finestra e, per ogni sezione della finestra (log, bandmap, check partial…), famiglia e dimensione proprie.
/// </summary>
public sealed class FontDialog : FormDialog
{
    readonly Settings _s;
    readonly ComboBox _ui, _mono, _scale;
    readonly Dictionary<string, (ComboBox Family, NumericUpDown Size)> _sec = new();
    static readonly string[] Scales = { "80 %", "90 %", "100 %", "110 %", "125 %", "140 %", "160 %" };
    const string AsRest = "come il resto";
    static readonly string IncSans = Ui.BundledSans + " (incluso, zero barrato)", IncMono = Ui.BundledMono + " (incluso, zero barrato)";

    public FontDialog(Settings s) : base("Caratteri e dimensione", 920, 660)
    {
        _s = s;
        var sys = new List<string>();
        try { sys = Avalonia.Media.FontManager.Current.SystemFonts.Select(f => f.Name).Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase).ToList(); } catch { }
        var uiList = new List<string> { IncSans }; uiList.AddRange(sys);
        var monoList = new List<string> { IncMono }; monoList.AddRange(sys);
        string Pick(List<string> l, string v) => l.FirstOrDefault(x => x == v) ?? l[0];
        _ui = Row("Interfaccia", Combo(uiList, s.FontUi == Ui.BundledSans ? uiList[0] : Pick(uiList, s.FontUi)), "Menu, pannelli, pulsanti, finestre.");
        _mono = Row("Spaziatura fissa", Combo(monoList, s.FontMono == Ui.BundledMono ? monoList[0] : Pick(monoList, s.FontMono)), "Nominativi, campi dello scambio, log, testo ricevuto RTTY/CW. Per lo zero barrato serve un carattere che lo abbia (quello incluso sì).");
        _scale = Row("Dimensione", Combo(Scales, Scales.FirstOrDefault(x => x.StartsWith(s.FontScale + " ")) ?? "100 %"), "Ingrandisce o rimpicciolisce tutta la finestra, testo compreso.");
        var preview = Ui.Text("IC8TEM 599 0015 DL1ABC — 0123456789", 16);
        _mono.SelectionChanged += (_, _) => { try { preview.FontFamily = Ui.Family(Name(_mono, Ui.BundledMono)); } catch { } };
        preview.FontFamily = Ui.Family(Name(_mono, Ui.BundledMono));
        Row("Anteprima", preview);
        var note = Ui.Text("Il carattere dell'interfaccia vale del tutto dal prossimo avvio; dimensione e spaziatura fissa subito (alcuni campi dal prossimo avvio).", 11, false, "YaMuted");
        note.TextWrapping = TextWrapping.Wrap; note.MaxWidth = 360;
        Row("", note);

        // ---- per sezione della finestra
        Section("Per sezione della finestra");
        var hint = Ui.Text("Ogni parte della finestra può avere un suo carattere e una sua dimensione (in punti, riferita al testo principale della sezione; "
            + "il resto della sezione cresce in proporzione). «come il resto» e «auto» = come sopra. Vale subito, dopo OK.", 11, false, "YaMuted");
        hint.TextWrapping = TextWrapping.Wrap;
        Wide(hint);
        var famList = new List<string> { AsRest, IncSans, IncMono }; famList.AddRange(sys);
        var t = new Grid { ColumnDefinitions = new ColumnDefinitions("190,220,150,*,Auto"), Margin = new Thickness(0, 6, 0, 0) };
        int r = 0;
        void Cell(Control c, int col) { Grid.SetRow(c, r); Grid.SetColumn(c, col); c.Margin = new Thickness(0, 3, 8, 3); c.VerticalAlignment = VerticalAlignment.Center; t.Children.Add(c); }
        t.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Cell(Ui.Text("Sezione", 11, true, "YaMuted"), 0); Cell(Ui.Text("Carattere", 11, true, "YaMuted"), 1);
        Cell(Ui.Text("Dimensione", 11, true, "YaMuted"), 2); Cell(Ui.Text("Anteprima", 11, true, "YaMuted"), 3);
        foreach (var (key, name, refSize) in PanelFontScope.Sections)
        {
            r++; t.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            s.PanelFonts.TryGetValue(key, out var pf);
            var famName = pf?.Family ?? "";
            var fam = Combo(famList, famName == "" ? AsRest : famName == Ui.BundledSans ? IncSans : famName == Ui.BundledMono ? IncMono : famName);
            fam.MinWidth = 0; fam.HorizontalAlignment = HorizontalAlignment.Stretch;
            var size = new NumericUpDown { Minimum = 6, Maximum = 48, Increment = 1, FormatString = "0", Watermark = $"auto ({refSize:0})",
                Value = pf is { Size: > 0 } ? (decimal)pf.Size : null, HorizontalAlignment = HorizontalAlignment.Stretch };
            var pv = new TextBlock { Text = key == "spots" || key == "log" || key == "entry" || key == "check" ? "IC8TEM 599 0015" : "Aa 0123456789", VerticalAlignment = VerticalAlignment.Center };
            pv.Res(TextBlock.ForegroundProperty, "YaText");
            void Upd()
            {
                var f = FamName(fam.SelectedItem as string);
                pv.FontFamily = f == "" ? (key is "log" or "spots" or "check" or "digital" or "entry" ? Ui.Mono : Ui.Sans) : SafeFamily(f);
                pv.FontSize = (double)(size.Value ?? (decimal)refSize);
            }
            fam.SelectionChanged += (_, _) => Upd();
            size.ValueChanged += (_, _) => Upd();
            Upd();
            var reset = new Button { Content = "Ripristina", FontSize = 11, Padding = new Thickness(8, 2) };
            reset.Click += (_, _) => { fam.SelectedIndex = 0; size.Value = null; };
            var lbl = Ui.Text(name, 12); lbl.TextWrapping = TextWrapping.Wrap;
            // anteprima tagliata al suo spazio anche con caratteri grandi
            var pvBox = new Border { Child = pv, ClipToBounds = true, MaxHeight = 60 };
            Cell(lbl, 0); Cell(fam, 1); Cell(size, 2); Cell(pvBox, 3); Cell(reset, 4);
            _sec[key] = (fam, size);
        }
        Wide(t);
        var all = new Button { Content = "Ripristina tutte le sezioni", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 6, 0, 0) };
        all.Click += (_, _) => { foreach (var (f, z) in _sec.Values) { f.SelectedIndex = 0; z.Value = null; } };
        Wide(all);
    }

    static Avalonia.Media.FontFamily SafeFamily(string n) { try { return Ui.Family(n); } catch { return Ui.Sans; } }

    static string FamName(string? v) => v == null || v == AsRest ? "" : v == IncSans ? Ui.BundledSans : v == IncMono ? Ui.BundledMono : v;

    static string Name(ComboBox c, string bundled) { var v = c.SelectedItem as string ?? ""; return v.Contains("(incluso") ? bundled : v; }

    protected override void Apply()
    {
        _s.FontUi = Name(_ui, Ui.BundledSans);
        _s.FontMono = Name(_mono, Ui.BundledMono);
        if (_scale.SelectedItem is string t && int.TryParse(t.Split(' ')[0], out var p)) _s.FontScale = p;
        foreach (var (key, (fam, size)) in _sec)
        {
            var f = FamName(fam.SelectedItem as string);
            double z = size.Value is decimal d ? (double)d : 0;
            if (f == "" && z <= 0) _s.PanelFonts.Remove(key);
            else _s.PanelFonts[key] = new PanelFont { Family = f, Size = z };
        }
        _s.Save();
    }
}


/// <summary>Impostazioni › Disposizione pannelli: automatica secondo lo schermo, oppure ogni pannello nella zona scelta.</summary>
public sealed class LayoutDialog : FormDialog
{
    readonly Settings _s;
    readonly CheckBox _custom;
    readonly Dictionary<string, ComboBox> _zone = new();

    public LayoutDialog(Settings s) : base("Disposizione pannelli", 620, 560)
    {
        _s = s;
        _custom = Row("Disposizione", new CheckBox { IsChecked = s.CustomLayout, Content = "Personalizzata (altrimenti automatica secondo lo schermo)" },
            "Personalizzata: ogni pannello nella zona scelta; più pannelli nella stessa zona diventano schede. I divisori tra le zone si trascinano col mouse e le misure restano.");
        var names = MainWindow.Zones.Select(z => z.Name).ToArray();
        foreach (var p in MainWindow.Panels)
        {
            var cur = s.PanelZones.TryGetValue(p.Key, out var z) ? z : p.Zone;
            _zone[p.Key] = Row(p.Name, Combo(names, MainWindow.Zones.FirstOrDefault(x => x.Key == cur).Name ?? names[1]));
        }
        var note = Ui.Text("Il testo RTTY/CW compare solo nei modi digitali e in CW col decoder; il QTC solo nei contest che li prevedono.", 11, false, "YaMuted");
        note.TextWrapping = TextWrapping.Wrap; note.MaxWidth = 360;
        Row("", note);
        var reset = new Button { Content = "Ripristina le zone di serie" };
        reset.Click += (_, _) => { foreach (var p in MainWindow.Panels) _zone[p.Key].SelectedItem = MainWindow.Zones.First(x => x.Key == p.Zone).Name; };
        Row("", reset);
    }

    protected override void Apply()
    {
        _s.CustomLayout = _custom.IsChecked == true;
        foreach (var (k, cb) in _zone)
            _s.PanelZones[k] = MainWindow.Zones.FirstOrDefault(z => z.Name == cb.SelectedItem as string).Key ?? "C";
        _s.Save();
    }
}


/// <summary>
/// Tastiera CW (Ctrl+K o Alt+K): il PTT si chiude all'apertura, ogni carattere scritto parte subito.
/// Invio, Ctrl+K o Alt+K chiudono dopo l'ultimo carattere; Esc ferma tutto all'istante.
/// </summary>
public sealed class CwKeyboardWindow : Window
{
    readonly AppServices _svc;
    readonly TextBox _box = new() { FontSize = 18, AcceptsReturn = false, MinWidth = 520, Watermark = "Scrivi: il testo parte subito" };
    readonly System.Text.StringBuilder _sent = new();
    bool _open, _closing;

    public CwKeyboardWindow(AppServices svc)
    {
        _svc = svc;
        Title = "Tastiera CW"; SizeToContent = SizeToContent.WidthAndHeight; CanResize = false; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        _box.FontFamily = Ui.Mono;
        Ui.Upper(_box);
        var hint = Ui.Text("PTT chiuso · Invio o Ctrl+K: chiudi dopo l'ultimo carattere · Esc: ferma subito", 11, false, "YaMuted");
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 8 };
        sp.Children.Add(_box); sp.Children.Add(hint);
        Content = sp;
        // ogni carattere aggiunto parte subito; la cancellazione non richiama quello già trasmesso
        string prev = "";
        _box.TextChanged += (_, _) =>
        {
            var t = _box.Text ?? "";
            if (_open && t.Length > prev.Length && t.StartsWith(prev, StringComparison.Ordinal))
            {
                var add = t[prev.Length..];
                _svc.CwKeyboardSend(add);
                _sent.Append(add);
            }
            prev = t;
        };
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape) { e.Handled = true; if (_closing) _svc.AbortTx(); else Finish(true); }   // anche durante l'attesa dell'ultima parola
            else if (e.Key == Key.Enter || e.Key == Key.K && e.KeyModifiers is KeyModifiers.Control or KeyModifiers.Alt) { e.Handled = true; Finish(false); }
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        Opened += async (_, _) =>
        {
            _box.IsEnabled = false;
            _open = await _svc.CwKeyboardStartAsync();
            if (_closing) return;   // chiusa mentre si apriva
            if (!_open) { Close(); return; }
            _box.IsEnabled = true; _box.Focus();
        };
        Closing += (_, e) =>
        {
            if (_closing) return;
            if (_open) { e.Cancel = true; Finish(false); return; }
            _closing = true; _ = _svc.CwKeyboardStopAsync(true, "");   // il PTT non deve restare chiuso
        };
        void TimeUp() => Finish(true);   // tempo massimo di trasmissione
        svc.TxTimeUp += TimeUp; Closed += (_, _) => svc.TxTimeUp -= TimeUp;
    }

    async void Finish(bool abort)
    {
        if (_closing) return;
        _closing = true;
        _box.IsReadOnly = true;   // non spento: Esc deve poter fermare anche adesso
        await _svc.CwKeyboardStopAsync(abort, _sent.ToString());   // anche se si sta ancora aprendo
        Close();
    }
}


/// <summary>
/// Tasto destro su un pulsante F1–F12: popup della sola macro di quel tasto, nel modo corrente.
/// CW e RTTY: il testo; SSB: etichetta e file WAV (con ascolto di prova). «Tutte le macro…» apre la finestra completa.
/// </summary>
public sealed class MacroPopup : Window
{
    /// <summary>True se si è chiesta la finestra completa.</summary>
    public bool WantAll { get; private set; }
    /// <summary>Dalla versione S&amp;P si è chiesta quella di RUN.</summary>
    public bool WantRun { get; private set; }

    /// <summary>Si è chiesta la stessa macro in un'altra serie.</summary>
    public MessageSource? WantFrom { get; private set; }

    /// <param name="run">Falso: la versione S&amp;P del tasto (vuota = come in RUN).</param>
    /// <param name="from">Serie da cambiare: generale, del contest aperto o di chi opera.</param>
    public MacroPopup(Settings s, string group, int key, bool run = true, MessageSource from = MessageSource.General)
    {
        var series = new List<(MessageSource From, string Name)> { (MessageSource.General, "Messaggi generali") };
        if (s.Messages.ContestsOn && s.InUse.Contest.Length > 0) series.Add((MessageSource.Contest, "Solo in " + s.InUse.ContestName));
        if (s.Messages.OperatorsOn && s.InUse.Operator.Length > 0 && group != "SSB") series.Add((MessageSource.Operator, "Solo di " + s.InUse.Operator));
        if (series.All(x => x.From != from)) from = MessageSource.General;
        bool own = from != MessageSource.General;
        var pre = run ? "" : MacroSeries.Sp;
        var id = group == "SSB" ? $"F{key}" : $"{group}.F{key}";
        var name = QtcMsg.Name(key);
        Title = $"Macro {group} {name}" + (run ? "" : " — S&P"); SizeToContent = SizeToContent.WidthAndHeight; CanResize = false; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 8, MinWidth = 520 };
        sp.Children.Add(Ui.Text($"{name} · {group}" + (run ? key <= 12 ? " · RUN" : "" : " · S&P"), 14, true));
        if (!run) sp.Children.Add(Ui.Text(own ? "Messaggio solo per S&P. Vuoto = quello di RUN di questa serie; se manca anche quello, il generale." : "Messaggio solo per S&P. Vuoto = lo stesso di RUN.", 11, false, "YaMuted"));
        Action save = () => { };
        if (series.Count > 1)
        {
            var pick = new ComboBox { ItemsSource = series.Select(x => x.Name).ToList(), SelectedIndex = series.FindIndex(x => x.From == from), MinWidth = 300 };
            pick.SelectionChanged += (_, _) => { if (pick.SelectedIndex < 0 || series[pick.SelectedIndex].From == from) return; save(); s.Save(); WantFrom = series[pick.SelectedIndex].From; Close(); };
            var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            line.Children.Add(Ui.Text("Stai cambiando:", 12, true)); line.Children.Add(pick); sp.Children.Add(line);
            var now = group == "SSB" ? s.VoicePick(s.VoiceKey(key, run)).From : s.Pick(group, key, run).From;
            if (now != MessageSource.General && now != from && from != MessageSource.Contest) sp.Children.Add(Ui.Text($"Adesso su questo tasto parte il messaggio {s.SourceName(now)}.", 11, false, "YaMult1"));
            else if (own && run) sp.Children.Add(Ui.Text("Vuoto = il messaggio generale.", 11, false, "YaMuted"));
        }
        if (group == "SSB")
        {
            // che cosa parte se qui non c'è niente: in S&P il messaggio di RUN della stessa serie, poi il generale
            var under = own && (run || s.OwnVoice(from, id) is not { IsEmpty: false }) ? s.OwnVoice(MessageSource.General, pre + id) : null;
            bool fromGen = under != null;
            if (under == null && !run) under = s.VoiceFor(key);
            // la serie non ha ancora questo tasto: {LOG} e voce composta sono quelli di adesso, o col solo file nuovo il QSO non si registrerebbe più
            bool fresh = own && s.OwnVoice(from, pre + id) == null;
            var v = s.OwnVoice(from, pre + id) ?? (fresh && under != null ? new VoiceMessage { Text = under.Text, Composed = under.Composed } : new VoiceMessage());
            var say = fromGen ? "Generale: " : "In RUN: ";
            var lab = new TextBox { Text = v.Label, Watermark = under?.Label is { Length: > 0 } rl ? say + rl : "Etichetta del pulsante" };
            var wav = new TextBox { Text = v.WavPath, Watermark = under?.WavPath is { Length: > 0 } rw ? say + rw : "File WAV (copiato nella cartella WAV)" };
            var browse = new Button { Content = "…" };
            browse.Click += async (_, _) =>
            {
                var f = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "File WAV", FileTypeFilter = new[] { new FilePickerFileType("WAV") { Patterns = new[] { "*.wav" } } } });
                var path = f.FirstOrDefault()?.TryGetLocalPath(); if (path == null) return;
                try
                {
                    if (s.TakeWav(path, from == MessageSource.Contest ? s.InUse.Contest : "", pre + id) is { } file) wav.Text = file;
                    else _ = new NoticeDialog("File WAV", MacroDialog.StationVoiceNote(s)).ShowDialog(this);
                }
                catch (Exception ex) when (s.StationVoiceNow is { Own: true }) { _ = new NoticeDialog("File WAV", "File non copiato: " + ErrorText.Of(ex)).ShowDialog(this); }
                catch { wav.Text = path; }
            };
            var play = new Button { Content = "▶" };
            ToolTip.SetTip(play, "Ascolto di prova sulla scheda audio predefinita, senza PTT");
            play.Click += (_, _) => { try { AppServices.PreviewVoice(s.StationWav(from == MessageSource.Contest ? s.InUse.Contest : "", pre + id) is { Length: > 0 } mine ? mine : wav.Text ?? "", s.VoiceVolume, s.VoiceFilter, s.VoiceCompDb); } catch { } };
            var stop = new Button { Content = "■" };
            stop.Click += (_, _) => AppServices.StopPreview();
            var row = new DockPanel();
            var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Margin = new Thickness(6, 0, 0, 0) };
            btns.Children.Add(browse); btns.Children.Add(play); btns.Children.Add(stop);
            DockPanel.SetDock(btns, Dock.Right); row.Children.Add(btns); row.Children.Add(wav);
            var log = new CheckBox { IsChecked = MacroActions.HasLog(v.Text), Content = "Registra anche il QSO ({LOG})" };
            ToolTip.SetTip(log, "{LOG}: il tasto manda il messaggio e registra il QSO (anche senza file WAV, se il saluto lo dici a voce)");
            var num = new CheckBox { IsChecked = YaContest.Core.Audio.SpokenNumber.Has(v.Text), Content = "Dopo il file dice il progressivo ({NR})", IsVisible = s.VoiceNumber };
            ToolTip.SetTip(num, MacroDialog.NumberTip);
            sp.Children.Add(lab); sp.Children.Add(row); sp.Children.Add(num); sp.Children.Add(log);
            Closed += (_, _) => AppServices.StopPreview();
            save = () =>
            {
                var text = s.VoiceNumber ? YaContest.Core.Audio.SpokenNumber.Set(v.Text, num.IsChecked == true) : v.Text;
                bool sameNumber = YaContest.Core.Audio.SpokenNumber.Has(text) == YaContest.Core.Audio.SpokenNumber.Has(v.Text);
                var m = new VoiceMessage { Label = lab.Text ?? "", Text = MacroActions.SetLog(text, log.IsChecked == true), WavPath = wav.Text ?? "", Composed = v.Composed };
                if (fresh && m.WavPath.Trim().Length == 0 && sameNumber && MacroActions.HasLog(m.Text) == MacroActions.HasLog(v.Text)) m = new VoiceMessage();   // non è cambiato niente
                s.SetVoice(from, pre + id, m);
            };
        }
        else
        {
            var gen = own && (run || string.IsNullOrWhiteSpace(s.OwnText(from, id))) ? s.OwnText(MessageSource.General, pre + id) : "";
            var tb = new TextBox { Text = s.OwnText(from, pre + id), Watermark = gen.Trim().Length > 0 ? "Generale: " + gen : run ? null : "In RUN: " + s.MacroFor(group, key, true), FontFamily = Ui.Mono, FontSize = 15 };
            sp.Children.Add(tb);
            var hint = Ui.Text("* = mio nominativo · ! = suo nominativo · # = progressivo · {EXCH} = scambio · {LOG} = registra il QSO · {WIPE} · {SPOT}"
                               + (group == "CW" ? " · < più veloce · > più lento" : " · {CR} = a capo"), 11, false, "YaMuted");
            hint.TextWrapping = TextWrapping.Wrap; hint.MaxWidth = 520;
            sp.Children.Add(hint);
            Opened += (_, _) => { tb.Focus(); tb.CaretIndex = tb.Text?.Length ?? 0; };
            save = () => s.SetText(from, pre + id, tb.Text ?? "");
        }
        var ok = new Button { Content = "OK", IsDefault = true, Width = 90 };
        var cancel = new Button { Content = "Annulla", IsCancel = true, Width = 90 };
        var all = new Button { Content = "Tutte le macro…" };
        ok.Click += (_, _) => { save(); s.Save(); Close(); };
        cancel.Click += (_, _) => Close();
        all.Click += (_, _) => { save(); s.Save(); WantAll = true; Close(); };
        var bar = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        right.Children.Add(cancel); right.Children.Add(ok);
        DockPanel.SetDock(right, Dock.Right); bar.Children.Add(right);
        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        left.Children.Add(all);
        if (!run)
        {
            var toRun = new Button { Content = "Messaggio di RUN…" };
            ToolTip.SetTip(toRun, "Modifica quello di RUN, che vale anche in S&P se qui è vuoto");
            toRun.Click += (_, _) => { save(); s.Save(); WantRun = true; Close(); };
            left.Children.Add(toRun);
        }
        if ((own || !run) && (group == "SSB" ? s.OwnVoice(from, pre + id) != null : s.OwnText(from, pre + id).Length > 0))
        {
            var drop = new Button { Content = own ? "Torna al generale" : "Togli la versione S&P" };
            ToolTip.SetTip(drop, own ? $"Toglie da questa serie il messaggio {s.SourceName(from)}" : "In S&P il tasto torna a mandare il messaggio di RUN");
            drop.Click += (_, _) => { if (group == "SSB") s.SetVoice(from, pre + id, new VoiceMessage()); else s.SetText(from, pre + id, ""); s.Save(); Close(); };
            left.Children.Add(drop);
        }
        bar.Children.Add(left);
        sp.Children.Add(bar);
        Content = sp;
    }
}

/// <summary>Una riga di testo da chiedere all'operatore (comando cluster, nota del QSO). Invio conferma, Esc annulla.</summary>
public sealed class TextPromptDialog : Window
{
    public string? Result { get; private set; }
    public TextPromptDialog(string title, string label, string initial = "")
    {
        Title = title; Width = 460; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var tb = new TextBox { Text = initial, FontFamily = Ui.Mono };
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 8 };
        sp.Children.Add(new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap });
        sp.Children.Add(tb);
        Content = sp;
        tb.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { Result = (tb.Text ?? "").Trim(); e.Handled = true; Close(); }
            else if (e.Key == Key.Escape) { e.Handled = true; Close(); }
        };
        Opened += (_, _) => { tb.Focus(); tb.SelectAll(); };
    }
}


/// <summary>
/// Domanda Sì/No piccola e veloce (contest VHF: «JN61FW atteso (call history): registro JN61FX?»).
/// Invio = Sì, Esc = No; <see cref="Yes"/> dice la risposta.
/// </summary>
public sealed class QuickConfirmDialog : Window
{
    public bool Yes { get; private set; }
    public QuickConfirmDialog(string title, string question)
    {
        Title = title; Width = 440; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var yes = new Button { Content = "Sì (Invio)", IsDefault = true, MinWidth = 100 };
        var no = new Button { Content = "No (Esc)", IsCancel = true, MinWidth = 100 };
        yes.Click += (_, _) => { Yes = true; Close(); };
        no.Click += (_, _) => { Yes = false; Close(); };
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 12 };
        sp.Children.Add(new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap, FontFamily = Ui.Mono, FontSize = 15 });
        var buttons = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 10, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right };
        buttons.Children.Add(yes); buttons.Children.Add(no);
        sp.Children.Add(buttons);
        Content = sp;
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { Yes = true; e.Handled = true; Close(); }
            else if (e.Key == Key.Escape) { Yes = false; e.Handled = true; Close(); }
        };
        Opened += (_, _) => yes.Focus();
    }
}
