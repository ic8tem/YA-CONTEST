// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>«NL» dal Labrador (si chiede), territori canadesi nelle sezioni ARRL, paesi in più dell'NCCC Sprint, scadenze HRS 2027 e OK-OM DX CW.</summary>
public class CodeQuestionTests
{
    static readonly DateTime Start = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static ScoringEngine Engine(string id, string my = "IK8ABC") => new(Def(id), new StationInfo { Call = my }, SimWorld.Instance.Cty);
    static int Index(ScoringEngine e, string call, string field) => e.FieldsFor(call).ToList().FindIndex(f => f.Id == field);

    static Qso Q(ScoringEngine e, string call, string field, string value)
    {
        var d = e.Def;
        return new Qso
        {
            Call = call, Band = d.Bands[0], TimeUtc = Start, Mode = d.Modes.Contains("CW") ? Mode.CW : d.Modes.Contains("RTTY") ? Mode.RTTY : Mode.SSB,
            RcvdExch = e.FieldsFor(call).Select(f => f.Id == field ? value : f.Kind == "rst" ? "599" : f.Kind == "cqzone" ? "2" : "1").ToArray(),
        };
    }

    /// <summary>I moltiplicatori dati dal campo, nell'ordine del log.</summary>
    static string[] Mults(ScoringEngine e, string field, params Qso[] log)
    {
        e.Score(log);
        var labels = e.Def.Mults.Where(m => m.Source == "rcvd:" + field).Select(m => m.Label + " ").ToList();
        return log.SelectMany(q => q.NewMults).Select(m => labels.FirstOrDefault(m.StartsWith) is { } l ? m[l.Length..] : "").Where(x => x.Length > 0).ToArray();
    }

    // ------------------------------------------------------------------ NL: Labrador o Terranova

    public static IEnumerable<object[]> Separati => new[]
    {
        new object[] { "ARRLDXCW", "st", "LB", "NF" }, new object[] { "ARRLDXSSB", "st", "LB", "NF" }, new object[] { "ARRL10", "st", "LB", "NF" }, new object[] { "ARRLRTTY", "st", "LB", "NF" },
        new object[] { "CQWWRTTY", "qth", "LB", "NF" }, new object[] { "CQ160CW", "sp", "VO2", "VO1" }, new object[] { "CQ160SSB", "sp", "VO2", "VO1" },
    };

    [Theory, MemberData(nameof(Separati))]
    public void NlDalLabrador_SiChiede_ENelFrattempoNienteMoltiplicatore(string id, string field, string labrador, string terranova)
    {
        var e = Engine(id);
        var q = Q(e, "VO2AC", field, "NL");
        Assert.Empty(Mults(e, field, q));
        var ask = e.QuestionFor(q)!;
        Assert.True(ask.Open);
        Assert.Equal("NL da VO2AC: Labrador o Terranova?", ask.Text);
        Assert.Contains(RiskyQsos.Find(e, new[] { q }, null), r => r.Reasons.Contains(ask.Review));

        foreach (var (key, code) in new[] { ("D1", labrador), ("D2", terranova) })
        {
            var a = CodeQuestion.With(q, ask.ByShortcut(key, true)!.Code);
            Assert.Equal(new[] { code }, Mults(e, field, a));
            Assert.Equal(code, e.QuestionFor(a)!.Answer);
            Assert.DoesNotContain(RiskyQsos.Find(e, new[] { a }, null), r => r.Reasons.Any(x => x.StartsWith("NL da ")));
            int i = Index(e, "VO2AC", field);
            Assert.Equal("NL", a.RcvdExch[i]); Assert.Equal("NL", e.RcvdWithPaddedSerials(a)[i]);   // nel log e nel Cabrillo resta quello ricevuto
            Assert.False(QsoEdit.Same(q, a));
        }
        Assert.Null(q.RcvdAs);   // si lavora su una copia
    }

    [Theory, MemberData(nameof(Separati))]
    public void ChiSiCapisce_NonFaDomande(string id, string field, string labrador, string terranova)
    {
        var e = Engine(id);
        foreach (var (call, v) in new[] { ("VO2AA", "LB"), ("VO2AA", "NF"), ("VO2AA", labrador), ("VO1AA", "NL"), ("VE2AA", "NL"), ("VO2AA", ""), ("K1ABC", "MA") })
            Assert.Null(e.QuestionFor(Q(e, call, field, v)));
        foreach (var call in new[] { "VO2AC/P", "VO2AC/QRP", "VD2X" }) Assert.NotNull(e.QuestionFor(Q(e, call, field, "nl")));
        // due risposte diverse sono due moltiplicatori; la Terranova vera non si nasconde dietro un NL da decidere
        Assert.Equal(new[] { terranova, labrador }, Mults(e, field, Q(e, "VO2AA", field, "NL"), Q(e, "VO1AA", field, "NL"), CodeQuestion.With(Q(e, "VO2BB", field, "NL"), labrador)));
    }

    /// <summary>In gara si scrive già il nominativo dopo («LZ…», «TM…»): nessun tasto senza Alt sceglie, e con Alt solo 1 e 2.</summary>
    [Fact]
    public void ScrivendoIlNominativoDopo_NonSiSceglie()
    {
        var e = Engine("ARRLDXCW"); var ask = e.QuestionFor(Q(e, "VO2AC", "st", "NL"))!;
        var typed = Enumerable.Range('A', 26).Select(c => ((char)c).ToString()).Concat(Enumerable.Range(0, 10).Select(n => "D" + n))
            .Concat(new[] { "Return", "Enter", "Space", "Escape", "Tab", "Back", "Oem2", "NumPad1", "F1", "Down", "" }).ToList();
        Assert.All(typed, k => Assert.Null(ask.ByShortcut(k, false)));
        Assert.Equal(new[] { "D1", "D2" }, typed.Where(k => ask.ByShortcut(k, true) != null));
    }

    [Fact]
    public void DomandeInFila_UnaAllaVolta_ESenzaQuelleGiaRisolte()
    {
        var e = Engine("ARRLDXCW"); var a = new CodeAsks(); object log1 = new(), log2 = new();
        var log = new[] { "VO2AA", "VO2BB", "VO2CC", "VO2DD" }.Select((c, i) => { var q = Q(e, c, "st", "NL"); q.Id = i + 1; return q; }).ToList();
        string? Now() => a.Now(log1, e, log)?.Ask.Call;
        Assert.Null(Now());
        foreach (var q in log) { a.Add(log1, q.Id); a.Add(log1, q.Id); }
        Assert.Equal("VO2AA", Now()); Assert.Equal("VO2AA", Now());        // resta finché non si sceglie, anche registrando altri QSO
        a.Done(1); Assert.Equal("VO2BB", Now());
        log[1].RcvdAs = "LB"; Assert.Equal("VO2CC", Now());                // decisa da un'altra postazione
        log.RemoveAt(2); Assert.Equal("VO2DD", Now());                     // cancellato
        log[2].RcvdExch[e.FieldsFor("VO2DD").ToList().FindIndex(f => f.Id == "st")] = "LB"; Assert.Null(Now());   // corretto: «LB» si capisce
        log[0].RcvdAs = null; a.Add(log1, 1); Assert.Equal("VO2AA", Now());
        Assert.Null(a.Now(log2, e, log)); Assert.Null(Now());              // aperto un altro log
    }

    /// <summary>La risposta cambia un QSO già contato: il punteggio si aggiorna anche se il resto del log è lo stesso.</summary>
    [Fact]
    public void RispostaDataOCambiata_IlPunteggioSegue()
    {
        var e = Engine("ARRLDXCW"); var q = Q(e, "VO2AC", "st", "NL"); var log = new List<Qso> { Q(e, "K1ABC", "st", "MA"), q };
        Assert.Equal(1, e.Score(log).Mults);
        q.RcvdAs = "LB"; Assert.Equal(2, e.Score(log).Mults); Assert.Contains("LB", string.Join(" ", q.NewMults));
        q.RcvdAs = "NF"; Assert.Equal(2, e.Score(log).Mults); Assert.Contains("NF", string.Join(" ", q.NewMults));
        q.RcvdAs = "XX"; Assert.Equal(1, e.Score(log).Mults);      // una risposta che non c'è fra le due non vale
        q.RcvdAs = null; Assert.Equal(1, e.Score(log).Mults);
        // corretto il nominativo, la vecchia risposta non conta più
        q.RcvdAs = "LB"; q.Call = "VO1AC"; e.Score(log); Assert.Contains("NF", string.Join(" ", q.NewMults));
    }

    [Fact]
    public void DoveNonSiPuoChiedere_UnAvviso()
    {
        var e = Engine("ARRLRTTY"); Qso Nl(string c) => Q(e, c, "st", "NL");
        Assert.Equal("", CodeQuestion.Pending(e, new[] { Nl("VO1AA"), CodeQuestion.With(Nl("VO2AA"), "LB") }));
        Assert.StartsWith("⚠ NL da VO2AA: Labrador o Terranova?", CodeQuestion.Pending(e, new[] { Nl("VO2AA"), Nl("VO1AA") }));
        Assert.StartsWith("⚠ 2 QSO ", CodeQuestion.Pending(e, new[] { Nl("VO2AA"), Nl("VO2BB") }));
        var dupe = Nl("VO2AA"); dupe.IsDupe = true; Assert.Equal("", CodeQuestion.Pending(e, new[] { dupe }));   // un doppio non conta comunque
        Assert.Equal("", CodeQuestion.Pending(Engine("CQWWCW"), new[] { new Qso { Call = "VO2AA", RcvdExch = new[] { "599", "2" } } }));
    }

    [Fact]
    public void LaRispostaSiSalvaColQso_ESenzaNonSiScrive()
    {
        var q = new Qso { Call = "VO2AA", RcvdExch = new[] { "599", "NL" } };
        Assert.DoesNotContain("RcvdAs", System.Text.Json.JsonSerializer.Serialize(q));
        Assert.Equal("LB", CodeQuestion.With(CodeQuestion.With(q, "LB"), "LB").RcvdAs);
        Assert.Equal("VO2AA: NL vale Labrador (LB)", new CodeQuestion("VO2AA", Def("ARRLDXCW").Rcvd.Values.SelectMany(x => x).First(f => f.Ask != null).Ask![0], "LB").Done("LB"));
    }

    // ------------------------------------------------------------------ territori canadesi: TER

    [Theory]
    [InlineData("ARRLSSCW", true)]
    [InlineData("ARRLSSSSB", true)]
    [InlineData("ARRL160", true)]
    [InlineData("ARRLFD", false)]   // il regolamento non dice quale sigla scrivere: resta quella ricevuta
    [InlineData("WFD", false)]
    public void Territori_UnaSezioneSola(string id, bool listCode)
    {
        var e = Engine(id, "K1ABC");
        var log = new[] { Q(e, "VE8AA", "sec", "NT"), Q(e, "VY0AA", "sec", "NU"), Q(e, "VY1AA", "sec", "YT"), Q(e, "VE8BB", "sec", "TER") };
        if (e.Def.Mults.Any(m => m.Source == "rcvd:sec")) Assert.Equal(new[] { "TER" }, Mults(e, "sec", log));
        foreach (var (q, got) in log.Zip(new[] { "NT", "NU", "YT", "TER" }))
        {
            int i = Index(e, q.Call, "sec");
            Assert.Equal("TER", e.FieldsFor(q.Call)[i].Canonical(q.RcvdExch[i]));
            Assert.DoesNotContain(RiskyQsos.OffListWarnings(e, q.Call, q.RcvdExch, SimWorld.Instance.Lists), w => w.Contains(" " + got + " "));
            Assert.Equal(got, q.RcvdExch[i]);                                                  // il log tiene quello ricevuto
            Assert.Equal(listCode ? "TER" : got, e.RcvdWithPaddedSerials(q)[i]);
            Assert.Contains(listCode ? "TER" : got, CabrilloWriter.DefaultRcvd(q, new CabrilloOptions { RcvdExchOf = e.RcvdWithPaddedSerials }));
        }
    }

    // ------------------------------------------------------------------ NCCC Sprint

    [Fact]
    public void Nccc_ContaAncheTrinidadArubaECuracao()
    {
        var e = Engine("NCCCSPRINT", "K1ABC");
        Assert.Equal(new[] { "9Y", "P4", "PJ2", "PJ7" }, Mults(e, "qth", Q(e, "9Y4AA", "qth", "9Y"), Q(e, "9Z4AA", "qth", "9Z"), Q(e, "P40AA", "qth", "P4"), Q(e, "PJ2AA", "qth", "PJ2"), Q(e, "PJ4AA", "qth", "PJ4"),
            Q(e, "PJ7AA", "qth", "PJ7"), Q(e, "YV5AA", "qth", "YV")));
        var it = Engine("NCCCSPRINT");   // dall'Italia valgono solo i QSO col Nord America di questo contest
        Assert.Equal(4, it.Score(new[] { Q(it, "9Y4AA", "qth", "9Y"), Q(it, "P40AA", "qth", "P4"), Q(it, "PJ2AA", "qth", "PJ2"), Q(it, "PJ4AA", "qth", "PJ4"), Q(it, "YV5AA", "qth", "YV") }).Points);
    }

    [Theory]
    [InlineData("NAQPCW", "loc")]
    [InlineData("NASPRINTCW", "qth")]
    [InlineData("NASPRINTSSB", "qth")]
    public void SoloLNccc_LiConta(string id, string field)
    {
        var e = Engine(id);
        var log = new[] { Q(e, "9Y4AA", field, "9Y"), Q(e, "P40AA", field, "P4"), Q(e, "PJ2AA", field, "PJ2") };
        Assert.Empty(Mults(e, field, log));
        Assert.Equal(0, e.Score(log).Points);
    }

    // ------------------------------------------------------------------ scadenze

    /// <summary>HRS 2027: primo mercoledì alle 23:59 UTC; 48 ore per chi manda lo stesso log del 9A Activity. OK-OM DX CW 2026: 22 novembre 23:59 UTC.</summary>
    [Theory]
    [InlineData("HRSZAGREBFM", "2027-03-07 14:00", "2027-03-10 23:59")]
    [InlineData("HRSBJELOVAR", "2027-09-26 10:00", "2027-09-29 23:59")]
    [InlineData("HRSPOLJANAFM", "2027-10-17 12:00", "2027-10-20 23:59")]
    [InlineData("HRSBROD", "2027-02-21 12:00", "2027-02-23 11:59")]
    [InlineData("HRSZAGREBUKV", "2027-03-21 12:00", "2027-03-23 11:59")]
    [InlineData("HRSPOKUPLJE", "2027-05-16 12:00", "2027-05-18 11:59")]
    [InlineData("HRSANTUNOVO", "2027-06-20 12:00", "2027-06-22 11:59")]
    [InlineData("HRSOTOKIVANIC", "2027-07-18 12:00", "2027-07-20 11:59")]
    [InlineData("OKOMDXCW", "2026-11-15 12:00", "2026-11-22 23:59")]
    public void Scadenze(string id, string end, string expected) =>
        Assert.Equal(expected, ContestPeriod.Deadline(Def(id), DateTime.SpecifyKind(DateTime.Parse(end, System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc))?.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture));

    /// <summary>OK-OM DX CW, punto 14: annullati anche i QSO con la Terra di Francesco Giuseppe, che cty.dat tiene separata dalla Russia.</summary>
    [Fact]
    public void OkOmCw_AnchePerR1FJ_ZeroPunti()
    {
        var e = Engine("OKOMDXCW");
        var log = new[] { "UA3ABC", "RI1FJ", "EU1AA" }.Select(c => new Qso { Call = c, Band = "20", Mode = Mode.CW, TimeUtc = Start, RcvdExch = new[] { "599", "001" } }).ToArray();
        var r = e.Score(log);
        Assert.Equal((0, 0), (r.Points, r.Mults));
    }
}
