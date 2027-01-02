// YA-CONTEST — GPL-3.0-or-later
// Voce composta col progressivo e registrazione guidata: che cosa si dice e quando non si trasmette, pulizia, salvataggio, procedura.
// Solo campioni generati: nessun microfono e nessun file audio del PC.
using Xunit;
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Radio.Audio;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

public class VoiceGuideTests
{
    const int Rate = 48000;

    // ------------------------------------------------------------------ che cosa dice il messaggio
    static VoicePlan Plan(Func<string, bool> has) => new(_ => "voce", has);
    static string Names(VoicePlan p) => string.Join(" ", p.Files.Select(f => f.Length == 0 ? "_" : Path.GetFileNameWithoutExtension(f)));
    static readonly VoiceSay Say = new("DL1ABC/P", "007", "JN70CN");

    [Theory]
    [InlineData("59.wav", "", false, "59")]
    [InlineData("59.wav", "", true, "59 d l 1 a b c stroke p")]
    [InlineData("", "", true, "d l 1 a b c stroke p")]
    [InlineData("59.wav", "{NR}", false, "59 0 0 7")]
    [InlineData("59.wav", "{nr} {LOG}", false, "59 0 0 7")]
    [InlineData("59.wav", "{NR} {LOC}", false, "59 0 0 7 j n 7 0 c n")]
    [InlineData("59.wav", "{NR}", true, "59 d l 1 a b c stroke p 0 0 7")]
    [InlineData("59.wav", "{CALL} {FILE} {NR}", true, "d l 1 a b c stroke p 59 0 0 7")]
    [InlineData("qsl.wav", "{NR} {FILE}", false, "0 0 7 qsl")]
    [InlineData("59.wav", "{CALL} promemoria", false, "59")]                 // senza {NR} il testo è solo un promemoria, come prima
    public void Ordine_dei_pezzi(string wav, string text, bool composed, string want)
    {
        var p = Plan(_ => true);
        p.Message(wav, text, composed, Say, number: true);
        Assert.Equal(want, Names(p)); Assert.Equal("", p.Why("F2"));
    }

    [Fact]
    public void Escluso_il_messaggio_e_quello_di_prima()
    {
        var p = Plan(_ => true);
        p.Message("59.wav", "{NR} {LOC}", true, Say, number: false);
        Assert.Equal("59 d l 1 a b c stroke p", Names(p)); Assert.False(p.Soft);
    }

    [Fact]
    public void Se_manca_un_pezzo_non_si_trasmette_a_meta()
    {
        var p = Plan(f => !f.EndsWith("7.wav"));
        p.Message("59.wav", "{NR} {LOC}", false, Say, true);
        Assert.Equal("manca la registrazione di 7", p.Why("F2"));            // una volta sola, anche se serve due volte

        p = Plan(f => f is "59.wav");
        p.Message("59.wav", "{NR}", false, Say, true);
        Assert.Equal("mancano le registrazioni di 0, 7", p.Why("F2"));

        p = Plan(f => f != "59.wav");                                         // il numero senza il rapporto
        p.Message("59.wav", "{NR}", false, Say, true);
        Assert.Equal("manca la registrazione di 59.wav", p.Why("F2"));

        p = Plan(f => !f.EndsWith("stroke.wav"));                             // mezzo nominativo
        p.Message("", "", true, Say, true);
        Assert.Equal("manca la registrazione di /", p.Why("F5"));
    }

    [Fact]
    public void Chi_non_ha_mai_registrato_le_lettere_sente_il_file_come_prima()
    {
        var p = Plan(f => f == "cq.wav");
        p.Message("cq.wav", "", true, Say, true);
        Assert.Equal("cq", Names(p)); Assert.Equal("", p.Why("F2"));
        p = Plan(_ => false);
        p.Message("", "", true, Say, true);
        Assert.Equal(VoicePlan.NoFile("F5"), p.Why("F5"));
    }

    [Fact]
    public void Senza_un_numero_da_dire_non_parte()
    {
        var p = Plan(_ => true);
        p.Message("59.wav", "{NR}", false, Say with { Number = "" }, true);
        Assert.Contains("progressivo", p.Why("F2"));
    }

    [Fact]
    public void Lettera_per_lettera_con_le_pause()
    {
        var p = Plan(_ => true); p.Spell("qtc 3/10 ik2?");
        Assert.Equal("q t c _ 3 stroke 1 0 _ i k 2", Names(p));
    }

    [Theory]
    [InlineData(7, true, "007")]
    [InlineData(7, false, "7")]
    [InlineData(123, true, "123")]
    [InlineData(1204, true, "1204")]
    [InlineData(0, true, "")]
    public void Numero_con_o_senza_zeri(int nr, bool zeros, string want) => Assert.Equal(want, SpokenNumber.Text(nr, zeros));

    [Theory]
    [InlineData("", "{NR}")]
    [InlineData("scambio", "scambio {NR}")]
    [InlineData("{LOG}", "{LOG} {NR}")]
    public void Casella_numero(string before, string after)
    {
        Assert.Equal(after, SpokenNumber.Set(before, true)); Assert.Equal(after, SpokenNumber.Set(after, true));
        Assert.Equal(before, SpokenNumber.Set(after, false)); Assert.True(SpokenNumber.Has(after)); Assert.False(SpokenNumber.Has(before));
        Assert.Equal(MacroActions.HasLog(before), MacroActions.HasLog(after));
    }

    [Fact]
    public void Il_numero_si_dice_solo_dove_si_manda()
    {
        static ScoringEngine E(string id) => new(SimWorld.Instance.Defs.First(d => d.File == id).Def, new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28 }, SimWorld.Instance.Cty);
        Assert.False(SpokenNumber.InExchange(E("CQWWSSB"), Mode.SSB));
        var serial = SimWorld.Instance.Defs.First(d => d.Def.Sent.Count > 0 && d.Def.Sent.Values.All(l => l.Contains("serial"))).File;
        Assert.True(SpokenNumber.InExchange(E(serial), Mode.SSB));
    }

    [Theory]
    [InlineData("", false, false, 0, MacroProblem.None)]
    [InlineData("{NR}", false, true, 10, MacroProblem.None)]
    [InlineData("{NR}", false, true, 9, MacroProblem.LettersMissing)]
    [InlineData("{NR}", false, false, 37, MacroProblem.NumberNotSent)]
    [InlineData("{NR} {LOC}", false, true, 10, MacroProblem.LettersMissing)]
    [InlineData("", true, false, 0, MacroProblem.None)]                       // mai registrate: suona solo il file
    [InlineData("", true, false, 5, MacroProblem.LettersMissing)]
    [InlineData("{NR} {LOC}", true, true, 37, MacroProblem.None)]
    public void Controlla_i_messaggi(string text, bool composed, bool number, int have, MacroProblem want)
    {
        const string digitsFirst = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ/";
        Assert.Equal(want, MacroCheck.Spoken(text, composed, number, c => digitsFirst.IndexOf(c) < have));
    }

    // ------------------------------------------------------------------ pulizia
    /// <summary>«Parola» finta: armoniche di 140 Hz con un inviluppo, dentro il silenzio con un po' di fruscio.</summary>
    static float[] Take(double amp, double before = 0.5, double word = 0.4, double after = 0.5, double noise = 0.0005, double dc = 0)
    {
        var r = new Random(7); int a = (int)(before * Rate), w = (int)(word * Rate), n = a + w + (int)(after * Rate);
        var x = new float[n];
        for (int i = 0; i < n; i++)
        {
            double v = dc + noise * (r.NextDouble() * 2 - 1);
            if (i >= a && i < a + w)
            {
                double t = (i - a) / (double)Rate, env = Math.Min(1, Math.Min(i - a, a + w - i) / (0.01 * Rate));
                for (int h = 1; h <= 8; h++) v += amp * env / h / 2 * Math.Sin(2 * Math.PI * 140 * h * t + h);
            }
            x[i] = (float)v;
        }
        return x;
    }
    static void Click(float[] x, double at) { for (int i = 0; i < Rate / 100; i++) x[(int)(at * Rate) + i] += (float)(0.5 * Math.Exp(-i / 60.0) * (i % 2 == 0 ? 1 : -1)); }

    [Fact]
    public void Taglia_i_silenzi_e_lascia_un_margine()
    {
        var t = VoiceCleaner.Make(Take(0.3), Rate, true);
        Assert.Equal(TakeProblem.None, t.Problem);
        Assert.InRange(t.Clean.Length / (double)Rate, 0.45, 0.58);            // 0,4 s di voce, 40 + 80 ms di margine
        Assert.Equal(1.4, t.Raw.Length / (double)Rate, 2);                    // l'originale resta intero
    }

    [Fact]
    public void Volume_uguale_fra_una_forte_e_una_debole()
    {
        var a = VoiceCleaner.Make(Take(0.5), Rate, true); var b = VoiceCleaner.Make(Take(0.05), Rate, true);
        Assert.InRange(VoiceCleaner.LevelDb(a.Clean, Rate) - VoiceCleaner.LevelDb(b.Clean, Rate), -1, 1);
        Assert.InRange(VoiceCleaner.LevelDb(a.Clean, Rate), VoiceCleaner.TargetDb - 2, VoiceCleaner.TargetDb + 1);
        Assert.True(a.Clean.Max(v => Math.Abs(v)) <= VoiceCleaner.MaxPeak + 1e-4);
    }

    [Fact]
    public void Niente_schiocchi_dove_si_uniscono()
    {
        var c = VoiceCleaner.Make(Take(0.3, dc: 0.1), Rate, true).Clean;      // anche con la continua di una scheda economica
        Assert.Equal(0.0, c[0], 4); Assert.Equal(0.0, c[^1], 4);
        Assert.True(Math.Abs(c[48]) < 0.01 && Math.Abs(c[^48]) < 0.01);
        Assert.InRange(c.Average(v => (double)v), -0.005, 0.005);
        var s = VoiceCleaner.Soften(Enumerable.Repeat(0.5f, 4800).ToArray(), Rate);   // file fatto altrove, tagliato a metà dell'onda
        Assert.Equal(0.0, s[0], 4); Assert.Equal(0.0, s[^1], 4); Assert.Equal(0.5f, s[2400]);
    }

    [Fact]
    public void Il_clic_del_mouse_non_e_voce()
    {
        var x = Take(0.3, before: 0.6, after: 0.6); Click(x, 0.1); Click(x, 1.5);
        Assert.InRange(VoiceCleaner.Make(x, Rate, true).Clean.Length / (double)Rate, 0.45, 0.6);
    }

    [Fact]
    public void Una_consonante_staccata_in_fondo_resta()
    {
        var x = Take(0.3, after: 0.6);                                        // la «t» di eight: 70 ms di silenzio, poi un colpo breve
        var r = new Random(3); int at = (int)((0.5 + 0.4 + 0.07) * Rate);
        for (int i = 0; i < Rate * 30 / 1000; i++) x[at + i] += (float)(0.1 * (r.NextDouble() * 2 - 1));
        Assert.True(VoiceCleaner.Make(x, Rate, true).Clean.Length / (double)Rate > 0.58);
    }

    [Fact]
    public void Giudizi()
    {
        Assert.Equal(TakeProblem.Empty, VoiceCleaner.Make(new float[Rate], Rate, true).Problem);
        Assert.Equal(TakeProblem.Empty, VoiceCleaner.Make(Take(0, noise: 0.05), Rate, true).Problem);
        Assert.Equal(TakeProblem.Empty, VoiceCleaner.Make(Array.Empty<float>(), Rate, true).Problem);
        Assert.Equal(TakeProblem.TooLow, VoiceCleaner.Make(Take(0.015, noise: 0.0001), Rate, true).Problem);
        Assert.Equal(TakeProblem.Cut, VoiceCleaner.Make(Take(0.3, before: 0), Rate, true).Problem);
        Assert.Equal(TakeProblem.Clipped, VoiceCleaner.Make(Take(3).Select(v => Math.Clamp(v, -1f, 1f)).ToArray(), Rate, true).Problem);
        Assert.Equal(TakeProblem.TooLong, VoiceCleaner.Make(Take(0.3, word: 2.5), Rate, true).Problem);
        Assert.Equal(TakeProblem.None, VoiceCleaner.Make(Take(0.3, word: 2.5), Rate, false).Problem);
        Assert.False(VoiceCleaner.Make(new float[Rate], Rate, true).Usable);
        foreach (TakeProblem p in Enum.GetValues(typeof(TakeProblem))) Assert.NotEmpty(new VoiceTake(new float[1], new float[1], Rate, p).Advice);
    }

    [Fact]
    public void La_riduzione_del_rumore_non_sposta_e_non_accorcia()
    {
        foreach (int n in new[] { 1, 479, 48000, 50001 }) Assert.Equal(n, Denoiser.Clean(new float[n], 90).Length);
        var x = Take(0.3); var y = Denoiser.Clean(x, 0);                      // miscela 0 = l'originale: si vede solo il ritardo
        for (int i = Rate / 2; i < Rate; i += 97) Assert.InRange(y[i] - x[i], -0.002f, 0.002f);
        Assert.Equal(TakeProblem.Empty, VoiceCleaner.Make(new float[Rate], Rate, true, v => Denoiser.Clean(v, 90)).Problem);
    }

    [Theory]
    [InlineData(0.0, "silenzio")]
    [InlineData(0.01, "basso")]
    [InlineData(0.3, "va bene")]
    [InlineData(0.99, "troppo alto")]
    public void Indicatore_del_microfono(double peak, string say) => Assert.Equal(say, VoiceCleaner.MicLevel(peak).Say);

    // ------------------------------------------------------------------ salvataggio e procedura
    [Fact]
    public void Si_salva_senza_perdere_gli_originali()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-voce-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(dir); var f = Path.Combine(dir, "a.wav"); File.WriteAllText(f, "file di prima");
            var t = VoiceCleaner.Make(Take(0.3), Rate, true); var now = new DateTime(2027, 1, 2, 10, 0, 0);
            VoiceStore.Save(f, t, now); VoiceStore.Save(f, t, now);           // rifatta nello stesso secondo
            Assert.Equal(44 + t.Clean.Length * 2, new FileInfo(f).Length);
            Assert.Equal(new[] { f }, Directory.GetFiles(dir));               // niente file a metà
            var old = Path.Combine(dir, VoiceStore.Originals);
            Assert.Equal(4, Directory.GetFiles(old).Length);
            Assert.Equal("file di prima", File.ReadAllText(Path.Combine(old, "a_prima_20270102_100000.wav")));
            Assert.Equal(44 + t.Raw.Length * 2, new FileInfo(Path.Combine(old, "a_20270102_100000.wav")).Length);
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    [Fact]
    public void I_nomi_sono_quelli_di_chi_ha_gia_i_37_file()
    {
        Assert.Equal(37, VoiceLetters.All.Distinct().Count());
        Assert.Equal("a.wav", VoiceLetters.FileName('A')); Assert.Equal("0.wav", VoiceLetters.FileName('0')); Assert.Equal("stroke.wav", VoiceLetters.FileName('/'));
    }

    [Fact]
    public void Procedura_avanti_salta_e_riprende()
    {
        var done = new HashSet<string> { "A", "C" };
        VoiceGuide G(string at = "") => new(k => $"msg {k}", i => done.Contains(i.Id), at);
        var g = G();
        Assert.Equal(37 + 12 + 12, g.Items.Count); Assert.Equal("B", g.Current.Id); Assert.Equal("Bravo", g.Current.Say); Assert.Equal(2, g.DoneCount);
        Assert.True(g.Next(missing: true)); Assert.Equal("D", g.Current.Id);  // B saltata, C c'è già
        g.Go(0); Assert.True(g.Next(false)); Assert.Equal("B", g.Current.Id);
        Assert.Equal("K", G("K").Current.Id);                                 // chiusa a metà
        Assert.Equal("B", G("non esiste").Current.Id);
        g = G("F12"); Assert.False(g.Current.Letter); Assert.Equal("msg F12", g.Current.Say); Assert.False(g.Current.Sp);
        Assert.True(g.Next(true)); Assert.Equal(("SP.F1", "Messaggio S&P F1", "msg SP.F1"), (g.Current.Id, g.Current.Title, g.Current.Say)); Assert.True(g.Current.Sp); Assert.False(g.Current.Letter);
        g = G("SP.F12"); Assert.False(g.Next(true)); Assert.Equal("SP.F12", g.Current.Id);
        foreach (var i in g.Items) done.Add(i.Id);
        Assert.Equal("A", G().Current.Id);                                    // tutte fatte: si possono rifare dall'inizio
        Assert.Equal("Barra «/»", g.Items[36].Title); Assert.Equal("stroke", g.Items[36].Say);
    }

    [Fact]
    public void Mai_mentre_si_trasmette()
    {
        Assert.Equal("", VoiceGuide.Blocked(false, false));
        Assert.NotEmpty(VoiceGuide.Blocked(true, false)); Assert.NotEmpty(VoiceGuide.Blocked(false, true));
    }
}
