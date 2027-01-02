// YA-CONTEST — GPL-3.0-or-later
// Impostazioni del modulo VHF. Le password restano nel file locale modulo-vhf.json (mai nei log).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using YaContest.Vhf.Air;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf;

public sealed class VhfSettingsDialog : Window
{
    /// <summary>Chiusa con «Procedura guidata»: quello che era scritto si è salvato come con OK.</summary>
    public bool GuideAsked { get; private set; }

    public VhfSettingsDialog(VhfSettings s)
    {
        Title = "Impostazioni del modulo VHF"; Width = 640; Height = 720; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        TextBox T(string v, bool pwd = false) => new() { Text = v, PasswordChar = pwd ? '•' : default, MinWidth = 320 };
        var kCall = T(s.KstCall); var kPwd = T(s.KstPassword, true);
        var rooms = new ComboBox { ItemsSource = new[] { "automatica (dalla banda)" }.Concat(KstProtocol.Rooms.Select(r => $"{r.Id} · {r.Name}")).ToList(), SelectedIndex = Math.Max(0, Array.FindIndex(KstProtocol.Rooms, r => r.Id == s.KstRoom) + 1) };
        var kAuto = new CheckBox { Content = "Collega all'avvio", IsChecked = s.KstAutoConnect };
        var kFreq = new CheckBox { Content = "Riconosci le frequenze annunciate nei messaggi", IsChecked = s.KstReadFreqs };
        ToolTip.SetTip(kFreq, "Le stazioni che scrivono una frequenza compaiono sul panadapter; quelle già collegate si spostano sulla band map. Spento: il testo della chat non sposta nulla.");
        var kMode = new ComboBox { ItemsSource = new[] { "telnet, porta 23000 (come NBMODES-IC8TEM)", "porta 23001 (protocollo a campi, come KST4Contest)" }, SelectedIndex = s.KstMode == "23001" ? 1 : 0 };
        var vUrl = T(s.VrsUrl); var vUser = T(s.VrsUser); var vPwd = T(s.VrsPassword, true);
        var vGeo = new CheckBox { Content = "Quota geometrica (GAlt) se c'è", IsChecked = s.VrsUseGeoAlt };
        var imp = new Button { Content = "Importa il file .feed di AirScout…" };
        var fi = new CheckBox { Content = "adsb.fi (senza chiave, uso personale non commerciale)", IsChecked = s.AdsbFi };
        var alKey = T(s.AirplanesLiveKey, true);
        var osId = T(s.OpenSkyClientId); var osSecret = T(s.OpenSkyClientSecret, true);
        var poll = new NumericUpDown { Value = s.AirPollSeconds, Minimum = 15, Maximum = 300, Increment = 5, FormatString = "0" };
        var asOn = new CheckBox { Content = "Chiedi ad AirScout (UDP; attiva il server nelle opzioni di AirScout)", IsChecked = s.AirScout };
        var asHost = T(s.AirScoutHost); var asPort = new NumericUpDown { Value = s.AirScoutPort, Minimum = 1, Maximum = 65535, FormatString = "0" };
        var dem = new CheckBox { Content = "Scarica il terreno Copernicus lungo il percorso (circa 3–6 MB per grado quadrato)", IsChecked = s.DemDownload };
        var glo30 = new CheckBox { Content = "Alta risoluzione GLO-30 (circa 10 volte più grande)", IsChecked = s.DemGlo30 };
        var ant = new NumericUpDown { Value = (decimal)s.AntennaM, Minimum = 0, Maximum = 300, Increment = 1, FormatString = "0" };
        var kf = new NumericUpDown { Value = (decimal)s.KFactor, Minimum = 0.5m, Maximum = 4, Increment = 0.05m, FormatString = "0.00" };
        var corr = new NumericUpDown { Value = (decimal)s.CorridorKm, Minimum = 5, Maximum = 100, Increment = 5, FormatString = "0" };
        var side = new CheckBox { Content = "Riflessi laterali (beta): anche gli aerei fuori linea visti da tutti e due", IsChecked = s.SideScatter };
        var aSked = new CheckBox { Content = "Avviso degli sked, che resta a video finché non rispondi", IsChecked = s.SkedAlert };
        var aResc = new CheckBox { Content = "Avviso se due sked sono a meno di 5 minuti, o se dopo 5 minuti il QSO non c'è", IsChecked = s.SkedRescue };
        var aBtns = new TextBox { Text = s.KstButtons, AcceptsReturn = true, MinHeight = 120, TextWrapping = Avalonia.Media.TextWrapping.NoWrap };
        ToolTip.SetTip(aBtns, "Una riga per pulsante: scritta | testo. {CALL} stazione scelta, {FREQ} frequenza della radio, {MODE} modo, {TIME} ora UTC, {TIME+10} fra 10 minuti.");
        var aLead = new NumericUpDown { Value = s.SkedLeadMinutes, Minimum = 1, Maximum = 30, Increment = 1, FormatString = "0" };
        var aKst = new CheckBox { Content = "Avviso (senza suono) dei messaggi scritti a te e della chat caduta", IsChecked = s.KstAlert };
        var aPlane = new CheckBox { Content = "Avviso (senza suono) un minuto prima del riflesso più forte verso la stazione scelta", IsChecked = s.PlaneAlert };
        var aMain = new CheckBox { Content = "Mostra gli avvisi anche nella finestra di YA-CONTEST", IsChecked = s.MainAlerts };
        var aExch = new CheckBox { Content = "In contest avvisa se un messaggio contiene i dati del QSO (rapporto con numero o locatore)", IsChecked = s.KstExchangeCheck };
        ToolTip.SetTip(aExch, "Molti regolamenti vietano di passarli in chat. Il primo Invio avvisa, il secondo manda lo stesso.");
        var note = new TextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap, Opacity = 0.7 };
        var tools = Tools.VhfToolsSettings.Build(s, this);   // strumenti VHF (tropo, fascio, multibanda, EME)

        imp.Click += async (_, _) =>
        {
            var f = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = Lang.T("File .feed di AirScout"), FileTypeFilter = new[] { new FilePickerFileType("AirScout feed") { Patterns = new[] { "*.feed", "*.xml" } } } });
            if (f.Count == 0) return;
            await using var st = await f[0].OpenReadAsync();
            var feed = VrsFeed.Parse(await new StreamReader(st).ReadToEndAsync());
            if (feed == null) { note.Text = "Il file non contiene le impostazioni di un server VRS."; return; }
            vUrl.Text = feed.Url; vUser.Text = feed.User; vPwd.Text = feed.Password; vGeo.IsChecked = feed.UseGeoAlt;
            note.Text = "Importato il server " + feed.SafeHost + " (utente e password restano solo in questo computer).";
        };

        Control L(string label, Control c) => new DockPanel { Children = { new TextBlock { Text = label, Width = 200, VerticalAlignment = VerticalAlignment.Center }, c } };
        TextBlock H(string t) => new() { Text = t, FontWeight = Avalonia.Media.FontWeight.SemiBold, Margin = new Thickness(0, 10, 0, 0) };
        var ok = new Button { Content = "OK", IsDefault = true }; var cancel = new Button { Content = "Annulla", IsCancel = true };
        ok.Click += (_, _) =>
        {
            s.KstCall = (kCall.Text ?? "").Trim().ToUpperInvariant(); s.KstPassword = kPwd.Text ?? "";
            s.KstRoom = rooms.SelectedIndex <= 0 ? 0 : KstProtocol.Rooms[rooms.SelectedIndex - 1].Id; s.KstAutoConnect = kAuto.IsChecked == true; s.KstReadFreqs = kFreq.IsChecked == true; s.KstMode = kMode.SelectedIndex == 1 ? "23001" : "telnet";
            s.VrsUrl = (vUrl.Text ?? "").Trim(); s.VrsUser = vUser.Text ?? ""; s.VrsPassword = vPwd.Text ?? ""; s.VrsUseGeoAlt = vGeo.IsChecked == true;
            s.AdsbFi = fi.IsChecked == true; s.AirplanesLiveKey = (alKey.Text ?? "").Trim();
            s.OpenSkyClientId = (osId.Text ?? "").Trim(); s.OpenSkyClientSecret = osSecret.Text ?? ""; s.AirPollSeconds = (int)(poll.Value ?? 30);
            s.AirScout = asOn.IsChecked == true; s.AirScoutHost = (asHost.Text ?? "127.0.0.1").Trim(); s.AirScoutPort = (int)(asPort.Value ?? 9872);
            s.DemDownload = dem.IsChecked == true; s.DemGlo30 = glo30.IsChecked == true;
            s.AntennaM = (double)(ant.Value ?? 10); s.KFactor = (double)(kf.Value ?? 1.33m); s.CorridorKm = (double)(corr.Value ?? 25); s.SideScatter = side.IsChecked == true;
            s.SkedAlert = aSked.IsChecked == true; s.SkedLeadMinutes = (int)(aLead.Value ?? 3); s.KstAlert = aKst.IsChecked == true; s.PlaneAlert = aPlane.IsChecked == true; s.MainAlerts = aMain.IsChecked == true; s.KstExchangeCheck = aExch.IsChecked == true; s.SkedRescue = aResc.IsChecked == true; s.KstButtons = (aBtns.Text ?? "").Replace("\r", "").Trim();
            tools.Apply();
            Close(true);
        };
        cancel.Click += (_, _) => Close(false);
        var guide = new Button { Content = "Procedura guidata" }; ToolTip.SetTip(guide, "Salva quello che hai scritto qui e apre la guida, una pagina alla volta");
        guide.Click += (_, _) => { GuideAsked = true; ok.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent)); };
        Content = new DockPanel
        {
            Margin = new Thickness(16),
            Children =
            {
                new StackPanel { [DockPanel.DockProperty] = Dock.Bottom, Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 10, 0, 0), Children = { guide, ok, cancel } },
                new ScrollViewer { Content = new StackPanel { Spacing = 6, Children =
                {
                    H("Chat ON4KST"), L("Nominativo", kCall), L("Password", kPwd), L("Stanza", rooms), L("Collegamento", kMode), kAuto, kFreq,
                    new TextBlock { Text = "Serve un account su on4kst.org; la password viaggia in chiaro: usane una solo per la chat.", Opacity = 0.7, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    H("Avvisi"), aSked, L("Primo avviso, minuti prima", aLead), aResc, aKst, aPlane, aMain, aExch,
                    H("Pulsanti dei messaggi in chat"), new TextBlock { Text = "Una riga per pulsante: scritta | testo. Il clic riempie la casella, mandi tu con Invio. Vuoto = nessun pulsante.", Opacity = 0.7, TextWrapping = Avalonia.Media.TextWrapping.Wrap }, aBtns,
                    H("Aerei: server VRS (es. il tuo feed di AirScout)"), L("Indirizzo", vUrl), L("Utente", vUser), L("Password", vPwd), vGeo, imp,
                    H("Aerei: altre fonti"), fi, L("Chiave airplanes.live", alKey), L("OpenSky client_id", osId), L("OpenSky client_secret", osSecret), L("Richiesta ogni (s)", poll),
                    H("AirScout"), asOn, L("Indirizzo", asHost), L("Porta UDP", asPort),
                    H("Calcolo interno"), dem, glo30, L("Terreno sul disco", Dem.DemDiskButton.Build(VhfSettings.DemDir)), L("Altezza antenna (m)", ant), L("Fattore k", kf), L("Corridoio (km)", corr), side,
                    new TextBlock { Text = "Terreno: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA.", Opacity = 0.6, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                    tools.Panel,
                    note,
                } } },
            }
        };
    }
}
