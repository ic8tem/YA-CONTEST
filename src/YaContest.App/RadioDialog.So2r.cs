// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Radio, keyer e audio › SO2R: dispositivo OTRSP, porta, velocità, cuffie, banda al dispositivo e
// pannello di prova manuale.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using YaContest.Radio.So2r;

namespace YaContest.App;

public sealed partial class RadioDialog
{
    ComboBox _so2rDev = null!, _so2rPort = null!, _so2rHp = null!;
    NumericUpDown _so2rBaud = null!;
    CheckBox _so2rBand = null!;
    static readonly Dictionary<string, string> So2rDevices = new() { ["none"] = "nessuno", ["otrsp"] = "OTRSP (YCCC SO2R Box, SO2RDuino, SO2R MINI…)" };
    static readonly Dictionary<string, string> So2rPhones = new()
    {
        ["mono"] = "solo la radio col fuoco (RX1 / RX2)",
        ["stereo"] = "stereo: radio 1 a sinistra, radio 2 a destra (RX1S / RX2S)",
        ["reverse"] = "stereo invertito: radio 1 a destra, radio 2 a sinistra (RX1R / RX2R)",
    };

    void BuildSo2r(Settings s, List<string> ports)
    {
        Section("SO2R (dispositivo OTRSP)");
        _so2rDev = Row("Dispositivo", Combo(So2rDevices.Values, So2rDevices.GetValueOrDefault(s.So2rDevice, So2rDevices["none"])),
            "Commutatore SO2R con il protocollo OTRSP su porta COM (9600 8N1). Prima di ogni trasmissione manda TX1/TX2 per la radio che trasmette, mai durante; le cuffie seguono la radio col fuoco. " +
            "Oggi YA-CONTEST comanda una radio sola (la 1): la seconda riga d'inserimento e la seconda radio arriveranno dopo.");
        _so2rPort = Row("Porta COM del dispositivo", Combo(ports, s.So2rPort),
            "PTT e CW possono stare su RTS e DTR della stessa porta: scegli la stessa porta per il PTT (RTS) e per il CW (DTR) nella linguetta «Trasmissione».");
        _so2rBaud = Row("Velocità", Num(s.So2rBaud > 0 ? s.So2rBaud : 9600, 1200, 115200), "9600 secondo il protocollo OTRSP.");
        _so2rHp = Row("Cuffie", Combo(So2rPhones.Values, So2rPhones.GetValueOrDefault(s.So2rHeadphones, So2rPhones["mono"])),
            "Come sentire la radio senza fuoco. Se il dispositivo non sa fare lo stereo (o l'invertito) usa quello che sa fare (regola di OTRSP).");
        _so2rBand = Row("Banda al dispositivo", new CheckBox { IsChecked = s.So2rSendBand, Content = "a ogni cambio di banda manda BAND1 e AUX1 (codice BCD Yaesu: 160 m = 1 … 10 m = 9, 6 m = 10)" },
            "Per i dispositivi con uscite ausiliarie usate come decodificatore di banda o per le antenne. Mai mentre si trasmette, neanche col pedale: l'uscita cambia al ritorno in ricezione. Per il pedale serve «Trasmissione letta dalla radio», nella linguetta «Trasmissione»; se la radio non lo dice, il programma avvisa.");
        var test = new Button { Content = "Prova manuale…", HorizontalAlignment = HorizontalAlignment.Left };
        test.Click += (_, _) => OpenSo2rTest();
        Row("Pannello di prova", test, "TX1/TX2, RX1/RX2, stereo e query ?NAME/?FW a mano, con il registro di quello che passa sulla porta. Usa il dispositivo acceso o apre la porta scelta qui sopra.");
    }

    void ApplySo2r()
    {
        _s.So2rDevice = So2rDevices.FirstOrDefault(kv => kv.Value == _so2rDev.SelectedItem as string).Key ?? "none";
        _s.So2rPort = _so2rPort.SelectedItem as string ?? "";
        _s.So2rBaud = (int)(_so2rBaud.Value ?? 9600);
        _s.So2rHeadphones = So2rPhones.FirstOrDefault(kv => kv.Value == _so2rHp.SelectedItem as string).Key ?? "mono";
        _s.So2rSendBand = _so2rBand.IsChecked == true;
    }

    void OpenSo2rTest()
    {
        var running = (Owner as MainWindow)?.Services?.So2rDevice;
        var port = _so2rPort.SelectedItem as string ?? "";
        OtrspDevice? dev = running;
        bool owned = false;
        if (dev == null || !string.Equals(dev.Settings.PortName, port, StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(port)) { new NoticeDialog("SO2R", "Scegli prima la porta COM del dispositivo.").ShowDialog(this); return; }
            try
            {
                dev = new OtrspDevice(new OtrspSettings { PortName = port, Baud = (int)(_so2rBaud.Value ?? 9600) });
                dev.Open(); owned = true;
            }
            catch (Exception ex) { dev?.Dispose(); new NoticeDialog("SO2R", "Porta non aperta: " + ErrorText.Of(ex)).ShowDialog(this); return; }
        }
        new So2rTestWindow(dev, owned).Show(this);
    }
}

/// <summary>Pannello di prova manuale del dispositivo OTRSP.</summary>
public sealed class So2rTestWindow : Window
{
    readonly OtrspDevice _d;
    readonly TextBox _log = new() { IsReadOnly = true, AcceptsReturn = true, Height = 220, FontFamily = Avalonia.Media.FontFamily.Parse("monospace"), TextWrapping = Avalonia.Media.TextWrapping.NoWrap };

    public So2rTestWindow(OtrspDevice d, bool ownsDevice)
    {
        _d = d;
        Title = "SO2R: prova manuale (OTRSP)"; Width = 560; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        var info = Ui.Text($"Porta {d.Settings.PortName} · {d.Settings.Baud} 8N1. TX1/TX2 non si mandano mentre YA-CONTEST trasmette.", 12, false, "YaMuted");
        info.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        sp.Children.Add(info);
        sp.Children.Add(Bar(("TX1", () => _d.SetTx(1)), ("TX2", () => _d.SetTx(2))));
        sp.Children.Add(Bar(("RX1", () => _d.SetRx(1, OtrspHeadphones.Mono)), ("RX2", () => _d.SetRx(2, OtrspHeadphones.Mono)),
            ("RX1S", () => _d.SetRx(1, OtrspHeadphones.Stereo)), ("RX2S", () => _d.SetRx(2, OtrspHeadphones.Stereo)),
            ("RX1R", () => _d.SetRx(1, OtrspHeadphones.ReverseStereo)), ("RX2R", () => _d.SetRx(2, OtrspHeadphones.ReverseStereo))));
        var aux = new NumericUpDown { Value = 0, Minimum = 0, Maximum = 255, FormatString = "0", MinWidth = 110 };
        var auxBtn = new Button { Content = "AUX1" };
        auxBtn.Click += (_, _) => Do(() => _d.SetAux(1, (int)(aux.Value ?? 0)));
        var auxRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        auxRow.Children.Add(Ui.Text("Uscita AUX1:", 12)); auxRow.Children.Add(aux); auxRow.Children.Add(auxBtn);
        sp.Children.Add(auxRow);
        sp.Children.Add(Bar(("? (ping)", () => Query("")), ("?NAME", () => Query("NAME")), ("?FW", () => Query("FW")), ("?TX", () => Query("TX")), ("?RX", () => Query("RX"))));
        sp.Children.Add(_log);
        var close = new Button { Content = "Chiudi", IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, MinWidth = 110 };
        close.Click += (_, _) => Close();
        sp.Children.Add(close);
        Content = sp;
        d.Log += OnLog;
        Closed += (_, _) => { d.Log -= OnLog; if (ownsDevice) d.Dispose(); };
    }

    void OnLog(string l) => Avalonia.Threading.Dispatcher.UIThread.Post(() => { _log.Text = (_log.Text ?? "") + l + "\n"; _log.CaretIndex = _log.Text.Length; });

    StackPanel Bar(params (string Label, Action Act)[] items)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        foreach (var (label, act) in items)
        {
            var b = new Button { Content = label, MinWidth = 64 };
            b.Click += (_, _) => Do(act);
            sp.Children.Add(b);
        }
        return sp;
    }

    void Do(Action a)
    {
        try { a(); }
        catch (Exception ex) { OnLog("errore: " + ErrorText.Of(ex)); }
    }

    void Query(string k) => _ = _d.QueryAsync(k).ContinueWith(t => OnLog(t.IsFaulted ? "errore: " + ErrorText.Of(t.Exception!.InnerException ?? t.Exception) : t.Result == null ? $"(nessuna risposta a ?{k} entro {_d.Settings.QueryTimeoutMs} ms)" : t.Result.StartsWith('?') && t.Result.Length > 1 ? $"(comando {k} non conosciuto dal dispositivo)" : "ok"));
}
