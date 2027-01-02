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
    [InlineData("VENETOVU", "2027-05-08", "12:00")]      // sabato: le 12 sono nella tornata 2027 della definizione, le 11 erano del 2026
    [InlineData("VENETOVU", "2026-05-09", "11:00")]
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
        var d = Def("SEZVUSHF");
        var log = Log("2027-04-11 08:05", "2027-04-11 08:30");
        Assert.Null(PreContestQsos.FindAt(d, "", log, T("2027-04-11 09:05")));
        // quelli di prova veri, all'ora giusta, si propongono ancora
        Assert.Equal((T("2027-04-11 08:00"), 1), PreContestQsos.FindAt(d, "", Log("2027-04-11 07:40"), T("2027-04-11 08:02")));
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

    // ------------------------------------------------------------------ una regola sola per gli orari: prima le tornate della definizione

    static Qso On(string band, DateTime t) => new() { Call = "DL1ABC", Band = band, Mode = Mode.SSB, TimeUtc = t };

    /// <summary>La stessa gara per tutti: tappa, periodo di un QSO e del log, in corso, conto alla rovescia, pause, prove, log all'avvio.</summary>
    static void OneAnswer(ContestDefinition d, string band, DateTime s, DateTime e, DateTime stageStart, DateTime stageEnd)
    {
        var at = d.Id + " " + band + " " + s.ToString("yyyy-MM-dd HH:mm");
        var mid = s + (e - s) / 2; var log = new List<Qso> { On(band, s.AddMinutes(1)), On(band, mid) };
        Assert.True(ContestStages.Between(d, s, e).Contains(new ContestStage(stageStart, stageEnd)), at);
        Assert.Contains(stageStart, TimeLimits.For(d, "").StartsOn(DateOnly.FromDateTime(stageStart)));
        Assert.Equal((s, e), ContestPeriod.Find(d, "", log));
        Assert.Equal((s, e), ContestPeriod.ForQso(d, "", Array.Empty<Qso>(), On(band, mid)));
        Assert.Equal((s, e), ContestPeriod.ForQso(d, "", log, On(band, e.AddMinutes(4))));
        Assert.Equal((s, e), ContestPeriod.LastEnded(d, "", log, e.AddMinutes(1)));
        Assert.True(ContestNow.Running(d, "", new List<Qso>(), mid), at); Assert.True(ContestNow.Running(d, "", log, mid), at);
        Assert.True(ContestPeriod.Running(d, "", log, mid, TimeSpan.Zero), at);
        Assert.Equal("Fine fra 5 min", ContestEnd.For(d, "")!.Text(e.AddMinutes(-5), band));
        Assert.Equal(e, ContestEnd.For(d, "")!.EndedBefore(e.AddMinutes(4), band)); Assert.Null(ContestEnd.For(d, "")!.EndedBefore(mid, band));
        var p = ContestNow.Piece(d, "", log, mid)!.Value;
        Assert.Equal((s, (e - s).TotalHours), (p.Start, p.Limits.DurationHours));
        Assert.Equal((s, 1), PreContestQsos.FindAt(d, "", new[] { On(band, s.AddMinutes(-20)) }, s.AddMinutes(2)));
        Assert.Equal(StageAction.None, ContestStages.AtStartup(d, log, mid.AddMinutes(1)).Action);
    }

    [Theory]
    [InlineData("ROMAGNAVHF", "2", "2027-01-03 09:00", "2027-01-03 14:00")]
    [InlineData("ROMAGNAVHF", "70cm", "2027-02-06 09:00", "2027-02-06 14:00")]
    [InlineData("ROMAGNAVHF", "23cm", "2027-02-07 09:00", "2027-02-07 15:00")]
    [InlineData("ROMAGNAVHF", "3cm", "2027-02-07 09:00", "2027-02-07 15:00")]
    [InlineData("MARCONIVHF", "2", "2027-11-06 14:00", "2027-11-07 14:00")]
    [InlineData("IAC", "2", "2027-01-05 18:00", "2027-01-05 22:00")]
    [InlineData("IAC", "2", "2027-07-06 17:00", "2027-07-06 21:00")]
    [InlineData("IAC", "70cm", "2027-11-09 18:00", "2027-11-09 22:00")]
    [InlineData("TROFEOARI50", "6", "2027-01-02 08:00", "2027-01-02 14:00")]
    [InlineData("TROFEOARI50", "6", "2027-05-30 08:00", "2027-05-30 14:00")]
    [InlineData("TROFEOARIVHF", "2", "2027-05-01 14:00", "2027-05-02 14:00")]
    [InlineData("VENETOVU", "70cm", "2027-05-08 12:00", "2027-05-08 16:00")]
    [InlineData("CQWWCW", "20", "2027-11-27 00:00", "2027-11-29 00:00")]   // HF, 48 ore
    public void Una_regola_sola(string id, string band, string start, string end) => OneAnswer(Def(id), band, T(start), T(end), T(start), T(end));

    [Fact]
    public void Una_regola_sola_con_due_bande_nella_stessa_giornata()
    {
        OneAnswer(Def("LAZIOVHF"), "2", T("2027-08-01 08:00"), T("2027-08-01 12:00"), T("2027-08-01 08:00"), T("2027-08-01 15:00"));
        OneAnswer(Def("VECCHIACCHI"), "2", T("2027-12-04 14:00"), T("2027-12-04 22:00"), T("2027-12-04 14:00"), T("2027-12-05 12:00"));
        // alle 12 cominciano i 432: i QSO a 144 della mattina non sono prove da archiviare
        Assert.Null(PreContestQsos.FindAt(Def("LAZIOVHF"), "", new[] { On("2", T("2027-08-01 09:10")) }, T("2027-08-01 12:02")));
        Assert.Null(PreContestQsos.FindAt(Def("LAZIOVHF"), "", new[] { On("2", T("2027-08-01 09:10")), On("70cm", T("2027-08-01 12:01")) }, T("2027-08-01 12:02")));
    }

    /// <summary>Tutte le definizioni con le tornate, tutte le serate del 2027: ogni tornata sta in una tappa e il QSO a metà ha quell'orario.</summary>
    [Fact]
    public void Ogni_tornata_sta_nella_sua_tappa()
    {
        int n = 0;
        foreach (var d in ContestDefinition.LoadFolder(Path.Combine(Root, "data", "contests")).Where(ContestRounds.Any))
        {
            var stages = ContestStages.Between(d, T("2027-01-01 00:00"), T("2027-12-31 23:00"));
            Assert.True(stages.Count > 0, d.Id); Assert.All(stages, s => Assert.True(s.Sure));
            Assert.All(stages.Zip(stages.Skip(1)), x => Assert.True(x.First.End <= x.Second.Start, d.Id + " " + x));
            foreach (var s in stages)
                foreach (var b in d.Bands)
                    for (var day = DateOnly.FromDateTime(s.Start); day <= DateOnly.FromDateTime(s.End!.Value.AddTicks(-1)); day = day.AddDays(1))
                        if (ContestRounds.LastStarted(d, b, day.ToDateTime(new TimeOnly(23, 59), DateTimeKind.Utc)) is { } p && DateOnly.FromDateTime(p.Start) == day)
                        {
                            n++;
                            Assert.Equal((p.Start, p.End), ContestPeriod.ForQso(d, "", Array.Empty<Qso>(), On(b, p.Start.AddMinutes(10))));
                            Assert.True(p.End <= s.End && p.Start >= s.Start.AddMinutes(-30), d.Id + " " + b + " " + p.Start);
                            Assert.True(ContestNow.Running(d, "", new List<Qso>(), p.Start), d.Id);
                        }
        }
        Assert.True(n > 300, n.ToString());
    }

    [Fact]
    public void HF_a_sessioni_ognuna_col_suo_log_e_niente_zeri_se_lorario_non_e_certo()
    {
        var d = Def("CWOPEN");
        Assert.Equal(StageAction.NewLog, ContestStages.AtStartup(d, Log("2027-09-04 01:00"), T("2027-09-04 11:00")).Action);
        Assert.Equal(StageAction.None, ContestStages.AtStartup(d, Log("2027-09-04 12:30"), T("2027-09-04 15:59")).Action);
        Assert.True(ContestNow.Running(d, "", new List<Qso>(), T("2027-09-04 21:00"))); Assert.False(ContestNow.Running(d, "", new List<Qso>(), T("2027-09-04 17:00")));
        Assert.Equal((T("2027-09-04 12:00"), 1), PreContestQsos.FindAt(d, "", Log("2027-09-04 11:40"), T("2027-09-04 12:01")));
        // tre fasce nel testo e nessuna tornata: non si dichiara finita una gara e non si azzera niente
        Assert.Null(ContestPeriod.ForQso(d, "", Array.Empty<Qso>(), On("20", T("2027-09-04 04:10")))); Assert.Null(ContestEnd.For(d, ""));
    }

    [Fact]
    public void Orario_non_certo_per_quel_giorno_si_avvisa_soltanto()
    {
        // il testo dà l'ora del sabato, la gara nuova è di domenica: le 08:00 sono solo la prima ora letta
        var d = new ContestDefinition { Id = "PROVA", When = "2027: 10 gennaio; 7 febbraio; il sabato 08:00–12:00 UTC, prove", Modes = { "SSB" }, Bands = { "2" }, Rules = new() { Timing = new() { DurationHours = 6 } } };
        Assert.False(TimeLimits.For(d, "").StartIsSure);
        var a = ContestStages.AtStartup(d, Log("2027-01-10 09:00"), T("2027-02-07 07:00"));
        Assert.Equal((StageAction.Notice, (DateTime?)T("2027-02-07 08:00")), (a.Action, a.NextStart));
        // la stessa gara con le tornate: certa
        d.Rules!.Timing!.Rounds.Add(new ContestRound { Dates = { "2027-01-10", "2027-02-07" }, StartTimeUtc = "08:00", DurationHours = 6 });
        Assert.Equal(StageAction.NewLog, ContestStages.AtStartup(d, Log("2027-01-10 09:00"), T("2027-02-07 07:00")).Action);
    }

    [Theory]
    [InlineData("WWDIGI", "2026-08-29 13:00", "2027-08-28 11:00", StageAction.NewLog)]        // «12:00 sab – 11:59 dom UTC»
    [InlineData("ARIDX", "2026-05-02 13:00", "2027-05-01 11:00", StageAction.NewLog)]         // «sabato 1200Z – domenica 1159Z»
    [InlineData("OEVSVSUBREG", "2027-03-06 15:00", "2027-05-01 13:00", StageAction.NewLog)]   // «da sabato 14:00 UTC a domenica 14:00 UTC»
    [InlineData("QP_GA", "2026-04-11 19:00", "2027-04-10 17:00", StageAction.NewLog)]         // «18:00Z sabato – … e 14:00Z – 23:59Z domenica»
    [InlineData("SBMS2G", "2026-05-02 15:00", "2027-05-02 05:00", StageAction.Notice)]        // ora locale
    [InlineData("CQWWCW", "2026-11-28 13:00", "2027-11-26 22:00", StageAction.NewLog)]
    public void Log_nuovo_solo_con_lorario_certo(string id, string log, string now, StageAction a) => Assert.Equal(a, At(id, now, log));

    [Fact]
    public void Romagna_fuori_dalle_tornate_non_si_azzera_e_non_si_avvisa_di_prove()
    {
        var d = Def("ROMAGNAVHF");
        Assert.Null(ContestPeriod.ForQso(d, "", Array.Empty<Qso>(), On("70cm", T("2027-01-03 15:00"))));
        Assert.Null(PreContestQsos.FindAt(d, "", Log("2027-01-10 08:50"), T("2027-01-10 09:02")));   // domenica qualunque
        Assert.Null(PreContestQsos.FindAt(Def("IAC"), "", Log("2027-01-04 17:50"), T("2027-01-04 18:02")));   // lunedì: niente serata
    }

    [Fact]
    public void Pausa_con_la_durata_della_tornata()
    {
        // 432 del 6 febbraio nello stesso log dei 144: cinque ore e solo i QSO della tornata
        var d = Def("ROMAGNAVHF"); var log = new List<Qso> { On("2", T("2027-01-03 10:00")), On("70cm", T("2027-02-06 09:30")) };
        var p = ContestNow.Piece(d, "", log, T("2027-02-06 10:00"))!.Value;
        Assert.Equal((T("2027-02-06 09:00"), 5.0, 1), (p.Start, p.Limits.DurationHours, p.Qsos.Count));
        Assert.Null(ContestNow.Piece(d, "", log, T("2027-02-06 14:01")));
    }
}
