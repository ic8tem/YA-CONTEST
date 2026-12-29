// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// Derivato da IP-TRX-CTRL (Audio/TciAudio.cs, StreamResampler), Copyright (C) 2026 Costantino Cerrotta IC8TEM
// Adattato per YA-CONTEST da CWKey di IZ0JNY (GPL-3.0-or-later)
// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace YaContest.Rtty.Cw
{
    /// <summary>
    /// Cambio della frequenza di campionamento a flusso continuo: filtro passa basso FIR a 3,5 kHz sul lato
    /// a frequenza più alta e interpolazione lineare. Basta per il CW.
    /// </summary>
    public sealed class StreamResampler
    {
        private readonly int _in, _out;
        private readonly double _step;
        private readonly float[] _taps;
        private readonly float[] _hist;
        private float[] _line;
        private int _hpos;
        private float _last;
        private double _t;

        public int InRate => _in;
        public int OutRate => _out;

        public StreamResampler(int inRate, int outRate)
        {
            _in = Math.Max(1, inRate);
            _out = Math.Max(1, outRate);
            _step = (double)_in / _out;
            int fs = Math.Max(_in, _out);
            int n = Math.Clamp((int)Math.Round(3.3 * fs / 1200.0) | 1, 15, 161);
            _taps = new float[n];
            double fc = Math.Min(3500.0, 0.45 * Math.Min(_in, _out)) / fs;
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                double k = i - (n - 1) / 2.0;
                double sinc = k == 0 ? 2 * fc : Math.Sin(2 * Math.PI * fc * k) / (Math.PI * k);
                double w = 0.54 - 0.46 * Math.Cos(2 * Math.PI * i / (n - 1));
                _taps[i] = (float)(sinc * w);
                sum += _taps[i];
            }
            for (int i = 0; i < n; i++) _taps[i] = (float)(_taps[i] / sum);
            _hist = new float[2 * n];   // ogni campione due volte: gli ultimi n sono sempre in fila
            _line = new float[n];
        }

        // Il filtro è simmetrico: i coefficienti valgono uguali dal campione più vecchio al più nuovo.
        private float Filter(float x)
        {
            int n = _taps.Length;
            _hist[_hpos] = _hist[_hpos + n] = x;
            _hpos = _hpos + 1 == n ? 0 : _hpos + 1;
            return Radix2Fft.Dot(_taps, _hist.AsSpan(_hpos, n));
        }

        public float[] Process(float[] x, int count)
        {
            if (_in == _out)
            {
                var same = new float[count];
                Array.Copy(x, same, count);
                return same;
            }
            return _in > _out ? Down(x, count) : Up(x, count);
        }

        /// <summary>Si filtra solo attorno agli istanti che escono: da 48 a 8 kHz un campione su sei, non tutti.</summary>
        private float[] Down(float[] x, int count)
        {
            int n = _taps.Length, o = 0;
            // _line = ultimi n campioni del blocco prima + blocco nuovo; il campione filtrato j (−1 = l'ultimo di prima) parte da j + 1
            if (_line.Length < n + count) { var l = new float[n + count]; Array.Copy(_line, l, n); _line = l; }
            Array.Copy(x, 0, _line, n, count);
            var res = new float[Outputs(count)];
            double t = _t;
            for (; o < res.Length; o++, t += _step)
            {
                int i = (int)t;
                double fr = t - i;
                float a = Radix2Fft.Dot(_taps, _line.AsSpan(i, n));
                res[o] = fr == 0 ? a : (float)(a * (1 - fr) + Radix2Fft.Dot(_taps, _line.AsSpan(i + 1, n)) * fr);
            }
            _t = t - count;
            Array.Copy(_line, count, _line, 0, n);
            return res;
        }

        private float[] Up(float[] x, int count)
        {
            var res = new float[Outputs(count)];
            double t = _t;
            for (int o = 0; o < res.Length; o++, t += _step)
            {
                int i = (int)t;
                double fr = t - i;
                res[o] = Filter((float)((i == 0 ? _last : x[i - 1]) * (1 - fr) + x[i] * fr));
            }
            _t = t - count;
            if (count > 0) _last = x[count - 1];
            return res;
        }

        /// <summary>Campioni che escono da un blocco: si conta con lo stesso passo, così l'arrotondamento è lo stesso.</summary>
        private int Outputs(int count)
        {
            int k = 0;
            for (double t = _t; t < count; t += _step) k++;
            return k;
        }
    }
}
