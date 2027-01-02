using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>Scrittura libera come TACLog: «IC8FAX JN70CN 59R 014» in qualsiasi ordine, ogni pezzo nel suo campo.</summary>
public class FreeLineTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static readonly Dictionary<string, ScoringEngine> Engines = new();
    static ScoringEngine E(string id)
    {
        lock (Engines) return Engines.TryGetValue(id, out var e) ? e
            : Engines[id] = new(ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json"))), new StationInfo { Call = "IC8TST", Locator = "JN70CN", PowerW = 100 }, Cty);
    }

    static LineContext Ctx(string id, Mode mode = Mode.SSB, string byHand = "", string proposed = "", bool scatter = false, string known = "")
    {
        IReadOnlyList<ExchangeField> f = Array.Empty<ExchangeField>();
        return new LineContext
        {
            Fields = call => f = E(id).FieldsFor(call.Length >= 2 ? call : "XX0XX", Array.Empty<string>()).ToList(), Mode = mode, InList = (l, v) => Lists.IsValid(l, v), Scatter = scatter,
            ByHand = i => byHand.Split(' ').Contains(f[i].Id), Known = c => c == known,
            Proposed = i => proposed.StartsWith(f[i].Id + "=", StringComparison.Ordinal) ? proposed[(f[i].Id.Length + 1)..] : null,
        };
    }

    /// <summary>«call=IC8FAX loc=JN70CN nr=014 rst=59», poi «tx=…», «?pezzo» per i non capiti, «~campo» per i dubbi.</summary>
    static string R(string line, LineContext c)
    {
        var r = FreeLine.Parse(line, c);
        var res = new List<string>();
        if (r.Call.Length > 0) res.Add("call=" + r.Call);
        res.AddRange(r.Pieces.Where(p => p.Field >= 0).OrderBy(p => p.Field).Select(p => $"{(p.Doubt ? "~" : "")}{r.Fields[p.Field].Kind}={p.Value}"));
        if (r.SentRst != null) res.Add("tx=" + r.SentRst);
        res.AddRange(r.Unknown.Select(p => "?" + p.Text));
        Assert.All(r.Pieces.Where(p => p.Field == LinePiece.Unknown || p.Doubt), p => Assert.NotEqual("", p.Note));   // mai in silenzio
        return string.Join(" ", res);
    }

    static IEnumerable<string[]> Permute(string[] a) =>
        a.Length <= 1 ? new[] { a } : a.SelectMany((x, i) => Permute(a.Where((_, k) => k != i).ToArray()).Select(p => p.Prepend(x).ToArray()));

    // ------------------------------------------------------------------ ogni ordine, stesso risultato
    [Theory]
    [InlineData("ROMAGNAVHF", Mode.SSB, "IC8FAX JN70CN 59R 014", "call=IC8FAX rst=59 serial=014 locator=JN70CN")]
    [InlineData("ROMAGNAVHF", Mode.SSB, "IC8FAX JN70CN 59 014", "call=IC8FAX rst=59 serial=014 locator=JN70CN")]
    [InlineData("ROMAGNAVHF", Mode.SSB, "IK4XYZ/P JN54AA 52 123", "call=IK4XYZ/P rst=52 serial=123 locator=JN54AA")]
    [InlineData("ROMAGNAVHF", Mode.SSB, "IS0/DL1ABC JM49NG 41R 7", "call=IS0/DL1ABC rst=41 serial=7 locator=JM49NG")]
    [InlineData("ROMAGNAVHF", Mode.SSB, "9A1CAL JN86DM 59R 57S 231", "call=9A1CAL rst=59 serial=231 locator=JN86DM tx=57")]
    [InlineData("ROMAGNAVHF", Mode.SSB, "IC8FAX JN70CN 59014", "call=IC8FAX rst=59 serial=014 locator=JN70CN")]
    [InlineData("ROMAGNAVHF", Mode.SSB, "S59DEM JN75DS 59SR 59SS 045", "call=S59DEM rst=59S serial=045 locator=JN75DS tx=59S")]
    [InlineData("MARCONIVHF", Mode.CW, "OK1XYZ/QRP JO70AA 599 1023", "call=OK1XYZ/QRP rst=599 serial=1023 locator=JO70AA")]
    [InlineData("MARCONIVHF", Mode.CW, "DL1ABC JN48AA 5NN 123", "call=DL1ABC rst=599 serial=123 locator=JN48AA")]
    [InlineData("MARCONIVHF", Mode.CW, "DL1ABC JN48AA 579 88", "call=DL1ABC rst=579 serial=88 locator=JN48AA")]
    [InlineData("MARCONIVHF", Mode.CW, "DL1ABC JN48AA 59914", "call=DL1ABC rst=599 serial=14 locator=JN48AA")]
    [InlineData("MARCONIVHF", Mode.CW, "DL1ABC JN48AA 55A 014", "call=DL1ABC rst=55A serial=014 locator=JN48AA")]
    [InlineData("IAC", Mode.SSB, "IC8FAX JN70CN 59", "call=IC8FAX rst=59 locator=JN70CN")]
    [InlineData("IAC", Mode.SSB, "IC8FAX JN70CN 52", "call=IC8FAX rst=52 locator=JN70CN")]
    [InlineData("IAC", Mode.SSB, "IC8FAX JN70CN 014", "call=IC8FAX locator=JN70CN ?014")]      // qui il numero non c'è
    [InlineData("LAZIOVHF", Mode.SSB, "IK4XYZ JN54AA 59 014 BO", "call=IK4XYZ rst=59 serial=014 locator=JN54AA province=BO")]
    [InlineData("ARI4080", Mode.SSB, "IK4XYZ 59 BO", "call=IK4XYZ rst=59 province=BO")]
    [InlineData("ARIDX", Mode.CW, "IK4XYZ 599 NO", "call=IK4XYZ rst=599 province=NO")]         // Novara, non «NO»
    [InlineData("ARIDX", Mode.CW, "DL1ABC 599 014", "call=DL1ABC rst=599 serial=014")]
    [InlineData("CQWWSSB", Mode.SSB, "K1ABC 59 5", "call=K1ABC rst=59 cqzone=5")]
    [InlineData("CQWWSSB", Mode.SSB, "K1ABC 5905", "call=K1ABC rst=59 cqzone=05")]
    [InlineData("CQWWCW", Mode.CW, "JA1ABC 59925", "call=JA1ABC rst=599 cqzone=25")]
    [InlineData("CQWPXSSB", Mode.SSB, "IR4X 59 2345", "call=IR4X rst=59 serial=2345")]
    [InlineData("IOTA", Mode.SSB, "IC8FAX 59 014 EU031", "call=IC8FAX rst=59 serial=014 iota=EU-031")]
    [InlineData("IOTA", Mode.SSB, "DL1ABC 59 014", "call=DL1ABC rst=59 serial=014")]
    [InlineData("ARRLDXCW", Mode.CW, "K1ABC 599 MA", "call=K1ABC rst=599 state=MA")]
    [InlineData("REFSSB", Mode.SSB, "F6ABC 59 75", "call=F6ABC rst=59 text=75")]                // dipartimento, un elenco di cifre
    [InlineData("ARRLVHFJAN", Mode.SSB, "K1ABC FN42", "call=K1ABC locator4=FN42")]
    [InlineData("ARRLVHFJAN", Mode.SSB, "K1ABC FN42AB", "call=K1ABC locator4=FN42")]
    public void In_qualsiasi_ordine(string id, Mode mode, string line, string expected)
    {
        int n = 0;
        foreach (var p in Permute(line.Split(' '))) { Assert.Equal(expected, R(string.Join(" ", p), Ctx(id, mode))); n++; }
        Assert.Equal(Enumerable.Range(1, line.Split(' ').Length).Aggregate((a, b) => a * b), n);
    }

    [Fact] public void Minuscole_spazi_e_virgole() => Assert.Equal("call=IC8FAX rst=59 serial=014 locator=JN70CN", R("  ic8fax, jn70cn  59r 014 ", Ctx("ROMAGNAVHF")));

    // ------------------------------------------------------------------ rapporto o numero
    [Theory]
    [InlineData("IC8FAX 59 57", "call=IC8FAX rst=59 serial=57")]                  // il rapporto c'è già: 57 è il numero
    [InlineData("IC8FAX 59 59", "call=IC8FAX rst=59 serial=59")]
    [InlineData("IC8FAX 59R 59", "call=IC8FAX rst=59 serial=59")]
    [InlineData("IC8FAX 52 014", "call=IC8FAX rst=52 serial=014")]
    [InlineData("IC8FAX 014 52", "call=IC8FAX rst=52 serial=014")]
    [InlineData("IC8FAX 52 57", "call=IC8FAX ~rst=52 serial=57")]                 // deciso, ma si dice
    [InlineData("IC8FAX 52", "call=IC8FAX ~serial=52")]                           // il rapporto è già 59: è il numero, ma si dice
    [InlineData("IC8FAX 052", "call=IC8FAX serial=052")]
    [InlineData("IC8FAX 52R", "call=IC8FAX rst=52")]
    [InlineData("IC8FAX 21", "call=IC8FAX serial=21")]
    [InlineData("IC8FAX 52 59", "call=IC8FAX ?52 ?59")]                           // quale dei due? si chiede
    [InlineData("IC8FAX 52R 59", "call=IC8FAX rst=52 serial=59")]
    [InlineData("IC8FAX 52 59R", "call=IC8FAX rst=59 serial=52")]
    [InlineData("IC8FAX 5914", "call=IC8FAX ?5914")]                              // 59 e 14, o 5914
    [InlineData("IC8FAX 59 5914", "call=IC8FAX rst=59 serial=5914")]
    [InlineData("IC8FAX 1234", "call=IC8FAX serial=1234")]
    [InlineData("IC8FAX 139", "call=IC8FAX serial=139")]
    public void Rapporto_o_numero(string line, string expected) => Assert.Equal(expected, R(line, Ctx("ROMAGNAVHF")));

    [Theory]
    [InlineData("59S", false, "~rst=59S")]            // come nel campo RST: scatter. Ma in TACLog può voler dire «inviato»: si dice
    [InlineData("59S", true, "rst=59S")]              // in microonde è il rain scatter di tutti i giorni
    [InlineData("59R 52S", false, "rst=59 tx=52")]
    [InlineData("52S 59R", false, "rst=59 tx=52")]
    [InlineData("59 52S", false, "rst=59 ?52S")]
    [InlineData("59SR", false, "rst=59S")] [InlineData("59SS", false, "tx=59S")] [InlineData("59A", false, "rst=59A")] [InlineData("59AS", false, "tx=59A")] [InlineData("59M", false, "rst=59M")]
    public void Lettere_del_rapporto(string line, bool scatter, string expected) => Assert.Equal("call=DL1ABC " + expected, R("DL1ABC " + line, Ctx("ROMAGNAVHF", scatter: scatter)));

    [Fact]
    public void Zona_33_proposta_non_e_un_rapporto()
    {
        var zone = E("CQWWSSB").FieldsFor("EA8ABC", Array.Empty<string>()).First(f => f.Kind == "cqzone").Id;
        Assert.Equal("call=EA8ABC cqzone=33", R("EA8ABC 33", Ctx("CQWWSSB", proposed: zone + "=33")));
        Assert.Equal("call=EA8ABC ~cqzone=33", R("EA8ABC 33", Ctx("CQWWSSB")));
        Assert.Equal("call=EA8ABC rst=55", R("EA8ABC 55", Ctx("CQWWSSB")));       // la zona 55 non esiste
    }

    // ------------------------------------------------------------------ nominativo o locatore
    [Theory]
    [InlineData("JN70CN", "locator=JN70CN")]
    [InlineData("HG75AB JN97AA", "call=HG75AB locator=JN97AA")]                   // forma da locatore, ma ce n'è già un altro
    [InlineData("IC8FAX HG75AB", "call=IC8FAX locator=HG75AB")]
    [InlineData("IC8FAX JN70CZ", "call=IC8FAX ?JN70CZ")]                          // locatore sbagliato, non un secondo nominativo
    [InlineData("JN70CZ IC8FAX", "call=IC8FAX ?JN70CZ")]
    [InlineData("IC8FAX JN70", "call=IC8FAX locator=JN70")]                       // va nel campo: il controllo di sempre dice che ne servono 6
    [InlineData("IC8FAX JN70 JN70CN", "call=IC8FAX locator=JN70CN")]
    [InlineData("IC8FAX JN70CN JN70", "call=IC8FAX locator=JN70CN")]
    [InlineData("IC8FAX DL1ABC", "call=IC8FAX ?DL1ABC")]
    [InlineData("IC8FAX XYZ", "call=IC8FAX ?XYZ")]
    [InlineData("IC8FAX JN7", "call=IC8FAX ?JN7")]
    public void Nominativo_o_locatore(string line, string expected)
    {
        var r = R(line, Ctx("ROMAGNAVHF"));
        Assert.Equal(expected, r.Replace("~", ""));
    }

    [Fact]
    public void Nominativo_con_la_forma_di_un_locatore()
    {
        Assert.Equal("call=HG75AB rst=59 locator=JN97AA", R("JN97AA 59 HG75AB", Ctx("ROMAGNAVHF", known: "HG75AB")));
        Assert.Equal("call=HG75AB rst=59 serial=014", R("59 HG75AB 014", Ctx("CQWPXSSB")));       // senza locatori nel contest non c'è dubbio
    }

    // ------------------------------------------------------------------ riscrivere corregge, l'ambiguo non tocca quello scritto a mano
    [Theory]
    [InlineData("IC8FAX JN70CN 59 014 015", "", "call=IC8FAX rst=59 serial=015 locator=JN70CN")]
    [InlineData("IC8FAX JN70CN JN71AA", "", "call=IC8FAX locator=JN71AA")]
    [InlineData("IC8FAX IC8FAY", "", "call=IC8FAY")]
    [InlineData("IC8FAX 59R 52R", "", "call=IC8FAX rst=52")]
    [InlineData("IC8FAX 015", "nr", "call=IC8FAX serial=015")]                     // chiaro: corregge
    [InlineData("IC8FAX 52", "nr", "call=IC8FAX rst=52")]                          // ambiguo: il numero scritto a mano resta
    [InlineData("IC8FAX 59", "rst", "call=IC8FAX serial=59")]
    [InlineData("IC8FAX 59", "rst nr", "call=IC8FAX ?59")]
    [InlineData("IC8FAX 59R", "rst nr", "call=IC8FAX rst=59")]
    [InlineData("IC8FAX 59 52 014", "", "call=IC8FAX rst=59 serial=52 ?014")]      // 52 non sparisce in silenzio
    public void Riscrivere(string line, string byHand, string expected)
    {
        var ids = E("ROMAGNAVHF").FieldsFor("IC8FAX", Array.Empty<string>());
        var hand = string.Join(" ", byHand.Split(' ').Select(h => ids.FirstOrDefault(f => f.Kind == (h == "nr" ? "serial" : h))?.Id ?? ""));
        Assert.Equal(expected, R(line, Ctx("ROMAGNAVHF", byHand: hand)));
    }

    // ------------------------------------------------------------------ comandi di sempre
    [Theory]
    [InlineData("144.300", false)] [InlineData("14250", false)] [InlineData("CW", false)] [InlineData("SSB ", false)] [InlineData("IC8FAX", false)] [InlineData("IC8FAX ", false)] [InlineData("59", false)] [InlineData("RPT5", false)] [InlineData("", false)]
    [InlineData("JN70CN", true)] [InlineData("59R", true)] [InlineData("IC8FAX 59", true)]
    public void Un_pezzo_solo_e_come_sempre(string text, bool line) => Assert.Equal(line, FreeLine.IsLine(text, Ctx("ROMAGNAVHF")));

    [Fact]
    public void Mentre_si_scrive()
    {
        Assert.Equal("IC8F", FreeLine.Parse("JN70CN 59 IC8F", Ctx("ROMAGNAVHF")).CallOrPartial);
        Assert.Equal("IC", FreeLine.Parse("JN70CN 59 IC", Ctx("ROMAGNAVHF")).CallOrPartial);
        Assert.Equal("IC8FAX", FreeLine.Parse("IC8FAX JN7", Ctx("ROMAGNAVHF")).CallOrPartial);
        var r = FreeLine.Parse("IC8FAX JN70CN 52R 014 XYZ", Ctx("ROMAGNAVHF"));
        Assert.Contains("RST rx 52", string.Join(" · ", r.Pieces.Select(p => LineReading.Label(p, r.Fields))));
        Assert.EndsWith("«XYZ»: non so dove va", string.Join(" · ", r.Pieces.Select(p => LineReading.Label(p, r.Fields))));
    }

    [Fact]
    public void Sweepstakes_due_numeri_e_due_sigle() => Assert.Equal("call=K1ABC serial=123 text=A number=74 section=CT", R("K1ABC 123 A 74 CT", Ctx("ARRLSSSSB")));

    /// <summary>Lo spazio messo in fondo dopo Invio non è un'altra stazione: il numero del master e l'avviso già dato valgono ancora.</summary>
    [Theory]
    [InlineData("IC8FAX")] [InlineData("IC8FAX ")] [InlineData("IC8FAX 014")] [InlineData("IC8FAX JN7")] [InlineData("014 IC8FAX ")]
    public void Il_nominativo_della_riga_e_sempre_lo_stesso(string line)
    {
        var c = Ctx("ROMAGNAVHF");
        Assert.Equal("IC8FAX", FreeLine.CallOf(line, FreeLine.IsLine(line, c) ? FreeLine.Parse(line, c) : null));
    }

    [Fact]
    public void Riga_vuota_nessun_nominativo() { Assert.Equal("", FreeLine.CallOf(null, null)); Assert.Equal("", FreeLine.CallOf(" ", null)); }

    /// <summary>In tutti i contest: niente eccezioni, e niente che sparisca dalla riga.</summary>
    [Fact]
    public void Tutti_i_contest_nessun_pezzo_sparisce()
    {
        foreach (var file in Directory.GetFiles(Path.Combine(Root, "data", "contests"), "*.json"))
        {
            var id = Path.GetFileNameWithoutExtension(file);
            foreach (var mode in new[] { Mode.SSB, Mode.CW })
                foreach (var line in new[] { "IC8FAX JN70CN 59R 014", "014 59 K1ABC", "DL1ABC 599 5 NA EU-031", "59014 JN48AA XX F6ABC/P", "52 57 139 W1AW CT 100W", "59S 59 59 59" })
                {
                    var r = FreeLine.Parse(line, Ctx(id, mode));
                    Assert.True(r.Pieces.Count(p => p.Text.Length > 0) >= line.Split(' ').Length, id);
                    Assert.All(r.Pieces, p => Assert.True(p.Field != LinePiece.Unknown || p.Note.Length > 0, id + ": " + line));
                    foreach (var g in r.Pieces.Where(p => p.Field is >= 0 or LinePiece.Call).GroupBy(p => p.Field)) Assert.Single(g);
                }
        }
    }
}
