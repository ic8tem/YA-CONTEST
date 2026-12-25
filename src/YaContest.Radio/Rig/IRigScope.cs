// YA-CONTEST — GPL-3.0-or-later
// Lo scopio (spettro) di una radio, qualunque sia la strada con cui arriva: stesso flusso del CAT (Icom, Kenwood) o
// presa separata (Yaesu). Uno scopio che non funziona non deve disturbare né il CAT né il resto del programma.
using YaContest.Radio.Icom;

namespace YaContest.Radio.Rig;

public interface IRigScope : IDisposable
{
    /// <summary>Una riga dello scopio, livelli 0..255 (da un thread interno: non bloccare).</summary>
    event Action<IcomScopeLine>? Line;
    /// <summary>Stato in italiano, con il motivo se le righe non arrivano.</summary>
    string Status { get; }
    /// <summary>Quanti dB ci sono fra il livello 0 e il livello 255.</summary>
    double RangeDb { get; }
}
