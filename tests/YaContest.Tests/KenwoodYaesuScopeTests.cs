// YA-CONTEST — GPL-3.0-or-later
// Scopio Kenwood (TS-890S, TS-990S) e Yaesu (FT-710, FTDX10, FTDX101) con radio finte: righe costruite come nei manuali
// Kenwood e nelle descrizioni della trama Yaesu. Conta che la riga sia giusta in frequenza e che il CAT non se ne accorga.
#pragma warning disable xUnit1031
using System.Text;
using Xunit;
using YaContest.Radio.Icom;
using YaContest.Radio.Kenwood;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using YaContest.Radio.Yaesu;

namespace YaContest.Tests;

[Collection("RadioInRete")]
public class KenwoodYaesuScopeTests
{
    static bool WaitFor(Func<bool> c, int ms = 6000) { for (int t = 0; t < ms; t += 10) { if (c()) return true; Thread.Sleep(10); } return c(); }
    static int Peak(IcomScopeLine l) => Array.IndexOf(l.Bins, l.Bins.Max());
    static double Hz(IcomScopeLine l, int bin) => l.StartHz + (bin + 0.5) * (l.EndHz - l.StartHz) / l.Bins.Length;

    // ------------------------------------------------------------------ Kenwood

    /// <summary>640 punti a −100 dB (8C) con un segnale a 0 dB (00) sul punto <paramref name="peak"/>.</summary>
    static string Points(int peak) { var sb = new StringBuilder(); for (int i = 0; i < 640; i++) sb.Append(i == peak ? "00" : "8C"); return sb.ToString(); }
    static string Dd4(string head, int peak) { var p = Points(peak); var sb = new StringBuilder(head); for (int i = 0; i < 32; i++) sb.Append($"DD4{i + 1:00}{p.Substring(i * 40, 40)};"); return sb.ToString(); }
    static string Dd2(int peak) { var p = Points(peak); var sb = new StringBuilder(); for (int i = 0; i < 32; i++) sb.Append($"DD2{i:00}{p.Substring(i * 40, 40)};"); return sb.ToString(); }
    static List<IcomScopeLine> Feed(KenwoodScopeParser p, string s) => s.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(x => p.Feed(x + ";")).Where(l => l != null).Select(l => l!).ToList();

    [Fact]
    public void Kenwood_riga_dd4_centro_e_fissa()
    {
        var p = new KenwoodScopeParser(false);
        var l = Assert.Single(Feed(p, Dd4("DD4000" + "00000050000" + "00014050000" + "0;", 480)));
        Assert.Equal((14025000, 14075000), (l.StartHz, l.EndHz));
        Assert.Equal(640, l.Bins.Length); Assert.Equal(480, Peak(l)); Assert.Equal(255, l.Bins[480]); Assert.Equal(0, l.Bins[0]);
        l = Assert.Single(Feed(p, Dd4("DD4001" + "00014000000" + "00014100000" + "1;", 3)));
        Assert.Equal((14000000, 14100000), (l.StartHz, l.EndHz)); Assert.True(l.OutOfRange);
        // un pezzo perso: niente riga, la successiva torna buona
        var broken = Dd4("DD4000" + "00000050000" + "00014050000" + "0;", 480); int cut = broken.IndexOf("DD410", StringComparison.Ordinal);
        Assert.Empty(Feed(p, broken.Remove(cut, 46)));
        Assert.Single(Feed(p, broken));
    }

    [Fact]
    public void Kenwood_finestra_dalle_impostazioni()
    {
        var p = new KenwoodScopeParser(false);
        var lan = "##DD2" + Points(320) + ";";
        Assert.Empty(Feed(p, lan));                                   // frequenze non ancora note
        Feed(p, "BS30;BS44;FR0;FA00007010000;FB00014200000;BSO0;");
        var l = Assert.Single(Feed(p, lan)); Assert.Equal((6985000, 7035000), (l.StartHz, l.EndHz));
        Feed(p, "FR1;"); l = Assert.Single(Feed(p, lan)); Assert.Equal((14175000, 14225000), (l.StartHz, l.EndHz));
        Feed(p, "FR0;BSO1;"); l = Assert.Single(Feed(p, lan)); Assert.Equal((6935000, 7085000), (l.StartHz, l.EndHz));   // EXPAND: 150 kHz
        Feed(p, "BSO0;BS31;BSM00700000007200000;"); l = Assert.Single(Feed(p, lan)); Assert.Equal((7000000, 7200000), (l.StartHz, l.EndHz));
        // TS-990S: tabella sua, ricevitore Sub, bordi con BS5
        p = new KenwoodScopeParser(true); Feed(p, "BS21;BS30;BS43;FA00007010000;FB00014050000;");
        l = Assert.Single(Feed(p, Dd2(100))); Assert.Equal((14025000, 14075000), (l.StartHz, l.EndHz)); Assert.Equal(100, Peak(l));
        Feed(p, "BS31;BS50700000007200000;"); l = Assert.Single(Feed(p, Dd2(100))); Assert.Equal((7000000, 7200000), (l.StartHz, l.EndHz));
    }

    [Fact]
    public void Kenwood_usb_ts890_righe_tolte_e_cat_intatto()
    {
        var (mine, radio) = MemoryPortTransport.CreatePair(); radio.Open();
        var port = new SharedPort(mine); port.Open();
        var sent = new StringBuilder(); var buf = new byte[512];
        bool Sent(string s) { int n; while ((n = radio.Read(buf, 0, buf.Length, 1)) > 0) sent.Append(Encoding.ASCII.GetString(buf, 0, n)); return sent.ToString().Contains(s); }
        void Push(string s) { var b = Encoding.ASCII.GetBytes(s); for (int i = 0; i < b.Length; i += 13) radio.Write(b, i, Math.Min(13, b.Length - i)); }
        try
        {
            var ham = new StringBuilder(); port.DataReceived += b => { lock (ham) ham.Append(Encoding.ASCII.GetString(b)); };
            var lines = new List<IcomScopeLine>();
            using (var sc = new KenwoodScope(port, false))
            {
                sc.Line += l => { lock (lines) lines.Add(l); };
                Assert.True(WaitFor(() => Sent("AI0;DD05;")));
                Assert.Contains("nessuna riga", sc.Status);
                var row = Dd4("DD4000" + "00000050000" + "00014050000" + "0;", 200); int mid = row.IndexOf("DD417", StringComparison.Ordinal);
                Push(row.Insert(mid, "FA00014050000;") + "IF00014050000;");
                Assert.True(WaitFor(() => { lock (ham) lock (lines) return lines.Count == 1 && ham.ToString() == "FA00014050000;IF00014050000;"; }));
                Assert.Equal("scopio di TS-890S", sc.Status);
            }
            Assert.Null(port.RxFilter); Assert.Null(port.TxSeen);
            Assert.True(WaitFor(() => Sent("DD00;")));
        }
        finally { port.Dispose(); }
    }

    [Fact]
    public void Kenwood_lan_solo_le_risposte_chieste_arrivano_a_Hamlib()
    {
        using var radio = new FakeKenwoodLanRadio { Freq = 7010000 };
        var lan = new KenwoodLanTransport(new() { Host = "127.0.0.1", Port = radio.Port, User = "kenwood", Password = "admin", ReconnectInitialDelayMs = 50 });
        using var port = new SharedPort(lan); port.Open();
        var ham = new StringBuilder(); port.DataReceived += b => { lock (ham) ham.Append(Encoding.ASCII.GetString(b)); };
        string Ham() { lock (ham) return ham.ToString(); }
        var lines = new List<IcomScopeLine>();
        using var sc = new KenwoodScope(port, false, lan);
        sc.Line += l => { lock (lines) lines.Add(l); };
        Assert.True(WaitFor(() => { lock (radio.Received) return radio.Received.Contains("DD01;") && radio.Received.Contains("FA;"); }));
        Thread.Sleep(1200); lock (ham) ham.Clear();                   // finita l'attesa iniziale
        // cambiamenti mandati dalla radio da sola: servono allo scopio, non a Hamlib
        radio.Push("BS30;BS44;FR0;FA00007020000;MD3;TX0;"); Thread.Sleep(300);
        radio.Push("##DD2" + Points(320) + ";");
        Assert.True(WaitFor(() => { lock (lines) return lines.Count >= 1; }));
        lock (lines) Assert.Equal((6995000, 7045000), (lines[0].StartHz, lines[0].EndHz));
        Assert.Equal("", Ham());
        port.Write(Encoding.ASCII.GetBytes("ID;")); port.Write(Encoding.ASCII.GetBytes("FA;"));
        Assert.True(WaitFor(() => Ham() == "ID024;FA00007010000;"), Ham());
        // Hamlib riapre la radio e spegne AI: lo scopio lo riaccende subito
        lock (radio.Received) radio.Received.Clear();
        port.Write(Encoding.ASCII.GetBytes("AI0;"));
        Assert.True(WaitFor(() => { lock (radio.Received) { int off = radio.Received.IndexOf("AI0;"); return off >= 0 && radio.Received.LastIndexOf("AI2;") > off && radio.Received.LastIndexOf("DD01;") > off; } }, 3000));
        // collegamento caduto: lo scopio si riaccende da solo
        lock (radio.Received) radio.Received.Clear();
        radio.DropSession();
        Assert.True(WaitFor(() => { lock (radio.Received) return radio.Received.Contains("DD01;"); }, 14000));
    }

    // ------------------------------------------------------------------ Yaesu

    static void Be(byte[] f, int at, long v) { for (int i = 0; i < 4; i++) f[at + i] = (byte)(v >> 24 - 8 * i); }
    static byte[] Frame(int peak) { var f = new byte[4096]; for (int i = 0; i < 850; i++) f[i] = (byte)(255 - (i == peak ? 200 : 20)); f[0] = 0; return f; }

    static byte[] Ft710(int peak, long vfo, int span, int place = 0, long left = 0, bool tx = false)
    {
        var f = Frame(peak); f[2932] = (byte)(place * 4 << 4 | span); f[2952] = (byte)place; Be(f, 3032, vfo); Be(f, 3044, left); if (tx) f[2922] = 0x80;
        var d = vfo.ToString("0000000000"); for (int i = 0; i < 5; i++) f[2964 + i] = Convert.ToByte(d.Substring(i * 2, 2), 16);
        for (int i = 4080; i < 4096; i++) f[i] = new byte[] { 0xFF, 1, 0xEE, 1 }[i & 3];
        return f;
    }

    static byte[] Acc(byte[] body, char type = 'F', byte flags = 0) => new byte[] { 0x59, 0x41, (byte)type, flags, (byte)body.Length, (byte)(body.Length >> 8), 0, 0 }.Concat(body).ToArray();
    static byte[] Dx10(int peak, long vfo, int span, int place = 0, long left = 0) { var f = Frame(peak); f[3030] = (byte)(place << 6 | span); Be(f, 3038, vfo); Be(f, 3042, vfo); Be(f, 3046, left); return f; }
    static byte[] Dx101(int peak, long vfo, int span, int place = 1, long left = 0) { var f = Frame(peak); f[3062] = (byte)(place << 6 | span); Be(f, 3068, vfo); Be(f, 3076, left); return f; }

    [Fact]
    public void Yaesu_frequenze_della_finestra()
    {
        IcomScopeLine L(byte[] f, YaesuScopeLayout l) { Assert.True(YaesuScopeFrame.Window(f, l, out var c, out var s, out _)); return YaesuScopeFrame.Line(f, c, s); }
        // punto 425 = centro; 791 punti = larghezza scelta
        var a = L(Ft710(425, 14025000, 5), YaesuScopeLayout.Ft710);
        Assert.Equal(850, a.Bins.Length); Assert.Equal(425, Peak(a)); Assert.Equal(200, a.Bins[425]); Assert.Equal(20, a.Bins[0]);
        Assert.InRange(Hz(a, 425), 14024998, 14025002);
        // misura vera di N0RC su un FT-710: VFO 7074, 500 kHz, la stazione su 7265 cade al punto 727
        Assert.InRange(Hz(L(Ft710(727, 7074000, 8), YaesuScopeLayout.Ft710), 727), 7264300, 7265300);
        // Fix: comanda il bordo sinistro
        Assert.InRange(Hz(L(Ft710(425, 7010000, 6, 2, 7000000), YaesuScopeLayout.Ft710), 425), 7049998, 7050002);
        Assert.Equal(YaesuScopeLayout.Ftdx10, YaesuScopeFrame.Detect(Dx10(1, 14025000, 5)));
        Assert.Equal(YaesuScopeLayout.Ftdx101, YaesuScopeFrame.Detect(Dx101(1, 14025000, 5)));
        Assert.Null(YaesuScopeFrame.Detect(new byte[4096]));
        Assert.InRange(Hz(L(Dx10(425, 14025000, 5), YaesuScopeLayout.Ftdx10), 425), 14024998, 14025002);
        Assert.InRange(Hz(L(Dx101(425, 14025000, 5), YaesuScopeLayout.Ftdx101), 425), 14024998, 14025002);
        Assert.InRange(Hz(L(Dx101(425, 7010000, 6, 0, 7000000), YaesuScopeLayout.Ftdx101), 425), 7049998, 7050002);
        Assert.False(YaesuScopeFrame.Window(new byte[4096], YaesuScopeLayout.Ft710, out _, out _, out _));
    }

    [Fact]
    public void Yaesu_trame_spezzate_e_disturbate()
    {
        var spi = new YaesuSpiFramer(); var rnd = new Random(1);
        var all = Ft710(1, 7000000, 5).Skip(1500).Concat(Ft710(100, 14025000, 5)).Concat(Ft710(200, 14025000, 5)).ToArray();
        var got = new List<byte[]>();
        for (int p = 0; p < all.Length;) { int n = Math.Min(rnd.Next(1, 900), all.Length - p); got.AddRange(spi.Feed(all.Skip(p).Take(n).ToArray(), n)); p += n; }
        Assert.Equal(new[] { 100, 200 }, got.Select(f => Peak(YaesuScopeFrame.Line(f, 14025000, 50000))));
        var acc = new YaesuAccFramer(); got.Clear();
        all = new byte[] { 1, 2, 0x59, 0x41, 9 }.Concat(Acc(Dx10(300, 14025000, 5))).Concat(Acc(Encoding.ASCII.GetBytes("ACC pipe: version 2.0.1"), 'T'))
            .Concat(Acc(Dx10(1, 14025000, 5), flags: 1)).Concat(Acc(Dx10(400, 14025000, 5))).ToArray();
        for (int p = 0; p < all.Length;) { int n = Math.Min(rnd.Next(1, 900), all.Length - p); got.AddRange(acc.Feed(all.Skip(p).Take(n).ToArray(), n)); p += n; }
        Assert.Equal(new[] { 300, 400 }, got.Select(f => Peak(YaesuScopeFrame.Line(f, 14025000, 50000))));
        Assert.StartsWith("ACC pipe", acc.BoardText);
    }

    [Fact]
    public void Yaesu_scopio_si_ricollega_e_ignora_la_trasmissione()
    {
        MemoryPortTransport? radio = null; int opens = 0;
        var lines = new List<IcomScopeLine>(); int Count() { lock (lines) return lines.Count; }
        IPortTransport Open()
        {
            if (Interlocked.Increment(ref opens) == 1) throw new IOException("prova: radio spenta");
            var (a, b) = MemoryPortTransport.CreatePair(); b.Open(); radio = b; return a;
        }
        using (var sc = (IRigScope)YaesuScope.Ft710(Open))
        {
            sc.Line += l => { lock (lines) lines.Add(l); };
            ((YaesuScope)sc).Start();
            Assert.True(WaitFor(() => sc.Status.Contains("radio spenta")), sc.Status);
            Assert.Contains("SCU-LAN10", sc.Status);
            Assert.True(WaitFor(() => radio != null));
            void Push(byte[] f) => radio!.Write(f, 0, f.Length);
            Push(Ft710(425, 14025000, 5)); Assert.True(WaitFor(() => Count() == 1));                 // Center: si conferma da sola
            Push(Ft710(425, 14025000, 5, tx: true)); Push(Ft710(425, 7010000, 6, 2, 7000000));        // TX, poi una sola trama in Fix
            Thread.Sleep(150); Assert.Equal(1, Count());
            Push(Ft710(425, 7010000, 6, 2, 7000000)); Assert.True(WaitFor(() => Count() == 2));
            Assert.Equal("scopio di FT-710", sc.Status);
        }
        int n = Count(); Thread.Sleep(50); Assert.Equal(n, Count());
    }

    [Fact]
    public void Yaesu_senza_librerie_lo_dice()
    {
        if (Ft4222Transport.Installed(null)) return;
        using var t = new Ft4222Transport(null);
        Assert.Contains("LibFT4222", Assert.Throws<IOException>(() => t.Open()).Message);
    }
}
