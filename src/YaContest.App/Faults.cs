// YA-CONTEST — GPL-3.0-or-later
// Un errore imprevisto non chiude il programma: la trasmissione si ferma, l'errore si fa vedere e si continua.
// Tasti, mouse, timer, avvisi e async passano tutti dal dispatcher di Avalonia (11.2: provato anche coi tasti). Un errore in un filo a parte
// non si può fermare: lì resta il rilascio d'emergenza (Program.Emergency).
using Avalonia.Threading;
using YaContest.Core.Diag;

namespace YaContest.App;

static class Faults
{
    static readonly FaultBrake Brake = new();
    static MainWindow? _w;

    public static void Install() => Dispatcher.UIThread.UnhandledException += (_, e) => { if (Handle(e.Exception)) e.Handled = true; };

    /// <summary>Da quando il programma è avviato a quando si chiude: un errore preso prima o dopo lascerebbe una finestra a metà, o impossibile da chiudere.</summary>
    public static void Watch(MainWindow? w) => _w = w;

    /// <summary>Vero se l'errore è stato preso: il programma continua. Sul thread dell'interfaccia.</summary>
    public static bool Handle(Exception ex)
    {
        if (_w is not { } w) return false;
        bool first = Brake.IsNew(ex, DateTime.UtcNow, out int n);
        if (first || n is 10 or 100 or 1000) Diagnostics.Write(first ? "Errore imprevisto" : $"Errore imprevisto, {n} volte", ex);
        if (!first) return true;
        try { w.StopCqRepeat(); } catch { }
        try { w.Services?.AbortTx(); } catch { }
        try
        {
            new NoticeDialog("Errore imprevisto", "Errore imprevisto: la trasmissione è stata fermata, il programma continua.\n\n" + ErrorText.Of(ex.GetBaseException()) +
                "\n\nI dettagli sono nel registro degli errori: Aiuto › Apri cartella della diagnosi.",
                "Segnala un problema…", () => new ProblemWindow(w, ex).Show(w), false) { ShowActivated = false }.Show(w);   // si apre solo se lo premi: in gara si può fare dopo
        }
        catch { try { w.Toast("Errore imprevisto: " + ex.GetBaseException().Message); } catch { } }
        return true;
    }
}
