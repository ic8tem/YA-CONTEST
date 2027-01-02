// YA-CONTEST — GPL-3.0-or-later
// Log scritto da un programma più nuovo: si riconosce, se ne fa una copia e correggendo un QSO non si perdono i dati sconosciuti.
using System.Text.Json;
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public sealed class LogVersionTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-ver-" + Guid.NewGuid().ToString("N"));
    string Log => Path.Combine(_dir, "CQWWCW_IC8TST_2026.yalog");
    static readonly StationInfo Me = new() { Call = "IC8TST", CqZone = 15 };
    static readonly DateTime T = new(2026, 11, 28, 3, 0, 0, DateTimeKind.Utc);
    static readonly ContestDefinition Def = Load();

    public LogVersionTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, true);

    static ContestDefinition Load()
    {
        var root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "YaContest.sln"))) root = Path.GetDirectoryName(root)!;
        return ContestDefinition.FromJson(File.ReadAllText(Path.Combine(root, "data", "contests", "CQWWCW.json")));
    }

    ContestSession Open(bool readOnly = false) => new(Def, Me, null, Log, readOnly);
    static Qso Q(string call) => new() { Call = call, Band = "20", Mode = Mode.CW, TimeUtc = T, RcvdExch = new[] { "599", "5" } };
    /// <summary>Copia fatta come nelle finestre di correzione.</summary>
    static T1 Copy<T1>(T1 x) => JsonSerializer.Deserialize<T1>(JsonSerializer.Serialize(x))!;

    /// <summary>Un log con un QSO e un QTC che hanno un campo in più, come li scriverebbe una versione futura.</summary>
    void NewerLog()
    {
        var s = Open(); s.Add(Q("K1ABC")); s.Add(Q("K2ABC"));
        s.AddQtc(new Qtc { TimeUtc = T, Band = "20", QsoCall = "DL1AA", Group = "1/1" });
        File.WriteAllLines(Log, File.ReadAllLines(Log).Select(l => l.Replace("\"Call\":\"K1ABC\"", "\"Call\":\"K1ABC\",\"Futuro\":{\"A\":[1,\"è\"]}").Replace("\"QsoCall\":", "\"Domani\":7,\"QsoCall\":")));
    }

    string Last(string op) => File.ReadAllLines(Log).Last(l => l.StartsWith($"{{\"Op\":\"{op}\"", StringComparison.Ordinal));

    [Fact]
    public void CorrectingAQsoOrAQtc_KeepsTheFieldsOfANewerVersion()
    {
        NewerLog();
        var s = Open();
        var q = Copy(s.Log[0]); q.Comment = "corretto"; s.Update(q);
        Assert.Equal("[1,\"è\"]", JsonDocument.Parse(Last("upd")).RootElement.GetProperty("Q").GetProperty("Futuro").GetProperty("A").GetRawText().Replace("\\u00E8", "è"));
        var t = Copy(s.Qtcs[0]); t.QsoNr = "12"; s.UpdateQtc(t);
        Assert.Equal(7, JsonDocument.Parse(Last("qtc")).RootElement.GetProperty("T").GetProperty("Domani").GetInt32());
        // anche cancellando e annullando
        s.Delete(1); Assert.True(s.Undo());
        Assert.Contains("\"Futuro\"", Last("add"));
        Assert.DoesNotContain("\"Extra\"", File.ReadAllText(Log));
    }

    [Fact]
    public void KnownQsos_AreWrittenExactlyAsBefore()
    {
        var q = Q("K1ABC"); q.NewMults.Add("zona 5");
        Assert.Null(Copy(q).Extra); Assert.Null(Copy(new Qtc { QsoCall = "DL1AA" }).Extra);   // nemmeno i campi calcolati, di sola lettura
        Assert.DoesNotContain("Extra", JsonSerializer.Serialize(q)); Assert.DoesNotContain("Extra", JsonSerializer.Serialize(new Qtc()));
        Assert.Equal(JsonSerializer.Serialize(q).Replace("\"zona 5\"", "").Replace("\\u0022", ""), JsonSerializer.Serialize(Copy(q)));
    }

    /// <summary>In rete il campo sconosciuto non va (lì i nomi sono scritti in un altro modo), ma una correzione arrivata da fuori non lo toglie dal log.</summary>
    [Fact]
    public void TheNetwork_DoesNotCarryUnknownFields_ButDoesNotEraseThem()
    {
        NewerLog();
        var s = Open(); var pc2 = new PeerLog("PC2"); var share = QsoShareTests.Share(pc2, s); share.Start();
        pc2.Save(Log + LogBackup.ShareExt);
        Assert.DoesNotContain("uturo", File.ReadAllText(Log + LogBackup.ShareExt));
        var fix = Copy(s.Log[0]); fix.Comment = "da RUN";
        var rec = pc2.Get(pc2.GidOf(1)!)!; rec.Qso = fix; rec.Editor = "RUN"; rec.Rev++;
        Assert.Null(pc2.Apply(rec)!.Qso!.Extra);
        share.Remote(rec.Gid);
        Assert.Equal("da RUN", s.Log[0].Comment); Assert.Contains("\"Futuro\"", Last("upd"));
    }

    // ---------- riga della versione

    void Append(string line) => File.AppendAllText(Log, line + "\n");

    [Fact]
    public void ALogWithoutTheLine_IsTheBaseFormat()
    {
        Assert.Equal(new LogVersion(1, ""), LogVersion.Read(Log));   // non c'è ancora
        Open().Add(Q("K1ABC"));
        Assert.Equal(new LogVersion(1, ""), LogVersion.Read(Log)); Assert.False(LogVersion.Read(Log).Newer);
    }

    [Fact]
    public void TheLineIsWritten_OnlyWhenTheLogChanges_AndOnce()
    {
        Open().Add(Q("K1ABC")); var before = File.ReadAllBytes(Log);
        var s = Open(); var st = new LogStamp(Log, "1.0.0"); s.Changed += () => st.Changed(s.FilePath);
        s.Rescore();
        Assert.Equal(before, File.ReadAllBytes(Log));   // aperto e guardato: non si tocca
        s.Add(Q("K2ABC")); s.Add(Q("K3ABC"));
        Assert.Equal(new LogVersion(1, "1.0.0"), LogVersion.Read(Log));
        Assert.Single(File.ReadAllLines(Log), l => l.Contains("\"ver\""));
        Assert.Equal(3, Open().Log.Count);              // chi non la conosce la salta

        s = Open(); var same = new LogStamp(Log, "1.0.0"); s.Changed += () => same.Changed(s.FilePath); s.Delete(1);
        Assert.Single(File.ReadAllLines(Log), l => l.Contains("\"ver\""));
        LogVersion.Stamp(Log, "1.0.1");
        Assert.Equal("1.0.1", LogVersion.Read(Log).Program);
    }

    [Fact]
    public void ANewLog_GetsTheLineWithItsFirstQso()
    {
        var s = Open(); var st = new LogStamp(Log, "1.0.0"); s.Changed += () => st.Changed(s.FilePath);
        s.Rescore(); Assert.False(File.Exists(Log));
        s.Add(Q("K1ABC")); Assert.Equal("1.0.0", LogVersion.Read(Log).Program);
    }

    [Fact]
    public void ANewerLog_KeepsItsNumber_AlsoAfterAnOlderProgramWritesInIt()
    {
        NewerLog(); Append($"{{\"Op\":\"ver\",\"F\":{LogVersion.Current + 1},\"V\":\"1.2.0\",\"X\":true}}");
        var s = Open(); var st = new LogStamp(Log, "1.0.0"); s.Changed += () => st.Changed(s.FilePath);
        s.Add(Q("K3ABC"));
        Append($"{{\"Op\":\"ver\",\"F\":{LogVersion.Current},\"V\":\"1.0.0\"}}");   // e nemmeno se la riga vecchia ci fosse
        var v = LogVersion.Read(Log);
        Assert.Equal(new LogVersion(LogVersion.Current + 1, "1.2.0"), v); Assert.True(v.Newer);
    }

    [Fact]
    public void ABrokenLine_DoesNotStopAnything()
    {
        Open().Add(Q("K1ABC")); File.AppendAllText(Log, "{\"Op\":\"ver\",\"F\":2,\"V\":\"1.");
        Assert.False(LogVersion.Read(Log).Newer);
        LogVersion.Stamp(Log, "1.0.0");
        Assert.Equal("1.0.0", LogVersion.Read(Log).Program); Assert.Single(Open().Log);
    }

    // ---------- copia

    [Fact]
    public void TheCopyIsComplete_AndOnlyOnePerVersion()
    {
        NewerLog(); var v = new LogVersion(2, "1.2.0"); var was = File.ReadAllBytes(Log);
        var copy = v.KeepCopy(Log, T);
        Assert.Equal("CQWWCW_IC8TST_2026_versione-1-2-0.copia-20261128-030000.yalog", Path.GetFileName(copy));
        Assert.Equal(was, File.ReadAllBytes(copy)); Assert.Equal(was, File.ReadAllBytes(Log));

        Open().Add(Q("K3ABC"));
        Assert.Equal(copy, v.KeepCopy(Log, T.AddDays(1)));           // riaperto: resta la copia di com'era
        Assert.Equal(was, File.ReadAllBytes(copy));
        Assert.NotEqual(copy, new LogVersion(2, "1.3.0").KeepCopy(Log, T));   // un'altra versione, un'altra copia
        Assert.Equal(2, Directory.GetFiles(_dir, "*.copia-*.yalog").Length);

        for (int i = 0; i < 7; i++) { Open().Add(Q("K4ABC")); LogBackup.Copy(Log, _dir, "", T.AddHours(i)); }   // le copie di sicurezza non la tolgono
        Assert.True(File.Exists(copy));
        Assert.Equal(new[] { Log }, LogReminder.RecentFiles(_dir, DateTime.UtcNow));   // il promemoria d'invio la salta
    }

    [Fact]
    public void IfTheCopyFails_ItIsSaid()
    {
        var v = new LogVersion(2, "1.2.0");
        var ex = Assert.Throws<IOException>(() => v.KeepCopy(Log, T));   // il log non c'è
        Assert.Contains("NON è riuscita: " + ex.Message, v.Warning("1.0.0", null, ex.Message));
        Assert.Contains("YA-CONTEST 1.2.0, più nuovo di questo (1.0.0)", v.Warning("1.0.0", "C:\\copia.yalog", null));
        Assert.Contains("C:\\copia.yalog", v.Warning("1.0.0", "C:\\copia.yalog", null));
    }
}
