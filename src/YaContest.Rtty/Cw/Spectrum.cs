// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Derivato da IP-TRX-CTRL (Audio/Cw.cs, Spectrum), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// Adattato per YA-CONTEST da CWKey di IZ0JNY (GPL-3.0-or-later)
// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace YaContest.Rtty.Cw
{
    /// <summary>
    /// Spettro per la cascata a 8 kHz: finestra di Hann di 512 campioni (64 ms) completata con zeri fino a
    /// 1024 punti, una riga ogni 171 campioni (21 ms), da 0 a 2000 Hz in 256 righe da 7,8 Hz.
    /// </summary>
    public sealed class Spectrum
    {
        public const int SampleRate = 8000;
        public const int N = 1024, W = 512, Hop = 171;
        public const double MaxHz = 2000;
        public static readonly int Bins = (int)(MaxHz * N / SampleRate);   // 256
        public static double BinHz => (double)SampleRate / N;
        private readonly double[] _buf = new double[W];
        private int _fill;
        private readonly double[] _win = new double[W];
        private readonly double[] _re = new double[N], _im = new double[N];

        private long _samples;
        /// <summary>Istante (secondi di audio dall'inizio) al centro della finestra dell'ultima riga.</summary>
        public double LastRowSeconds { get; private set; }
        /// <summary>Riga di potenze in dB (Bins valori, da 0 Hz a MaxHz).</summary>
        public event Action<float[]>? Row;

        public Spectrum()
        {
            // Blackman-Harris a 4 termini: lobi laterali a -92 dB, così un segnale fortissimo non sporca la cascata
            // per centinaia di Hz attorno (con la finestra di Hann i lobi sono a -31 dB)
            for (int i = 0; i < W; i++)
            {
                double x = 2 * Math.PI * i / (W - 1);
                _win[i] = 0.35875 - 0.48829 * Math.Cos(x) + 0.14128 * Math.Cos(2 * x) - 0.01168 * Math.Cos(3 * x);
            }
        }

        public void Process(float[] x, int count)
        {
            for (int n = 0; n < count; n++)
            {
                _buf[_fill++] = x[n];
                _samples++;
                if (_fill == W)
                {
                    LastRowSeconds = (_samples - W / 2) / (double)SampleRate;
                    Compute();
                    Array.Copy(_buf, Hop, _buf, 0, W - Hop);
                    _fill = W - Hop;
                }
            }
        }

        private void Compute()
        {
            for (int i = 0; i < N; i++) { _re[i] = i < W ? _buf[i] * _win[i] : 0; _im[i] = 0; }
            Fft(_re, _im);
            var row = new float[Bins];
            for (int k = 0; k < Bins; k++)
            {
                double p = _re[k] * _re[k] + _im[k] * _im[k];
                row[k] = (float)(10 * Math.Log10(p + 1e-12));
            }
            Row?.Invoke(row);
        }

        private static void Fft(double[] re, double[] im)
        {
            int n = re.Length;
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j ^= bit;
                if (i < j) { (re[i], re[j]) = (re[j], re[i]); (im[i], im[j]) = (im[j], im[i]); }
            }
            for (int len = 2; len <= n; len <<= 1)
            {
                double ang = -2 * Math.PI / len;
                double wr = Math.Cos(ang), wi = Math.Sin(ang);
                for (int i = 0; i < n; i += len)
                {
                    double cr = 1, ci = 0;
                    for (int k = 0; k < len / 2; k++)
                    {
                        int a = i + k, b = i + k + len / 2;
                        double tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                        re[b] = re[a] - tr; im[b] = im[a] - ti;
                        re[a] += tr; im[a] += ti;
                        double nr = cr * wr - ci * wi;
                        ci = cr * wi + ci * wr; cr = nr;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Aggancio automatico del pitch: cerca il segnale più forte attorno al pitch nelle righe dello spettro,
    /// con una media lenta, così il decodificatore resta sul segnale anche se il pitch della radio è diverso.
    /// </summary>
    public sealed class PitchTracker
    {
        private readonly float[] _avg = new float[Spectrum.Bins];
        private int _rows;
        public double SearchHz { get; set; } = 100;

        /// <summary>Aggiunge una riga; restituisce il centro del segnale più forte entro ±SearchHz da <paramref name="centerHz"/>, o NaN.</summary>
        public double Update(float[] row, double centerHz)
        {
            const float a = 0.08f;
            for (int k = 0; k < _avg.Length && k < row.Length; k++)
            {
                float p = (float)Math.Pow(10, row[k] / 10);
                _avg[k] = _rows == 0 ? p : _avg[k] + (p - _avg[k]) * a;
            }
            _rows++;
            if (_rows < 20) return double.NaN;
            double bin = Spectrum.BinHz;
            int lo = Math.Max(2, (int)((centerHz - SearchHz) / bin)), hi = Math.Min(_avg.Length - 3, (int)((centerHz + SearchHz) / bin));
            if (hi <= lo) return double.NaN;
            // rumore: mediana di una zona larga ±300 Hz
            int zlo = Math.Max(1, (int)((centerHz - 300) / bin)), zhi = Math.Min(_avg.Length - 2, (int)((centerHz + 300) / bin));
            var zone = new float[zhi - zlo + 1];
            Array.Copy(_avg, zlo, zone, 0, zone.Length);
            Array.Sort(zone);
            float floor = zone[zone.Length / 2];
            // il picco più VICINO al centro (non il più forte: una stazione forte accanto non deve rubare l'aggancio),
            // almeno 8 dB sopra il rumore
            int best = -1; double bestDist = double.MaxValue;
            for (int k = lo; k <= hi; k++)
            {
                if (_avg[k] < floor * 6.3f || _avg[k] < _avg[k - 1] || _avg[k] < _avg[k + 1]) continue;
                double dist = Math.Abs(k * bin - centerHz);
                if (dist < bestDist) { bestDist = dist; best = k; }
            }
            if (best < 0) return double.NaN;
            // interpolazione parabolica sul massimo
            double y0 = Math.Log(_avg[best - 1] + 1e-20), y1 = Math.Log(_avg[best] + 1e-20), y2 = Math.Log(_avg[best + 1] + 1e-20);
            double den = y0 - 2 * y1 + y2;
            double off = Math.Abs(den) < 1e-12 ? 0 : 0.5 * (y0 - y2) / den;
            return (best + Math.Clamp(off, -0.5, 0.5)) * bin;
        }
    }

    /// <summary>
    /// Pitch dal filtro della radio: in CW l'audio di ExpertSDR3 è già passato dal filtro di ricezione, centrato
    /// sul pitch. Il fondo del rumore, misurato riga per riga con una media lenta che scende in fretta e sale
    /// piano (così i segnali contano poco), è alto dentro il filtro e basso fuori: il centro della banda alta è il pitch.
    /// </summary>
    public sealed class PassbandEstimator
    {
        private readonly float[] _floor = new float[Spectrum.Bins];
        private int _rows;
        private double _last = double.NaN;

        /// <summary>Centro della banda del filtro (Hz) o NaN se non si riconosce un filtro CW.</summary>
        public double CenterHz { get; private set; } = double.NaN;
        public double WidthHz { get; private set; }

        // 15° percentile di ogni riga sugli ultimi 8 s (istogramma a passi di 1 dB): i segnali CW hanno
        // abbastanza pause da lasciare vedere il rumore anche quando sono fortissimi
        private const int BlockRows = 23, Hist = 374, Levels = 200;
        private readonly byte[] _ring = new byte[Hist * Spectrum.Bins];
        private readonly int[] _cnt = new int[Spectrum.Bins * Levels];
        private int _rp, _rn;

        public void Update(float[] row)
        {
            int nb = Spectrum.Bins;
            for (int k = 0; k < nb && k < row.Length; k++)
            {
                int lv = (int)Math.Clamp(row[k] + 160, 0, Levels - 1);
                if (_rn == Hist) _cnt[k * Levels + _ring[_rp * nb + k]]--;
                _ring[_rp * nb + k] = (byte)lv;
                _cnt[k * Levels + lv]++;
            }
            _rp = (_rp + 1) % Hist;
            if (_rn < Hist) _rn++;
            if (_rows % BlockRows == 0)
            {
                int q = Math.Max(1, _rn * 15 / 100);
                for (int k = 0; k < nb; k++)
                {
                    int c = 0, lv = 0;
                    for (; lv < Levels; lv++) { c += _cnt[k * Levels + lv]; if (c >= q) break; }
                    _floor[k] = lv - 160;
                }
            }
            _rows++;
            if (_rows % BlockRows != 0 || _rows < 4 * BlockRows) return;   // circa ogni 0,5 s, dopo 2,5 s
            double bin = Spectrum.BinHz;
            int k0 = (int)(100 / bin), k1 = (int)(1900 / bin);
            // levigatura su 5 righe
            var f = new float[_floor.Length];
            for (int k = k0; k <= k1; k++)
            {
                float s = 0; int c = 0;
                for (int j = k - 2; j <= k + 2; j++) if (j >= 0 && j < _floor.Length) { s += _floor[j]; c++; }
                f[k] = s / c;
            }
            float max = float.MinValue, min = float.MaxValue;
            for (int k = k0; k <= k1; k++) { max = Math.Max(max, f[k]); min = Math.Min(min, f[k]); }
            if (max - min < 12) { CenterHz = double.NaN; return; }   // nessun filtro riconoscibile
            float thr = max - 6;
            // banda contigua sopra soglia più larga
            int bestA = -1, bestB = -1;
            for (int k = k0; k <= k1; k++)
            {
                if (f[k] < thr) continue;
                int a = k;
                while (k + 1 <= k1 && f[k + 1] >= thr) k++;
                if (k - a > bestB - bestA) { bestA = a; bestB = k; }
            }
            double width = (bestB - bestA + 1) * bin;
            if (bestA < 0 || width < 150 || width > 1300) { CenterHz = double.NaN; return; }
            // il rumore dentro un filtro è piatto; un segnale lascia invece una gobba a punta: si scarta
            var inBand = new float[bestB - bestA + 1];
            Array.Copy(f, bestA, inBand, 0, inBand.Length);
            Array.Sort(inBand);
            if (inBand[^1] - inBand[inBand.Length / 2] > 3) { CenterHz = double.NaN; return; }
            // bordi a -6 dB interpolati
            double edge(int k, int dir)
            {
                int o = k - dir;
                if (o < 0 || o >= f.Length || f[k] == f[o]) return k * bin;
                return (k - dir * (f[k] - thr) / (f[k] - f[o])) * bin;
            }
            double lo = edge(bestA, 1), hi = edge(bestB, -1);
            double c2 = (lo + hi) / 2;
            WidthHz = hi - lo;
            // vale solo se due misure di fila sono d'accordo
            if (!double.IsNaN(_last) && Math.Abs(c2 - _last) < 8) CenterHz = Math.Round(c2);
            _last = c2;
        }
    }
}
