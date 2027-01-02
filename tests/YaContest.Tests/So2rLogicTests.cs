// YA-CONTEST — GPL-3.0-or-later
// SO2R: fuoco, turno di trasmissione, CQ alternato e progressivi fra le due radio dello stesso PC.
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using YaContest.Core.So2r;

namespace YaContest.Tests;

public class So2rLogicTests
{
    static readonly DateTime T0 = new(2027, 1, 9, 18, 0, 0, DateTimeKind.Utc);

    // ------------------------------------------------------------------ fuoco
    [Fact]
    public void Focus_StaysOnRadio1_WithoutASecondRadio()
    {
        var f = new So2rFocus(); var seen = new List<int>(); f.Changed += seen.Add;
        Assert.False(f.Toggle()); Assert.False(f.Set(2)); Assert.Equal(1, f.Radio);
        f.Two = true;
        Assert.True(f.Toggle()); Assert.False(f.Set(2)); Assert.False(f.Set(3)); Assert.Equal(2, f.Radio);
        f.Two = false;
        Assert.Equal(1, f.Radio); Assert.Equal(new[] { 2, 1 }, seen);
    }

    [Fact]
    public void Focus_FollowsTheCq_OnlyWithAnEmptyLine()
    {
        var f = new So2rFocus { Two = true };
        Assert.False(f.FollowCq(1, lineEmpty: false)); Assert.Equal(1, f.Radio);
        Assert.True(f.FollowCq(1, true)); Assert.Equal(2, f.Radio);    // la 1 chiama, si ascolta la 2
        Assert.False(f.FollowCq(1, true)); Assert.Equal(2, f.Radio);
    }

    // ------------------------------------------------------------------ turno
    sealed class Bench
    {
        public DateTime Now = T0;
        public readonly string?[] Air = new string?[3];
        public readonly So2rTurn Turn;
        public readonly List<int> Stops = new();
        public Bench(InterlockRules? r = null) { Turn = new So2rTurn(r ?? So2rTurn.Rules(InterlockPresets.Unlimited), x => Air[x], () => Now); Turn.CqMustStop += Stops.Add; }
        public TxDecision Ask(int radio, bool? cq) => Turn.Ask(radio, radio == 1 ? "20" : "40", Mode.CW, cq);
        public Task<TxDecision> Enter(int radio, bool? cq, Func<string?>? giveUp = null) => Turn.EnterAsync(radio, radio == 1 ? "20" : "40", Mode.CW, cq, giveUp ?? (() => null));
    }

    [Fact]
    public void OneSignal_CqNeitherWaitsNorStops()
    {
        var b = new Bench();
        Assert.True(b.Ask(1, true).Allowed);
        foreach (bool? cq in new bool?[] { true, null })
        {
            var d = b.Ask(2, cq);
            Assert.False(d.Allowed); Assert.False(d.Wait); Assert.Equal("Radio 1", d.By);
        }
        Assert.Empty(b.Stops);
        b.Turn.Leave(1);
        Assert.True(b.Ask(2, true).Allowed); Assert.True(b.Turn.Busy(2)); Assert.False(b.Turn.Busy(1));
    }

    [Fact]
    public async Task QsoStopsTheCq_AndGoesAlone()
    {
        var b = new Bench();
        b.Ask(1, true);
        b.Turn.CqMustStop += b.Turn.Leave;     // il CQ interrotto finisce
        Assert.True((await b.Enter(2, false)).Allowed);
        Assert.Equal(new[] { 1 }, b.Stops);
    }

    [Fact]
    public async Task QsoWaitsForTheOtherQso_ThenGoes()
    {
        var b = new Bench();
        b.Ask(1, false);
        Assert.True(b.Ask(1, true).Allowed);   // CQ in coda dietro il messaggio: resta un turno di QSO
        var w = b.Enter(2, false);
        await Task.Delay(80);
        Assert.False(w.IsCompleted); Assert.Empty(b.Stops);
        b.Turn.Leave(1);
        Assert.True((await w.WaitAsync(TimeSpan.FromSeconds(5))).Allowed);
    }

    [Fact]
    public async Task WhoWaits_GoesBeforeANewCq()
    {
        var b = new Bench();
        b.Ask(1, false);
        var w = b.Enter(2, false);
        b.Turn.Leave(1);
        Assert.False((await b.Enter(1, true)).Allowed);                          // il CQ della 1 non le passa davanti
        Assert.True((await w.WaitAsync(TimeSpan.FromSeconds(5))).Allowed);
    }

    [Fact]
    public async Task Waiting_EndsWithEscAndWithTime()
    {
        var b = new Bench();
        b.Ask(1, false); b.Air[1] = "20";
        string? esc = null;
        var w = b.Enter(2, false, () => esc);
        esc = "Messaggio tolto dall'attesa";
        var d = await w.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(d.Allowed); Assert.Equal(esc, d.Reason);

        w = b.Enter(2, false);
        b.Now += So2rTurn.MaxWait;
        d = await w.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(d.Allowed); Assert.Contains("Radio 1 trasmette ancora", d.Reason);
        Assert.True(b.Turn.Busy(1)); Assert.False(b.Turn.Busy(2));
    }

    [Fact]
    public void LongMessage_KeepsTheTurn_ForgottenOneDoesNot()
    {
        var b = new Bench();
        b.Ask(1, true); b.Air[1] = "20";
        b.Now += TimeSpan.FromSeconds(40);
        Assert.True(b.Ask(2, false).Wait); Assert.Equal(new[] { 1 }, b.Stops);   // dopo 40 secondi è ancora un CQ
        b.Air[1] = null;
        Assert.True(b.Ask(2, false).Allowed);
    }

    [Fact]
    public void ByHand_TheOtherRadioIsBusy()
    {
        var b = new Bench();
        b.Air[2] = "40";
        Assert.False(b.Ask(1, true).Allowed);
        Assert.True(b.Ask(1, false).Wait); Assert.Empty(b.Stops);                // il pedale non lo ferma il programma
        b.Air[2] = null;
        Assert.True(b.Ask(1, false).Allowed);
    }

    [Fact]
    public void TwoSignals_OnlyWhereTheRulesAllow()
    {
        var single = InterlockPresets.CqWwMultiSingle with { MultStationAllowed = false, MaxSignals = 1 };
        Assert.Equal(1, So2rTurn.Rules(single, two: true).MaxSignals);
        Assert.Equal(1, So2rTurn.Rules(InterlockPresets.Unlimited).MaxSignals);  // ammessi, ma non chiesti
        var b = new Bench(So2rTurn.Rules(InterlockPresets.Unlimited, two: true));
        Assert.True(b.Ask(1, false).Allowed); Assert.True(b.Ask(2, false).Allowed);
        b.Turn.Leave(2);
        Assert.True(b.Turn.Ask(2, "20", Mode.CW, false).Wait);                   // sulla stessa banda no
    }

    // ------------------------------------------------------------------ CQ alternato
    static readonly Func<int, bool> Empty = _ => false;
    static DateTime At(double s) => T0.AddSeconds(s);

    [Fact]
    public void Cq_Alternates()
    {
        var a = new AlternateCq(); a.Start(1); a.Start(2);
        var order = new List<int>();
        double t = 0;
        for (int i = 0; i < 6; i++)
        {
            int r; while ((r = a.Due(At(t), false, Empty)) == 0) t += 0.1;
            order.Add(r); t += 4; a.Ended(r, At(t));
        }
        Assert.Equal(new[] { 1, 2, 1, 2, 1, 2 }, order);
        Assert.InRange(t, 6 * 4 + 5 * 0.3 - 0.01, 6 * 4 + 5 * 0.5);              // con CQ più lunghi della pausa non c'è silenzio
    }

    [Fact]
    public void Cq_ShortMessages_LeaveTheListeningPause()
    {
        var a = new AlternateCq(); a.Start(1); a.Start(2);
        a.Ended(1, At(1)); Assert.Equal(0, a.Due(At(1.2), false, Empty)); Assert.Equal(2, a.Due(At(1.4), false, Empty));
        a.Ended(2, At(2)); Assert.Equal(0, a.Due(At(3.4), false, Empty)); Assert.Equal(1, a.Due(At(3.6), false, Empty));
        Assert.Equal(0, a.Due(At(3.6), onAir: true, Empty));
    }

    [Fact]
    public void Cq_OneRadio_IsTheUsualLoop()
    {
        var a = new AlternateCq(); a.Start(2);
        Assert.Equal(2, a.Due(At(0), false, Empty));
        a.Ended(2, At(4)); Assert.Equal(0, a.Due(At(6.4), false, Empty)); Assert.Equal(2, a.Due(At(6.5), false, Empty));
        a.Stop(2); Assert.False(a.Any); Assert.Equal(0, a.Due(At(60), false, Empty));
    }

    [Fact]
    public void Cq_DuringAQso()
    {
        static AlternateCq New(CqOnQso q) { var a = new AlternateCq { OnQso = q }; a.Start(1); a.Start(2); a.Ended(1, At(0)); a.Ended(2, At(4)); return a; }
        Func<int, bool> on1 = r => r == 1;
        var w = New(CqOnQso.Wait);
        Assert.Equal(0, w.Due(At(20), false, on1)); Assert.True(w.Alternating);
        w.Ended(1, At(20));                                                      // TU: sulla 1 si ascolta, chiama la 2
        Assert.Equal(2, w.Due(At(20.5), false, Empty));
        var c = New(CqOnQso.Continue);
        Assert.Equal(2, c.Due(At(20), false, on1)); Assert.Equal(0, c.Due(At(20), false, _ => true));
        var s = New(CqOnQso.Stop);
        Assert.Equal(0, s.Due(At(20), false, on1)); Assert.False(s.Any);
    }

    [Fact]
    public void Cq_Interrupted_ComesBackFirst()
    {
        var a = new AlternateCq(); a.Start(1); a.Start(2);
        a.Ended(2, At(0)); a.Ended(1, At(3), cut: true); a.Ended(2, At(10));     // il CQ della 1 tagliato dal QSO della 2, che finisce a 10
        Assert.Equal(1, a.Due(At(10.4), false, Empty));
    }

    // ------------------------------------------------------------------ progressivi
    sealed class Log
    {
        public readonly List<Qso> Q = new();
        public bool PerBand;
        public readonly So2rSerials S;
        public Log() => S = new So2rSerials(b => SerialNumbers.Next(Q, b, PerBand), (b, n) => Q.Any(q => q.SentNr == n && (!PerBand || q.Band == b)), () => PerBand);
        public int Work(int radio, string band) { int n = S.Take(radio, band); Q.Add(new Qso { Band = band, SentNr = n }); S.Logged(radio, n); return n; }
    }

    [Fact]
    public void Serials_TuNow_TakesTheNumberAfter()
    {
        var l = new Log();
        Assert.Equal(1, l.S.Take(1, "20")); Assert.Equal(2, l.S.Following(1, "20"));
        Assert.Equal(2, l.S.Take(2, "40")); Assert.Equal(3, l.S.Following(1, "20"));     // il 2 è già dell'altra riga
        l.Q.Add(new Qso { Band = "20", SentNr = 1 }); l.S.Logged(1, 1);
        l.S.Bind(1, "20", 3);                                                            // mandato nel messaggio che chiudeva l'1
        Assert.Equal(3, l.S.Show(1, "20")); Assert.Equal(2, l.S.Show(2, "40"));
        Assert.Equal(2, l.Work(2, "40")); Assert.Equal(3, l.Work(1, "20"));
        Assert.Equal(4, l.S.Show(2, "40"));
    }

    [Fact]
    public void Serials_TwoLines_NeverTheSame()
    {
        var l = new Log();
        Assert.Equal(1, l.S.Show(1, "20")); Assert.Equal(1, l.S.Show(2, "40"));  // nessuno l'ha ancora mandato
        Assert.Equal(1, l.S.Take(1, "20")); Assert.Equal(2, l.S.Show(2, "40"));
        Assert.Equal(2, l.S.Take(2, "40")); Assert.Equal(1, l.S.Take(1, "20"));
        Assert.Equal(2, l.Work(2, "40"));                                        // chiude prima la 2
        Assert.Equal(3, l.S.Show(2, "40")); Assert.Equal(1, l.Work(1, "20"));
        Assert.Equal(3, l.S.Show(1, "20"));
    }

    [Fact]
    public void Serials_AbandonedQso_LeavesNoHole()
    {
        var l = new Log();
        l.S.Take(1, "20"); l.Work(2, "40");      // 1 preso, 2 nel log
        l.S.Back(1);
        Assert.Equal(1, l.Work(2, "40")); Assert.Equal(3, l.Work(1, "20"));
        Assert.Equal(new[] { 1, 2, 3 }, l.Q.Select(q => q.SentNr).OrderBy(n => n));
    }

    [Fact]
    public void Serials_RandomContest_NoHolesNoDoubles()
    {
        var rnd = new Random(7);
        foreach (bool per in new[] { false, true })
        {
            var l = new Log { PerBand = per };
            var band = new[] { "", "20", "40" };
            for (int i = 0; i < 3000; i++)
            {
                int r = rnd.Next(1, 3);
                switch (rnd.Next(4)) { case 0: l.S.Take(r, band[r]); break; case 1: l.S.Back(r); break; case 2: l.Work(r, band[r]); break; default: band[r] = rnd.Next(2) == 0 ? "20" : "15"; break; }
            }
            l.S.Back(1); l.S.Back(2);
            foreach (var g in l.Q.GroupBy(q => per ? q.Band : ""))
            {
                var nr = g.Select(q => q.SentNr).OrderBy(n => n).ToList();
                Assert.Equal(nr.Count, nr.Distinct().Count());
                Assert.True(nr[^1] - nr.Count <= 2);                             // al più i due numeri ancora in mano alla fine
            }
        }
    }

    [Fact]
    public void Serials_PerBand_FollowTheBand()
    {
        var l = new Log { PerBand = true };
        l.Work(1, "20"); l.Work(1, "20");
        Assert.Equal(3, l.S.Take(1, "20")); Assert.Equal(1, l.S.Take(2, "40"));
        Assert.Equal(1, l.S.Show(1, "15")); Assert.Equal(1, l.S.Take(1, "15"));  // cambiata banda: il 3 dei 20 torna libero
        Assert.Equal(3, l.S.Show(2, "20"));
    }

    [Fact]
    public void Serials_ChangedByHand_AndCleared()
    {
        var l = new Log();
        Assert.Equal(1, l.S.Take(1, "20"));
        l.Q.Add(new Qso { Band = "20", SentNr = 5 }); l.S.Logged(1, 5);          // registrato con un altro numero
        Assert.Equal(1, l.S.Show(1, "20"));
        l.S.Clear();
        Assert.Equal(6, l.S.Show(1, "20"));
        l.S.Take(1, "20"); l.Q.Add(new Qso { Band = "20", SentNr = 6 });         // finito nel log per un'altra strada
        Assert.Equal(7, l.S.Show(1, "20"));
    }
}
