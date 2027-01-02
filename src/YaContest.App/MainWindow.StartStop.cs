// YA-CONTEST — GPL-3.0-or-later
// Avvio: impostazioni illeggibili e log dell'ultima volta che non si trova (ci si ferma e si chiede, il suo percorso non si dimentica).
// Chiusura: si chiede solo in gara, in trasmissione o con un QSO scritto a metà; mai quando si spegne il PC o si installa un aggiornamento.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Update;

namespace YaContest.App;

public sealed partial class MainWindow
{
    // ------------------------------------------------------------------ avvio
    bool LastLogGone() => StartStop.LogGone(_s.LastLogFile, _s.LastLogSeen, Settings.LogDir, File.Exists);

    /// <summary>Dopo l'apertura della finestra, prima della guida: ciò che va detto o chiesto subito, una finestra alla volta.</summary>
    async Task AskAtStart(bool gone)
    {
        Settings.SaveFailed += ex => { Diagnostics.Write("Salvataggio impostazioni", ex); Toast("⚠ Impostazioni non salvate: " + ErrorText.Of(ex)); };
        if (Settings.LoadProblem() is { } bad)
        {
            Diagnostics.Write("Impostazioni: " + bad, null);
            await new NoticeDialog("Impostazioni non lette", bad).ShowDialog(this);
        }
        if (Settings.MessagesProblem() is { } lost)
        {
            Diagnostics.Write("Messaggi: " + lost, null);
            await new NoticeDialog("Messaggi non letti", lost).ShowDialog(this);
        }
        if (Settings.StationsProblem() is { } list)
        {
            Diagnostics.Write("Stazioni: " + list, null);
            await new NoticeDialog("Elenco delle stazioni non letto", list).ShowDialog(this);
        }
        if (_s.SecretsProblem() is { } keys) { _s.Save(); await new NoticeDialog("Password da riscrivere", keys).ShowDialog(this); }
        await TellProfileMove();
        if (await TrialAtStart()) return;
        await TellOldWindows();
        if (gone) { if (await AskMissingLog()) StageAtStart(); }
        else if (_s.MissingLog.Length > 0 && File.Exists(_s.MissingLog)) await LogIsBack();
    }

    /// <summary>Windows 7, 8 e 8.1: fino a quando arrivano le novità. Al massimo una volta al mese, mai in gara.</summary>
    async Task TellOldWindows()
    {
        if (!OldWindows.Tell(OldWindows.IsHere, _s.OldWindowsNotice, _s.OldWindowsTold, DateTime.UtcNow, ContestForUpdate())) return;
        _s.OldWindowsTold = DateTime.UtcNow; _s.Save();
        await new NoticeDialog("YA-CONTEST su questo Windows", OldWindows.Text(DateTime.UtcNow), "Non dirlo più", () => { _s.OldWindowsNotice = false; _s.Save(); }, false).ShowDialog(this);
    }

    /// <summary>Il log dell'ultima volta non si trova: si aspetta la scelta dell'operatore. Vero se alla fine si è aperto quello.</summary>
    async Task<bool> AskMissingLog()
    {
        string id = _s.LastContest, file = _s.LastLogFile;
        _s.MissingLog = file; _s.Save();   // comunque vada a finire, quando torna lo si propone
        while (true)
        {
            var d = new MissingLogDialog(file);
            await d.ShowDialog(this);
            switch (d.Choice)
            {
                case MissingLogChoice.Found: _s.MissingLog = ""; return OpenContest(id, file);
                case MissingLogChoice.Pick: await OpenLogFile(); break;
                case MissingLogChoice.New: await PickContest(); break;
                default: Toast("Nessun log aperto: riaprilo da File › Apri log"); return false;
            }
            if (_session is not { } s) continue;   // ci ha ripensato: si torna alla domanda
            // lo stesso log trovato in un altro posto (la chiavetta ha cambiato lettera) non manca più
            if (Path.GetFileName(s.FilePath).Equals(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase)) { _s.MissingLog = ""; _s.Save(); }
            return false;
        }
    }

    /// <summary>È tornato il log che a un avvio di prima non si trovava: si propone una volta sola.</summary>
    async Task LogIsBack()
    {
        var f = _s.MissingLog; _s.MissingLog = ""; _s.Save();
        if (_session is { } s && string.Equals(Path.GetFullPath(s.FilePath), Path.GetFullPath(f), StringComparison.OrdinalIgnoreCase)) return;
        await new NoticeDialog("Il log di prima è tornato", $"Il log che non si trovava adesso c'è:\n{f}\n\nSe non lo apri adesso resta lì: File › Apri log.", "Apri quel log", () => OpenLog(f)).ShowDialog(this);
    }

    // ------------------------------------------------------------------ chiusura
    bool _closeOk, _closeAsking;

    /// <summary>Chiusura decisa dal programma (aggiornamento che poi lo riapre): niente domande.</summary>
    public void CloseNow() { _closeOk = true; Close(); }

    /// <summary>Falso = la chiusura è ferma in attesa della risposta; con «Chiudi» riparte da sola.</summary>
    bool MayClose(WindowClosingEventArgs e)
    {
        if (_closeOk || e.CloseReason == WindowCloseReason.OSShutdown) return true;
        var why = StartStop.BeforeClosing(ContestRunningNow(), Services is { } v && (v.Transmitting || v.RadioOnAir), EntryCall);
        if (why.Count == 0) return true;
        e.Cancel = true;
        if (!_closeAsking) AskClose(why);
        return false;
    }

    async void AskClose(List<string> why)
    {
        _closeAsking = true;
        try
        {
            var d = new CloseDialog(why);
            await d.ShowDialog(this);
            if (d.Yes) CloseNow(); else _call.Focus();
        }
        catch (Exception ex) { Diagnostics.Write("Chiusura", ex); }
        finally { _closeAsking = false; }
    }
}

public enum MissingLogChoice { None, Found, Pick, New }

public sealed class MissingLogDialog : Window
{
    public MissingLogChoice Choice { get; private set; }

    public MissingLogDialog(string file)
    {
        Title = "Log non trovato"; Width = 560; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 12 };
        TextBlock T(string t, bool bold = false) { var b = Ui.Text(t, 14, bold, "YaText"); b.TextWrapping = TextWrapping.Wrap; sp.Children.Add(b); return b; }
        T("Il log dell'ultima volta non si trova:");
        T(file, true);
        T("Forse la chiavetta, il disco di rete o il cloud non sono ancora pronti. Finché non scegli non si apre nessun log, e questo non si dimentica.");
        var still = T("Ancora non si trova.", true); still.IsVisible = false; still.Res(TextBlock.ForegroundProperty, "YaDupe");
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        Button Btn(string t) { var b = new Button { Content = t, MinWidth = 110 }; row.Children.Add(b); return b; }
        void Done(MissingLogChoice c) { Choice = c; Close(); }
        var again = Btn("Riprova"); again.IsDefault = true;
        again.Click += async (_, _) =>
        {
            // un disco di rete spento può metterci mezzo minuto a rispondere
            again.IsEnabled = false; still.IsVisible = false;
            bool ok = await Task.Run(() => File.Exists(file));
            again.IsEnabled = true;
            if (!IsVisible) return;
            if (ok) Done(MissingLogChoice.Found); else { still.IsVisible = true; again.Focus(); }
        };
        Btn("Scegli il log").Click += (_, _) => Done(MissingLogChoice.Pick);
        Btn("Comincia un log nuovo").Click += (_, _) => Done(MissingLogChoice.New);
        sp.Children.Add(row);
        Content = sp;
        Opened += (_, _) => again.Focus();
    }
}

/// <summary>Domanda prima di chiudere. Di serie si resta: Invio ed Esc non chiudono.</summary>
public sealed class CloseDialog : Window
{
    public bool Yes { get; private set; }

    public CloseDialog(IEnumerable<string> why)
    {
        Title = "Chiudere YA-CONTEST?"; Width = 480; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
        foreach (var w in why) { var t = Ui.Text(w, 15, false, "YaText"); t.TextWrapping = TextWrapping.Wrap; sp.Children.Add(t); }
        var yes = new Button { Content = "Chiudi (C)", MinWidth = 110 };
        var no = new Button { Content = "Resta (R)", MinWidth = 110, IsDefault = true, IsCancel = true };
        yes.Click += (_, _) => { Yes = true; Close(); }; no.Click += (_, _) => Close();
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        row.Children.Add(yes); row.Children.Add(no); sp.Children.Add(row);
        Content = sp;
        KeyDown += (_, e) =>
        {
            if (e.KeyModifiers is not (KeyModifiers.None or KeyModifiers.Alt) || e.Key is not (Key.C or Key.R)) return;
            Yes = e.Key == Key.C; e.Handled = true; Close();
        };
        Opened += (_, _) => no.Focus();
    }
}
