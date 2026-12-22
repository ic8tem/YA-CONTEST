// YA-CONTEST — GPL-3.0-or-later
// Decodifica guidata dei nominativi (CallsignResolver) con il MASTER.SCP vero (data/db) e, a parte, una prova rapida
// del banco con audio sintetico (tools/bench/YaBench/CallBench.cs; il banco completo: YaBench calls).
using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;
using YaBench.Calls;
using YaContest.Core.Data;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class CallsignResolverTests
{
    readonly ITestOutputHelper _out;
    public CallsignResolverTests(ITestOutputHelper output) => _out = output;

    static readonly Lazy<ScpDatabase> Master = new(() => ScpDatabase.FromFile(CallBench.FindScp()));

    static CallsignResolver Make(params string[] without)
    {
        var db = new ScpDatabase();
        var skip = without.ToHashSet();
        db.AddRange(Master.Value.Calls.Where(c => !skip.Contains(c)));
        return new CallsignResolver { Scp = db };
    }

    /// <summary>Un nominativo vero del MASTER.SCP che corrisponde al modello (es. due lettere, 1, tre lettere).</summary>
    static string Real(string pattern) => Master.Value.Calls.Where(c => Regex.IsMatch(c, pattern)).OrderBy(c => c, StringComparer.Ordinal).First();

    [Fact]
    public void NominativoNellElenco_NonSiTocca()
    {
        var r = Make();
        foreach (var c in Master.Value.Calls.Where(c => !c.Contains('/')).OrderBy(c => c, StringComparer.Ordinal).Where((_, i) => i % 997 == 0).Take(40))
        {
            var x = r.Resolve(c, ConfusionMode.CW);
            Assert.Equal(c, x.Call);
            Assert.False(x.Changed);
            Assert.Equal("scp", x.Source);
            Assert.False(x.Uncertain, c);
            Assert.Equal(c, r.Resolve(c, ConfusionMode.RTTY).Call);
        }
    }

    [Fact]
    public void StazioneNuova_ResaComE_ConIlPuntoInterrogativo()
    {
        // un nominativo tolto dall'elenco (stazione nuova) con vicini nel MASTER.SCP: resta com'è, segnato incerto
        var c = Real("^DL[1-9][A-Z]{3}$");
        var r = Make(c);
        var x = r.Resolve(c, ConfusionMode.CW);
        Assert.Equal(c, x.Call);
        Assert.False(x.Changed);
        Assert.Equal("nuovo", x.Source);
        Assert.True(x.Uncertain);
    }

    [Fact]
    public void Cw_EoTSpuriaETestoNonValido_Corretti()
    {
        var c = Real("^DL[1-9][A-Z]{3}$");
        var r = Make();
        // «T» davanti (rumore preso per una linea): TDL1ABC non ha la forma di un nominativo
        var x = r.Resolve("T" + c, ConfusionMode.CW);
        _out.WriteLine($"T{c} → {x.Call} {x.Confidence:0.00} {x.Note}");
        Assert.Equal(c, x.Call);
        Assert.True(x.Changed);
        Assert.Equal("T" + c, x.Decoded);   // il testo letto resta
        Assert.Equal($"letto T{c}", x.Note);
        // carattere non riconosciuto «*» al posto della cifra
        var star = c[..2] + "*" + c[3..];
        var y = r.Resolve(star, ConfusionMode.CW);
        _out.WriteLine($"{star} → {y.Call} {y.Confidence:0.00} alt {string.Join(" ", y.Alternatives.Select(a => a.Call))}");
        Assert.True(y.Call == c || y.Alternatives.Any(a => a.Call == c));
    }

    [Fact]
    public void Cw_CopieDiverse_InsiemeIndicanoIlNominativo()
    {
        // due copie con errori in punti diversi, nessuna delle due nel MASTER.SCP
        var c = Real("^[A-Z]{2}[1-9][A-Z]{3}$");
        string e1 = c[..^1] + (c[^1] == 'E' ? 'T' : 'E');            // ultimo carattere sbagliato
        string e2 = "E" + c;                                          // E spuria davanti
        var r = Make();
        var x = r.Resolve(new[] { e1, e2 }, ConfusionMode.CW);
        _out.WriteLine($"{e1} + {e2} → {x.Call} {x.Confidence:0.00} {x.Source}");
        Assert.Equal(c, x.Call);
    }

    [Fact]
    public void BandMap_RafforzaLaCorrezione()
    {
        // W6FA letto P6FA (punto in più): P6FA ha la forma di un nominativo, da solo resta; con W6FA in band map si corregge
        var c = Real("^W[1-9][A-Z]{2}$");
        var dec = "P" + c[1..];
        var r = Make(dec);
        var alone = r.Resolve(dec, ConfusionMode.CW);
        Assert.Equal(dec, alone.Call);
        Assert.True(alone.Uncertain);
        r.SpotCalls = new HashSet<string> { c };
        var x = r.Resolve(dec, ConfusionMode.CW);
        _out.WriteLine($"{dec} con {c} in band map → {x.Call} {x.Confidence:0.00} {x.Source}");
        Assert.Equal(c, x.Call);
        Assert.Equal("spot", x.Source);
    }

    [Fact]
    public void Rtty_CambioCifrePerso_Corretto()
    {
        // DL1ABC arrivato come DLQABC (1 e Q hanno lo stesso codice ITA2)
        var c = Real("^[A-Z]{2}1[A-Z]{3}$");
        var dec = c[..2] + "Q" + c[3..];
        var r = Make();
        var x = r.Resolve(dec, ConfusionMode.RTTY);
        _out.WriteLine($"{dec} → {x.Call} {x.Confidence:0.00}");
        Assert.Equal(c, x.Call);
        Assert.True(x.Changed);
    }

    [Fact]
    public void ParoleIncollate_Staccate()
    {
        var c = Real("^[A-Z]{2}[1-9][A-Z]{3}$");
        var r = Make();
        Assert.Equal(c, r.Resolve(c + "TEST", ConfusionMode.RTTY).Call);
        Assert.Equal(c, r.Resolve(c + "N" + c, ConfusionMode.RTTY).Call);
        Assert.Equal(c, r.Resolve("CQ" + c, ConfusionMode.CW).Call);
    }

    [Fact]
    public void Picker_CopieSporcheContanoInsieme()
    {
        // senza decodifica guidata «DL1A8C» e «DLIABC» sono due nominativi diversi, nessuno ripetuto; con il resolver
        // la stessa stazione: il nominativo si propone (dopo CQ) con il testo letto in Decoded
        var c = Real("^DL[1-9][A-Z]{3}$");
        var r = Make();
        var bad = "E" + c;
        var p = new CwCallPicker { Known = x => r.Scp!.Contains(x), Resolve = copies => r.Resolve(copies, ConfusionMode.CW) };
        var got = p.AddText($"CQ TEST {bad} {bad} ");
        _out.WriteLine(string.Join("; ", got.Select(g => $"{g.Call} {g.Why} letto «{g.Decoded}» {g.Confidence:0.00} {(g.Uncertain ? "?" : "")}")));
        Assert.Contains(got, g => g.Call == c && g.Decoded == bad && !g.Uncertain);
        var plain = new CwCallPicker { Known = x => r.Scp!.Contains(x) };
        Assert.DoesNotContain(plain.AddText($"CQ TEST {bad} {bad} "), g => g.Call == c);
    }

    // ------------------------------------------------------------------ banco rapido (audio sintetico)

    [Fact]
    public void Banco_Cw_NonPeggiora()
    {
        foreach (var sc in CallBench.CwScenarios.Where(s => s.Name.Contains("+3 dB") || s.Name.Contains("QSB")))
        {
            var st = CallBench.RunMany(sc, new[] { 1, 2 })["CW"];
            _out.WriteLine($"{sc.Name}: grezzo {st.RawOk}/{st.Total}, resolver {st.ResOk}, band map {st.SpotOk}, falsi {st.FalseFix}, nuovi {st.NewRawOk}→{st.NewResOk}/{st.NewTotal}");
            Assert.True(st.ResOk >= st.RawOk, sc.Name);
            Assert.True(st.SpotOk >= st.ResOk, sc.Name);
            Assert.Equal(0, st.FalseFix);
            Assert.True(st.NewResOk >= st.NewRawOk, sc.Name);
        }
    }

    [Fact]
    public void Banco_Rtty_NonPeggiora()
    {
        var sc = CallBench.RttyScenarios.First(s => s.Name.Contains("-12 dB"));
        var st = CallBench.RunMany(sc, new[] { 1 })["RTTY C"];
        _out.WriteLine($"{sc.Name}: grezzo {st.RawOk}/{st.Total}, resolver {st.ResOk}, band map {st.SpotOk}, falsi {st.FalseFix}, nuovi {st.NewRawOk}→{st.NewResOk}/{st.NewTotal}");
        Assert.True(st.ResOk >= st.RawOk);
        Assert.Equal(0, st.FalseFix);
        Assert.True(st.NewResOk >= st.NewRawOk);
    }
}
