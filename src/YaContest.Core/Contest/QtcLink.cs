// YA-CONTEST — GPL-3.0-or-later
// QTC mandato e QSO da cui viene: restano legati anche se poi il QSO si corregge. Così non si manda due volte, e la verifica dice
// che cosa è cambiato. Nei log di prima, senza legame, si cercano nominativo e ora.
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>QSO messo in una riga da mandare: se lo si corregge prima di salvare la serie, il legame resta il suo.</summary>
public sealed record QtcPick(string Time, string Call, long Id, DateTime Utc)
{
    public static QtcPick Of(Qso q) => new(QtcLink.Hm(q.TimeUtc), QtcRules.Norm(q.Call), q.Id, q.TimeUtc);
}

public sealed class QtcLink
{
    readonly Dictionary<long, Qso> _byId = new();
    readonly ILookup<long, Qso> _bySecond;
    readonly ILookup<string, Qso> _byKey;

    public QtcLink(IEnumerable<Qso> log)
    {
        var l = log as IReadOnlyCollection<Qso> ?? log.ToList();
        foreach (var q in l) _byId.TryAdd(q.Id, q);
        _bySecond = l.ToLookup(q => Second(q.TimeUtc));
        _byKey = l.ToLookup(q => Hm(q.TimeUtc) + "|" + QtcRules.Norm(q.Call));
    }

    internal static string Hm(DateTime t) => t.ToString("HHmm", CultureInfo.InvariantCulture);
    static long Second(DateTime t) => t.Ticks / TimeSpan.TicksPerSecond;
    static string Nr(string? n) => (n ?? "").Trim().TrimStart('0');

    /// <summary>Il QSO di un QTC mandato, anche corretto dopo; null se nel log non c'è più.</summary>
    public Qso? QsoOf(Qtc t)
    {
        if (t.QsoId > 0 && _byId.TryGetValue(t.QsoId, out var q)) return q;
        var call = QtcRules.Norm(t.QsoCall);
        // altra postazione, o QSO cancellato e rimesso: il numero locale è un altro, l'ora al secondo è la stessa
        if (t.QsoUtc is DateTime at)
        {
            var same = _bySecond[Second(at)].ToList();
            if ((same.FirstOrDefault(x => QtcRules.Norm(x.Call) == call) ?? same.FirstOrDefault(x => x.RcvdExch.Any(e => Nr(e).Length > 0 && Nr(e) == Nr(t.QsoNr)))) is { } s) return s;
        }
        var k = _byKey[(t.QsoTime ?? "").Trim() + "|" + call];
        return k.LastOrDefault(x => x.TimeUtc <= t.TimeUtc) ?? k.FirstOrDefault();
    }

    /// <summary>Lega il QTC al suo QSO: quello messo nella riga, o quello del log con lo stesso nominativo e la stessa ora.</summary>
    public void Bind(Qtc t, IEnumerable<QtcPick>? picks = null)
    {
        var call = QtcRules.Norm(t.QsoCall);
        if (picks?.FirstOrDefault(p => p.Time == t.QsoTime && p.Call == call) is { } x) { t.QsoId = x.Id; t.QsoUtc = x.Utc; }
        else if (QsoOf(t) is { } q) { t.QsoId = q.Id; t.QsoUtc = q.TimeUtc; }
    }

    /// <summary>Numero ricevuto nel QSO (il campo «serial» dello scambio).</summary>
    public static string SerialOf(ScoringEngine e, Qso q)
    {
        var f = e.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++) if (f[i].Kind == "serial") return q.RcvdExch[i];
        return q.Exch(1);
    }

    /// <summary>Che cosa non torna più fra il QTC mandato e il log; null se è tutto uguale. Il QTC resta quello mandato davvero.</summary>
    public string? Difference(ScoringEngine e, Qtc t)
    {
        if (!t.Sent) return null;
        var was = $"mandato «{t.QsoTime} {t.QsoCall} {t.QsoNr}»";
        if (QsoOf(t) is not { } q) return was + (t.QsoUtc != null ? ", ma quel QSO è stato cancellato dal log" : ", ma quel QSO nel log non c'è: corretto o cancellato dopo");
        var nr = SerialOf(e, q);
        return Hm(q.TimeUtc) == (t.QsoTime ?? "").Trim() && QtcRules.Norm(q.Call) == QtcRules.Norm(t.QsoCall) && Nr(nr) == Nr(t.QsoNr) ? null
            : $"{was}, nel log adesso «{Hm(q.TimeUtc)} {q.Call} {nr}»";
    }
}
