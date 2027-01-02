// YA-CONTEST — GPL-3.0-or-later
// QTC ricevuti, o mandati, e non ancora salvati, per il riquadro (Ctrl+Z) e la finestra (Alt+Q): di quale stazione sono, che cosa farne
// quando si chiude o si passa a un'altra, e la loro copia accanto al log se il programma si chiude a serie aperta.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public enum QtcChoice { Continue, Save, Delete }

/// <summary>«Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» Invio ed Esc continuano a copiare: niente si perde per sbaglio.</summary>
public sealed class QtcKeepDialog : Window
{
    public QtcChoice Choice { get; private set; }

    public QtcKeepDialog(string question, bool canSave, bool sent = false)
    {
        Title = sent ? "QTC mandati" : "QTC ricevuti"; Width = 480; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        Button B(string text, QtcChoice c)
        {
            var b = new Button { Content = text, MinWidth = 90 };
            b.Click += (_, _) => { Choice = c; Close(); };
            return b;
        }
        var save = B("Salva", QtcChoice.Save); save.IsEnabled = canSave;
        var go = B(sent ? "Continua a mandare" : "Continua a copiare", QtcChoice.Continue); go.IsDefault = go.IsCancel = true;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(save); buttons.Children.Add(B("Cancella", QtcChoice.Delete)); buttons.Children.Add(go);
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 12 };
        sp.Children.Add(new TextBlock { Text = question, TextWrapping = TextWrapping.Wrap, FontSize = 14 });
        sp.Children.Add(buttons);
        Content = sp;
        KeyDown += (_, e) => { if (e.Key == Key.Escape) { e.Handled = true; Close(); } };
        Opened += (_, _) => go.Focus();
    }
}

/// <summary>Una serie aperta: quella che si riceve, o (con «picks») quella già trasmessa.</summary>
sealed class QtcReceipt
{
    readonly MainWindow _w;
    readonly Window _owner;
    readonly string _ext;
    readonly Func<(string Group, List<QtcRowData> Rows)?> _read;
    readonly Func<string> _with;
    readonly Action _clear, _moved;
    readonly Action<string> _put;
    readonly Func<List<QtcPick>>? _picks;   // serie mandata: i QSO delle righe
    bool Sent => _picks != null;
    readonly DispatcherTimer _save = new() { Interval = TimeSpan.FromSeconds(1) }, _settle = new() { Interval = TimeSpan.FromSeconds(1.2) };
    ContestSession? _session;
    string _from = "", _band = "";
    double _khz;
    Mode _mode;
    bool _bound, _asking;

    /// <summary>Righe rimaste dall'ultima volta: tornano nelle caselle alla prossima apertura.</summary>
    public QtcDraft? Parked { get; private set; }
    /// <summary>Si sta decidendo di chi sono le righe, o che cosa farne: il testo che arriva aspetta.</summary>
    public bool Busy => _asking || _settle.IsEnabled;
    /// <summary>Stazione delle righe nelle caselle: chi le manda, o a chi sono state mandate; "" se non ce ne sono.</summary>
    public string From => Draft() == null ? "" : _from;
    /// <summary>Finita la domanda, o decisa la stazione.</summary>
    public Action? Resume { get; set; }

    /// <param name="read">Serie e righe nelle caselle; null se non si sta ricevendo (serie mandata: se non è ancora partito niente).</param>
    /// <param name="with">Nominativo nel campo.</param>
    /// <param name="clear">Svuota le caselle.</param>
    /// <param name="moved">Righe di prima sistemate: si comincia con la stazione nuova.</param>
    /// <param name="put">Rimette nel campo la stazione di prima.</param>
    /// <param name="picks">Solo per la serie mandata: i QSO messi nelle righe.</param>
    public QtcReceipt(MainWindow w, Window owner, string ext, Func<(string, List<QtcRowData>)?> read, Func<string> with, Action clear, Action moved, Action<string> put, Func<List<QtcPick>>? picks = null)
    {
        _w = w; _owner = owner; _ext = ext; _read = read; _with = with; _clear = clear; _moved = moved; _put = put; _picks = picks;
        _save.Tick += (_, _) => Flush();
        _settle.Tick += (_, _) => { Settle(); if (!_asking) Resume?.Invoke(); };
    }

    /// <summary>Una casella è cambiata: la prima riga lega la serie alla stazione e alla banda di adesso.</summary>
    public void Touch() { Draft(); if (!_save.IsEnabled) _save.Start(); }

    QtcDraft? Draft()
    {
        if (_read() is not { } x || x.Rows.All(r => r.Empty)) { _bound = false; _from = ""; return null; }
        if (!_bound) { _bound = true; _from = ""; _band = _w.CurrentBand; _khz = _w.FreqKHz; _mode = _w.CurrentMode; }
        if (_from.Length < 3 && _with() is { Length: >= 3 } c) _from = c;
        return new QtcDraft { Station = _from, Group = x.Group.Trim(), Band = _band, FreqKHz = _khz, Mode = _mode, Rows = x.Rows };
    }

    /// <summary>Scrive subito le righe non salvate accanto al log (chiusura del programma).</summary>
    public void Flush()
    {
        _save.Stop();
        if (_session is not { ReadOnly: false } s || !File.Exists(s.FilePath)) return;
        try { QtcDraft.Save(s.FilePath + _ext, Draft() ?? Parked); }
        catch (Exception ex) { Diagnostics.Write("QTC non ancora salvati", ex); }
    }

    /// <summary>Un altro log: le righe di quello di prima restano accanto a lui, e qui arrivano le sue. Vero se è cambiato.</summary>
    public bool CheckSession()
    {
        var s = _w.Session;
        if (ReferenceEquals(s, _session)) return false;
        Flush(); _settle.Stop();
        _session = s; _bound = false; _from = "";
        Parked = s is { ReadOnly: false, Def.Qtc.Enabled: true } ? QtcDraft.Load(s.FilePath + _ext) : null;
        return true;
    }

    /// <summary>Riprende le righe rimaste, con la loro stazione e la loro banda.</summary>
    public QtcDraft? Take()
    {
        if (Parked is not { } p) return null;
        Parked = null; _bound = true;
        (_from, _band, _khz, _mode) = (p.Station, p.Band, p.FreqKHz, p.Mode);
        return p;
    }

    /// <summary>Il nominativo nel campo è cambiato: si decide quando chi scrive si ferma, non a ogni lettera.</summary>
    public void StationChanged()
    {
        if (_asking || Draft() == null) return;
        _settle.Stop(); _settle.Start();
    }

    /// <summary>Di chi sono le righe: nominativo corretto = le stesse; altra stazione = quelle di prima si salvano o si chiede.</summary>
    public void Settle()
    {
        _settle.Stop();
        if (_asking || Corrected() is not { } from) return;
        Leave(_moved, () => _put(from));
    }

    /// <summary>Il nominativo della serie, corretto se nel campo è stato scritto meglio.</summary>
    public string Follow() { Corrected(); return From; }

    /// <summary>Nominativo nel campo corretto: le righe lo seguono. Se invece è di un'altra stazione, restituisce quella delle righe.</summary>
    string? Corrected()
    {
        if (Draft() is not { Station: var from } || _with() is not { Length: >= 3 } with || with == from) return null;
        if (!QtcSeries.SameSender(from, with, _w.Session?.Log.Any(q => q.Call == from) == true)) return from;
        _from = with; Touch();
        _w.Toast(Sent ? $"La serie QTC mandata è ora di {with}" : $"Le righe QTC ricevute sono ora di {with}");
        return null;
    }

    /// <summary>
    /// Prima di lasciare le righe: ricevute, serie completa e leggibile = salvata, altrimenti si chiede; mandate, si chiede sempre. Poi <paramref name="then"/>;
    /// <paramref name="back"/> se si continua a copiare.
    /// </summary>
    public void Leave(Action then, Action? back = null)
    {
        if (_asking) return;
        _settle.Stop(); Corrected();
        if (_w.Session is not { } s || Draft() is not { } d) { then(); return; }
        if (s.ReadOnly) { _clear(); then(); return; }
        bool voice = d.Mode is Mode.SSB or Mode.FM or Mode.AM;
        var c = Sent ? QtcSeries.CheckSent(d.Station, d.Group, d.Rows, voice) : QtcSeries.Check(s.Engine, s.Qtcs, false, d.Station, d.Group, d.Rows);
        if (Sent && !voice && d.Rows.All(r => r.AtUtc == default)) { _clear(); _bound = false; _from = ""; then(); Flush(); return; }   // partita solo l'intestazione: nessun QTC è passato
        if (!Sent && c.Complete) { Finish(s, d, c, true, then); return; }
        _asking = true;
        var dlg = new QtcKeepDialog(c.Question, c.CanSave, Sent);
        dlg.ShowDialog(_owner).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            _asking = false;
            if (!ReferenceEquals(s, _w.Session)) return;   // log cambiato intanto: le righe sono accanto al suo file
            if (dlg.Choice == QtcChoice.Continue) back?.Invoke(); else Finish(s, d, c, dlg.Choice == QtcChoice.Save, then);
            Resume?.Invoke();
        }));
    }

    /// <summary>«Salva» sulla serie mandata: entra com'è, alla stazione a cui è andata.</summary>
    public void Store(QtcCheck c, Action then)
    {
        _settle.Stop();
        if (!_asking && _w.Session is { } s && Draft() is { } d) Finish(s, d, c, true, then);
    }

    void Finish(ContestSession s, QtcDraft d, QtcCheck c, bool save, Action then)
    {
        // prima si svuota e si chiude: ogni QTC aggiunto ridisegna la finestra
        _clear(); _bound = false; _from = "";
        if (!Sent) then();   // dopo una serie mandata si prepara la prossima: il numero si sa solo quando questa è nel log
        var group = QtcSeries.GroupFor(d.Group, c.Filled); string said;
        if (save)
        {
            var now = DateTime.UtcNow; var link = Sent ? new QtcLink(s.Log) : null;
            foreach (var r in c.Good.Select(i => d.Rows[i]))
            {
                var t = new Qtc { TimeUtc = r.AtUtc == default ? now : r.AtUtc, Band = d.Band, FreqKHz = d.FreqKHz, Mode = d.Mode, Sent = Sent,
                    ReceiverCall = Sent ? d.Station : s.Me.Call, SenderCall = Sent ? s.Me.Call : d.Station, Group = group, QsoTime = r.Time, QsoCall = r.Call, QsoNr = r.Nr };
                link?.Bind(t, _picks!()); s.AddQtc(t);
            }
            if (Sent) said = c.Good.Count == c.Filled ? $"QTC {group} mandati a {d.Station}: registrati" : $"QTC {group} mandati a {d.Station}: registrate {c.Good.Count} righe su {c.Filled}, serie da rivedere";
            else said = c.Complete ? $"QTC {group} ricevuti da {d.Station}: serie completa, registrata" : $"QTC {group} ricevuti da {d.Station}: registrate {c.Good.Count} righe su {c.Filled}, serie da rivedere";
        }
        else said = Sent ? $"Serie QTC {group} mandata a {d.Station} cancellata: i suoi QSO tornano fra quelli da mandare" : $"Righe QTC di {(d.Station.Length > 0 ? d.Station : "stazione non scritta")} cancellate";
        if (Sent) then();
        _w.Toast(said);
        Flush();
    }
}
