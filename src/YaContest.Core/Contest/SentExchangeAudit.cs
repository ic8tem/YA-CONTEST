// YA-CONTEST — GPL-3.0-or-later
// Potenza, zona, provincia… corrette a gara iniziata: i QSO già fatti restano con lo scambio di prima. Qui si contano soltanto.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Un dato dello scambio inviato che in <paramref name="Count"/> QSO è diverso da quello di adesso (<paramref name="Old"/> vuoto = non c'era).</summary>
public sealed record StaleSent(string Name, string Old, string New, int Count)
{
    public override string ToString() => Old.Length > 0 ? $"{Name}: {Old} invece di {New} ({Count} QSO)" : $"{Name}: manca {New} ({Count} QSO)";
}

public static class SentExchangeAudit
{
    /// <summary>Nome di un dato dello scambio inviato («cqzone» → «zona CQ»); null per RST, progressivo e testi fissi.</summary>
    public static string? FieldName(string kind) => kind switch
    {
        "cqzone" => "zona CQ", "ituzone" => "zona ITU", "locator" or "locator4" => "locatore", "province" => "provincia", "asc" => "codice ASC",
        "section" => "sezione", "state" => "stato", "power" or "powerW" => "potenza", "agcwclass" or "qrpqro" => "classe di potenza", "iota" => "riferimento IOTA",
        "dxcc" => "paese", "member" or "memberOpt" or "memberNm" => "numero di socio", "licyear" => "anno della licenza", "name" => "nome",
        "coords" => "coordinate", "continent" => "continente", _ => null,
    };

    static bool Same(string kind, string a, string b)
    {
        if (string.Equals(a, b, StringComparison.OrdinalIgnoreCase)) return true;
        if (kind is "cqzone" or "ituzone") return int.TryParse(a, out var x) && int.TryParse(b, out var y) && x == y;
        if (kind == "power") return RulesChecker.ParsePower(a) is double w && RulesChecker.ParsePower(b) is double z && Math.Abs(w - z) < 0.01;
        return kind == "iota" && ScoringEngine.NormIota(a) == ScoringEngine.NormIota(b);
    }

    /// <summary>I dati dello scambio inviato che nei QSO già fatti sono diversi da quelli della stazione di adesso. Non cambia niente.</summary>
    public static List<StaleSent> Find(ScoringEngine engine, IEnumerable<Qso> log)
    {
        var res = new Dictionary<(string Name, string Old, string New), int>();
        foreach (var q in log)
        {
            if (q.XQso || !engine.IsMine(q) || q.Station.Length > 0 && !q.Station.Equals(engine.Me.Call, StringComparison.OrdinalIgnoreCase)) continue;
            var t = q.SentExch.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (t.Length == 0) continue;
            var parts = engine.SentExchangeParts(Math.Max(1, q.SentNr), q.Mode);
            // scambio scritto senza l'RST (log importati): si confronta il resto
            if (parts.Count == t.Length + 1 && parts[0].Kind == "rst" && !IsRst(t[0])) parts.RemoveAt(0);
            for (int i = 0; i < parts.Count; i++)
            {
                var (kind, now) = parts[i];
                if (FieldName(kind) is not { } name || kind == "member" && engine.Me.MemberNr.Length == 0) continue;
                // stesso numero di campi: si confrontano per posizione; altrimenti si guarda solo se il dato di adesso c'è
                bool aligned = parts.Count == t.Length;
                if (aligned ? Same(kind, t[i], now) : t.Any(x => Same(kind, x, now))) continue;
                var key = (name, aligned ? t[i] : "", now);
                res[key] = res.GetValueOrDefault(key) + 1;
            }
        }
        return res.Select(x => new StaleSent(x.Key.Name, x.Key.Old, x.Key.New, x.Value)).OrderByDescending(x => x.Count).ToList();
    }

    static bool IsRst(string s) => s.Length is 2 or 3 && s[0] is >= '1' and <= '5' && s.All(char.IsDigit) || s.StartsWith('-') || s.StartsWith('+');

    /// <summary>L'avviso per l'operatore; null se non c'è niente da dire.</summary>
    public static string? Warning(IReadOnlyList<StaleSent> stale) => stale.Count == 0 ? null
        : $"I QSO già fatti hanno ancora lo scambio inviato di prima:\n\n{string.Join("\n", stale.Select(s => "• " + s))}\n\n"
          + "Il programma non li ha cambiati. Se hai trasmesso davvero il dato di prima vanno bene così: il log deve dire quello che hai mandato. "
          + "Se invece era sbagliato solo nel programma, correggili con doppio clic sul QSO nel log, campo «Scambio inviato».";
}
