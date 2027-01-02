// YA-CONTEST — GPL-3.0-or-later
// Le regole dei contest aggiornate da GitHub: pacchetto, firma, cartella dell'utente, regole scritte nel log. Chiavi usa e getta.
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using YaContest.Core.Update;

namespace YaContest.Tests;

public sealed class RulesUpdateTests : IDisposable
{
    readonly string _t = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ya-regole-" + Guid.NewGuid().ToString("N"))).FullName;
    readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256), _other = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    static readonly System.Version V1 = new(1, 0, 0);
    public void Dispose() { _key.Dispose(); _other.Dispose(); try { Directory.Delete(_t, true); } catch (IOException) { } }

    static string Repo([System.Runtime.CompilerServices.CallerFilePath] string f = "") => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(f)!, "..", ".."));
    static string Pem(ECDsa k) => "-----BEGIN PUBLIC KEY-----\n" + Convert.ToBase64String(k.ExportSubjectPublicKeyInfo()) + "\n-----END PUBLIC KEY-----\n";
    string Key => Pem(_key);

    /// <summary>Una cartella «data» piccola: log di stazione, CQ WW CW e un contest con un elenco.</summary>
    string Folder(string name, int number, Action<JsonObject>? cq = null, string list = "A,1\nB,2\n", string min = "0.9.12", Action<string>? more = null)
    {
        var d = Path.Combine(_t, name); Directory.CreateDirectory(Path.Combine(d, "contests")); Directory.CreateDirectory(Path.Combine(d, "lists"));
        File.WriteAllText(Path.Combine(d, "regole.json"), $"{{ \"number\": {number}, \"minProgram\": \"{min}\", \"date\": \"2027-01-12\" }}");
        File.Copy(Path.Combine(Repo(), "data", "contests", ContestDefinition.StationLogId + ".json"), Path.Combine(d, "contests", ContestDefinition.StationLogId + ".json"), true);
        var j = new JsonObject { ["id"] = "PROVA", ["name"] = "Contest di prova", ["bands"] = new JsonArray("20m"), ["modes"] = new JsonArray("CW") };
        cq?.Invoke(j);
        File.WriteAllText(Path.Combine(d, "contests", "PROVA.json"), j.ToJsonString());
        File.WriteAllText(Path.Combine(d, "contests", "ELENCO.json"), "{\"id\":\"ELENCO\",\"name\":\"Con elenco\",\"bands\":[\"20m\"],\"modes\":[\"CW\"],\"rcvd\":{\"default\":[{\"id\":\"prov\",\"list\":\"prove\"}]}}");
        File.WriteAllText(Path.Combine(d, "lists", "prove.csv"), list);
        more?.Invoke(d);
        return d;
    }

    RulesBundle Bundle(string dir, int? number = null, ECDsa? key = null)
    {
        var data = RulesData.FromFolder(dir); int n = number ?? data.Manifest.Number; var zip = data.ToZip();
        return Signed(n, zip, key);
    }

    RulesBundle Signed(int n, byte[] zip, ECDsa? key = null)
    {
        var sums = Encoding.UTF8.GetBytes($"{Convert.ToHexString(SHA256.HashData(zip)).ToLowerInvariant()}  {RulesBundle.ZipName(n)}\n");
        return new(n, zip, sums, UpdateSignature.Sign(sums, key ?? _key));
    }

    static string Why(Action a) => Assert.Throws<UpdateRefusedException>(a).Message;

    [Fact]
    public void Le_definizioni_del_programma_sono_pubblicabili()
    {
        var d = RulesData.FromFolder(Path.Combine(Repo(), "data"));
        Assert.Empty(d.Problems(System.Version.Parse(System.Text.RegularExpressions.Regex.Match(File.ReadAllText(Path.Combine(Repo(), "Directory.Build.props")), "<Version>(.*)</Version>").Groups[1].Value)));
        Assert.True(d.Contests.Count > 400);
        var b = Signed(d.Manifest.Number, d.ToZip());
        var back = b.Open(Key, V1);
        Assert.Equal(d.Contests, back.Contests); Assert.Equal(d.Lists, back.Lists);
        Assert.Empty(RulesData.Changed(d, back));
        Assert.Equal(d.ToZip(), d.ToZip());
        Assert.True(b.Zip.Length < 5_000_000);
        // un numero di versione del programma non c'è: nessuna versione lo scambia per un aggiornamento, e le firme restano separate
        Assert.Null(UpdateSignature.VersionIn(RulesBundle.ZipName(5)));
    }

    [Fact]
    public void Le_versioni_installate_non_prendono_un_pacchetto_di_regole_per_un_programma()
    {
        const string json = "[{\"tag_name\":\"regole-7\",\"draft\":false,\"prerelease\":true,\"html_url\":\"\",\"body\":\"\",\"assets\":[]},{\"tag_name\":\"v0.9.12\",\"draft\":false,\"prerelease\":false,\"html_url\":\"\",\"body\":\"\",\"assets\":[]}]";
        Assert.Equal(new System.Version(0, 9, 12), Updater.PickLatest(json)!.Version);
        Assert.Null(Updater.PickLatest("[{\"tag_name\":\"regole-7\",\"draft\":false,\"prerelease\":true,\"html_url\":\"\",\"body\":\"\",\"assets\":[]}]"));
    }

    [Fact]
    public void Un_pacchetto_che_non_va_si_rifiuta_e_dice_perche()
    {
        var ok = Bundle(Folder("a", 5));
        Assert.Equal(5, ok.Open(Key, V1).Manifest.Number);
        Assert.Equal("pacchetto 5 del 12/01/2027", ok.Open(Key, V1).Manifest.Title);
        Assert.Contains("manca la firma", Why(() => (ok with { Signature = "" }).Open(Key, V1)));
        Assert.Contains("non è valida", Why(() => Bundle(Folder("a", 5), key: _other).Open(Key, V1)));
        Assert.Equal(5, Bundle(Folder("a", 5), key: _other).Open(UpdateSignature.Join(Key, Pem(_other))!, V1).Manifest.Number);   // chiave di riserva
        var bad = ok.Zip.ToArray(); bad[^30] ^= 1;
        Assert.Contains("impronta", Why(() => (ok with { Zip = bad }).Open(Key, V1)));
        Assert.Contains("non è nell'elenco firmato", Why(() => (ok with { Number = 6 }).Open(Key, V1)));   // un pacchetto vecchio spacciato per nuovo
        Assert.Contains("c'è il numero 5", Why(() => Bundle(Folder("a", 5), 6).Open(Key, V1)));
        Assert.Contains("serve YA-CONTEST 2.0.0", Why(() => Bundle(Folder("b", 5, min: "2.0.0")).Open(Key, V1)));
        Assert.Contains("rovinato", Why(() => Signed(5, new byte[] { 1, 2, 3 }).Open(Key, V1)));
        Assert.Contains("nuovaRegola", Why(() => Bundle(Folder("c", 5, j => j["nuovaRegola"] = 3)).Open(Key, V1)));
        Assert.Contains("log di stazione", Why(() => Bundle(Folder("d", 5, more: d => File.Delete(Path.Combine(d, "contests", ContestDefinition.StationLogId + ".json")))).Open(Key, V1)));
        using var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, true)) { using (var w = new StreamWriter(z.CreateEntry("regole.json").Open())) w.Write("{\"number\":5,\"minProgram\":\"0.9.12\"}"); z.CreateEntry("contests/../../fuori.json"); }
        Assert.Contains("file inatteso", Why(() => Signed(5, ms.ToArray()).Open(Key, V1)));
    }

    [Fact]
    public void Campi_sconosciuti_anche_dentro()
    {
        Assert.Null(RulesData.UnknownKey("{\"id\":\"X\",\"name\":\"n\",\"BANDS\":[\"20m\"], /* nota */ \"rulesUrl\":null,}"));
        Assert.Equal("rcvd.default.nuovo", RulesData.UnknownKey("{\"id\":\"X\",\"name\":\"n\",\"rcvd\":{\"default\":[{\"id\":\"a\"},{\"id\":\"b\",\"nuovo\":1}]}}"));
    }

    [Fact]
    public void Dice_quali_contest_sono_cambiati_anche_per_un_elenco()
    {
        var a = RulesData.FromFolder(Folder("a", 1));
        Assert.Empty(RulesData.Changed(a, RulesData.FromFolder(Folder("b", 2, list: "A,1\r\nB,2\r\n"))));   // solo i fine riga
        Assert.Equal(new[] { "PROVA" }, RulesData.Changed(a, RulesData.FromFolder(Folder("c", 2, j => j["name"] = "Altro"))));
        Assert.Equal(new[] { "ELENCO" }, RulesData.Changed(a, RulesData.FromFolder(Folder("d", 2, list: "A,1\nB,3\n"))));
        Assert.Equal(new[] { "ELENCO", "NUOVO" }, RulesData.Changed(a, RulesData.FromFolder(Folder("e", 2, more: d =>
        {
            File.Delete(Path.Combine(d, "contests", "ELENCO.json"));
            File.WriteAllText(Path.Combine(d, "contests", "NUOVO.json"), "{\"id\":\"NUOVO\",\"name\":\"Nuovo\"}");
        }))));
    }

    [Fact]
    public void La_cartella_tiene_il_migliore_e_torna_a_quello_di_prima()
    {
        var dir = Path.Combine(_t, "regole"); var f = new RulesFolder(dir);
        Assert.Null(f.Best(Key, V1, 0));
        foreach (var n in new[] { 3, 4, 5 }) f.Install(Bundle(Folder("p" + n, n)));
        Assert.Equal(5, f.Best(Key, V1, 0)!.Manifest.Number);
        Assert.False(File.Exists(Path.Combine(dir, RulesBundle.ZipName(3)))); Assert.True(File.Exists(Path.Combine(dir, RulesBundle.ZipName(4))));
        Assert.Null(f.Best(Key, V1, 5)); Assert.Null(f.Best(null, V1, 0)); Assert.Null(f.Best(" ", V1, 0)); Assert.Null(f.Best(Pem(_other), V1, 0));
        var said = new List<string>();
        File.WriteAllText(Path.Combine(dir, RulesBundle.ZipName(5)), "rotto");
        Assert.Equal(4, f.Best(Key, V1, 0, said.Add)!.Manifest.Number); Assert.Contains("impronta", Assert.Single(said));
        File.Delete(Path.Combine(dir, RulesBundle.SigName(4)));
        Assert.Null(f.Best(Key, V1, 0));
    }

    [Fact]
    public void Le_definizioni_dell_utente_vincono_sempre()
    {
        var own = Directory.CreateDirectory(Path.Combine(_t, "mie")).FullName;
        File.WriteAllText(Path.Combine(own, "PROVA.json"), "{\"id\":\"PROVA\",\"name\":\"La mia\"}");
        File.WriteAllText(Path.Combine(own, "rotta.json"), "{");
        var pack = Bundle(Folder("n", 5, j => j["name"] = "Nuovo", "A,1\nC,9\n")).Open(Key, V1);
        var s = new RulesSource(Folder("a", 1), pack, own);
        Assert.True(s.Downloaded); Assert.Equal("La mia", s.Definitions.Single(d => d.Id == "PROVA").Name);
        Assert.Equal(0, s.RulesFor("PROVA")!.Number); Assert.Equal(new[] { "PROVA" }, s.Own);
        Assert.Contains("C", s.RulesFor("ELENCO")!.Lists["prove"]);
        Assert.NotNull(s.Lists());
        // un log cominciato con le regole di prima: la definizione dell'utente vince anche lì, e nel log non si scrive
        var log = Path.Combine(_t, "l.yalog"); File.WriteAllText(log, "{\"Op\":\"add\"}\n"); s.Program.RulesFor("PROVA")!.Write(log);
        var c = s.ForLog("PROVA", log)!; Assert.Equal("La mia", c.Def.Name); Assert.True(c.Written); Assert.False(c.Old);
        s.AddOwn(ContestDefinition.FromJson("{\"id\":\"ALTRA\",\"name\":\"Importata\"}"));
        Assert.Contains(s.Definitions, d => d.Id == "ALTRA"); Assert.Single(s.Definitions, d => d.Id == "PROVA");
        // un pacchetto non più nuovo delle regole del programma non si usa
        Assert.False(new RulesSource(Folder("v", 5), pack, own).Downloaded);
    }

    [Fact]
    public void Un_log_cominciato_tiene_le_sue_regole()
    {
        var program = Folder("a", 1); var pack = Bundle(Folder("n", 5, j => j["name"] = "Nuovo", "A,7\n")).Open(Key, V1);
        var before = new RulesSource(program, null, "-"); var after = new RulesSource(program, pack, "-"); var log = Path.Combine(_t, "l.yalog");

        // log che non c'è, o con la sola testata: le ultime
        Assert.Equal("Nuovo", after.ForLog("PROVA", log)!.Def.Name);
        File.WriteAllText(log, "{\"Op\":\"head\",\"C\":\"PROVA\"}\n");
        var c = after.ForLog("PROVA", log)!; Assert.Equal("Nuovo", c.Def.Name); Assert.False(c.Written); Assert.False(c.Old);

        // cominciato con una versione che non scriveva le regole: quelle del programma, non le scaricate
        File.AppendAllText(log, "{\"Op\":\"add\",\"Q\":null}\n");
        c = after.ForLog("PROVA", log)!; Assert.Equal("Contest di prova", c.Def.Name); Assert.False(c.Written); Assert.True(c.Old);

        // cominciato adesso col pacchetto 1, poi arriva il 5
        var stamp = new RulesStamp(before.ForLog("ELENCO", Path.Combine(_t, "nuovo"))!.Rules); File.WriteAllText(log, "{\"Op\":\"head\"}\n");
        stamp.Changed(log, 0); Assert.Null(LogRules.Read(log).Rules);
        File.AppendAllText(log, "{\"Op\":\"add\"}\n{\"Op\":\"upd\"");   // l'ultima riga troncata da un crash
        stamp.Changed(log, 1); stamp.Changed(log, 2);
        Assert.Single(File.ReadAllLines(log), l => l.Contains("\"rules\""));
        c = after.ForLog("ELENCO", log)!; Assert.True(c.Written); Assert.True(c.Old); Assert.Equal(1, c.Rules.Number); Assert.Equal("A,1\nB,2", c.Rules.Lists["prove"]);

        // «Usa quelle di adesso»
        after.RulesFor("ELENCO")!.Write(log);
        c = after.ForLog("ELENCO", log)!; Assert.False(c.Old); Assert.Equal(5, c.Rules.Number); Assert.Equal("A,7", c.Rules.Lists["prove"]);

        // svuotato: ricomincia con le ultime
        before.RulesFor("ELENCO")!.Write(log); File.AppendAllText(log, "{\"Op\":\"del\",\"Id\":1}\n");
        Assert.Equal(5, after.ForLog("ELENCO", log)!.Rules.Number);

        // un contest tolto dalle regole nuove: il log si apre lo stesso
        var less = new RulesSource(program, Bundle(Folder("m", 6, more: d => File.Delete(Path.Combine(d, "contests", "PROVA.json")))).Open(Key, V1), "-");
        File.WriteAllText(log, "{\"Op\":\"add\"}\n");
        Assert.DoesNotContain(less.Definitions, d => d.Id == "PROVA"); Assert.Equal("Contest di prova", less.ForLog("PROVA", log)!.Def.Name); Assert.Null(less.ForLog("MAI", log));
    }

    [Fact]
    public void La_riga_delle_regole_non_disturba_il_log()
    {
        var file = Path.Combine(_t, "x.yalog"); var def = RulesData.FromFolder(Folder("a", 1)).RulesFor("PROVA")!;
        var s = new ContestSession(def.Definition(), new StationInfo { Call = "IC8TEM" }, null, file);
        var stamp = new RulesStamp(def); s.Changed += () => stamp.Changed(file, s.Log.Count);
        foreach (var call in new[] { "DL1ABC", "F5XYZ" }) s.Add(new() { Call = call, Band = "20m", FreqKHz = 14025, TimeUtc = new DateTime(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc) });
        var (started, r) = LogRules.Read(file);
        Assert.True(started); Assert.Equal(def.Fingerprint, r!.Fingerprint);
        Assert.Equal(new[] { "DL1ABC", "F5XYZ" }, ContestSession.Peek(def.Definition(), file).Log.Select(q => q.Call));
    }

    // ------------------------------------------------------------------ multi-operatore
    [Fact]
    public async Task Due_PC_con_regole_diverse_lo_dicono_e_una_versione_vecchia_no()
    {
        PeerLink Link(string name, int port, string defs)
        {
            var log = new PeerLog(name);
            return new(new PeerLinkOptions { Station = name, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "PROVA", Instance = name, Defs = defs }, log);
        }
        async Task Until(Func<bool> f) { for (int i = 0; i < 500 && !f(); i++) await Task.Delay(10); Assert.True(f()); }
        foreach (var (mine, theirs, warn) in new[] { ("AA", "BB", true), ("AA", "AA", false), ("AA", "", false), ("", "BB", false) })
        {
            using var a = Link("A", 0, mine); var said = new System.Collections.Concurrent.ConcurrentQueue<string>(); a.StateChanged += said.Enqueue; a.Start();
            using var b = Link("B", a.Port, theirs); b.Start();
            await Until(() => b.IsConnected && b.StatusText.Contains("sincronizzato") && said.Any(s => s.StartsWith("B collegato")));
            Assert.Equal(warn, b.StatusText.Contains("regole del contest diverse")); Assert.Equal(warn ? "A" : "", b.OtherDefsAt);
            Assert.Equal(warn, said.Any(s => s.Contains("regole del contest diverse"))); Assert.Equal(warn ? "B" : "", a.OtherDefsAt);
        }
        Assert.Null(new PeerProtocol.Envelope { B = "{\"station\":\"B\"}" }.Body<PeerProtocol.HelloBody>()!.Defs);
    }

    // ------------------------------------------------------------------ GitHub
    sealed class Hub : HttpMessageHandler
    {
        public Dictionary<string, byte[]> Pages = new(); public List<string> Asked = new(); public Action<string>? On;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            var u = r.RequestUri!.ToString(); Asked.Add(u); On?.Invoke(u); ct.ThrowIfCancellationRequested();
            return Task.FromResult(Pages.TryGetValue(u, out var p) ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(p) } : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
        public void Tags(params string[] t) => Pages["https://api.prova/r/git/matching-refs/tags/regole-"] = Encoding.UTF8.GetBytes("[" + string.Join(",", t.Select(x => $"{{\"ref\":\"refs/tags/{x}\"}}")) + "]");
        public void Publish(RulesBundle b, bool sig = true)
        {
            var files = new List<(string, byte[])> { (RulesBundle.ZipName(b.Number), b.Zip), (RulesBundle.SumsName(b.Number), b.Sums) };
            if (sig) files.Add((RulesBundle.SigName(b.Number), Encoding.ASCII.GetBytes(b.Signature + "\r\n")));
            foreach (var (n, d) in files) Pages["https://file.prova/" + n] = d;
            Pages[$"https://api.prova/r/releases/tags/regole-{b.Number}"] = Encoding.UTF8.GetBytes($"{{\"tag_name\":\"regole-{b.Number}\",\"draft\":false,\"assets\":[{string.Join(",", files.Select(f => $"{{\"name\":\"{f.Item1}\",\"browser_download_url\":\"https://file.prova/{f.Item1}\"}}"))}]}}");
        }
    }

    Task<RulesBundle?> Update(Hub h, RulesFolder f, int have, string? key = null, CancellationToken ct = default) => RulesFeed.UpdateAsync(new HttpClient(h, false), "https://api.prova/r", f, key ?? Key, V1, have, ct);

    [Fact]
    public async Task Scarica_solo_quello_che_e_piu_nuovo_e_firmato()
    {
        var h = new Hub(); var f = new RulesFolder(Path.Combine(_t, "regole"));
        h.Tags("regole-4", "regole-10", "regole-9", "regole-vecchie", "regole-011"); h.Publish(Bundle(Folder("a", 9)));   // la 10 è stata ritirata: resta il tag
        Assert.Equal(9, (await Update(h, f, 1))!.Number); Assert.Equal(9, f.Best(Key, V1, 1)!.Manifest.Number);
        h.Asked.Clear(); h.Tags("regole-9"); Assert.Null(await Update(h, f, 9)); Assert.Single(h.Asked);   // niente di nuovo: una richiesta sola

        h.Tags("regole-12"); h.Publish(Bundle(Folder("b", 12), key: _other)); h.Asked.Clear();
        await Assert.ThrowsAsync<UpdateRefusedException>(() => Update(h, f, 9));
        Assert.DoesNotContain(h.Asked, u => u.EndsWith(".zip"));   // firma di un altro: lo zip non si scarica nemmeno
        h.Publish(Bundle(Folder("b", 12)), sig: false);
        await Assert.ThrowsAsync<UpdateRefusedException>(() => Update(h, f, 9));
        h.Publish(Bundle(Folder("c", 12, min: "3.0.0")));
        await Assert.ThrowsAsync<UpdateRefusedException>(() => Update(h, f, 9));
        Assert.Equal(9, f.Best(Key, V1, 1)!.Manifest.Number);   // restano quelle di prima

        h.Publish(Bundle(Folder("b", 12))); using var stop = new CancellationTokenSource();
        h.On = u => { if (u.EndsWith(".zip")) stop.Cancel(); };   // comincia la gara a metà
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Update(h, f, 9, ct: stop.Token));
        Assert.Equal(9, f.Best(Key, V1, 1)!.Manifest.Number);
        h.On = null; Assert.Equal(12, (await Update(h, f, 9))!.Number);
    }
}
