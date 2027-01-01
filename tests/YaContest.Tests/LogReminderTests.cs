// YA-CONTEST — GPL-3.0-or-later
// Promemoria dei log da mandare: quali, fino a quando, e il segno «Log inviato» nel file.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class LogReminderTests
{
    const string Cat = "SINGLE-OP NON-ASSISTED ALL HIGH CW ONE";
    static readonly DateTime Start = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc), End = Start.AddHours(48);
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
    static Qso Q(double h, string call = "K1ABC") => new() { TimeUtc = Start.AddHours(h), Band = "20", FreqKHz = 14025, Mode = Mode.CW, Call = call, SentRst = "599", SentExch = "599 15", RcvdExch = new[] { "599", "05" } };
    static readonly Qso[] Log = { Q(1), Q(20, "W2XYZ"), Q(46, "N3DEF") };
    static PendingLog? At(DateTime now, DateTime? sent = null, string id = "CQWWCW", Qso[]? log = null) => LogReminder.Check("x.yalog", Def(id), Cat, "IC8TEM", log ?? Log, null, sent, now);

    [Fact]
    public void DallaFineDellaGaraAUnaSettimanaDopoLaScadenza()
    {
        Assert.Null(At(End.AddHours(-1)));                    // ancora in gara
        var p = At(End.AddHours(20))!;
        Assert.Equal(End.AddDays(2).AddMinutes(-1), p.DeadlineUtc);
        Assert.Equal($"{Def("CQWWCW").Name} — IC8TEM, 3 QSO: entro il 01/12/2026 alle 23:59 UTC, tempo che resta: 1 giorno e 3 ore", p.Text(End.AddHours(20)));
        Assert.Contains("scadenza PASSATA da 2 giorni", At(End.AddDays(4))!.Text(End.AddDays(4)));
        Assert.NotNull(At(End.AddDays(8)));
        Assert.Null(At(End.AddDays(9).AddHours(1)));          // oltre una settimana
        Assert.Null(At(End.AddHours(20), End.AddHours(3)));   // già inviato
        Assert.Null(At(End.AddHours(20), log: Array.Empty<Qso>()));
        Assert.Null(At(End.AddHours(20), id: "DXPEDITION"));
    }

    [Fact]
    public void InCorso_CalendarioEQsoRecenti()
    {
        var d = Def("CQWWCW"); var six = TimeSpan.FromHours(6);
        bool? Run(DateTime now, TimeSpan after, params Qso[] log) => ContestPeriod.Running(d, Cat, log, now, after);
        Assert.True(Run(Start.AddHours(1), TimeSpan.Zero));           // log nuovo, ancora vuoto
        Assert.True(Run(Start.AddHours(30), TimeSpan.Zero, Log));
        Assert.False(Run(End.AddHours(1), TimeSpan.Zero, Log));
        Assert.True(Run(End.AddHours(5), six, Log));                  // fino a 6 ore dopo la fine
        Assert.False(Run(End.AddHours(7), six, Log));
        Assert.False(Run(End.AddDays(20), six, Log));                 // log vecchio riaperto
        Assert.Null(ContestPeriod.Running(Def("DXPEDITION"), "", Log, Start, six));   // senza durata: non si sa
        // inizio scelto a mano dall'operatore
        Assert.True(ContestPeriod.Running(d, Cat, Log, End.AddDays(20), six, End.AddDays(19)));
    }

    [Fact]
    public void PunteggioOnline_SoloInGara()
    {
        var d = Def("CQWWCW");
        Assert.True(ContestPeriod.AutoScore(d, Cat, Log, Start.AddHours(3)));
        Assert.True(ContestPeriod.AutoScore(d, Cat, Log, End.AddHours(5.9)));
        Assert.False(ContestPeriod.AutoScore(d, Cat, Log, End.AddHours(6)));
        Assert.False(ContestPeriod.AutoScore(d, Cat, Log, End.AddDays(300)));
        Assert.True(ContestPeriod.AutoScore(Def("DXPEDITION"), "", Log, End.AddDays(300)));   // date non note: come prima
    }

    /// <summary>Una serata di un contest a più sessioni nello stesso log: conta quella di adesso, non quella con più QSO.</summary>
    [Fact]
    public void InCorso_PiuSerateNelloStessoLog()
    {
        var d = Def("CQWWCW");
        var old = Enumerable.Range(0, 30).Select(i => Q(i - 24 * 90)).ToList();
        Assert.True(ContestPeriod.Running(d, Cat, old.Append(Q(1)).ToList(), Start.AddHours(2), TimeSpan.Zero));
    }

    [Fact]
    public void LogInviato_RestaNelFile_ELeVersioniVecchieLoSaltano()
    {
        var f = Path.Combine(Path.GetTempPath(), $"ya-rem-{Guid.NewGuid():N}.yalog");
        try
        {
            var me = new StationInfo { Call = "IC8TEM", CqZone = 15 };
            var s = new ContestSession(Def("CQWWCW"), me, null, f); s.Add(Q(1)); s.Add(Q(2, "W2XYZ"));
            ContestSession.Peek(Def("CQWWCW"), f, false).MarkSubmitted(End);
            var back = ContestSession.Peek(Def("CQWWCW"), f);
            Assert.Equal((End, 2), (back.SubmittedUtc, back.Log.Count));
            var full = new ContestSession(Def("CQWWCW"), me, null, f);
            Assert.Equal(End, full.SubmittedUtc);
            full.MarkSubmitted(null); full.Add(Q(3, "N3DEF"));
            back = ContestSession.Peek(Def("CQWWCW"), f);
            Assert.Equal((null, 3), (back.SubmittedUtc, back.Log.Count));
            // una riga sconosciuta non disturba chi legge: è quello che fanno le versioni di prima con «submitted»
            File.AppendAllText(f, "{\"Op\":\"domani\",\"Id\":1,\"S\":\"2026-12-01T00:00:00Z\"}\n");
            Assert.Equal(3, new ContestSession(Def("CQWWCW"), me, null, f).Log.Count);
        }
        finally { File.Delete(f); }
    }

    [Fact]
    public void File_SoloRecentiESenzaCopie()
    {
        var dir = Path.Combine(Path.GetTempPath(), $"ya-rem-{Guid.NewGuid():N}"); Directory.CreateDirectory(dir);
        try
        {
            void Make(string n, int days) { var p = Path.Combine(dir, n); File.WriteAllText(p, ""); File.SetLastWriteTimeUtc(p, End.AddDays(-days)); }
            Make("CQWWCW_a.yalog", 1); Make("IOTA_b.yalog", 70); Make("vecchio.yalog", 90);
            Make("CQWWCW_a.prova-20261128-101010.yalog", 0); Make("CQWWCW_a.copia-20261128-101010.yalog", 0); Make("note.txt", 0);
            Assert.Equal(new[] { "CQWWCW_a.yalog", "IOTA_b.yalog" }, LogReminder.RecentFiles(dir, End).Select(Path.GetFileName));
            Assert.Empty(LogReminder.RecentFiles(Path.Combine(dir, "manca"), End));
        }
        finally { Directory.Delete(dir, true); }
    }
}
