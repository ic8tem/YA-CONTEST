// YA-CONTEST — GPL-3.0-or-later
// Un modulo VHF solo per profilo: due insieme si contendono la chat ON4KST, l'SDR e le impostazioni (l'ultimo che si chiude
// rimette le sue). Il blocco è un file tenuto aperto, come per il log: se il modulo cade lo libera il sistema.
using YaContest.Core.Data;

namespace YaContest.Vhf;

internal static class OneModule
{
    internal const string Text = "C'è già un modulo VHF aperto con queste impostazioni: usa quello. Se non lo vedi, cercalo fra le finestre aperte o chiudilo, poi riprova.";
    static LogLock? _mine;

    /// <summary>Vero se il modulo è già aperto in questo profilo. Se il blocco non si può creare (cartella protetta) si apre come sempre.</summary>
    public static bool AlreadyOpen(string dir)
    {
        if (_mine != null) return false;
        bool busy = false;
        for (int i = 0; i < 4 && _mine == null; i++)   // circa 2 secondi: quello di prima può essere ancora in chiusura
        {
            _mine = LogLock.TryTake(Path.Combine(dir, "modulo-vhf"), out busy);
            if (!busy) break;
        }
        return _mine == null && busy;
    }

    internal static void Release() { _mine?.Dispose(); _mine = null; }
}
