// YA-CONTEST — GPL-3.0-or-later
// Tappe e serate dei contest: ora d'inizio giusta per la data (X6.1) e log nuovo da solo all'avvio (G1).
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class ContestStagesTests
{
    static string Root { get { var d = new DirectoryInfo(AppContext.BaseDirectory); while (!Directory.Exists(Path.Combine(d!.FullName, "data", "contests"))) d = d.Parent; return d.FullName; } }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static DateTime T(string s) => DateTime.SpecifyKind(DateTime.ParseExact(s, "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc);
    static List<Qso> Log(params string[] t) => t.Select((x, i) => new Qso { Id = i + 1, Call = "I4AA" + (char)('A' + i), Band = "2", Mode = Mode.SSB, TimeUtc = T(x) }).ToList();

    // ------------------------------------------------------------------ ora d'inizio (X6.1)

    [Theory]
    [InlineData("SEZVUSHF", "2027-03-21", "09:00")]
    [InlineData("SEZVUSHF", "2027-04-11", "08:00")]      // 432 e superiori: un'ora prima
    [InlineData("IAC", "2027-01-05", "18:00")]           // inverno
    [InlineData("IAC", "2027-07-06", "17:00")]           // estate
    [InlineData("HRSCAC", "2027-01-05", "18:00")]
    [InlineData("HRSCAC", "2027-04-06", "17:00")]
    [InlineData("ALPEADRIA", "2027-06-20", "07:00")]     // UHF
    [InlineData("ALPEADRIA", "2027-08-08", "06:00")]     // VHF
    [InlineData("NAC", "2027-01-05", "18:00")]           // ora solare
    [InlineData("NAC", "2027-04-06", "17:00")]           // ora legale
    [InlineData("OKMOONCONTEST", "2027-01-06", "19:00")] // «(1/11–31/3)»
    [InlineData("OKMOONCONTEST", "2027-05-05", "18:00")]
    [InlineData("RSGBFMAC", "2027-11-02", "19:00")]
    [InlineData("RSGBFMAC", "2027-06-01", "18:00")]
    [InlineData("RSGBUKAC", "2027-01-05", "20:00")]
    [InlineData("RSGBVHFLP", "2027-08-08", "08:00")]
    [InlineData("VENETOVU", "2027-05-08", "11:00")]      // sabato; le date scritte sono del 2026
    [InlineData("VENETOVU", "2027-05-09", "07:00")]
    [InlineData("VECCHIACCHI", "2026-12-05", "14:00")]
    [InlineData("ROMAGNAVHF", "2027-02-06", "09:00")]
    [InlineData("LAZIOVHF", "2027-08-01", "08:00")]      // due bande nello stesso giorno: una gara sola
    [InlineData("QP_GA", "2027-04-10", "18:00")]         // sabato, non l'orario della domenica
    [InlineData("CQWWCW", "2027-11-27", "00:00")]
    public void Ora_dinizio_della_data(string id, string day, string start)
    {
        var l = TimeLimits.For(Def(id), "").StartsOn(DateOnly.Parse(day, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(new[] { T(day + " " + start) }, l);
    }

    [Fact]
    public void Le_sessioni_separate_hanno_ognuna_il_suo_inizio()
    {
        var l = TimeLimits.For(Def("CWOPEN"), "").StartsOn(new DateOnly(2027, 9, 4));
        Assert.Equal(new[] { T("2027-09-04 00:00"), T("2027-09-04 12:00"), T("2027-09-04 20:00") }, l);
    }

    [Fact]
    public void Sezioni_432_i_QSO_della_prima_ora_non_sono_prove()
    {
        var lim = TimeLimits.For(Def("SEZVUSHF"), "");
        var log = Log("2027-04-11 08:05", "2027-04-11 08:30");
        Assert.Null(PreContestQsos.FindAt(lim, log, T("2027-04-11 09:05")));
        // quelli di prova veri, all'ora giusta, si propongono ancora
        Assert.Equal((T("2027-04-11 08:00"), 1), PreContestQsos.FindAt(lim, Log("2027-04-11 07:40"), T("2027-04-11 08:02")));
    }

    [Fact]
    public void IAC_dinverno_lultima_ora_e_in_gara()
    {
        var d = Def("IAC");
        var log = Log("2027-01-05 18:10", "2027-01-05 21:40");
        Assert.Equal((T("2027-01-05 18:00"), T("2027-01-05 22:00")), ContestPeriod.Find(d, "", log));
        Assert.True(ContestNow.Running(d, "", log, T("2027-01-05 21:45")));
        Assert.False(ContestNow.Running(d, "", Log(), T("2027-01-05 17:30")));
        Assert.True(ContestNow.Running(d, "", Log(), T("2027-01-05 21:45")));
        Assert.Equal((T("2027-07-06 17:00"), T("2027-07-06 21:00")), ContestPeriod.Find(d, "", Log("2027-07-06 17:10")));
    }

    [Fact]
    public void Tutti_i_contest_si_leggono_senza_errori_e_le_tappe_non_finiscono_prima_di_cominciare()
    {
        foreach (var d in ContestDefinition.LoadFolder(Path.Combine(Root, "data", "contests")))
            foreach (var s in ContestStages.Between(d, T("2026-01-01 00:00"), T("2028-12-31 00:00")))
                Assert.True(s.End == null || s.End > s.Start, d.Id);
    }

    // ------------------------------------------------------------------ log nuovo all'avvio (G1)

    static StageAction At(string id, string now, params string[] log) => ContestStages.AtStartup(Def(id), Log(log), T(now)).Action;

    [Fact]
    public void Romagna_la_tappa_dopo_ha_il_suo_log()
    {
        var a = ContestStages.AtStartup(Def("ROMAGNAVHF"), Log("2027-01-03 09:10", "2027-01-03 13:50"), T("2027-02-06 08:00"));
        Assert.Equal(new StageAdvice(StageAction.NewLog, T("2027-01-03 13:50"), T("2027-02-06 09:00"), T("2027-02-06 14:00")), a);
        Assert.Equal(StageAction.NewLog, At("ROMAGNAVHF", "2027-02-06 10:00", "2027-01-03 09:10"));   // già cominciata
        Assert.Equal(StageAction.NewLog, At("ROMAGNAVHF", "2027-02-07 08:00", "2027-02-06 09:10"));   // 1296 il giorno dopo i 432
    }

    [Theory]
    [InlineData("2027-01-03 12:00")]   // in gara
    [InlineData("2027-01-03 15:00")]   // appena finita
    [InlineData("2027-01-04 20:00")]   // i giorni dopo: servono i file EDI
    [InlineData("2027-01-20 20:00")]
    [InlineData("2027-02-05 20:00")]   // la sera prima: mancano più di 6 ore
    [InlineData("2027-02-06 02:30")]
    public void Romagna_negli_altri_giorni_resta_il_log_fatto(string now) => Assert.Equal(StageAction.None, At("ROMAGNAVHF", now, "2027-01-03 09:10", "2027-01-03 11:00"));

    [Fact]
    public void Il_log_della_tappa_di_adesso_non_si_tocca()
    {
        Assert.Equal(StageAction.None, At("ROMAGNAVHF", "2027-02-06 10:00", "2027-01-03 09:10", "2027-02-06 09:05"));   // vi ha già fatto un QSO
        Assert.Equal(StageAction.None, At("ROMAGNAVHF", "2027-02-06 08:50", "2027-02-06 08:30"));   // prove poco prima dell'inizio
        Assert.Equal(StageAction.None, At("ROMAGNAVHF", "2027-02-06 08:50"));                        // log vuoto
    }

    [Fact]
    public void IAC_ogni_serata_il_suo_log()
    {
        Assert.Equal(StageAction.NewLog, At("IAC", "2027-01-12 16:00", "2027-01-05 18:10"));
        Assert.Equal(StageAction.None, At("IAC", "2027-01-05 22:30", "2027-01-05 18:10"));
        Assert.Equal(StageAction.None, At("IAC", "2027-01-06 09:00", "2027-01-05 18:10"));
        Assert.Equal(StageAction.None, At("IAC", "2027-01-12 09:00", "2027-01-05 18:10"));
    }

    [Fact]
    public void Trofei_ARI_a_cavallo_di_mezzanotte_e_la_domenica_non_cambia_niente()
    {
        Assert.Equal(StageAction.None, At("TROFEOARIVHF", "2027-03-07 00:10", "2027-03-06 14:10", "2027-03-06 23:59"));
        Assert.Equal(StageAction.None, At("TROFEOARIVHF", "2027-03-07 08:00", "2027-03-06 14:10"));
        Assert.Equal(StageAction.NewLog, At("TROFEOARIVHF", "2027-05-01 09:00", "2027-03-06 14:10", "2027-03-07 13:00"));
    }

    [Fact]
    public void Stessa_gara_con_due_date_nel_testo_non_e_una_tappa_in_piu()
    {
        // Trofeo ARI 50: 2 gennaio per il calendario, 3 gennaio per il regolamento
        Assert.Equal(StageAction.None, At("TROFEOARI50", "2027-01-03 07:00", "2027-01-02 08:10"));
        Assert.Equal(StageAction.NewLog, At("TROFEOARI50", "2027-05-30 07:00", "2027-01-02 08:10"));
    }

    [Fact]
    public void Contest_con_un_log_solo_per_tutti_i_weekend() => Assert.Equal(StageAction.None, At("ARRL10G", "2027-09-18 08:00", "2027-08-21 10:00"));

    [Fact]
    public void Una_gara_in_due_parti_dello_stesso_giorno_resta_in_un_log()
    {
        Assert.Equal(StageAction.None, At("LAZIOVHF", "2027-08-01 12:10", "2027-08-01 08:10"));
        Assert.Equal(StageAction.None, At("AGCWVHF", "2027-03-20 17:05", "2027-03-20 14:10"));
        Assert.Equal(StageAction.None, At("OKVANOCNI", "2026-12-26 11:30", "2026-12-26 08:10"));
        Assert.Equal(StageAction.NewLog, At("CWOPEN", "2027-09-04 11:00", "2027-09-04 01:00"));   // sessioni separate, un log l'una
    }

    [Fact]
    public void Aperto_a_mano_da_poco_resta_quello_e_si_avvisa_soltanto()
    {
        var log = Log("2027-01-03 09:10");
        Assert.Equal(StageAction.Notice, ContestStages.AtStartup(Def("ROMAGNAVHF"), log, T("2027-02-06 10:00"), null, T("2027-02-06 09:30")).Action);
        Assert.Equal(StageAction.NewLog, ContestStages.AtStartup(Def("ROMAGNAVHF"), log, T("2027-02-06 10:00"), null, T("2027-01-10 09:30")).Action);
    }

    [Fact]
    public void Inizio_scelto_a_mano_e_ancora_in_corso()
    {
        var log = Log("2027-02-06 05:10");
        Assert.Equal(StageAction.None, ContestStages.AtStartup(Def("ROMAGNAVHF"), log, T("2027-02-06 08:30"), T("2027-02-06 05:00")).Action);
    }

    [Fact]
    public void Se_i_dati_non_bastano_si_avvisa_soltanto()
    {
        // QSO di un giorno che non è una tappa: non si sa di che gara siano
        Assert.Equal(StageAction.Notice, At("ROMAGNAVHF", "2027-02-06 08:00", "2027-01-15 10:00"));
        // nessuna data nel testo: solo se il log è vecchio
        var d = new ContestDefinition { Id = "PROVA", When = "date da annunciare", Modes = { "SSB" } };
        Assert.Equal(StageAction.Notice, ContestStages.AtStartup(d, Log("2027-01-15 10:00"), T("2027-02-06 08:00")).Action);
        Assert.Equal(StageAction.None, ContestStages.AtStartup(d, Log("2027-01-15 10:00"), T("2027-01-18 08:00")).Action);
    }

    [Fact]
    public void Il_log_di_stazione_non_ha_tappe() =>
        Assert.Equal(default, ContestStages.AtStartup(new ContestDefinition { Id = ContestDefinition.StationLogId }, Log("2027-01-03 09:10"), T("2027-02-06 08:00")));
}
