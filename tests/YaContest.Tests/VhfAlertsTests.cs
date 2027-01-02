// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Net;
using Xunit;

public class VhfAlertsTests
{
    static readonly DateTime Now = new(2026, 9, 5, 21, 10, 0, DateTimeKind.Utc);
    static List<VhfLinkAlert> L(VhfAlerts a, SkedBook? b = null) => a.List(b ?? new(), true, _ => "JN75AA");

    [Fact]
    public void Una_voce_per_stazione_finche_non_rispondo()
    {
        var a = new VhfAlerts();
        Assert.True(a.OnMessage("IK2ABC", "ciao", Now, false, Now));
        a.OnMessage("IK2ABC/P", "144.285?", Now.AddMinutes(1), false, Now.AddMinutes(1));
        a.OnMessage("S51ZO", "pse sked", Now, false, Now);
        var m = L(a); Assert.Equal(2, m.Count);
        var x = m.Single(v => v.Call == "IK2ABC");
        Assert.Equal("ciao / 144.285?", x.Text); Assert.Equal(Now.AddMinutes(1), x.TimeUtc);
        Assert.Equal("✉ IK2ABC ti ha scritto (21:11): ciao / 144.285?", x.Line(Now));
        Assert.True(a.Answered("IK2ABC", Now.AddMinutes(2)));
        Assert.True(a.Close(Assert.Single(L(a)).Id, new()));
        Assert.Empty(L(a));
    }

    [Fact]
    public void Riflesso_di_un_aereo_dopo_gli_sked_e_prima_del_resto()
    {
        var a = new VhfAlerts { Plane = new VhfLinkAlert { Id = "p", Kind = VhfLinkAlert.Plane, Call = "DL1ABC", TimeUtc = Now.AddSeconds(50), Text = "RYR12 · 45 s" } };
        a.OnMessage("IK2ABC", "ciao", Now, false, Now); a.Lost(Now);
        var b = new SkedBook(); b.Items.Add(new Sked { Call = "9A2AA", TimeUtc = Now.AddMinutes(1), Manual = true }); b.Tick(Now, out _, 3);
        Assert.Equal(new[] { VhfLinkAlert.Sked, VhfLinkAlert.Plane, VhfLinkAlert.ChatLost, VhfLinkAlert.Message }, L(a, b).Select(x => x.Kind));
        Assert.Equal("✈ Fra 50 s: riflesso verso DL1ABC · 21:10:50 UTC · RYR12 · 45 s", a.Plane.Line(Now));
        Assert.StartsWith("✈ ADESSO: riflesso verso DL1ABC", a.Plane.Line(Now.AddSeconds(51)));
        a.Plane = null; Assert.DoesNotContain(L(a, b), x => x.Kind == VhfLinkAlert.Plane);
    }

    [Fact]
    public void Storico_dopo_una_caduta()
    {
        var a = new VhfAlerts();
        a.OnMessage("IK2ABC", "ciao", Now, false, Now); a.Answered("IK2ABC", Now.AddMinutes(1));
        Assert.False(a.OnMessage("IK2ABC", "ciao", Now, true, Now.AddMinutes(5)));                 // già visto
        Assert.False(a.OnMessage("IK2ABC", "altro", Now.AddSeconds(30), true, Now.AddMinutes(5)));  // gli ho già risposto
        Assert.False(a.OnMessage("S51ZO", "vecchio", Now.AddHours(-1), true, Now));
        Assert.True(a.OnMessage("S51ZO", "sei ancora lì?", Now.AddMinutes(3), true, Now.AddMinutes(5)));
        Assert.False(a.Answered("S51ZO", Now, true));   // la mia risposta era di prima
        Assert.Single(L(a));
    }

    [Fact]
    public void Chat_caduta_e_sked_nello_stesso_elenco()
    {
        var a = new VhfAlerts(); var b = new SkedBook();
        foreach (var (c, mi) in new[] { ("S51ZO", 12), ("9A2AA", 11) }) b.Items.Add(new Sked { Call = c, Band = "2", FreqKHz = 144360, Mode = "CW", TimeUtc = Now.AddMinutes(mi - 10), Manual = true });
        b.Items.Add(new Sked { Call = "I0ABC", TimeUtc = Now.AddHours(1), Manual = true });
        b.Tick(Now, out _, 3);
        a.OnMessage("IK2ABC", "ciao", Now, false, Now);
        a.Lost(Now); a.Lost(Now.AddMinutes(1));
        var l = L(a, b);
        Assert.Equal(new[] { "9A2AA", "S51ZO", "", "IK2ABC" }, l.Select(x => x.Call));   // tutti, gli sked per ora
        Assert.Equal("⏰ Fra 1 min: sked con 9A2AA · 144.360 MHz CW · JN75AA · 21:11 UTC", l[0].Line(Now));
        Assert.StartsWith("⏰ ADESSO:", l[0].Line(Now.AddMinutes(1))); Assert.StartsWith("⏰ Da 5 min:", l[0].Line(Now.AddMinutes(6)));
        Assert.Equal("⚠ La chat ON4KST è caduta alle 21:10 UTC", l[2].Line(Now));
        a.Back(); Assert.DoesNotContain(L(a, b), x => x.Kind == VhfLinkAlert.ChatLost);
        Assert.True(a.Close(l[0].Id, b)); Assert.Equal("S51ZO", L(a, b)[0].Call);
        a.ClearChat(); Assert.Single(L(a, b));
    }

    [Fact]
    public void Elenco_lungo_e_messaggi_in_rete()
    {
        var a = new VhfAlerts();
        for (int i = 0; i < 40; i++) a.OnMessage($"IK{i % 10}A{(char)('A' + i / 10)}B", new string('x', 300), Now, false, Now);
        var l = L(a); Assert.Equal(20, l.Count); Assert.All(l, x => Assert.Equal(200, x.Text.Length));
        var j = VhfLinkMsg.Serialize(new VhfLinkAlerts { Items = l });
        Assert.InRange(j.Length, 4097, 65536);
        Assert.Equal("alerts", VhfLinkMsg.Parse<VhfLinkAlerts>(j)!.T); Assert.Equal(l[0].Id, VhfLinkMsg.Parse<VhfLinkAlerts>(j)!.Items[0].Id);
    }

    [Fact]
    public void Il_log_riparte_solo_se_e_diverso()
    {
        static VhfLinkQso Q(string c, string b = "2") => new() { Call = c, Band = b, Loc = "JN75AA" };
        var s = new VhfWorkedSync(); s.Reset(new[] { Q("9A2AA") }); s.Sent(Q("S51ZO"));
        Assert.False(s.Differs(new[] { Q("S51ZO"), Q("9A2AA") }));
        Assert.True(s.Differs(new[] { Q("9A2AA") }));            // cancellato
        Assert.False(s.Differs(new[] { Q("9A2AA") }));
        Assert.True(s.Differs(new[] { Q("9A2AB") }));            // corretto
        Assert.True(s.Differs(new[] { Q("9A2AB", "70cm") }));
    }
}
