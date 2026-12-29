// YA-CONTEST — banco della decodifica guidata dei nominativi (CallsignResolver): audio CW e RTTY sintetico con
// nominativi veri presi dal MASTER.SCP, decodificato dai decodificatori dell'applicazione; per ogni nominativo
// trasmesso si confronta il testo del decodificatore («grezzo») con la proposta del CallsignResolver.
// Un nominativo su cinque si toglie dal MASTER.SCP dato al resolver: sono le «stazioni nuove», che il resolver
// non deve rovinare. Il file è autonomo: lo usa YaBench («calls») e lo compila anche YaContest.Tests (prova rapida).
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using YaContest.Core.Data;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

namespace YaBench.Calls;

/// <summary>Uno scenario: modo, velocità (CW), SNR, canale (fading, QSB).</summary>
public sealed record CallScenario(string Name, bool Rtty, double Snr, double Wpm = 25, double Spread = 0, double DelayMs = 0,
                                  double QsbDb = 0, double QsbPeriod = 6, double Jitter = 0);

/// <summary>Conteggi di uno scenario (somma sui semi).</summary>
public sealed class CallStats
{
    public int Total, RawOk, ResOk, SpotOk, FalseFix, WrongFix, WrongSure, RawWrongValid;
    public int NewTotal, NewRawOk, NewResOk, NewFalseFix;
    public int Uncertain, OkUnsure, MultiTotal, MultiAnyRaw, MultiOk;
    public int Sent, PickRawOk, PickRawWrong, PickResOk, PickResWrong, PickResWrongSure;
    public void Add(CallStats o)
    {
        Total += o.Total; RawOk += o.RawOk; ResOk += o.ResOk; SpotOk += o.SpotOk; FalseFix += o.FalseFix; WrongFix += o.WrongFix;
        WrongSure += o.WrongSure; RawWrongValid += o.RawWrongValid; NewTotal += o.NewTotal; NewRawOk += o.NewRawOk;
        NewResOk += o.NewResOk; NewFalseFix += o.NewFalseFix; Uncertain += o.Uncertain; OkUnsure += o.OkUnsure; MultiTotal += o.MultiTotal; MultiAnyRaw += o.MultiAnyRaw; MultiOk += o.MultiOk;
        Sent += o.Sent; PickRawOk += o.PickRawOk; PickRawWrong += o.PickRawWrong; PickResOk += o.PickResOk; PickResWrong += o.PickResWrong; PickResWrongSure += o.PickResWrongSure;
    }
}

public static class CallBench
{
    public const int Fs = 12000;
    public const double Pitch = 600, Mark = 2125;

    public static readonly CallScenario[] CwScenarios =
    {
        new("CW 25 WPM +10 dB", false, 10),
        new("CW 25 WPM +6 dB", false, 6),
        new("CW 25 WPM +3 dB", false, 3),
        new("CW 25 WPM +1 dB", false, 1),
        new("CW 25 WPM 0 dB", false, 0),
        new("CW 25 WPM -1 dB", false, -1),
        new("CW 28 WPM QSB 10 dB/5 s +10", false, 10, 28, QsbDb: 10, QsbPeriod: 5),
        new("CW 28 WPM Rayleigh 0,3 Hz +6", false, 6, 28, Spread: 0.3),
        new("CW 28 WPM flutter 10 Hz +10", false, 10, 28, Spread: 10, DelayMs: 0.5),
        new("CW 22 WPM jitter 15% +6", false, 6, 22, Jitter: 0.15),
    };

    public static readonly CallScenario[] RttyScenarios =
    {
        new("RTTY awgn -6 dB", true, -6),
        new("RTTY awgn -9 dB", true, -9),
        new("RTTY awgn -11 dB", true, -11),
        new("RTTY awgn -12 dB", true, -12),
        new("RTTY awgn -13 dB", true, -13),
        new("RTTY flutter 10 Hz +10 dB", true, 10, Spread: 10, DelayMs: 0.5),
        new("RTTY CCIR poor +6 dB", true, 6, Spread: 1, DelayMs: 2),
        new("RTTY QSB 20 dB/8 s +3 dB", true, 3, QsbDb: 20, QsbPeriod: 8),
    };

    // ------------------------------------------------------------------ MASTER.SCP vero

    static string[]? _pool;
    static ScpDatabase? _full;
    static readonly object _lock = new();

    /// <summary>data/db/MASTER.SCP del repository (cercato risalendo dalla cartella del programma o da quella corrente).</summary>
    public static string FindScp()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            for (var d = new DirectoryInfo(start); d != null; d = d.Parent)
            {
                var p = Path.Combine(d.FullName, "data", "db", "MASTER.SCP");
                if (File.Exists(p)) return p;
            }
        throw new FileNotFoundException("data/db/MASTER.SCP non trovato");
    }

    static (string[] Pool, ScpDatabase Full) Load()
    {
        lock (_lock)
        {
            if (_pool != null) return (_pool, _full!);
            var db = ScpDatabase.FromFile(FindScp());
            var r = new CallsignResolver();
            // nominativi «normali» (niente /P, niente forme strane): quelli che si sentono chiamare in un contest
            _pool = db.Calls.Where(c => !c.Contains('/') && r.IsCallFormat(c)).OrderBy(c => c, StringComparer.Ordinal).ToArray();
            _full = db;
            return (_pool, db);
        }
    }

    // ------------------------------------------------------------------ testo

    /// <summary>Passaggi con nominativi nuovi a ogni passaggio (come girando la banda); restituisce anche i nominativi.</summary>
    static List<string> Overs(Random r, string[] pool, bool rtty, int n)
    {
        var o = new List<string>();
        int serial = r.Next(1, 900);
        for (int i = 0; o.Count < n; i++)
        {
            string c = pool[r.Next(pool.Length)];
            if (rtty)
                o.Add((i % 3) switch
                {
                    0 => $"CQ TEST {c} {c} CQ",
                    1 => $"{c} 599 {serial:000} {serial++:000} {c}",
                    _ => $"TU {c} TEST",
                });
            else
                o.Add((i % 3) switch
                {
                    0 => $"CQ TEST {c} {c} TEST",
                    1 => $"{c} {c}",
                    _ => $"{c} 5NN {serial++:000}",
                });
        }
        return o;
    }

    // ------------------------------------------------------------------ canale

    static double Gauss(Random r)
    {
        double u1 = 1 - r.NextDouble(), u2 = r.NextDouble();
        return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
    }

    /// <summary>Fading di Watterson (spettro Doppler gaussiano, spread = 2σ), potenza media 1.</summary>
    sealed class Fader
    {
        readonly double[] _f, _ph;
        public Fader(Random r, double spreadHz, int m = 24)
        {
            _f = new double[m]; _ph = new double[m];
            for (int i = 0; i < m; i++) { _f[i] = Gauss(r) * spreadHz / 2; _ph[i] = r.NextDouble() * 2 * Math.PI; }
        }
        public (double re, double im) At(double t)
        {
            double re = 0, im = 0;
            for (int i = 0; i < _f.Length; i++) { double a = 2 * Math.PI * _f[i] * t + _ph[i]; re += Math.Cos(a); im += Math.Sin(a); }
            double g = 1 / Math.Sqrt(_f.Length);
            return (re * g, im * g);
        }
    }

    /// <summary>Segnale analitico → canale (fading a 1 o 2 cammini, QSB sinusoidale) → parte reale.</summary>
    static float[] Channel(double[] re, double[] im, Random r, CallScenario sc)
    {
        int n = re.Length;
        var y = new float[n];
        Fader? f1 = sc.Spread > 0 ? new Fader(r, sc.Spread) : null;
        Fader? f2 = sc.Spread > 0 && sc.DelayMs > 0 ? new Fader(r, sc.Spread) : null;
        int d = (int)Math.Round(sc.DelayMs * Fs / 1000);
        double qPh = r.NextDouble() * 2 * Math.PI;
        int step = Fs / 500;
        (double, double) a1 = (1, 0), a2 = (0, 0), b1 = (1, 0), b2 = (0, 0);
        double s = f2 != null ? Math.Sqrt(0.5) : 1;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / Fs;
            if (f1 != null && i % step == 0)
            {
                a1 = f1.At(t); b1 = f1.At(t + (double)step / Fs);
                if (f2 != null) { a2 = f2.At(t); b2 = f2.At(t + (double)step / Fs); }
            }
            double u = (double)(i % step) / step;
            double t1r = 1, t1i = 0, t2r = 0, t2i = 0;
            if (f1 != null)
            {
                t1r = s * (a1.Item1 + (b1.Item1 - a1.Item1) * u); t1i = s * (a1.Item2 + (b1.Item2 - a1.Item2) * u);
                if (f2 != null) { t2r = s * (a2.Item1 + (b2.Item1 - a2.Item1) * u); t2i = s * (a2.Item2 + (b2.Item2 - a2.Item2) * u); }
            }
            double vr = t1r * re[i] - t1i * im[i];
            if (f2 != null && i >= d) vr += t2r * re[i - d] - t2i * im[i - d];
            if (sc.QsbDb > 0) vr *= Math.Pow(10, -sc.QsbDb / 20 * (0.5 - 0.5 * Math.Cos(2 * Math.PI * t / sc.QsbPeriod + qPh)));
            y[i] = (float)vr;
        }
        return y;
    }

    // ------------------------------------------------------------------ CW

    static float[] RenderCw(List<string> overs, CallScenario sc, Random r)
    {
        double unit = 1.2 / sc.Wpm;
        double sec = overs.Sum(o => o.Length * 10 * unit * 1.3 + 2.0) + 3;
        int total = (int)(sec * Fs);
        var env = new float[total];
        int pos = (int)(1.5 * Fs), ramp = (int)(0.004 * Fs);
        double J() => Math.Max(0.4, 1 + sc.Jitter * Gauss(r));
        foreach (var over in overs)
        {
            foreach (var word in over.Split(' '))
            {
                foreach (char ch in word)
                {
                    if (!MorseCode.Encode.TryGetValue(ch, out var sym)) continue;
                    foreach (char e in sym)
                    {
                        int on = (int)((e == '-' ? 3 : 1) * unit * J() * Fs);
                        for (int i = 0; i < on && pos < total; i++, pos++) env[pos] = (float)Math.Clamp(Math.Min((double)i / ramp, (double)(on - i) / ramp), 0, 1);
                        pos += (int)(unit * J() * Fs);
                    }
                    pos += (int)(2 * unit * J() * Fs);
                }
                pos += (int)(4 * unit * Fs);
            }
            pos += (int)((0.6 + r.NextDouble()) * Fs);
            if (pos >= total) break;
        }
        double amp = 0.2, ph = 0;
        var re = new double[total]; var im = new double[total];
        for (int i = 0; i < total; i++)
        {
            ph += 2 * Math.PI * Pitch / Fs; if (ph > Math.PI) ph -= 2 * Math.PI;
            re[i] = amp * env[i] * Math.Cos(ph); im[i] = amp * env[i] * Math.Sin(ph);
        }
        var y = Channel(re, im, r, sc);
        // SNR: potenza del tono sul rumore in 500 Hz (convenzione degli skimmer CW, come YaBench cw)
        double sigma = Math.Sqrt(amp * amp / 2 / Math.Pow(10, sc.Snr / 10) * (Fs / 2.0) / 500);
        for (int i = 0; i < y.Length; i++) y[i] += (float)(sigma * Gauss(r));
        return y;
    }

    static string DecodeCw(float[] x, bool deep)
    {
        using var dec = new CwAudioDecoder(Pitch);
        if (deep) dec.UseDeep = true;
        var sb = new StringBuilder();
        int block = Fs / 50;
        var buf = new float[block];
        for (int p = 0, k = 0; p < x.Length; p += block, k++)
        {
            int n = Math.Min(block, x.Length - p);
            Array.Copy(x, p, buf, 0, n);
            dec.Feed(buf, n, Fs);
            if (k % 5 == 0) sb.Append(dec.Poll());
        }
        if (deep) dec.FinishInput();
        sb.Append(dec.Poll());
        return sb.ToString();
    }

    // ------------------------------------------------------------------ RTTY

    static float[] RenderRtty(List<string> overs, CallScenario sc, Random r)
    {
        double baud = 45.45, shift = 170, bitS = 1 / baud, centre = Mark + 85;
        double sec = overs.Sum(o => (o.Length + 8) * 7.5 / baud * 1.2 + 0.2 + 2.5) + 3;
        int total = (int)(sec * Fs);
        var re = new double[total]; var im = new double[total];
        double amp = 0.1, ph = 0;
        int pos = (int)(1.5 * Fs), ramp = (int)(0.004 * Fs);
        foreach (var over in overs)
        {
            var codes = RttyEngine.BaudotCodes("\r\n" + over + "\r\n", TxUsos.On);
            var bits = new List<(bool mark, double dur)> { (true, 0.15) };
            foreach (var c in codes)
            {
                bits.Add((false, bitS));
                for (int b = 0; b < 5; b++) bits.Add((((c >> b) & 1) != 0, bitS));
                bits.Add((true, 1.5 * bitS));
            }
            bits.Add((true, 0.05));
            double acc = 0; int start = pos; int len = (int)(bits.Sum(b => b.dur) * Fs);
            foreach (var (mark, dur) in bits)
            {
                acc += dur * Fs;
                int end = (int)Math.Round(acc) + start;
                for (; pos < end && pos < total; pos++)
                {
                    double f = centre + (mark ? -shift / 2 : shift / 2);
                    ph += 2 * Math.PI * f / Fs; if (ph > Math.PI) ph -= 2 * Math.PI;
                    int k = pos - start;
                    double env = Math.Max(0, Math.Min(1, Math.Min((double)k / ramp, (double)(len - k) / ramp)));
                    re[pos] = amp * env * Math.Cos(ph); im[pos] = amp * env * Math.Sin(ph);
                }
            }
            pos += (int)((0.8 + r.NextDouble() * 1.7) * Fs);
            if (pos >= total) break;
        }
        var y = Channel(re, im, r, sc);
        // SNR: potenza del segnale sul rumore in 3 kHz (convenzione di IonoTTY, come YaBench rtty)
        double sigma = Math.Sqrt(amp * amp / 2 / Math.Pow(10, sc.Snr / 10) * (Fs / 2.0) / 3000);
        for (int i = 0; i < y.Length; i++) y[i] += (float)(sigma * Gauss(r));
        return y;
    }

    /// <summary>Testo dei decoder A e C (quello mostrato dall'applicazione: C se la rete gira) con la confidenza per carattere.</summary>
    static (string A, string C, float[] ConfC) DecodeRtty(float[] x)
    {
        var a = new StringBuilder(); var c = new StringBuilder(); var conf = new List<float>();
        using var e = new RttyEngine(Fs, Mark, Mark + 170, 45.45, RttyDecoders.A | RttyDecoders.C,
                                     RttyFlags.Afc | RttyFlags.UnshiftOnSpace | RttyFlags.RcFilter | RttyFlags.DeepInline);
        var buf = new RttyChar[4096];
        void Drain()
        {
            int n;
            while ((n = e.ReadChars(buf)) > 0)
                for (int i = 0; i < n; i++)
                {
                    if (buf[i].Decoder == RttyDecoderId.A) a.Append(buf[i].Ch);
                    else if (buf[i].Decoder == RttyDecoderId.C) { c.Append(buf[i].Ch); conf.Add(buf[i].Confidence); }
                }
        }
        int block = Fs / 10;
        for (int p = 0; p < x.Length; p += block) { e.Process(x.AsSpan(p, Math.Min(block, x.Length - p))); Drain(); }
        e.Flush(); Drain();
        return (a.ToString(), c.ToString(), conf.ToArray());
    }

    // ------------------------------------------------------------------ allineamento riferimento ↔ copia

    /// <summary>Testo normalizzato (maiuscole, spazi compressi) e, per ogni carattere, l'indice nel testo originale.</summary>
    static (string Text, int[] Map) Normalize(string s)
    {
        var sb = new StringBuilder(); var map = new List<int>();
        bool space = true;
        for (int i = 0; i < s.Length; i++)
        {
            char ch = char.ToUpperInvariant(s[i]);
            if (char.IsWhiteSpace(ch) || ch is '\0') { if (!space) { sb.Append(' '); map.Add(i); space = true; } continue; }
            sb.Append(ch); map.Add(i); space = false;
        }
        if (sb.Length > 0 && sb[^1] == ' ') { sb.Length--; map.RemoveAt(map.Count - 1); }
        return (sb.ToString(), map.ToArray());
    }

    /// <summary>Per ogni carattere del riferimento, il carattere della copia allineato (−1 = perso), distanza di edit.</summary>
    static int[] Align(string re, string co)
    {
        int n = re.Length, m = co.Length;
        var d = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) d[i, 0] = i;
        for (int j = 0; j <= m; j++) d[0, j] = j;
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (re[i - 1] == co[j - 1] ? 0 : 1));
        var map = new int[n];
        Array.Fill(map, -1);
        for (int i = n, j = m; i > 0 || j > 0;)
        {
            if (i > 0 && j > 0 && d[i, j] == d[i - 1, j - 1] + (re[i - 1] == co[j - 1] ? 0 : 1)) { map[i - 1] = j - 1; i--; j--; }
            else if (i > 0 && d[i, j] == d[i - 1, j] + 1) i--;
            else j--;
        }
        return map;
    }

    /// <summary>
    /// Per ogni nominativo trasmesso (posizione nel riferimento normalizzato), il «gettone» decodificato: le parole della
    /// copia toccate dall'allineamento, unite senza spazi (come CwCallPicker unisce «W3R J»), con la confidenza per carattere.
    /// </summary>
    static List<(string Call, string Token, float[]? Conf, int Over)> Tokens(List<string> overs, string copy, IReadOnlyList<float>? conf)
    {
        var (re, _) = Normalize(string.Join(" ", overs));
        // parola del riferimento → passaggio
        var overOf = new List<int>();
        for (int k = 0; k < overs.Count; k++) foreach (var _ in Normalize(overs[k]).Text.Split(' ')) overOf.Add(k);
        int wi = 0;
        var (co, coMap) = Normalize(copy);
        var map = Align(re, co);
        var res = new List<(string, string, float[]?, int)>();
        var r = new CallsignResolver();
        int a = 0;
        while (a < re.Length)
        {
            int b = re.IndexOf(' ', a); if (b < 0) b = re.Length;
            var word = re[a..b];
            if (word.Length >= 3 && word.Any(char.IsDigit) && word.Any(char.IsLetter) && r.IsCallFormat(word))
            {
                int lo = int.MaxValue, hi = -1;
                for (int i = a; i < b; i++) if (map[i] >= 0) { lo = Math.Min(lo, map[i]); hi = Math.Max(hi, map[i]); }
                if (hi < 0) res.Add((word, "", null, overOf[wi]));
                else
                {
                    while (lo > 0 && co[lo - 1] != ' ') lo--;
                    while (hi + 1 < co.Length && co[hi + 1] != ' ') hi++;
                    var tok = new StringBuilder(); var tc = new List<float>();
                    for (int k = lo; k <= hi; k++)
                    {
                        if (co[k] == ' ') continue;
                        tok.Append(co[k]);
                        if (conf != null) tc.Add(coMap[k] < conf.Count ? conf[coMap[k]] : 1f);
                    }
                    // un gettone lunghissimo (parole incollate) resta com'è: il resolver lo scarta
                    res.Add((word, tok.ToString(), conf != null ? tc.ToArray() : null, overOf[wi]));
                }
            }
            a = b + 1; wi++;
        }
        return res;
    }

    // ------------------------------------------------------------------ prova di un file

    /// <summary>Resolver con il MASTER.SCP senza le «stazioni nuove» (e, a parte, con la band map).</summary>
    sealed class Setup
    {
        public CallsignResolver Res = null!, Spots = null!;
        public HashSet<string> NewCalls = null!;
    }

    /// <summary>
    /// MASTER.SCP del seme: tutti i nominativi tranne un 20 % di quelli che il banco trasmetterà (le stazioni nuove).
    /// I nominativi trasmessi si scelgono da un generatore che dipende solo dal seme e dallo scenario.
    /// </summary>
    static Setup MakeSetup(List<string> sentCalls, int seed, Random r, Action<CallsignResolver>? tune)
    {
        var (_, full) = Load();
        var removed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var c in sentCalls.Distinct()) if (r.NextDouble() < 0.2) removed.Add(c);
        var db = new ScpDatabase();
        db.AddRange(full.Calls.Where(c => !removed.Contains(c)));
        var res = new CallsignResolver { Scp = db };
        tune?.Invoke(res);
        // band map: metà dei nominativi trasmessi (anche nuovi) più 300 nominativi a caso, come un cluster affollato
        var (pool, _) = Load();
        var spots = new HashSet<string>(StringComparer.Ordinal);
        foreach (var c in sentCalls.Distinct()) if (r.NextDouble() < 0.5) spots.Add(c);
        for (int i = 0; i < 300; i++) spots.Add(pool[r.Next(pool.Length)]);
        var resSp = new CallsignResolver { Scp = db, SpotCalls = spots };
        tune?.Invoke(resSp);
        return new Setup { Res = res, Spots = resSp, NewCalls = removed };
    }

    static CallStats Score(List<(string Call, string Token, float[]? Conf, int Over)> toks, Setup s, ConfusionMode mode, bool useConf, List<string>? log)
    {
        var st = new CallStats();
        foreach (var (call, tok, conf, over) in toks)
        {
            // le copie dello stesso nominativo nello stesso passaggio (come la finestra di CwCallPicker)
            var group = toks.Where(t => t.Over == over && t.Call == call && t.Token.Length > 0).ToList();
            if (group.Count >= 2)
            {
                var rm = s.Res.Resolve(group.Select(t => t.Token).ToList(), mode, useConf ? group.Select(t => (IReadOnlyList<float>?)t.Conf).ToList() : null);
                st.MultiTotal++;
                if (group.Any(t => t.Token == call)) st.MultiAnyRaw++;
                if (rm.Call == call && rm.Source != "") st.MultiOk++;
                else if (log != null && group.Any(t => t.Token == call)) log.Add($"MULTI {call}: {string.Join(",", group.Select(t => t.Token))} → {rm.Call} {rm.Confidence:0.00} {rm.Source} alt {string.Join(" ", rm.Alternatives.Select(x => x.Call + ":" + x.Probability.ToString("0.00")))}");
            }
            st.Total++;
            bool isNew = s.NewCalls.Contains(call);
            if (isNew) st.NewTotal++;
            bool raw = tok == call;
            var r = tok.Length == 0 ? null : s.Res.Resolve(tok, mode, useConf ? conf : null);
            var rs = tok.Length == 0 ? null : s.Spots.Resolve(tok, mode, useConf ? conf : null);
            bool ok = r != null && r.Call == call && r.Source != "";
            bool okSp = rs != null && rs.Call == call && rs.Source != "";
            if (raw) st.RawOk++;
            if (ok) st.ResOk++;
            if (okSp) st.SpotOk++;
            if (raw && !ok) st.FalseFix++;
            if (r != null && r.Changed && r.Call != call) st.WrongFix++;
            if (r != null && r.Source != "" && r.Call != call && !r.Uncertain) st.WrongSure++;
            if (r != null && r.Uncertain) st.Uncertain++;
            if (ok && r!.Uncertain && !isNew) st.OkUnsure++;
            if (!raw && tok.Length > 0 && new CallsignResolver().IsCallFormat(tok)) st.RawWrongValid++;
            if (isNew) { if (raw) st.NewRawOk++; if (ok) st.NewResOk++; if (raw && !ok) st.NewFalseFix++; }
            if (log != null && (!ok || !raw) && log.Count < 400) log.Add($"{call,-10} letto {tok,-14} → {r?.Call ?? "",-10} {r?.Confidence:0.00} {r?.Source}{(isNew ? " [nuovo]" : "")} alt {string.Join(" ", r?.Alternatives.Select(x => x.Call + ":" + x.Probability.ToString("0.00")) ?? Array.Empty<string>())}");
        }
        return st;
    }

    /// <summary>
    /// Come l'applicazione: il testo decodificato passa a CwCallPicker (nominativi dopo CQ/TEST o ripetuti), senza e con
    /// la decodifica guidata; si contano i nominativi trasmessi trovati giusti e quelli proposti sbagliati.
    /// </summary>
    static void Pick(CallStats st, string copy, HashSet<string> sent, Setup s, ConfusionMode mode)
    {
        st.Sent += sent.Count;
        var raw = new CwCallPicker { Known = c => s.Res.Scp!.Contains(c) };
        var res = new CwCallPicker { Known = c => s.Res.Scp!.Contains(c), Resolve = c => s.Res.Resolve(c, mode) };
        var text = copy.Replace('\r', ' ').Replace('\n', ' ');
        // a blocchi, come arriva il testo
        var a = new List<PickedCall>(); var b = new List<PickedCall>();
        for (int i = 0; i < text.Length; i += 16) { var part = text.Substring(i, Math.Min(16, text.Length - i)); a.AddRange(raw.AddText(part)); b.AddRange(res.AddText(part)); }
        a.AddRange(raw.AddText(" ")); b.AddRange(res.AddText(" "));
        st.PickRawOk += a.Select(p => p.Call).Distinct().Count(sent.Contains);
        st.PickRawWrong += a.Select(p => p.Call).Distinct().Count(c => !sent.Contains(c));
        st.PickResOk += b.Select(p => p.Call).Distinct().Count(sent.Contains);
        st.PickResWrong += b.Select(p => p.Call).Distinct().Count(c => !sent.Contains(c));
        if (Environment.GetEnvironmentVariable("YABENCH_PICKLOG") == "1")
            foreach (var p in b.Where(p => !sent.Contains(p.Call))) Console.Error.WriteLine($"PICK {p.Call} letto «{p.Decoded}» {p.Why} n={p.Count} {p.Confidence:0.00}{(p.Uncertain ? " ?" : "")} | trasmessi: {string.Join(" ", sent.Where(x => x.Length > 0 && (x.Contains(p.Call) || p.Call.Contains(x) || x[^2..] == p.Call[^Math.Min(2, p.Call.Length)..])))}");
        st.PickResWrongSure += b.Where(p => !sent.Contains(p.Call) && !p.Uncertain).Select(p => p.Call).Distinct().Count();
    }

    /// <summary>Un file (scenario + seme): restituisce i conteggi per decoder («CW», «DeepCW», «RTTY C», «RTTY A»).</summary>
    public static Dictionary<string, CallStats> RunOne(CallScenario sc, int seed, bool deepCw, Action<CallsignResolver>? tune = null,
                                                       List<string>? log = null, bool rttyA = true)
    {
        var (pool, _) = Load();
        var r = new Random(seed * 7919 + sc.Name.Length * 131 + (int)(sc.Snr * 10));
        var overs = Overs(r, pool, sc.Rtty, sc.Rtty ? 12 : 12);
        string reference = string.Join(" ", overs);
        var sent = Normalize(reference).Text.Split(' ').Where(w => w.Any(char.IsDigit) && w.Any(char.IsLetter) && w.Length >= 3 && new CallsignResolver().IsCallFormat(w)).ToList();
        var setup = MakeSetup(sent, seed, new Random(seed * 31 + 7), tune);
        var res = new Dictionary<string, CallStats>();
        if (!sc.Rtty)
        {
            var x = RenderCw(overs, sc, r);
            var copyCw = DecodeCw(x, false);
            res["CW"] = Score(Tokens(overs, copyCw, null), setup, ConfusionMode.CW, false, log);
            Pick(res["CW"], copyCw, sent.ToHashSet(), setup, ConfusionMode.CW);
            if (deepCw && CwAudioDecoder.DeepAvailable)
            {
                var copyDeep = DecodeCw(x, true);
                if (Environment.GetEnvironmentVariable("YABENCH_PICKLOG") == "1") Console.Error.WriteLine($"DEEP rif: {reference}\nDEEP copia: {Normalize(copyDeep).Text}");
                res["DeepCW"] = Score(Tokens(overs, copyDeep, null), setup, ConfusionMode.CW, false, null);
                Pick(res["DeepCW"], copyDeep, sent.ToHashSet(), setup, ConfusionMode.CW);
            }
        }
        else
        {
            // YABENCH_CACHE=cartella: il testo decodificato si salva e si riusa (taratura del resolver senza ridecodificare)
            var cacheDir = Environment.GetEnvironmentVariable("YABENCH_CACHE");
            string? cacheFile = cacheDir is { Length: > 0 } ? Path.Combine(cacheDir, $"{string.Concat(sc.Name.Where(char.IsLetterOrDigit))}_{seed}.json") : null;
            string a, c; float[] conf;
            if (cacheFile != null && File.Exists(cacheFile))
            {
                var j = System.Text.Json.JsonSerializer.Deserialize<string[]>(File.ReadAllText(cacheFile))!;
                a = j[0]; c = j[1]; conf = j[2].Split(',', StringSplitOptions.RemoveEmptyEntries).Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            }
            else
            {
                var x = RenderRtty(overs, sc, r);
                (a, c, conf) = DecodeRtty(x);
                if (cacheFile != null)
                {
                    Directory.CreateDirectory(cacheDir!);
                    File.WriteAllText(cacheFile, System.Text.Json.JsonSerializer.Serialize(new[] { a, c, string.Join(",", conf.Select(v => v.ToString("R", CultureInfo.InvariantCulture))) }));
                }
            }
            res["RTTY C"] = Score(Tokens(overs, c, null), setup, ConfusionMode.RTTY, false, log);
            Pick(res["RTTY C"], c, sent.ToHashSet(), setup, ConfusionMode.RTTY);
            res["RTTY C+conf"] = Score(Tokens(overs, c, conf), setup, ConfusionMode.RTTY, true, null);
            if (rttyA) { res["RTTY A"] = Score(Tokens(overs, a, null), setup, ConfusionMode.RTTY, false, null); Pick(res["RTTY A"], a, sent.ToHashSet(), setup, ConfusionMode.RTTY); }
        }
        return res;
    }

    // ------------------------------------------------------------------ tabella

    static string Pct(int a, int b) => b == 0 ? "—" : (100.0 * a / b).ToString("0.0", CultureInfo.GetCultureInfo("it-IT"));

    /// <summary>
    /// Prova senza audio (taratura): (a) stazioni nuove decodificate giuste, tolte dal MASTER.SCP: quante il resolver
    /// cambia; (b) nominativi dell'elenco con un errore tipico del modo: quanti ne ripara.
    /// </summary>
    public static void Offline(int n, Action<CallsignResolver>? tune)
    {
        var (pool, full) = Load();
        var r = new Random(4711);
        foreach (var mode in new[] { ConfusionMode.CW, ConfusionMode.RTTY })
        {
            int newChanged = 0, newUnsure = 0, fixedOk = 0, fixedWrong = 0, broken = 0;
            var res = new CallsignResolver { Scp = full };
            tune?.Invoke(res);
            // (a) nuove: un resolver con il MASTER.SCP senza 300 nominativi alla volta
            var removed = Enumerable.Range(0, n).Select(_ => pool[r.Next(pool.Length)]).Distinct().ToList();
            var db = new ScpDatabase(); var rem = removed.ToHashSet();
            db.AddRange(full.Calls.Where(c => !rem.Contains(c)));
            var resNew = new CallsignResolver { Scp = db };
            tune?.Invoke(resNew);
            foreach (var c in removed)
            {
                var x = resNew.Resolve(c, mode);
                if (x.Call != c) newChanged++;
                if (x.Uncertain) newUnsure++;
            }
            // (b) un errore tipico
            for (int i = 0; i < n; i++)
            {
                var c = pool[r.Next(pool.Length)];
                var bad = Corrupt(c, mode, r);
                if (bad == c) continue;
                broken++;
                var x = res.Resolve(bad, mode);
                if (x.Call == c) fixedOk++; else if (x.Changed) fixedWrong++;
            }
            Console.WriteLine($"{mode}: nuove cambiate {newChanged}/{removed.Count} ({100.0 * newChanged / removed.Count:0.0} %), con «?» {newUnsure}; " +
                              $"un errore: riparati {fixedOk}/{broken} ({100.0 * fixedOk / broken:0.0} %), cambiati in un altro {fixedWrong}");
        }
    }

    /// <summary>Un errore tipico: CW punto/linea scambiato o in più/in meno, carattere spezzato; RTTY cambio perso o un bit.</summary>
    static string Corrupt(string c, ConfusionMode mode, Random r)
    {
        int i = r.Next(c.Length);
        if (mode == ConfusionMode.CW)
        {
            var m = Confusion.MorseOf(c[i]);
            if (m == null) return c;
            int k = r.Next(m.Length);
            string m2 = r.Next(3) switch
            {
                0 => m[..k] + (m[k] == '.' ? '-' : '.') + m[(k + 1)..],
                1 => m.Remove(k, 1),
                _ => m.Insert(k, r.Next(2) == 0 ? "." : "-"),
            };
            var ch = MorseCode.Encode.FirstOrDefault(kv => kv.Value == m2).Key;
            if (ch == default) return c;
            return c[..i] + ch + c[(i + 1)..];
        }
        int code = Confusion.Code(c[i]);
        if (code < 0) return c;
        // stesso codice nell'altro registro (cambio lettere/cifre perso) oppure un bit sbagliato
        const string ltrs = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\0MXV\0", figs = "\03\n- '87\r$4',!:(5\")2#6019?&\0./;\0";
        int nc = r.Next(2) == 0 ? code : code ^ (1 << r.Next(5));
        char o = char.IsDigit(c[i]) == (nc == code) ? ltrs[nc] : figs[nc];
        if (o is '\0' or '\n' or '\r' or ' ') return c;
        return c[..i] + o + c[(i + 1)..];
    }

    /// <summary>Somma dei conteggi di uno scenario su più semi, per decoder (prova rapida in YaContest.Tests).</summary>
    public static Dictionary<string, CallStats> RunMany(CallScenario sc, IEnumerable<int> seeds)
    {
        var tot = new Dictionary<string, CallStats>();
        foreach (var seed in seeds)
            foreach (var (k, v) in RunOne(sc, seed, false, null, null, rttyA: false))
            {
                if (!tot.TryGetValue(k, out var t)) tot[k] = t = new CallStats();
                t.Add(v);
            }
        return tot;
    }

    /// <summary>Banco completo (YaBench «calls»): tabella Markdown su stdout.</summary>
    public static void Run(string[] args)
    {
        int seeds = 6, threads = Environment.ProcessorCount;
        bool cw = true, rtty = true, deep = false, verbose = false, offline = false;
        string? only = null;
        var tune = new List<Action<CallsignResolver>>();
        for (int i = 0; i < args.Length; i++)
        {
            string Next() => args[++i];
            switch (args[i])
            {
                case "calls": break;
                case "--cw": rtty = false; break;
                case "--rtty": cw = false; break;
                case "--deep": deep = true; break;
                case "--seeds": seeds = int.Parse(Next()); break;
                case "--threads": threads = int.Parse(Next()); break;
                case "--only": only = Next(); break;
                case "-v": verbose = true; break;
                case "--offline": offline = true; break;
                case "--set":
                {
                    // --set NomeParametro=valore (proprietà numeriche del CallsignResolver, per la taratura)
                    var kv = Next().Split('=');
                    var prop = typeof(CallsignResolver).GetProperty(kv[0]) ?? throw new ArgumentException("parametro sconosciuto: " + kv[0]);
                    double v = double.Parse(kv[1], CultureInfo.InvariantCulture);
                    tune.Add(x => prop.SetValue(x, v));
                    break;
                }
                default: throw new ArgumentException("argomento sconosciuto: " + args[i]);
            }
        }
        Action<CallsignResolver>? tuneAll = tune.Count == 0 ? null : x => { foreach (var t in tune) t(x); };
        if (offline) { Offline(1500, tuneAll); return; }
        var scen = (cw ? CwScenarios : Array.Empty<CallScenario>()).Concat(rtty ? RttyScenarios : Array.Empty<CallScenario>())
            .Where(s => only == null || s.Name.Contains(only, StringComparison.OrdinalIgnoreCase)).ToArray();
        Load();
        var jobs = scen.SelectMany(s => Enumerable.Range(1, seeds).Select(seed => (s, seed))).ToArray();
        var all = new ConcurrentBag<(string Scen, string Dec, CallStats St)>();
        var logs = new ConcurrentBag<string>();
        // il decoder C di yartty fa un'inferenza alla volta per processo: il RTTY gira comunque in parallelo (lock globale)
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = threads }, j =>
        {
            var lg = verbose && j.seed == 1 ? new List<string>() : null;
            foreach (var (dec, st) in RunOne(j.s, j.seed, deep, tuneAll, lg)) all.Add((j.s.Name, dec, st));
            if (lg != null) logs.Add($"[{j.s.Name}]\n  " + string.Join("\n  ", lg));
        });
        if (verbose) foreach (var l in logs) Console.Error.WriteLine(l);
        Console.WriteLine();
        Console.WriteLine($"## Decodifica guidata dei nominativi — {seeds} semi per scenario, MASTER.SCP vero ({Load().Pool.Length} nominativi), 20 % dei trasmessi tolti dalla lista");
        Console.WriteLine();
        Console.WriteLine("| scenario | decoder | nominativi | grezzo % | resolver % | + band map % | corretti sbagliando (falsi) | cambiati in un altro | errati senza «?» | giusti con «?» (non nuovi) | nuovi: grezzo → resolver % | 2 copie: una giusta → resolver % |");
        Console.WriteLine("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|");
        foreach (var g in all.GroupBy(x => (x.Scen, x.Dec)).OrderBy(g => Array.FindIndex(scen, s => s.Name == g.Key.Scen)).ThenBy(g => g.Key.Dec))
        {
            var s = new CallStats();
            foreach (var x in g) s.Add(x.St);
            Console.WriteLine($"| {g.Key.Scen} | {g.Key.Dec} | {s.Total} | {Pct(s.RawOk, s.Total)} | {Pct(s.ResOk, s.Total)} | {Pct(s.SpotOk, s.Total)} | " +
                              $"{s.FalseFix} ({Pct(s.FalseFix, s.RawOk)} %) | {s.WrongFix} | {s.WrongSure} | {s.OkUnsure} | {Pct(s.NewRawOk, s.NewTotal)} → {Pct(s.NewResOk, s.NewTotal)} ({s.NewTotal}) | {Pct(s.MultiAnyRaw, s.MultiTotal)} → {Pct(s.MultiOk, s.MultiTotal)} |");
        }
        foreach (var g in all.GroupBy(x => x.Dec).OrderBy(g => g.Key))
        {
            var s = new CallStats();
            foreach (var x in g) s.Add(x.St);
            Console.WriteLine($"| **totale** | **{g.Key}** | {s.Total} | **{Pct(s.RawOk, s.Total)}** | **{Pct(s.ResOk, s.Total)}** | **{Pct(s.SpotOk, s.Total)}** | " +
                              $"{s.FalseFix} ({Pct(s.FalseFix, s.RawOk)} %) | {s.WrongFix} | {s.WrongSure} | {s.OkUnsure} | {Pct(s.NewRawOk, s.NewTotal)} → {Pct(s.NewResOk, s.NewTotal)} ({s.NewTotal}) | {Pct(s.MultiAnyRaw, s.MultiTotal)} → {Pct(s.MultiOk, s.MultiTotal)} |");
        }
        Console.WriteLine();
        Console.WriteLine("### Come nell'applicazione: CwCallPicker (nominativi dopo CQ/TEST/DE/QRZ o ripetuti) senza e con la decodifica guidata");
        Console.WriteLine();
        Console.WriteLine("| scenario | decoder | nominativi trasmessi | trovati senza | sbagliati senza | trovati con | sbagliati con | di cui senza «?» |");
        Console.WriteLine("|---|---|---:|---:|---:|---:|---:|---:|");
        foreach (var g in all.GroupBy(x => (x.Scen, x.Dec)).OrderBy(g => Array.FindIndex(scen, s => s.Name == g.Key.Scen)).ThenBy(g => g.Key.Dec))
        {
            var s = new CallStats();
            foreach (var x in g) s.Add(x.St);
            if (s.Sent == 0) continue;
            Console.WriteLine($"| {g.Key.Scen} | {g.Key.Dec} | {s.Sent} | {s.PickRawOk} | {s.PickRawWrong} | {s.PickResOk} | {s.PickResWrong} | {s.PickResWrongSure} |");
        }
        foreach (var g in all.GroupBy(x => x.Dec).OrderBy(g => g.Key))
        {
            var s = new CallStats();
            foreach (var x in g) s.Add(x.St);
            if (s.Sent == 0) continue;
            Console.WriteLine($"| **totale** | **{g.Key}** | {s.Sent} | **{s.PickRawOk}** | **{s.PickRawWrong}** | **{s.PickResOk}** | **{s.PickResWrong}** | {s.PickResWrongSure} |");
        }
    }
}
