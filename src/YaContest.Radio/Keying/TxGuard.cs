// YA-CONTEST — GPL-3.0-or-later
// Il guardiano: un secondo processo piccolo (lo stesso eseguibile, avviato con --guardiano) che toglie la trasmissione se YA-CONTEST cade,
// viene chiuso a forza o si blocca tutto. Ascolta il programma dal suo ingresso, una riga per volta:
//   {…}  gli apparati da cui togliere la trasmissione (GuardTarget, JSON)      1  sto trasmettendo (ripetuto ogni secondo)      0  in ricezione
// Ingresso chiuso = il programma non c'è più: se l'ultima riga era «1» si rilascia subito, se no si esce e basta. «1» e poi 5 secondi di
// silenzio = il programma è bloccato: si rilascia, e si smette appena dà di nuovo segni di vita. Una trasmissione regolare non si tocca mai.
using System.Collections.Concurrent;
using System.Text.Json;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Radio.Keying;

/// <summary>Un apparato da riportare in ricezione. <paramref name="Kind"/>: hamlib, icom-lan, kenwood-lan, rigctld, winkeyer, tci, linea.</summary>
/// <param name="Name">Porta seriale, oppure indirizzo in rete.</param><param name="Shared">La porta passa dal ponte interno, come nel programma.</param>
public sealed record GuardTarget(string Kind, string Name, int Number = 0, int Model = 0, string Lib = "", bool Shared = true, string User = "", string Password = "", bool Admin = false)
{
    public override string ToString() => $"{Kind} {Name}";   // mai la password nel registro
}

public static class TxGuard
{
    public const string Arg = "--guardiano";
    /// <summary>Silenzio del programma, mentre trasmette, oltre il quale si toglie la trasmissione (scelta dell'utente).</summary>
    public const int SilenceMs = 5000;
    /// <summary>Dopo questo tempo senza riuscirci si rinuncia (radio spenta, porta presa dal programma riaperto).</summary>
    public const int GiveUpMs = 60_000;

    public static string Line(IEnumerable<GuardTarget> targets) => JsonSerializer.Serialize(targets.ToArray());

    /// <summary>Gira finché il programma è aperto. Il silenzio si conta a passi corti: un PC che ha dormito (un passo lunghissimo) non è un programma bloccato.</summary>
    /// <param name="release">Riporta in ricezione un apparato; un errore = non riuscito, si riprova.</param>
    public static int Run(TextReader input, Action<GuardTarget> release, Action<string>? log = null, int silenceMs = SilenceMs, int giveUpMs = GiveUpMs, int retryMs = 500)
    {
        using var lines = new BlockingCollection<string?>();
        new Thread(() =>
        {
            try { while (input.ReadLine() is { } l) lines.Add(l); } catch { }
            try { lines.Add(null); } catch { }
        }) { IsBackground = true, Name = "Guardiano: ascolto" }.Start();

        var targets = Array.Empty<GuardTarget>();
        bool onAir = false; int silent = 0, step = Math.Max(1, Math.Min(250, silenceMs / 20));
        CancellationTokenSource? acting = null; Task work = Task.CompletedTask;
        void Act(string why) { log?.Invoke(why); acting = new CancellationTokenSource(); work = ReleaseAll(targets, release, log, giveUpMs, retryMs, acting.Token); }
        while (true)
        {
            long from = Environment.TickCount64;
            if (!lines.TryTake(out var l, onAir ? step : Timeout.Infinite))
            {
                silent += (int)Math.Min(Environment.TickCount64 - from, step * 4);
                if (silent >= silenceMs && acting == null) Act("il programma non risponde e stava trasmettendo");
                continue;
            }
            if (l == null)
            {
                if (!onAir) return 0;
                // anche se si era già provato: la porta, col programma bloccato, era sua
                acting?.Cancel();
                Act("il programma è caduto o è stato chiuso a forza mentre trasmetteva");
                try { work.Wait(); } catch { }
                return 1;
            }
            silent = 0;
            if (l.StartsWith('[')) { try { targets = JsonSerializer.Deserialize<GuardTarget[]>(l) ?? targets; } catch (JsonException) { } continue; }
            onAir = l == "1";
            if (acting != null) { acting.Cancel(); acting = null; log?.Invoke("il programma risponde di nuovo"); }
        }
    }

    static Task ReleaseAll(GuardTarget[] targets, Action<GuardTarget> release, Action<string>? log, int giveUpMs, int retryMs, CancellationToken stop) =>
        Task.WhenAll(targets.Select(t => Task.Run(async () =>
        {
            string last = "";
            for (long end = Environment.TickCount64 + giveUpMs; !stop.IsCancellationRequested;)
            {
                try { release(t); log?.Invoke($"{t}: ricezione"); return; }
                catch (Exception ex) { var m = ex.GetBaseException().Message; if (m != last) log?.Invoke($"{t}: {last = m}"); }
                if (Environment.TickCount64 >= end) { log?.Invoke($"{t}: rinuncio"); return; }
                try { await Task.Delay(retryMs, stop).ConfigureAwait(false); } catch (OperationCanceledException) { }
            }
        })));

    // ------------------------------------------------------------------ il rilascio vero

    /// <summary>Apre l'apparato per conto suo, lo riporta in ricezione e lo lascia. Una porta ancora in mano al programma dà errore: si riprova.</summary>
    /// <param name="open">Apertura della porta seriale (le prove ne danno una finta).</param>
    public static void Release(GuardTarget t, Func<string, SerialSettings, IPortTransport>? open = null)
    {
        open ??= (n, s) => new SerialPortTransport(n, s);
        switch (t.Kind)
        {
            case "linea":   // PTT, tasto o FSK su DTR/RTS: aprendo la porta le linee tornano basse
                using (var p = open(t.Name, new SerialSettings())) { p.Open(); p.Dtr = false; p.Rts = false; }
                break;
            case "winkeyer":   // tasto su, buffer vuoto, fine del collegamento
                using (var p = open(t.Name, new SerialSettings(1200, StopBits: System.IO.Ports.StopBits.Two)))
                {
                    p.Open(); p.Dtr = true; Thread.Sleep(50);
                    var b = new byte[] { 0x0B, 0x00, 0x0A, 0x00, 0x03 };
                    p.Write(b, 0, b.Length); Thread.Sleep(150);
                }
                break;
            case "tci":
                using (var tci = Audio.TciAudio.ConnectAsync(t.Name).GetAwaiter().GetResult()) { tci.PttAsync(false).GetAwaiter().GetResult(); Thread.Sleep(200); }
                break;
            default:
                SharedPort? port = null; IRig? rig = null;
                try
                {
                    if (t.Kind != "rigctld" && !HamlibNative.IsLoaded && !HamlibNative.Load(t.Lib.Length > 0 ? t.Lib : null)) throw new IOException("Hamlib non trovata: " + HamlibNative.Error);
                    port = t.Kind switch
                    {
                        "hamlib" when t.Shared => new SharedPort(open(t.Name, new SerialSettings(t.Number))),
                        "icom-lan" => new SharedPort(new Icom.IcomLanTransport(new Icom.IcomLanSettings { Host = t.Name, ControlPort = t.Number, User = t.User, Password = t.Password, EnableAudio = false })),
                        "kenwood-lan" => new SharedPort(new Kenwood.KenwoodLanTransport(new Kenwood.KenwoodLanSettings { Host = t.Name, Port = t.Number, User = t.User, Password = t.Password, IsAdmin = t.Admin, Model = t.Model == Kenwood.KenwoodLanTransport.HamlibModelTs990S ? Kenwood.KenwoodLanModel.Ts990 : Kenwood.KenwoodLanModel.Ts890 })),
                        _ => null,
                    };
                    rig = t.Kind == "rigctld" ? new RigctldRig(t.Name, t.Number)
                        : new HamlibRig(new HamlibRigOptions { Model = t.Model, SharedPort = port, Pathname = port == null ? t.Name : "", Baud = port == null ? t.Number : 0, PollSplitAndRit = false });
                    Receive(rig);
                }
                finally { try { rig?.Dispose(); } catch { } try { port?.Dispose(); } catch { } }
                break;
        }
    }

    /// <summary>PTT via CAT aperto, e fermo anche il testo CW che la radio ha ancora in memoria.</summary>
    public static void Receive(IRig rig)
    {
        if (!rig.ConnectAsync().Wait(15_000)) throw new IOException("la radio non risponde");
        try { if (rig.CanSendMorse) rig.StopMorseAsync().Wait(3000); } catch { }   // non tutte sanno farlo
        try { if (!rig.SetPttAsync(false).Wait(5000) || rig.Status != DeviceStatus.Connected) throw new IOException("la radio non risponde"); }
        catch (Exception ex) when (PttController.SaidNo(ex.GetBaseException())) { }   // radio senza PTT via CAT: qui non c'è niente da togliere
    }
}
