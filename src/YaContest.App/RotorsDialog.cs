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
        public CheckBox On = null!, NorthPass = null!, Bidir = null!;
        public TextBox Name = null!, Host = null!, Sectors = null!;
        public ComboBox Color = null!, Type = null!, Port = null!, Remote = null!;
        public NumericUpDown Model = null!, Offset = null!, AzOff = null!, Min = null!, Max = null!, Beam = null!;
        public readonly List<(string Band, CheckBox Box)> Bands = new();
        public string TypeKey => Types.FirstOrDefault(kv => kv.Value == Type.SelectedItem as string).Key ?? "none";
    }

    readonly Settings _s;
    readonly CheckBox _panel, _auto;
    readonly NumericUpDown _stall, _max;
    readonly List<Tab> _tabs = new();
    static readonly string[] RemoteNames = { "tutti", "1", "2", "3", "4" };

    public RotorsDialog(Settings s) : base("Rotori d'antenna", 700, 720)
    {
        _s = s;
        Section("Opzioni");
        _panel = Row("Pannello", new CheckBox { IsChecked = s.RotorPanelOn, Content = "Mostra il pannello dei rotori" },
            "Una riga sotto la striscia della radio, solo se c'è almeno un rotore: posizione, destinazione, → DX, percorso lungo, STOP e gradi a mano. Senza pannello restano Alt+L, Alt+Maiusc+L e Ctrl+Maiusc+B (STOP di tutti).");
        _auto = Row("Rotazione automatica", new CheckBox { IsChecked = s.RotorAuto, Content = "Gira da solo verso la stazione quando il suo locatore è noto" },
            "Facoltativa: dopo un attimo di pausa nella scrittura il rotore va verso il locatore del nominativo (campo, call history, chat KST). Alt+L lo fa a mano.");
        _stall = Row("Rotore bloccato (secondi)", Num(s.RotorStallSec, 0, 120), "Se il rotore è comandato e la posizione non cambia per questo tempo, il programma lo ferma e avvisa. 0 = controllo spento.");
        _max = Row("Giro più lungo (secondi)", Num(s.RotorMaxSec, 0, 600), "Dopo questo tempo il rotore si ferma comunque. I rotori lenti fanno un giro in 60–100 secondi. 0 = controllo spento.");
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
        t.Max = Row("Fine della corsa (gradi)", Num(c.MaxAz, 1, 450), "360 = rotore senza overlap. Fino a 450 per i rotori con overlap (GS-232, SPID, EasyComm, Hamlib): il programma prende la strada più breve. Corsa e fine corsa valgono per i rotori comandati direttamente; YA-ROT, PstRotator e il server remoto gestiscono la corsa da sé.");
        t.NorthPass = Row("Fine corsa", new CheckBox { IsChecked = c.NorthPassing, Content = "a Sud (il rotore attraversa il nord)" });
        t.Sectors = Row("Settori vietati", new TextBox { Text = c.Sectors, Watermark = "300-20; 90-110" },
            "Da-a in senso orario, separati da «;»: il rotore non ci va e, se è comandato direttamente, non li attraversa (tralicci, alberi, cavi). Con YA-ROT, PstRotator, N1MM e il server remoto si controlla solo la destinazione.");
        t.Beam = Row("Larghezza del lobo (gradi)", Num(c.BeamWidth, 5, 180), "Solo per il disegno sulla mappa.");
        t.Bidir = Row("Antenna", new CheckBox { IsChecked = c.Bidirectional, Content = "bidirezionale (dipolo rotativo): basta mezzo giro" });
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
            t.Remote.IsEnabled = k == "ip-trx-ctrl";
            t.Min.IsEnabled = t.Max.IsEnabled = probe.KnowsPath && t.NorthPass.IsChecked != true; t.NorthPass.IsEnabled = probe.KnowsPath;
        }
        t.Type.SelectionChanged += (_, _) => Enable(); t.NorthPass.IsCheckedChanged += (_, _) => Enable();
        Enable();
    }

    protected override string? Check()
    {
        for (int i = 0; i < _tabs.Count; i++)
        {
            var t = _tabs[i];
            RotorConfig.ParseSectors(t.Sectors.Text, out bool ok);
            if (!ok) return $"Rotore {i + 1}: i settori vietati si scrivono così: 300-20; 90-110";
            if (t.TypeKey == "none" || t.On.IsChecked != true) continue;
            if (t.Port.IsEnabled && t.TypeKey != "hamlib" && (t.Port.SelectedItem as string ?? "").Length == 0) return $"Rotore {i + 1}: scegli la porta COM";
            if (t.Min.IsEnabled && (t.Min.Value ?? 0) >= (t.Max.Value ?? 360)) return $"Rotore {i + 1}: la fine della corsa dev'essere dopo l'inizio";
        }
        return null;
    }

    protected override void Apply()
    {
        _s.RotorPanelOn = _panel.IsChecked == true; _s.RotorAuto = _auto.IsChecked == true;
        _s.RotorStallSec = (int)(_stall.Value ?? 10); _s.RotorMaxSec = (int)(_max.Value ?? 120);
        var l = _tabs.Select(t => new RotorConfig
        {
            Enabled = t.On.IsChecked == true, Name = (t.Name.Text ?? "").Trim(), Type = t.TypeKey,
            Color = t.Color.SelectedItem is string col ? ColorNames.FirstOrDefault(kv => kv.Value == col, new(col, col)).Key : "",
            HamlibModel = (int)(t.Model.Value ?? 1), Port = t.Port.SelectedItem as string ?? "", Host = (t.Host.Text ?? "").Trim(),
            RemoteNumber = Math.Max(0, t.Remote.SelectedIndex), Offset = (double)(t.Offset.Value ?? 0), AzOffset = (double)(t.AzOff.Value ?? 0),
            MinAz = (int)(t.Min.Value ?? 0), MaxAz = (int)(t.Max.Value ?? 360), NorthPassing = t.NorthPass.IsChecked == true,
            Sectors = (t.Sectors.Text ?? "").Trim(), BeamWidth = (int)(t.Beam.Value ?? 30), Bidirectional = t.Bidir.IsChecked == true,
            Bands = t.Bands.Where(b => b.Box.IsChecked == true).Select(b => b.Band).ToList(),
        }).ToList();
        while (l.Count > 0 && l[^1].Type == "none") l.RemoveAt(l.Count - 1);
        _s.Rotors = l;
        _s.Save();
    }
}
