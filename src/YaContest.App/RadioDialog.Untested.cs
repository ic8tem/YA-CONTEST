// YA-CONTEST — GPL-3.0-or-later
// «Mai provato dal vivo» nelle linguette di Radio, keyer e audio: segue quello che si sceglie negli elenchi, prima ancora di premere OK.
using Avalonia.Controls;

namespace YaContest.App;

public sealed partial class RadioDialog
{
    void BuildUntested(Settings s, Control transverter, Control rotors)
    {
        static string Key(Dictionary<string, string> d, ComboBox c) => d.FirstOrDefault(kv => kv.Value == c.SelectedItem as string).Key ?? "";
        string Link() => Key(RigTypes, _rigType);
        // la marca e il modello della radio scelta; in rete conta il collegamento, non il modello di Hamlib
        string Rig() => Link() switch { "icom-lan" => "Icom", "kenwood-lan" => "Kenwood", "hamlib" or "rigctld" => _modelCb.SelectedItem as string ?? "", _ => "" };
        string Pan() { var p = Key(PanSources, _panSrc); return p == Settings.PanSourceRig ? Untested.PanRig(Rig()) : "pan-" + p; }
        string Amp() => Key(AmpAdapter.Types, _ampType);

        Untested.Attach(_rigType, s, () => Link() == "ip-trx-ctrl" ? "radio-ip-trx-ctrl" : null, _rigType);
        Untested.Attach(_lanAudio, s, () => Link() is "icom-lan" or "kenwood-lan" ? "radio-" + Link() : null, _rigType);
        Untested.Attach(_followMain, s, () => Link() == "icom-lan" || Rig().Contains("9700") ? "radio-ic9700-main" : null, _rigType, _modelCb);
        Untested.Attach(_txMax, s, () => Link() == "none" ? null : "radio-protezioni", _rigType);
        Untested.Attach(_cwPacing, s, () => Rig().Contains("Yaesu") ? "radio-yaesu-cw" : null, _rigType, _modelCb);
        Untested.Attach(transverter, s, () => "radio-transverter");
        Untested.Attach(_nrOn, s, () => "radio-rumore");
        Untested.Attach(_panSrc, s, Pan, _panSrc, _rigType, _modelCb);
        Untested.Attach(_ifTap, s, () => "pan-if-tap");
        Untested.Attach(_skimSc, s, () => "pan-skimmer-scopio");
        Untested.Attach(_ampType, s, () => "ampli-" + Amp(), _ampType);
        Untested.Attach(_ampPanel, s, () => Amp() == "spe" ? "ampli-spe-accensione" : null, _ampType);
        Untested.Attach(_so2rDev, s, () => "so2r-" + Key(So2rDevices, _so2rDev), _so2rDev);
        Untested.Attach(rotors, s, () => (s.Rotors ?? new()).Where(r => r.Enabled).Select(r => "rotore-" + r.Type).FirstOrDefault(i => Untested.List.Find(i) != null));
    }
}
