// YA-CONTEST — GPL-3.0-or-later
// Quello che la verifica guidata legge dai collegamenti già aperti: non ne apre, non ne chiude e non trasmette.
using YaContest.Radio;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>La radio adesso, così come la legge il CAT già collegato.</summary>
    public (bool Connected, string Error, double KHz, string Mode) RigNow =>
        _rig is { } r ? (r.Status == DeviceStatus.Connected, r.LastError ?? "", r.FreqKHz, r.RawMode) : (false, "", 0, "");

    public string RigNameNow => _s.RigType switch
    {
        "none" => "", "rigctld" => "rigctld " + _s.RigctldHost, "ip-trx-ctrl" => "Radio remota (IP-TRX-CTRL)", _ => RigName(_s.HamlibModel),
    };

    /// <summary>Stato del cluster («» = spento).</summary>
    public string ClusterStatusNow => _cluster?.LastStatus ?? "";
}
