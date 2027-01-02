// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Rete: stazioni viste in casa e paesi corretti, fra le postazioni.
using Avalonia.Controls;

namespace YaContest.App;

public sealed class MultiOpShareRows
{
    readonly Settings _s;
    public CheckBox Spots { get; }
    public CheckBox Notice { get; }

    public MultiOpShareRows(Settings s)
    {
        _s = s;
        Spots = new CheckBox { IsChecked = s.NetSpots, Content = "Scambia le stazioni segnate e sentite con le altre postazioni" };
        Notice = new CheckBox { IsChecked = s.NetCountryNotice, Content = "Avvisami quando un'altra postazione corregge un paese" };
    }

    public const string SpotsHelp = "Quelle lasciate senza chiamarle (segno «non chiamata») e quelle sentite dagli skimmer di ogni PC: nella band map c'è scritto da quale postazione vengono. Gli spot del cluster non passano: ogni PC ha il suo. Al cluster non va niente.";
    public const string NoticeHelp = "«… è di…» in multi-operatore vale per tutte le postazioni, solo in quel log. L'avviso in alto ha il pulsante Annulla, che annulla per tutti. Senza la spunta la correzione vale lo stesso.";

    public void Save() { _s.NetSpots = Spots.IsChecked == true; _s.NetCountryNotice = Notice.IsChecked == true; }
}
