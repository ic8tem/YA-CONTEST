// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

public class WorkedPositionsTests
{
    static readonly DateTime T0 = new(2027, 1, 2, 12, 0, 30, DateTimeKind.Utc);
    static Qso Q(string call, double khz, double min = 0, bool run = false, Mode mode = Mode.CW) =>
        new() { Call = call, FreqKHz = khz, Band = Band.FromKHz(khz)!.Name, Mode = mode, TimeUtc = T0.AddMinutes(min), IsRun = run };
    static List<WorkedPosition> Now(WorkedPositions w, List<Qso> log) => w.Current(log, T0.AddHours(-1));

    [Fact]
    public void Resta_sulla_frequenza_del_log()
    {
        var log = new List<Qso> { Q("DL1ABC", 14025.3), Q("F5XYZ", 14030), Q("DL1ABC", 7012, 1) };
        var r = Now(new(), log);
        Assert.Equal(3, r.Count);
        Assert.Equal(14025.3, r.Single(p => p.Call == "DL1ABC" && p.Band == "20").FreqKHz);
        log[0].FreqKHz = 14026.1;   // QSO corretto a mano
        Assert.Equal(14026.1, Now(new(), log).Single(p => p.Call == "DL1ABC" && p.Band == "20").FreqKHz);
        log.RemoveAt(0);
        Assert.DoesNotContain(Now(new(), log), p => p.Call == "DL1ABC" && p.Band == "20");
    }

    [Fact]
    public void I_QSO_in_run_e_senza_frequenza_vera_non_entrano()
    {
        var log = new List<Qso> { Q("DL1ABC", 14025.3, run: true), Q("F5XYZ", 14000), new() { Call = "G3AAA", Band = "20", FreqKHz = 0, TimeUtc = T0 } };
        Assert.Empty(Now(new(), log));
    }

    [Fact]
    public void Uno_spot_successivo_la_sposta()
    {
        var w = new WorkedPositions(); var log = new List<Qso> { Q("DL1ABC", 14025.3) };
        Assert.True(w.Spotted(log, "dl1abc", Mode.CW, 14041, T0.AddMinutes(5)));
        var p = Assert.Single(Now(w, log));
        Assert.Equal(14041, p.FreqKHz); Assert.True(p.Moved);
        // uno spot più vecchio arrivato dopo non la riporta indietro
        Assert.False(w.Spotted(log, "DL1ABC", Mode.CW, 14033, T0.AddMinutes(3)));
        Assert.Equal(14041, Now(w, log)[0].FreqKHz);
        // ricollegata altrove: torna a valere il log
        log.Add(Q("DL1ABC", 14012, 20));
        p = Assert.Single(Now(w, log));
        Assert.Equal(14012, p.FreqKHz); Assert.False(p.Moved);
    }

    [Fact]
    public void Lo_spot_dello_stesso_minuto_o_precedente_non_conta()
    {
        var w = new WorkedPositions(); var log = new List<Qso> { Q("DL1ABC", 14025.3) };
        Assert.False(w.Spotted(log, "DL1ABC", Mode.CW, 14041, new DateTime(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc)));
        Assert.False(w.Spotted(log, "DL1ABC", Mode.CW, 14041, T0.AddMinutes(-10)));
        Assert.Equal(14025.3, Now(w, log)[0].FreqKHz);
        Assert.True(w.Spotted(log, "DL1ABC", Mode.CW, 14041, new DateTime(2027, 1, 2, 12, 1, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public void Uno_spot_vicino_lascia_la_frequenza_precisa_del_log_e_la_tiene_viva()
    {
        var w = new WorkedPositions(); var log = new List<Qso> { Q("DL1ABC", 14025.3) };
        Assert.False(w.Spotted(log, "DL1ABC", Mode.CW, 14025.8, T0.AddMinutes(50)));
        var p = Assert.Single(w.Current(log, T0.AddMinutes(30)));
        Assert.Equal(14025.3, p.FreqKHz); Assert.False(p.Moved);
        Assert.Empty(w.Current(log, T0.AddMinutes(60)));
    }

    [Fact]
    public void Altro_modo_altra_banda_o_stazione_non_collegata_non_spostano()
    {
        var w = new WorkedPositions(); var log = new List<Qso> { Q("DL1ABC", 14025.3) };
        Assert.False(w.Spotted(log, "DL1ABC", Mode.SSB, 14200, T0.AddMinutes(5)));
        Assert.False(w.Spotted(log, "DL1ABC", Mode.CW, 7010, T0.AddMinutes(5)));
        Assert.False(w.Spotted(log, "K1ABC", Mode.CW, 14041, T0.AddMinutes(5)));
        Assert.Equal(14025.3, Assert.Single(Now(w, log)).FreqKHz);
    }

    [Fact]
    public void RTTY_in_AFSK_il_mark_dello_spot_e_la_portante_del_log_sono_lo_stesso_posto()
    {
        var w = new WorkedPositions(); var log = new List<Qso> { Q("DL1ABC", 14087.1, mode: Mode.RTTY) };
        Assert.False(w.Spotted(log, "DL1ABC", Mode.RTTY, 14085, T0.AddMinutes(5), 2.125));
        Assert.Equal(14087.1, Now(w, log)[0].FreqKHz);
    }

    [Fact]
    public void Sulla_stessa_frequenza_resta_l_ultima()
    {
        var log = new List<Qso> { Q("DL1ABC", 14025.3), Q("F5XYZ", 14025.35, 10) };
        Assert.Equal("F5XYZ", Assert.Single(Now(new(), log)).Call);
    }

    [Fact]
    public void Tolta_dalla_vista_torna_con_uno_spot_nuovo()
    {
        var w = new WorkedPositions(); var log = new List<Qso> { Q("DL1ABC", 14025.3) };
        w.Hide(Now(w, log)[0]);
        Assert.Empty(Now(w, log));
        w.Spotted(log, "DL1ABC", Mode.CW, 14025.3, T0.AddMinutes(5));
        Assert.Single(Now(w, log));
    }

    [Fact]
    public void Le_fonti_nascoste_non_toccano_i_collegati()
    {
        var f = new SpotFilter().WithSources(SpotFilter.ParseSources("cluster,rbn,skimmer,kst"));
        Assert.True(f.Passes(new SpotFacts(SpotSource.Log, true, true, false, 0)));
        Assert.False(new SpotFilter { HideDupes = true }.Passes(new SpotFacts(SpotSource.Log, true, true, false, 0)));
    }
}
