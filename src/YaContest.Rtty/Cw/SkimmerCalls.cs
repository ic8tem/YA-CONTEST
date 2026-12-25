// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW: dalle parole decodificate su un canale ai nominativi da mettere nella band map.
using System.Text.RegularExpressions;
using YaContest.Core.Data;
using YaContest.Core.Geo;

namespace YaContest.Rtty.Cw;

/// <summary>Nominativo trovato da uno skimmer: con il locatore se è stato trasmesso subito dopo, beacon se finisce in /B;
/// Repeated = ricevuto almeno due volte uguale (più affidabile della sola parola dopo CQ/DE). Calling = sta chiamando CQ;
/// se no è uno dei due di un collegamento. Weak = letto una volta sola, senza CQ né DE: vale solo se lo si riconosce.</summary>
public sealed record SkimmedCall(string Call, string Locator, bool Beacon, bool Repeated = true, bool Calling = false, bool Weak = false);

/// <summary>
/// Parole di un canale dello skimmer → nominativi. Per limitare le decodifiche sbagliate un nominativo vale solo se
/// è stato ricevuto due volte (tra le ultime parole del canale) oppure subito dopo CQ, TEST, DE o QRZ. Il locatore
/// (4 o 6 caratteri) è quello trasmesso entro due parole dopo il nominativo. Un nominativo che finisce in /B (o /BCN)
/// è un beacon. Ogni nominativo si segnala una volta, di nuovo se arriva il locatore che prima mancava, e ogni tanto se si continua a sentire.
/// Chi è dentro un collegamento spesso si sente una volta sola («IK1ABC 599012 JN61», l'altro è in un'altra direzione):
/// si segnala anche quello, ma come <see cref="SkimmedCall.Weak"/>: chi lo riceve lo tiene solo se è un nominativo conosciuto.
/// </summary>
public sealed class SkimmerCalls
{
    const int Window = 40, Again = 12;   // Again: parole dopo cui chi si risente si segnala di nuovo
    static readonly HashSet<string> Context = new(StringComparer.Ordinal) { "CQ", "TEST", "DE", "QRZ", "CQTEST", "VVV" };
    static readonly Regex LocRx = new(@"^[A-R]{2}[0-9]{2}([A-X]{2})?$", RegexOptions.CultureInvariant);
    readonly List<string> _words = new(); int _heard;
    static readonly HashSet<string> CallingWords = new(StringComparer.Ordinal) { "CQ", "TEST", "QRZ", "CQTEST" };
    readonly Dictionary<string, (bool Loc, bool Rep, bool Cq, int Conf, int At)> _reported = new(StringComparer.Ordinal);   // già segnalato: con locatore, ripetuto, in chiamata, conferma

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
    public void Reset() { _words.Clear(); _reported.Clear(); _heard = 0; }

    /// <summary>
    /// Parole attaccate dalla rete («IK1ABCCQ», «TESTIK1ABC», «CQIK1ABC») → separate. Solo quando intero non può essere un
    /// nominativo: più di quattro lettere dopo la cifra, o più di due prima (CQ7ABC è portoghese, IK1XCQ è italiano).
    /// </summary>
    public static IEnumerable<string> SplitGlued(string w)
    {
        foreach (var t in new[] { "TEST", "CQ" })
        {
            int last = w.Length - 1; while (last >= 0 && !char.IsDigit(w[last])) last--;
            int first = 0; while (first < w.Length && !char.IsDigit(w[first])) first++;
            if (last < 0) break;
            if (w.EndsWith(t, StringComparison.Ordinal) && w.Length - 1 - last > 4 && IsCall(w[..^t.Length])) return SplitGlued(w[..^t.Length]).Append(t);
            if (w.StartsWith(t, StringComparison.Ordinal) && first > 2 && IsCall(w[t.Length..])) return SplitGlued(w[t.Length..]).Prepend(t);
        }
        return new[] { w };
    }

    /// <summary>Una parola decodificata; restituisce i nominativi da segnalare adesso (di solito nessuno).</summary>
    public List<SkimmedCall> AddWord(string word)
    {
        var res = new List<SkimmedCall>();
        var w = (word ?? "").Trim().ToUpperInvariant();
        if (w.Length == 0) return res;
        // un carattere non riconosciuto («*») rende inaffidabile la parola: resta come separatore
        if (w.Contains('*') || w.StartsWith('<')) w = "?";
        _words.Add(w); _heard++;
        if (_words.Count > Window) _words.RemoveAt(0);

        // si riesaminano i candidati delle ultime parole: un nominativo può confermarsi più tardi (seconda volta)
        // e il locatore arriva dopo il nominativo
        for (int i = Math.Max(0, _words.Count - 4); i < _words.Count; i++)
        {
            var c = _words[i];
            if (!IsCall(c)) continue;
            var conf = Confirmed(c);
            if (conf == 0 && c.Length < 4) continue;   // tre caratteri letti una volta sola: quasi sempre un errore
            bool cq = Calls(c);
            var loc = LocatorAfter(c);
            bool rep = conf == 2;
            // di nuovo quando arriva il locatore, quando si conferma meglio o quando si mette a chiamare CQ
            bool again = i == _words.Count - 1 && _reported.TryGetValue(c, out var old) && _heard - old.At >= Again;
            if (_reported.TryGetValue(c, out var had) && !again && (had.Loc || loc.Length == 0) && had.Conf >= conf && (had.Cq || !cq)) continue;
            _reported[c] = (had.Loc || loc.Length > 0, had.Rep || rep, had.Cq || cq, Math.Max(had.Conf, conf), _heard);
            res.Add(new SkimmedCall(c, loc, IsBeacon(c), rep, cq, conf == 0));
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

    /// <summary>Chiama CQ: prima del nominativo c'è CQ, TEST o QRZ, saltando DE e il nominativo ripetuto; oppure TEST subito dopo («IZ0JNY TEST»).</summary>
    bool Calls(string c)
    {
        for (int i = 0; i < _words.Count; i++)
        {
            if (_words[i] != c) continue;
            int j = i - 1;
            while (j >= 0 && (_words[j] == c || _words[j] is "DE" or "DX" or "EU" or "CONTEST")) j--;
            if (j >= 0 && CallingWords.Contains(_words[j])) return true;
            if (i + 1 < _words.Count && _words[i + 1] is "TEST" or "CQ") return true;
        }
        return false;
    }

    static bool IsReport(string w) => w.Length >= 3 && w[0] is '5' or '4' or '3' && w.All(ch => char.IsDigit(ch) || ch is 'N' or 'T' or 'A' or 'O');

    string LocatorAfter(string c)
    {
        string best = "";
        for (int i = 0; i < _words.Count; i++)
        {
            if (_words[i] != c) continue;
            for (int j = i + 1; j <= i + 2 && j < _words.Count; j++)
            {
                // «IK1ABC 599012 JN61GV»: rapporto e locatore sono di chi trasmette, non di chi è chiamato
                if (IsReport(_words[j]) && !(i > 0 && _words[i - 1] == "DE")) break;
                if (IsLocator(_words[j]) && _words[j].Length >= best.Length) { best = _words[j]; break; }
            }
        }
        return best;
    }
}
