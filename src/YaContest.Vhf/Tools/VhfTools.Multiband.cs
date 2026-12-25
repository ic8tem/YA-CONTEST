// YA-CONTEST — GPL-3.0-or-later
// Linguetta «Multibanda»: dopo un QSO, le bande più alte con quella stazione; un clic prepara il messaggio di QSY per
// la chat ON4KST e crea gli sked per le bande ancora da fare.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Net;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools
{
    TextBox _mbCall = null!, _mbMsg = null!;
    TextBlock _mbInfo = null!, _mbStatus = null!;
    StackPanel _mbRows = null!;
    ComboBox _mbRecent = null!;
    readonly List<string> _recent = new();
    List<MultibandRow> _mbPlan = new();
    string _mbShownCall = "", _mbShownBand = "", _mbLoc = "";
    MultibandRow? _mbPick;

    Control BuildMultiband()
    {
        _mbCall = new TextBox { Width = 140, Watermark = "nominativo", FontFamily = Mono };
        _mbCall.KeyDown += (_, e) => { if (e.Key == Key.Enter) ShowMultiband((_mbCall.Text ?? "").Trim().ToUpperInvariant(), Band, false); };
        var show = new Button { Content = "Mostra" };
        show.Click += (_, _) => ShowMultiband((_mbCall.Text ?? "").Trim().ToUpperInvariant(), Band, false);
        _mbRecent = new ComboBox { MinWidth = 160, PlaceholderText = "ultimi QSO" };
        _mbRecent.SelectionChanged += (_, _) => { if (_mbRecent.SelectedItem is string s) { var p = s.Split(' '); ShowMultiband(p[0], p.Length > 1 ? p[1] : Band, false); } };
        _mbInfo = T("Dopo ogni QSO qui compaiono le bande più alte del contest con quella stazione.", Muted);
        _mbRows = new StackPanel { Spacing = 1 };
        _mbMsg = new TextBox { FontFamily = Mono, MinWidth = 260 };
        var send = new Button { Content = "Invia in chat e crea gli sked" };
        ToolTip.SetTip(send, "Manda il messaggio privato nella chat ON4KST (se collegata) e mette nell'elenco sked una voce per ogni banda ancora da fare");
        send.Click += (_, _) => SendMultiband(true);
        var onlySked = new Button { Content = "Solo sked" };
        onlySked.Click += (_, _) => SendMultiband(false);
        _mbStatus = T("", Muted);
        var bar = new WrapPanel { Children = { _mbCall, show, _mbRecent } };
        foreach (var c in bar.Children) c.Margin = new Thickness(0, 0, 6, 4);
        var msgRow = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { send, onlySked } };
        DockPanel.SetDock(btns, Dock.Right); msgRow.Children.Add(btns);
        msgRow.Children.Add(new DockPanel { Children = { new TextBlock { Text = "Messaggio:", VerticalAlignment = VerticalAlignment.Center, Foreground = Muted, Margin = new Thickness(0, 0, 6, 0) }, _mbMsg } });
        var head = T(MbLine("Banda", "MHz", "stato", "punti", "dove risulta attiva"), Muted, true);
        var top = new StackPanel { Children = { bar, _mbInfo, head } };
        var bottom = new StackPanel { Children = { msgRow, _mbStatus } };
        var dp = new DockPanel { Margin = new Thickness(4) };
        DockPanel.SetDock(top, Dock.Top); dp.Children.Add(top);
        DockPanel.SetDock(bottom, Dock.Bottom); dp.Children.Add(bottom);
        dp.Children.Add(new ScrollViewer { Content = _mbRows });
        return dp;
    }

    static string MbLine(string band, string mhz, string st, string pts, string active) => $"{Lang.T(band, 6),-6} {mhz,10} {Lang.T(st, 9),-9} {Lang.T(pts, 6),6}  {Lang.T(active)}";

    string LocatorOf(string call)
    {
        var u = _users().FirstOrDefault(x => MainLink.Base(x.Call) == MainLink.Base(call) && LocOk(x.Locator));
        if (u != null) return u.Locator;
        var sp = _link.Spots.FirstOrDefault(x => MainLink.Base(x.Call) == MainLink.Base(call) && LocOk(x.Loc));
        if (sp != null) return sp.Loc;
        return _data.Loaded ? _data.Lookup(call).Best ?? "" : "";
    }

    void ShowMultiband(string call, string band, bool fromQso)
    {
        if (call.Length < 3) return;
        if (fromQso)
        {
            var key = call + " " + band;
            _recent.Remove(key); _recent.Insert(0, key);
            if (_recent.Count > 15) _recent.RemoveAt(_recent.Count - 1);
            _mbRecent.ItemsSource = _recent.ToList();
        }
        _mbShownCall = call; _mbShownBand = band; _mbCall.Text = call;
        _mbLoc = LocatorOf(call);
        int km = LocOk(_mbLoc) && LocOk(MyLoc) ? Locator.IaruKm(MyLoc, _mbLoc) : 0;
        var kst = _users().FirstOrDefault(x => MainLink.Base(x.Call) == MainLink.Base(call));
        var look = _data.Loaded ? _data.Lookup(call) : null;
        bool ghz = look?.Candidates.Any(c => c.Source == LocatorSource.EmeDb) == true;
        var past = _data.PastBands(call, _link.Hello.Session);
        var worked = _link.WorkedBands(call);
        _mbPlan = Multiband.Plan(band, _contestBands().ToList(), worked, past, ghz, km, Multiband.ParseQsy(_s.QsyFreqs));
        var where = new List<string>();
        if (kst != null) where.Add(kst.Away ? "in chat ON4KST (assente)" : "in chat ON4KST adesso");
        if (ghz) where.Add("nel database EME/GHz");
        if (past.Count > 0) where.Add("contest precedenti: " + string.Join(" ", past));
        var qrv = Kst.KstBands.FromName(kst?.Name);
        if (qrv.NotQrv) where.Add("nel nome dice di non essere QRV");
        else if (qrv.Known) where.Add("dichiara: " + string.Join(" ", qrv.Bands));
        _mbInfo.Text = $"{call} {(_mbLoc.Length > 0 ? _mbLoc : "(locatore non noto)")}{(km > 0 ? $" · {km} km" : "")} · QSO su {Tropo.TropoOutlook.BandLabel(band)} MHz"
            + (worked.Count > 0 ? " · già fatte: " + string.Join(" ", worked) : "") + (where.Count > 0 ? " · " + string.Join(" · ", where) : "");
        _mbInfo.Foreground = Text;
        _mbRows.Children.Clear();
        if (_mbPlan.Count == 0) _mbRows.Children.Add(T("Nessuna banda più alta in questo contest.", Muted));
        foreach (var r in _mbPlan)
        {
            var act = new List<string>();
            if (qrv.Has(r.Band) == true) act.Add("dichiarata in chat"); else if (kst != null && !qrv.Known) act.Add("chat");
            if (r.InGhzDb) act.Add("EME/GHz");
            if (r.InPastLogs) act.Add("log precedenti");
            var tb = new TextBlock
            {
                FontFamily = Mono, FontSize = 13, Tag = r, Cursor = new Cursor(StandardCursorType.Hand),
                Text = MbLine(Tropo.TropoOutlook.BandLabel(r.Band), $"{r.FreqKHz / 1000:0.000}", r.Worked ? "fatta" : "da fare", r.Worked ? "–" : r.Points.ToString(), string.Join(", ", act)),
                Foreground = r.Worked ? Grey : r.InPastLogs || r.InGhzDb || qrv.Has(r.Band) == true ? Good : Text,
            };
            ToolTip.SetTip(tb, "Clic: messaggio di QSY per questa banda");
            tb.PointerPressed += (_, _) => PickMultiband(r);
            _mbRows.Children.Add(tb);
        }
        PickMultiband(_mbPlan.FirstOrDefault(r => !r.Worked));
    }

    void PickMultiband(MultibandRow? r)
    {
        _mbPick = r;
        _mbMsg.Text = r == null ? "" : Multiband.Message(_s.QsyTemplate, _mbShownCall, r);
        foreach (var c in _mbRows.Children.OfType<TextBlock>()) c.FontWeight = ReferenceEquals(c.Tag, r) && r != null ? FontWeight.Bold : FontWeight.Normal;
    }

    void SendMultiband(bool chat)
    {
        var todo = _mbPlan.Where(r => !r.Worked).ToList();
        if (_mbShownCall.Length == 0 || todo.Count == 0) { _mbStatus.Text = "Nessuna banda da fare."; return; }
        var msgs = new List<string>();
        var text = (_mbMsg.Text ?? "").Trim();
        if (chat && text.Length > 0)
        {
            if (_kst.Connected) { _kst.SayTo(_mbShownCall, text); msgs.Add($"inviato a {_mbShownCall}: «{text}»"); }
            else msgs.Add("chat ON4KST non collegata: messaggio non inviato");
        }
        // uno sked per banda: il primo (la banda scelta) fra N minuti, poi uno ogni N minuti
        var order = _mbPick != null && !_mbPick.Worked ? new[] { _mbPick }.Concat(todo.Where(r => r != _mbPick)).ToList() : todo;
        var now = DateTime.UtcNow; int added = 0;
        var step = Math.Max(1, _s.MultibandSkedMinutes);
        for (int i = 0; i < order.Count; i++)
        {
            var r = order[i];
            var t = now.AddMinutes(step * (i + 1));
            var sk = new Sked
            {
                Call = _mbShownCall, Locator = _mbLoc, Band = r.Band, FreqKHz = r.FreqKHz, TimeUtc = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0, DateTimeKind.Utc),
                Status = SkedStatus.Proposto, Text = "multibanda: " + Multiband.Message(_s.QsyTemplate, _mbShownCall, r),
            };
            if (_sked.AddManual(sk)) added++;
        }
        msgs.Add(added > 0 ? $"{added} sked aggiunti" : "sked già presenti");
        _mbStatus.Text = string.Join(" · ", msgs);
    }
}
