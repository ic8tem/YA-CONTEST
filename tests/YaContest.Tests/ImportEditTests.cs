// YA-CONTEST — GPL-3.0-or-later
// Reimportare il proprio log, campi della finestra «Modifica QSO», lunghezze ADIF in byte.
using System.Text;
using Xunit;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class ImportEditTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 8, 0, 0, DateTimeKind.Utc);
    static Qso Q(double sec, string call = "DL1ABC", string band = "20", Mode mode = Mode.CW) => new()
    {
        TimeUtc = T0.AddSeconds(sec), Band = band, FreqKHz = Band.FromName(band)!.LowKHz + 20, Mode = mode, Call = call, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" },
    };
    static readonly StationInfo Me = new() { Call = "IC8TEM", Locator = "JN70CN" };

    [Fact]
    public void ReimportareIlProprioLog_NonAggiungeNiente()
    {
        var log = new List<Qso> { Q(12.345), Q(75.5, "K1ABC"), Q(200, "F5ABC", mode: Mode.SSB), Q(310, "OK1ABC", mode: Mode.FT8), Q(400, "S51AA", "40", Mode.RTTY) };
        Assert.Empty(ImportMatch.NotYetIn(log, CabrilloReader.Parse(CabrilloWriter.Write(Me, new CabrilloOptions { Contest = "CQ-WW-CW" }, log)).Qsos));
        Assert.Empty(ImportMatch.NotYetIn(log, AdifReader.Parse(AdifWriter.Write(Me, new AdifOptions(), log))));
    }

    [Fact]
    public void DueQsoVeriNelloStessoMinuto_NonSiPerdono()
    {
        var a = Q(5); var b = Q(40);
        // nel log uno solo dei due: l'altro entra, e dall'ADIF è proprio quello che manca
        Assert.Equal(b, Assert.Single(ImportMatch.NotYetIn(new[] { Q(5) }, new[] { a, b })));
        Assert.Single(ImportMatch.NotYetIn(new[] { Q(5) }, new[] { Q(0), Q(0) }));
        // altra banda, altro modo, altro minuto, altro nominativo: sono altri QSO
        Assert.Equal(4, ImportMatch.NotYetIn(new[] { Q(5) }, new[] { Q(5, band: "40"), Q(5, mode: Mode.SSB), Q(65), Q(5, "DL1ABD") }).Count);
    }

    // ------------------------------------------------------------------ Modifica QSO

    static readonly string[] Hf = { "160", "80", "40", "20", "15", "10" };

    [Theory]
    [InlineData("14025.5", 14025.5, "20")]
    [InlineData("14.025", 14025, "20")]        // MHz
    [InlineData("7,012", 7012, "40")]
    [InlineData("1840", 1840, "160")]
    [InlineData("3.5", 3500, "80")]
    [InlineData("", 0, "15")]                  // non nota: resta la banda di prima
    [InlineData("0.0", 0, "15")]
    public void Frequenza_Accettata(string t, double khz, string band) => Assert.Equal((khz, band), QsoEdit.Freq(t, "15", Hf));

    [Fact]
    public void Frequenza_VhfInMHz_EStessoNumeroInDueBande()
    {
        Assert.Equal((144300d, "2"), QsoEdit.Freq("144.300", "2", new[] { "2", "70cm" }));
        Assert.Equal((3500d, "80"), QsoEdit.Freq("3500", "80", Hf));
        Assert.Equal((3400000d, "9cm"), QsoEdit.Freq("3400", "23cm", new[] { "23cm", "9cm" }));
    }

    [Theory]
    [InlineData("14.025.5")] [InlineData("abc")] [InlineData("13000")] [InlineData("-14025")] [InlineData("9")]
    public void Frequenza_Rifiutata(string t) => Assert.Null(QsoEdit.Freq(t, "20", Hf));

    [Theory]
    [InlineData("2026-10-24 18:05:09", "2026-10-24T18:05:09")]
    [InlineData("2026-10-24 18:05", "2026-10-24T18:05:00")]
    [InlineData("24/10/2026 18:05", "2026-10-24T18:05:00")]
    [InlineData("18:05", "2026-11-28T18:05:00")]   // sola ora: la data resta
    public void Ora_Accettata(string t, string atteso)
    {
        var d = QsoEdit.Time(t, T0);
        Assert.Equal(DateTime.Parse(atteso), d); Assert.Equal(DateTimeKind.Utc, d!.Value.Kind);
    }

    [Theory]
    [InlineData("")] [InlineData("25:00")] [InlineData("2026-13-01 10:00")] [InlineData("ieri")] [InlineData("2026-10-24")]
    public void Ora_Rifiutata(string t) => Assert.Null(QsoEdit.Time(t, T0));

    // ------------------------------------------------------------------ ADIF

    [Fact]
    public void Adif_LunghezzeInByte_ESiRilegge()
    {
        var q = Q(0); q.Comment = "Nicolò è a Forlì 🎉"; var log = new[] { q, Q(60, "K1ABC") };
        var text = AdifWriter.Write(Me, new AdifOptions(), log);
        // un programma che conta i byte: dopo ogni valore deve trovarsi su uno spazio
        var bytes = Encoding.UTF8.GetBytes(text); int n = Encoding.UTF8.GetByteCount(q.Comment);
        Assert.Contains($"<COMMENT:{n}>", text);
        int at = Encoding.UTF8.GetByteCount(text[..text.IndexOf("<COMMENT:", StringComparison.Ordinal)]) + $"<COMMENT:{n}>".Length;
        Assert.Equal(q.Comment, Encoding.UTF8.GetString(bytes, at, n));
        var back = AdifReader.Parse(text);
        Assert.Equal(new[] { q.Comment, "" }, back.Select(x => x.Comment));
        Assert.Equal("K1ABC", back[1].Call);
    }

    [Theory]
    [InlineData("<EOH><COMMENT:6>Nicolò <CALL:5>K1ABC <EOR>", "Nicolò")]       // i nostri file di prima: caratteri
    [InlineData("<EOH><COMMENT:7>Nicolò <CALL:5>K1ABC <EOR>", "Nicolò")]       // byte
    [InlineData("<EOH><COMMENT:7>Nicolò<CALL:5>K1ABC<EOR>", "Nicolò")]
    [InlineData("<EOH><COMMENT:10>però città\r\n<CALL:5>K1ABC <EOR>", "però città")]
    [InlineData("<EOH><COMMENT:12>però città\r\n<CALL:5>K1ABC <EOR>", "però città")]
    [InlineData("<EOH><CALL:5>K1ABC <COMMENT:6>Nicolò", null)]
    public void Adif_SiLeggonoIFileVecchiEINuovi(string text, string? nota)
    {
        var r = AdifReader.ParseRecords(text);
        if (nota == null) { Assert.Empty(r); return; }
        Assert.Equal(nota, r[0]["COMMENT"].Trim());
        Assert.Equal("K1ABC", r[0]["CALL"]);
    }
}
