// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Rete: linea fra le postazioni, cifrata e da case diverse.
using Avalonia.Controls;

namespace YaContest.App;

public sealed class MultiOpLineRows
{
    readonly Settings _s;
    public CheckBox CipherOnly { get; }
    public CheckBox Internet { get; }
    public NumericUpDown Port { get; }
    public CheckBox Alone { get; }
    public CheckBox Show { get; }

    public MultiOpLineRows(Settings s, NumericUpDown port)
    {
        _s = s; Port = port;
        CipherOnly = new CheckBox { IsChecked = s.MultiOpCipherOnly, Content = "Solo cifrato, anche in rete locale" };
        Internet = new CheckBox { IsChecked = s.MultiOpInternet, Content = "Accetta postazioni da internet (solo sulla principale)" };
        Alone = new CheckBox { IsChecked = s.MultiOpFarAlone, Content = "Da un'altra casa, a linea caduta trasmetti lo stesso" };
        Show = new CheckBox { IsChecked = s.NetLineShow, Content = "Mostra «cifrata / NON cifrata» e il ritardo" };
    }

    public const string CipherHelp = "I PC con questa versione si collegano sempre cifrati. Con la spunta quelli con una versione più vecchia, che non sa farlo, restano fuori.";
    public const string InternetHelp = "Spento di serie. Entrano solo collegamenti cifrati di PC di fiducia; uno nuovo entra quando premi «Fai entrare un PC nuovo» nella finestra delle postazioni e confrontate il codice a voce.";
    public const string PortHelp = "È la sola porta da aprire sul router (TCP), verso questo PC: YA-CONTEST non la apre da solo. Nelle altre case va scritta in «Porta TCP». Diversa dalla porta della rete locale, che non va aperta mai.";
    public const string AloneHelp = "Senza la spunta, se cade la linea con la principale di un'altra casa qui non si trasmette finché non premi «Trasmetti lo stesso»: le altre postazioni potrebbero essere in aria. In rete locale non cambia niente.";
    public const string ShowHelp = "In alto nella finestra principale e nella colonna Linea delle postazioni in rete.";

    public void Save()
    {
        _s.MultiOpCipherOnly = CipherOnly.IsChecked == true; _s.MultiOpInternet = Internet.IsChecked == true; _s.MultiOpInternetPort = (int)(Port.Value ?? 12073);
        _s.MultiOpFarAlone = Alone.IsChecked == true; _s.NetLineShow = Show.IsChecked == true;
    }
}
