// YA-CONTEST — GPL-3.0-or-later
// Scambio già noto di una stazione, per proporlo nei campi e per colorare gli spot: prima quello che ha dato in questo contest
// (il QSO più recente), poi la call history, poi cty.dat (le zone).
using System.Text.RegularExpressions;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class KnownExchange
{
    readonly ScoringEngine _engine;
    readonly ILookup<string, Qso> _by;

    /// <summary>Gli X-QSO non valgono come fonte; i doppi sì, lo scambio l'hanno dato davvero.</summary>
    public KnownExchange(ScoringEngine engine, IEnumerable<Qso> log)
    { _engine = engine; _by = log.Where(q => !q.XQso).ToLookup(q => q.Call, StringComparer.OrdinalIgnoreCase); }

    /// <summary>Valore dato da questa stazione nel log del contest, dal QSO più recente che ce l'ha; null = non si sa o cambia da un QSO all'altro.</summary>
    public string? FromLog(string call, ExchangeField f) => Changes(call, f) ? null : Find(call, f, x => x.Id == f.Id && x.Kind == f.Kind)
        ?? (f.Kind is "text" or "number" ? null : Find(call, f, x => x.Kind == f.Kind));

    /// <summary>Ultimo valore di un tipo di campo (es. "iota"), com'è nel log.</summary>
    public string? FromLog(string call, string kind) => Find(call, null, x => x.Kind == kind);

    string? Find(string call, ExchangeField? wanted, Func<ExchangeField, bool> match)
    {
        foreach (var q in _by[call.Trim()].OrderByDescending(q => q.TimeUtc).ThenByDescending(q => q.Id))
        {
            IList<ExchangeField> f;
            try { f = _engine.FieldsFor(q.Call, q.RcvdExch); } catch { continue; }
            for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++)
                if (match(f[i]) && (q.RcvdExch[i] ?? "").Trim().ToUpperInvariant() is { Length: > 0 } v && !(wanted != null && ChangingValue(wanted, v))) return v;
        }
        return null;
    }

    static readonly Regex MixedSerial = new(@"^Nr (\(\+|/)|/ Nr$", RegexOptions.Compiled);

    /// <summary>Campi che cambiano a ogni QSO, o da un QSO all'altro per chi si sposta (/M, /MM, /AM, /R).</summary>
    static bool Changes(string call, ExchangeField f) =>
        f.Kind is "rst" or "serial" or "ref" || f.Id is "time" or "temp" or "sfx" || f.Kind == "text" && f.Label.StartsWith("Nr (+", StringComparison.Ordinal)
        || f.Kind is "qth" or "state" or "province" or "section" or "cqzone" or "ituzone" && Regex.IsMatch(call.Trim(), "/(M|MM|AM|R)$", RegexOptions.IgnoreCase);

    /// <summary>«N. socio / progressivo» (INORC, Marconi Club…): chi non è socio manda un numero nuovo ogni volta. Un locatore di 4 caratteri non riempie un campo da 6.</summary>
    static bool ChangingValue(ExchangeField f, string v) =>
        f.Kind == "text" && char.IsDigit(v[0]) && MixedSerial.IsMatch(f.Label) || f.Kind == "locator" && v.Length < 6;

    /// <summary>
    /// Valori da proporre, allineati ai campi ("" = non si sa): log, call history, cty.dat. L'IOTA ha le sue regole
    /// (<see cref="IotaAdvisor"/>). Un valore fuori dall'elenco del campo non si ripropone.
    /// </summary>
    /// <param name="cty">Null = senza la zona di cty.dat (negli spot ci pensa già il motore).</param>
    /// <param name="zoneOnly">Stazione senza paese (/MM nel CQ WW): la zona la dice lei.</param>
    public static string[] Values(string call, IList<ExchangeField> fields, Func<ExchangeField, string?> fromLog, IReadOnlyDictionary<string, string>? history,
        CtyMatch? cty, Func<string, string, bool>? valid = null, bool zoneOnly = false)
    {
        var res = EntryLine.HistoryValues(history, fields, valid);
        for (int i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            bool cq = f.Kind == "cqzone", zone = cq || f.Kind == "ituzone";
            if (f.Kind is "rst" or "serial" or "iota" || zone && zoneOnly) { res[i] = ""; continue; }
            if (fromLog(f) is { Length: > 0 } v && (string.IsNullOrEmpty(f.List) || f.ListWarnOnly || valid?.Invoke(f.List!, v) != false || valid(f.List!, f.Canonical(v)))) res[i] = v;
            else if (zone) res[i] = EntryLine.ProposedZone(call, cq, cty, history) is > 0 and var z ? z.ToString() : "";
            if (EntryLine.SendsSociety(f, call) && res[i].All(char.IsDigit)) res[i] = "";   // DA0HQ manda la sigla, non la zona
        }
        return res;
    }
}
