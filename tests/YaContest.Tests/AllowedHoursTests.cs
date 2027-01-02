// YA-CONTEST — GPL-3.0-or-later
// Ore ammesse superate in HF: punteggio delle sole ore ammesse accanto al totale, con le definizioni vere dei contest.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class AllowedHoursTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
    static ScoringEngine Eng(string id, string call = "IC8TEM") => new(Def(id), new StationInfo { Call = call }, Cty);

    const string Solo = "SINGLE-OP NON-ASSISTED ALL LOW CW ONE FIXED";
    static readonly DateTime Wpx = new(2026, 5, 30, 0, 0, 0, DateTimeKind.Utc);      // CQ WPX CW 2026
    static readonly DateTime Rtty = new(2027, 1, 2, 18, 0, 0, DateTimeKind.Utc);     // ARRL RTTY Roundup 2027

    static Qso Q(DateTime t, int n, Mode mode = Mode.CW) => new()
    {
        Id = n + 1, TimeUtc = t, Band = "20", FreqKHz = 14025, Mode = mode, Call = $"DL{n % 10}{(char)('A' + n / 10 % 26)}{(char)('A' + n / 260 % 26)}X",
        SentRst = "599", SentExch = "599 001", RcvdRst = "599", RcvdExch = new[] { "599", "001" },
    };

    /// <summary>Un QSO ogni 10 minuti in ogni tratto (minuti dall'inizio, estremi compresi).</summary>
    static List<Qso> Log(DateTime t0, Mode mode, params (int From, int To)[] runs)
    {
        var l = new List<Qso>();
        foreach (var (a, b) in runs) for (int m = a; m <= b; m += 10) l.Add(Q(t0.AddMinutes(m), l.Count, mode));
        return l;
    }

    static AllowedHours? Of(ScoringEngine e, List<Qso> log, string cat, AllowedHours? last = null) => AllowedHours.Compute(e, log, Array.Empty<Qtc>(), cat, null, last);

    [Fact]
    public void Wpx_40OreDiFila_ContaLePrime36()
    {
        var log = Log(Wpx, Mode.CW, (0, 2390));
        var e = Eng("CQWPXCW");
        var all = e.Score(log);
        var h = Of(e, log, Solo)!;
        Assert.Equal(36, h.MaxHours);
        Assert.Equal(Wpx.AddHours(36), h.CutoffUtc);
        Assert.Equal(24, h.ExcludedQsos);
        Assert.Equal(216, h.Score.Qsos);
        Assert.Equal(Eng("CQWPXCW").Score(Log(Wpx, Mode.CW, (0, 2150))).Score, h.Score.Score);
        Assert.InRange(h.Score.Score, 1, all.Score - 1);
        Assert.Equal(240, log.Count(q => q.Counts));   // il log resta com'è
        Assert.Contains("24 QSO dopo le 12:00 UTC del 31/05", h.Text());
        // nella definizione non c'è scritto che contano le prime 36: il programma non lo dice
        Assert.False(h.FirstHoursCount);
        Assert.Contains("decide l'organizzatore", h.Explain());
    }

    [Fact]
    public void EntroLeOre_Niente()
    {
        Assert.Null(Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 2150)), Solo));
        Assert.Null(Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 600)), Solo));
        Assert.Null(Of(Eng("CQWPXCW"), new List<Qso>(), Solo));
        // 46 ore dal primo all'ultimo, ma 15 di pausa
        Assert.Null(Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 1000), (1900, 2760)), Solo));
    }

    /// <summary>La pausa minima è quella del regolamento: 59 minuti liberi non bastano, 60 sì.</summary>
    [Fact]
    public void PausaMinima()
    {
        Assert.NotNull(Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 1080), (1140, 2210)), Solo));
        Assert.Null(Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 1080), (1141, 2211)), Solo));
    }

    [Fact]
    public void PausaLunga_IlLimiteSiSposta()
    {
        var h = Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 1190), (1680, 2750)), Solo)!;   // 1191 minuti, poi 969
        Assert.Equal(Wpx.AddMinutes(1680 + 969), h.CutoffUtc);
        Assert.Equal(11, h.ExcludedQsos);
    }

    /// <summary>ARRL RTTY: di tre pause buone valgono le due più lunghe, l'altra è attività.</summary>
    [Fact]
    public void ArrlRtty_DuePauseAlMassimo()
    {
        const string cat = "SINGLE-OP NON-ASSISTED ALL LOW RTTY ONE FIXED";
        var log = Log(Rtty, Mode.RTTY, (0, 590), (720, 1260), (1310, 1500), (1560, 1790));
        var h = Of(Eng("ARRLRTTY"), log, cat)!;
        Assert.Equal(24, h.MaxHours);
        Assert.Equal(591 + 781 + 231, h.OnMinutes);
        Assert.Equal(Rtty.AddMinutes(1560 + 68), h.CutoffUtc);
        Assert.Equal(17, h.ExcludedQsos);
        Assert.True(h.FirstHoursCount);
        Assert.Contains("conta solo le prime 24 ore", h.Explain());
        Assert.Null(Of(Eng("ARRLRTTY"), log, "MULTI-OP ASSISTED ALL LOW RTTY ONE FIXED"));
    }

    /// <summary>I QSO aggiunti dopo il limite non fanno ricontare; uno aggiunto prima sì.</summary>
    [Fact]
    public void QsoInCoda_IlPunteggioNonSiRiconta()
    {
        var e = Eng("CQWPXCW");
        var log = Log(Wpx, Mode.CW, (0, 2390));
        var a = Of(e, log, Solo)!;
        log.Add(Q(Wpx.AddMinutes(2400), log.Count));
        var b = Of(e, log, Solo, a)!;
        Assert.Same(a.Score, b.Score);
        Assert.Equal(25, b.ExcludedQsos);
        log.Add(Q(Wpx.AddMinutes(5), log.Count));
        var c = Of(e, log, Solo, b)!;
        Assert.NotSame(b.Score, c.Score);
        Assert.Equal(217, c.Score.Qsos);
    }

    /// <summary>Il Classic ha la sua riga: qui contano le ore della categoria (36 nel WPX, nessun limite nel CQ WW).</summary>
    [Fact]
    public void Classic_ContanoLeOreDellaCategoria()
    {
        Assert.Equal(36, Of(Eng("CQWPXCW"), Log(Wpx, Mode.CW, (0, 2390)), Solo + " CLASSIC")!.MaxHours);
        Assert.Null(Of(Eng("CQWWCW"), Log(new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc), Mode.CW, (0, 2800)), Solo + " CLASSIC"));
    }

    [Fact]
    public void QsoDiProvaDellaSeraPrima_NonSpostanoLInizio()
    {
        var log = Log(Wpx, Mode.CW, (-300, -280), (0, 2390));
        Assert.Equal(Wpx.AddHours(36), Of(Eng("CQWPXCW"), log, Solo)!.CutoffUtc);
    }

    [Theory]
    [InlineData("CQWPXCW", "MULTI-OP ASSISTED ALL HIGH CW ONE FIXED")]
    [InlineData("LABREDX", "MULTI-OP ASSISTED ALL HIGH CW ONE FIXED")]    // somiglia di più a SOAB-HP, che ne ha 36
    [InlineData("CQWPXCW", "CHECKLOG ALL HIGH CW ONE FIXED")]
    [InlineData("TRCDX", "MULTI-OP ASSISTED ALL HIGH MIXED ONE FIXED")]
    public void SenzaLimiteProprio_Niente(string id, string cat)
    {
        var def = Def(id);
        var t0 = ContestPeriod.Find(def, cat, new[] { Q(Wpx.AddHours(12), 0) })?.Start ?? Wpx;
        Assert.Null(Of(Eng(id), Log(t0, Mode.CW, (0, (int)(def.Rules!.Timing!.DurationHours!.Value * 60) - 10)), cat));
    }

    /// <summary>PODXS: conta un blocco di 6 ore scelto dall'operatore, non le prime 6.</summary>
    [Fact]
    public void BloccoScelto_NonSiCalcola() =>
        Assert.Null(Of(Eng("PODXS40"), Log(new(2026, 7, 4, 20, 0, 0, DateTimeKind.Utc), Mode.PSK, (0, 1000)), "SINGLE-OP ALL LOW DIGI"));

    /// <summary>Coupe du REF: le 28 ore sono dei francesi. UBA: le 6 ore sono dei belgi, agli altri il limite è solo in QRP.</summary>
    [Fact]
    public void CategorieRiservate()
    {
        var log = Log(new(2027, 1, 30, 6, 0, 0, DateTimeKind.Utc), Mode.CW, (0, 2100));
        Assert.Null(Of(Eng("REFCW"), log, Solo));
        Assert.Equal(28, Of(Eng("REFCW", "F5ABC"), log, Solo)!.MaxHours);
        var it = Eng("UBADXCW").MyTypes; var on = Eng("UBADXCW", "ON4XYZ").MyTypes;
        Assert.Equal("CLP", RulesChecker.MatchCategory(Def("UBADXCW"), Solo, it)?.Id);
        Assert.Equal("E", RulesChecker.MatchCategory(Def("UBADXCW"), Solo.Replace("LOW", "QRP"), it)?.Id);
        Assert.Equal("ON-BL", RulesChecker.MatchCategory(Def("UBADXCW"), Solo + " 12-HOURS", on)?.Id);
    }

    /// <summary>WAE: un QTC mandato oltre le 36 ore è attività oltre il limite e resta fuori dal conto.</summary>
    [Fact]
    public void Wae_ContanoAncheIQtc()
    {
        var t0 = new DateTime(2026, 8, 8, 0, 0, 0, DateTimeKind.Utc);
        var log = Log(t0, Mode.CW, (0, 2150));
        var qtc = new[] { new Qtc { Id = 1, TimeUtc = t0.AddMinutes(2200), Band = "20", Mode = Mode.CW, QsoCall = "DL1ABC", QsoNr = "1", QsoTime = "0000", Group = "1/1" } };
        Assert.Null(AllowedHours.Compute(Eng("WAECW"), log, Array.Empty<Qtc>(), Solo));
        var h = AllowedHours.Compute(Eng("WAECW"), log, qtc, Solo)!;
        Assert.Equal((0, 1), (h.ExcludedQsos, h.ExcludedQtcs));
        Assert.Equal("1 QTC", h.Over);
        Assert.Empty(h.Keep(qtc));
    }

    /// <summary>Le voci nuove delle definizioni sono scritte bene e stanno solo dove servono.</summary>
    [Fact]
    public void Definizioni()
    {
        foreach (var f in Directory.GetFiles(Path.Combine(Root(), "data", "contests"), "*.json"))
        {
            var d = ContestDefinition.FromJson(File.ReadAllText(f));
            if (d.Rules is not { } r) continue;
            Assert.True(r.Timing?.OverHours is null or "first" or "block" && (r.Timing?.OverHours == null || r.Timing.MaxOperatingHours != null), d.Id);
            foreach (var c in r.Categories)
            {
                Assert.True(c.OverHours == null || c.OverHours is "first" or "block" && c.MaxOperatingHours != null, $"{d.Id} {c.Id}");
                Assert.True(c.For == null || d.StationTypes.ContainsKey(c.For.TrimStart('!')), $"{d.Id} {c.Id}: {c.For}");
            }
        }
    }

    /// <summary>Una banda sola dove il regolamento ha solo ALL: le 24 ore restano. Vinceva l'overlay «Antenne limitate», che ha il solo operatore e nessuna ora.</summary>
    [Theory]
    [InlineData("SINGLE-OP 20M HIGH", "SOHP")]
    [InlineData("SINGLE-OP 20M LOW", "SOLP")]
    [InlineData("SINGLE-OP ALL HIGH", "SOHP")]
    [InlineData("SINGLE-OP ASSISTED 20M HIGH RTTY ONE FIXED", "SOUHP")]
    [InlineData("SINGLE-OP", "LIMITED-ANT")]                // senza potenza non si sceglie a caso una riga con le ore
    [InlineData("MULTI-OP 20M HIGH", "MSHP")]
    public void ArrlRtty_BandaSola_LeOreRestano(string cat, string id)
    {
        Assert.Equal(id, RulesChecker.MatchCategory(Def("ARRLRTTY"), cat)?.Id);
        Assert.Equal(id.StartsWith("SO") ? 24d : (double?)null, TimeLimits.For(Def("ARRLRTTY"), cat)?.MaxOperatingHours);
    }

    /// <summary>«NL» dal Labrador già deciso: conta anche nel punteggio delle sole ore ammesse, che lavora su una copia dei QSO.</summary>
    [Fact]
    public void ArrlRtty_LabradorDecisoContaAncheNelleOreAmmesse()
    {
        double Mults(string? code)
        {
            var log = Log(Rtty, Mode.RTTY, (0, 590), (720, 1260), (1310, 1500), (1560, 1790));
            log[3].Call = "VO2AC"; log[3].RcvdExch = new[] { "599", "NL" }; log[3].RcvdAs = code;
            return Of(Eng("ARRLRTTY"), log, "SINGLE-OP NON-ASSISTED ALL LOW RTTY ONE FIXED")!.Score.Mults;
        }
        Assert.Equal(Mults(null) + 1, Mults("LB"));
    }

    /// <summary>ARRL RTTY, terza pausa: il programma non la dice «già valida», perché riprendendo diventa attività.</summary>
    [Fact]
    public void TerzaPausaInCorso()
    {
        var lim = TimeLimits.For(Def("ARRLRTTY"), "SINGLE-OP NON-ASSISTED ALL LOW RTTY ONE FIXED");
        var log = new[] { 0, 60, 120 }.Select((m, i) => Q(Rtty.AddMinutes(m), i, Mode.RTTY)).ToList();
        TimeReport R(List<Qso> l, int now) => OperatingTimeCalc.Compute(lim, l, null, null, Rtty.AddMinutes(now), Rtty);
        var terza = R(log, 160);
        Assert.True(terza.Current!.Extra);
        Assert.Contains(terza.Hints, h => h.Contains("già usate"));
        Assert.DoesNotContain(terza.Hints, h => h.Contains("già valida"));
        Assert.False(R(log, 200).Current!.Extra);                          // più lunga delle altre: prende il posto della più corta
        Assert.False(R(log.Take(2).ToList(), 100).Current!.Extra);         // la seconda è ammessa
        Assert.True(R(log, 130).Current!.Extra);                           // «oltre le pause ammesse» anche se è ancora corta, come nella 0.9.12 (PauseGuardTests)
    }
}
