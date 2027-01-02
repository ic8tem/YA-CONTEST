// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore nella finestra principale: riquadro «TX VIETATO», striscia della rete caduta.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TxBanBanner _txBan = new();

    public void ShowTxBan(TxBan? ban) => _txBan.Ban = ban;

    // ------------------------------------------------------------------ linea con le altre postazioni
    readonly TextBlock _netLine = Ui.Text("", 12, false, "YaBarText");

    /// <summary>«Rete cifrata, 45 ms» vicino all'orologio; in grassetto se non è cifrata. Vuoto = niente.</summary>
    public void ShowNetLine(string text)
    {
        if ((_netLine.Text ?? "") == text) return;
        _netLine.Text = text; _netLine.IsVisible = text.Length > 0;
        _netLine.FontWeight = text.Contains("NON") ? FontWeight.Bold : FontWeight.Normal;
        ToolTip.SetTip(_netLine, "Collegamento con le altre postazioni e tempo di andata e ritorno. Il dettaglio è nella finestra Postazioni in rete (Alt+J)");
    }

    /// <summary>La trasmissione è stata fermata perché il permesso della principale è scaduto.</summary>
    public void TxLost(string why) { StopCqLoop(); Toast("TX fermata: " + why); }

    // ------------------------------------------------------------------ striscia della rete
    readonly TextBlock _netText = new() { Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
    readonly StackPanel _netButtons = new() { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(12, 0, 0, 0) };
    Border? _netBar;

    Control NetBar()
    {
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(_netButtons, Dock.Right); dp.Children.Add(_netButtons); dp.Children.Add(_netText);
        // tema scuro qui dentro: sull'arancio scuro le scritte scure dei pulsanti non si leggono
        _netBar = new Border { Child = new ThemeVariantScope { RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark, Child = dp }, Background = new SolidColorBrush(Color.Parse("#B34700")), IsVisible = false };
        DockPanel.SetDock(_netBar, Dock.Top);
        return _netBar;
    }

    /// <summary>Avviso di rete fisso in alto, coi suoi pulsanti (senza azione = non si vede); testo vuoto = niente striscia.</summary>
    public void ShowNetBar(string text, params (string Label, Action? Do)[] buttons)
    {
        if (_netBar == null || (_netText.Text ?? "") == text) return;
        _netText.Text = text; _netBar.IsVisible = text.Length > 0;
        _netButtons.Children.Clear();
        foreach (var (label, act) in buttons)
        {
            if (act == null) continue;
            var b = new Button { Content = label, FontSize = 12, Padding = new Thickness(10, 2), Focusable = false };   // il cursore resta nel nominativo
            b.Click += (_, _) => act();
            _netButtons.Children.Add(b);
        }
    }

    public void AskBecomeMaster(string master, DateTime since, Action yes) => _ = new NoticeDialog("Diventa principale",
        $"{(master.Length > 0 ? "La postazione principale " + master : "La postazione principale")} non risponde dalle {since:HH:mm} UTC.\n\nSe confermi, da adesso:\n"
        + "• i progressivi e i permessi di trasmettere li dà questo PC;\n"
        + "• le altre postazioni della rete locale si collegano qui da sole (fuori dalla rete locale va cambiato l'indirizzo in Impostazioni › Rete);\n"
        + "• i QSO fatti intanto da ognuno si uniscono, senza doppioni;\n"
        + "• i progressivi ripetuti nel frattempo vengono segnalati, mai cambiati;\n"
        + "• quando la principale di prima torna, si accorge che ce n'è già una e chiede che cosa fare.\n\n"
        + "Fallo su un PC solo.", "Diventa principale", yes).ShowDialog(this);

    // ------------------------------------------------------------------ postazioni e messaggi
    NetWindow? _netWin;

    /// <summary>Alt+J, Alt+I: apre o chiude la finestra delle postazioni.</summary>
    void ToggleNetWindow() { if (_netWin != null) _netWin.Close(); else OpenNetWindow(true); }

    /// <summary>Alt+G: la apre se serve, col cursore nel messaggio.</summary>
    void WriteNetMessage() { OpenNetWindow(true); _netWin!.WriteMessage(); }

    void OpenNetWindow(bool activate)
    {
        if (_netWin != null) return;
        var w = _netWin = new NetWindow(this) { ShowActivated = activate };
        w.Closed += (_, _) => { if (_netWin == w) _netWin = null; };
        w.Show(this);
    }

    /// <summary>Messaggio nuovo: la finestra compare senza prendere i tasti. Falso se è chiusa e l'operatore non vuole che si apra da sola.</summary>
    public bool ShowNetMessage(bool open = true)
    {
        if (_netWin is { WindowState: WindowState.Minimized } && open && _s.NetPopup) _netWin.Close();   // ridotta a icona non si vedrebbe
        if (_netWin == null && open && _s.NetPopup) OpenNetWindow(false);
        _netWin?.FillMessages();
        return _netWin != null;
    }

    // ------------------------------------------------------------------ CLEARLOG
    /// <summary>Da una secondaria CLEARLOG non si può: svuoterebbe il log di tutti. Lo spiega; vero se è così.</summary>
    bool ClearLogDenied()
    {
        if (!_s.MultiOpEnabled || _s.MultiOpMaster) return false;
        _ = new NoticeDialog("CLEARLOG solo dalla postazione principale",
            "Con più postazioni in rete il log è uno solo: svuotarlo da qui lo svuoterebbe a tutti. CLEARLOG si può dare solo dalla postazione principale.\n\n"
            + "Per ricominciare solo su questo PC apri un log nuovo (File › Nuovo contest), oppure togli la spunta a «Collega più postazioni» in Impostazioni › Rete.").ShowDialog(this);
        return true;
    }

    /// <summary>Svuota il log dopo averne fatto una copia; senza copia non tocca niente.</summary>
    void ClearLog(ContestSession s)
    {
        string copy = "";
        try { if (s.Log.Count + s.Qtcs.Count > 0) copy = s.CopyBeforeClear(); }
        catch (Exception ex)
        {
            Diagnostics.Write("CLEARLOG", ex);
            _ = new NoticeDialog("Log non cancellato", "La copia del log non è riuscita, quindi non è stato cancellato niente: " + ErrorText.Of(ex)).ShowDialog(this);
            return;
        }
        s.Clear(q => Services?.OnQsoDeleted(q));   // i QTC vanno in rete da soli (QtcsChanged)
        Toast(copy.Length > 0 ? $"Log cancellato. La copia è {copy}" : "Log già vuoto");
    }

    JoinDialog? _joinDlg;

    /// <summary>I due log non sembrano della stessa gara: l'operatore di questa postazione sceglie. <paramref name="still"/>: la domanda vale ancora.</summary>
    public void AskJoin(LogDifference d, string master, Func<bool> still, Action<JoinChoice> done)
    {
        _joinDlg?.Drop();   // domanda di una connessione caduta
        var dlg = _joinDlg = new JoinDialog(d, master, Path.GetFileName(_session?.FilePath ?? ""));
        dlg.Closed += (_, _) => { if (_joinDlg == dlg) _joinDlg = null; if (!dlg.Dropped && still()) done(dlg.Choice); };
        _ = dlg.ShowDialog(this);
    }

    /// <summary>Un log vuoto per lo stesso contest, coi dati di quello aperto; quello di adesso resta dov'è, intatto.</summary>
    public bool NewEmptyLog(string call)
    {
        if (_session is not { } s) return false;
        try
        {
            var h = (s.Header ?? _s.HeaderForLog(s.Def.Id)).ForNewLog(s.OwnCalls == null ? call : "");   // dove ognuno usa il suo nominativo resta il proprio
            var file = FreeName(Path.Combine(Settings.LogDir, LogNames.NewLog(s.Def.Id, h.Call, h.Locator, DateTime.UtcNow)));
            ContestSession.Create(file, s.Def.Id, h);
            if (!OpenContest(s.Def.Id, file)) return false;   // l'avviso l'ha già dato lui
            Toast("Log nuovo: " + Path.GetFileName(file));
            return true;
        }
        catch (Exception ex) { Toast("Log nuovo non creato: " + ErrorText.Of(ex)); return false; }
    }

    public void ShowSerialClashes(IReadOnlyList<SerialClash> list) => _ = new NoticeDialog("Progressivi ripetuti",
        "Mentre la rete era caduta questi progressivi sono stati mandati da più postazioni. Nel log restano così: i corrispondenti hanno copiato quelli.\n\n"
        + string.Join("\n", list.Take(30)) + (list.Count > 30 ? $"\n… e altri {list.Count - 30}" : "")).ShowDialog(this);

    /// <summary>
    /// L'altra radio deve mandare un messaggio di QSO: il CQ di questa si ferma. Con più operatori quello automatico resta acceso, aspetta la
    /// fine del QSO e riprende da solo; con un operatore solo (<paramref name="one"/>) riprende quando vuole lui.
    /// </summary>
    public void CqPreempted(string other, bool one)
    {
        if (!one && CqLoopOn) { Toast($"CQ fermato: {other} è in QSO. Riprende da solo quando ha finito"); return; }
        StopCqLoop();
        Toast(!one ? $"CQ fermato: {other} manda il messaggio di un QSO. F1 per riprendere" : $"CQ fermato: l'altra radio ({other}) manda il messaggio di un QSO. F1 per riprendere");
    }
}
