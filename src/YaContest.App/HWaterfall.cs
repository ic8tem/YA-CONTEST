// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Adattato per YA-CONTEST da CWKey di IZ0JNY (GPL-3.0-or-later): cascata orizzontale del CW.
// Tavolozza e adattamento al rumore derivati da IP-TRX-CTRL (UI/Waterfall.cs), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using YaContest.Panadapter;
using YaContest.Rtty.Cw;

namespace YaContest.App
{
    /// <summary>
    /// Cascata orizzontale dell'audio: il tempo scorre da sinistra a destra (il presente a destra), la frequenza
    /// è in verticale. La fascia del segnale decodificato è evidenziata e sotto la cascata compaiono le lettere
    /// decodificate, allineate ai segni che le hanno prodotte. Un clic su una traccia sposta lì il decodificatore.
    /// </summary>
    public sealed class HWaterfall : Control
    {
        public double MinHz { get; private set; } = 200;
        public double MaxHz { get; private set; } = 1400;
        private const int Cap = 1000;              // colonne tenute (circa 21 s)
        private const double LabelH = 20;
        private int _b0 = (int)(200 / Spectrum.BinHz), _b1 = (int)(1400 / Spectrum.BinHz);
        /// <summary>Hz per riga di frequenza della sorgente (CW: spettro del ricevitore; RTTY: spettro del motore).</summary>
        public double BinHz { get; private set; } = Spectrum.BinHz;
        /// <summary>Linee di riferimento (es. mark e space dell'RTTY) con la loro etichetta.</summary>
        public List<(double hz, string label)> Lines { get; } = new();
        private int Bins => _b1 - _b0;
        private float[] _db;              // colonna per colonna: [col * Bins + bin], dB sopra il rumore
        private int[] _line = Array.Empty<int>();
        private readonly double[] _times = new double[Cap];
        private int _head, _count;
        private WriteableBitmap? _bmp;
        private int _bmpCols;
        private readonly int[] _palette = BuildPalette();
        private int[]? _lut;
        private int _lutCap = -1;
        private double _floor = -100;
        private double _top = 30;
        // curva che scurisce la parte bassa: le code (click, bande laterali) di un segnale forte restano scure
        private static readonly int[] _gamma = BuildGamma();
        private static int[] BuildGamma()
        {
            var g = new int[256];
            for (int i = 0; i < 256; i++) g[i] = (int)Math.Round(255 * Math.Pow(i / 255.0, 1.4));
            return g;
        }
        private readonly List<(string text, double t)> _chars = new();
        private readonly List<(string text, double t)> _pending = new();

        public double PitchHz { get; set; } = 600;
        /// <summary>Nominativi da scrivere sulla cascata alla loro frequenza audio: decodificati (verdi) o dal cluster (azzurri).</summary>
        public List<(double hz, string call, bool cluster)> Labels { get; } = new();
        private static readonly IBrush DecodedBrush = new SolidColorBrush(Color.FromRgb(120, 255, 140));
        private static readonly IBrush ClusterBrush = new SolidColorBrush(Color.FromRgb(90, 210, 255));
        // pennelli e penne fissi: il disegno si ripete dieci volte al secondo
        private static readonly Typeface Tf = new("Consolas, Menlo, DejaVu Sans Mono, monospace"), TfBold = new(Tf.FontFamily, FontStyle.Normal, FontWeight.Bold);
        private static readonly IBrush BandBrush = new SolidColorBrush(Color.FromArgb(60, 120, 170, 255)), Mut = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255)),
            Shade = new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)), Grey = new SolidColorBrush(Color.FromArgb(170, 170, 180, 190));
        private static readonly IPen RefPen = new Pen(new SolidColorBrush(Color.FromArgb(200, 255, 120, 60)), 1.5), Green = new Pen(new SolidColorBrush(Color.FromArgb(230, 60, 210, 100)), 2),
            DecodedPen = new Pen(DecodedBrush, 1), ClusterPen = new Pen(ClusterBrush, 1);
        private float[] _seg = Array.Empty<float>();
        private bool _newRows; private int _still;

        /// <summary>
        /// Chiamata dieci volte al secondo: ridisegna se è arrivato audio nuovo (altrimenti una volta al secondo, per le scritte)
        /// e se la cascata si vede davvero.
        /// </summary>
        public void Refresh()
        {
            if (!_newRows && ++_still < 10 || !DrawCache.IsShown(this)) return;
            _newRows = false; _still = 0;
            InvalidateVisual();
        }

        public double DecodeHz { get; set; } = 600;
        /// <summary>Intensità 0…100 (Ctrl + rotella): vale subito anche per la cascata già disegnata.</summary>
        public double Intensity { get; set; } = 50;
        /// <summary>
        /// Bianco dei segnali forti 0…100 (Maiusc + rotella): a 0 la scala si ferma al verde, così un segnale
        /// fortissimo non abbaglia; a 100 arriva al bianco.
        /// </summary>
        public double White { get; set; } = 40;
        /// <summary>Secondi visibili (rotella): meno secondi = la cascata scorre più veloce e i segni sono più larghi.</summary>
        public double Seconds { get; set; } = 10;
        /// <summary>Rotella: nuovi secondi visibili o nuova intensità (da salvare).</summary>
        public event Action? ViewChanged;
        public double BitmapOpacity { get; set; } = 1;
        /// <summary>Clic sinistro su un segnale: frequenza audio cliccata (Hz).</summary>
        public event Action<double>? FrequencyClicked;
        /// <summary>Clic destro su un segnale: frequenza audio cliccata (Hz), per lo split in trasmissione.</summary>
        public event Action<double>? SplitClicked;

        /// <summary>
        /// Banda mostrata: il filtro della radio attorno al pitch (con un po' di margine), da 100 a 1990 Hz.
        /// Cambiandola la cascata ricomincia.
        /// </summary>
        public void SetRange(double minHz, double maxHz, double binHz = 0, double topHz = 1990)
        {
            if (binHz <= 0) binHz = Spectrum.BinHz;
            minHz = Math.Clamp(minHz, 100, topHz - 200); maxHz = Math.Clamp(maxHz, minHz + 100, topHz);
            if (Math.Abs(minHz - MinHz) < 1 && Math.Abs(maxHz - MaxHz) < 1 && Math.Abs(binHz - BinHz) < 1e-9) return;
            MinHz = minHz; MaxHz = maxHz; BinHz = binHz;
            _b0 = (int)(MinHz / BinHz); _b1 = (int)(MaxHz / BinHz);
            _db = new float[Cap * Bins];
            _head = 0; _count = 0;
            _bmp?.Dispose(); _bmp = null; _bmpCols = 0; _line = Array.Empty<int>();
            InvalidateVisual();
        }

        public HWaterfall()
        {
            _db = new float[Cap * Bins];
            ClipToBounds = true;
            Cursor = new Cursor(StandardCursorType.Cross);
        }

        private static int[] BuildPalette()
        {
            // blu notte → verde → giallo, come le cascate dei ricevitori
            var stops = new (double p, byte r, byte g, byte b)[] { (0, 4, 10, 60), (0.4, 10, 40, 140), (0.62, 20, 150, 120), (0.8, 60, 230, 60), (0.93, 230, 240, 70), (1, 255, 255, 255) };
            var pal = new int[256];
            for (int i = 0; i < 256; i++)
            {
                double x = i / 255.0;
                int k = 0;
                while (k < stops.Length - 2 && x > stops[k + 1].p) k++;
                var a = stops[k]; var b = stops[k + 1];
                double t = Math.Clamp((x - a.p) / (b.p - a.p), 0, 1);
                byte r = (byte)(a.r + (b.r - a.r) * t), g = (byte)(a.g + (b.g - a.g) * t), bl = (byte)(a.b + (b.b - a.b) * t);
                pal[i] = unchecked((int)0xFF000000) | (r << 16) | (g << 8) | bl;
            }
            return pal;
        }

        /// <summary>Aggiunge una riga dello spettro con il suo istante (thread dell'interfaccia).</summary>
        public void Add(float[] row, double seconds)
        {
            if (_b1 > row.Length) return;
            if (_seg.Length != Bins) _seg = new float[Bins];
            var copy = _seg;
            Array.Copy(row, _b0, copy, 0, Bins);
            Array.Sort(copy);
            _floor = _count == 0 ? copy[copy.Length / 2] : _floor + (copy[copy.Length / 2] - _floor) * 0.02;
            int col = _head * Bins;
            float mx = 0;
            for (int k = 0; k < Bins; k++) { float v = (float)(row[_b0 + k] - _floor); _db[col + k] = v; if (v > mx) mx = v; }
            // picco dei segnali sopra il rumore: sale subito, scende in circa 10 s (scala automatica)
            _top = mx > _top ? mx : _top + (mx - _top) * 0.002;
            _times[_head] = seconds; _newRows = true;
            _head = (_head + 1) % Cap;
            if (_count < Cap) _count++;
        }

        /// <summary>Lettere decodificate con il loro istante (secondi di audio).</summary>
        public void AddChars(IEnumerable<(string Text, double Seconds)> chars)
        {
            foreach (var c in chars) _chars.Add((c.Text, c.Seconds));
            if (_chars.Count > 400) _chars.RemoveRange(0, _chars.Count - 300);
        }

        public void ClearChars() { _chars.Clear(); _pending.Clear(); }

        /// <summary>Lettere provvisorie (sostituiscono le precedenti), disegnate in grigio.</summary>
        public void SetPending(IEnumerable<(string Text, double Seconds)> chars)
        {
            _pending.Clear();
            foreach (var c in chars) _pending.Add((c.Text, c.Seconds));
        }

        private double Y(double hz, double h) => (MaxHz - hz) / (MaxHz - MinHz) * h;

        public override void Render(DrawingContext ctx)
        {
            double w = Bounds.Width, h = Bounds.Height - LabelH;
            if (w < 20 || h < 10) return;
            ctx.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)(200 * BitmapOpacity), 2, 6, 30)), new Rect(0, 0, w, h));
            if (_count == 0) return;
            double now = _times[(_head - 1 + Cap) % Cap];
            double dt = _count > 1 ? Math.Max(0.005, (now - _times[(_head - _count + Cap) % Cap]) / (_count - 1)) : 0.0214;
            int cols = (int)Math.Min(_count, Math.Ceiling(Seconds / dt));
            if (_bmp == null || _bmpCols != cols)
            {
                _bmp?.Dispose();
                _bmp = new WriteableBitmap(new PixelSize(cols, Bins), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
                _bmpCols = cols;
            }
            using (var fb = _bmp.Lock())
            {
                // riga y del bitmap = frequenza (alta in alto), colonna x = tempo (presente a destra)
                if (_line.Length != cols) _line = new int[cols];
                // scala automatica: il nero poco sopra il rumore, il bianco al picco dei segnali (al più 80 dB sopra),
                // così un segnale fortissimo non diventa una macchia bianca; l'intensità sposta il nero (±10 dB)
                float range = (float)Math.Clamp(_top - 4, 20, 80);
                float offset = (float)(4 + (50 - Intensity) * 0.2), scale = 255f / range;
                // tetto della tavolozza: con poco bianco i picchi si fermano su verde e giallo (la scala si comprime,
                // i segni deboli restano dove sono)
                int cap = (int)Math.Round(185 + 70 * Math.Clamp(White, 0, 100) / 100);
                var lut = _lut;
                if (lut == null || _lutCap != cap)
                {
                    lut = _lut = new int[256];
                    for (int i = 0; i < 256; i++) lut[i] = _palette[_gamma[i] * cap / 255];
                    _lutCap = cap;
                }
                for (int y = 0; y < Bins; y++)
                {
                    int k = Bins - 1 - y;
                    for (int x = 0, at = (_head - cols + Cap) % Cap * Bins + k; x < cols; x++, at += Bins)
                    {
                        if (at >= _db.Length) at -= _db.Length;
                        float v = (_db[at] - offset) * scale;
                        _line[x] = lut[v <= 0 ? 0 : v >= 255 ? 255 : (int)v];
                    }
                    Marshal.Copy(_line, 0, fb.Address + y * fb.RowBytes, cols);
                }
            }
            double span = cols * dt;
            double wImg = Math.Min(w, w * span / Seconds);   // all'avvio la cascata riempie la finestra da destra
            using (ctx.PushOpacity(BitmapOpacity))
            using (ctx.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = BitmapInterpolationMode.HighQuality }))
                ctx.DrawImage(_bmp, new Rect(0, 0, cols, Bins), new Rect(w - wImg, 0, wImg, h));
            // fascia del decodificatore (±18 Hz, quanto guarda DeepCW) e segno del pitch della radio
            double yd = Y(DecodeHz, h), band = Math.Max(3, 36 / (MaxHz - MinHz) * h);
            if (Lines.Count == 0) ctx.FillRectangle(BandBrush, new Rect(0, yd - band / 2, w, band));
            // linee di riferimento (RTTY: mark e space dove il decodificatore ascolta)
            foreach (var (hz, label) in Lines)
            {
                if (hz < MinHz || hz > MaxHz) continue;
                double y = Y(hz, h);
                ctx.DrawLine(RefPen, new Point(0, y), new Point(w, y));
                var ft = DrawCache.Text(label, Tf, 10, RefPen.Brush!);
                ctx.DrawText(ft, new Point(w - ft.Width - 4, y - ft.Height - 1));
            }
            double yp = Y(PitchHz, h);
            ctx.DrawLine(Green, new Point(0, yp), new Point(7, yp));
            ctx.DrawLine(Green, new Point(w - 7, yp), new Point(w, yp));
            // passo della scala secondo l'altezza: almeno ~22 pixel tra un'etichetta e l'altra
            int stepHz = new[] { 100, 200, 500, 1000 }.FirstOrDefault(st => h * st / Math.Max(1, MaxHz - MinHz) >= 22, 1000);
            foreach (int f in Enumerable.Range(1, 39).Select(i => i * 100).Where(f => f > MinHz + 20 && f < MaxHz - 20 && f % stepHz == 0))
            {
                var ft = DrawCache.Text(f.ToString(CultureInfo.InvariantCulture), Tf, 9, Mut);
                ctx.DrawText(ft, new Point(2, Y(f, h) - ft.Height / 2));
            }
            // nominativi sulla loro traccia, a destra (il presente): cluster nella colonna più a destra, decodificati accanto
            if (Labels.Count > 0)
            {
                foreach (bool cl in new[] { true, false })
                {
                    double lastY = double.NegativeInfinity, colRight = cl ? w - 2 : w - 78;
                    foreach (var (hz, call, isCl) in Labels.Where(l => l.cluster == cl).OrderByDescending(l => l.hz))
                    {
                        if (hz < MinHz || hz > MaxHz) continue;
                        double y = Y(hz, h);
                        var ft = DrawCache.Text((cl ? "◆" : "") + call, TfBold, 10, cl ? ClusterBrush : DecodedBrush);
                        double ty = Math.Max(y - ft.Height / 2, lastY + ft.Height - 1);   // non si sovrappongono
                        if (ty + ft.Height > h) continue;
                        double x = colRight - ft.Width;
                        ctx.FillRectangle(Shade, new Rect(x - 1, ty, ft.Width + 2, ft.Height));
                        ctx.DrawText(ft, new Point(x, ty));
                        ctx.DrawLine(cl ? ClusterPen : DecodedPen, new Point(x - 6, y), new Point(x - 1, y));
                        lastY = ty;
                    }
                }
            }
            // lettere sotto la cascata, alla loro posizione nel tempo
            ctx.FillRectangle(new SolidColorBrush(Color.FromArgb((byte)(220 * BitmapOpacity), 12, 16, 24)), new Rect(0, h, w, LabelH));
            var white = Brushes.White;
            double t0 = now - Seconds;
            void Letters(List<(string text, double t)> list, IBrush b)
            {
                foreach (var (text, t) in list)
                {
                    if (t < t0) continue;
                    double x = (t - t0) / Seconds * w;
                    var ft = DrawCache.Text(text, TfBold, 14, b);
                    ctx.DrawText(ft, new Point(Math.Clamp(x - ft.Width / 2, 0, w - ft.Width), h + (LabelH - ft.Height) / 2));
                }
            }
            Letters(_chars, white);
            double lastFinal = _chars.Count > 0 ? _chars[^1].t : double.MinValue;
            _pending.RemoveAll(p => p.t <= lastFinal);
            Letters(_pending, Grey);
            // velocità e intensità
            var info = DrawCache.Text(Lang.T($"{Seconds:0} s  bianco {White:0}%"), Tf, 9, Mut);
            ctx.DrawText(info, new Point(w - info.Width - 3, 2));
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            if ((e.KeyModifiers & KeyModifiers.Control) != 0)
                Intensity = Math.Clamp(Intensity + (e.Delta.Y > 0 ? 5 : -5), 0, 100);
            else if ((e.KeyModifiers & KeyModifiers.Shift) != 0)
                White = Math.Clamp(White + ((e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X) > 0 ? 10 : -10), 0, 100);
            else
                Seconds = Math.Clamp(Math.Round(Seconds * (e.Delta.Y > 0 ? 0.8 : 1.25)), 3, 20);
            e.Handled = true;
            ViewChanged?.Invoke();
            InvalidateVisual();
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            double h = Bounds.Height - LabelH;
            double y = e.GetPosition(this).Y;
            if (y > h) return;
            double hz = MaxHz - y / h * (MaxHz - MinHz);
            var pt = e.GetCurrentPoint(this).Properties;
            if (pt.IsRightButtonPressed) SplitClicked?.Invoke(Math.Round(hz));
            else if (pt.IsLeftButtonPressed) FrequencyClicked?.Invoke(Math.Round(hz));
            e.Handled = true;
        }
    }
}
