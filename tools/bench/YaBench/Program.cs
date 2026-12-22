// YA-CONTEST — banco di prova riproducibile dei decodificatori in ricezione.
// RTTY: yartty (IonoTTY di OK2ZAW: decoder A e B; decoder C = DeepRTTY di e04).
// CW: CwAudioDecoder (CWKey di IZ0JNY).
// Segnali sintetici con testo da contest (CQ, scambi, QTC), rumore, QSB, fading di Watterson,
// scostamento e deriva di frequenza, QRM; CW da 15 a 40 WPM con deriva di velocità e jitter.
// Tutto è deterministico (semi fissi). Vedi tools/bench/README.md.
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Diagnostics;
using System.Globalization;
using System.Text;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// decodifica guidata dei nominativi (MASTER.SCP vero, CallsignResolver): vedi CallBench.cs
if (args.Length > 0 && args[0] == "calls")
{
    var swc = Stopwatch.StartNew();
    YaBench.Calls.CallBench.Run(args);
    Console.Error.WriteLine($"[bench] {swc.Elapsed.TotalSeconds:F0} s");
    return 0;
}

var opt = Options.Parse(args);
if (opt.Help) { Options.Usage(); return 0; }
var sw = Stopwatch.StartNew();
if (opt.Rtty) RttyBench.Run(opt);
if (opt.Cw) CwBench.Run(opt);
Console.Error.WriteLine($"[bench] {sw.Elapsed.TotalSeconds:F0} s");
return 0;

// ===================================================================== opzioni
sealed class Options
{
    public bool Rtty = true, Cw = true, Quick, Help;
    public int Seeds = 3;
    public int Threads = Environment.ProcessorCount;
    public string? Csv;
    public string? Only;                       // filtro sul nome dello scenario (sottostringa)
    // RTTY
    public RttyFlags RttyFlags = RttyFlags.Afc | RttyFlags.UnshiftOnSpace;   // come l'applicazione
    // CW (null = valore del codice)
    public double? WidthFactor, UnlockedWidth, Threshold, Search, MinSnr, UnlockPause;
    public bool NoTrack, Verbose;
    public bool RttyScp;                       // decoder C con una lista di nominativi (MASTER.SCP sintetico)
    public bool RttyAb;                        // solo i decoder A e B (C non cambia ed è il più lento)

    public static Options Parse(string[] a)
    {
        var o = new Options();
        for (int i = 0; i < a.Length; i++)
        {
            string s = a[i];
            string Next() => i + 1 < a.Length ? a[++i] : throw new ArgumentException("manca il valore di " + s);
            switch (s)
            {
                case "rtty": o.Rtty = true; o.Cw = false; break;
                case "cw": o.Cw = true; o.Rtty = false; break;
                case "all": o.Rtty = o.Cw = true; break;
                case "--quick": o.Quick = true; o.Seeds = 1; break;
                case "--seeds": o.Seeds = int.Parse(Next()); break;
                case "--threads": o.Threads = int.Parse(Next()); break;
                case "--csv": o.Csv = Next(); break;
                case "--only": o.Only = Next(); break;
                case "--rtty-ab": o.RttyAb = true; break;
                case "--rtty-flags":
                    o.RttyFlags = RttyFlags.None;
                    foreach (var f in Next().Split(',', StringSplitOptions.RemoveEmptyEntries))
                        o.RttyFlags |= f.ToLowerInvariant() switch
                        {
                            "afc" => RttyFlags.Afc, "uos" => RttyFlags.UnshiftOnSpace, "nosq" => RttyFlags.NoSquelch,
                            "lowcpu" => RttyFlags.DeepLowCpu, "none" => RttyFlags.None,
                            "noatc" => RttyFlags.NoAtc, "rc" => RttyFlags.RcFilter,
                            _ => throw new ArgumentException("flag sconosciuto: " + f),
                        };
                    break;
                case "--cw-width-factor": o.WidthFactor = double.Parse(Next(), CultureInfo.InvariantCulture); break;
                case "--cw-unlocked-width": o.UnlockedWidth = double.Parse(Next(), CultureInfo.InvariantCulture); break;
                case "--cw-threshold": o.Threshold = double.Parse(Next(), CultureInfo.InvariantCulture); break;
                case "--cw-search": o.Search = double.Parse(Next(), CultureInfo.InvariantCulture); break;
                case "--cw-min-snr": o.MinSnr = double.Parse(Next(), CultureInfo.InvariantCulture); break;
                case "--rtty-scp": o.RttyScp = true; break;
                case "-v": o.Verbose = true; break;
                case "--cw-unlock-pause": o.UnlockPause = double.Parse(Next(), CultureInfo.InvariantCulture); break;
                case "--cw-notrack": o.NoTrack = true; break;
                case "-h": case "--help": o.Help = true; break;
                default: throw new ArgumentException("argomento sconosciuto: " + s);
            }
        }
        return o;
    }

    /// <summary>Parametri del decodificatore CW dati sulla riga di comando (gli altri restano quelli del codice).</summary>
    public void Apply(CwAudioDecoder dec)
    {
        var d = dec.Receiver.Decoder;
        if (Threshold is double th) d.ThresholdFactor = th;
        if (MinSnr is double ms) d.MinSnrRatio = ms;
        if (UnlockPause is double up) d.UnlockAfterPauseMs = up;
        if (Search is double se) dec.SearchHz = se;
        if (NoTrack) dec.AutoTrack = false;
    }

    public static void Usage() => Console.WriteLine(
@"YaBench [rtty|cw|all] [--quick] [--seeds N] [--threads N] [--only TESTO] [--csv FILE]
        [--rtty-flags afc,uos,nosq,lowcpu,noatc,rc|none] [--rtty-ab]
        [--cw-width-factor X] [--cw-unlocked-width HZ] [--cw-threshold X] [--cw-search HZ]
        [--cw-min-snr X] [--cw-unlock-pause MS] [--cw-notrack] [--rtty-scp] [-v]");
}

// ===================================================================== utilità
static class Util
{
    public static double Gauss(Random r)
    {
        double u1 = 1 - r.NextDouble(), u2 = r.NextDouble();
        return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
    }

    public static string Norm(string s) =>
        string.Join(' ', s.ToUpperInvariant().Replace('\r', ' ').Replace('\n', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries));

    public static int Edit(string a, string b)
    {
        var prev = new int[b.Length + 1];
        var cur = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) prev[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            cur[0] = i;
            for (int j = 1; j <= b.Length; j++)
                cur[j] = Math.Min(Math.Min(prev[j] + 1, cur[j - 1] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            (prev, cur) = (cur, prev);
        }
        return prev[b.Length];
    }

    /// <summary>CER = distanza di edit / lunghezza del riferimento (testi normalizzati), come score.py di IonoTTY.</summary>
    public static double Cer(string reference, string copy)
    {
        string r = Norm(reference), c = Norm(copy);
        return (double)Edit(r, c) / Math.Max(1, r.Length);
    }

    static bool IsCall(string t) => t.Length >= 3 && t.Any(char.IsDigit) && t.Any(char.IsLetter) && t.All(char.IsLetterOrDigit);

    /// <summary>Nominativi del riferimento ritrovati identici nella copia (come score.py).</summary>
    public static (int hit, int total) Calls(string reference, string copy)
    {
        var want = Norm(reference).Split(' ').Where(IsCall).GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
        var got = Norm(copy).Split(' ').Where(IsCall).GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
        int hit = want.Sum(kv => Math.Min(kv.Value, got.GetValueOrDefault(kv.Key)));
        return (hit, want.Values.Sum());
    }

    public static double Median(IEnumerable<double> v)
    {
        var a = v.Where(x => !double.IsNaN(x)).OrderBy(x => x).ToArray();
        if (a.Length == 0) return double.NaN;
        return a.Length % 2 == 1 ? a[a.Length / 2] : (a[a.Length / 2 - 1] + a[a.Length / 2]) / 2;
    }

    /// <summary>
    /// Fading con spettro Doppler gaussiano (Watterson, CCIR 520): somma di sinusoidi complesse con frequenze
    /// N(0, (spread/2)²), potenza media 1. spread = 2σ come nella definizione CCIR.
    /// </summary>
    public sealed class Fader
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
            for (int i = 0; i < _f.Length; i++)
            {
                double a = 2 * Math.PI * _f[i] * t + _ph[i];
                re += Math.Cos(a); im += Math.Sin(a);
            }
            double g = 1 / Math.Sqrt(_f.Length);
            return (re * g, im * g);
        }
    }

    /// <summary>Applica a un segnale analitico (re, im) il canale: fading a 1 o 2 cammini e QSB sinusoidale; restituisce la parte reale.</summary>
    public static float[] Channel(double[] re, double[] im, int fs, Random r, double spreadHz, double delayMs,
                                  double qsbDepthDb, double qsbPeriodS)
    {
        int n = re.Length;
        var y = new float[n];
        Fader? f1 = spreadHz > 0 ? new Fader(r, spreadHz) : null;
        Fader? f2 = spreadHz > 0 && delayMs > 0 ? new Fader(r, spreadHz) : null;
        int d = (int)Math.Round(delayMs * fs / 1000);
        double qPh = r.NextDouble() * 2 * Math.PI;
        // il fader si calcola ogni 2 ms e si interpola (varia al massimo a qualche Hz)
        int step = Math.Max(1, fs / 500);
        (double, double) a1 = (1, 0), a2 = (0, 0), b1 = (1, 0), b2 = (0, 0);
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / fs;
            if (f1 != null && i % step == 0)
            {
                a1 = f1.At(t); b1 = f1.At(t + (double)step / fs);
                if (f2 != null) { a2 = f2.At(t); b2 = f2.At(t + (double)step / fs); }
            }
            double u = (double)(i % step) / step;
            double t1r = 1, t1i = 0, t2r = 0, t2i = 0;
            if (f1 != null)
            {
                double s = f2 != null ? Math.Sqrt(0.5) : 1;
                t1r = s * (a1.Item1 + (b1.Item1 - a1.Item1) * u); t1i = s * (a1.Item2 + (b1.Item2 - a1.Item2) * u);
                if (f2 != null) { t2r = s * (a2.Item1 + (b2.Item1 - a2.Item1) * u); t2i = s * (a2.Item2 + (b2.Item2 - a2.Item2) * u); }
            }
            double vr = t1r * re[i] - t1i * im[i];
            if (f2 != null && i >= d) vr += t2r * re[i - d] - t2i * im[i - d];
            if (qsbDepthDb > 0)
                vr *= Math.Pow(10, -qsbDepthDb / 20 * (0.5 - 0.5 * Math.Cos(2 * Math.PI * t / qsbPeriodS + qPh)));
            y[i] = (float)vr;
        }
        return y;
    }

    public static void AddNoise(float[] y, double sigma, Random r)
    {
        for (int i = 0; i < y.Length; i++) y[i] += (float)(sigma * Gauss(r));
    }
}

// ===================================================================== testi da contest
static class ContestText
{
    static readonly string[] Prefixes = { "I", "IK", "IZ", "IW", "OK", "OM", "DL", "DK", "G", "M", "F", "SP", "HA", "S5", "9A",
        "YU", "LZ", "YO", "UR", "EA", "CT", "PA", "ON", "OH", "SM", "LA", "OZ", "K", "W", "N", "VE", "JA", "PY", "LU", "4X", "ES", "LY", "YL", "EI", "GM" };

    public static string Call(Random r)
    {
        string p = Prefixes[r.Next(Prefixes.Length)];
        int len = new[] { 1, 2, 2, 3, 3, 3 }[r.Next(6)];
        var sb = new StringBuilder(p).Append(r.Next(10));
        for (int i = 0; i < len; i++) sb.Append((char)('A' + r.Next(26)));
        return sb.ToString();
    }

    /// <summary>Passaggi RTTY: CQ, scambi con progressivo, TU, blocchi QTC del WAE.</summary>
    public static List<string> RttyOvers(Random r, int n)
    {
        string me = Call(r);
        int serial = r.Next(1, 900), qtcSer = r.Next(1, 30);
        var o = new List<string>();
        for (int i = 0; o.Count < n; i++)
        {
            switch (i % 5)
            {
                case 0: o.Add($"CQ TEST {me} {me} CQ"); break;
                case 1: { string h = Call(r); o.Add($"{h} 599 {serial:000} {serial:000} {h}"); serial++; break; }
                case 2: o.Add($"TU {me} TEST"); break;
                case 3: { string h = Call(r); o.Add($"{h} 599 {r.Next(1, 41):00} {r.Next(1, 41):00}"); break; }
                case 4:
                    o.Add($"QTC {qtcSer++}/3 QRV?");
                    if (o.Count >= n) break;
                    // righe QTC: ora (4 cifre), nominativo, numero
                    var lines = new List<string>();
                    for (int k = 0; k < 3; k++) lines.Add($"{r.Next(0, 24):00}{r.Next(0, 60):00} {Call(r)} {r.Next(1, 999):000}");
                    o.Add(string.Join(" ", lines));
                    break;
            }
        }
        return o;
    }

    /// <summary>Passaggi CW: chi chiama CQ e chi risponde (5NN, progressivi, zone).</summary>
    public static List<string> CwOvers(Random r, int n, out List<int> station)
    {
        string me = Call(r);
        int serial = r.Next(1, 900);
        var o = new List<string>();
        station = new List<int>();
        for (int i = 0; o.Count < n; i++)
        {
            string h = Call(r);
            switch (i % 3)
            {
                case 0: o.Add($"CQ TEST {me} {me} TEST"); station.Add(0); break;
                case 1: o.Add($"{h} {h}"); station.Add(1); break;
                case 2: o.Add($"{h} 5NN {serial++:000}"); station.Add(0); break;
            }
            if (o.Count < n && i % 3 == 2) { o.Add($"TU 5NN {r.Next(1, 41):00}"); station.Add(1); }
        }
        if (o.Count > n) { o.RemoveRange(n, o.Count - n); station.RemoveRange(n, station.Count - n); }
        return o;
    }
}

// ===================================================================== RTTY
sealed record RttyScenario(string Name, double Snr, double Offset = 0, double Drift = 0, double Spread = 0, double DelayMs = 0,
    double QsbDb = 0, double QsbPeriod = 10, string? Qrm = null, double QrmOffset = 0, double QrmDb = 0,
    double Baud = 45.45, double Shift = 170);

static class RttyBench
{
    public const int Fs = 12000;           // come l'applicazione
    public const double Mark = 2125;       // impostazione predefinita (RttyMark)

    public static readonly RttyScenario[] Scenarios =
    {
        new("awgn +10 dB", 10),
        new("awgn +3 dB", 3),
        new("awgn 0 dB", 0),
        new("awgn -3 dB", -3),
        new("awgn -6 dB", -6),
        new("awgn -9 dB", -9),
        new("awgn -12 dB", -12),
        new("ccir moderate +6 dB", 6, Spread: 0.5, DelayMs: 1),
        new("ccir poor +6 dB", 6, Spread: 1, DelayMs: 2),
        new("flutter 10 Hz +10 dB", 10, Spread: 10, DelayMs: 0.5),
        new("qsb rayleigh 0.2 Hz +6 dB", 6, Spread: 0.2),
        new("qsb 20 dB/8 s +3 dB", 3, QsbDb: 20, QsbPeriod: 8),
        new("offset +40 Hz +3 dB", 3, Offset: 40),
        new("drift 60 Hz +3 dB", 3, Drift: 60),
        new("qrm rtty +250 Hz +10 dB forte", 10, Qrm: "rtty", QrmOffset: 250, QrmDb: 10),
        new("qrm rtty +120 Hz stesso liv.", 6, Qrm: "rtty", QrmOffset: 120, QrmDb: 0),
        new("qrm cw +60 Hz", 6, Qrm: "cw", QrmOffset: 60, QrmDb: 0),
        new("50 Bd 170 Hz +6 dB", 6, Baud: 50),
        new("45 Bd 200 Hz +6 dB", 6, Shift: 200),
    };

    /// <summary>Segnale analitico di una stazione RTTY: passaggi separati da pause senza portante.</summary>
    static (double[] re, double[] im, int len) Station(List<string> overs, Random r, int total, double centre, double shift,
                                                     double baud, double drift, double amp, double startS, double gapMin, double gapMax)
    {
        var re = new double[total]; var im = new double[total];
        double ph = 0;
        int pos = (int)(startS * Fs);
        double bitS = 1.0 / baud;
        foreach (var over in overs)
        {
            // come le macro dei programmi da contest: a capo prima e dopo il testo
            var codes = RttyEngine.BaudotCodes("\r\n" + over + "\r\n", TxUsos.On);
            var bits = new List<(bool mark, double dur)> { (true, 0.15) };   // portante in mark prima del testo
            foreach (var c in codes)
            {
                bits.Add((false, bitS));
                for (int b = 0; b < 5; b++) bits.Add((((c >> b) & 1) != 0, bitS));
                bits.Add((true, 1.5 * bitS));
            }
            bits.Add((true, 0.05));
            double acc = 0;
            int start = pos;
            int ramp = (int)(0.004 * Fs);
            int len = (int)(bits.Sum(b => b.dur) * Fs);
            foreach (var (mark, dur) in bits)
            {
                acc += dur * Fs;
                int end = (int)Math.Round(acc) + start;
                for (; pos < end && pos < total; pos++)
                {
                    double t = (double)pos / total;
                    double f = centre + drift * (t - 0.5) + (mark ? -shift / 2 : shift / 2);
                    ph += 2 * Math.PI * f / Fs;
                    if (ph > Math.PI) ph -= 2 * Math.PI;
                    int k = pos - start;
                    double env = Math.Min(1, Math.Min((double)k / ramp, (double)(len - k) / ramp));
                    env = Math.Max(0, env);
                    re[pos] = amp * env * Math.Cos(ph); im[pos] = amp * env * Math.Sin(ph);
                }
            }
            pos += (int)((gapMin + r.NextDouble() * (gapMax - gapMin)) * Fs);
            if (pos >= total) break;
        }
        return (re, im, pos);
    }

    static double OversSeconds(List<string> overs, double baud, double gapMax)
        => overs.Sum(o => (RttyEngine.BaudotCodes("\r\n" + o + "\r\n", TxUsos.On).Length * 7.5 / baud) + 0.2 + gapMax);

    public static (float[] x, string reference) Render(RttyScenario sc, int seed)
    {
        var r = new Random(seed * 7919 + sc.Name.Length * 31 + (int)(sc.Snr * 10));
        var overs = ContestText.RttyOvers(r, 12);
        int total = (int)((OversSeconds(overs, sc.Baud, 2.5) + 3) * Fs);
        double amp = 0.1;
        double centre = Mark + 85 + sc.Offset;
        var (re, im, used) = Station(overs, r, total, centre, sc.Shift, sc.Baud, sc.Drift, amp, 1.5, 0.8, 2.5);
        var y = Util.Channel(re, im, Fs, r, sc.Spread, sc.DelayMs, sc.QsbDb, sc.QsbPeriod);
        if (sc.Qrm == "rtty")
        {
            var qo = ContestText.RttyOvers(new Random(seed + 991), 30);
            var (qre, _, _) = Station(qo, r, total, centre + sc.QrmOffset, 170, 45.45, 0, amp * Math.Pow(10, sc.QrmDb / 20), 0.3, 0.3, 1.0);
            for (int i = 0; i < total; i++) y[i] += (float)qre[i];
        }
        else if (sc.Qrm == "cw")
        {
            var qo = ContestText.CwOvers(new Random(seed + 991), 30, out _);
            var q = CwBench.Keyed(qo, Enumerable.Repeat(0, qo.Count).ToList(), 26, 0, 0, 0, 0, new Random(seed + 7), total, Fs, 0.2, 0.4, 1.0, out _);
            double f = centre + sc.QrmOffset, ph = 0, a = amp * Math.Pow(10, sc.QrmDb / 20);
            for (int i = 0; i < total; i++) { ph += 2 * Math.PI * f / Fs; y[i] += (float)(a * q[i] * Math.Sin(ph)); }
        }
        // SNR: potenza del segnale (amp²/2) sul rumore in 3 kHz
        double sigma = Math.Sqrt(amp * amp / 2 / Math.Pow(10, sc.Snr / 10) * (Fs / 2.0) / 3000);
        Util.AddNoise(y, sigma, r);
        return (y, string.Join(" ", overs));
    }

    public sealed record Result(string Scenario, int Seed, string Decoder, double Cer, int CallHit, int CallTotal);

    public static List<Result> RunOne(RttyScenario sc, int seed, RttyFlags flags, Options o)
    {
        var (x, reference) = Render(sc, seed);
        var copy = new[] { new StringBuilder(), new StringBuilder(), new StringBuilder() };
        int shown;
        string? scp = o.RttyScp ? ScpFile(reference, seed) : null;
        using (var e = new RttyEngine(Fs, Mark, Mark + sc.Shift, sc.Baud, o.RttyAb ? RttyDecoders.A | RttyDecoders.B : RttyDecoders.All, flags | RttyFlags.DeepInline))
        {
            if (scp != null) e.SetCallsignList(scp);
            var buf = new RttyChar[4096];
            int block = Fs / 10;
            for (int p = 0; p < x.Length; p += block)
            {
                e.Process(x.AsSpan(p, Math.Min(block, x.Length - p)));
                int n;
                while ((n = e.ReadChars(buf)) > 0) for (int i = 0; i < n; i++) copy[(int)buf[i].Decoder].Append(buf[i].Ch);
            }
            e.Flush();
            int m;
            while ((m = e.ReadChars(buf)) > 0) for (int i = 0; i < m; i++) copy[(int)buf[i].Decoder].Append(buf[i].Ch);
            shown = (int)e.Shown(RttyDecoderId.C);
        }
        if (scp != null) File.Delete(scp);
        var res = new List<Result>();
        string[] names = { "A", "B", "C" };
        if (o.Verbose && seed == 1)
            Console.Error.WriteLine($"[{sc.Name}]\n  rif: {reference}\n  A: {Util.Norm(copy[0].ToString())}\n  B: {Util.Norm(copy[1].ToString())}\n  C: {Util.Norm(copy[2].ToString())}");
        for (int d = 0; d < 3; d++)
        {
            var (h, t) = Util.Calls(reference, copy[d].ToString());
            res.Add(new Result(sc.Name, seed, names[d], Util.Cer(reference, copy[d].ToString()), h, t));
        }
        // applicazione prima di questa modifica: sempre il decoder C (niente testo se C non gira)
        res.Add(res[2] with { Decoder = "App(C)" });
        // RttyEngine.Shown(C): C se la rete gira (45,45 Bd / 170 Hz), altrimenti A
        res.Add(res[shown] with { Decoder = "Auto" });
        return res;
    }

    /// <summary>
    /// MASTER.SCP sintetico: 40 000 nominativi casuali più quelli del testo, tranne uno su cinque (che manca dalla
    /// lista, come le stazioni nuove in un contest vero: la lista non deve rovinarli).
    /// </summary>
    static string ScpFile(string reference, int seed)
    {
        var r = new Random(12345);
        var calls = new HashSet<string>();
        while (calls.Count < 40000) calls.Add(ContestText.Call(r));
        var inText = Util.Norm(reference).Split(' ').Where(t => t.Length >= 3 && t.Any(char.IsDigit) && t.Any(char.IsLetter) && t.All(char.IsLetterOrDigit))
                         .Distinct().OrderBy(t => t, StringComparer.Ordinal).ToList();
        for (int i = 0; i < inText.Count; i++) if (i % 5 != 4) calls.Add(inText[i]); else calls.Remove(inText[i]);
        string path = Path.Combine(Path.GetTempPath(), $"yabench_{Environment.ProcessId}_{Guid.NewGuid():N}.scp");
        File.WriteAllLines(path, new[] { "# YaBench" }.Concat(calls.OrderBy(c => c, StringComparer.Ordinal)));
        return path;
    }

    /// <summary>Caratteri (non spazi) di ciascun decoder su 60 s di solo rumore.</summary>
    public static int[] RttyNoiseOnly(int seed, RttyFlags flags)
    {
        var r = new Random(777 + seed);
        var x = new float[60 * Fs];
        Util.AddNoise(x, 0.1, r);
        var n = new int[3];
        using var e = new RttyEngine(Fs, Mark, Mark + 170, 45.45, RttyDecoders.All, flags | RttyFlags.DeepInline);
        e.Process(x.AsSpan());
        e.Flush();
        foreach (var c in e.ReadChars()) if (c.Ch > ' ') n[(int)c.Decoder]++;
        return n;
    }

    public static void Run(Options o)
    {
        Console.Error.WriteLine($"[rtty] {RttyEngine.Version} · C: {(RttyEngine.DeepAvailable ? RttyEngine.DeepInfo : "non disponibile")} · flag {o.RttyFlags}");
        var scen = Scenarios.Where(s => o.Only == null || s.Name.Contains(o.Only, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (o.Quick) scen = scen.Where((_, i) => i % 2 == 0).ToArray();
        var jobs = scen.SelectMany(s => Enumerable.Range(1, o.Seeds).Select(seed => (s, seed))).ToArray();
        var all = new System.Collections.Concurrent.ConcurrentBag<Result>();
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = o.Threads }, j =>
        {
            foreach (var r in RunOne(j.s, j.seed, o.RttyFlags, o)) all.Add(r);
        });
        string[] decs = { "A", "B", "C", "App(C)", "Auto" };
        Console.WriteLine();
        Console.WriteLine($"## RTTY — CER % (media su {o.Seeds} semi) e nominativi copiati · flag {o.RttyFlags}{(o.RttyScp ? " · lista nominativi" : "")}");
        Console.WriteLine();
        Console.WriteLine("| scenario | " + string.Join(" | ", decs) + " | call A/B/C |");
        Console.WriteLine("|---|" + string.Concat(decs.Select(_ => "---:|")) + "---|");
        foreach (var s in scen)
        {
            var cells = decs.Select(d => all.Where(r => r.Scenario == s.Name && r.Decoder == d).Average(r => r.Cer) * 100);
            string calls = string.Join(" ", new[] { "A", "B", "C" }.Select(d =>
            {
                var rs = all.Where(r => r.Scenario == s.Name && r.Decoder == d).ToList();
                return $"{rs.Sum(r => r.CallHit)}/{rs.Sum(r => r.CallTotal)}";
            }));
            Console.WriteLine($"| {s.Name} | " + string.Join(" | ", cells.Select(c => c.ToString("F1"))) + $" | {calls} |");
        }
        var mean = decs.Select(d => all.Where(r => r.Decoder == d).Average(r => r.Cer) * 100);
        Console.WriteLine("| **media** | " + string.Join(" | ", mean.Select(c => $"**{c:F1}**")) + " | |");
        var noise = Enumerable.Range(1, o.Seeds).AsParallel().Select(seed => RttyNoiseOnly(seed, o.RttyFlags)).ToArray();
        Console.WriteLine();
        Console.WriteLine($"Solo rumore (60 s, {o.Seeds} semi), caratteri falsi al minuto: A {noise.Average(n => n[0]):F1} · B {noise.Average(n => n[1]):F1} · C {noise.Average(n => n[2]):F1}");
        if (o.Csv != null)
        {
            using var w = new StreamWriter(o.Csv + ".rtty.csv");
            w.WriteLine("scenario,seed,decoder,cer,calls_hit,calls_total");
            foreach (var r in all.OrderBy(r => r.Scenario).ThenBy(r => r.Seed).ThenBy(r => r.Decoder))
                w.WriteLine($"\"{r.Scenario}\",{r.Seed},{r.Decoder},{r.Cer:F4},{r.CallHit},{r.CallTotal}");
        }
    }
}

// ===================================================================== CW
sealed record CwScenario(string Name, double Wpm, double Snr, double QsbDb = 0, double QsbPeriod = 6, double Spread = 0,
    double SpeedDrift = 0, double Jitter = 0, double PitchOffset = 0, double Wpm2 = 0, double PitchOffset2 = 0);

static class CwBench
{
    public const int Fs = 12000;          // frequenza di cattura dell'applicazione
    public const double Pitch = 600;      // CwPitchHz predefinito

    public static readonly CwScenario[] Scenarios =
    {
        new("15 WPM +6 dB", 15, 6),
        new("20 WPM +6 dB", 20, 6),
        new("25 WPM +6 dB", 25, 6),
        new("30 WPM +6 dB", 30, 6),
        new("35 WPM +6 dB", 35, 6),
        new("40 WPM +6 dB", 40, 6),
        new("25 WPM +20 dB", 25, 20),
        new("25 WPM 0 dB", 25, 0),
        new("25 WPM -3 dB", 25, -3),
        new("30 WPM -3 dB", 30, -3),
        new("28 WPM qsb 10 dB/5 s +10", 28, 10, QsbDb: 10, QsbPeriod: 5),
        new("28 WPM rayleigh 0.3 Hz +6", 28, 6, Spread: 0.3),
        new("22→30 WPM deriva +6", 22, 6, SpeedDrift: 0.35),
        new("32→26 WPM deriva +6", 32, 6, SpeedDrift: -0.2),
        new("20 WPM jitter 15% +10", 20, 10, Jitter: 0.15),
        new("25 WPM jitter 25% +10", 25, 10, Jitter: 0.25),
        new("30 WPM pitch +70 Hz +6", 30, 6, PitchOffset: 70),
        new("35/22 WPM due stazioni +6", 35, 6, Wpm2: 22, PitchOffset2: 40),
        new("18/38 WPM due stazioni +6", 18, 6, Wpm2: 38, PitchOffset2: -30),
    };

    /// <summary>
    /// Inviluppo 0..1 dei passaggi in Morse (fronti a coseno di 4 ms), con velocità per stazione, deriva lineare
    /// della velocità lungo il file, jitter gaussiano sugli elementi (frazione dell'unità). Restituisce anche, per
    /// campione, la stazione che trasmette (−1 = nessuna) e i passaggi trasmessi.
    /// </summary>
    public static float[] Keyed(List<string> overs, List<int> station, double wpm, double wpm2, double drift, double jitter, double startS,
                                Random r, int total, int fs, double gapMin, double gapMax, double lead, out int[] who)
    {
        var env = new float[total];
        who = new int[total];
        Array.Fill(who, -1);
        int pos = (int)(startS * fs);
        int ramp = (int)(0.004 * fs);
        for (int k = 0; k < overs.Count; k++)
        {
            int st = station[k];
            foreach (string word in overs[k].Split(' '))
            {
                foreach (char ch in word)
                {
                    if (!MorseCode.Encode.TryGetValue(ch, out var sym)) continue;
                    foreach (char e in sym)
                    {
                        double frac = Math.Min(1, (double)pos / total);
                        double w = (st == 1 && wpm2 > 0 ? wpm2 : wpm) * (1 + drift * frac);
                        double unit = 1.2 / w;
                        double on = (e == '-' ? 3 : 1) * unit * Math.Max(0.4, 1 + jitter * Util.Gauss(r));
                        double off = unit * Math.Max(0.4, 1 + jitter * Util.Gauss(r));
                        int n = (int)(on * fs);
                        for (int i = 0; i < n && pos < total; i++, pos++)
                        {
                            env[pos] = (float)Math.Clamp(Math.Min((double)i / ramp, (double)(n - i) / ramp), 0, 1);
                            who[pos] = st;
                        }
                        int g = (int)(off * fs);
                        for (int i = 0; i < g && pos < total; i++, pos++) who[pos] = st;
                    }
                    double u = 1.2 / ((st == 1 && wpm2 > 0 ? wpm2 : wpm) * (1 + drift * Math.Min(1, (double)pos / total)));
                    pos += (int)(2 * u * fs * Math.Max(0.4, 1 + jitter * Util.Gauss(r)));   // 1 + 2 = 3 unità tra caratteri
                }
                double u2 = 1.2 / ((st == 1 && wpm2 > 0 ? wpm2 : wpm) * (1 + drift * Math.Min(1, (double)pos / total)));
                pos += (int)(4 * u2 * fs);   // 3 + 4 = 7 unità tra parole
            }
            pos += (int)((gapMin + r.NextDouble() * (gapMax - gapMin)) * fs);
            if (pos >= total) break;
        }
        return env;
    }

    public static (float[] x, string reference, int[] who) Render(CwScenario sc, int seed)
    {
        var r = new Random(seed * 104729 + sc.Name.Length * 17 + (int)sc.Wpm);
        var overs = ContestText.CwOvers(r, 9, out var station);
        if (sc.Wpm2 <= 0) station = station.Select(_ => 0).ToList();
        double minWpm = Math.Min(sc.Wpm, sc.Wpm2 > 0 ? sc.Wpm2 : sc.Wpm) * (1 + Math.Min(0, sc.SpeedDrift));
        double sec = overs.Sum(o => o.Length * 10 * 1.2 / minWpm * 1.15 + 2.0) + 3;
        int total = (int)(sec * Fs);
        var env = Keyed(overs, station, sc.Wpm, sc.Wpm2, sc.SpeedDrift, sc.Jitter, 1.5, r, total, Fs, 0.6, 1.6, 0, out var who);
        double amp = 0.2;
        var re = new double[total]; var im = new double[total];
        double ph1 = 0, ph2 = 0;
        for (int i = 0; i < total; i++)
        {
            double f = Pitch + (who[i] == 1 ? sc.PitchOffset2 : sc.PitchOffset);
            ref double ph = ref (who[i] == 1 ? ref ph2 : ref ph1);
            ph += 2 * Math.PI * f / Fs;
            if (ph > Math.PI) ph -= 2 * Math.PI;
            re[i] = amp * env[i] * Math.Cos(ph); im[i] = amp * env[i] * Math.Sin(ph);
        }
        var y = Util.Channel(re, im, Fs, r, sc.Spread, 0, sc.QsbDb, sc.QsbPeriod);
        // SNR: potenza del tono (amp²/2) sul rumore in 500 Hz (convenzione degli skimmer CW)
        double sigma = Math.Sqrt(amp * amp / 2 / Math.Pow(10, sc.Snr / 10) * (Fs / 2.0) / 500);
        Util.AddNoise(y, sigma, r);
        return (y, string.Join(" ", overs), who);
    }

    public sealed record Result(string Scenario, int Seed, double Cer, int CallHit, int CallTotal, double LockS, double FinalWpm);

    /// <summary>Caratteri (non spazi) decodificati da 60 s di solo rumore bianco.</summary>
    public static int CwNoiseOnly(int seed, Options o)
    {
        var r = new Random(4242 + seed);
        var x = new float[60 * Fs];
        Util.AddNoise(x, 0.1, r);
        var dec = new CwAudioDecoder(Pitch);
        o.Apply(dec);
        var sb = new StringBuilder();
        for (int p = 0; p < x.Length; p += Fs / 50) { dec.Feed(x[p..Math.Min(x.Length, p + Fs / 50)], Math.Min(Fs / 50, x.Length - p), Fs); sb.Append(dec.Poll()); }
        return sb.ToString().Count(c => c != ' ');
    }

    public static Result RunOne(CwScenario sc, int seed, Options o)
    {
        var (x, reference, who) = Render(sc, seed);
        var dec = new CwAudioDecoder(Pitch);
        o.Apply(dec);
        var sb = new StringBuilder();
        int block = Fs / 50;   // 20 ms, come la cattura
        var buf = new float[block];
        int firstKey = Array.FindIndex(who, w => w >= 0);
        double lockS = double.NaN;
        for (int p = 0, k = 0; p < x.Length; p += block, k++)
        {
            int n = Math.Min(block, x.Length - p);
            Array.Copy(x, p, buf, 0, n);
            dec.Feed(buf, n, Fs);
            if (k % 5 == 0) sb.Append(dec.Poll());
            if (o.Verbose && seed == 1 && k % 50 == 0) Console.Error.Write($" {p / (double)Fs:F0}s:{dec.SnrDb:F0}dB/{dec.Wpm:F0}");
            // agganciato: velocità dichiarata agganciata ed entro ±15 % di quella della prima stazione
            if (double.IsNaN(lockS) && p >= firstKey && dec.SpeedLocked && Math.Abs(dec.Wpm / sc.Wpm - 1) < 0.15)
                lockS = (double)(p - firstKey) / Fs;
        }
        sb.Append(dec.Poll());
        string copy = sb.ToString();
        var (h, t) = Util.Calls(reference, copy);
        if (o.Verbose && seed == 1) Console.Error.WriteLine($"[{sc.Name}]\n  rif:  {reference}\n  copia: {Util.Norm(copy)}");
        return new Result(sc.Name, seed, Util.Cer(reference, copy), h, t, lockS, dec.Wpm);
    }

    public static void Run(Options o)
    {
        if (o.WidthFactor is double wf) CwReceiver.WidthFactor = wf;
        if (o.UnlockedWidth is double uw) CwReceiver.UnlockedWidth = uw;
        Console.Error.WriteLine($"[cw] WidthFactor {CwReceiver.WidthFactor} · UnlockedWidth {CwReceiver.UnlockedWidth} · soglia {o.Threshold?.ToString() ?? "predef."} · ricerca {o.Search?.ToString() ?? "predef."}");
        var scen = Scenarios.Where(s => o.Only == null || s.Name.Contains(o.Only, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (o.Quick) scen = scen.Where((_, i) => i % 2 == 0).ToArray();
        int seeds = Math.Max(o.Seeds, 1) * 2;   // il CW costa poco: il doppio dei semi
        var jobs = scen.SelectMany(s => Enumerable.Range(1, seeds).Select(seed => (s, seed))).ToArray();
        var all = new System.Collections.Concurrent.ConcurrentBag<Result>();
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = o.Threads }, j => all.Add(RunOne(j.s, j.seed, o)));
        Console.WriteLine();
        Console.WriteLine($"## CW — CER % (media su {seeds} semi), nominativi, tempo di aggancio (mediana, s) · WidthFactor {CwReceiver.WidthFactor} UnlockedWidth {CwReceiver.UnlockedWidth}");
        Console.WriteLine();
        Console.WriteLine("| scenario | CER % | call | aggancio s | mai agganciato |");
        Console.WriteLine("|---|---:|---:|---:|---:|");
        foreach (var s in scen)
        {
            var rs = all.Where(r => r.Scenario == s.Name).ToList();
            Console.WriteLine($"| {s.Name} | {rs.Average(r => r.Cer) * 100:F1} | {rs.Sum(r => r.CallHit)}/{rs.Sum(r => r.CallTotal)} | " +
                              $"{Util.Median(rs.Select(r => r.LockS)):F1} | {rs.Count(r => double.IsNaN(r.LockS))}/{rs.Count} |");
        }
        var falsi = Enumerable.Range(1, seeds).AsParallel().Select(seed => CwNoiseOnly(seed, o)).ToArray();
        Console.WriteLine($"| **media** | **{all.Average(r => r.Cer) * 100:F1}** | {all.Sum(r => r.CallHit)}/{all.Sum(r => r.CallTotal)} | {Util.Median(all.Select(r => r.LockS)):F1} | {all.Count(r => double.IsNaN(r.LockS))}/{all.Count} |");
        Console.WriteLine();
        Console.WriteLine($"Solo rumore (60 s, {seeds} semi): {falsi.Average():F1} caratteri falsi al minuto (max {falsi.Max()})");
        if (o.Csv != null)
        {
            using var w = new StreamWriter(o.Csv + ".cw.csv");
            w.WriteLine("scenario,seed,cer,calls_hit,calls_total,lock_s,final_wpm");
            foreach (var r in all.OrderBy(r => r.Scenario).ThenBy(r => r.Seed))
                w.WriteLine($"\"{r.Scenario}\",{r.Seed},{r.Cer:F4},{r.CallHit},{r.CallTotal},{r.LockS:F2},{r.FinalWpm:F1}");
        }
    }
}
