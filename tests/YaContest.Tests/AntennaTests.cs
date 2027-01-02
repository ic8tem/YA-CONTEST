// YA-CONTEST — GPL-3.0-or-later
// Antenne banda per banda: mai un cambio in trasmissione, mai la stessa antenna a due radio, l'ultima usata ricordata, niente con la tabella spenta.
using System.Text.Json;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class AntennaTests
{
    static AntennaRow A(string name, int? output, string bands, int radio = 0) => new() { Name = name, Output = output, Radio = radio, Bands = bands.Split(' ').ToList() };
    static readonly AntennaRow[] Table = { A("Yagi", 1, "20 15 10"), A("Verticale", 2, "40 20"), A("Dipolo", 3, "80 40") };

    sealed class Rig
    {
        public bool Tx; public readonly List<string> Sent = new(), Said = new(); public readonly Dictionary<string, string> Last = new(); public readonly AntennaSwitch Sw;
        public Rig(AntennaRow[]? rows = null, bool on = true)
        {
            Sw = new(() => Tx, (r, a) => { Assert.False(Tx); Sent.Add($"{r}:{a?.Name ?? "-"}"); }, Said.Add);
            Sw.Setup(on, rows ?? Table, Last);
        }
        public string Now(int radio = 1) => Sw.View(radio)?.Name ?? "spenta";
    }

    [Theory]
    [InlineData(false, 3)]
    [InlineData(true, 0)]
    public void Tabella_spenta_o_vuota_non_fa_niente(bool on, int rows)
    {
        var r = new Rig(Table.Take(rows).ToArray(), on);
        r.Sw.Follow(1, "20"); r.Sw.Follow(2, "20"); r.Sw.Resend(); r.Sw.Tick();
        Assert.False(r.Sw.On); Assert.False(r.Sw.Numbered); Assert.Null(r.Sw.View(1)); Assert.Equal(0, r.Sw.Output(1));
        Assert.Null(r.Sw.Next(1)); Assert.True(r.Sw.Hold(1)); r.Sw.Release();
        Assert.Empty(r.Sent); Assert.Empty(r.Said);
    }

    [Fact]
    public void Accesa_dopo_prende_la_banda_dove_si_e_gia()
    {
        var r = new Rig(on: false);
        r.Sw.Follow(1, "80"); r.Sw.Setup(true, Table, r.Last);
        Assert.Equal(new[] { "1:Dipolo" }, r.Sent); Assert.Equal(3, r.Sw.Output(1));
        r.Sw.Setup(false, Table, r.Last);
        Assert.Equal(0, r.Sw.Output(1)); Assert.Single(r.Sent);
    }

    [Fact]
    public void Segue_la_banda_e_ricorda_lultima_di_ognuna()
    {
        var r = new Rig();
        r.Sw.Follow(1, "20"); r.Sw.Follow(1, "20"); Assert.Equal("Yagi", r.Now());          // la prima della tabella, mandata una volta sola
        Assert.True(r.Sw.View(1)!.CanChange);
        Assert.Null(r.Sw.Next(1)); Assert.Equal("Verticale", r.Now());
        r.Sw.Follow(1, "15"); Assert.Equal("Yagi", r.Now()); Assert.False(r.Sw.View(1)!.CanChange);   // una sola: niente pulsante
        Assert.Null(r.Sw.Next(1)); Assert.Equal("Yagi", r.Now());
        r.Sw.Follow(1, "40"); Assert.Equal("Verticale", r.Now()); Assert.Null(r.Sw.Choose(1, "Dipolo"));
        r.Sw.Follow(1, "20"); Assert.Equal("Verticale", r.Now()); r.Sw.Follow(1, "40"); Assert.Equal("Dipolo", r.Now());
        Assert.Equal(new[] { "1:Yagi", "1:Verticale", "1:Yagi", "1:Verticale", "1:Dipolo", "1:Verticale", "1:Dipolo" }, r.Sent);
        // alla prossima partenza
        var again = new AntennaSwitch(() => false, (_, _) => { }, _ => { }); again.Setup(true, Table, r.Last); again.Follow(1, "20");
        Assert.Equal("Verticale", again.View(1)!.Name);
        Assert.NotNull(r.Sw.Choose(1, "Yagi"));                                              // non serve i 40
    }

    [Fact]
    public void In_trasmissione_il_clic_si_rifiuta()
    {
        var r = new Rig(); r.Sw.Follow(1, "20"); r.Sent.Clear();
        r.Tx = true;                                                                         // PTT a mano, o rilascio non confermato
        Assert.Equal(AntennaSwitch.InTx, r.Sw.Next(1)); Assert.Equal(AntennaSwitch.InTx, r.Sw.Choose(1, "Verticale"));
        r.Tx = false; r.Sw.Lock();                                                           // messaggio del programma
        Assert.Equal(AntennaSwitch.InTx, r.Sw.Next(1));
        r.Sw.Release(); Assert.Equal("Yagi", r.Now()); Assert.Empty(r.Sent); Assert.Empty(r.Last);   // il clic rifiutato non resta in coda
        Assert.Null(r.Sw.Next(1)); Assert.Equal("Verticale", r.Now());
    }

    [Fact]
    public void Banda_cambiata_in_trasmissione_lantenna_arriva_alla_fine()
    {
        var r = new Rig(); r.Sw.Follow(1, "20"); r.Sw.Lock(); r.Sw.Follow(1, "80");
        Assert.Equal("Yagi", r.Now()); Assert.Equal("Dipolo", r.Sw.View(1)!.After); Assert.Equal(1, r.Sw.Output(1));
        r.Tx = true; r.Sw.Release(); r.Sw.Tick(); Assert.Equal("Yagi", r.Now());             // il programma ha finito, la radio non ancora
        r.Tx = false; r.Sw.Tick(); Assert.Equal("Dipolo", r.Now()); Assert.Null(r.Sw.View(1)!.After);
        Assert.Equal(new[] { "1:Yagi", "1:Dipolo" }, r.Sent);
        // andata e ritorno: niente da fare
        r.Sw.Lock(); r.Sw.Follow(1, "20"); r.Sw.Follow(1, "80"); r.Sw.Release(); Assert.Equal(2, r.Sent.Count);
    }

    [Fact]
    public void Prima_del_PTT_lantenna_e_quella_della_banda()
    {
        var r = new Rig(); r.Sw.Follow(1, "20");
        r.Tx = true; r.Sw.Follow(1, "80"); Assert.False(r.Sw.Hold(1));                       // radio ancora in aria: si aspetta
        r.Tx = false; Assert.True(r.Sw.Hold(1)); Assert.Equal("Dipolo", r.Now());
        Assert.Equal(AntennaSwitch.InTx, r.Sw.Choose(1, "Dipolo")); r.Sw.Follow(1, "20"); Assert.Equal("Dipolo", r.Now());
        Assert.True(r.Sw.Hold(1));                                                           // un altro messaggio in coda: già fermo
        r.Sw.Release(); Assert.Equal("Yagi", r.Now());
        r.Tx = true; r.Sw.Follow(2, "40"); Assert.True(r.Sw.Hold(1));                        // la radio 2 in sospeso non ferma la 1
    }

    [Fact]
    public void Banda_senza_antenna_avvisa_una_volta_e_non_blocca()
    {
        var r = new Rig(); r.Sw.Follow(1, "160"); r.Sw.Follow(1, "160"); r.Sw.Tick();
        Assert.Equal("", r.Now()); Assert.Equal(new[] { "1:-" }, r.Sent); Assert.Equal(0, r.Sw.Output(1)); Assert.Single(r.Said);
        Assert.Contains("160 m", r.Said[0]); Assert.True(r.Sw.Hold(1)); r.Sw.Release();
        r.Sw.Follow(1, "20"); r.Sw.Follow(1, "160"); Assert.Equal(2, r.Said.Count); Assert.Equal("1:-", r.Sent[^1]);
    }

    [Fact]
    public void Due_radio_mai_sulla_stessa_antenna()
    {
        var r = new Rig(); r.Sw.Follow(1, "20"); r.Sw.Follow(2, "20");
        Assert.Equal("Yagi", r.Now()); Assert.Equal("Verticale", r.Now(2)); Assert.Empty(r.Said);
        Assert.Contains("radio 2", r.Sw.Next(1)); Assert.Contains("radio 1", r.Sw.Choose(2, "Yagi")); Assert.Equal("Yagi", r.Now());
        Assert.Equal(new[] { ("Yagi", false), ("Verticale", true) }, r.Sw.View(1)!.All);
        r.Sw.Follow(2, "15"); Assert.Equal("", r.Now(2)); Assert.Equal("2:-", r.Sent[^1]); Assert.Contains("radio 1", Assert.Single(r.Said));
        r.Sent.Clear(); Assert.Null(r.Sw.Next(1));                                           // la 1 lascia la Yagi: la prende la 2, dopo
        Assert.Equal(new[] { "1:Verticale", "2:Yagi" }, r.Sent);
        r.Sw.Follow(2, ""); Assert.Equal("2:-", r.Sent[^1]); Assert.Null(r.Sw.Next(1)); Assert.Equal("Yagi", r.Now());   // radio 2 spenta
    }

    [Fact]
    public void Due_radio_che_si_scambiano_la_banda_in_trasmissione()
    {
        var r = new Rig(new[] { A("Yagi", 1, "20"), A("Dipolo", 2, "40") }); r.Sw.Follow(1, "20"); r.Sw.Follow(2, "40"); r.Sent.Clear();
        r.Sw.Lock(); r.Sw.Follow(1, "40"); r.Sw.Follow(2, "20"); Assert.Empty(r.Sent); r.Sw.Release();
        Assert.Equal(new[] { "1:-", "2:Yagi", "1:Dipolo" }, r.Sent); Assert.Empty(r.Said);   // prima si lascia, poi si prende
    }

    [Fact]
    public void Antenne_di_una_radio_sola()
    {
        var r = new Rig(new[] { A("Uno", 1, "20", 1), A("Due", 2, "20", 2) }); r.Sw.Follow(2, "20"); r.Sw.Follow(1, "20");
        Assert.Equal("Uno", r.Now()); Assert.Equal("Due", r.Now(2)); Assert.False(r.Sw.View(1)!.CanChange); Assert.NotNull(r.Sw.Choose(1, "Due"));
    }

    [Fact]
    public void Commutatore_ricollegato_e_tabella_cambiata_si_ridice()
    {
        var r = new Rig(); r.Sw.Follow(1, "20"); r.Sent.Clear();
        r.Sw.Resend(); Assert.Equal(new[] { "1:Yagi" }, r.Sent);
        r.Tx = true; r.Sw.Resend(); Assert.Single(r.Sent); r.Tx = false; r.Sw.Tick(); Assert.Equal(2, r.Sent.Count);
        r.Sw.Setup(true, new[] { A("Yagi", 7, "20") }, r.Last); Assert.Equal(7, r.Sw.Output(1)); Assert.Equal(3, r.Sent.Count);
    }

    [Fact]
    public void A_caso_mai_un_cambio_in_aria_e_mai_la_stessa_antenna()
    {
        var rnd = new Random(1); string[] bands = { "160", "80", "40", "20", "15", "" };
        var on = new string?[3]; var tx = false; var held = false;
        var sw = new AntennaSwitch(() => tx, (r, a) =>
        {
            Assert.False(tx); Assert.False(held);
            Assert.True(a == null || on[3 - r] != a.Name); on[r] = a?.Name;
        }, _ => { });
        sw.Setup(true, Table, new Dictionary<string, string>());
        for (int i = 0; i < 20000; i++)
        {
            int radio = rnd.Next(1, 3);
            switch (rnd.Next(7))
            {
                case 0: case 1: sw.Follow(radio, bands[rnd.Next(bands.Length)]); break;
                case 2: sw.Next(radio); break;
                case 3: tx = !tx; break;
                case 4: sw.Lock(); held = true; break;
                case 5: held = false; sw.Release(); break;
                case 6: sw.Tick(); break;
            }
            for (int r = 1; r <= 2; r++) Assert.Equal(on[r] ?? "", sw.View(r)!.Name);
        }
    }

    [Fact]
    public void Tabella_sbagliata()
    {
        Assert.Null(AntennaSwitch.Problem(Table, true)); Assert.Null(AntennaSwitch.Problem(Array.Empty<AntennaRow>(), true));
        Assert.Contains("nome", AntennaSwitch.Problem(new[] { A(" ", 1, "20") }, false));
        Assert.Contains("banda", AntennaSwitch.Problem(new[] { new AntennaRow { Name = "Yagi" } }, false));
        Assert.Contains("si chiamano", AntennaSwitch.Problem(new[] { A("Yagi", 1, "20"), A("YAGI", 2, "15") }, false));
        Assert.Contains("stessa uscita, 1", AntennaSwitch.Problem(new[] { A("Yagi", 1, "20"), A("Loop", 1, "15") }, false));
        Assert.Contains("da 1 a 255", AntennaSwitch.Problem(new[] { A("Yagi", 256, "20") }, false));
        var hand = new[] { A("Yagi", null, "20"), A("Loop", null, "20") };
        Assert.Null(AntennaSwitch.Problem(hand, false)); Assert.Contains("manca l'uscita", AntennaSwitch.Problem(hand, true));
    }

    [Fact]
    public void Senza_numero_si_legge_solo_il_nome()
    {
        var r = new Rig(new[] { A("Yagi", null, "20"), A("Loop", null, "20") }); r.Sw.Follow(1, "20"); Assert.Null(r.Sw.Next(1));
        Assert.Equal("Loop", r.Now()); Assert.Equal(0, r.Sw.Output(1)); Assert.False(r.Sw.Numbered);
    }

    [Fact]
    public void Si_salva_e_va_in_RadioInfo()
    {
        var back = JsonSerializer.Deserialize<List<AntennaRow>>(JsonSerializer.Serialize(new[] { A("Yagi 3 el.", 4, "20 15", 2), A("Filo", null, "80") }))!;
        Assert.Equal(("Yagi 3 el.", (int?)4, 2, "20 15"), (back[0].Name, back[0].Output, back[0].Radio, string.Join(' ', back[0].Bands))); Assert.Null(back[1].Output);
        using var n = new N1mmBroadcaster();
        Assert.Contains("<Antenna>4</Antenna>", n.BuildRadioInfo(new N1mmRadioInfo { FreqKHz = 14200, Antenna = 4 }));
        Assert.True(new RadioInfoThrottle().IsSignificant(new N1mmRadioInfo { FreqKHz = 14200 }, new N1mmRadioInfo { FreqKHz = 14200, Antenna = 4 }));
    }
}
