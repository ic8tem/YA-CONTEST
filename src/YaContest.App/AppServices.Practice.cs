// YA-CONTEST — GPL-3.0-or-later
// Log di prova: finché è aperto i servizi di rete sono fermi; aprendo un altro log ripartono da soli. Radio, rotori e collegamento
// locale col modulo VHF restano: si leggono e si muovono, ma non trasmettono.
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class AppServices
{
    bool _netOff;   // rete ferma per il log di prova

    string NoCluster => PracticeLog.Silent ? PracticeLog.WhyNotSent : "Cluster non collegato";

    /// <summary>Vero (e lo dice) se è aperto il log di prova: niente esportazioni e niente invii.</summary>
    bool PracticeRefused() => _w.PracticeRefused();

    /// <summary>Il log aperto è cambiato: la rete si ferma entrando nel log di prova e riparte uscendone.</summary>
    void PracticeNetwork()
    {
        if (PracticeLog.Silent == _netOff) return;
        if (_netOff) { StartNetwork(); return; }
        _netOff = true;
        AbortTx();   // un messaggio partito nel log di prima
        StopLink();
        Safe(() => _cluster?.Dispose()); _cluster = null;
        Safe(() => _n1mm?.Dispose()); _n1mm = null;
        Safe(() => _router?.Dispose()); _router = null;
        Safe(() => _wsjtx?.Dispose()); _wsjtx = null;
        Safe(() => _upload?.Dispose()); _upload = null;
        // i QSO di gara ancora da mandare restano in coda
        Safe(() => _clCts?.Cancel()); _clCts = null; _clublog = null;
        Safe(() => _qrz?.Dispose()); _qrz = null; _qrzLog = null;
    }
}
