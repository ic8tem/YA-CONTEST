// YA-CONTEST — GPL-3.0-or-later
// Scambio ricevuto impossibile (zona 82, provincia fuori elenco, locatore incompleto): lo stesso controllo per la registrazione
// e per «Modifica QSO».
using YaContest.Core.Data;
using YaContest.Core.Geo;

namespace YaContest.Core.Contest;

public static class ExchangeCheck
{
    /// <summary>
    /// Primo campo scritto in modo non valido per il suo tipo (locatore, progressivo, zona, elenco), con il motivo; null se va tutto
    /// bene. I campi vuoti non si guardano. Con <paramref name="cut"/> i numeri tagliati (T, N, O, A) diventano cifre in <paramref name="values"/>.
    /// </summary>
    public static (int Index, string Message)? Invalid(ScoringEngine engine, string call, string[] values, string band, bool cut, ValueLists? lists)
    {
        var fields = engine.FieldsFor(call, values);
        for (int i = 0; i < fields.Count && i < values.Length; i++)
        {
            var f = fields[i];
            var v = values[i].Trim().ToUpperInvariant();
            if (v.Length == 0) continue;
            var label = f.Label.Length > 0 ? f.Label : f.Id;
            if (cut && f.Kind is "serial" or "cqzone" or "ituzone" && !EntryLine.IsSociety(f, v))   // numeri abbreviati: N = 9, T/O = 0, A = 1
            {
                var n = ScoringEngine.CutNumbers(v);
                if (n != v) values[i] = v = n;
            }
            string? err = f.Kind switch
            {
                "locator" when IncompleteQso.IsShort(engine, f, v, band, call) => $"{label}: «{v}» è solo il quadrato, servono 6 caratteri (Ctrl+Invio: nel log a 0 punti, da completare)",
                "locator" when !((v.Length is 6 or 8 || v.Length == 4 && engine.AllowsLocator4(band, call)) && Locator.IsValid(v)) => $"{label}: «{v}» non è un locatore di 6 caratteri (es. JN61FW)",
                "locator4" when !(v.Length == 4 && Locator.IsValid(v)) => $"{label}: «{v}» non è un quadrato di 4 caratteri (es. JN61)",
                // ARRL 10 m: un DX che manda una sigla al posto del progressivo si accetta come scritto (avviso sotto i campi)
                "serial" when !(v.All(char.IsDigit) && v.Length <= 5) && !engine.IsMixedExchangeValue("serial", v) => $"{label}: «{v}» non è un numero progressivo",
                "cqzone" when !(int.TryParse(v, out var z) && z is >= 1 and <= 40) => $"{label}: «{v}» non è una zona CQ (1–40)",
                "ituzone" when !EntryLine.ValidItuZone(f, v) => $"{label}: «{v}» non è una zona ITU (1–90)" + (f.Hq ? " né la sigla di un'associazione (es. DARC)" : ""),
                _ => null,
            };
            // ListWarnOnly (UBA DX: sezione non in elenco): si accetta com'è scritto, l'avviso è nella riga (OffListWarnings)
            if (err == null && !f.ListWarnOnly && !string.IsNullOrEmpty(f.List) && lists?.IsValid(f.List, v) == false)
                err = $"{label}: «{v}» non è nell'elenco ammesso ({f.List})";
            if (err != null) return (i, err);
        }
        return null;
    }
}
