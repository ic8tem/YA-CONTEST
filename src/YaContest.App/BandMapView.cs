// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using YaContest.Core.Model;

namespace YaContest.App;

/// <summary>
/// Band map grafica stile QARTest: righello delle frequenze a sinistra (clic = QSY della radio), spot alla loro
/// frequenza con le etichette che non si sovrappongono, segno della frequenza della radio, ordine crescente o
/// decrescente dall'alto, e a scelta gli spazi senza spot dove chiamare CQ.
/// </summary>
public sealed class BandMapView : Control
{
    // misure che seguono il carattere scelto per la sezione «Bandmap e cluster»
    double K => PanelFontScope.Factor(this);
    double RulerW => Math.Round(72 * Math.Max(1, K));
    double LineH => Math.Round(17 * K);
    FontFamily Fam => PanelFontScope.Family(this) ?? Ui.Mono;
    public MainWindow? Owner { get; set; }
    /// <summary>Spot della banda; si disegnano solo quelli nel tratto visibile.</summary>
    public IReadOnlyList<SpotItem> Items { get; set; } = Array.Empty<SpotItem>();
    /// <summary>Scritte di uno spot, chieste solo per quelli che si disegnano: stato (doppio / molt. / nuovo), nominativo probabile se lo
    /// spot sembra sbagliato, ed Extra = riferimento letto nel commento e modo in cui il moltiplicatore manca (es. "EU-005 →SSB").</summary>
    public Func<SpotItem, (string Status, string? Bust, string Extra)> Look { get; set; } = _ => ("", null, "");
    public string? Band { get; set; }
    /// <summary>Frequenze di TUTTI gli spot della banda, anche quelli nascosti dai filtri: occupano la frequenza nel calcolo
    /// degli spazi liberi per il CQ. Null = quelle degli spot disegnati.</summary>
    public IReadOnlyList<(double KHz, double? SnrDb)>? Occupied { get; set; }
    public string EmptyMessage { get; set; } = "";
    /// <summary>Tasto destro: menu per togliere gli spot (quello sotto il mouse, se c'è).</summary>
    public event Action<SpotItem?>? ClearRequested;
    double _offsetKHz;                       // spostamento con la rotella rispetto alla frequenza della radio
    readonly List<(Rect Box, SpotItem Spot)> _hits = new();
    Rect _cqBox;                             // segno «CQ»: un clic riporta alla frequenza di CQ

    Settings? S => Owner?.Settings;
    /// <summary>Beacon (ambra) e segno degli spot dello skimmer CW (azzurro) sul fondo scuro del panadapter.</summary>
    public static readonly IBrush BeaconBrush = new SolidColorBrush(Color.Parse("#FFC857"));
    public static readonly IBrush SkimmerBrush = new SolidColorBrush(Color.Parse("#64B5F6"));
    // nella band map gli stessi colori, più scuri sui temi chiari (si leggono sul fondo bianco o pastello)
    static readonly IBrush BeaconOnLight = new SolidColorBrush(Color.Parse("#A86B00"));
    static readonly IBrush SkimmerOnLight = new SolidColorBrush(Color.Parse("#1565C0"));
    static IBrush Beacon => Themes.Current.IsDark ? BeaconBrush : BeaconOnLight;
    static IBrush Skimmer => Themes.Current.IsDark ? SkimmerBrush : SkimmerOnLight;
    double Kpp => Math.Clamp(S?.BandmapKHzPerPixel ?? 0.04, 0.005, 2);
    bool Desc => S?.BandmapDescending == true;

    public BandMapView() { ClipToBounds = true; Cursor = new Cursor(StandardCursorType.Arrow); }

    public void ResetScroll() { _offsetKHz = 0; InvalidateVisual(); }

    public void Zoom(double factor)
    {
        if (S == null) return;
        S.BandmapKHzPerPixel = Math.Clamp(Kpp * factor, 0.005, 2); S.Save();
        InvalidateVisual();
    }

    double Center()
    {
        double rig = Owner?.FreqKHz ?? 0;
        var b = Band != null ? YaContest.Core.Model.Band.FromName(Band) : null;
        if (b != null && (rig < b.LowKHz || rig > b.HighKHz)) rig = Items.Count > 0 ? Items[0].FreqKHz : b.LowKHz;
        return rig + _offsetKHz;
    }

    // frequenza all'altezza y e viceversa
    double TopKHz(double h) => Desc ? Center() + h / 2 * Kpp : Center() - h / 2 * Kpp;
    double Y(double f, double top) => Desc ? (top - f) / Kpp : (f - top) / Kpp;
    double F(double y, double top) => Desc ? top - y * Kpp : top + y * Kpp;

    IBrush Br(string key, IBrush fallback) =>
        this.TryFindResource(key, ActualThemeVariant, out var v) && v is IBrush b ? b : fallback;

    static IBrush ParseColor(string s, IBrush fallback) =>
        Color.TryParse((s ?? "").Trim(), out var c) ? new SolidColorBrush(c) : fallback;

    public override void Render(DrawingContext ctx)
    {
        double w = Bounds.Width, h = Bounds.Height;
        if (w < 10 || h < 10) return;
        var text = Br("YaText", Brushes.White); var muted = Br("YaMuted", Brushes.Gray);
        var panel = Br("YaPanel", Brushes.Black); var ruler = Br("YaBg", Brushes.DimGray);
        var accent = Br("YaMult", Brushes.OrangeRed);
        var tf = new Typeface(Fam);
        double k = K;
        double top = TopKHz(h);
        double fLo = Math.Min(F(0, top), F(h, top)), fHi = Math.Max(F(0, top), F(h, top));
        ctx.FillRectangle(panel, new Rect(0, 0, w, h));
        ctx.FillRectangle(ruler, new Rect(0, 0, RulerW, h));

        // spazi liberi per chiamare: centri distanti almeno «spazio minimo» da ogni spot, dentro la banda
        var b = Band != null ? YaContest.Core.Model.Band.FromName(Band) : null;
        if (S?.BandmapShowGaps == true && b != null)
        {
            var mode = Owner?.CurrentMode ?? Mode.CW;
            bool phone = mode is Mode.SSB or Mode.AM or Mode.FM, vhf = phone && b.LowKHz >= 50000;
            double need = (phone ? S.BandmapGapWideHz : S.BandmapGapNarrowHz) / 1000.0;
            // in fonia da 50 MHz in su conta la forza: un vicino fortissimo sporca più largo
            double Need(double? snr) => vhf ? YaContest.Core.Contest.CqSpace.Need(snr, S.CqGapVhfMinHz / 1000.0, S.CqGapVhfMaxHz / 1000.0) : need;
            var busy = (Occupied ?? Items.Select(i => (i.FreqKHz, i.SnrDb)).ToList()).Where(o => o.KHz >= b.LowKHz && o.KHz <= b.HighKHz).Select(o => (o.KHz, Need(o.SnrDb))).ToList();
            var gapBrush = ParseColor(S.BandmapGapColor, new SolidColorBrush(Color.FromArgb(0x33, 0x38, 0xB0, 0x00)));
            // tutti gli spot occupano la frequenza, anche i doppi, quelli grigi delle stazioni non collegabili e quelli nascosti dai filtri
            foreach (var (from, to) in YaContest.Core.Contest.BandGaps.FreeForCq(busy, b.Name, b.LowKHz, b.HighKHz, phone, mode == Mode.FM))
                if (to > fLo && from < fHi) DrawSpan(ctx, gapBrush, Math.Max(from, fLo), Math.Min(to, fHi), top, w);
        }

        // righello: passo principale scelto perché le etichette distino almeno ~70 px
        double[] steps = { 0.1, 0.2, 0.5, 1, 2, 5, 10, 20, 50, 100, 200, 500 };
        double major = steps.FirstOrDefault(s => s / Kpp >= 70, 500), minor = major / 5;
        var tickPen = new Pen(muted, 1);
        for (double f = Math.Floor(fLo / minor) * minor; f <= fHi + minor; f += minor)
        {
            double y = Y(f, top);
            if (y < -1 || y > h + 1) continue;
            bool isMajor = Math.Abs(f / major - Math.Round(f / major)) < 1e-6;
            ctx.DrawLine(tickPen, new Point(RulerW - (isMajor ? 10 : 5), y), new Point(RulerW, y));
            if (isMajor)
            {
                var lbl = (f / 1000).ToString(major < 1 ? "0.0000" : "0.000", CultureInfo.InvariantCulture);
                var ft = new FormattedText(lbl, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 11 * k, text);
                ctx.DrawText(ft, new Point(RulerW - 12 - ft.Width, y - ft.Height / 2));
            }
        }
        ctx.DrawLine(new Pen(muted, 1), new Point(RulerW, 0), new Point(RulerW, h));

        // frequenza della radio
        double rig = Owner?.FreqKHz ?? 0;
        if (rig >= fLo && rig <= fHi)
        {
            double y = Y(rig, top);
            ctx.DrawLine(new Pen(accent, 2), new Point(0, y), new Point(w, y));
        }

        // frequenza su cui si chiamava CQ: linea tratteggiata e segno sul righello
        _cqBox = default;
        if (Owner?.CqMark(Band) is { } cq && cq.TxKHz >= fLo && cq.TxKHz <= fHi)
        {
            double y = Y(cq.TxKHz, top);
            var cb = Br("YaMult2", Brushes.LimeGreen);
            ctx.DrawLine(new Pen(cb, 1, DashStyle.Dash), new Point(0, y), new Point(w, y));
            var ft = new FormattedText("CQ", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(Fam, FontStyle.Normal, FontWeight.Bold), 12 * k, OnFill(cb));
            _cqBox = new Rect(1, y - LineH / 2, ft.Width + 8, LineH);
            ctx.DrawRectangle(cb, null, _cqBox, 3, 3);
            ctx.DrawText(ft, new Point(5, y - ft.Height / 2));
        }

        // spot: etichette in ordine verticale, spinte giù se si sovrappongono, con un trattino verso la frequenza vera
        _hits.Clear();
        double last = double.NegativeInfinity;
        foreach (var it in Items.Select(i => (i, y: Y(i.FreqKHz, top))).Where(t => t.y >= -LineH && t.y <= h + LineH).OrderBy(t => t.y))
        {
            var s = it.i;
            var (status, bust, extra) = Look(s);
            double ly = Math.Max(it.y - LineH / 2, last + LineH);
            last = ly;
            var color = s.IsBeacon ? Beacon : s.IsPresence ? (s.Maybe.Length > 0 ? Br("YaDupe", Brushes.Gray) : Skimmer) : status == "molt.2" ? Br("YaMult2", Brushes.LimeGreen) : status == "molt." ? Br("YaMult1", Brushes.Red)
                      : status == "doppio" ? Br("YaDupe", Brushes.Gray)
                      : s.Source == AppServices.LeftMark ? muted               // lasciata senza chiamarla girando il VFO
                      : status == YaContest.Core.Contest.BandGaps.NotWorkable ? muted   // non collegabile dal regolamento: visibile ma spento
                      : Br("YaNew", text);
            ctx.DrawLine(new Pen(muted, 1), new Point(RulerW, it.y), new Point(RulerW + 6, ly + LineH / 2));
            var call = new FormattedText(s.Call + (bust != null ? "?" : ""), CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                new Typeface(Fam, bust != null || s.IsBeacon ? FontStyle.Italic : FontStyle.Normal, FontWeight.Bold), 13 * k, color);
            double x = RulerW + 8;
            if (s.IsSkimmer)
            {
                // spot dello skimmer CW dell'SDR: rombo davanti al nominativo, vuoto se è dentro un collegamento e non chiama CQ
                double d = 3.5 * k, cy = ly + LineH / 2;
                var g = new StreamGeometry();
                using (var gc = g.Open()) { gc.BeginFigure(new Point(x + d, cy - d), true); gc.LineTo(new Point(x + 2 * d, cy)); gc.LineTo(new Point(x + d, cy + d)); gc.LineTo(new Point(x, cy)); gc.EndFigure(true); }
                if (s.HeardInQso) ctx.DrawGeometry(null, new Pen(Skimmer, 1.3 * k), g); else ctx.DrawGeometry(s.IsBeacon ? Beacon : Skimmer, null, g);
                x += 2 * d + 4;
            }
            // moltiplicatori in evidenza: fondo pieno del loro colore, nominativo in chiaro o scuro secondo il fondo; non gli spot «forse …»
            bool mult = !s.IsBeacon && status is "molt." or "molt.2" && !(bust is { Length: > 0 } && S?.BandmapOneSpot == true);
            if (mult)
            {
                ctx.DrawRectangle(color, null, new Rect(x - 3, ly, call.Width + 6, LineH - 1), 3, 3);
                call.SetForegroundBrush(OnFill(color));
            }
            ctx.DrawText(call, new Point(x, ly));
            if (status == "doppio") ctx.DrawLine(new Pen(color, 1), new Point(x, ly + call.Height / 2), new Point(x + call.Width, ly + call.Height / 2));
            var st = status.Length > 0 ? status : s.Source == AppServices.LeftMark ? "non chiamata" : "";
            if (st.StartsWith("molt") && extra.StartsWith("+")) st = "";   // il peso («+4 molt.») dice già che è un moltiplicatore
            if (bust != null) st = bust.Length > 0 ? "forse " + bust : "da verificare";
            if (extra.Length > 0) st = st.Length > 0 ? st + " · " + extra : extra;
            if (s.IsSkimmer && !s.IsBeacon) st = (st.Length > 0 ? st + " · " : "") + (s.HeardInQso ? "in QSO · " : s.Comment.Contains(" dB CQ", StringComparison.Ordinal) ? "CQ · " : "") + "SKM " + (s.Mode == "RTTY" ? "RTTY" : s.Comment.Split(" WPM")[0] + " wpm");
            if (s.IsFromNet) st = (st.Length > 0 ? st + " · " : "") + s.Spotter;   // la postazione che l'ha segnata o sentita
            if (st.Length > 0)
            {
                var sft = new FormattedText(Lang.T(st), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 10 * k, mult ? color : muted);
                ctx.DrawText(sft, new Point(Math.Max(x + call.Width + 8, w - sft.Width - 4), ly + 2));
            }
            _hits.Add((new Rect(RulerW + 2, ly, w - RulerW - 2, LineH), s));
        }
        if (Items.Count == 0 && EmptyMessage.Length > 0)
        {
            var ft = new FormattedText(Lang.T(EmptyMessage), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(PanelFontScope.Family(this) ?? Ui.Sans), 12 * k, muted) { MaxTextWidth = Math.Max(40, w - RulerW - 16) };
            ctx.DrawText(ft, new Point(RulerW + 8, 8));
        }
    }

    /// <summary>Testo leggibile sul colore pieno: bianco sui colori scuri, nero su quelli chiari.</summary>
    static IBrush OnFill(IBrush fill) => fill is ISolidColorBrush b && 0.299 * b.Color.R + 0.587 * b.Color.G + 0.114 * b.Color.B > 125 ? Brushes.Black : Brushes.White;

    void DrawSpan(DrawingContext ctx, IBrush br, double a, double b, double top, double w)
    {
        if (b <= a) return;
        double y1 = Y(a, top), y2 = Y(b, top);
        ctx.FillRectangle(br, new Rect(RulerW + 1, Math.Min(y1, y2), w - RulerW - 1, Math.Max(1, Math.Abs(y2 - y1))));
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var p = e.GetCurrentPoint(this);
        var pos = p.Position;
        if (p.Properties.IsRightButtonPressed)
        {
            ClearRequested?.Invoke(_hits.FirstOrDefault(t => t.Box.Contains(pos)).Spot);
            e.Handled = true; return;
        }
        if (!p.Properties.IsLeftButtonPressed) return;
        // in trasmissione niente QSY né selezione di spot: solo un avviso
        if (Owner?.Services?.QsyBlockedByTx() == true) { e.Handled = true; return; }
        if (_cqBox.Contains(pos)) { _offsetKHz = 0; Owner?.GoToCq(); }
        else if (pos.X <= RulerW)
        {
            // clic sul righello: la radio va su quella frequenza
            double f = Math.Round(F(pos.Y, TopKHz(Bounds.Height)), 2);
            _offsetKHz = 0;
            Owner?.Services?.SetFrequency(f);
        }
        else
        {
            var hit = _hits.FirstOrDefault(t => t.Box.Contains(pos));
            if (hit.Spot != null) { _offsetKHz = 0; Owner?.Services?.GoToSpot(hit.Spot); }
        }
        e.Handled = true;
        InvalidateVisual();
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var pos = e.GetPosition(this);
        Cursor = new Cursor(pos.X <= RulerW || _hits.Any(t => t.Box.Contains(pos)) ? StandardCursorType.Hand : StandardCursorType.Arrow);
        ToolTip.SetTip(this, _cqBox.Contains(pos) ? "Torna alla frequenza di CQ, in RUN (Ctrl+Q)" : pos.X <= RulerW ? $"QSY a {F(pos.Y, TopKHz(Bounds.Height)).ToString("0.00", CultureInfo.InvariantCulture)} kHz" : null);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) Zoom(e.Delta.Y > 0 ? 1 / 1.5 : 1.5);
        else
        {
            // rotella: scorre la banda (40 px per scatto), nel verso dell'ordine scelto
            _offsetKHz += (e.Delta.Y > 0 ? -1 : 1) * 40 * Kpp * (Desc ? -1 : 1);
            InvalidateVisual();
        }
        e.Handled = true;
    }
}
