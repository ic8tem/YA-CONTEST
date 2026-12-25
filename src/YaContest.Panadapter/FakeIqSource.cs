// YA-CONTEST — GPL-3.0-or-later
// SDR simulato (YA_FAKE_SDR=1, solo per le prove senza RSP): rumore e qualche portante a frequenze fisse (Hz sulla IF
// dell'SDR), che si spostano nello spettro quando l'SDR si ricentra; con keying le portanti fanno CW (skimmer).
using YaContest.Rtty;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.Panadapter;

public sealed class FakeIqSource : IIqSource
{
    readonly (double Hz, MorseKeying? Key)[] _tones;
    readonly CancellationTokenSource _cts = new();
    double _center;
    public double SampleRate { get; }
    public double CenterHz => Volatile.Read(ref _center);
    public event Action<float[], float[], int>? Samples;

    /// <param name="tonesIfHz">Portanti (Hz sulla IF dell'SDR) e, se c'è, il testo CW che trasmettono.</param>
    public FakeIqSource(double centerHz, double rate, IEnumerable<(double Hz, MorseKeying? Key)> tonesIfHz, IEnumerable<(double MarkHz, double SpaceHz, RttyKeying Key)>? rtty = null)
    {
        _center = centerHz; SampleRate = rate; _tones = tonesIfHz.ToArray();
        var ct = _cts.Token; var fsk = rtty?.ToArray() ?? Array.Empty<(double MarkHz, double SpaceHz, RttyKeying Key)>();
        _ = Task.Run(async () =>
        {
            var rnd = new Random(1); long n0 = 0; const int blk = 4096;
            var phase = new double[_tones.Length]; var fph = new double[fsk.Length];
            while (!ct.IsCancellationRequested)
            {
                var i = new float[blk]; var q = new float[blk];
                double c = CenterHz;
                for (int k = 0; k < blk; k++)
                {
                    double t = (n0 + k) / rate, re = (rnd.NextDouble() - 0.5) * 0.02, im = (rnd.NextDouble() - 0.5) * 0.02;
                    for (int j = 0; j < _tones.Length; j++)
                    {
                        phase[j] += 2 * Math.PI * (_tones[j].Hz - c) / rate;
                        var key = _tones[j].Key;
                        double amp = key == null ? 0.01 : 0.01 * key.Envelope(t, 0.2 * j);
                        if (amp > 0) { re += amp * Math.Cos(phase[j]); im += amp * Math.Sin(phase[j]); }
                    }
                    for (int j = 0; j < fsk.Length; j++)
                    {
                        fph[j] = (fph[j] + 2 * Math.PI * ((fsk[j].Key.Mark(t) ? fsk[j].MarkHz : fsk[j].SpaceHz) - c) / rate) % (2 * Math.PI);
                        re += 0.01 * Math.Cos(fph[j]); im += 0.01 * Math.Sin(fph[j]);
                    }
                    i[k] = (float)re; q[k] = (float)im;
                }
                for (int j = 0; j < phase.Length; j++) phase[j] %= 2 * Math.PI;
                n0 += blk;
                try { Samples?.Invoke(i, q, blk); } catch { }
                try { await Task.Delay((int)(1000.0 * blk / rate), ct).ConfigureAwait(false); } catch { return; }
            }
        }, ct);
    }

    /// <summary>Portanti di prova intorno a <paramref name="rfKHz"/> (frequenza vera) convertite sulla IF dell'SDR; con
    /// <paramref name="cw"/> le portanti trasmettono testi da contest in CW (prove dello skimmer).</summary>
    public static IEnumerable<(double Hz, MorseKeying? Key)> DemoTones(double rfKHz, Transverter xvtr, bool cw)
    {
        var offs = new[] { -30.0, -12.5, 0.0, 4.2, 18.0, 41.0 };
        var texts = new[] { ("CQ TEST IK1ABC IK1ABC JN45", 24.0), ("TEST OE3XYZ OE3XYZ JN88EF", 30.0), ("CQ TEST S51DX S51DX JN76", 20.0),
                            ("CQ DE 9A2AA 9A2AA JN95", 26.0), ("TEST DL1ABC DL1ABC JO62", 22.0), ("VVV DE IQ8BB/B IQ8BB/B JN70MF", 16.0) };
        for (int n = 0; n < offs.Length; n++)
            yield return (xvtr.ToIf((rfKHz + offs[n]) * 1000), cw ? new MorseKeying(texts[n].Item1, texts[n].Item2, 1.0 + 0.3 * n) : null);
    }

    /// <summary>Stazioni RTTY di prova (solo con YA_FAKE_SDR_RTTY=1): mark a +8 e −20 kHz dalla radio.</summary>
    public static IEnumerable<(double MarkHz, double SpaceHz, RttyKeying Key)> DemoRtty(double rfKHz, Transverter xvtr)
    {
        if (Environment.GetEnvironmentVariable("YA_FAKE_SDR_RTTY") != "1") yield break;
        foreach (var (off, text) in new[] { (8.0, "CQ TEST IK1ABC IK1ABC CQ"), (-20.0, "TEST OE3XYZ OE3XYZ TEST") })
            yield return (xvtr.ToIf((rfKHz + off) * 1000), xvtr.ToIf((rfKHz + off) * 1000 - 170), new RttyKeying(text));
    }

    public bool SetCenterHz(double hz) { Volatile.Write(ref _center, hz); return true; }
    public void Dispose() => _cts.Cancel();
}
