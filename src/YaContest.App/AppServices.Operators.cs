// YA-CONTEST — GPL-3.0-or-later
// Tabella per operatore del log aperto, per la finestra del rate e per il riepilogo.
using System.Text;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class AppServices
{
    ((ContestSession, long, int, string, DateTime?) Key, OperatorStats Stats)? _operators;

    /// <summary>QSO, punti, moltiplicatori, ore e rate di ogni operatore. Si rifà solo quando cambiano il log o la categoria: la finestra del
    /// rate si ridisegna anche ogni 30 secondi e a ogni tasto nell'obiettivo.</summary>
    internal OperatorStats OperatorsOf(ContestSession s)
    {
        var key = (s, s.Score.Generation, s.Log.Count, RulesCategory(s), s.StartOverrideUtc);
        if (_operators is { } o && o.Key.Equals(key)) return o.Stats;
        var st = OperatorStats.Of(s.Engine, s.Log, key.Item4, s.StartOverrideUtc);
        _operators = (key, st);
        return st;
    }

    /// <summary>La parte per operatore del riepilogo di testo; niente con un operatore solo, o se la tabella è spenta.</summary>
    void AddOperators(StringBuilder sb, ContestSession s)
    {
        if (!_s.OperatorTable) return;
        try
        {
            var st = OperatorsOf(s);
            if (!st.Any) return;
            sb.Append(st.Text()).AppendLine(st.HoursNote);
            foreach (var n in st.Notes(s.Score, s.Engine.Group != null)) sb.AppendLine(n);
            sb.AppendLine();
        }
        catch (Exception ex) { Diagnostics.Write("Riepilogo per operatore", ex); }   // il riepilogo esce lo stesso
    }
}
