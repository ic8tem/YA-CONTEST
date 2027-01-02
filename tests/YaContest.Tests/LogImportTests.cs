// YA-CONTEST — GPL-3.0-or-later
using System.Text;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Tests.Sim;
using Xunit;

namespace YaContest.Tests;

/// <summary>Riepilogo prima di importare, copia del log, un Annulla solo; paesi aggiornati a log aperto; file EDI corretti a mano.</summary>
public class LogImportTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "yac_importa_" + Guid.NewGuid().ToString("N"));
    public LogImportTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, true);

    static ContestDefinition Def(string f) => SimWorld.Instance.Defs.First(d => d.File == f).Def;
    static readonly StationInfo Me = new() { Call = "IC8TEM", CqZone = 15 };
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    ContestSession Open(string def = "CQWWCW", CtyDat? cty = null) => new(Def(def), Me.Copy(), cty ?? SimWorld.Instance.Cty, Path.Combine(_dir, "log.yalog"));
    static Qso Q(string call, int min) => new() { TimeUtc = T0.AddMinutes(min), Band = "20", FreqKHz = 14030, Mode = Mode.CW, Call = call, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" } };
    static string Row(string call, int min) => $"QSO: 14030 CW {T0.AddMinutes(min):yyyy-MM-dd HHmm} IC8TEM 599 15 {call} 599 14\n";
    static string Cab(string rows, string call = "IC8TEM", string contest = "CQ-WW-CW") => $"START-OF-LOG: 3.0\nCONTEST: {contest}\nCALLSIGN: {call}\n{rows}END-OF-LOG:\n";
    static LogImport Look(ContestSession s, string text, string name = "altro.log") => LogImport.Prepare(s.Engine, s.Me, s.Log, s.Qtcs, Path.Combine("x", name), text);

    [Fact]
    public void Il_riepilogo_dice_quanti_QSO_le_date_e_il_nominativo_senza_toccare_il_log()
    {
        var s = Open(); s.Add(Q("DL1AAA", 0));
        var r = Look(s, Cab(Row("DL1AAA", 0) + Row("DL2AAA", 5) + Row("DL3AAA", 65)));
        Assert.Equal(("altro.log", "IC8TEM", "CQ-WW-CW"), (r.File, r.Call, r.Contest));
        Assert.Equal((3, 2), (r.Qsos.Count, r.New.Count));
        Assert.Equal("28/11/2026 00:00 – 28/11/2026 01:05 UTC", r.Dates);
        Assert.Empty(r.Warnings); Assert.Single(s.Log);
    }

    [Fact]
    public void Il_riepilogo_avvisa_di_nominativo_e_contest_diversi_e_di_un_file_vuoto()
    {
        var s = Open();
        Assert.Contains(Look(s, Cab(Row("DL1AAA", 0), "IK8XYZ")).Warnings, w => w.Contains("«IK8XYZ»") && w.Contains("«IC8TEM»"));
        Assert.Contains(Look(s, Cab(Row("DL1AAA", 0), contest: "ARRL-DX-CW")).Warnings, w => w.Contains("«ARRL-DX-CW»"));
        var e = Look(s, Cab("")); Assert.Contains(e.Warnings, w => w.Contains("nessun QSO")); Assert.Equal("", e.Dates);
    }

    [Fact]
    public void Lo_stesso_QSO_in_due_file_entra_una_volta_e_un_ADIF_va_bene()
    {
        var s = Open();
        var a = Look(s, Cab(Row("DL1AAA", 0) + Row("DL2AAA", 5)));
        var b = Look(s, "<EOH>\n<CALL:6>DL2AAA<QSO_DATE:8>20261128<TIME_ON:4>0005<BAND:3>20M<MODE:2>CW<EOR>\n<CALL:6>DL3AAA<QSO_DATE:8>20261128<TIME_ON:4>0009<BAND:3>20M<MODE:2>CW<EOR>\n", "b.adi");
        Assert.Equal((2, 2), (a.New.Count, b.New.Count));
        s.Add(Q("DL1AAA", 0));   // arrivato mentre la finestra era aperta
        Assert.Equal(new[] { "DL2AAA", "DL3AAA" }, LogImport.ToAdd(s.Def, s.Log, s.Qtcs, new[] { a, b }).Qsos.Select(q => q.Call));
    }

    [Fact]
    public void QSO_e_QTC_importati_si_tolgono_con_un_Annulla_solo_anche_sul_disco()
    {
        Qtc T(string c) => new() { TimeUtc = T0, Band = "20", SenderCall = "K1ABC", ReceiverCall = "IC8TEM", Group = "1/2", QsoCall = c, QsoTime = "1300", QsoNr = "1" };
        var s = Open("WAECW"); s.Add(Q("K9AAA", 0)); s.AddQtc(T("DL9AA"));
        s.Import(new[] { Q("K1ABC", 1), Q("K2ABC", 2) }, new[] { T("DL1AA"), T("DL2AA") });
        Assert.Equal((3, 3), (s.Log.Count, s.Qtcs.Count));
        var back = Open("WAECW"); Assert.Equal((3, 3), (back.Log.Count, back.Qtcs.Count));
        Assert.True(s.Undo()); Assert.Equal("importazione di 2 QSO e 2 QTC", s.LastUndo);
        Assert.Equal("K9AAA", s.Log.Single().Call); Assert.Equal("DL9AA", s.Qtcs.Single().QsoCall);
        back = Open("WAECW"); Assert.Equal((1, 1), (back.Log.Count, back.Qtcs.Count));
    }

    [Fact]
    public void Un_QTC_cancellato_in_rete_non_toglie_dall_Annulla_il_QSO_con_lo_stesso_numero()
    {
        var s = Open("WAECW"); var t = new Qtc { TimeUtc = T0, Band = "20", SenderCall = "K1ABC", ReceiverCall = "IC8TEM", Group = "1/1", QsoCall = "DL1AA", QsoTime = "1300", QsoNr = "1" };
        s.Import(new[] { Q("K1ABC", 1) }, new[] { t }); Assert.Equal(s.Log[0].Id, s.Qtcs[0].Id);
        s.FromNetwork(() => s.DeleteQtc(t.Id));
        Assert.True(s.Undo()); Assert.Empty(s.Log); Assert.Equal("importazione di 1 QSO", s.LastUndo);
    }

    [Fact]
    public void La_copia_prima_di_importare_ha_il_log_di_prima()
    {
        var s = Open(); Assert.Equal("", s.CopyBeforeImport());
        s.Add(Q("DL1AAA", 0)); var copy = s.CopyBeforeImport();
        s.AddRange(new[] { Q("DL2AAA", 1) });
        Assert.Contains("prima-importazione", Path.GetFileName(copy)); Assert.Equal(_dir, Path.GetDirectoryName(copy));
        Assert.Equal("DL1AAA", new ContestSession(s.Def, Me.Copy(), null, copy, readOnly: true).Log.Single().Call);
    }

    /// <summary>cty.dat nuovo in piena gara: il log aperto è sempre quello, con il suo Annulla, e punti e paesi sono quelli nuovi.</summary>
    [Fact]
    public void I_paesi_nuovi_valgono_subito_senza_riaprire_il_log()
    {
        static CtyDat C(string italy, string germany) => CtyDat.Parse($"Italy: 15: 28: EU: 42.82: -12.58: -1.0: I:\n    {italy};\nGermany: 14: 28: EU: 51.00: -10.00: -1.0: DL:\n    {germany};\nUnited States: 05: 08: NA: 37.60: 91.87: 5.0: K:\n    K,W;\n");
        var cty = C("I,XX", "DL"); cty.Exceptions = new CallExceptions(); cty.Exceptions.Set(new CallException("DL9ZZ", "K"));
        var s = Open(cty: cty); s.Add(Q("XX1ABC", 0)); s.Add(Q("DL1ABC", 1)); s.Add(Q("DL9ZZ", 2));
        Assert.Equal(("I", "DL", "K"), (s.Log[0].Country, s.Log[1].Country, s.Log[2].Country)); long before = s.Score.Points;
        cty.TakeFrom(C("I", "DL,XX")); s.Rescore();
        Assert.Equal(("DL", "DL", "K"), (s.Log[0].Country, s.Log[1].Country, s.Log[2].Country));
        Assert.Equal("DL", cty.Lookup("XX9AAA")!.Entity.MainPrefix); Assert.True(s.Score.Points > before);   // prima era lo stesso paese: zero punti
        Assert.True(s.Undo()); Assert.Equal(2, s.Log.Count);
    }

    // ------------------------------------------------------------------ file EDI corretti a mano

    static byte[] B(string t) => Encoding.Latin1.GetBytes(t);
    string Edi => Path.Combine(_dir, "144", "log.edi");
    WrittenFiles Store() => new(Path.Combine(_dir, "edi-scritti.json"));

    [Fact]
    public void Un_file_EDI_cambiato_a_mano_si_riconosce_anche_dopo_un_riavvio()
    {
        var w = Store(); Assert.Equal(WrittenState.Free, w.Check(Edi, B("uno")));
        w.Write(Edi, B("uno"), T0); w.Save();
        Assert.Equal(WrittenState.Free, Store().Check(Edi, B("due")));       // come l'aveva scritto il programma
        File.WriteAllText(Edi, "mio");
        Assert.Equal(WrittenState.Changed, Store().Check(Edi, B("due")));
        Assert.Equal(WrittenState.Free, Store().Check(Edi, B("mio")));       // uguale a quello nuovo: niente da chiedere
    }

    [Fact]
    public void Il_file_tenuto_non_si_richiede_finche_non_cambia_di_nuovo()
    {
        var w = Store(); w.Write(Edi, B("uno"), T0); File.WriteAllText(Edi, "mio"); w.Keep(Edi, T0); w.Save();
        Assert.Equal(WrittenState.Kept, Store().Check(Edi, B("due")));
        File.WriteAllText(Edi, "mio, corretto ancora"); Assert.Equal(WrittenState.Changed, Store().Check(Edi, B("due")));
        w.Write(Edi, B("due"), T0); w.Save(); Assert.Equal(WrittenState.Free, Store().Check(Edi, B("tre")));   // «Riscrivi»
    }

    [Fact]
    public void File_EDI_di_una_versione_di_prima_si_guarda_se_e_piu_nuovo_del_rapporto()
    {
        var rep = Path.Combine(_dir, "rapporto.txt"); Directory.CreateDirectory(Path.GetDirectoryName(Edi)!);
        File.WriteAllText(Edi, "uno"); Assert.Equal(WrittenState.Changed, Store().Check(Edi, B("due"), rep));   // senza rapporto non si sa: si chiede
        File.WriteAllText(rep, "ok"); File.SetLastWriteTimeUtc(rep, T0);
        File.SetLastWriteTimeUtc(Edi, T0.AddSeconds(-1)); Assert.Equal(WrittenState.Free, Store().Check(Edi, B("due"), rep));
        File.SetLastWriteTimeUtc(Edi, T0.AddMinutes(1)); Assert.Equal(WrittenState.Changed, Store().Check(Edi, B("due"), rep));
    }

    [Fact]
    public void Elenco_dei_file_scritti_rotto_o_lungo_non_ferma_niente()
    {
        File.WriteAllText(Path.Combine(_dir, "edi-scritti.json"), "{rotto"); var w = Store();
        for (int i = 0; i < WrittenFiles.Max + 5; i++) w.Write(Path.Combine(_dir, "m", i + ".edi"), B("x"), T0.AddMinutes(i));
        w.Save(); w = Store();
        File.WriteAllText(Path.Combine(_dir, "m", "1004.edi"), "y"); Assert.Equal(WrittenState.Changed, w.Check(Path.Combine(_dir, "m", "1004.edi"), B("z")));
        Assert.Equal(WrittenState.Free, w.Check(Path.Combine(_dir, "m", "1003.edi"), B("z")));
    }
}
