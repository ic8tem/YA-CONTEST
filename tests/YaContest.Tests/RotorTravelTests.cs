// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RotorTravelTests
{
    sealed class Fake : IRotator
    {
        public string Name => "finto"; public DeviceStatus Status => DeviceStatus.Connected; public string LastError => "";
        public double? AzimuthDeg { get; set; } public double? ElevationDeg => null; public double? TargetDeg => null; public bool CanReadPosition { get; set; } = true;
        public List<double> Sent = new(); public int Stops;
#pragma warning disable CS0067
        public event Action<IRotator>? PositionChanged; public event Action<DeviceStatus, string>? StatusChanged;
#pragma warning restore CS0067
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask; public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetAzimuthAsync(double a, double? e = null) { Sent.Add(a); return Task.CompletedTask; }
        public void Stop() => Stops++; public void Dispose() { }
    }

    static double? Plan(RotorConfig c, double az, double? from) => RotorPlanner.Plan(c, az, from, out _);

    [Fact]
    public void Settori_uno_per_riga_col_nome_e_formato_di_prima()
    {
        var l = RotorSectors.Parse("120-150 tetto, camino e antenna del vicino\n300 - 20°\r\n90–110: palo", out var ok);
        Assert.True(ok);
        Assert.Equal(new[] { new RotorSector(120, 30, "tetto, camino e antenna del vicino"), new RotorSector(300, 80), new RotorSector(90, 20, "palo") }, l);
        Assert.Equal(new[] { (300.0, 80.0), (90.0, 20.0), (10.0, 10.0) }, RotorConfig.ParseSectors("300-20; 90-110, 10-20", out ok).ToArray()); Assert.True(ok);
        foreach (var bad in new[] { "nord", "120", "120-150tetto", "400-20", "90-90", "90-110-120", "120-150 200-210", "300-20 e 90-110", "120-150 tetto 200 – 210°" }) { RotorSectors.Parse(bad, out ok); Assert.False(ok, bad); }
    }

    [Fact]
    public void I_nomi_non_rompono_le_versioni_precedenti()
    {
        var c = new RotorConfig { Type = "gs232" };
        Assert.True(c.SetSectors("120-150 tetto del vicino\n300-20"));
        Assert.Equal("120-150; 300-20", c.Sectors);   // quello che legge una versione senza nomi
        c = System.Text.Json.JsonSerializer.Deserialize<RotorConfig>(System.Text.Json.JsonSerializer.Serialize(c))!;
        Assert.Equal("tetto del vicino", c.SectorList[0].Name);
        Assert.False(c.SetSectors("boh")); Assert.Equal("120-150; 300-20", c.Sectors);
        c.Sectors = "10-40";   // cambiati da una versione vecchia: valgono i gradi, i nomi no
        Assert.Equal(new RotorSector(10, 30), Assert.Single(c.SectorList));
    }

    [Fact]
    public void Il_rifiuto_dice_quale_settore()
    {
        var c = new RotorConfig { Type = "gs232" }; c.SetSectors("120-150 tetto del vicino\n200-210");
        Assert.Null(RotorPlanner.Plan(c, 130, 90, out var why));
        Assert.Equal("130° è dentro un settore vietato (tetto del vicino)", RotorSectors.WhyNot(c, 130, 90, why));
        Assert.Null(RotorPlanner.Plan(c, 180, 90, out why));
        Assert.Equal("per arrivare a 180° l'antenna dovrebbe passare in un settore vietato (tetto del vicino)", RotorSectors.WhyNot(c, 180, 90, why));
        Assert.Null(RotorPlanner.Plan(new RotorConfig { Type = "gs232", MaxAz = 180 }, 200, 90, out why));
        Assert.Equal("200° è fuori dalla corsa", RotorSectors.WhyNot(c, 200, 90, why));
    }

    [Fact]
    public void Overlap_a_sud_di_un_nord_passante()
    {
        var c = new RotorConfig { Type = "spid", NorthPassing = true, NorthOverlap = 45 };
        Assert.Equal(560, Plan(c, 200, 150));      // da 150 (510) a 200: 50° in avanti nell'overlap, non un giro indietro
        Assert.Equal(200, Plan(c, 200, 300));      // da 300 è più vicino il 200 normale
        Assert.Equal(200, Plan(c, 200, null));
        Assert.Equal(170, Plan(c, 170, 560));      // e si torna
        Assert.Equal(230, Plan(c, 230, 170));      // 590 è oltre i 45°
        Assert.Equal(585, RotorPlanner.FreeEnd(c, 100, 1));
        Assert.True(RotorPlanner.InOverlap(c, 560)); Assert.False(RotorPlanner.InOverlap(c, 400));
        c.Type = "gs232";                          // non accetta gradi oltre 450: niente overlap
        Assert.Equal(200, Plan(c, 200, 150)); Assert.Equal(539, RotorPlanner.FreeEnd(c, 100, 1));
        // un vecchio 450 rimasto nella fine corsa non dà overlap a un nord passante
        Assert.Equal(200, Plan(new RotorConfig { Type = "spid", NorthPassing = true, MaxAz = 450 }, 200, 150));
        // i settori valgono anche nell'overlap
        c.Type = "spid"; c.Sectors = "185-195"; Assert.Equal(200, Plan(c, 200, 300)); Assert.Null(Plan(c, 200, 181));
        var f = new Fake { AzimuthDeg = 510 }; var u = new RotorUnit(new RotorConfig { Type = "spid", NorthPassing = true, NorthOverlap = 45 }, f);
        Assert.Equal(RotorRefusal.None, u.Goto(200)); Assert.Equal(560, f.Sent[^1]); Assert.Equal(200, u.Target);
        f.AzimuthDeg = 560; Assert.True(u.InOverlap); Assert.Equal(200, u.Azimuth);
    }

    [Fact]
    public void Cambiando_banda_cambia_il_rotore_comandato_e_niente_si_muove()
    {
        using var s = new RotorSet(); Fake hf = new() { AzimuthDeg = 0 }, v = new() { AzimuthDeg = 0 };
        var uh = s.Add(new RotorConfig { Type = "gs232", Bands = { "20" } }, hf); var uv = s.Add(new RotorConfig { Type = "gs232", Bands = { "2" } }, v);
        s.SetBand("20"); s.Selected = uh; s.Turn("20", 90);
        s.SetBand("20"); Assert.Same(uh, s.Selected);
        s.SetBand("2"); Assert.Null(s.Selected); Assert.Same(uv, Assert.Single(s.For("2")));
        Assert.True(uh.Moving); Assert.Equal(0, hf.Stops); Assert.Empty(v.Sent);   // la rotazione in corso finisce
        Assert.Empty(s.For("70cm")); Assert.Null(s.Primary("70cm")); s.Turn("70cm", 50); Assert.Empty(v.Sent); Assert.Single(hf.Sent);
        s.StopAll(); Assert.Equal((1, 1), (hf.Stops, v.Stops));
        using var one = new RotorSet(); one.Add(new RotorConfig { Type = "gs232" }, new Fake()); Assert.Single(one.For("70cm"));
    }

    [Fact]
    public void Prova_di_10_gradi_dentro_la_corsa_e_fuori_dai_settori()
    {
        var f = new Fake { AzimuthDeg = 100 }; var c = new RotorConfig { Type = "gs232" };
        Assert.Equal((1, RotorRefusal.None), new RotorUnit(c, f).TestTurn()); Assert.Equal(110, f.Sent[^1]);
        f.AzimuthDeg = 355; Assert.Equal(-1, new RotorUnit(c, f).TestTurn().Dir); Assert.Equal(345, f.Sent[^1]);   // fine corsa a Nord
        c.Sectors = "105-120"; f.AzimuthDeg = 100; Assert.Equal(-1, new RotorUnit(c, f).TestTurn().Dir); Assert.Equal(90, f.Sent[^1]);
        c.Sectors = "105-120; 80-95"; int n = f.Sent.Count; Assert.Equal((0, RotorRefusal.ForbiddenSector), new RotorUnit(c, f).TestTurn()); Assert.Equal(n, f.Sent.Count);
        f.CanReadPosition = false; c.Sectors = ""; Assert.Equal(0, new RotorUnit(c, f).TestTurn().Dir);
    }

    [Fact]
    public void La_rotazione_automatica_torna_su_una_direzione_gia_usata()
    {
        Assert.True(RotorAutoRule.Settled(331, 328, null)); Assert.True(RotorAutoRule.Settled(331, 90, 330));
        Assert.False(RotorAutoRule.Settled(331, 90, null));          // girata altrove nel frattempo
        Assert.True(RotorAutoRule.Settled(10, null, null));
        Assert.True(RotorAutoRule.Settled(10, 190, null, true)); Assert.False(RotorAutoRule.Settled(10, 190, null));
    }

    [Fact]
    public void In_RUN_la_rotazione_automatica_non_gira_mai()
    {
        foreach (var m in new[] { RotorAutoMode.OutOfLobe, RotorAutoMode.Always })
        {
            Assert.True(RotorAutoRule.Turn(m, 180, 0, 30)); Assert.False(RotorAutoRule.Turn(m, 180, 0, 30, run: true));
            Assert.False(RotorAutoRule.Turn(m, 180, null, 30, run: true));
        }
        Assert.False(RotorAutoRule.Turn(RotorAutoMode.Never, 180, 0, 30));
    }
}
