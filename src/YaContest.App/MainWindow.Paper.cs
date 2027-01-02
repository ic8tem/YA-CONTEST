// YA-CONTEST — GPL-3.0-or-later
// «Modo carta»: nella riga normale si scrive un log fatto sulla carta, ogni QSO con la sua ora e il suo numero. Finché è acceso non si
// trasmette niente, la riga sta su banda e modo scelti dall'operatore e punteggio online e spot non partono. Ciò che legge la radio
// (panadapter, band decoder, stato in rete) continua a seguire la radio vera: FreqKHz, CurrentMode e RadioBand danno quella.
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    readonly PaperMode _paper = new();
    (double KHz, Mode Mode) _rigNow;   // dove sta la radio mentre la riga è sulla carta
    double _paperKHz;                  // frequenza scritta dall'operatore; 0 = sulla carta c'è solo la banda
    string _paperFile = "", _paperTold = "";
    Border? _paperBar;
    readonly StackPanel _paperBox = new() { Orientation = Orientation.Horizontal, Spacing = 10, IsVisible = false };
    readonly TextBlock _paperDate = Ui.Text("Ora UTC", 11, false, "YaMuted"), _paperNrLabel = Ui.Text("Nr tx", 11, false, "YaMuted");
    readonly TextBox _paperTime = new() { Width = 96, Height = 38, FontSize = 20, Watermark = "hhmm" }, _paperNr = new() { Width = 72, Height = 38, FontSize = 20 };
    MenuItem? _paperItem;

    public bool PaperOn => _paper.On;
    /// <summary>La riga che si legge adesso è quella della carta: con SO2R sta sempre sulla radio 1, e la riga dell'altra radio (InLine) resta com'era.</summary>
    bool PaperHere => PaperOn && (!_visiting || !Avalonia.Threading.Dispatcher.UIThread.CheckAccess());
    /// <summary>La banda della radio, anche col modo carta acceso.</summary>
    public string RadioBand => PaperHere ? Band.FromKHz(_rigNow.KHz)?.Name ?? CurrentBand : CurrentBand;

    /// <summary>Comando che col modo carta acceso non ha senso: lo dice. Vero = fermarsi.</summary>
    public bool PaperBlocks()
    {
        if (PaperOn) Toast("Modo carta acceso: la riga serve per la carta. Si spegne col pulsante nella striscia in alto");
        return PaperOn;
    }

    Control PaperBar()
    {
        var off = new Button { Content = "Spegni il modo carta", FontSize = 13, Padding = new Thickness(10, 2), Focusable = false, Margin = new Thickness(12, 0, 0, 0) };
        off.Click += (_, _) => PaperOff();
        var text = new TextBlock { Text = PaperMode.Banner, Foreground = Brushes.Black, FontSize = 15, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(off, Dock.Right); dp.Children.Add(off); dp.Children.Add(text);
        _paperBar = new Border { Child = new ThemeVariantScope { RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light, Child = dp }, Background = new SolidColorBrush(Color.Parse("#FF9800")), IsVisible = false };
        DockPanel.SetDock(_paperBar, Dock.Top);
        return _paperBar;
    }

    /// <summary>Ora e numero del QSO scritto sulla carta, prima del nominativo; si vedono solo col modo carta acceso.</summary>
    Control PaperBox()
    {
        static StackPanel Field(TextBlock label, TextBox box) => new() { Spacing = 2, Children = { label, box } };
        foreach (var b in new[] { _paperTime, _paperNr }) { b.FontFamily = Ui.Mono; StyleInput(b); }
        ToolTip.SetTip(_paperTime, "Ora del QSO in UTC: 1805 o 18:05. Per un altro giorno anche la data: 2026-10-24 18:05. Resta per il QSO seguente");
        ToolTip.SetTip(_paperNr, "Progressivo mandato, com'è scritto sulla carta. Dopo ogni QSO si propone il seguente");
        _paperBox.Children.Add(Field(_paperDate, _paperTime)); _paperBox.Children.Add(Field(_paperNrLabel, _paperNr));
        _paperTime.TextChanged += (_, _) => { ShowPaperDate(); if (PaperOn) OnExchangeChanged(); };
        _paperNr.TextChanged += (_, _) => { if (PaperOn) UpdateSentInfo(); };
        void Move(TextBox box, KeyEventArgs e)
        {
            if (e.Key is not (Key.Enter or Key.Space or Key.Tab)) return;
            if (e.Key == Key.Space && (box.Text ?? "").Contains('-')) return;   // fra la data e l'ora
            e.Handled = true;
            // Tab passa anche dal numero, che di solito va avanti da solo
            if (box == _paperTime && e.Key == Key.Tab && _paperNrLabel.IsVisible) { _paperNr.Focus(); _paperNr.SelectAll(); }
            else _call.Focus();
        }
        foreach (var b in new[] { _paperTime, _paperNr }) b.AddHandler(KeyDownEvent, (_, e) => Move(b, e), RoutingStrategies.Tunnel);
        return _paperBox;
    }

    void ShowPaperDate() => _paperDate.Text = _paper.At(_paperTime.Text, DateTime.UtcNow) is { } t ? $"UTC del {t:dd/MM}" : "Ora UTC";

    void ShowPaper()
    {
        if (_paperBar != null) _paperBar.IsVisible = PaperOn;
        _paperBox.IsVisible = PaperOn; _paperNr.IsVisible = _paperNrLabel.IsVisible = SendsSerial;
        if (_paperItem != null) _paperItem.Header = PaperLabel();
        ShowEsm();
    }

    string PaperLabel() => $"Modo carta, per scrivere un log fatto sulla carta: {(PaperOn ? "acceso — spegni" : "spento — accendi")}";

    void TogglePaper()
    {
        if (PaperOn) { PaperOff(); return; }
        if (_session is not { } s) { Toast("Apri prima un contest"); return; }
        if (Refused() || PaperLineBusy()) return;
        if (_qtc.Active) { Toast("Chiudi prima i QTC, poi accendi il modo carta"); return; }
        StopSending();
        if (_line == 2 && !FocusLine(1)) return;   // SO2R: la carta sta nella prima riga
        _rigNow = (_freqKHz, _mode); _paperFile = s.FilePath; _paperTold = "";
        _paper.Start(s.Log.Count == 0 ? null : s.Log.Max(q => q.TimeUtc));
        _paperTime.Text = ""; _paperNr.Text = "";
        PaperGo(CurrentBand);
        PaperPropose(0, CurrentBand); ShowPaperDate(); ShowPaper();
        Services?.PaperChanged();
        Toast("Modo carta: scegli banda e modo, scrivi l'ora di ogni QSO. Resta acceso finché non lo spegni");
        _paperTime.Focus();
    }

    /// <summary>Un QSO a metà nella riga cambierebbe ora, banda e numero: prima si finisce o si cancella.</summary>
    bool PaperLineBusy()
    {
        if (EntryCall.Length == 0 && !_txWait) return false;
        Toast("C'è un nominativo nella riga: registra il QSO o cancellalo (Alt+W), poi riprova"); _call.Focus();
        return true;
    }

    /// <param name="newLog">Si sta aprendo un altro log: la riga si pulisce e basta.</param>
    void PaperOff(bool newLog = false)
    {
        if (!PaperOn || !newLog && PaperLineBusy()) return;
        if (newLog) Wipe();
        _paper.Stop();
        SetRadio(_rigNow.KHz, _rigNow.Mode);
        _layout = ""; ApplyLayout(Bounds.Width);
        BuildExchangeFields(CallText); PrefillRst();
        ShowPaper();
        Services?.PaperChanged();
        Toast("Modo carta spento: banda e modo sono di nuovo quelli della radio");
        _call.Focus();
    }

    /// <summary>Cambio di banda chiesto dall'operatore: col modo carta cambia la riga, non la radio.</summary>
    void GoBand(string band) { if (PaperOn) PaperGo(band); else Services?.QsyBand(band); }

    void PaperGo(string band)
    {
        if (Band.FromName(band) is not { } b) return;
        bool moved = band != CurrentBand;
        _paperKHz = 0; PaperTo(AppServices.DefaultFreq(b, _mode));
        if (moved && _session?.SerialPerBand == true) PaperPropose(0, band);
    }

    /// <summary>Frequenza scritta nel campo del nominativo.</summary>
    void PaperFreq(double khz)
    {
        if (Band.FromKHz(khz) is not { } b) { Toast("Frequenza fuori dalle bande: scrivila in kHz"); return; }
        bool moved = b.Name != CurrentBand;
        _paperKHz = khz; PaperTo(khz);
        if (moved && _session?.SerialPerBand == true) PaperPropose(0, b.Name);
    }

    void PaperTo(double khz)
    {
        _freqKHz = khz;
        RefreshRadio(); OnCallChanged(); _spots.Render(CurrentBand);
    }

    string PaperFreqText => _paperKHz > 0 ? _paperKHz.ToString("0.00", CultureInfo.InvariantCulture) : char.IsDigit(CurrentBand[^1]) ? CurrentBand + " m" : CurrentBand;

    /// <summary>Il contatore di adesso e il numero che ha già il QSO nella riga: chi aggiunge un QSO a mano non glielo prende.</summary>
    internal ManualNumber NumberNow(string band)
    {
        int next = _session!.NextSerial(band);
        bool busy = !PaperOn && EntryCall.Length >= 3 && SendsSerial && !NetSerials && (!_session.SerialPerBand || band == CurrentBand);
        return new(next, HasReservation(band) ? _resNr : busy ? next : 0, _session.SerialPerBand);
    }

    int? PaperNrTyped => int.TryParse((_paperNr.Text ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var n) && n > 0 ? n : null;
    int PaperSentNr(string band) => SendsSerial && PaperNrTyped is int n ? n : ManualQso.Free(NumberNow(band));

    /// <param name="after">Numero appena registrato, 0 = nessuno.</param>
    void PaperPropose(int after, string band)
    {
        if (_session is { } s && SendsSerial) _paperNr.Text = ManualQso.After(after, NumberNow(band), s.Mine, band).ToString("000", CultureInfo.InvariantCulture);
    }

    /// <summary>Ora o numero da sistemare: lo dice e il QSO non si registra. Un dubbio solo la prima volta: al secondo Invio passa.</summary>
    bool PaperHold()
    {
        if (!PaperOn || _session is not { } s) return false;
        var now = DateTime.UtcNow; string why;
        if (_paper.At(_paperTime.Text, now) is not { } utc) { why = ManualQso.BadTime; _paperTime.Focus(); _paperTime.SelectAll(); }
        else if (SendsSerial && PaperNrTyped == null) { why = ManualQso.BadNumber; _paperNr.Focus(); _paperNr.SelectAll(); }
        else
        {
            var band = CurrentBand;
            var l = new[] { ManualQso.Future(utc, now), SendsSerial ? ManualQso.NumberWarning(NumberNow(band), PaperNrTyped!.Value, s.Mine, band) : null }.Where(x => x != null).ToList();
            var sig = $"{EntryCall}|{utc:o}|{_paperNr.Text}|{band}";
            if (l.Count == 0 || _paperTold == sig) return false;
            _paperTold = sig; why = string.Join(" · ", l) + " — Invio di nuovo per registrare";
        }
        _info2.Text = "⚠ " + why; _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
        return true;
    }

    /// <summary>Registra il QSO della carta: niente audio, niente domande sul CAT; l'ora resta scritta per il seguente.</summary>
    void PaperLog(UnfinishedQso? taken)
    {
        if (PaperHold()) return;
        var s = _session!;
        var q = s.Add(Candidate());
        Services?.OnQsoLogged(q, late: true);
        TodoDone(q, taken);
        if (s.Log.Count % 10 == 0) BackupLog();
        _paper.Logged(q.TimeUtc); _paperTold = "";
        PaperPropose(q.SentNr, q.Band);
        Wipe();
        _paperTime.Focus(); _paperTime.SelectAll();
        AskCode(q);
    }

    /// <summary>QSO della finestra «Aggiungi un QSO…», già controllato.</summary>
    internal void AddManual(Qso q)
    {
        if (_session is not { } s) return;
        // quello nella riga mostra già il suo numero, e può averlo già mandato: lo tiene
        if (!PaperOn && EntryCall.Length >= 3 && SendsSerial && !NetSerials && !HasReservation(CurrentBand)) Reserve(NextNr(CurrentBand), CurrentBand);
        q.Radio = _s.MultiOpEnabled ? _s.MultiOpTx : s.Tx;
        s.Add(q);
        Services?.OnQsoLogged(q, late: true);
        TodoDone(q, null);
        AskCode(q);
    }

    internal bool AsksSerial => SendsSerial;
    /// <summary>Banda e modo della riga sono CurrentBand e questo, anche col modo carta; CurrentMode è il modo della radio.</summary>
    internal Mode EntryMode => _mode;
}
