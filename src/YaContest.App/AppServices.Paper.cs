// YA-CONTEST — GPL-3.0-or-later
// «Modo carta» (MainWindow.Paper.cs) visto dai servizi: non si trasmette e non si manda in rete né punteggio né spot.
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Acceso o spento: il punteggio online si ferma o riprende.</summary>
    public void PaperChanged() => UpdateScoreXml();

    /// <summary>Vero col modo carta acceso: lo dice, e il messaggio sa perché non parte.</summary>
    bool PaperNoTx(TxAttempt? tx = null)
    {
        if (!_w.PaperOn) return false;
        _w.Toast(PaperMode.NoTx);
        tx?.Fail("il modo carta è acceso");
        return true;
    }
}
