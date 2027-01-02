// YA-CONTEST — GPL-3.0-or-later
// Un interruttore cambiato in «Collegamenti a internet» vale subito, senza toccare la radio e la rete fra postazioni. Gli altri (versione,
// regole, banche dati, ora, vento) si rileggono da soli a ogni giro.
namespace YaContest.App;

public sealed partial class AppServices
{
    public void InternetChanged(string key)
    {
        if (_netOff) return;   // ripartono aprendo un altro log
        switch (key)
        {
            case "ClusterAutoConnect":
                Safe(() => _cluster?.Dispose()); _cluster = null; StartCluster(); break;
            case "ClubLogEnabled" or "QrzLookup" or "QrzLogbookUpload":
                // i QSO ancora da mandare restano in coda
                Safe(() => _clCts?.Cancel()); _clCts = null; _clublog = null;
                Safe(() => _qrz?.Dispose()); _qrz = null; _qrzLog = null;
                StartClubLog(); StartQrz(); break;
        }
    }
}
