// YA-CONTEST — GPL-3.0-or-later
// Serie QTC ricevute: completa = si salva, incompleta o dubbia = si chiede; le righe restano della stazione da cui arrivano, anche chiudendo il programma.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class QtcSeriesTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ScoringEngine Eng(string id = "WAECW", string me = "IC8TEM") => new(PauseGuardTests.Def(id), new StationInfo { Call = me }, Cty);
    static List<QtcRowData> Rows(int n) => Enumerable.Range(1, 10).Select(i => i <= n ? new QtcRowData($"10{i:00}", $"DL{i % 10}AA", $"{100 + i}") : new QtcRowData()).ToList();
    static QtcCheck Rx(string group, List<QtcRowData> rows, string from = "W1AW", params Qtc[] have) => QtcSeries.Check(Eng(), have, false, from, group, rows);

    [Fact] public void CompletaELeggibile_siSalva()
    {
        var c = Rx("3/10", Rows(10));
        Assert.True(c.Complete); Assert.True(c.CanSave); Assert.Equal(10, c.Good.Count);
        Assert.True(Rx("3 / 4", Rows(4)).Complete);
        Assert.Equal("3/4", QtcSeries.GroupFor("3 / 4", 4));   // mai spazi: nel Cabrillo sposterebbero le colonne
    }

    [Fact] public void Incompleta_siChiede()
    {
        var c = Rx("3/10", Rows(5));
        Assert.False(c.Complete); Assert.True(c.CanSave); Assert.Equal(5, c.Good.Count);
        Assert.Equal("Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?\n• mancano 5 righe", c.Question);
    }

    [Theory]
    [InlineData("", "manca l'intestazione (serie e numero di righe)", "?/5")]
    [InlineData("/10", "manca il numero della serie", "?/10")]
    [InlineData("/5", "manca il numero della serie", "?/5")]
    public void SenzaIntestazione_eIncompleta(string group, string why, string stored)
    {
        var c = Rx(group, Rows(5));
        Assert.False(c.Complete); Assert.True(c.CanSave);
        Assert.Equal(new[] { why }, c.Reasons);
        Assert.StartsWith("Ricevute 5 righe da W1AW: salvarle o cancellarle?", c.Question);
        Assert.Equal(stored, QtcSeries.GroupFor(group, 5));
    }

    [Fact] public void RigheDubbieEMancanti()
    {
        var r = Rows(10);
        r[2] = r[2] with { Doubt = true }; r[4] = r[4] with { Nr = "" }; r[6] = r[6] with { Time = "2561" }; r[9] = r[8];
        var c = Rx("3/10", r);
        Assert.Equal(new[] { 0, 1, 2, 3, 5, 7, 8 }, c.Good);
        Assert.Contains("riga 5: manca il numero", c.Reasons);
        Assert.Contains("riga 7: orario «2561» non valido (hhmm)", c.Reasons);
        Assert.Contains("da controllare la riga 3", c.Reasons);
        Assert.Contains("righe 9 e 10 uguali", c.Reasons);
        Assert.EndsWith("Salvando, restano fuori: 5, 7, 10.", c.Question);
    }

    [Fact] public void NienteDaSalvare()
    {
        var c = Rx("", new List<QtcRowData> { new("10", "", "") });
        Assert.False(c.CanSave);
        Assert.StartsWith("Ricevuta 1 riga da W1AW", c.Question);
        Assert.NotNull(Rx("3/2", Rows(0)).Error);
        Assert.NotNull(Rx("3/2", Rows(2), from: "").Error);
    }

    /// <summary>Direzione non ammessa e limite di 10: in ricezione si chiede sempre, mai un blocco né un salvataggio zitto.</summary>
    [Fact] public void DirezioneELimite()
    {
        var c = Rx("3/2", Rows(2), from: "DL1ABC");
        Assert.True(c.CanSave); Assert.False(c.Complete);
        Assert.Contains("Con DL1ABC no: nel WAE CW/SSB i QTC vanno solo dalle stazioni extraeuropee a quelle europee", c.Reasons);
        var have = Enumerable.Range(0, 7).Select(_ => new Qtc { SenderCall = "W1AW", ReceiverCall = "IC8TEM", Group = "1/7" }).ToArray();
        Assert.Contains("con W1AW restano 3 QTC su 10", Rx("3/5", Rows(5), "W1AW", have).Reasons);
        Assert.True(Rx("3/3", Rows(3), "W1AW", have).Complete);
    }

    [Fact] public void Trasmissione()
    {
        QtcCheck Tx(string group, List<QtcRowData> rows, string to = "DL1ABC") => QtcSeries.Check(Eng(me: "W1AW"), Array.Empty<Qtc>(), true, to, group, rows);
        Assert.True(Tx("1/5", Rows(5)).Complete);
        Assert.Equal("Serie 1/10: le righe compilate sono 5, il numero dopo la barra deve essere 5", Tx("1/10", Rows(5)).Error);
        Assert.Equal("Riga 1: non si passa a una stazione un suo QSO", Tx("1/5", Rows(5), "DL1AA").Error);
        var jp = Tx("1/5", Rows(5), "JA1XYZ");
        Assert.Null(jp.Error); Assert.NotNull(jp.Warning);
    }

    static readonly DateTime Air = new(2027, 8, 14, 10, 30, 0, DateTimeKind.Utc);
    /// <summary>Serie di <paramref name="n"/> righe, di cui le prime <paramref name="gone"/> partite.</summary>
    static List<QtcRowData> SentRows(int n, int gone) => Rows(n).Select((r, i) => i < gone ? r with { AtUtc = Air } : r).ToList();

    /// <summary>Mandata a W1AW e non salvata: la domanda nomina sempre W1AW, ed entrano solo le righe partite.</summary>
    [Fact] public void SerieMandata_siChiedeSempre()
    {
        var all = QtcSeries.CheckSent("DL1ABC", "12/10", SentRows(10, 10), false);
        Assert.True(all.CanSave); Assert.Equal(10, all.Good.Count); Assert.Empty(all.Reasons);
        Assert.Equal("La serie QTC 12/10 mandata a DL1ABC non è ancora nel log: salvarla o cancellarla?\nCancellandola, i suoi QSO tornano fra quelli da mandare.", all.Question);
        var part = QtcSeries.CheckSent("DL1ABC", "12/10", SentRows(10, 4), false);
        Assert.Equal(new[] { 0, 1, 2, 3 }, part.Good); Assert.Equal(10, part.Filled);
        Assert.Contains("• mandate 4 righe su 10: salvando entrano solo quelle", part.Question);
        Assert.Contains("• mandata 1 riga su 10: salvando entra solo quella", QtcSeries.CheckSent("DL1ABC", "12/10", SentRows(10, 1), false).Question);
        Assert.False(QtcSeries.CheckSent("", "12/10", SentRows(10, 10), false).CanSave);
    }

    [Fact] public void SerieMandata_inFoniaSenzaSegnareLeRighe()
    {
        var c = QtcSeries.CheckSent("DL1ABC", "2/5", SentRows(5, 0), true);
        Assert.Equal(5, c.Good.Count); Assert.Contains("nessuna riga è segnata come mandata: salvando entrano tutte", c.Reasons);
        Assert.Empty(QtcSeries.CheckSent("DL1ABC", "2/5", SentRows(5, 0), false).Good);   // CW e RTTY: partita solo l'intestazione
        Assert.Equal(2, QtcSeries.CheckSent("DL1ABC", "2/5", SentRows(5, 2), true).Good.Count);
    }

    [Fact] public void SeriePresaIntantoDaUnAltraPostazione()
    {
        Qtc T(string group, string time, string call, bool sent = true) => new() { Sent = sent, ReceiverCall = "DL9ZZ", SenderCall = "W1AW", Group = group, QsoTime = time, QsoCall = call, QsoNr = "1" };
        Assert.Null(QtcSeries.TakenMeanwhile(Array.Empty<Qtc>(), "3/5", Rows(5)));
        Assert.Null(QtcSeries.TakenMeanwhile(new[] { T("2/1", "0900", "K1ABC") }, "3/5", Rows(5)));
        Assert.Equal("la serie 3 è già stata mandata a DL9ZZ", QtcSeries.TakenMeanwhile(new[] { T("3/1", "0900", "K1ABC") }, "3/5", Rows(5)));
        Assert.Equal("il QSO 1002 DL2AA è già stato mandato", QtcSeries.TakenMeanwhile(new[] { T("2/1", "1002", "DL2AA") }, "3/5", Rows(5)));
        Assert.Null(QtcSeries.TakenMeanwhile(new[] { T("3/1", "1002", "DL2AA", sent: false) }, "3/5", Rows(5)));   // ricevuta: è la numerazione di un altro
    }

    [Theory]
    [InlineData("W1AW", "W1AW/4", true, true)]
    [InlineData("W1AW", "W2AW", true, false)]      // lavorata W1AW: W2AW è un'altra
    [InlineData("W1AW", "JA1XYZ", true, false)]
    [InlineData("W1AW", "JA1XYZ", false, false)]
    [InlineData("W1A", "W1AW", false, true)]       // ancora da finire di scrivere
    [InlineData("W1AV", "W1AW", false, true)]      // copiato male e corretto
    public void StessaStazione(string from, string now, bool worked, bool same) => Assert.Equal(same, QtcSeries.SameSender(from, now, worked));

    [Fact] public void LeRigheSiRitrovanoConLaLoroStazione()
    {
        var f = Path.Combine(Path.GetTempPath(), "ya-qtc-" + Guid.NewGuid().ToString("N") + ".qtc.json");
        try
        {
            var r = Rows(5); r[1] = r[1] with { Doubt = true, AtUtc = new DateTime(2027, 8, 14, 10, 5, 0, DateTimeKind.Utc) };
            QtcDraft.Save(f, new QtcDraft { Station = "W1AW", Group = "3/10", Band = "20", FreqKHz = 14025.5, Mode = Mode.CW, Rows = r });
            var d = QtcDraft.Load(f)!;
            Assert.Equal(("W1AW", "3/10", "20", 14025.5, Mode.CW), (d.Station, d.Group, d.Band, d.FreqKHz, d.Mode));
            Assert.Equal(r, d.Rows);
            QtcDraft.Save(f, null);
            Assert.False(File.Exists(f)); Assert.Null(QtcDraft.Load(f));
            File.WriteAllText(f, "{ rotto"); Assert.Null(QtcDraft.Load(f));
        }
        finally { File.Delete(f); }
    }
}
