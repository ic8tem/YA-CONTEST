// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore nella finestra principale: riquadro «TX VIETATO».
using YaContest.Core.MultiOp;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TxBanBanner _txBan = new();

    public void ShowTxBan(TxBan? ban) => _txBan.Ban = ban;
}
