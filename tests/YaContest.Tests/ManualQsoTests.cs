// YA-CONTEST — GPL-3.0-or-later
// QSO scritti con la loro ora («Aggiungi un QSO…» e «Modo carta»): ora, progressivo mandato, contatore e controlli.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class ManualQsoTests
{
    static readonly DateTime Now = new(2026, 11, 29, 12, 0, 0, DateTimeKind.Utc);
    static DateTime At(int day, int h, int m) => new(2026, 11, day, h, m, 0, DateTimeKind.Utc);
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly YaContest.Core.Geo.CtyDat Cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
    static readonly YaContest.Core.Data.ValueLists Lists = YaContest.Core.Data.ValueLists.LoadFolder(Path.Combine(Root(), "data", "lists"));
    static ScoringEngine Eng() => new(PauseGuardTests.Def("CQWWCW"), new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28, Locator = "JN70CN", Province = "NA" }, Cty);
    static Qso N(int nr, string band = "20") => new() { Call = $"DL{nr % 10}ABC", TimeUtc = At(28, 10, nr % 60), Band = band, Mode = Mode.CW, SentNr = nr };

    [Fact]
    public void Ora()
    {
        Assert.Equal(At(28, 18, 5), ManualQso.Time("1805", At(28, 18, 0), Now));
        Assert.Equal(At(28, 9, 5), ManualQso.Time("905", At(28, 9, 0), Now));
        Assert.Equal(At(29, 0, 3), ManualQso.Time("00:03", At(28, 23, 58), Now));   // dopo mezzanotte
        Assert.Equal(At(28, 23, 58), ManualQso.Time("2358", At(29, 0, 3), Now));    // e indietro
        Assert.Equal(At(28, 18, 5), ManualQso.Time("1805", null, Now));             // il primo: mai nel futuro
        Assert.Equal(At(27, 18, 5), ManualQso.Time("2026-11-27 18:05", At(29, 0, 3), Now));
        foreach (var bad in new[] { "", "25:00", "1870", "ieri" }) Assert.Null(ManualQso.Time(bad, null, Now));
    }

    [Fact]
    public void ComeLaRigaNormale()
    {
        var e = Eng();
        var q = ManualQso.Build(e, At(28, 10, 0), "20", Mode.CW, " dl1abc ", new[] { "599", "14" }, "", 7, "IC8TEM");
        Assert.Equal(("DL1ABC", "599 15", "599", "599", 7), (q.Call, q.SentExch, q.SentRst, q.RcvdRst, q.SentNr));
        Assert.Equal("579 15", ManualQso.Build(e, At(28, 10, 0), "20", Mode.CW, "DL1ABC", new[] { "599", "14" }, "579", 7, "IC8TEM").SentExch);
    }

    [Fact]
    public void GliStessiControlli()
    {
        var e = Eng();
        List<string> W(string zone, DateTime utc, params Qso[] log) =>
            ManualQso.Warnings(e, ManualQso.Build(e, utc, "20", Mode.CW, "DL1ABC", new[] { "599", zone }, "599", 1, "IC8TEM"), log, Lists, Now, null);
        Assert.Empty(W("14", At(28, 10, 0)));
        Assert.Contains(W("82", At(28, 10, 0)), x => x.Contains("«82»"));
        Assert.Contains(W("", At(28, 10, 0)), x => x.StartsWith("manca "));
        Assert.Contains(W("14", At(29, 13, 0)), x => x.Contains("non sono ancora passate"));
        var was = ManualQso.Build(e, At(28, 9, 0), "20", Mode.CW, "DL1ABC", new[] { "599", "14" }, "599", 1, "IC8TEM");
        Assert.Contains(W("14", At(28, 10, 0), was), x => x.Contains("è già nel log"));
    }

    /// <summary>QSO di carta in mezzo al log: il contatore normale non salta e non si ripete.</summary>
    [Fact]
    public void IlContatoreNonSaltaENonSiRipete()
    {
        var log = new List<Qso> { N(1), N(2), N(5), N(6) };
        Assert.Equal(7, SerialNumbers.Next(log, "20", false));
        log.Add(N(3)); log.Add(N(4)); Assert.Equal(7, SerialNumbers.Next(log, "20", false));
        log.Add(N(4)); log.Add(N(4)); Assert.Equal(7, SerialNumbers.Next(log, "20", false));   // numero ripetuto: non conta due volte
        log.Add(N(9)); Assert.Equal(10, SerialNumbers.Next(log, "20", false));                 // più avanti: si riparte da lì
        Assert.Equal(1, SerialNumbers.Next(log, "40", true));
    }

    [Fact]
    public void NumeroProposto()
    {
        var log = new List<Qso> { N(1), N(2), N(5), N(6) };
        var n = new ManualNumber(7, 0, false);
        Assert.Equal(7, ManualQso.Free(n)); Assert.Equal(8, ManualQso.Free(n with { Busy = 7 }));   // il 7 è del QSO nella riga
        Assert.Equal(3, ManualQso.After(2, n, log, "20"));
        Assert.Equal(7, ManualQso.After(4, n, log, "20"));   // il 5 c'è già
        Assert.Equal(7, ManualQso.After(0, n, log, "20"));
    }

    [Fact]
    public void AvvisiSulNumero()
    {
        var log = new List<Qso> { N(1), N(2) };
        var n = new ManualNumber(3, 3, false);
        Assert.Contains("l'hai già mandato a DL2ABC", ManualQso.NumberWarning(n, 2, log, "20"));
        Assert.Contains("del QSO che stai facendo", ManualQso.NumberWarning(n, 3, log, "20"));
        Assert.Null(ManualQso.NumberWarning(n, 4, log, "20"));
        Assert.Contains("riparte da 010", ManualQso.NumberWarning(n, 9, log, "20"));
        Assert.Null(ManualQso.NumberWarning(new ManualNumber(1, 0, true), 1, log, "40"));   // numeri per banda
    }

    [Fact]
    public void ModoCarta()
    {
        var p = new PaperMode(); Assert.False(p.On);
        p.Start(At(28, 23, 50)); Assert.True(p.On);
        Assert.Equal(At(28, 23, 58), p.At("2358", Now)); p.Logged(At(28, 23, 58));
        Assert.Equal(At(29, 0, 3), p.At("0003", Now));
        Assert.Null(p.At("", Now));
        p.Stop(); Assert.False(p.On); Assert.Null(p.LastUtc);
    }
}
