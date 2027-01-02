// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Rotori d'antenna: da uno a quattro rotori, uno per linguetta, e le opzioni comuni.
using Avalonia;
using Avalonia.Controls;
using YaContest.Core.Model;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed class RotorsDialog : FormDialog
{
    static readonly Dictionary<string, string> Types = new()
    {
        ["none"] = "nessuno",
        ["ya-rot"] = "YA-ROT su questo PC (UDP)",
        ["ya-rot-net"] = "YA-ROT server in rete (rotctld)",
        ["ip-trx-ctrl"] = "Stazione remota (IP-TRX-CTRL)",
        ["pstrotator"] = "PstRotator (UDP)",
        ["n1mm"] = "Formato N1MM (UDP)",
        ["gs232"] = "Yaesu GS-232",
        ["spid"] = "SPID",
        ["easycomm"] = "EasyComm",
        ["prosistel"] = "Prosistel",
        ["dcu1"] = "Hy-Gain DCU-1",
        ["hamlib"] = "Hamlib",
    };
    static readonly Dictionary<string, string> ColorNames = new()
    {
        [""] = "di serie", ["#FF5A4F"] = "rosso", ["#FF9F1C"] = "arancio", ["#FFD23F"] = "giallo", ["#4CD964"] = "verde",
        ["#3FC1FF"] = "celeste", ["#5B8CFF"] = "blu", ["#C77DFF"] = "viola", ["#FF7AC6"] = "rosa",
    };

    sealed class Tab
    {
        public CheckBox On = null!, Bidir = null!, Elev = null!, Ramp = null!;
        public TextBox Name = null!, Host = null!, Sectors = null!;
        public ComboBox NorthPass = null!, Color = null!, Type = null!, Port = null!, Remote = null!;
        public NumericUpDown Model = null!, Offset = null!, AzOff = null!, Min = null!, Max = null!, Over = null!, Beam = null!, Up50 = null!, Up75 = null!, Down75 = null!, Down50 = null!;
        public readonly List<(string Band, CheckBox Box)> Bands = new();
        public string TypeKey => Types.FirstOrDefault(kv => kv.Value == Type.SelectedItem as string).Key ?? "none";
    }

    readonly Settings _s;
    static readonly string[] AutoNames = { "mai", "solo se fuori dal fascio", "sempre" };
    readonly CheckBox _panel, _warn, _sectors;
    readonly ComboBox _autoHf, _auto50, _auto144;
    readonly NumericUpDown _stall, _max, _moonMin, _moonStep, _windKmh;
    readonly CheckBox _wind;
    readonly List<Tab> _tabs = new();
    static readonly string[] RemoteNames = { "tutti", "1", "2", "3", "4" };

    public RotorsDialog(Settings s) : base("Rotori d'antenna", 700, 720)
    {
        _s = s;
        Section("Opzioni");
        _panel = Row("Pannello", new CheckBox { IsChecked = s.RotorPanelOn, Content = "Mostra il pannello dei rotori" },
            "Una riga sotto la striscia della radio, solo se c'è almeno un rotore: posizione, destinazione, → DX, percorso lungo, STOP e gradi a mano. Senza pannello restano Alt+L, Alt+Maiusc+L e Ctrl+Maiusc+B (STOP di tutti).");
        _sectors = Row("Settori vietati", new CheckBox { IsChecked = s.RotorShowSectors, Content = "Mostrali in rosso sulle rose e sulla mappa" }, "Anche senza il rosso i settori valgono lo stesso.");
        ComboBox Auto(string label, RotorAutoMode m, string tip) => Row(label, Combo(AutoNames, AutoNames[(int)m]), tip);
        _autoHf = Auto("Gira da solo in HF", s.RotorAutoHf, "Dopo un attimo di pausa nella scrittura il rotore va verso la stazione nel campo. In HF di serie mai: gireresti a ogni nominativo. In RUN, mentre chiami CQ, non gira mai da solo su nessuna banda: compare «fuori dal fascio» con «Gira».");
        _auto50 = Auto("Gira da solo a 50 e 70 MHz", s.RotorAuto50 ?? RotorAutoMode.Never, "Serve il locatore (campo, call history, chat KST). In RUN mai, solo l'avviso. Alt+L gira a mano.");
        _auto144 = Auto("Gira da solo da 144 MHz in su", s.RotorAuto144 ?? RotorAutoMode.Never, "Serve il locatore (campo, call history, chat KST). In RUN mai, solo l'avviso. Alt+L gira a mano.");
        _warn = Row("Avviso", new CheckBox { IsChecked = s.RotorBeamWarn, Content = "Avvisa se la stazione scritta è fuori dal fascio (da 50 MHz in su)" },
            "Nel pannello dei rotori, con il pulsante «Gira». Conta la larghezza del lobo del rotore o, col modulo VHF aperto, quella scritta nel modulo per la banda.");
        _stall = Row("Rotore bloccato (secondi)", Num(s.RotorStallSec, 0, 120), "Se il rotore è comandato e la posizione non cambia per questo tempo, il programma lo ferma e avvisa. 0 = controllo spento.");
        _max = Row("Giro più lungo (secondi)", Num(s.RotorMaxSec, 0, 600), "Dopo questo tempo il rotore si ferma comunque. I rotori lenti fanno un giro in 60–100 secondi. 0 = controllo spento.");
        _moonMin = Row("Luna: elevazione minima (gradi)", Num(s.MoonMinEl, 0, 45), "Sotto questa elevazione l'inseguimento aspetta che la Luna salga. Il pulsante «Luna» compare nel pannello dei rotori quando il contest si fa via Luna (EME).");
        _moonStep = Row("Luna: passo (gradi)", Num(s.MoonStep, 1, 10), "L'antenna si muove quando la Luna si è spostata di tanto. Con antenne strette scendi a 1.");
        _wind = Row("Vento forte", new CheckBox { IsChecked = s.WindWarn, Content = "Avvisa e proponi di mettere l'antenna lungo il vento" }, "Vento di adesso e delle prossime tre ore da Open-Meteo, letto ogni quarto d'ora. Si manda solo il quadrato di quattro caratteri. L'antenna non si muove da sola.");
        _windKmh = Row("Soglia del vento (km/h)", Num(s.WindKmh, 20, 150), "Conta la raffica più forte.");
        var ports = new List<string> { "" }; ports.AddRange(RadioDialog.SafePorts());
        var list = s.Rotors ?? new();
        for (int i = 0; i < RotorSet.Max; i++) Build(i, i < list.Count ? list[i] : new RotorConfig(), ports);
    }

    void Build(int i, RotorConfig c, List<string> ports)
    {
        var t = new Tab(); _tabs.Add(t);
        Section($"Rotore {i + 1}");
        t.On = Row("Rotore", new CheckBox { IsChecked = c.Enabled, Content = "Acceso" });
        t.Type = Row("Tipo", Combo(Types.Values, Types.GetValueOrDefault(c.Type, Types["none"])),
            "YA-ROT su questo PC: in YA-ROT va acceso l'ascolto «PstRotator». YA-ROT server: porta 4533 per il primo rotore, 4534 per il secondo… Stazione remota: passa dallo stesso collegamento della radio (server 0.6.5 o successivo).");
        t.Name = Row("Nome", new TextBox { Text = c.Name, MaxLength = 20 }, "Breve, es. «HF» o «144». Vuoto = nome del tipo; per la stazione remota il nome scritto sul server.");
        t.Color = Row("Colore", Combo(ColorNames.Values, ColorNames.TryGetValue(c.Color.ToUpperInvariant(), out var cn) ? cn : c.Color), "Lancetta e lobo sulla mappa.");
        t.Port = Row("Porta COM", Combo(ports, c.Port));
        t.Model = Row("Modello Hamlib", Num(c.HamlibModel, 1, 99999));
        t.Host = Row("Indirizzo (host:porta)", new TextBox { Text = c.Host }, "Vuoto = indirizzo di serie del tipo.");
        t.Remote = Row("Rotore del server", Combo(RemoteNames, RemoteNames[Math.Clamp(c.RemoteNumber, 0, RotorSet.Max)]), "«Tutti» muove insieme i rotori della stazione remota, con gli scostamenti impostati sul server.");
        t.Offset = Row("Scostamento con «Tutti» (gradi)", Num(c.Offset, 0, 359), "Gradi aggiunti quando si girano più rotori insieme: 180 per un'antenna montata all'indietro. Comandato da solo il rotore va dove dici.");
        t.AzOff = Row("Correzione della lettura (gradi)", Num(c.AzOffset, -180, 180), "Azimut vero = letto + correzione, per un rotore montato storto o tarato male.");
        t.Min = Row("Inizio della corsa (gradi)", Num(c.MinAz, 0, 359));
        t.Max = Row("Fine della corsa (gradi)", Num(c.MaxAz, 1, 450), "Per un sud passante. 360 = rotore senza overlap. Fino a 450 per i rotori con overlap (GS-232, SPID, EasyComm, Hamlib): il programma prende la strada più breve. Corsa e fine corsa valgono per i rotori comandati direttamente; YA-ROT, PstRotator e il server remoto gestiscono la corsa da sé.");
        t.NorthPass = Row("Fine corsa", Combo(RotorQuestions.Stops, RotorQuestions.Stops[c.NorthPassing ? 1 : 0]), RotorQuestions.StopHint);
        t.Over = Row("Overlap a Sud (gradi)", Num(c.NorthOverlap, 0, 90), "Solo per un nord passante: quanto gira oltre il giro completo, 0 = niente. Scrivilo solo se il controllore dice e accetta gradi oltre 540 (SPID, EasyComm, Hamlib); il GS-232 si ferma a 450.");
        t.Sectors = Row("Settori vietati", new TextBox { Text = RotorSectors.Lines(c.SectorList), AcceptsReturn = true, MinHeight = 64, Watermark = "120-150 tetto del vicino" },
            RotorQuestions.SectorHint + " Con YA-ROT, PstRotator, N1MM e il server remoto si controlla solo la direzione da puntare, non la strada; con il Prosistel il giro lo sceglie il controllore.");
        t.Beam = Row("Larghezza del lobo (gradi)", Num(c.BeamWidth, 5, 180), "Serve per il disegno sulla mappa, per l'avviso «fuori dal fascio» e per la rotazione automatica. Da 50 MHz in su, col modulo VHF aperto, vale invece la larghezza per banda scritta nelle impostazioni del modulo.");
        t.Bidir = Row("Antenna", new CheckBox { IsChecked = c.Bidirectional, Content = "bidirezionale (dipolo rotativo): basta mezzo giro" });
        t.Elev = Row("Elevazione", new CheckBox { IsChecked = c.Elevation, Content = "Il rotore muove anche l'elevazione" }, "Serve per inseguire la Luna. Per GS-232, SPID, EasyComm, Prosistel, Hamlib, YA-ROT e PstRotator.");
        t.Ramp = Row("Rampa", new CheckBox { IsChecked = c.Ramp, Content = "Parti e fermati piano" }, "Parte al 50% della velocità, passa al 75% e poi va al 100%; prima di arrivare fa il contrario. Funziona con Yaesu GS-232B e con rotctld (YA-ROT server): gli altri controllori non hanno un comando di velocità.");
        NumericUpDown Sec(string label, double v, string? tip = null) { var n = Num(v, 0, 30); n.Increment = 0.5m; n.FormatString = "0.0"; return Row(label, n, tip); }
        t.Up50 = Sec("Partenza al 50% (secondi)", c.RampStart50);
        t.Up75 = Sec("Partenza al 75% (secondi)", c.RampStart75);
        t.Down75 = Sec("Arrivo al 75% (secondi)", c.RampStop75, "I secondi d'arrivo sono di giro alla velocità piena, che il programma misura da solo.");
        t.Down50 = Sec("Arrivo al 50% (secondi)", c.RampStop50);
        var wrap = new WrapPanel();
        foreach (var b in Band.All)
        {
            var cb = new CheckBox { Content = AmpBandPolicy.Label(b.Name), IsChecked = c.Bands.Contains(b.Name, StringComparer.OrdinalIgnoreCase), Margin = new Thickness(0, 0, 10, 0) };
            t.Bands.Add((b.Name, cb)); wrap.Children.Add(cb);
        }
        Row("Bande", wrap, "Alt+L muove solo i rotori della banda in uso. Nessuna spunta = tutte le bande.");
        void Enable()
        {
            var k = t.TypeKey; var probe = new RotorConfig { Type = k };
            t.Port.IsEnabled = probe.KnowsPath; t.Model.IsEnabled = k == "hamlib";
            t.Host.IsEnabled = k is "ya-rot" or "ya-rot-net" or "pstrotator" or "n1mm"; t.Host.Watermark = AppServices.DefaultRotorHost(k);
            t.Remote.IsEnabled = k == "ip-trx-ctrl"; t.Elev.IsEnabled = probe.TakesElevation; t.Ramp.IsEnabled = probe.TakesSpeed;
            t.Up50.IsEnabled = t.Up75.IsEnabled = t.Down75.IsEnabled = t.Down50.IsEnabled = probe.TakesSpeed && t.Ramp.IsChecked == true;
            t.Min.IsEnabled = t.Max.IsEnabled = probe.KnowsPath && t.NorthPass.SelectedIndex != 1; t.NorthPass.IsEnabled = probe.KnowsPath;
            t.Over.IsEnabled = probe.TakesNorthOverlap && t.NorthPass.SelectedIndex == 1;
        }
        t.Type.SelectionChanged += (_, _) => Enable(); t.NorthPass.SelectionChanged += (_, _) => Enable(); t.Ramp.IsCheckedChanged += (_, _) => Enable();
        Enable();
    }

    protected override string? Check()
    {
        for (int i = 0; i < _tabs.Count; i++)
        {
            var t = _tabs[i];
            RotorConfig.ParseSectors(t.Sectors.Text, out bool ok);
            if (!ok) return $"Rotore {i + 1}: " + RotorQuestions.SectorError;
            if (t.TypeKey == "none" || t.On.IsChecked != true) continue;
            if (t.Port.IsEnabled && t.TypeKey != "hamlib" && (t.Port.SelectedItem as string ?? "").Length == 0) return $"Rotore {i + 1}: scegli la porta COM";
            if (t.Min.IsEnabled && (t.Min.Value ?? 0) >= (t.Max.Value ?? 360)) return $"Rotore {i + 1}: la fine della corsa dev'essere dopo l'inizio";
        }
        return null;
    }

    protected override void Apply()
    {
        _s.RotorPanelOn = _panel.IsChecked == true; _s.RotorShowSectors = _sectors.IsChecked == true;
        RotorAutoMode M(ComboBox c) => (RotorAutoMode)Math.Max(0, c.SelectedIndex);
        _s.RotorAutoHf = M(_autoHf); _s.RotorAuto50 = M(_auto50); _s.RotorAuto144 = M(_auto144); _s.RotorBeamWarn = _warn.IsChecked == true;
        _s.RotorStallSec = (int)(_stall.Value ?? 10); _s.RotorMaxSec = (int)(_max.Value ?? 120);
        _s.MoonMinEl = (double)(_moonMin.Value ?? 0); _s.MoonStep = (double)(_moonStep.Value ?? 2); _s.WindWarn = _wind.IsChecked == true; _s.WindKmh = (int)(_windKmh.Value ?? 60);
        var l = _tabs.Select(t => new RotorConfig
        {
            Enabled = t.On.IsChecked == true, Name = (t.Name.Text ?? "").Trim(), Type = t.TypeKey,
            Color = t.Color.SelectedItem is string col ? ColorNames.FirstOrDefault(kv => kv.Value == col, new(col, col)).Key : "",
            HamlibModel = (int)(t.Model.Value ?? 1), Port = t.Port.SelectedItem as string ?? "", Host = (t.Host.Text ?? "").Trim(),
            RemoteNumber = Math.Max(0, t.Remote.SelectedIndex), Offset = (double)(t.Offset.Value ?? 0), AzOffset = (double)(t.AzOff.Value ?? 0),
            MinAz = (int)(t.Min.Value ?? 0), MaxAz = (int)(t.Max.Value ?? 360), NorthPassing = t.NorthPass.SelectedIndex == 1, NorthOverlap = (int)(t.Over.Value ?? 0),
            BeamWidth = (int)(t.Beam.Value ?? 30), Bidirectional = t.Bidir.IsChecked == true,
            Elevation = t.Elev.IsChecked == true, Ramp = t.Ramp.IsChecked == true, RampStart50 = (double)(t.Up50.Value ?? 1), RampStart75 = (double)(t.Up75.Value ?? 1),
            RampStop75 = (double)(t.Down75.Value ?? 2), RampStop50 = (double)(t.Down50.Value ?? 1),
            Bands = t.Bands.Where(b => b.Box.IsChecked == true).Select(b => b.Band).ToList(),
        }).ToList();
        for (int i = 0; i < l.Count; i++) l[i].SetSectors(_tabs[i].Sectors.Text);
        while (l.Count > 0 && l[^1].Type == "none") l.RemoveAt(l.Count - 1);
        _s.Rotors = l;
        _s.Save();
    }
}
