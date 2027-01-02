// YA-CONTEST — GPL-3.0-or-later
// Dove ognuno opera col suo nominativo (IAC) un QSO è di chi l'ha fatto: in rete, nei file importati, nelle correzioni, nei QSO da finire.
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class OperatorOwnershipTests
{
    static readonly DateTime Start = new(2027, 1, 5, 18, 0, 0, DateTimeKind.Utc);
    static ContestDefinition Def(string id)
    {
        var root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "YaContest.sln"))) root = Path.GetDirectoryName(root)!;
        return ContestDefinition.FromJson(File.ReadAllText(Path.Combine(root, "data", "contests", id + ".json")));
    }
    static Qso Q(string op, string call, int min, string loc = "JN54AA", string band = "2") => new()
    { Operator = op, Call = call, Band = band, FreqKHz = 144250, Mode = Mode.SSB, TimeUtc = Start.AddMinutes(min), SentRst = "59", SentExch = "59 JN70CN", RcvdRst = "59", RcvdExch = new[] { "59", loc } };

    static void Logs(Action<Func<string, string, string, ContestSession>> test)
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-oper-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        try
        {
            // nome del file, titolare, altri operatori separati da spazio («-» = log riaperto coi dati che ha)
            test((f, owner, others) =>
            {
                var s = new ContestSession(Def("IAC"), new StationInfo { Call = owner, Locator = "JN70CN" }, null, Path.Combine(dir, f + ".yalog"));
                if (others != "-") s.SaveHeader(Head(owner, others));
                return s;
            });
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }
    static ContestHeader Head(string owner, string others = "") => new()
    { Call = owner, Locator = "JN70CN", Group = others.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(c => new GroupOperator { Call = c, Name = "Nome " + c }).ToList() };
    static string Of(ContestSession s, string op) => string.Join(" ", s.LogOf(op).Select(q => q.Call));
    static void OnAir(ContestSession s, string op) { s.Me.Call = op; s.Rescore(); }

    // ------------------------------------------------------------------ 0: in rete
    [Fact]
    public void InRete_LOperatoreSconosciutoRestaLui_ESiVede() => Logs(open =>
    {
        var a = open("a", "IC8AAA", ""); var b = open("b", "IK8BBB", "");
        var la = new PeerLog("PC1"); var lb = new PeerLog("PC2"); var sa = QsoShareTests.Share(la, a); var sb = QsoShareTests.Share(lb, b);
        int said = 0; b.OperatorsChanged += () => said++;
        Assert.Null(b.Engine.Group); Assert.Equal(new[] { "IK8BBB" }, b.Operators);
        foreach (var (c, m) in new[] { ("I4XYZ", 1), ("I2ABC", 2) }) { var q = a.Add(Q("IC8AAA", c, m)); sb.Remote(lb.Apply(la.RecordLocal(PeerChangeKind.Added, q, q.Id))!.Gid); }

        // sul PC di B sono di A, e A si vede da completare
        Assert.Equal(1, said); Assert.Equal(new[] { "IK8BBB", "IC8AAA" }, b.Operators); Assert.True(b.Engine.Group!.IsUnknown("IC8AAA")); Assert.True(b.Header!.Operator("IC8AAA")!.Unknown);
        Assert.Equal(("", "I4XYZ I2ABC"), (Of(b, "IK8BBB"), Of(b, "IC8AAA"))); Assert.Equal((0, 0L), (b.Score.Qsos, b.Score.Score));
        // B la rifà: non è un doppio
        var mine = b.Add(Q("IK8BBB", "I4XYZ", 5)); Assert.False(mine.IsDupe); Assert.Equal(1, b.Score.Qsos); Assert.True(b.Score.Score > 0);
        // e sul PC di A arriva come di B, anche se A un gruppo ce l'aveva già con un altro
        a.SaveHeader(Head("IC8AAA", "IZ8CCC"));
        sa.Remote(la.Apply(lb.RecordLocal(PeerChangeKind.Added, mine, mine.Id))!.Gid);
        Assert.Equal(("I4XYZ I2ABC", "I4XYZ", ""), (Of(a, "IC8AAA"), Of(a, "IK8BBB"), Of(a, "IZ8CCC"))); Assert.Equal(2, a.Score.Qsos);

        // riaperto: l'elenco è nel log, senza dirlo di nuovo
        var again = open("b", "IK8BBB", "-"); Assert.True(again.Engine.Group!.IsUnknown("IC8AAA")); Assert.Equal("I4XYZ", Of(again, "IK8BBB"));
        // dichiarato: resta lui, non è più sconosciuto
        var h = again.Header!.Clone(); h.Group[0].Unknown = false; h.Group[0].Locator = "JN61AA"; again.SaveHeader(h);
        Assert.False(again.Engine.Group!.IsUnknown("IC8AAA")); Assert.Equal("JN61AA", again.Engine.Group.LocatorOf("IC8AAA")); Assert.Equal("I4XYZ I2ABC", Of(again, "IC8AAA"));
    });

    [Fact]
    public void InRete_SenzaOperatore_NonSiIndovina_EQuiSiFirma() => Logs(open =>
    {
        var b = open("b", "IK8BBB", "");
        b.Add(Q("", "I1OLD", 0)); Assert.Null(b.Engine.Group);                       // fatto qui: del titolare
        Assert.Equal("I1OLD", Assert.Single(b.SignForNetwork(_ => false)).Call); Assert.Equal("IK8BBB", b.Log[0].Operator); Assert.Empty(b.SignForNetwork(_ => false));
        b.FromNetwork(() => b.Add(Q("", "I4XYZ", 1)));
        Assert.Equal(("I1OLD", "I4XYZ"), (Of(b, "IK8BBB"), Of(b, "?"))); Assert.Equal(1, b.Score.Qsos);
        Assert.Equal("IK8BBB", open("b", "IK8BBB", "-").Log[0].Operator);
    });

    [Fact]
    public void LogCondivisoPrimaDellaCorrezione_GliAltriTornanoAltri() => Logs(open =>
    {
        // un log di prima: l'operatore c'è nei QSO ma nessuno l'aveva guardato
        var s = open("v", "IK8BBB", ""); var l = new List<Qso> { Q("IC8AAA", "I4XYZ", 1), Q("IK8BBB", "I2ABC", 2) };
        File.AppendAllLines(s.FilePath, l.Select((q, i) => { q.Id = i + 1; return System.Text.Json.JsonSerializer.Serialize(new { Op = "add", Q = q }); }));
        s = open("v", "IK8BBB", "-"); Assert.Equal(2, s.Log.Count); Assert.Null(s.Engine.Group);   // fuori dalla rete l'operatore è sola informazione
        s.MeetRemote(id => id == 1);
        Assert.Equal(("I2ABC", "I4XYZ"), (Of(s, "IK8BBB"), Of(s, "IC8AAA")));
    });

    [Fact]
    public void LoSconosciutoSenzaPiuQso_Esce() => Logs(open =>
    {
        var s = open("a", "IC8AAA", "IZ8CCC");
        s.AddRange(new[] { Q("IK8BBB", "I4XYZ", 1) }); Assert.Equal(3, s.Operators.Count);
        s.Undo(); Assert.Equal(new[] { "IC8AAA", "IZ8CCC" }, s.Operators);             // chi è dichiarato resta
        var q = s.Add(Q("IC8AAA", "I4XYZ", 1)); var fix = Q("IK8BBB", "I4XYZ", 1); fix.Id = q.Id; s.Update(fix); Assert.Equal("I4XYZ", Of(s, "IK8BBB"));
        s.Undo(); Assert.Equal(2, s.Operators.Count); Assert.Equal("I4XYZ", Of(s, "IC8AAA"));
    });

    // ------------------------------------------------------------------ 1: file importati
    [Fact]
    public void Importazione_IQsoSonoDiChiLiHaFatti_ENienteSiScarta() => Logs(open =>
    {
        var s = open("a", "IC8AAA", ""); s.Add(Q("IC8AAA", "I4XYZ", 1));
        List<Qso> Adif(string extra) => AdifReader.Parse($"<EOH>\n<CALL:5>I4XYZ<QSO_DATE:8>20270105<TIME_ON:6>180100<BAND:2>2m<MODE:3>SSB<GRIDSQUARE:6>JN54AA{extra}<EOR>\n", false);
        List<Qso> New(List<Qso> l, string file = "") { OwnCalls.Sign(l, file, s.Operators); return ImportMatch.NotYetIn(s.Log, l, s.OperatorKey()); }
        Assert.Empty(New(Adif("")));                                                    // senza nominativo: del titolare, e c'è già
        Assert.Empty(New(Adif("<STATION_CALLSIGN:8>IC8AAA/P<OPERATOR:5>MARIO")));      // il nominativo in aria vince sull'operatore
        var add = New(Adif("<STATION_CALLSIGN:6>IK8BBB")); Assert.Equal("IK8BBB", Assert.Single(add).Operator);   // stesso minuto, stessa stazione: un altro QSO
        Assert.Equal("IK8BBB", Assert.Single(New(Adif(""), "IK8BBB")).Operator);       // Cabrillo: lo dice l'intestazione
        s.AddRange(add); Assert.Equal(("I4XYZ", "I4XYZ"), (Of(s, "IC8AAA"), Of(s, "IK8BBB"))); Assert.Equal(1, s.Score.Qsos); Assert.DoesNotContain(s.Log, q => q.IsDupe);
        Assert.Empty(New(Adif("<STATION_CALLSIGN:6>IK8BBB")));                          // e adesso c'è
        s.Undo(); Assert.Null(s.Engine.Group);
    });

    [Fact]
    public void Importazione_DoveIlNominativoEUnoSolo_ComePrima()
    {
        var me = new StationInfo { Call = "IC8AAA" }; var f = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".yalog");
        foreach (var id in new[] { "CQWWSSB", "ROMAGNAVHF" })
        {
            var s = new ContestSession(Def(id), me, null, f); Assert.Null(s.OperatorKey());
            try { s.Add(Q("IC8AAA", "I4XYZ", 1)); Assert.Empty(ImportMatch.NotYetIn(s.Log, new[] { Q("IK8BBB", "I4XYZ", 1) }, s.OperatorKey())); s.Add(Q("IK8BBB", "I2ABC", 2)); Assert.Null(s.Engine.Group); Assert.Equal(2, s.Mine.Count); }
            finally { File.Delete(f); }
        }
    }

    // ------------------------------------------------------------------ 2, 3, 8: il titolare, il log nuovo, le correzioni
    [Fact]
    public void Titolare_Corretto_ISuoiQsoLoSeguono_EQuelliDegliAltriNo() => Logs(open =>
    {
        var s = open("a", "IC8AAB", "IK8BBB"); s.AddRange(new[] { Q("IC8AAB", "I4XYZ", 1), Q("IK8BBB", "I2ABC", 2) });
        Assert.Equal("I4XYZ", Assert.Single(s.Reassign(new Dictionary<string, string> { ["IC8AAB"] = "IC8AAA" })).Call);
        s.SaveHeader(Head("IC8AAA", "IK8BBB")); s = open("a", "IC8AAA", "-");
        Assert.Equal(new[] { "IC8AAA", "IK8BBB" }, s.Operators); Assert.Equal(("I4XYZ", "I2ABC"), (Of(s, "IC8AAA"), Of(s, "IK8BBB")));
    });

    [Fact]
    public void TitolareCambiatoInUnoDelGruppo_IQsoDelVecchioNonPassanoALui() => Logs(open =>
    {
        // la maschera lo rifiuta; se i dati arrivano lo stesso così, chi c'era resta sé stesso
        var s = open("a", "IC8AAA", "IK8BBB"); s.AddRange(new[] { Q("IC8AAA", "I4XYZ", 1), Q("IK8BBB", "I4XYZ", 2) });
        OnAir(s, "IK8BBB"); s.SaveHeader(Head("IK8BBB", "IK8BBB")); s.Rescore();
        Assert.Equal(("I4XYZ", "I4XYZ"), (Of(s, "IK8BBB"), Of(s, "IC8AAA"))); Assert.DoesNotContain(s.Log, q => q.IsDupe);
        // un log nuovo del secondo: si scambiano il posto
        var old = Head("IC8AAA", "IK8BBB IZ8CCC"); var h = old.Clone(); h.Call = "IK8BBB"; h.TakeOver("IK8BBB", old); Assert.Equal(new[] { "IC8AAA", "IZ8CCC" }, h.Group.Select(g => g.Call));
        h = old.Clone(); h.Call = "I8NEW"; h.TakeOver("I8NEW", old); Assert.Equal(2, h.Group.Count);
    });

    [Fact]
    public void LogNuovo_LoCominciaIlTitolare()
    {
        var old = Head("IC8AAA", "IK8BBB"); old.OnAir = "IK8BBB"; old.EdiOperators["2"] = "IC8AAA";
        var h = old.ForNewLog(""); Assert.Equal(("IC8AAA", "", 0, 1), (h.Call, h.OnAir, h.EdiOperators.Count, h.Group.Count)); Assert.Equal("IK8BBB", old.OnAir);
        Assert.Equal("IK8ZZZ", old.ForNewLog("IK8ZZZ").Call);
    }

    [Fact]
    public void Correzione_IQsoPrendonoIlNominativoNuovo_AncheScambiandone2() => Logs(open =>
    {
        var s = open("a", "IC8AAA", "IK8CCC"); s.AddRange(new[] { Q("IC8AAA", "I4XYZ", 1), Q("IK8CCC", "I2ABC", 2) });
        s.SaveUnfinished(new() { new UnfinishedQso { Call = "I5UHF", Band = "2", Operator = "IK8CCC" }, new UnfinishedQso { Call = "I6NNN", Band = "2" } });
        s.Reassign(new Dictionary<string, string> { ["IK8CCC"] = "IK8DDD" }); s.SaveHeader(Head("IC8AAA", "IK8DDD"));
        // il vero IK8CCC arriva dopo: non si prende niente
        s.SaveHeader(Head("IC8AAA", "IK8DDD IK8CCC")); s.Add(Q("IK8CCC", "I7ZZZ", 3));
        Assert.Equal(("I2ABC", "I7ZZZ"), (Of(s, "IK8DDD"), Of(s, "IK8CCC"))); Assert.Equal(new[] { "IK8DDD", "" }, s.Unfinished.Select(u => u.Operator));
        // scritti al contrario
        s.Reassign(new Dictionary<string, string> { ["IK8DDD"] = "IK8CCC", ["IK8CCC"] = "IK8DDD" }); s = open("a", "IC8AAA", "-");
        Assert.Equal(("I4XYZ", "I7ZZZ", "I2ABC"), (Of(s, "IC8AAA"), Of(s, "IK8DDD"), Of(s, "IK8CCC")));
        // un log con la correzione scritta come prima: i QSO erano già di IK8EEE
        var h = Head("IC8AAA", "IK8EEE IK8CCC"); h.Group[0].Was.Add("IK8DDD"); s.SaveHeader(h); Assert.Equal("I7ZZZ", Of(s, "IK8EEE"));
        s.Reassign(new Dictionary<string, string> { ["IK8EEE"] = "IK8EEE" }); Assert.Equal("IK8EEE", s.Log.Single(q => q.Call == "I7ZZZ").Operator);
    });

    // ------------------------------------------------------------------ 6, 7, 9, 10: quello che si vede mentre si opera
    [Fact]
    public void DaFinire_OgnunoLeSue()
    {
        static UnfinishedQso U(string op, string loc) => new() { Operator = op, Call = "IK2ABC", Band = "2", Got = { ["loc"] = loc } };
        var a = U("", "JN45AB"); var b = U("IK8BBB", "JN45"); var l = UnfinishedQsos.Add(UnfinishedQsos.Add(new List<UnfinishedQso>(), a), b);
        Assert.Equal(new[] { b, a }, l);                                                            // Alt+A di B non toglie quella di A
        Assert.Equal(new[] { b }, UnfinishedQsos.Done(l, "IK2ABC", "2", null, "IK8BBB"));           // e nemmeno il QSO di B
        Assert.Equal(new[] { a }, UnfinishedQsos.Done(l, "IK2ABC", "2", null)); Assert.Equal(new[] { a }, UnfinishedQsos.Remove(l, "ik2abc", "2", "IK8BBB"));
        Assert.Equal(new[] { b, a }, UnfinishedQsos.Back(new[] { a }, new[] { b }));
    }

    [Fact]
    public void ChiOpera_VedeIQsoSuoi_DoppiLocatoreECurva() => Logs(open =>
    {
        var s = open("a", "IC8AAA", "IK8BBB"); s.AddRange(new[] { Q("IC8AAA", "IK2ABC", 1, "JN45AB"), Q("IC8AAA", "I4XYZ", 2), Q("IK8BBB", "I4XYZ", 65) });
        Assert.Equal(2, s.Mine.Count); long a = s.Score.Score;
        OnAir(s, "IK8BBB"); Assert.Equal("I4XYZ", Assert.Single(s.Mine).Call); Assert.Equal(1, s.Score.Qsos);
        // il locatore proposto l'ha sentito solo A
        Assert.True(LocatorConfirm.Unconfirmed(true, "IK2ABC", "JN45AB", s.Mine)); Assert.False(LocatorConfirm.Unconfirmed(true, "IK2ABC", "JN45AB", s.Log));
        // la curva del rate: nella prima ora B non aveva niente, e alla fine ha i punti del suo log
        var twin = s.Engine.Twin(); Assert.Equal(0, twin.Score(s.Mine.Where(q => q.TimeUtc < Start.AddHours(1)).ToList()).Score);
        Assert.Equal(s.Score.Score, s.Engine.Twin().Score(s.Mine.ToList()).Score); Assert.True(a > s.Score.Score);
    });

    [Fact]
    public void LogDiUnoSolo_NonCambiaNiente() => Logs(open =>
    {
        var s = open("a", "IC8AAA", ""); int said = 0; s.OperatorsChanged += () => said++;
        s.Add(Q("IC8AAA", "I4XYZ", 1)); s.AddRange(new[] { Q("", "I2ABC", 2), Q("ic8aaa", "I4XYZ", 3) });
        Assert.Null(s.Engine.Group); Assert.Equal(0, said); Assert.Same(s.Log, s.Mine); Assert.Equal((2, 1), (s.Score.Qsos, s.Score.Dupes)); Assert.Empty(s.Header!.Group);
    });
}
