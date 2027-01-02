// YA-CONTEST — GPL-3.0-or-later
// Scrittura libera come in TACLog (Impostazioni, spenta di serie): tutto il QSO nel campo del nominativo, in qualsiasi ordine. Spazio
// separa i pezzi, Invio o Tab li mettono nei campi, sotto si vede dove va ognuno. Con l'opzione spenta qui non succede niente.
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    const double CallWidth = 210, LineWidth = 340;
    const string LineHint = "Scrivi in qualsiasi ordine, per esempio: IC8FAX JN70CN 52R 014";
    readonly TextBlock _lineInfo = new() { IsVisible = false, FontFamily = Ui.Mono, FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis };
    LineReading? _reading;
    string _readingKey = "";
    string _lineSeen = "", _lineToast = "";
    string _lineCall = "";                          // stazione di cui si è scritto lo scambio nella riga: per ESM è come avere il cursore nei campi
    (string Sig, string Msg) _lineDoubt = ("", "");

    /// <summary>Il nominativo nel campo; con la scrittura libera quello riconosciuto nella riga, senza lo spazio che ci sta in fondo.</summary>
    string CallText => _s.FreeEntry ? FreeLine.CallOf(_call.Text, Line()) : _call.Text is { } t ? t : "";

    /// <summary>La riga letta; null se l'opzione è spenta o nel campo c'è solo il nominativo.</summary>
    LineReading? Line()
    {
        if (!_s.FreeEntry || _session is not { } s) return null;
        var text = _call.Text is { } t ? t : "";
        var key = string.Join("|", _exch.Select(x => (IsProposed(x) ? "?" : "") + x.Text).Prepend(text).Append(s.Def.Id).Append(_mode.ToString()).Append(CurrentBand));
        if (key == _readingKey) return _reading;
        var exch = _exch.Select(x => x.Text ?? "").ToArray();
        var parts = FreeLine.Split(text);
        var c = new LineContext
        {
            Fields = call => s.Engine.FieldsFor(call.Length >= 2 ? call : "XX0XX", exch).ToList(),
            Mode = _mode, InList = (l, v) => Lists.IsValid(l, v), Known = call => Services?.KnowsCall(call) == true,
            ByHand = i => i < _exch.Count && exch[i].Length > 0 && !IsProposed(_exch[i]) && _exch[i] is not { Tag: "rst", Text: "59" or "599" } && parts.Any(p => !IsStale(_exch[i], p)),
            Proposed = i => i < _exch.Count && IsProposed(_exch[i]) ? exch[i] : null,
            Scatter = Band.FromName(CurrentBand) is { LowKHz: >= 5_000_000 },
        };
        _readingKey = key;
        return _reading = FreeLine.IsLine(text, c) ? FreeLine.Parse(text, c) : null;
    }

    /// <summary>I valori dello scambio, con quelli ancora nella riga al posto loro.</summary>
    string[] ExchNow()
    {
        var l = Line();
        return _exch.Select((t, i) => l?.ValueOf(i) ?? (l is { Call.Length: > 0 } && IsStale(t, l.Call) ? "" : t.Text ?? "")).ToArray();
    }

    bool LineTyped => _s.FreeEntry && (Line()?.HasExchange == true || _lineCall.Length > 0 && EntryLine.SameStation(_lineCall, CallText));

    static string FirstCall(string typed) => FreeLine.Split(typed) is { Length: > 1 } p ? p.FirstOrDefault(Core.Data.LocatorDatabase.LooksLikeCall) ?? p[0] : typed.Trim().ToUpperInvariant();

    /// <summary>Ogni pezzo riconosciuto nel suo campo; nella riga restano il nominativo e quello che non si capisce.</summary>
    void SpreadLine()
    {
        if (Line() is not { } l) return;
        var vals = Enumerable.Range(0, l.Fields.Count).Select(l.ValueOf).ToArray();
        if (l.Call.Length > 0) ClearStale(l.Call);
        _call.Text = string.Join(" ", l.Unknown.Select(p => p.Text).Prepend(l.Call).Where(t => t.Length > 0));
        _call.CaretIndex = _call.Text.Length;
        OnCallChanged();   // campi giusti per quel nominativo, valori proposti
        for (int i = 0; i < vals.Length && i < _exch.Count; i++)
        {
            if (vals[i] is not { } v) continue;
            _autoZone.Remove(_exch[i]);
            _exch[i].Text = v; MarkProposed(_exch[i]);
        }
        if (l.SentRst is { } tx) _sentRstBox.Text = tx;
        if (l.HasExchange) _lineCall = l.Call;
        var doubts = l.Pieces.Where(p => p.Doubt && p.Field != LinePiece.Replaced).Select(p => LineReading.Label(p, l.Fields)).ToList();
        _lineDoubt = doubts.Count > 0 ? (WarnSig(), string.Join(" · ", doubts)) : ("", "");
        OnExchangeChanged(); ShowLine();
    }

    /// <summary>Il cursore passa a un campo (clic, Alt+V): i pezzi vanno prima al loro posto, o più tardi coprirebbero quello che si corregge lì.</summary>
    void LeaveLine() { if (Line()?.HasExchange == true) SpreadLine(); }

    /// <summary>È cambiato solo lo spazio in fondo, o la riga è già stata letta: non si riscrivono le righe sotto i campi.</summary>
    bool LineSeen() => _s.FreeEntry && _call.Text is { Length: > 0 } t && t.TrimEnd() == _lineSeen.TrimEnd();

    /// <summary>Un pezzo messo nel campo più probabile e non più toccato: lo si dice prima di registrare.</summary>
    string LineDoubt() => _lineDoubt.Msg.Length > 0 && _lineDoubt.Sig == WarnSig() ? _lineDoubt.Msg : "";

    /// <summary>Prima di mandare o registrare: pezzi nei campi. Falso se uno non si capisce o manca il nominativo.</summary>
    bool LineReady()
    {
        if (Line() is not { } l) return true;
        SpreadLine();
        var bad = l.Unknown.ToList();
        if (bad.Count == 0 && l.Call.Length > 0)
        {
            if (_lineToast.Length > 0 && _toastShown == _lineToast) ToastExpired(null, EventArgs.Empty);   // «QSO non registrato» non resta su quello corretto
            return true;
        }
        _call.Focus();
        var text = _call.Text ?? "";
        int at = bad.Count > 0 ? text.LastIndexOf(bad[0].Text, StringComparison.Ordinal) : -1;
        _call.CaretIndex = text.Length;
        if (at >= 0) { _call.SelectionStart = at; _call.SelectionEnd = at + bad[0].Text.Length; }
        Toast(_lineToast = bad.Count > 0 ? $"⚠ {LineReading.Label(bad[0], l.Fields)}. QSO non registrato" : "⚠ manca il nominativo: QSO non registrato");
        return false;
    }

    /// <summary>C'è una riga da distribuire: la distribuisce e poi, se è tutta chiara, rifà <paramref name="again"/> quando i campi si sono aggiornati
    /// (altrimenti un avviso scritto subito verrebbe coperto). Falso se non c'è niente da distribuire.</summary>
    bool LineFirst(Action again)
    {
        if (Line() == null) return false;
        if (LineReady()) Avalonia.Threading.Dispatcher.UIThread.Post(again);
        return true;
    }

    /// <summary>Spazio nella riga: separa i pezzi. Vero se non va scritto.</summary>
    bool LineSpace()
    {
        if (string.IsNullOrWhiteSpace(_call.Text)) return true;
        // solo con un nominativo: per «014» scritto per primo il numero andrebbe perso quando arriva il nominativo
        if (_mode is Mode.SSB or Mode.FM or Mode.AM && Core.Data.LocatorDatabase.LooksLikeCall(EntryCall)) WithSerial(() => { });   // in fonia il numero si prenota qui, come passando allo scambio
        return false;
    }

    /// <summary>Il cursore resta in fondo alla riga, pronto per il pezzo dopo.</summary>
    void StayInLine()
    {
        if (_call.Text is { Length: > 0 } t && t[^1] != ' ') _call.Text = t + " ";
        _call.Focus();
        int end = (_call.Text ?? "").Length;
        _call.CaretIndex = end; _call.SelectionStart = _call.SelectionEnd = end;
    }

    /// <summary>Il campo da correggere, tutto scelto; con la scrittura libera si corregge nella riga, riscrivendo il pezzo.</summary>
    void FocusToFix(TextBox box)
    {
        if (_s.FreeEntry && (box == _call || _call.IsFocused)) { StayInLine(); return; }
        box.Focus(); box.SelectAll();
    }

    void ShowLine()
    {
        bool on = _s.FreeEntry;
        if (_lineInfo.IsVisible != on) { _lineInfo.IsVisible = on; _call.Width = on ? LineWidth : CallWidth; }
        if (!on) return;
        var runs = new InlineCollection();
        void Run(string text, string color, bool bold)
        {
            var r = new Run(text) { FontWeight = bold ? FontWeight.Bold : FontWeight.Normal };
            if (Avalonia.Application.Current is { } app) r.Bind(TextElement.ForegroundProperty, app.GetResourceObservable(color));
            runs.Add(r);
        }
        void Add(string text, string color, bool bold = false) { if (runs.Count > 0) Run("  ·  ", "YaMuted", false); Run(text, color, bold); }
        if (Line() is { } l)
            foreach (var p in l.Pieces.Where(p => p.Field != LinePiece.Replaced)) Add((p.Field == LinePiece.Unknown ? "⚠ " : "") + LineReading.Label(p, l.Fields), p.Field == LinePiece.Unknown ? "YaMult1" : p.Doubt ? "YaMult" : "YaText", p.Field == LinePiece.Unknown || p.Doubt);
        else if (LineDoubt() is { Length: > 0 } d) Add(d, "YaMult", true);
        else Add(LineHint, "YaMuted");
        _lineInfo.Inlines = runs;
    }
}
