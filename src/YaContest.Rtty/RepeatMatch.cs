// YA-CONTEST — GPL-3.0-or-later
// «Repeat Match», idea di 2Tone (G3YYD): in un contest nominativi e scambi si ripetono ("IC8TEM IC8TEM",
// "599 123 123"). Quando una parola torna, i bit delle copie si sommano in modo soffice (LLR del decoder A o B,
// diversità nel tempo) e la parola combinata si propone tra { } se è diversa dall'ultima ricevuta.
// Qui il confronto è per parole intere (stessa lunghezza, almeno metà dei caratteri uguali), non per
// autocorrelazione come 2Tone: l'algoritmo di 2Tone non è pubblico.
using System.Text;

namespace YaContest.Rtty;

public sealed class RepeatMatch
{
    // tabelle ITA2 del decoder (vendor/core/rtty_dec.c): indice = codice a 5 bit
    const string Ltrs = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\0MXV\0";
    const string Figs = "\03\n- \a87\r$4',!:(5\")2#6019?&\0./;\0";

    sealed record Ch(int Code, bool Fig, float[]? Llr, char C, float Conf);

    /// <summary>Tetto degli LLR nella somma: il decoder A arriva a ±30 anche quando sbaglia (aggancio).</summary>
    public static double LlrCap = 5;   // misurato: 2–5 vanno bene, 30 (nessun tetto) sbaglia spesso
    /// <summary>Peso del carattere = sua confidenza (il bit più incerto) elevata a questa potenza.</summary>
    public static double ConfPower = 0;   // misurato: pesare per la confidenza non aiuta
    /// <summary>Solo per le prove: descrive le copie combinate.</summary>
    public static Action<string>? Trace;

    readonly List<List<Ch>> _words = new();
    readonly List<Ch> _cur = new();

    /// <summary>Lunghezza minima della parola (2Tone: 6 caratteri RTTY; qui 3, così valgono anche "599" e i seriali).</summary>
    public int MinLength { get; set; } = 3;
    /// <summary>Quante parole indietro si cercano le copie.</summary>
    public int Window { get; set; } = 12;
    /// <summary>Come «Same Reject» di 2Tone: non proporre la combinata se è uguale all'ultima copia.</summary>
    public bool SameReject { get; set; } = true;

    /// <summary>
    /// Un carattere del decoder (con gli LLR). A fine parola (spazio o a capo) restituisce la parola combinata
    /// da proporre, oppure null.
    /// </summary>
    public string? Add(in RttyChar c)
    {
        if (c.Ch is ' ' or '\n' or '\r') return EndWord();
        // A e B: LLR dei bit; C (DeepRTTY): solo la confidenza del carattere, si combina carattere per carattere
        var llr = c.Llr is { Length: 5 } l ? l : null;
        if (llr == null && c.Decoder != RttyDecoderId.C) { _cur.Clear(); return null; }
        _cur.Add(new Ch(c.Ita2Code & 31, c.Figures, llr, char.ToUpperInvariant(c.Ch), c.Confidence));
        return null;
    }

    public void Reset() { _words.Clear(); _cur.Clear(); }

    string? EndWord()
    {
        if (_cur.Count == 0) return null;
        var w = new List<Ch>(_cur); _cur.Clear();
        string? result = null;
        if (w.Count >= MinLength)
        {
            // copie: stessa lunghezza e più di metà dei codici uguali (a metà esatta entrano parole diverse
            // con un pezzo in comune, o copie rovinate all'aggancio che si dichiarano sicure)
            var copies = _words.Where(p => p.Count == w.Count && Same(p, w) * 2 > w.Count).ToList();
            if (copies.Count > 0)
            {
                copies.Add(w);
                var sb = new StringBuilder();
                for (int i = 0; i < w.Count; i++)
                {
                    if (copies.Any(p => p[i].Llr == null))
                    {
                        // per carattere (decoder C): vince il carattere con la confidenza sommata più alta
                        sb.Append(copies.GroupBy(p => p[i].C).OrderByDescending(g => g.Sum(p => (double)p[i].Conf)).ThenByDescending(g => g.Contains(w) ? 1 : 0).First().Key);
                        continue;
                    }
                    int code = 0;
                    for (int k = 0; k < 5; k++)
                        if (copies.Sum(p => Math.Clamp(p[i].Llr[k], -LlrCap, LlrCap) * Math.Pow(Math.Max(p[i].Conf, 0.02), ConfPower)) > 0) code |= 1 << k;
                    // registro: quello della maggioranza delle copie (l'ultima in caso di parità)
                    int figs = copies.Count(p => p[i].Fig);
                    bool fig = figs * 2 > copies.Count || figs * 2 == copies.Count && w[i].Fig;
                    char ch = (fig ? Figs : Ltrs)[code];
                    if (ch is '\0' or '\n' or '\r' or '\a') ch = w[i].C;   // codice di servizio: si lascia il carattere ricevuto
                    sb.Append(ch);
                }
                var comb = sb.ToString();
                // con due sole copie non si inventa: la combinata deve essere una delle due
                if (copies.Count == 2 && copies.All(p => new string(p.Select(x => x.C).ToArray()) != comb)) comb = new string(w.Select(x => x.C).ToArray());
                Trace?.Invoke(string.Join(" + ", copies.Select(p => new string(p.Select(x => x.C).ToArray()) + "(" + string.Join(",", p.Select(x => x.Conf.ToString("0.00"))) + ")")) + " = " + comb);
                var last = new string(w.Select(x => x.C).ToArray());
                if (!SameReject || comb != last) result = comb;
            }
        }
        _words.Add(w);
        if (_words.Count > Window) _words.RemoveAt(0);
        return result;
    }

    static int Same(List<Ch> a, List<Ch> b)
    {
        int n = 0;
        for (int i = 0; i < a.Count; i++) if (a[i].Llr == null || b[i].Llr == null ? a[i].C == b[i].C : a[i].Code == b[i].Code) n++;
        return n;
    }
}
