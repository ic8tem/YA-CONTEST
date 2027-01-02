// YA-CONTEST — GPL-3.0-or-later
// Avvisi del modulo VHF nella finestra principale (AlertStrip, sotto il menu) e locatore letto nella chat. L'elenco lo tiene il modulo:
// qui si mostra e si rimandano le risposte. Radio e antenna si muovono solo con «Vai».
using Avalonia.Controls;
using YaContest.Core.Net;
using YaContest.Panadapter;

namespace YaContest.App;

public sealed partial class MainWindow
{
    readonly AlertStrip _vhfAlerts = new();

    Control VhfAlertBar()
    {
        _vhfAlerts.Go += a =>
        {
            if (Services?.GoToSked(new VhfLinkSkedGo { Id = a.Id, Call = a.Call, Loc = a.Loc, FreqKHz = a.FreqKHz, Mode = a.Mode, Rotate = a.Rotate }) == true) _vhfAlerts.Drop(a);
        };
        _vhfAlerts.Reply += a => Services?.VhfAlertDone(a.Id, VhfLinkAlertDone.Reply);
        _vhfAlerts.Wait += (a, min) => { Services?.VhfAlertDone(a.Id, VhfLinkAlertDone.Wait, min); _vhfAlerts.Drop(a); };
        _vhfAlerts.Closed += a => { Services?.VhfAlertDone(a.Id, VhfLinkAlertDone.Close); _vhfAlerts.Drop(a); };
        return _vhfAlerts;
    }

    /// <summary>Il CQ automatico parte sulla frequenza di chiamata o lì vicino: solo un avviso.</summary>
    void WarnCalling()
    {
        if (Settings.CqCallingWarn && YaContest.Core.Contest.CqSpace.NearCalling(TxKHz, CurrentMode) is { } c)
            Toast(FormattableString.Invariant($"⚠ CQ automatico vicino alla frequenza di chiamata {c / 1000:0.000}: spostati appena puoi"));
    }

    /// <summary>Elenco degli avvisi aperti nel modulo VHF (vuoto = nessuno).</summary>
    public void ShowVhfAlerts(IEnumerable<VhfLinkAlert> items) => _vhfAlerts.Show(items);
    public void RefreshVhfAlerts() => _vhfAlerts.Refresh();

    (string Call, string Loc) _askedLoc;

    /// <summary>Locatore letto nella chat per questa stazione, o null: le banche dati non lo riscrivono.</summary>
    string? AskedLocator(string call, string kind) =>
        kind is "locator" or "locator4" && _askedLoc.Loc is { Length: >= 4 } l && _askedLoc.Call == call.Trim().ToUpperInvariant() ? kind == "locator4" ? l[..4] : l : null;

    /// <summary>Locatore letto nella chat: entra come proposto (tenue, da confermare), e mai sopra quello scritto dall'operatore.</summary>
    public bool ProposeLocator(string? loc)
    {
        loc = (loc ?? "").Trim().ToUpperInvariant();
        if (_session == null || loc.Length < 4 || !YaContest.Core.Geo.Locator.IsValid(loc)) return false;
        var fields = _session.Engine.FieldsFor(CallText);
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (fields[i].Kind is not ("locator" or "locator4")) continue;
            if (Line()?.ValueOf(i) != null || !string.IsNullOrWhiteSpace(_exch[i].Text) && !IsProposed(_exch[i])) return false;
            _askedLoc = (CallText.Trim().ToUpperInvariant(), loc);
            Propose(_exch[i], fields[i].Kind == "locator4" ? loc[..4] : loc);
            return true;
        }
        return false;
    }
}
