// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class CallVerifierTests
{
    static readonly DateTime T0 = new(2026, 12, 25, 10, 0, 0, DateTimeKind.Utc);
    readonly CallVerifier _v = new();
    CallVerdict C(string call, double khz, bool? known, int sec, bool rep = true, bool cq = true, bool pfx = true, string mode = "CW") => _v.Check(call, mode, khz, known, pfx, rep, cq, T0.AddSeconds(sec), out _wrong);
    List<string> _wrong = new();

    [Fact]
    public void Conosciuto_verificato_prefisso_inesistente_scartato()
    {
        Assert.Equal(CallVerdict.Verified, C("IK1ABC", 14021, true, 0, rep: false, cq: false));
        Assert.Equal(CallVerdict.Rejected, C("QZ1ABC", 14025, null, 0, pfx: false));
    }

    [Fact]
    public void Sconosciuto_letto_una_volta_si_scarta_ripetuto_resta_da_verificare()
    {
        Assert.Equal(CallVerdict.Rejected, C("DL9ZZX", 14030, false, 0, rep: false));
        Assert.Equal(CallVerdict.ToCheck, C("DL9ZZX", 14030, false, 10));
    }

    [Fact]
    public void Risentito_nel_tempo_diventa_verificato()
    {
        Assert.Equal(CallVerdict.ToCheck, C("DL9ZZX", 14030.0, false, 0));
        Assert.Equal(CallVerdict.ToCheck, C("DL9ZZX", 14030.0, false, 2));   // la stessa chiamata non conta due volte
        Assert.Equal(CallVerdict.ToCheck, C("DL9ZZX", 14030.1, false, 40));
        Assert.Equal(CallVerdict.Verified, C("DL9ZZX", 14030.1, false, 80));
        Assert.True(_v.IsVerified("DL9ZZX"));
    }

    [Fact]
    public void Copia_sbagliata_di_una_stazione_verificata_si_scarta_solo_li()
    {
        C("IK1ABC", 14021, true, 0);
        Assert.Equal(CallVerdict.Rejected, C("IT1ABC", 14021.1, false, 5));
        Assert.Equal(CallVerdict.Rejected, C("IK1AB", 14021.1, false, 6));
        Assert.Equal(CallVerdict.Verified, C("IK1ABD", 14021.1, true, 7));      // è in un elenco: è un altro
        Assert.Equal(CallVerdict.ToCheck, C("IT1ABC", 14028, false, 8));        // altra frequenza
        Assert.Equal(CallVerdict.ToCheck, C("IT1ABC", 14021, false, 9, mode: "RTTY"));
    }

    [Fact]
    public void Quando_arriva_quello_giusto_le_copie_sbagliate_si_tolgono()
    {
        C("IK1ABS", 14021, false, 0);
        Assert.Equal(CallVerdict.Verified, C("IK1ABC", 14021.05, true, 5));
        Assert.Equal(new[] { "IK1ABS" }, _wrong);
    }

    [Fact]
    public void Senza_elenchi_basta_la_ripetizione()
    {
        Assert.Equal(CallVerdict.ToCheck, C("OK2XYZ", 7010, null, 0, rep: false));
        Assert.Equal(CallVerdict.Verified, C("OK2XYZ", 7010, null, 10));
    }

    [Theory]
    [InlineData("IK1ABC", "IK1ABD", true)]
    [InlineData("IK1ABC", "IK1AC", true)]
    [InlineData("IK1ABC", "K1ABC", true)]
    [InlineData("IK1ABC/P", "IK1ABC", false)]
    [InlineData("IK1ABC", "IK2ABD", false)]
    [InlineData("IK1ABC", "IK1ABC", false)]
    public void Somiglianza(string a, string b, bool si) { Assert.Equal(si, CallVerifier.Similar(a, b)); Assert.Equal(si, CallVerifier.Similar(b, a)); }

    [Theory]
    [InlineData("IK1ABCCQ", "IK1ABC CQ")]
    [InlineData("TESTIK1ABC", "TEST IK1ABC")]
    [InlineData("CQIK1ABC", "CQ IK1ABC")]
    [InlineData("IK1ABCTEST", "IK1ABC TEST")]
    [InlineData("CQ7ABC", "CQ7ABC")]
    [InlineData("IK1XCQ", "IK1XCQ")]
    [InlineData("IK1ABC", "IK1ABC")]
    [InlineData("TEST", "TEST")]
    public void Parole_attaccate(string w, string want) => Assert.Equal(want, string.Join(" ", SkimmerCalls.SplitGlued(w)));

    [Fact]
    public void Chi_continua_a_chiamare_si_segnala_di_nuovo()
    {
        var k = new SkimmerCalls(); int n = 0;
        for (int i = 0; i < 12; i++) foreach (var w in "CQ TEST IK1ABC IK1ABC".Split(' ')) n += k.AddWord(w).Count;
        Assert.InRange(n, 4, 7);
    }
}
