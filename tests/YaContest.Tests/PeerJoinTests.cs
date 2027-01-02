// YA-CONTEST — GPL-3.0-or-later
// Perché non ci si collega (parola, orologio, versione vecchia) e chi può entrare in rete: PC nuovi, di fiducia, con una chiave diversa.
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Xunit;
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerJoinTests
{
    /// <summary>Un PC: la sua chiave e i suoi PC di fiducia restano anche se il collegamento riparte.</summary>
    sealed class Pc : IDisposable
    {
        public readonly string Name, Call; public string Word; public PeerTrust Trust = new(); public PeerIdentity? Id = PeerIdentity.Load(PeerIdentity.NewKey());
        public PeerLog Log; public PeerLink Link = null!; public readonly List<string> Said = new();
        public Pc(string name, string word, string call = "IC8TEM") { Name = name; Word = word; Call = call; Log = new PeerLog(name); }
        public Pc Start(int port = 0, Action<PeerLinkOptions>? set = null)
        {
            Link?.Dispose();
            var o = new PeerLinkOptions
            {
                Station = Name, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "CQWWCW", Secret = Word, LogCall = Call, Instance = Guid.NewGuid().ToString(),
                Identity = Id, Trust = Id == null ? null : Trust, PingInterval = TimeSpan.FromMilliseconds(100), PeerTimeout = TimeSpan.FromMilliseconds(1000),
                ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200), RefusedPause = TimeSpan.FromMilliseconds(300),
            };
            set?.Invoke(o);
            Link = new PeerLink(o, Log);
            Link.StateChanged += s => { lock (Said) Said.Add(s); };
            Link.SecretReceived += w => Word = w;
            Link.Start();
            return this;
        }
        public bool Heard(string s) { lock (Said) return Said.Any(x => x.Contains(s)); }
        public void Dispose() => Link?.Dispose();
    }

    static async Task Until(Func<bool> f, string what) { for (int i = 0; i < 1000 && !f(); i++) await Task.Delay(10); Assert.True(f(), what); }
    static Qso Q(long id, string call) => new() { Id = id, Call = call, Band = "20", Mode = Mode.CW, TimeUtc = new(2026, 11, 28, 3, 0, 0, DateTimeKind.Utc) };

    // ------------------------------------------------------------------ C9: il motivo vero, e niente «Diventa principale»
    [Theory]
    [InlineData("ALFA", "BETA", "serve la parola segreta")]      // parola diversa, senza chiavi: non si può chiedere di entrare
    [InlineData("ALFA", "", "serve la parola segreta")]
    [InlineData("", "BETA", "la postazione principale non ha la parola segreta")]
    public async Task ParolaDiversa_SiDice_ENonEReteCaduta(string master, string pc, string why)
    {
        using var m = new Pc("RUN", master) { Id = null }.Start(); using var c = new Pc("PC2", pc) { Id = null }.Start(m.Link.Port);
        await Until(() => c.Link.Refused.Contains(why), "motivo: " + c.Link.Refused);
        Assert.Null(c.Link.DownSinceUtc); Assert.False(c.Link.IsConnected);
        // la principale si spegne davvero: adesso sì
        m.Dispose();
        await Until(() => c.Link.DownSinceUtc != null && c.Link.Refused == "", "rete caduta davvero");
    }

    [Fact]
    public async Task Orologio_LoDiceChiHaLaPrincipale_ConLeDueOre()
    {
        using var m = new Pc("RUN", "ALFA").Start();
        using var tcp = new TcpClient(); await tcp.ConnectAsync(IPAddress.Loopback, m.Link.Port);
        using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
        await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Hello, "PC2", 1, new PeerProtocol.HelloBody { Station = "PC2" }, "ALFA", DateTime.UtcNow.AddMinutes(-25)));
        var e = PeerProtocol.Decode((await rd.ReadLineAsync())!, "ALFA", 0, out _)!;
        Assert.Equal(PeerProtocol.Error, e.T); Assert.Equal("clock", e.Body<PeerProtocol.ErrorBody>()!.Code); Assert.Contains("orologi", e.Body<PeerProtocol.ErrorBody>()!.Text);
        await Until(() => m.Heard("PC2: gli orologi"), "detto anche sulla principale");
    }

    /// <summary>Principale finta: risponde al primo messaggio con quello che le si dice, poi chiude.</summary>
    static (int Port, IDisposable Stop) Fake(Func<string?> answer)
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); var cts = new CancellationTokenSource();
        _ = Task.Run(async () =>
        {
            while (!cts.IsCancellationRequested)
                try
                {
                    using var t = await l.AcceptTcpClientAsync(cts.Token); using var r = new StreamReader(t.GetStream());
                    if ((await r.ReadLineAsync())?.StartsWith('{') != true) continue;   // come le versioni vecchie: una prima riga che non capisce, e chiude
                    await r.ReadLineAsync();   // hello e status
                    if (answer() is { } a) { await t.GetStream().WriteAsync(System.Text.Encoding.UTF8.GetBytes(a + "\n")); await r.ReadLineAsync(); }
                }
                catch { }
        });
        return (((IPEndPoint)l.LocalEndpoint).Port, new Stopper(() => { cts.Cancel(); l.Stop(); }));
    }
    sealed record Stopper(Action Do) : IDisposable { public void Dispose() => Do(); }

    [Fact]
    public async Task Orologio_LoDiceLaSecondaria()
    {
        var (port, stop) = Fake(() => PeerProtocol.Encode(PeerProtocol.Error, "RUN", 1, new PeerProtocol.ErrorBody { Code = "clock", Text = "x" }, "ALFA", DateTime.UtcNow.AddHours(13)));
        using var _ = stop; using var c = new Pc("PC2", "ALFA").Start(port);
        await Until(() => c.Link.Refused.Contains("gli orologi dei due PC"), "orologio: " + c.Link.Refused);
        Assert.Matches(@"\d\d/\d\d/\d{4} \d\d:\d\d UTC qui", c.Link.Refused); Assert.Null(c.Link.DownSinceUtc);
    }

    [Fact]
    public async Task PrincipaleVecchia_CheChiudeSenzaParlare()
    {
        var (port, stop) = Fake(() => null);
        using var _ = stop; using var c = new Pc("PC2", "ALFA").Start(port);
        await Until(() => c.Link.Refused.Contains("versione vecchia"), "muta: " + c.Link.Refused);
        Assert.Null(c.Link.DownSinceUtc);
    }

    // ------------------------------------------------------------------ D5: entrare
    [Fact]
    public async Task PcNuovo_Chiede_StessoCodice_Accettato_ERestaDiFiducia()
    {
        using var m = new Pc("RUN", PeerWord.New()).Start(); m.Link.PublishAdd(Q(1, "K1A"));
        using var c = new Pc("PC2", "").Start(m.Link.Port);
        await Until(() => m.Link.JoinRequest != null && c.Link.JoinCode != "", "chiede");
        var r = m.Link.JoinRequest!;
        Assert.Equal(c.Link.JoinCode, r.Code); Assert.Matches(@"^\d{3} \d{3}$", r.Code); Assert.Equal("PC2", r.Station); Assert.Equal("IC8TEM", r.Call); Assert.False(r.KeyChanged);
        Assert.Equal("RUN deve accettare questo PC", c.Link.Refused); Assert.Null(c.Link.DownSinceUtc); Assert.Equal(0, c.Log.Count);
        await Task.Delay(1500); Assert.Same(r, m.Link.JoinRequest);   // più del silenzio ammesso: aspetta ancora la stessa richiesta
        r.Reply(true);
        await Until(() => c.Link.IsConnected && c.Log.Count == 1, "dentro");
        Assert.Equal(m.Word, c.Word); Assert.Equal("", c.Link.Refused); Assert.Null(m.Link.JoinRequest); Assert.Equal("", c.Link.JoinCode);
        Assert.Equal("PC2", Assert.Single(m.Trust.All).Station); Assert.Equal("RUN", Assert.Single(c.Trust.All).Station);
        Assert.False(m.Said.Concat(c.Said).Any(s => s.Contains(m.Word)), "la parola non si scrive da nessuna parte");

        // la parola cambia: a chi è di fiducia arriva da sola
        int port = m.Link.Port; m.Word = PeerWord.New();
        m.Start(0, o => o.Port = port);
        await Until(() => c.Word == m.Word && c.Link.IsConnected, "parola nuova");
        Assert.False(c.Heard("non risponde")); Assert.Null(m.Link.JoinRequest);
    }

    [Fact]
    public async Task Rifiutato_NonInsiste_FinchéNonLoDiceLOperatore()
    {
        using var m = new Pc("RUN", "ALFA").Start(); using var c = new Pc("PC2", "SBAGLIATA").Start(m.Link.Port);
        await Until(() => m.Link.JoinRequest != null, "chiede"); m.Link.JoinRequest!.Reply(false);
        await Until(() => c.Link.WaitsForOperator, "rifiutato"); Assert.Contains("hanno detto di no", c.Link.Refused);
        await Task.Delay(1300); Assert.Null(m.Link.JoinRequest); Assert.Empty(m.Trust.All); Assert.Equal("SBAGLIATA", c.Word); Assert.Null(c.Link.DownSinceUtc);
        c.Link.Retry();
        await Until(() => m.Link.JoinRequest != null, "chiede di nuovo"); m.Link.JoinRequest!.Reply(true);
        await Until(() => c.Link.IsConnected, "dentro");
    }

    [Fact]
    public async Task ChiRinuncia_TogLieLaDomanda_ENessunaRisposta_Scade()
    {
        using var m = new Pc("RUN", "ALFA").Start(0, o => o.JoinTimeout = TimeSpan.FromMilliseconds(600)); var c = new Pc("PC2", "").Start(m.Link.Port);
        await Until(() => m.Link.JoinRequest != null, "chiede");
        await Until(() => c.Link.Refused.Contains("nessuno ha risposto"), "scaduta"); Assert.False(c.Link.WaitsForOperator);
        await Until(() => m.Link.JoinRequest != null, "richiede da solo");
        c.Dispose();
        await Until(() => m.Link.JoinRequest == null, "tolta"); Assert.Empty(m.Trust.All);
    }

    [Fact]
    public async Task ParolaScrittaAMano_Entra_ESiRicorda_PoiUnaChiaveDiversaSiFerma()
    {
        using var m = new Pc("RUN", "ALFA").Start(); var c = new Pc("PC2", "ALFA").Start(m.Link.Port);
        await Until(() => c.Link.IsConnected, "entra senza chiedere"); Assert.Single(m.Trust.All); Assert.Single(c.Trust.All);
        c.Dispose();
        // un altro PC, con la parola giusta e il nome di PC2
        await Until(() => m.Link.Peers.Count == 1, "andato");
        using var x = new Pc("PC2", "ALFA").Start(m.Link.Port);
        await Until(() => m.Link.JoinRequest is { KeyChanged: true }, "si ferma"); await Task.Delay(200); Assert.False(x.Link.IsConnected);
        m.Link.JoinRequest!.Reply(true);   // era lui, reinstallato
        await Until(() => x.Link.IsConnected, "confermato");
        Assert.Equal(Convert.ToBase64String(x.Id!.PublicKey), Assert.Single(m.Trust.All).PublicKey);
    }

    [Fact]
    public async Task LaPrincipaleConUnaChiaveDiversa_FermaLaSecondaria()
    {
        var m = new Pc("RUN", "ALFA").Start(); using var c = new Pc("PC2", "ALFA").Start(m.Link.Port); int port = m.Link.Port;
        await Until(() => c.Link.IsConnected, "collegata"); m.Dispose();
        using var x = new Pc("RUN", "ALFA").Start(0, o => o.Port = port); x.Link.PublishAdd(Q(1, "K1A"));
        await Until(() => c.Link.MasterKeyAlarm == "RUN" && c.Link.WaitsForOperator, "ferma");
        Assert.Equal(0, c.Log.Count); Assert.Contains("chiave diversa", c.Link.Refused); Assert.Null(c.Link.DownSinceUtc);
        c.Link.AcceptMasterKey();
        await Until(() => c.Link.IsConnected && c.Log.Count == 1, "confermata"); Assert.Equal("", c.Link.MasterKeyAlarm);
    }

    [Fact]
    public async Task VersioniVecchie_ConLaParolaEntrano_SenzaLeggonoCheCosaFare()
    {
        using var m = new Pc("RUN", "ALFA").Start();
        using var old = new Pc("OLD", "ALFA") { Id = null }.Start(m.Link.Port);
        await Until(() => old.Link.IsConnected, "con la parola entra"); Assert.Empty(m.Trust.All);
        using var bare = new Pc("BARE", "") { Id = null }.Start(m.Link.Port);
        await Until(() => bare.Link.Refused.Contains("aggiorna YA-CONTEST su questo PC"), "testo leggibile"); Assert.Null(m.Link.JoinRequest);
        // e una secondaria nuova con una principale vecchia
        using var oldMaster = new Pc("RUNV", "ALFA") { Id = null }.Start(); using var c = new Pc("PC2", "ALFA").Start(oldMaster.Link.Port);
        await Until(() => c.Link.IsConnected, "principale vecchia"); Assert.Empty(c.Trust.All);
    }

    [Fact]
    public async Task ContestDiverso_NonArrivaNemmenoAllOperatore()
    {
        using var m = new Pc("RUN", "ALFA").Start(); using var c = new Pc("PC2", "").Start(m.Link.Port, o => o.ContestId = "CQWWSSB");
        await Until(() => c.Link.Refused.StartsWith("Contest diverso"), "contest"); Assert.Null(m.Link.JoinRequest);
    }

    // ------------------------------------------------------------------ pezzi
    [Fact]
    public void Abbinamento_ChiSiMetteInMezzo_HaUnCodiceDiverso_ENonLeggeLaParola()
    {
        PeerIdentity I() => PeerIdentity.Load(PeerIdentity.NewKey())!;
        using var m = new PeerPairing(I()); using var c = new PeerPairing(I()); using var evil = new PeerPairing(I());
        byte[] T(PeerPairing a, PeerPairing b) => PeerPairing.Transcript("PC2", "IC8TEM", "X", a.Eph, a.Nonce, a.PublicKey, b.Eph, b.Nonce, b.PublicKey);
        var t = T(m, c); var box = m.Seal("parola", c.Eph, t);
        Assert.Equal("parola", c.Open(box, m.Eph, t)); Assert.Null(evil.Open(box, m.Eph, t)); Assert.Null(c.Open(box, m.Eph, T(evil, c)));
        box[^1] ^= 1; Assert.Null(c.Open(box, m.Eph, t)); Assert.Null(c.Open(new byte[3], m.Eph, t));
        Assert.NotEqual(PeerPairing.Code(T(m, evil)), PeerPairing.Code(T(evil, c)));
        Assert.True(PeerPairing.Verify(false, c.PublicKey, t, c.Sign(false, t))); Assert.False(PeerPairing.Verify(true, c.PublicKey, t, c.Sign(false, t)));
        Assert.Null(PeerIdentity.Load("")); Assert.Null(PeerIdentity.Load("robaccia")); Assert.False(PeerIdentity.Verify(new byte[] { 1 }, t, t));
    }

    [Fact]
    public void Parola_Leggibile_EMaiNelRegistro()
    {
        var w = PeerWord.New(); Assert.Matches("^([A-HJ-NP-Z2-9]{4}-){3}[A-HJ-NP-Z2-9]{4}$", w); Assert.NotEqual(w, PeerWord.New());
        Assert.NotEqual(PeerWord.Group("a"), PeerWord.Group("b")); Assert.Equal("", PeerWord.Group("")); Assert.DoesNotContain(w, PeerWord.Group(w));
        var key = PeerIdentity.NewKey();
        var (sec, _) = DetailLog.FindPrivate(JsonSerializer.Serialize(new { MultiOpSecret = w, MultiOpKey = key })); Assert.Contains(w, sec); Assert.Contains(key, sec);
    }

    [Fact]
    public void Fiducia_ConosceLaChiave_AncheSeCambiaNome()
    {
        int saved = 0; var t = new PeerTrust(); t.Changed += () => saved++; byte[] a = { 1 }, b = { 2 };
        Assert.Equal(TrustCheck.New, t.Check("PC2", a)); t.Add("PC2", a, "IC8TEM"); t.Add("PC2", a, "IC8TEM"); Assert.Equal(1, saved);
        Assert.Equal(TrustCheck.Known, t.Check("ALTRO", a)); Assert.Equal(TrustCheck.Different, t.Check("pc2", b)); Assert.Equal(TrustCheck.Different, t.Check("PC2", null)); Assert.Equal(TrustCheck.New, t.Check("PC3", null));
        t.Add("RUN", a, ""); Assert.Equal("RUN IC8TEM", $"{t.All[0].Station} {t.All[0].Call}"); Assert.Equal(TrustCheck.Known, new PeerTrust(t.All).Check("X", a));
        t.Forget("run"); Assert.Empty(t.All); Assert.Equal(3, saved);
    }

    [Fact]
    public void Annuncio_StessaRete_AncheConLeVersioniVecchie()
    {
        DiscoveredMaster M(bool signed, string? group) => new("B", "X", "h", 1, "", signed, DateTime.UtcNow) { Group = group };
        Assert.True(M(true, PeerWord.Group("a")).SameNetwork("a")); Assert.False(M(true, PeerWord.Group("b")).SameNetwork("a")); Assert.False(M(true, PeerWord.Group("b")).SameNetwork(""));
        Assert.True(M(true, null).SameNetwork("a")); Assert.False(M(false, null).SameNetwork("a"));   // vecchia: dice solo se la parola c'è
    }
}
