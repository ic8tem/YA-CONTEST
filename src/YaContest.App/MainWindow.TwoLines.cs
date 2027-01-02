// YA-CONTEST — GPL-3.0-or-later
// SO2R: la seconda riga d'inserimento, il fuoco fra le due (asterisco del tastierino, Su/Giù, clic) e quello che le due hanno in comune.
// La riga si crea solo se la seconda radio è accesa; senza, questi metodi tornano subito.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Model;
using YaContest.Core.So2r;

namespace YaContest.App;

public sealed partial class MainWindow
{
    readonly Border _row2 = new() { IsVisible = false, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 4, 0, 0) };
    readonly TextBlock _tag1 = Ui.Text("", 12, true), _tag2 = Ui.Text("", 12, true);
    So2rSerials? _serials2;

    /// <summary>Quello che la finestra mostra, mentre per un attimo i campi sono dell'altra riga: chi legge da un altro thread (controlli prima di trasmettere) vede questo.</summary>
    sealed record FocusView(double KHz, Mode Mode, string Band);
    volatile FocusView? _shown;
    FocusView? Elsewhere => _shown is { } s && !Dispatcher.UIThread.CheckAccess() ? s : null;

    /// <summary>Frequenza di trasmissione in split della radio di questa riga; null senza split.</summary>
    double? SplitTx => _visiting ? Services?.OtherSplitTxKHz : Services?.SplitTxKHz;

    /// <summary>Progressivi delle due righe; con più PC in rete li dà la postazione principale.</summary>
    So2rSerials TwoSerials => _serials2 ??= new(b => _session!.NextSerial(b),
        (b, n) => _session is { } s && s.Log.Any(q => q.SentNr == n && (!s.SerialPerBand || q.Band == b) && (s.Engine.Group == null || s.Engine.IsMine(q))),
        () => _session?.SerialPerBand == true);

    /// <summary>La seconda radio è accesa o spenta (a ogni avvio degli apparati). Riaccesa dopo un cambio d'impostazioni, la riga resta com'era.</summary>
    public void SecondLine(bool on)
    {
        if (on == (_other != null)) return;
        if (!on)
        {
            bool back = _line == 2;
            if (back) SwapLine();
            _other = null; _serials2 = null; _row2.Child = null; _row2.IsVisible = _tag1.IsVisible = false;
            if (back) LineShown(cursor: true);
            return;
        }
        _row2.Res(Border.BorderBrushProperty, "YaBorder");
        _other = new EntrySlot { Run = false, FreqKHz = _freqKHz, Mode = _mode, LastBand = CurrentBand };
        InLine(2, () =>
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            row.Children.Add(Labeled("Nominativo", _call)); row.Children.Add(_exchPanel);
            var info = new WrapPanel();
            foreach (var t in new[] { _info1, _info2, _info3 }) { t.Margin = new Thickness(2, 0, 12, 0); info.Children.Add(t); }
            var all = new StackPanel { Spacing = 4 };
            foreach (var c in new Control[] { _tag2, row, _lineInfo, info, _waitBar }) { Ui.Detach(c); all.Children.Add(c); }
            _row2.Child = all;
            StyleInput(_call, true); HookLine();
            BuildExchangeFields(""); PrefillRst();
        });
        _row2.IsVisible = _tag1.IsVisible = true;
        ShowOther();
    }

    /// <summary>Gli apparati si chiudono: il fuoco torna alla prima radio. Le righe restano, la seconda se ne va se la radio 2 non si riapre.</summary>
    public void FirstLine() { if (_other != null && _line == 2) { StopCqLoop(); SwapLine(); LineShown(cursor: true); } }

    void OtherLine(Action a) { if (_other != null) InLine(So2rFocus.Other(_line), a); }

    /// <summary>È stato aperto un altro log: la riga senza fuoco riparte vuota, coi campi del contest nuovo.</summary>
    void NewLogForOther()
    {
        _serials2?.Clear();
        OtherLine(() => { ClearForNewStation(); _call.Text = ""; _resNr = 0; BuildExchangeFields(""); PrefillRst(); });
    }

    // ------------------------------------------------------------------ fuoco
    /// <summary>Tastiera, clic e cuffie all'altra radio. In trasmissione no: il messaggio è partito con la radio di adesso.</summary>
    /// <param name="cursor">Falso se il cursore è già dove deve stare (clic in una casella).</param>
    bool FocusLine(int radio, bool cursor = true)
    {
        if (_other == null || _visiting || radio == _line || PaperBlocks() || Services?.FocusRadio(radio) != true) return false;
        StopCqLoop();
        SwapLine();
        Services.FocusMoved();
        LineShown(cursor);
        return true;
    }

    /// <summary>Pannelli, band map, tasti F e striscia della radio mostrano la riga che ha il fuoco adesso.</summary>
    void LineShown(bool cursor)
    {
        ApplyLayout(Bounds.Width);
        RefreshRadio(); ShowStack();
        if (_session != null) { _check.Update(CallText.Trim().ToUpperInvariant()); if (_qtc.Active) _qtc.Refresh(); }
        _map.SetCurrent(_lastEv?.CqZone ?? 0, _lastEv?.ItuZone ?? 0);
        _spots.Render(CurrentBand); TimesTick();
        if (cursor) { _call.Focus(); _call.CaretIndex = _call.Text?.Length ?? 0; }
    }

    /// <summary>Il cursore è arrivato in una casella della riga di quella radio. Falso: il fuoco non può cambiare adesso e il cursore è tornato indietro.</summary>
    bool Reach(int line)
    {
        if (_other == null || _visiting || line == _line || FocusLine(line, cursor: false)) return true;
        _call.Focus();
        return false;
    }

    /// <summary>Asterisco del tastierino: l'altra radio. Su e Giù, nelle righe: la radio sopra e quella sotto.</summary>
    bool LineKey(KeyEventArgs e)
    {
        if (_other == null || e.KeyModifiers != KeyModifiers.None) return false;
        var tb = FocusManager?.GetFocusedElement() as TextBox;
        bool entry = tb != null && (tb == _call || tb == _sentRstBox || _exch.Contains(tb));
        switch (e.Key)
        {
            case Key.Multiply when entry || tb == null: FocusLine(So2rFocus.Other(_line)); return true;
            case Key.Down when entry && _line == 1: FocusLine(2); return true;
            case Key.Up when entry && _line == 2: FocusLine(1); return true;
            default: return false;
        }
    }

    // ------------------------------------------------------------------ riga senza fuoco
    /// <summary>La radio senza fuoco ha cambiato frequenza o modo: lo sa solo la sua riga.</summary>
    public void OtherRadio(double khz, Mode? mode)
    {
        OtherLine(() =>
        {
            var band = CurrentBand;
            _freqKHz = khz;
            if (mode is { } m && m != _mode) { _mode = m; PrefillRst(); }
            if (CurrentBand != band) OnCallChanged();
        });
        ShowOther();
    }

    /// <summary>Etichette delle due righe; progressivo e frequenza del CQ di quella senza fuoco.</summary>
    void ShowOther()
    {
        if (_other == null || _visiting) return;
        OtherLine(RefreshRadio);
        Tag(_line); OtherLine(() => Tag(_line, false));
    }

    void Tag(int radio, bool focus = true)
    {
        var t = radio == 1 ? _tag1 : _tag2;
        t.Text = (focus ? "▶ " : "") + FormattableString.Invariant($"Radio {radio} · {_freqKHz:0.0} {_mode}") + (_run ? " · RUN" : " · S&P");
        t.Res(TextBlock.ForegroundProperty, focus ? "YaMult" : "YaMuted");
    }
}
