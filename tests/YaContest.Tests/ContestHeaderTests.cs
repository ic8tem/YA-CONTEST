// YA-CONTEST — GPL-3.0-or-later
// Dati di base di ogni log (nominativo, locatore, intestazione) e nomi dei file che ne vengono.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class ContestHeaderTests : IDisposable
{
    readonly string _dir = Directory.CreateTempSubdirectory("ya_dati").FullName;
    public void Dispose() => Directory.Delete(_dir, true);
    static readonly DateTime T = new(2027, 3, 6, 14, 0, 0, DateTimeKind.Utc);
    static StationInfo General() => new() { Call = "IC8TST", Locator = "JN70CN", CqZone = 15, ItuZone = 28, Section = "DX", Province = "NA", PowerW = 100, Antenna = "Yagi" };
    static ContestDefinition Def() => new() { Id = "PROVA", Name = "Prova", Bands = new() { "2" }, Modes = new() { "CW" } };

    [Fact]
    public void Names_tell_the_logs_apart()
    {
        Assert.Equal("IARUR1VHF_IC8TST-P_JN71AA_20270306_1400.yalog", LogNames.NewLog("IARUR1VHF", "ic8tst/p", "jn71aa", T));
        Assert.Equal("CQWWCW_IC8TST_20270306_1400.yalog", LogNames.NewLog("CQWWCW", "IC8TST", "", T));
        Assert.Equal("IC8TST-P_JN71AA_IARUR1VHF_20270306", LogNames.Export("IC8TST/P", "JN71AA", "IARUR1VHF", T));
        Assert.Equal("IC8TST-P_JN71AA_20270306_145MHz.edi", EdiWriter.FileName(LogNames.Export("IC8TST/P", "JN71AA", "", T), "2"));
        Assert.Equal("LOG_20270306", LogNames.Export("", "", "", T));
    }

    [Theory]
    [InlineData("QP_7QP_IC8TST_JN70CN_20270501_1300.yalog", "QP_7QP")]
    [InlineData("QP_7QP_2027.yalog", "QP_7QP")]
    [InlineData("ARRL10G_20260815_0900.yalog", "ARRL10G")]
    [InlineData("ARRL10_IC8TST_20261212_0000.yalog", "ARRL10")]
    [InlineData("altro.yalog", null)]
    public void Contest_from_file_name(string file, string? id) => Assert.Equal(id, LogNames.ContestOf(file, new[] { "QP", "QP_7QP", "ARRL10", "ARRL10G" }));

    [Fact]
    public void Only_what_differs_from_the_station_is_pinned()
    {
        var g = General();
        var h = new ContestHeader { Name = "Prova" }.Resolved(g);
        Assert.Equal(("IC8TST", "JN70CN", 15, "NA"), (h.Call, h.Locator, h.CqZone!.Value, h.Province));
        h.Locator = "JN71AA"; h.PowerW = 5;
        h.Unpin(g);
        Assert.Equal(("", "JN71AA", (int?)null, 5.0), (h.Call, h.Locator, h.CqZone, h.PowerW!.Value));
        g.Call = "IQ8AB"; g.Province = "SA";
        var st = new StationInfo { Country = "I", Continent = "EU" }; h.ApplyTo(st, g);
        Assert.Equal(("IQ8AB", "JN71AA", "SA", 5.0, ""), (st.Call, st.Locator, st.Province, st.PowerW, st.Country));
    }

    [Fact]
    public void Each_log_keeps_its_own_data()
    {
        var g = General();
        var home = new ContestHeader().Resolved(g); var hill = new ContestHeader { Call = "IC8TST/P", Locator = "JN71AA" }.Resolved(g);
        string a = Path.Combine(_dir, LogNames.NewLog("PROVA", home.Call, home.Locator, T)), b = Path.Combine(_dir, LogNames.NewLog("PROVA", hill.Call, hill.Locator, T));
        Assert.NotEqual(a, b);
        ContestSession.Create(a, "PROVA", home); ContestSession.Create(b, "PROVA", hill);
        var st = new StationInfo(); hill.ApplyTo(st, g);
        new ContestSession(Def(), st, null, b).Add(new Qso { Call = "I0ABC", Band = "2", Mode = Mode.CW, FreqKHz = 144050, TimeUtc = T, RcvdExch = new[] { "599" } });
        Assert.Equal(("PROVA", "IC8TST", "JN70CN"), (ContestSession.ReadHeader(a)!.Value.Contest, ContestSession.ReadHeader(a)!.Value.Header.Call, ContestSession.ReadHeader(a)!.Value.Header.Locator));
        Assert.Equal(("IC8TST/P", "JN71AA"), (ContestSession.ReadHeader(b)!.Value.Header.Call, ContestSession.ReadHeader(b)!.Value.Header.Locator));
        var again = new ContestSession(Def(), st, null, b);
        Assert.Single(again.Log); Assert.Equal("IC8TST/P", again.Header!.Call);
        again.SaveHeader(new ContestHeader { Call = "IC8TST/P", Locator = "JN71BB" });            // corretto dopo: vale l'ultimo
        Assert.Equal("JN71BB", ContestSession.ReadHeader(b)!.Value.Header.Locator);
        Assert.Single(new ContestSession(Def(), st, null, b).Log);
        Assert.Throws<IOException>(() => ContestSession.Create(a, "PROVA", home));                // mai sopra un log che c'è già
    }

    [Fact]
    public void Data_not_written_are_written_at_the_next_try()
    {
        var st = General(); var f = Path.Combine(_dir, "PROVA_occupato.yalog");
        Qso Q(string call) => new() { Call = call, Band = "2", Mode = Mode.CW, FreqKHz = 144050, TimeUtc = T, RcvdExch = new[] { "599" } };
        ContestHeader H(string call, string cat) => new() { Call = call, Locator = "JN70CN", Category = cat };
        int Heads() => File.ReadAllLines(f).Count(l => l.StartsWith("{\"Op\":\"head\""));
        ContestSession.Create(f, "PROVA", H("IC8TST", "LOW"));
        new ContestSession(Def(), st, null, f).Add(Q("I0ABC"));
        File.AppendAllText(f, "{\"Op\":\"add\",\"Q\":{\"Ca");   // riga troncata da un crash: i dati nuovi non le vanno in coda

        var s = new ContestSession(Def(), st, null, f);
        using (new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None))   // antivirus, copia nel cloud
            Assert.ThrowsAny<IOException>(() => s.SaveHeader(H("IC8TST/P", "HIGH")));
        Assert.Equal("IC8TST", ContestSession.ReadHeader(f)!.Value.Header.Call);
        s.SaveHeader(H("IC8TST/P", "HIGH"));                                               // gli stessi dati, confermati di nuovo
        var h = new ContestSession(Def(), st, null, f).Header!; Assert.Equal(("IC8TST/P", "HIGH"), (h.Call, h.Category));
        s.SaveHeader(H("IC8TST/P", "HIGH")); Assert.Equal(2, Heads());                     // già scritti: nessuna riga in più

        using (new FileStream(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Assert.ThrowsAny<IOException>(() => s.SaveHeader(H("IC8TST/M", "LOW")));
        s.Add(Q("I0DEF"));                                                                 // oppure vanno col primo QSO
        var again = new ContestSession(Def(), st, null, f);
        Assert.Equal("IC8TST/M", again.Header!.Call); Assert.Equal(2, again.Log.Count); Assert.Equal(3, Heads());
    }

    [Fact]
    public void Data_are_read_even_while_another_program_may_delete_the_file()
    {
        var f = Path.Combine(_dir, "PROVA_x.yalog"); ContestSession.Create(f, "PROVA", new ContestHeader { Call = "IC8TST/P" });
        using var other = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1, FileOptions.DeleteOnClose);
        Assert.Equal("IC8TST/P", new ContestSession(Def(), General(), null, f).Header!.Call);
        Assert.Equal("IC8TST/P", ContestSession.ReadHeader(f)!.Value.Header.Call);
    }

    [Fact]
    public void Data_missed_at_first_are_taken_from_the_opened_log()
    {
        var g = General(); var f = Path.Combine(_dir, "PROVA_y.yalog");
        ContestSession.Create(f, "PROVA", new ContestHeader { Call = "IC8TST/P", Locator = "JN71AA" }.Resolved(g));
        var st = new StationInfo(); new ContestHeader { Call = "IQ8AB", Locator = "JN70CN" }.ApplyTo(st, g);   // in uso: un altro log dello stesso contest
        int used = 0;
        var s = ContestSession.Open(Def(), st, null, f, false, null, null, h => { used++; h.ApplyTo(st, g); });
        Assert.Equal((1, "IC8TST/P", "JN71AA", "IC8TST/P"), (used, s.Me.Call, s.Me.Locator, s.Header!.Call));
        // log di prima senza dati: restano quelli in uso
        var n = Path.Combine(_dir, "PROVA_z.yalog");
        Assert.Null(ContestSession.Open(Def(), st, null, n, false, null, null, _ => used++).Header); Assert.Equal(1, used);
    }

    [Fact]
    public void Renaming_a_log_does_not_depend_on_its_side_files()
    {
        string f = Path.Combine(_dir, "a.yalog"), to = Path.Combine(_dir, "b.yalog");
        foreach (var x in new[] { "", ".multiop.json", ".qtc.json" }) File.WriteAllText(f + x, "x");
        Directory.CreateDirectory(to + ".multiop.json");   // il primo file accessorio non si può spostare
        int failed = 0; LogNames.Move(f, to, _ => failed++);
        Assert.Equal(1, failed); Assert.True(File.Exists(to)); Assert.False(File.Exists(f));
        Assert.True(File.Exists(to + ".qtc.json"));        // gli altri sì
        Assert.Throws<FileNotFoundException>(() => LogNames.Move(f, Path.Combine(_dir, "c.yalog")));
    }

    [Fact]
    public void Old_logs_without_data_get_them_and_keep_their_date()
    {
        var f = Path.Combine(_dir, "PROVA_2026.yalog"); var st = General();
        new ContestSession(Def(), st, null, f).Add(new Qso { Call = "I0ABC", Band = "2", Mode = Mode.CW, FreqKHz = 144050, TimeUtc = T, RcvdExch = new[] { "599" } });
        Assert.Null(ContestSession.ReadHeader(f));
        var old = new DateTime(2026, 7, 1, 10, 0, 0, DateTimeKind.Utc); File.SetLastWriteTimeUtc(f, old);
        var s = new ContestSession(Def(), st, null, f); s.SaveHeader(new ContestHeader().Resolved(st));
        Assert.Equal("IC8TST", ContestSession.ReadHeader(f)!.Value.Header.Call);
        Assert.Equal(old, File.GetLastWriteTimeUtc(f));
        // file non ancora creato: niente file vuoti, i dati si scrivono col primo QSO
        var n = Path.Combine(_dir, "PROVA_nuovo.yalog"); var s2 = new ContestSession(Def(), st, null, n); s2.SaveHeader(new ContestHeader().Resolved(st));
        Assert.False(File.Exists(n));
        s2.Add(new Qso { Call = "I0ABC", Band = "2", Mode = Mode.CW, FreqKHz = 144050, TimeUtc = T, RcvdExch = new[] { "599" } });
        Assert.Equal("IC8TST", ContestSession.ReadHeader(n)!.Value.Header.Call);
    }
}
