// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using Xunit;
using YaContest.Core.Net;
using YaContest.Vhf.Tools;

namespace YaContest.Vhf.Tests;

public class TourCqTests
{
    static readonly TourStep[] Three = { new(0, 10), new(90, 10), new(180, 10) };
    static ListenTour At0(int perStep) { var t = new ListenTour { CqPerStep = perStep }; t.Start(Three); t.Tick(0, false); Assert.Equal(TourState.Listening, t.State); return t; }

    [Fact]
    public void Di_serie_mentre_chiamo_CQ_l_antenna_non_si_muove()
    {
        Assert.False(new VhfSettings().TourCq); Assert.Equal(3, new VhfSettings().TourCqCount);
        var t = At0(0);
        for (int i = 0; i < 300; i++) { t.Cq = new(true, i / 10, i % 10, 5); Assert.Null(t.Tick(0, i % 10 == 0)); }   // anche nelle pause
        Assert.Equal(TourState.Calling, t.State); Assert.Equal(10, t.Left); Assert.False(t.HoldCq);
        t.Cq = default; int? n = null; for (int i = 0; i < 10; i++) n = t.Tick(0, false);   // smesso: riparte il tempo di prima
        Assert.Equal(90, n);
    }

    [Fact]
    public void Acceso_conta_i_CQ_ascolta_tutta_la_pausa_e_il_prossimo_aspetta()
    {
        var t = At0(3);
        foreach (int c in new[] { 1, 2 }) { t.Cq = new(true, c, 60, 5); Assert.Null(t.Tick(0, false)); Assert.False(t.HoldCq); }
        t.Cq = new(true, 3, 0, 5); Assert.True(t.HoldCq);                     // finito il terzo: si dice subito di aspettare
        for (int s = 1; s < 5; s++) { t.Cq = new(true, 3, s, 5); Assert.Null(t.Tick(0, false)); }
        t.Cq = new(true, 3, 9, 5); Assert.Null(t.Tick(0, busy: true));        // qualcuno risponde
        Assert.Equal(90, t.Tick(0, false)); Assert.True(t.HoldCq);
        t.Tick(40, false); Assert.True(t.HoldCq); t.Tick(89, false); Assert.False(t.HoldCq); Assert.Equal(0, t.CqDone);
        t.Cq = new(true, 4, 1, 5); Assert.Equal(1, t.CqDone);
    }

    [Fact]
    public void Un_rotore_fermo_non_blocca_il_CQ()
    {
        var t = At0(1); t.Cq = new(true, 1, 9, 5); Assert.Equal(90, t.Tick(0, false)); Assert.True(t.HoldCq);
        int s = 0; while (t.HoldCq && s < 60) { t.Tick(0, false); s++; }
        Assert.InRange(s, 1, ListenTour.NoMoveSeconds + 1);
        // senza rotore (si gira a mano) non si aspetta mai
        var m = new ListenTour { CqPerStep = 1, Cq = new(true, 0, 0, 5) }; m.Start(Three); m.Tick(null, false); m.Cq = new(true, 1, 0, 5); Assert.False(m.HoldCq);
    }

    [Fact]
    public void Le_tappe_vietate_e_quelle_rifiutate_si_saltano()
    {
        var t = new ListenTour { Blocked = a => a == 90 }; t.Start(Three); t.Tick(0, false);
        int? n = null; for (int i = 0; i < 10; i++) n = t.Tick(0, false);
        Assert.Equal(180, n); Assert.Equal(new[] { 90 }, t.Jumped);
        Assert.Equal(0, t.Refused(180)); Assert.Equal(new[] { 180 }, t.Jumped); Assert.Null(t.Refused(55));
        t = new ListenTour { Blocked = _ => true }; Assert.Null(t.Start(Three)); Assert.Equal(TourState.Stopped, t.State); Assert.True(t.Failed);
        t = new ListenTour { Blocked = a => a != 0 }; t.Start(Three); t.Tick(0, false); for (int i = 0; i < 25; i++) Assert.Null(t.Tick(0, false));
        Assert.Equal(TourState.Listening, t.State);
    }

    [Fact]
    public void Dopo_un_altro_comando_si_avvisa_con_la_direzione_di_prima_e_si_muove_solo_col_clic()
    {
        var sent = new List<string>(); var l = new RotorLink(o => sent.Add(JsonSerializer.Serialize(o, o.GetType())));
        var t = new ListenTour(); t.Start(new TourStep[] { new(15, 10), new(90, 10) }); t.Tick(15, false); l.Tell(t); Assert.Empty(sent);
        t.Pause(moved: true); l.Tell(t); l.Tell(t);
        Assert.Equal("{\"t\":\"tour\",\"paused\":true,\"az\":15}", Assert.Single(sent));
        for (int i = 0; i < 100; i++) Assert.Null(t.Tick(250, false));
        bool asked = false; l.ResumeAsked += () => asked = true; l.Handle("tourresume", "{\"t\":\"tourresume\"}"); Assert.True(asked);
        Assert.Equal(15, t.Resume()); l.Tell(t); Assert.Contains("\"paused\":false", sent[^1]);
        t.Pause(); l.Tell(t); Assert.Equal(2, sent.Count);                    // «Pausa» premuto: niente avviso
        t.Resume(); t.Tick(15, false); t.Tick(15, false); t.Tick(40, false); Assert.Equal(TourState.PausedByHand, t.State); l.Tell(t); Assert.Equal(3, sent.Count);
        t.Stop(); l.Tell(t); Assert.Contains("\"paused\":false", sent[^1]);
    }

    [Fact]
    public void Messaggi_del_principale_e_principale_vecchio()
    {
        var sent = new List<object>(); var l = new RotorLink(sent.Add); double no = -1; l.Refused += a => no = a;
        Assert.False(l.Now(false, DateTime.UtcNow).On); Assert.Null(l.Sectors.At(100));   // YA-CONTEST vecchio: come prima
        l.Handle("cq", "{\"t\":\"cq\",\"on\":true,\"count\":4,\"pause\":2.5}"); l.Handle("rotorno", "{\"t\":\"rotorno\",\"az\":90}");
        l.Handle("sectors", "{\"t\":\"sectors\",\"show\":true,\"both\":false,\"list\":[{\"from\":80,\"width\":30,\"name\":\"tetto\"}]}");
        var c = l.Now(false, DateTime.UtcNow.AddSeconds(3)); Assert.Equal((true, 4, 2.5), (c.On, c.Count, c.PauseSeconds)); Assert.InRange(c.QuietSeconds, 2.5, 4);
        Assert.Equal(90, no); Assert.Equal("tetto", l.Sectors.At(100)?.Name);
        l.TellBeams(new Dictionary<string, double> { ["2"] = 30 }); l.TellBeams(new Dictionary<string, double> { ["2"] = 30 }); Assert.Single(sent);
        l.Reset(); Assert.False(l.Cq.On); Assert.Null(l.Sectors.At(100));
        using var link = new MainLink(1); string? got = null; link.Other += (t, _) => got = t; link.Handle("{\"t\":\"cq\",\"on\":true}"); Assert.Equal("cq", got);
    }
}
