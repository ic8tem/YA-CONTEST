// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore da case diverse: chi entra da internet, niente ritorno in chiaro, e il permesso di trasmettere con una linea lenta o caduta.
// Tutto su 127.0.0.1: «internet» è la porta a parte della principale, e per la secondaria un indirizzo dichiarato fuori casa.
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerFarTests
{
    sealed class Pc : IDisposable
    {
        public readonly string Name; public string Word; public PeerTrust Trust = new(); public PeerIdentity? Id = PeerIdentity.Load(PeerIdentity.NewKey());
        public PeerLog Log; public PeerLink Link = null!;
        public Pc(string name, string word) { Name = name; Word = word; Log = new PeerLog(name); }
        /// <param name="to">0 = principale con la porta per internet; se no la porta a cui collegarsi.</param>
        public Pc Start(int to = 0, bool far = false, Action<PeerLinkOptions>? set = null)
        {
            Link?.Dispose();
            var o = new PeerLinkOptions
            {
                Station = Name, IsMaster = to == 0, Port = to, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "CQWPXCW", Secret = Word, LogCall = "IC8TEM", Instance = Guid.NewGuid().ToString(),
                Identity = Id, Trust = Id == null ? null : Trust, PingInterval = TimeSpan.FromMilliseconds(100), PeerTimeout = TimeSpan.FromMilliseconds(1500), Rules = InterlockPresets.CqWpxMultiSingle,
                ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200), RefusedPause = TimeSpan.FromMilliseconds(300),
                InternetListen = to == 0 && Id != null, InternetPort = 0, IsInternet = _ => far,
            };
            set?.Invoke(o);
            Link = new PeerLink(o, Log); Link.SecretReceived += w => Word = w; Link.Start();
            return this;
        }
        public void Dispose() => Link?.Dispose();
    }

    static async Task Until(Func<bool> f, string what) { for (int i = 0; i < 1500 && !f(); i++) await Task.Delay(10); Assert.True(f(), what); }
    static Task<TxDecision> Ask(Pc p, string band = "20") => p.Link.RequestTransmitAsync(band, 1, null, Mode.CW);

    /// <summary>Due PC che si sono già conosciuti.</summary>
    static (Pc Master, Pc Pc) Friends()
    {
        Pc m = new("RUN", "ALFA"), c = new("PC2", "ALFA");
        m.Trust.Add("PC2", c.Id!.PublicKey, "", true); c.Trust.Add("RUN", m.Id!.PublicKey, "", true, "127.0.0.1");
        return (m, c);
    }

    // ------------------------------------------------------------------ entrare
    [Fact]
    public async Task PcNuovoDaInternet_SoloQuandoLoSiAspetta_ColCodiceConfermatoDaTuttiEDue()
    {
        using var m = new Pc("RUN", PeerWord.New()).Start(); Assert.NotEqual(0, m.Link.InternetPort);
        using var c = new Pc("PC2", "").Start(m.Link.InternetPort, true);
        await Until(() => c.Link.Refused.Contains("Fai entrare un PC nuovo"), "fuori: " + c.Link.Refused);
        Assert.Null(m.Link.JoinRequest); Assert.True(m.Link.Rejected > 0); Assert.Empty(m.Trust.All);

        m.Link.LetNewIn(TimeSpan.FromMinutes(10)); c.Link.Retry();
        await Until(() => m.Link.JoinRequest != null && c.Link.CodeToConfirm, "chiede");
        var r = m.Link.JoinRequest!; Assert.True(r.Internet); Assert.Equal(c.Link.JoinCode, r.Code);
        r.Reply(true); await Task.Delay(300);
        Assert.Equal("", c.Word); Assert.Empty(c.Trust.All);   // la principale ha detto di sì, qui non ancora
        c.Link.ConfirmCode(true);
        await Until(() => c.Link.IsConnected, "dentro"); Assert.Equal(m.Word, c.Word); Assert.Null(m.Link.NewAllowedFor);
        var t = Assert.Single(c.Trust.All); Assert.True(t.Encrypted); Assert.Equal("127.0.0.1", t.RemoteHost);
        await Until(() => c.Link.LineOf("RUN")?.Ms != null && m.Link.LineOf("PC2")?.Ms != null, "ritardo");
        Assert.True(c.Link.LineOf("RUN")!.Encrypted); Assert.True(m.Link.LineOf("PC2")!.Internet); Assert.StartsWith("Rete cifrata", c.Link.LineText);
    }

    [Fact]
    public async Task CodiceDiverso_LaSecondariaNonPrendeLaParola_ENonInsiste()
    {
        using var m = new Pc("RUN", "ALFA").Start(); m.Link.LetNewIn(TimeSpan.FromMinutes(1));
        using var c = new Pc("PC2", "").Start(m.Link.InternetPort, true);
        await Until(() => c.Link.CodeToConfirm, "codice"); c.Link.ConfirmCode(false);
        await Until(() => c.Link.WaitsForOperator, "ferma"); Assert.Contains("codice", c.Link.Refused); Assert.Equal("", c.Word); Assert.Empty(c.Trust.All);
        await Until(() => m.Link.JoinRequest == null, "domanda tolta");
    }

    /// <summary>Allo stesso indirizzo risponde un altro: ci si ferma prima di dire il nome della postazione.</summary>
    [Fact]
    public async Task ChiaveCambiata_AlloStessoIndirizzo_SiFermaPrimaDiPresentarsi()
    {
        var (m, c) = Friends(); using var a = m.Start(); using var b = c; c.Start(m.Link.InternetPort, true);
        await Until(() => c.Link.IsConnected, "collegati"); int port = m.Link.InternetPort; m.Dispose();
        using var evil = new Pc("FALSA", "ALFA").Start(0, false, o => o.InternetPort = port); evil.Link.LetNewIn(TimeSpan.FromMinutes(1));
        await Until(() => c.Link.MasterKeyAlarm == "RUN" && c.Link.WaitsForOperator, "ferma: " + c.Link.Refused);
        Assert.Null(evil.Link.JoinRequest); Assert.Single(evil.Link.Peers);
    }

    [Fact]
    public async Task InChiaroSullaPortaPerInternet_SiChiudeSenzaRispondere()
    {
        using var m = new Pc("RUN", "ALFA").Start();
        using var t = new TcpClient(); await t.ConnectAsync(IPAddress.Loopback, m.Link.InternetPort);
        var hello = PeerProtocol.Encode(PeerProtocol.Hello, "PC2", 1, new PeerProtocol.HelloBody { Station = "PC2", Contest = "CQWPXCW" }, "ALFA") + "\n";   // anche con la parola giusta
        int n = 0;
        try { await t.GetStream().WriteAsync(System.Text.Encoding.UTF8.GetBytes(hello)); n = await t.GetStream().ReadAsync(new byte[100]).AsTask().WaitAsync(TimeSpan.FromSeconds(5)); } catch (IOException) { }
        Assert.Equal(0, n); Assert.Single(m.Link.Peers);
    }

    /// <summary>Una principale che non sa cifrare, da internet: non ci si collega, e non si riprova in chiaro.</summary>
    [Fact]
    public async Task VersioneVecchiaDaInternet_MaiInChiaro()
    {
        using var old = new Pc("RUN", "ALFA") { Id = null }.Start(); using var line = new FakeLine(old.Link.Port);
        using var c = new Pc("PC2", "ALFA").Start(line.Port, true);
        await Until(() => c.Link.Refused.Length > 0, "rifiuto"); await Task.Delay(500);
        Assert.False(c.Link.IsConnected); Assert.DoesNotContain("hello", line.SeenText); Assert.DoesNotContain("PC2", line.SeenText);
    }

    [Fact]
    public async Task InternetSpentoDiSerie_ESenzaParolaNonSiAccende()
    {
        Assert.False(new PeerLinkOptions().InternetListen);
        using var m = new Pc("RUN", "ALFA").Start(0, false, o => o.InternetListen = false); Assert.Equal(0, m.Link.InternetPort); Assert.Equal("", m.Link.InternetProblem);
        using var n = new Pc("RUN", "").Start(); Assert.Equal(0, n.Link.InternetPort); Assert.Contains("parola", n.Link.InternetProblem);
        await Task.CompletedTask;
    }

    // ------------------------------------------------------------------ rete locale
    [Fact]
    public async Task ReteLocale_CifratoSeSiPuo_LeVecchieInChiaro_ESoloCifratoSeLoSiVuole()
    {
        using var m = new Pc("RUN", "ALFA").Start(); using var line = new FakeLine(m.Link.Port);
        using var c = new Pc("PC2", "ALFA").Start(line.Port); using var old = new Pc("OLD", "ALFA") { Id = null }.Start(m.Link.Port);
        await Until(() => c.Link.IsConnected && old.Link.IsConnected, "tutte e due");
        Assert.True(m.Link.LineOf("PC2")!.Encrypted); Assert.False(m.Link.LineOf("OLD")!.Encrypted); Assert.Contains("NON", m.Link.LineText); Assert.DoesNotContain("PC2", line.SeenText);

        using var strict = new Pc("RUN", "ALFA").Start(0, false, o => o.CipherOnly = true);
        using var old2 = new Pc("OLD", "ALFA") { Id = null }.Start(strict.Link.Port);
        await Until(() => old2.Link.Refused.Contains("solo il collegamento cifrato"), "testo per la vecchia: " + old2.Link.Refused);
        using var oldMaster = new Pc("RUNV", "ALFA") { Id = null }.Start(); using var c2 = new Pc("PC3", "ALFA").Start(oldMaster.Link.Port, false, o => o.CipherOnly = true);
        await Until(() => c2.Link.Refused.Contains("Solo cifrato"), "testo di qui: " + c2.Link.Refused); Assert.False(c2.Link.IsConnected);
    }

    /// <summary>Un PC che si collegava cifrato torna in chiaro: la principale lo chiede, non lo fa entrare zitta.</summary>
    [Fact]
    public async Task PrimaCifrato_PoiInChiaro_LoDecideLOperatore()
    {
        var (m, c) = Friends(); using var a = m.Start(); using var b = c; c.Start(m.Link.Port, false, o => o.Cipher = false);
        await Until(() => m.Link.JoinRequest is { PlainAgain: true }, "chiede"); Assert.False(c.Link.IsConnected);
        m.Link.JoinRequest!.Reply(true); await Until(() => c.Link.IsConnected, "dentro"); Assert.False(Assert.Single(m.Trust.All).Encrypted);
    }

    [Fact]
    public async Task PrimaDiPresentarsi_UnMessaggioEnormeSiChiude()
    {
        using var m = new Pc("RUN", "ALFA").Start(); using var t = new TcpClient(); await t.ConnectAsync(IPAddress.Loopback, m.Link.Port);
        var junk = new byte[PeerProtocol.MaxFirstLine * 4]; Array.Fill(junk, (byte)'{'); int n = 0;
        try { await t.GetStream().WriteAsync(junk); n = await t.GetStream().ReadAsync(new byte[10]).AsTask().WaitAsync(TimeSpan.FromSeconds(5)); } catch (IOException) { }
        Assert.Equal(0, n);
    }

    // ------------------------------------------------------------------ permesso di trasmettere
    [Theory]
    [InlineData(50), InlineData(200), InlineData(1000)]
    public async Task Ritardo_IlPermessoArrivaDopoUnGiro_EUnoSoloTrasmette(int roundTrip)
    {
        var (m, c) = Friends(); using var a = m.Start(); using var b = c; using var line = new FakeLine(m.Link.InternetPort) { DelayMs = roundTrip / 2 };
        c.Start(line.Port, true, o => o.PeerTimeout = TimeSpan.FromSeconds(5)); await Until(() => c.Link.IsConnected, "collegati");
        var w = Stopwatch.StartNew(); var d = await Ask(c); Assert.True(d.Allowed, d.Reason); Assert.InRange(w.ElapsedMilliseconds, roundTrip - 40, roundTrip + 1500);
        Assert.False((await Ask(m)).Allowed);
        await Until(() => c.Link.LineOf("RUN")!.Ms >= roundTrip - 40, "ritardo mostrato");
        c.Link.ReleaseTransmit(); await Until(() => m.Link.Holders.Count == 0, "liberato");
        // chiedono insieme: uno solo
        var both = await Task.WhenAll(Ask(c), Ask(m)); Assert.Single(both, x => x.Allowed);
    }

    /// <summary>La risposta arriva dopo il tempo massimo: qui è no, e il permesso dato in ritardo torna indietro da solo.</summary>
    [Fact]
    public async Task RispostaInRitardo_ENo_EIlPermessoNonRestaAppeso()
    {
        var (m, c) = Friends(); using var a = m.Start(); using var b = c; using var line = new FakeLine(m.Link.InternetPort);
        c.Start(line.Port, true, o => { o.RequestTimeout = TimeSpan.FromMilliseconds(200); o.PeerTimeout = TimeSpan.FromSeconds(5); }); await Until(() => c.Link.IsConnected, "collegati");
        line.DelayMs = 300; bool had = false; m.Link.TransmitHoldersChanged += h => had |= h.Count > 0;
        var d = await Ask(c); Assert.False(d.Allowed); Assert.Contains("in tempo", d.Reason);
        await Until(() => had && m.Link.Holders.Count == 0, "restituito"); Assert.True((await Ask(m)).Allowed);
    }

    /// <summary>La linea cade mentre la secondaria trasmette: lei si ferma prima che la principale dia il permesso a un'altra.</summary>
    [Fact]
    public async Task LineaCaduta_ChiTrasmetteSiFerma_PrimaCheIlPermessoPassi()
    {
        var (m, c) = Friends(); using var a = m.Start(0, false, o => o.TxLeaseTimeout = TimeSpan.FromSeconds(3)); using var b = c; using var line = new FakeLine(m.Link.InternetPort);
        c.Start(line.Port, true); await Until(() => c.Link.IsConnected, "collegati");
        var w = Stopwatch.StartNew(); long stopped = 0, free = 0; c.Link.TxLeaseLost += _ => stopped = w.ElapsedMilliseconds;
        Assert.True((await Ask(c)).Allowed);
        await Task.Delay(4000); Assert.Equal(0, stopped); Assert.Single(m.Link.Holders);   // linea buona: il permesso si rinnova da solo
        line.Dead = true;
        while (free == 0 && w.ElapsedMilliseconds < 15_000) { if ((await Ask(m)).Allowed) free = w.ElapsedMilliseconds; else await Task.Delay(20); }
        Assert.True(stopped > 0, "la secondaria non si è fermata"); Assert.True(free > stopped, $"ferma a {stopped} ms, permesso a un'altra a {free} ms");
        // e da qui non si riparte finché non lo decide l'operatore
        await Until(() => c.Link.DownSinceUtc != null, "caduta"); Assert.True(c.Link.TxStopped); var no = await Ask(c); Assert.False(no.Allowed); Assert.Contains("Trasmetti lo stesso", no.Reason);
        c.Link.AllowAlone(); Assert.False(c.Link.TxStopped); Assert.True((await Ask(c)).Allowed);
    }

    /// <summary>La linea torna mentre si trasmette ancora, ma il permesso intanto l'ha un'altra: ci si ferma.</summary>
    [Fact]
    public async Task LineaTornata_IlPermessoSiRichiede()
    {
        var (m, c) = Friends(); using var a = m.Start(); using var b = c; using var line = new FakeLine(m.Link.InternetPort);
        c.Start(line.Port, true, o => o.AloneWhenFar = true); await Until(() => c.Link.IsConnected, "collegati");
        line.Dead = true; await Until(() => c.Link.DownSinceUtc != null, "caduta");
        string lost = ""; c.Link.TxLeaseLost += s => lost = s;
        Assert.True((await Ask(c)).Allowed); Assert.True((await Ask(m)).Allowed);   // l'operatore l'ha voluto: qui i segnali possono essere due
        line.Dead = false;
        await Until(() => lost.Length > 0, "fermata al ritorno della linea"); Assert.Single(m.Link.Holders);
    }

    [Fact]
    public async Task ReteLocale_RestaComePrima_SenzaPrincipaleSiTrasmette_EIlPermessoSiLiberaSubito()
    {
        var (m, c) = Friends(); using var a = m.Start(); using var b = c; c.Start(m.Link.Port); await Until(() => c.Link.IsConnected, "collegati");
        Assert.True((await Ask(c)).Allowed); c.Link.Stop(); var w = Stopwatch.StartNew();
        await Until(() => m.Link.Holders.Count == 0, "liberato"); Assert.True(w.ElapsedMilliseconds < 3000);
        using var d = new Pc("PC3", "ALFA"); d.Start(1); Assert.True((await Ask(d)).Allowed);   // porta 1: nessuno risponde
    }
}
