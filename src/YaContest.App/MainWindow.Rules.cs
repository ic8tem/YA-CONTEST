// YA-CONTEST — GPL-3.0-or-later
// Le regole dei contest in uso (del programma, scaricate, dell'utente) e quelle con cui è nato il log aperto.
using Avalonia.Controls;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Update;

namespace YaContest.App;

public partial class MainWindow
{
    RulesSource _rules = null!;
    /// <summary>Le regole del log aperto: possono essere più vecchie di quelle in uso.</summary>
    LogRulesChoice? _logRules;

    public RulesSource Rules => _rules;
    /// <summary>Impronta delle regole del log aperto, per il confronto fra le postazioni; vuota se non c'è.</summary>
    public string LogRulesPrint => _logRules?.Rules.Fingerprint ?? "";

    void LoadRules()
    {
        _rules = AppServices.LoadRules(_s);
        _defs = _rules.Definitions.OrderBy(d => d.Name).ToList();
    }

    ValueLists LoadLists()
    {
        try
        {
            var v = _rules.Lists();
            if (_logRules is { } r) foreach (var (name, text) in r.Rules.Lists) v.Add(name, text);   // quelli con cui è nato il log
            return v;
        }
        catch (Exception ex) { Diagnostics.Write("Elenchi", ex); return new ValueLists(); }
    }

    /// <summary>Con quali regole aprire il log; null se non si riesce a saperlo (si usano quelle di adesso).</summary>
    LogRulesChoice? RulesOfLog(string id, string file)
    {
        try { return _rules.ForLog(id, file); }
        catch (Exception ex) { Diagnostics.Write("Regole del log", ex); return null; }
    }

    /// <summary>Il log è aperto: col primo QSO le sue regole si scrivono nel log; se ce ne sono di più nuove si dice.</summary>
    void RulesOpened(ContestSession s, LogRulesChoice? r)
    {
        _logRules = r; _lists = null;
        if (r is not { Written: false } || s.ReadOnly) { SayOldRules(r); return; }
        var stamp = new RulesStamp(r.Rules);
        s.Changed += () => { try { stamp.Changed(s.FilePath, s.Log.Count); } catch (Exception ex) { Diagnostics.Write("Regole nel log", ex); } };
        SayOldRules(r);
    }

    void SayOldRules(LogRulesChoice? r)
    {
        if (r?.Old == true) Toast($"Questo log tiene le regole con cui è nato ({(r.Rules.Number > 0 ? "pacchetto " + r.Rules.Number : "di prima")}); ne sono arrivate di diverse: Aiuto › Regole dei contest");
    }

    /// <summary>Sono cambiate le regole in uso (pacchetto arrivato, o ritorno a quelle del programma). Il log aperto tiene le sue. Restituisce i
    /// contest cambiati, per nome.</summary>
    public List<string> ReloadRules()
    {
        var before = _rules; var old = _defs;
        LoadRules(); _lists = null;
        string Name(string id) => (_defs.FirstOrDefault(d => d.Id == id) ?? old.FirstOrDefault(d => d.Id == id))?.Name ?? id;
        var names = RulesData.Changed(before.Active, _rules.Active).Select(id => Name(id) + (_rules.Own.Contains(id) ? " (resta la tua definizione)" : "")).OrderBy(n => n).ToList();
        // log ancora vuoto e nessuno che scrive: prende subito le regole nuove
        if (_session is { ReadOnly: false, Def.IsStationLog: false } s && s.Log.Count + s.Qtcs.Count == 0 && CallText.Trim().Length == 0) OpenContest(s.Def.Id, s.FilePath);
        else if (_logRules is { } r && _session is { } open) _logRules = r with { Old = _rules.RulesFor(open.Def.Id) is { } now && now.Fingerprint != r.Rules.Fingerprint };
        return names;
    }

    /// <summary>Aiuto › Regole dei contest: quali sono in uso, che cosa è cambiato, che regole ha il log aperto.</summary>
    public void ShowRules()
    {
        var t = AppServices.RulesSummary(_s, _rules);
        if (_session is not { } s || _logRules is not { } r || s.Def.IsStationLog) { _ = new NoticeDialog("Regole dei contest", t).ShowDialog(this); return; }
        if (_rules.Own.Contains(s.Def.Id)) t += $"\n\nIl log aperto ({s.Def.Name}) usa la tua definizione.";
        else if (!r.Old) t += $"\n\nIl log aperto ({s.Def.Name}) usa le regole di adesso.";
        else t += $"\n\nIl log aperto ({s.Def.Name}) tiene le regole con cui è nato, pacchetto {r.Rules.Number}: quelle di adesso sono diverse. " +
                  "«Usa quelle di adesso» ricalcola punti e moltiplicatori di questo log; i QSO non si toccano.";
        bool can = r.Old && !s.ReadOnly;
        new NoticeDialog("Regole dei contest", t, can ? "Usa quelle di adesso" : null, can ? UseNewRules : null).Show(this);
    }

    void UseNewRules()
    {
        if (_session is not { } s || Refused() || _rules.RulesFor(s.Def.Id) is not { } now) return;
        try { if (File.Exists(s.FilePath)) now.Write(s.FilePath); }
        catch (Exception ex) { Diagnostics.Write("Regole nel log", ex); Toast("Regole non cambiate: " + ErrorText.Of(ex)); return; }
        if (OpenContest(s.Def.Id, s.FilePath)) Toast("Il log usa le regole di adesso: punti e moltiplicatori ricalcolati");
    }
}
