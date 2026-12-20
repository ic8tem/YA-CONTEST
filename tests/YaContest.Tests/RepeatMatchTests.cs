using YaContest.Rtty;
using Xunit;
using Xunit.Abstractions;

namespace YaContest.Tests;

public class RepeatMatchTests
{
    readonly ITestOutputHelper _out;
    public RepeatMatchTests(ITestOutputHelper o) => _out = o;
    const int Rate = 12000;

    /// <summary>Copia del decoder A su un segnale con rumore (SNR in 3 kHz) e le proposte del Repeat Match.</summary>
    (string text, List<(string last, string comb)> props) Run(string sent, double snrDb, int seed, RttyDecoderId dec = RttyDecoderId.A)
    {
        var s = RttyEngine.TxAfsk(sent, Rate, 2125, 2295);
        var rnd = new Random(seed);
        double ps = s.Average(v => (double)v * v), sigma = Math.Sqrt(ps / Math.Pow(10, snrDb / 10) * (Rate / 2.0) / 3000.0);
        var x = new float[s.Length + Rate];
        for (int i = 0; i < x.Length; i++)
        {
            double u1 = 1 - rnd.NextDouble(), u2 = rnd.NextDouble();
            x[i] = (i < s.Length ? s[i] : 0) + (float)(sigma * Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2));
        }
        using var e = new RttyEngine(Rate, 2125, 2295, 45.45, dec == RttyDecoderId.C ? RttyDecoders.C : RttyDecoders.A,
                                     RttyFlags.Afc | RttyFlags.UnshiftOnSpace | RttyFlags.DeepInline);
        if (dec == RttyDecoderId.C && e.Status.DeepState != 1) return ("", new());   // rete non disponibile qui
        var rm = new RepeatMatch();
        var text = new System.Text.StringBuilder(); var props = new List<(string, string)>();
        var word = new System.Text.StringBuilder();
        var buf = new RttyChar[512];
        for (int p = 0; p < x.Length; p += 1200)
        {
            e.Process(x.AsSpan(p, Math.Min(1200, x.Length - p)));
            int n;
            while ((n = e.ReadChars(buf)) > 0)
                for (int i = 0; i < n; i++)
                {
                    var c = buf[i]; text.Append(c.Ch);
                    if (c.Ch is ' ' or '\n' or '\r') { var r = rm.Add(c); if (r != null) props.Add((word.ToString(), r)); word.Clear(); }
                    else { rm.Add(c); word.Append(c.Ch); }
                }
        }
        return (text.ToString(), props);
    }

    const string Sent = "\nDL1ABC DE IC8TEM IC8TEM IC8TEM K\n\nIC8TEM 599 123 123 123 DL1ABC\n\nDL1ABC 599 15 15 15 IC8TEM\n";

    [Fact]
    public void Le_parole_ripetute_si_combinano()
    {
        int good = 0, bad = 0, fixedErr = 0;
        for (int seed = 1; seed <= 12; seed++)
        foreach (var snr in new[] { -6.0, -9 })
        {
            var (text, props) = Run(Sent, snr, seed);
            foreach (var (last, comb) in props)
            {
                bool ok = comb is "IC8TEM" or "DL1ABC" or "123" or "599" or "15";
                if (ok) good++; else bad++;
                if (ok && last != comb) fixedErr++;
                _out.WriteLine($"{seed}: {last} → {{{comb}}}");
            }
        }
        _out.WriteLine($"giuste {good}, sbagliate {bad}, errori corretti {fixedErr}");
        // misurato: 12 proposte giuste, 1 sbagliata; ogni proposta giusta corregge un errore del decoder
        Assert.True(fixedErr >= 8, $"corretti {fixedErr}");
        Assert.True(good >= 4 * bad, $"giuste {good}, sbagliate {bad}");
    }

    [Fact]
    public void Senza_errori_nessuna_proposta()
    {
        var (_, props) = Run("\nIC8TEM IC8TEM 599 123 123\n", 20, 1);
        Assert.Empty(props);   // Same Reject: le copie sono già uguali
    }

    [Fact]
    public void Decoder_C_per_carattere()
    {
        int good = 0, bad = 0, fixedErr = 0, runs = 0;
        foreach (var snr in new[] { -12.0, -14 })
        for (int seed = 1; seed <= 8; seed++)
        {
            var (text, props) = Run(Sent, snr, seed, RttyDecoderId.C);
            if (text.Length > 0) runs++;
            foreach (var (last, comb) in props)
            {
                bool ok = comb is "IC8TEM" or "DL1ABC" or "123" or "599" or "15";
                if (ok) good++; else bad++;
                if (ok && last != comb) fixedErr++;
                _out.WriteLine($"{snr} {seed}: {last} → {{{comb}}}");
            }
        }
        _out.WriteLine($"C: giuste {good}, sbagliate {bad}, errori corretti {fixedErr}, prove con la rete {runs}");
        if (runs == 0) return;   // DeepRTTY non gira su questa macchina
        Assert.True(good >= 3 * Math.Max(1, bad), $"giuste {good}, sbagliate {bad}");
    }
}
