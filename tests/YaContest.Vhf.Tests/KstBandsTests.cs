using Xunit;
using YaContest.Vhf;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf.Tests;

public class KstBandsTests
{
    // esempi veri dei nomi in chat, dai test di wtKST (GPL-3 o successiva)
    [Theory]
    [InlineData("70-13cm", "70cm 23cm 13cm")]
    [InlineData("Ronny 2m-9cm", "2 70cm 23cm 13cm 9cm")]
    [InlineData("Rene 2m-1.5cm", "2 70cm 23cm 13cm 9cm 6cm 3cm 1.2cm")]
    [InlineData("Michel 23>3cm", "23cm 13cm 9cm 6cm 3cm")]
    [InlineData("Emil 1.3-24GHz", "23cm 13cm 9cm 6cm 3cm 1.2cm")]
    [InlineData("Rudi .4 - 47 GHz", "70cm 23cm 13cm 9cm 6cm 3cm 1.2cm 6mm")]
    [InlineData("team 70cm-76GHz", "70cm 23cm 13cm 9cm 6cm 3cm 1.2cm 6mm 4mm")]
    [InlineData("Kjeld 1,3-47G", "23cm 13cm 9cm 6cm 3cm 1.2cm 6mm")]
    [InlineData("13-1,2", "13cm 9cm 6cm 3cm 1.2cm")]
    [InlineData("Staszek 5.7-24", "6cm 3cm 1.2cm")]
    [InlineData("David 1.2 - 134", "23cm 13cm 9cm 6cm 3cm 1.2cm 6mm 4mm 2.5mm 2mm")]
    [InlineData("Klaus-23cm", "23cm")]
    [InlineData("Micha 1-10G", "23cm 13cm 9cm 6cm 3cm")]
    [InlineData("Daniel 1-24GHz", "23cm 13cm 9cm 6cm 3cm 1.2cm")]
    [InlineData("Dani Test 23/13/6/3", "23cm 13cm 6cm 3cm")]
    [InlineData("Phil 1296.255", "23cm")]
    [InlineData("23and3", "23cm 3cm")]
    [InlineData("9-6-3-1,2", "9cm 6cm 3cm 1.2cm")]
    [InlineData("23-13 cm", "23cm 13cm")]
    [InlineData("144MHz-10GHz", "2 70cm 23cm 13cm 9cm 6cm 3cm")]
    [InlineData("yoann 1to47 /P", "23cm 13cm 9cm 6cm 3cm 1.2cm 6mm")]
    [InlineData("Ben 13cm>>1.2cm", "13cm 9cm 6cm 3cm 1.2cm")]
    [InlineData("Dominik_only23cm", "23cm")]
    [InlineData("Philipp 13,9", "13cm 9cm")]
    [InlineData("Tzetzo-23-13", "23cm 13cm")]
    [InlineData("Mike 70 - 3", "70cm 23cm 13cm 9cm 6cm 3cm")]
    [InlineData("Slawek 2m-3cm", "2 70cm 23cm 13cm 9cm 6cm 3cm")]
    [InlineData("Joe23-QRO-2,4Dsh", "23cm")]
    [InlineData("23cm 80W@44 Ele", "23cm")]
    [InlineData("Harry 23/13 CW", "23cm 13cm")]
    [InlineData("Oto 50-2320 MHz", "6 4 2 70cm 23cm 13cm")]
    // casi in più
    [InlineData("Costy 6m", "6")]
    [InlineData("Ivo 6/4/2", "6 4 2")]
    [InlineData("Ana 6-2-70", "6 2 70cm")]
    [InlineData("Luca 144.300", "2")]
    [InlineData("Marco 144/432/1296", "2 70cm 23cm")]
    [InlineData("Marco 144,432,1296", "2 70cm 23cm")]
    [InlineData("Pia 70 MHz", "4")]
    [InlineData("Team S57M 2m", "2")]
    [InlineData("Jan JN75AA 23cm", "23cm")]
    public void Bande_dal_nome(string name, string bands)
    {
        var q = KstBands.FromName(name);
        Assert.False(q.NotQrv);
        Assert.Equal(bands, string.Join(" ", q.Bands));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Günther")]
    [InlineData("GHz-Team")]
    [InlineData("Team 2")]
    [InlineData("KST4Contest 1.40")]
    [InlineData("Team S57M")]
    [InlineData("Anna JN70")]
    [InlineData("Piet 100W 300m asl")]
    public void Nome_senza_bande_non_dice_niente(string name)
    {
        var q = KstBands.FromName(name);
        Assert.False(q.Known); Assert.Null(q.Has("2"));
    }

    [Theory]
    [InlineData("Pavel - 2m SWL only")]
    [InlineData("Hans (not qrv)")]
    [InlineData("Marc.(not qrv)")]
    public void Non_qrv(string name)
    {
        var q = KstBands.FromName(name);
        Assert.True(q.NotQrv); Assert.False(q.Has("2"));
    }

    static readonly KstUserRow[] Rows =
    {
        new(new KstUser("S51A", "Joze 2m-23cm", "JN75AA", 0), 700, 20, false), new(new KstUser("9A2AA", "Ivan 23cm", "JN75AA", 0), 650, 5, false),
        new(new KstUser("DL1ABC", "Uwe", "JO31", 1), 1500, 340, false), new(new KstUser("OK1XX", "Pavel SWL", "JO70", 0), 1200, 355, false),
        new(new KstUser("IK0ABC", "Ugo", "", 0), null, null, false), new(new KstUser("F5XYZ", "Luc", "JN18", 0), 1300, 320, true),
    };
    static string Calls(KstListOptions o, string sel = "") => string.Join(" ", KstUserList.Apply(Rows, o, "2", sel).Select(r => r.User.Call));

    [Fact]
    public void Ordine_e_filtri_dell_elenco()
    {
        // di serie come prima: da collegare in ordine alfabetico, poi chi è già nel log
        Assert.Equal("9A2AA DL1ABC IK0ABC OK1XX S51A F5XYZ", Calls(new()));
        Assert.Equal("9A2AA S51A DL1ABC OK1XX IK0ABC F5XYZ", Calls(new() { Sort = "azimut" }));
        Assert.Equal("9A2AA S51A OK1XX DL1ABC IK0ABC F5XYZ", Calls(new() { Sort = "distanza" }));
        Assert.Equal("9A2AA IK0ABC OK1XX S51A", Calls(new() { HideWorked = true, HideAway = true }));
        // chi non dichiara bande resta: non si sa se le ha
        Assert.Equal("DL1ABC IK0ABC S51A F5XYZ", Calls(new() { OnlyBand = true }));
        // senza locatore la distanza non si sa: resta in elenco
        Assert.Equal("9A2AA IK0ABC S51A", Calls(new() { MaxKm = 1000 }));
        Assert.Equal("9A2AA IK0ABC S51A F5XYZ", Calls(new() { MaxKm = 1000 }, "F5XYZ"));
    }
}
