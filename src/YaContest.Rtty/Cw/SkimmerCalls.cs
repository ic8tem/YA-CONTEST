// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW: dalle parole decodificate su un canale ai nominativi da mettere nella band map.
using System.Text.RegularExpressions;
using YaContest.Core.Data;
using YaContest.Core.Geo;

namespace YaContest.Rtty.Cw;

/// <summary>Nominativo trovato da uno skimmer: con il locatore se è stato trasmesso subito dopo, beacon se finisce in /B;
/// Repeated = ricevuto almeno due volte uguale (più affidabile della sola parola dopo CQ/DE).</summary>
public sealed record SkimmedCall(string Call, string Locator, bool Beacon, bool Repeated = true);

/// <summary>
/// Parole di un canale dello skimmer → nominativi. Per limitare le decodifiche sbagliate un nominativo vale solo se
/// è stato ricevuto due volte (tra le ultime parole del canale) oppure subito dopo CQ, TEST, DE o QRZ. Il locatore
/// (4 o 6 caratteri) è quello trasmesso entro due parole dopo il nominativo. Un nominativo che finisce in /B (o /BCN)
/// è un beacon. Ogni nominativo si segnala una volta, e di nuovo se arriva il locatore che prima mancava.
/// </summary>
public sealed class SkimmerCalls
{
    const int Window = 40;
    static readonly HashSet<string> Context = new(StringComparer.Ordinal) { "CQ", "TEST", "DE", "QRZ", "CQTEST", "VVV" };
    static readonly Regex LocRx = new(@"^[A-R]{2}[0-9]{2}([A-X]{2})?$", RegexOptions.CultureInvariant);
    readonly List<string> _words = new();
    readonly Dictionary<string, (bool Loc, bool Rep)> _reported = new(StringComparer.Ordinal);   // già segnalato: con locatore, ripetuto

    public static bool IsLocator(string w) => LocRx.IsMatch(w);

    /// <summary>La parola ha la forma di un nominativo (non un locatore, non 5NN, almeno una cifra e una lettera).</summary>
    public static bool IsCall(string w)
    {
        if (w.Length < 3 || w.Length > 13 || IsLocator(w)) return false;
        var basePart = w.EndsWith("/BCN", StringComparison.Ordinal) ? w[..^4] : w.EndsWith("/B", StringComparison.Ordinal) ? w[..^2] : w;
        if (!basePart.Any(char.IsDigit) || !basePart.Any(char.IsLetter)) return false;
        return LocatorDatabase.LooksLikeCall(w) || LocatorDatabase.LooksLikeCall(basePart);
    }

    public static bool IsBeacon(string call) => call.EndsWith("/B", StringComparison.Ordinal) || call.EndsWith("/BCN", StringComparison.Ordinal);

    /// <summary>Svuota la memoria del canale (portante sparita o canale riassegnato).</summary>
    public void Reset() { _words.Clear(); _reported.Clear(); }

    /// <summary>Una parola decodificata; restituisce i nominativi da segnalare adesso (di solito nessuno).</summary>
    public List<SkimmedCall> AddWord(string word)
    {
        var res = new List<SkimmedCall>();
        var w = (word ?? "").Trim().ToUpperInvariant();
        if (w.Length == 0) return res;
        // un carattere non riconosciuto («*») rende inaffidabile la parola: resta come separatore
        if (w.Contains('*') || w.StartsWith('<')) w = "?";
        _words.Add(w);
        if (_words.Count > Window) _words.RemoveAt(0);

        // si riesaminano i candidati delle ultime parole: un nominativo può confermarsi più tardi (seconda volta)
        // e il locatore arriva dopo il nominativo
        for (int i = Math.Max(0, _words.Count - 4); i < _words.Count; i++)
        {
            var c = _words[i];
            if (!IsCall(c)) continue;
            var conf = Confirmed(c);
            if (conf == 0) continue;
            var loc = LocatorAfter(c);
            bool rep = conf == 2;
            // di nuovo quando arriva il locatore o quando la sola parola dopo CQ/DE diventa una ripetizione
            if (_reported.TryGetValue(c, out var had) && (had.Loc || loc.Length == 0) && (had.Rep || !rep)) continue;
            _reported[c] = (had.Loc || loc.Length > 0, had.Rep || rep);
            res.Add(new SkimmedCall(c, loc, IsBeacon(c), conf == 2));
        }
        return res;
    }

    /// <summary>0 = non ancora, 1 = solo dopo CQ/TEST/DE/QRZ, 2 = ricevuto almeno due volte.</summary>
    int Confirmed(string c)
    {
        int seen = 0; bool ctx = false;
        for (int i = 0; i < _words.Count; i++)
        {
            if (_words[i] != c) continue;
            if (++seen >= 2) return 2;
            if (i > 0 && Context.Contains(_words[i - 1])) ctx = true;
            if (i > 1 && _words[i - 2] == "CQ" && _words[i - 1] is "TEST" or "DX" or "CONTEST" or "EU") ctx = true;
        }
        return ctx ? 1 : 0;
    }

    string LocatorAfter(string c)
    {
        string best = "";
        for (int i = 0; i < _words.Count; i++)
        {
            if (_words[i] != c) continue;
            for (int j = i + 1; j <= i + 2 && j < _words.Count; j++)
                if (IsLocator(_words[j]) && _words[j].Length >= best.Length) { best = _words[j]; break; }
        }
        return best;
    }
}
