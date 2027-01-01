// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore nella finestra principale: riquadro «TX VIETATO».
using YaContest.Core.MultiOp;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TxBanBanner _txBan = new();

    public void ShowTxBan(TxBan? ban) => _txBan.Ban = ban;

    /// <summary>Un operatore, due PC: l'altra radio deve mandare un messaggio di QSO, il CQ di questa si ferma (anche quello automatico).</summary>
    public void CqPreempted(string other)
    {
        StopCqLoop();
        Toast($"CQ fermato: l'altra radio ({other}) manda il messaggio di un QSO. F1 per riprendere");
    }
}
