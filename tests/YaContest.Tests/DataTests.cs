// YA-CONTEST — GPL-3.0-or-later
using System.Text;
using Xunit;
using YaContest.Core.Data;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class DataTests
{
    static string TempDir()
    {
        var d = Path.Combine(Path.GetTempPath(), "yac_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(d);
        return d;
    }

    // ---------- Master.dta ----------

    [Fact]
    public void MasterDta_BucketIndex_PairOrdering()
    {
        Assert.Equal(0, MasterDta.SymbolIndex('A'));
        Assert.Equal(26, MasterDta.SymbolIndex('0'));
        Assert.Equal(36, MasterDta.SymbolIndex('/'));
        Assert.Equal("AA", MasterDta.BucketName(0));
        Assert.Equal("A/", MasterDta.BucketName(36));
        Assert.Equal("BA", MasterDta.BucketName(37));
        // IZ8BAD → IZ, Z8, 8B, BA, AD (coppie distinte)
        var b = MasterDta.BucketsOf("IZ8BAD").Select(MasterDta.BucketName).ToList();
        Assert.Equal(new[] { "IZ", "Z8", "8B", "BA", "AD" }, b);
        // coppia ripetuta contata una volta sola
        Assert.Single(MasterDta.BucketsOf("AAA"));
    }

    [Fact]
    public void MasterDta_WriteRead_RoundTrip()
    {
        var m = MasterDta.FromCalls(new[] { "IK0ABC", "I2XYZ", "IZ8BAD", "IV3/HB9CAT", "W1AW", "JA1ZZZ" }, "VER20261219");
        var bytes = m.ToBytes();
        Assert.Equal(bytes.Length, BitConverter.ToInt32(bytes, MasterDta.BucketCount * 4));   // offset finale = lunghezza
        var r = MasterDta.Read(bytes);
        Assert.Equal(m.Calls, r.Calls);
        Assert.Equal("VER20261219", r.Version);
        Assert.Equal(bytes, r.ToBytes());
        // bucket "BA" contiene IZ8BAD in ordine decrescente
        int start = BitConverter.ToInt32(bytes, 37 * 4), end = BitConverter.ToInt32(bytes, 38 * 4);
        Assert.Equal("IZ8BAD\0", Encoding.ASCII.GetString(bytes, start, end - start));
    }

    [Fact]
    public void MasterDta_PinnedFirst_Reproduced()
    {
        var m = MasterDta.FromCalls(new[] { "AB1C", "ZB1C" });
        m.PinnedFirst.Add("AB1C");
        var bytes = m.ToBytes();
        var r = MasterDta.Read(bytes);
        Assert.Contains("AB1C", r.PinnedFirst);
        Assert.Equal(bytes, r.ToBytes());
    }

    [Fact]
    public void MasterDta_SplitVhf()
    {
        Assert.Equal(("F6BYV", "JN28AK"), MasterDta.SplitVhf("F6BYVJN28AK"));
        Assert.Equal(("SP2ERZ", "JO94HI"), MasterDta.SplitVhf("SP2ERZJO94HI"));
        Assert.Equal(("YT8A", "KN04ER"), MasterDta.SplitVhf("YT8AKN04ER"));
        Assert.Equal(("I2XYZ", ""), MasterDta.SplitVhf("I2XYZ"));
        Assert.Equal("F6BYVJN28AK", MasterDta.JoinVhf("f6byv", "jn28ak"));
    }

    // ---------- SCP ----------

    static ScpDatabase Scp()
    {
        var db = new ScpDatabase();
        db.LoadScpText("# commento\nIK0ABC\nIK0ABD\nI2XYZ\nDL1ABC\nIK0TBC\nIK0ABCD\nK1ABC\nOH2BH\nOH5BH\nIQ1ABC\n");
        return db;
    }

    [Fact]
    public void Scp_PartialMatches_SubstringAndWildcard()
    {
        var db = Scp();
        Assert.Equal(10, db.Count);
        var p = db.PartialMatches("ABC");
        Assert.Contains("IK0ABC", p); Assert.Contains("DL1ABC", p); Assert.Contains("K1ABC", p); Assert.DoesNotContain("IK0ABD", p);
        var w = db.PartialMatches("K0?BC");
        Assert.Equal(new[] { "IK0ABC", "IK0ABCD", "IK0TBC" }, w.OrderBy(x => x).ToArray());
        Assert.Equal(2, db.PartialMatches("ABC", 2).Count);
        Assert.Empty(db.PartialMatches("QQQ"));
        Assert.NotEmpty(db.PartialMatches("I"));   // frammento di un carattere: scansione completa
    }

    [Fact]
    public void Scp_NPlusOne_FindsEditDistanceOne()
    {
        var db = Scp();
        var c = db.NPlusOne("IK0ABE", "CW").Select(x => x.Call).ToList();
        Assert.Contains("IK0ABC", c); Assert.Contains("IK0ABD", c);
        var ins = db.NPlusOne("K0ABC", "CW").Select(x => x.Call).ToList();   // manca la I
        Assert.Contains("IK0ABC", ins);
        var del = db.NPlusOne("IK0ABCE", "CW").Select(x => x.Call).ToList(); // carattere in più
        Assert.Contains("IK0ABC", del); Assert.Contains("IK0ABCD", del);
    }

    [Fact]
    public void Scp_NPlusOne_RankingDependsOnMode()
    {
        var db = new ScpDatabase();
        db.AddRange(new[] { "OH2BH", "OH5BH", "OH2SH" });
        // CW: H/5 (.... / .....) e H/S sono errori di un punto
        var cw = db.NPlusOne("OH2HH", "CW");
        Assert.Equal("OH2SH", cw.First().Call);           // S/H: un punto in più o in meno
        Assert.Equal(2, cw.Count);
        Assert.True(Confusion.Substitution('E', 'T', ConfusionMode.CW) > Confusion.Substitution('E', 'Q', ConfusionMode.CW));
        Assert.True(Confusion.Substitution('S', 'H', ConfusionMode.CW) > Confusion.Substitution('S', 'Q', ConfusionMode.CW));
        // RTTY: shift LTRS/FIGS perso (T ↔ 5, Q ↔ 1) è massimo
        Assert.Equal(Confusion.Code('T'), Confusion.Code('5'));
        Assert.Equal(Confusion.Code('Q'), Confusion.Code('1'));
        Assert.True(Confusion.Substitution('T', '5', ConfusionMode.RTTY) > Confusion.Substitution('T', 'O', ConfusionMode.RTTY));
        // E (00001) e A (00011) differiscono di un bit
        Assert.True(Confusion.Substitution('E', 'A', ConfusionMode.RTTY) >= 0.8);
        // SSB: B/D/P/T/V, M/N, F/S
        Assert.True(Confusion.Substitution('M', 'N', ConfusionMode.SSB) > Confusion.Substitution('M', 'K', ConfusionMode.SSB));
        Assert.True(Confusion.Substitution('B', 'P', ConfusionMode.SSB) > 0.5);
        Assert.True(Confusion.Substitution('F', 'S', ConfusionMode.SSB) > 0.5);
        var rt = new ScpDatabase(); rt.AddRange(new[] { "IT9ABC", "IO9ABC" });
        Assert.Equal("IT9ABC", rt.NPlusOne("I59ABC", "RTTY").First().Call);
    }

    // ---------- Call history ----------

    const string Ch = "# call history di prova\n!!Order!!,Call,Name,Loc1,Exch1\nIK0ABC,Mario,RM,JN61\n\"I2XYZ\",\"Luigi, detto Gigi\",MI,JN45\n// altro commento\n!!Order!!,Call,Exch1\nDL1ABC,JO62\n";

    [Fact]
    public void CallHistory_ParseLookupReverse()
    {
        var h = CallHistory.Parse(Ch);
        Assert.Equal(3, h.Count);
        Assert.Equal("Mario", h.Lookup("ik0abc")!["Name"]);
        Assert.Equal("Luigi, detto Gigi", h.Get("I2XYZ", "name"));
        Assert.Equal("JO62", h.Get("DL1ABC", "Exch1"));
        Assert.Null(h.Lookup("W1AW"));
        Assert.Equal(new[] { "I2XYZ" }, h.FindByField("Loc1", "mi"));
        var re = CallHistory.Parse(h.ToText());
        Assert.Equal("Luigi, detto Gigi", re.Get("I2XYZ", "Name"));
    }

    // ---------- Locatori ----------

    [Fact]
    public void LocatorDatabase_ricerca_inversa()
    {
        var db = new LocatorDatabase();
        db.LoadVhfCsv("\"IK0ABC\";\"JN61FW\"\n\"IK0XYZ\";\"JN61AA\"\n\"S51ZO\";\"JN76TO\"\n");
        Assert.Equal(new[] { "IK0ABC", "IK0XYZ" }, db.CallsInLocator("jn61"));
        Assert.Equal(new[] { "IK0ABC" }, db.CallsInLocator("JN61FW"));
        Assert.Empty(db.CallsInLocator("JN6"));
    }

    [Fact]
    public void LocatorDatabase_PriorityConflictAndCleaning()
    {
        var db = new LocatorDatabase();
        var r1 = db.LoadVhfCsv("\"IK0ABC\";\"JN61FW\"\n\"\";\"JN61AA\"\n\"*ERROR\";\"JN85EI\"\n\"0E1DWC\";\"JN88EG\"\n\"0DF5TV\";\"JN48OL\"\n\"I2XYZ\";\"XX99\"\n\"S51ZO\";\"JN76TO23\"\n");
        Assert.Equal(1, r1.EmptyCall); Assert.Equal(1, r1.ErrorCall); Assert.Equal(1, r1.ZeroToO); Assert.Equal(1, r1.InvalidCall); Assert.Equal(1, r1.InvalidLocator);
        Assert.Equal(3, r1.Added);
        var c3 = db.LoadCall3("// CALL3\nIK0ABC,JN61FX,,,\n");
        Assert.Equal(1, c3.Added);
        var res = db.Lookup("IK0ABC");
        Assert.Equal("JN61FX", res.Best);                       // CALL3 vince su vhf.csv
        Assert.False(res.Conflict);                             // stesso quadrato JN61
        db.Add("IK0ABC", "JN62AA", LocatorSource.CallHistory);
        res = db.Lookup("IK0ABC");
        Assert.Equal("JN62AA", res.Best);
        Assert.True(res.Conflict);
        Assert.Equal(3, res.Candidates.Count);
        var oe = db.Lookup("OE1DWC");
        Assert.True(oe.Suspicious); Assert.Equal("JN88EG", oe.Best);
        Assert.Equal("JN76TO23", db.Lookup("S51ZO").Best);       // locatore a 8 caratteri valido
        var eme = db.LoadEmeDb("9A2UV,JN95GM,04/2024\nAA6I,DM06FM,06/2023\n");
        Assert.Equal(2, eme.Added);
        Assert.Equal("06/2023", db.Lookup("AA6I").Candidates[0].Date);
        var dta = MasterDta.FromCalls(new[] { "F6BYVJN28AK" });
        db.LoadMasterVhf(dta);
        Assert.Equal(LocatorSource.MasterVhf, db.Lookup("F6BYV").Candidates[0].Source);
    }

    // ---------- Elenchi ----------

    [Fact]
    public void ValueLists_LoadAndValidate()
    {
        var dir = TempDir();
        File.WriteAllText(Path.Combine(dir, "it_prov.csv"), "# commento\nsigla;nome\nRM;Roma\nMI;Milano\n");
        var v = ValueLists.LoadFolder(dir);
        Assert.True(v.IsValid("it_prov", "rm"));
        Assert.False(v.IsValid("it_prov", "XX"));
        Assert.True(v.IsValid("sconosciuto", "XX"));
        Assert.Equal("Roma", v.Name("it_prov", "RM"));
        Assert.Equal(new[] { "MI" }, v.Complete("it_prov", "m"));
    }

    [Fact]
    public void ValueLists_RepositoryLists()
    {
        var dir = FindRepoDir("data/lists");
        if (dir == null) return;
        var v = ValueLists.LoadFolder(dir);
        Assert.Equal(279, v.Codes("asc").Count);
        Assert.True(v.Codes("it_prov").Count >= 107);
        Assert.Equal(85, v.Codes("arrl_sections").Count);
        Assert.Equal(51, v.Codes("us_states").Count);
        Assert.Equal(15, v.Codes("ve_provinces").Count);   // 14 sigle ARRL + NL (RAC)
        Assert.True(v.IsValid("asc", "A01"));
        Assert.True(v.IsValid("it_prov", "SU"));
    }

    internal static string? FindRepoDir(string rel)
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null)
        {
            var p = Path.Combine(d.FullName, rel);
            if (Directory.Exists(p)) return p;
            d = d.Parent;
        }
        return null;
    }

    // ---------- IOTA ----------

    [Fact]
    public void Iota_NormalizeAndValidate()
    {
        Assert.Equal("EU-131", Iota.Normalize("EU131"));
        Assert.Equal("EU-131", Iota.Normalize("eu-131"));
        Assert.Equal("AF-001", Iota.Normalize("AF1"));
        Assert.Null(Iota.Normalize("XX-001"));
        Assert.Null(Iota.Normalize("EU-000"));
        var io = Iota.Parse("[{\"refno\":\"AF-001\",\"name\":\"Agalega Islands\",\"dxcc_num\":\"4\",\"latitude_max\":\"-10.75\",\"latitude_min\":\"-10.00\",\"longitude_max\":\"57.00\",\"longitude_min\":\"56.25\"},{\"refno\":\"EU-131\",\"name\":\"Test\",\"dxcc_num\":\"248\"}]",
            "[{\"dxcc_num\":\"4\",\"refno\":\"AF-001\"}]");
        Assert.Equal(2, io.Count);
        Assert.True(io.IsValid("EU131"));
        Assert.False(io.IsValid("EU-132"));
        Assert.Equal(4, io.Get("af001")!.Dxcc);
        Assert.Equal("AF-001", io.OnlyIotaForDxcc(4));
    }

    // ---------- UDC ----------

    const string Udc = "[Author]\nAuthorName=Test\nCallsign=I0XXX\n[File]\nRevision =1.0.0\nDescription =Province as exchange.\n[Contest]\nName =ARIRTTY\nDisplayName =ARI RTTY 80/40m\nCabrilloName =ARIRTTY\nMode =RTTY\nDupeType =3\nMultiplier1Name =Sect\nPointsPerContact =MyCountry, 1, SameContinent, 2, OtherContinent, 3\nMultSqlString =Section\nMultWindowType =ARI\nIsMultPer =1 \nEntryWindowInfo =SntNrText, 700,  Exchange1Text, 500 \nFrameText =SntNr   prov\nCabrilloString =SentExchPart2, 2, SentNr, 4, CallSign, 13, RcvNr, 8, Exchange1, 3 \nIsMultPer =\nBonusPoints = F, 25\nWebAddress =http://example.org/\n";

    [Fact]
    public void UdcImport_ConvertsBasics()
    {
        var d = UdcImport.Parse(Udc);
        Assert.Equal("ARIRTTY", d.Id);
        Assert.Equal("ARI RTTY 80/40m", d.Name);
        Assert.Equal("ARIRTTY", d.Cabrillo);
        Assert.Equal(new[] { "RTTY" }, d.Modes);
        Assert.Equal("bandmode", d.Dupe);
        Assert.Single(d.Mults);
        Assert.Equal("band", d.Mults[0].Per);                // IsMultPer =1 (la seconda riga vuota è ignorata)
        Assert.StartsWith("rcvd:", d.Mults[0].Source);
        var f = d.Rcvd["*"];
        Assert.Contains(f, x => x.Kind == "serial");
        Assert.Contains(f, x => x.List == "it_prov");
        Assert.Equal(3, d.Points.Count);
        Assert.Equal("sameCountry", d.Points[0].When.Rel);
        Assert.Equal(3, d.Points.Single(p => p.When.Rel == "otherContinent").Points);
        Assert.Contains("BonusPoints", d.Notes);
        Assert.Equal("pointsTimesMults", d.Score);
        Assert.Contains("serial", d.Sent["*"]);
    }

    [Fact]
    public void UdcImport_PointsForms()
    {
        var d = UdcImport.Parse("[Contest]\nName=X\nPointsPerContact = 160m, 5, CW, 3, EU, 2, 1\nMultSqlString=CountryPrefix\nIsMultPer=4\n");
        Assert.Equal("160", d.Points[0].When.Band![0]);
        Assert.Equal("CW", d.Points[1].When.Mode![0]);
        Assert.Equal("CONT_EU", d.Points[2].When.His);
        Assert.Equal(1, d.Points[^1].Points);
        Assert.Equal("contest", d.Mults[0].Per);
        Assert.Equal("dxcc", d.Mults[0].Source);
        var k = UdcImport.Parse("[Contest]\nName=VHFX\nPointsPerContact = 1/600/10; 601/1200/13;\n");
        Assert.NotNull(k.Distance);
        Assert.Contains("tabella", k.Notes);
    }

    // ---------- N1MM DB ----------

    [Fact]
    public void N1mmImport_RecomputesBandFromFrequency()
    {
        var dir = TempDir();
        var path = Path.Combine(dir, "n1mm.s3db");
        using (var c = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=" + path))
        {
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"CREATE TABLE DXLOG (TS DATETIME, Call VARCHAR(15), Freq DOUBLE, Mode VARCHAR(6), ContestName VARCHAR(10), SNT VARCHAR(10), RCV VARCHAR(15),
                NR INTEGER, Sect VARCHAR(8), ZN TINYINT, SentNr INTEGER, Points INTEGER, Band FLOAT, Exchange1 VARCHAR(20), ContestNR INTEGER, GridSquare VARCHAR(6), ContactType VARCHAR(1), IsRunQSO TINYINT, RadioNR TINYINT);
              INSERT INTO DXLOG VALUES ('2024-01-01 10:00:00','IK0ABC',14025.5,'CW','CQWWCW','599','599',0,'',15,1,3,14,'',1,'','',1,1);
              INSERT INTO DXLOG VALUES ('2024-01-01 10:01:00','DL1ABC',50313,'FT8','DX','-10','-12',0,'',0,2,1,50313,'',2,'JO62','',0,1);
              INSERT INTO DXLOG VALUES ('2024-01-01 10:02:00','I2XYZ',7012,'LSB','ARI','59','59',12,'',0,3,1,7,'MI',1,'','D',0,2);";
            cmd.ExecuteNonQuery();
        }
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        var all = N1mmDatabaseImport.ReadQsos(path);
        Assert.Equal(3, all.Count);
        Assert.Equal("20", all[0].Qso.Band);
        Assert.Equal(Mode.CW, all[0].Qso.Mode);
        Assert.Equal(new[] { "15" }, all[0].Qso.RcvdExch);
        Assert.Equal("6", all[1].Qso.Band);
        Assert.Equal(new[] { "JO62" }, all[1].Qso.RcvdExch);
        Assert.Equal(Mode.SSB, all[2].Qso.Mode);
        Assert.True(all[2].IsDupe);
        Assert.Equal(new[] { "12", "MI" }, all[2].Qso.RcvdExch);
        Assert.Equal(2, N1mmDatabaseImport.ReadQsos(path, 1).Count);
        var list = N1mmDatabaseImport.ListContests(path);
        Assert.Equal(2, list.Count);
    }

    // ---------- LogStore ----------

    static Qso Q(string call, int nr) => new()
    {
        TimeUtc = new DateTime(2024, 1, 1, 10, nr, 0, DateTimeKind.Utc), FreqKHz = 14025, Band = "20", Mode = Mode.CW, Call = call,
        SentRst = "599", RcvdRst = "599", SentNr = nr, RcvdExch = new[] { "599", nr.ToString() },
    };

    [Fact]
    public void LogStore_InsertUpdateDeleteUndo()
    {
        var dir = TempDir();
        var db = Path.Combine(dir, "log.db");
        using (var s = new LogStore(db))
        {
            var a = Q("IK0ABC", 1); s.Insert(a);
            var b = Q("DL1ABC", 2); s.Insert(b);
            b.Call = "DL1ABD"; s.Update(b);
            Assert.Equal("DL1ABD", s.Get(b.Id)!.Call);
            Assert.True(s.Delete(a.Id));
            Assert.Equal(1, s.QsoCount);
            s.InsertQtc(new Qtc { TimeUtc = DateTime.UtcNow, Band = "20", ReceiverCall = "DL1ABD", SenderCall = "W1AW", Group = "1/10", QsoTime = "1000", QsoCall = "K1ABC", QsoNr = "001" });
            Assert.Single(s.LoadQtcs());
            Assert.True(s.Undo());                 // annulla QTC
            Assert.Empty(s.LoadQtcs());
            Assert.True(s.Undo());                 // annulla cancellazione di IK0ABC
            Assert.Equal(2, s.QsoCount);
            Assert.True(s.Undo());                 // annulla modifica
            Assert.Equal("DL1ABC", s.Get(b.Id)!.Call);
            Assert.Equal(new[] { "599", "2" }, s.Get(b.Id)!.RcvdExch);
            Assert.Contains("DL1ABC", s.UndoDescription);
        }
        // riapertura: lo stack di annullamento è ricostruito dal journal
        using (var s = new LogStore(db))
        {
            Assert.True(s.Undo());                 // annulla inserimento DL1ABC
            Assert.Equal(1, s.QsoCount);
            Assert.True(s.Undo());                 // annulla inserimento IK0ABC
            Assert.Equal(0, s.QsoCount);
            Assert.False(s.Undo());
        }
    }

    [Fact]
    public void LogStore_RecoverFromJournal()
    {
        var dir = TempDir();
        var db = Path.Combine(dir, "log.db");
        using (var s = new LogStore(db))
        {
            for (int i = 1; i <= 5; i++) s.Insert(Q("CALL" + i, i));
            var q = s.LoadQsos()[2]; q.Call = "EDITED"; s.Update(q);
            s.Delete(s.LoadQsos()[0].Id);
        }
        // simula una riga troncata da un crash
        File.AppendAllText(db + ".journal", "99\t2024-01-01T00:00:00Z\tI\tQSO\t");
        var rec = Path.Combine(dir, "recovered.db");
        using var r = LogStore.Recover(db + ".journal", rec);
        var list = r.LoadQsos();
        Assert.Equal(4, list.Count);
        Assert.Contains(list, x => x.Call == "EDITED");
        Assert.DoesNotContain(list, x => x.Call == "CALL1");
        Assert.Equal(Mode.CW, list[0].Mode);
    }

    [Fact]
    public void ValueLists_N1mmSec()
    {
        var v = new YaContest.Core.Data.ValueLists();
        var n = v.AddN1mmSec("'commento\r\nType=ARI  SubType=\r\nAG\r\nAL\r\n\r\nType=ExchPoint  SubType=\r\n0101     02\r\n0102     14\r\n");
        Assert.Equal(2, n);
        Assert.True(v.IsValid("n1mm:ARI", "AG"));
        Assert.False(v.IsValid("n1mm:ARI", "ZZ"));
        Assert.Equal(2, v.Codes("n1mm:EXCHPOINT").Count);
    }

    [Fact]
    public void ValueLists_QarTestMlt()
    {
        var v = new YaContest.Core.Data.ValueLists();
        Assert.Equal(2, v.AddQarTestMlt("ARRLDX", "// commento\r\nCT|Connecticut|1\r\nME|Maine|1\r\n"));
        Assert.True(v.IsValid("qar:ARRLDX", "ct"));
    }
}
