// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf.Tests;

public class KstRecipientTests
{
    static readonly HashSet<string> Chat = new() { "IK2XYZ", "DL1ABC", "S51AA" };

    [Fact]
    public void Chi_ha_scelto_l_operatore_resta_se_dal_principale_arriva_lo_stesso_nominativo()
    {
        var r = new KstRecipient();
        Assert.Equal("IK2XYZ", r.FromMain("IK2XYZ", Chat.Contains, false)); Assert.Equal("IK2XYZ", r.Call);
        r.Pick("DL1ABC");                                                              // «Rispondi», o un clic nell'elenco
        for (int i = 0; i < 3; i++) Assert.Null(r.FromMain("IK2XYZ", Chat.Contains, false));   // QSO di un'altra postazione, cambio di banda…
        Assert.Equal("DL1ABC", r.Call);
    }

    [Fact]
    public void Mentre_si_scrive_il_destinatario_non_cambia_qualunque_cosa_arrivi()
    {
        var r = new KstRecipient(); r.Pick("DL1ABC");
        Assert.Equal("IK2XYZ", r.FromMain("IK2XYZ", Chat.Contains, true));             // la stazione scelta sì: aerei e rotore seguono il campo
        Assert.Equal("DL1ABC", r.Call);
        Assert.Null(r.FromMain("IK2XYZ", Chat.Contains, false)); Assert.Equal("DL1ABC", r.Call);   // finito di scrivere: cambia solo se cambia il campo
        r.FromMain("S51AA", Chat.Contains, false); Assert.Equal("S51AA", r.Call);
        r.Pick("IK2XYZ"); Assert.Equal("IK2XYZ", r.Call);                               // l'operatore può sempre
    }

    [Fact]
    public void Un_messaggio_per_tutti_non_diventa_diretto_mentre_si_scrive()
    {
        var r = new KstRecipient(); r.FromMain("IK2XYZ", Chat.Contains, true); Assert.Equal("", r.Call);
    }

    [Fact]
    public void Chi_entra_in_chat_dopo_si_sceglie_se_intanto_non_ha_scelto_l_operatore()
    {
        var chat = new HashSet<string>(); var r = new KstRecipient();
        Assert.Null(r.FromMain("IK2XYZ", chat.Contains, false));
        chat.Add("IK2XYZ"); Assert.Equal("IK2XYZ", r.FromMain("IK2XYZ", chat.Contains, false));
        chat.Clear(); Assert.Null(r.FromMain("S51AA", chat.Contains, false)); r.Pick("DL1ABC");
        chat.Add("S51AA"); Assert.Null(r.FromMain("S51AA", chat.Contains, false)); Assert.Equal("DL1ABC", r.Call);
        Assert.Null(r.FromMain("", chat.Contains, false)); Assert.Equal("DL1ABC", r.Call);
    }

    [Fact]
    public async Task Il_client_dice_se_sta_ancora_provando_a_collegarsi()
    {
        var l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); l.Start(); int port = ((System.Net.IPEndPoint)l.LocalEndpoint).Port; l.Stop();
        foreach (var c in new IKstClient[] { new KstTelnetClient("127.0.0.1", port), new KstClient("127.0.0.1", port) })
        {
            var fell = new TaskCompletionSource(); c.Status += m => { if (m.Contains("nuovo tentativo")) fell.TrySetResult(); };
            Assert.False(c.Active); c.Start("IK8ABC", "finta", 2, "prova");
            await fell.Task.WaitAsync(TimeSpan.FromSeconds(20));
            Assert.True(c.Active); Assert.False(c.Connected);
            c.Stop(); Assert.False(c.Active);
        }
    }
}
