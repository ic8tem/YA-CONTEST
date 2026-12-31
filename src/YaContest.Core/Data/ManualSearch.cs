// YA-CONTEST — GPL-3.0-or-later
// Ricerca nel manuale: da NBMODES-IC8TEM di IC8TEM (widgets/NbmManualSearch.hpp, GPL-3), come la «Cerca nel manuale» di
// YA-NEC. Parole in qualsiasi ordine, senza maiuscole né accenti, ridotte alla radice; punteggio BM25 (Robertson e
// Sparck Jones) col titolo che vale il triplo; prima le sezioni con la frase intera, poi quelle con tutte le parole.
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core.Data;

/// <summary>Sezione del manuale: un titolo col suo testo fino al titolo dopo.</summary>
public sealed record ManualSection(int Chapter, int Line, string Path, string Title, IReadOnlyList<string> Blocks);

/// <summary>Risultato: sezione, pezzo di testo e punti (inizio, lunghezza) da evidenziare nel pezzo.</summary>
public sealed record ManualHit(ManualSection Section, double Score, int Matched, bool Phrase, string Snippet, IReadOnlyList<(int Start, int Length)> Marks);

public sealed class ManualSearch
{
    static readonly Regex WordRe = new(@"[\p{L}\p{M}\p{N}]+", RegexOptions.Compiled);

    sealed class Doc { public readonly Dictionary<string, int> Title = new(), Body = new(); public int Len; public string Flat = ""; }
    sealed record Term(List<string> Exact, List<string> Prefix, string Stem, bool Partial);

    readonly List<ManualSection> _sections = new();
    readonly List<Doc> _docs = new();
    readonly Dictionary<string, int> _df = new();
    double _totalLen;

    public int Count => _sections.Count;

    /// <summary>Indice dei capitoli (titolo, righe del file) come li legge la finestra del manuale.</summary>
    public ManualSearch(IReadOnlyList<(string Title, List<string> Lines)> chapters)
    {
        for (int c = 0; c < chapters.Count; c++)
        {
            string chapter = chapters[c].Title, h3 = "", title = chapter, path = ""; int line = -1;
            var blocks = new List<string>(); var para = new List<string>();
            void Para() { if (para.Count > 0) { blocks.Add(string.Join(" ", para)); para.Clear(); } }
            void Flush() { Para(); Add(new ManualSection(c, line, path, title, blocks)); blocks = new(); }
            var lines = chapters[c].Lines;
            for (int i = 0; i < lines.Count; i++)
            {
                var l = lines[i].Trim();
                if (l.StartsWith("### ")) { Flush(); title = h3 = Plain(l[4..]); path = chapter; line = i; }
                else if (l.StartsWith("#### ")) { Flush(); title = Plain(l[5..]); path = h3.Length > 0 ? chapter + " › " + h3 : chapter; line = i; }
                else if (l.Length == 0 || l.StartsWith("```")) Para();
                else if (Regex.IsMatch(l, @"^\|?\s*:?-{2,}[\s|:-]*$")) Para();
                else if (l.StartsWith("|")) { Para(); blocks.Add(string.Join(" · ", l.Trim('|').Split('|').Select(x => Plain(x.Trim())))); }
                else if (l.StartsWith("- ") || l.StartsWith("> ")) { Para(); blocks.Add(Plain(l[2..])); }
                else para.Add(Plain(l));
            }
            Flush();
        }
    }

    /// <summary>Testo senza i segni di grassetto e codice.</summary>
    public static string Plain(string s) => s.Replace("**", "").Replace("`", "");

    void Add(ManualSection s)
    {
        var d = new Doc(); var flat = new StringBuilder();
        void Put(string text, Dictionary<string, int> to)
        {
            flat.Append(' ');
            foreach (var t in Tokens(text)) { flat.Append(t.Word).Append(' '); var st = Stem(t.Word); to[st] = to.GetValueOrDefault(st) + 1; d.Len++; }
            flat.Append('\n');
        }
        Put(s.Title, d.Title);
        foreach (var b in s.Blocks) Put(b, d.Body);
        d.Flat = flat.ToString();
        foreach (var t in d.Title.Keys.Union(d.Body.Keys)) _df[t] = _df.GetValueOrDefault(t) + 1;
        _totalLen += d.Len; _docs.Add(d); _sections.Add(s);
    }

    // giapponese, cinese e thai si scrivono senza spazi: ogni carattere è una parola e conta la frase intera
    static bool NoSpaces(char c) => c is >= '\u3040' and <= '\u30FF' or >= '\u3400' and <= '\u4DBF' or >= '\u4E00' and <= '\u9FFF' or >= '\uF900' and <= '\uFAFF' or >= '\u0E01' and <= '\u0E5B';
    static bool Hangul(string w) => w.Any(c => c is >= '\u1100' and <= '\u11FF');

    static string Fold(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var c in s)
        {
            if (c < 0x80) { sb.Append(char.ToLowerInvariant(c)); continue; }
            if (c is >= '\u3040' and <= '\u30FF') { sb.Append(c); continue; }   // i segni dei kana restano
            foreach (var k in char.ToLowerInvariant(c).ToString().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(k) != UnicodeCategory.NonSpacingMark) sb.Append(k == 'ı' ? 'i' : k == 'ς' ? 'σ' : k);
        }
        return sb.ToString();
    }

    static IEnumerable<(int Pos, int Len, string Word)> Tokens(string text)
    {
        foreach (Match m in WordRe.Matches(text))
        {
            int from = m.Index, end = m.Index + m.Length;
            for (int i = from; i < end; i++)
            {
                if (!NoSpaces(text[i])) continue;
                if (i > from) yield return (from, i - from, Fold(text[from..i]));
                var one = Fold(text[i].ToString());
                if (one.Length > 0) yield return (i, 1, one);
                from = i + 1;
            }
            if (from < end && Fold(text[from..end]) is { Length: > 0 } w) yield return (from, end - from, w);
        }
    }

    static readonly HashSet<string> Stop = new(("il lo la le gli i un una uno di da in con su per tra fra a e o ma come che non del della dei delle al alla ai si se mi ti ci " +
        "the an of to on for and or is are how do what it my dove cosa cos quale quali dello degli nel nella nei nelle").Split(' '));

    static readonly string[] Suffixes = ("azioni azione zioni zione mente menti mento abili abile ibili ibile ando endo ante anti ente enti ati ate ato ata iti ite ito ita " +
        "uti ute uto uta are ere ire ing ers ies ed er es s").Split(' ');

    static string Stem(string w)
    {
        if (w.Length <= 3 || w.Any(char.IsDigit)) return w;
        for (int pass = 0; pass < 2; pass++)
        {
            var suf = Suffixes.FirstOrDefault(s => w.Length - s.Length >= (s.Length is 1 or 3 ? 3 : 4) && w.EndsWith(s, StringComparison.Ordinal));
            if (suf == null) break;
            w = w[..^suf.Length];
        }
        return w.Length >= 4 && "aeiou".Contains(w[^1]) ? w[..^1] : w;
    }

    // ogni gruppo vale come una parola sola
    static readonly List<HashSet<string>> Synonyms = new[]
    {
        "guadagno gain", "potenza power watt", "cascata waterfall", "nominativo callsign", "locatore locator quadrato", "impostazioni settings configurazione",
        "decodifica decode decoder", "trasmissione trasmettere transmit", "ricezione ricevere receive", "rotore rotator rotor", "aggiornamento update",
        "frequenza frequency qrg", "banda band", "radio rig transceiver", "colori color colour", "aereo aircraft airplane", "cluster telnet spot",
        "doppio dupe doppione", "moltiplicatore multiplier mult", "progressivo serial", "scambio exchange", "esporta export", "punteggio score", "scorciatoia tasti shortcut",
    }.Select(g => g.Split(' ').Select(x => Stem(Fold(x))).ToHashSet()).ToList();

    List<Term> Terms(string query)
    {
        var all = Tokens(query).Select(t => t.Word).ToList();
        var keep = all.Where(w => !Stop.Contains(w)).ToList();
        return (keep.Count > 0 ? keep : all).Distinct().Select(w =>
        {
            var st = Stem(w);
            var exact = Synonyms.Where(g => g.Contains(st)).SelectMany(g => g).Append(st).Distinct().ToList();
            // parola ancora da finire (o coreano, dove le particelle si attaccano): vale anche l'inizio di parole più lunghe
            bool partial = st.Length >= 2 && (!_df.ContainsKey(st) || Hangul(st));
            return new Term(exact, partial ? _df.Keys.Where(v => v.StartsWith(st, StringComparison.Ordinal) && !exact.Contains(v)).Take(80).ToList() : new(), st, partial);
        }).ToList();
    }

    static List<string> PhraseWords(string query) { var w = Tokens(query).Select(t => t.Word).ToList(); return w.Count > 1 ? w : new(); }
    static string Needle(List<string> phrase) => phrase.Count < 2 ? "" : " " + string.Join(" ", phrase) + (phrase[^1].Length <= 2 ? " " : "");

    static List<(int Start, int Length)> PhraseSpans(string text, List<string> phrase)
    {
        var res = new List<(int, int)>(); int n = phrase.Count;
        if (n < 2) return res;
        var t = Tokens(text).ToList();
        for (int i = 0; i + n <= t.Count; i++)
        {
            int k = 0;
            while (k < n - 1 && t[i + k].Word == phrase[k]) k++;
            if (k < n - 1) continue;
            var last = t[i + k];
            if (last.Word != phrase[k] && !(phrase[k].Length > 2 && last.Word.StartsWith(phrase[k], StringComparison.Ordinal))) continue;
            res.Add((t[i].Pos, last.Pos + last.Len - t[i].Pos)); i += k;
        }
        return res;
    }

    public List<ManualHit> Search(string query, int max = 25)
    {
        var ts = Terms(query);
        if (ts.Count == 0 || _docs.Count == 0) return new();
        var phrase = PhraseWords(query); var needle = Needle(phrase);
        double avg = Math.Max(1, _totalLen / _docs.Count), n = _docs.Count;
        const double k1 = 1.2, b = 0.75;
        var found = new List<(int I, double Score, int Matched, bool Phrase)>();
        for (int i = 0; i < _docs.Count; i++)
        {
            var d = _docs[i]; double score = 0; int matched = 0;
            foreach (var t in ts)
            {
                double best = 0;
                void Consider(string term, double weight)
                {
                    double tf = 3.0 * d.Title.GetValueOrDefault(term) + d.Body.GetValueOrDefault(term);
                    if (tf <= 0) return;
                    int df = _df.GetValueOrDefault(term);
                    best = Math.Max(best, weight * Math.Log(1 + (n - df + 0.5) / (df + 0.5)) * tf * (k1 + 1) / (tf + k1 * (1 - b + b * d.Len / avg)));
                }
                foreach (var e in t.Exact) Consider(e, 1);
                foreach (var p in t.Prefix) Consider(p, 0.6);
                if (best > 0) { score += best; matched++; }
            }
            if (matched > 0) found.Add((i, score, matched, needle.Length > 0 && d.Flat.Contains(needle, StringComparison.Ordinal)));
        }
        // nelle lingue senza spazi i singoli caratteri sono dappertutto: se la frase c'è, vale solo quella
        if (query.Any(NoSpaces) && found.Any(f => f.Phrase)) found.RemoveAll(f => !f.Phrase);
        var hl = Highlighter(query);
        return found.OrderByDescending(f => f.Phrase).ThenByDescending(f => f.Matched).ThenByDescending(f => f.Score).ThenBy(f => f.I).Take(max).Select(f =>
        {
            var (text, marks) = Snippet(_sections[f.I], f.Phrase ? phrase : new(), hl.Words);
            return new ManualHit(_sections[f.I], f.Score, f.Matched, f.Phrase, text, marks);
        }).ToList();
    }

    static (string, List<(int, int)>) Snippet(ManualSection s, List<string> phrase, Func<string, List<(int Start, int Length)>> words)
    {
        string text = s.Blocks.Count > 0 ? s.Blocks[0] : ""; var marks = new List<(int Start, int Length)>();
        foreach (var bl in s.Blocks) { var m = PhraseSpans(bl, phrase); if (m.Count > 0) { text = bl; marks = m; break; } }
        if (marks.Count == 0) foreach (var bl in s.Blocks) { var m = words(bl); if (m.Count > marks.Count) { text = bl; marks = m; } }
        int first = marks.Count > 0 ? marks[0].Start : 0, start = Math.Max(0, first - 50);
        if (start > 0) { var sp = text.IndexOf(' ', start); if (sp >= 0 && sp < first) start = sp + 1; }
        int end = Math.Min(text.Length, start + 180), off = start > 0 ? 1 : 0;
        return ((start > 0 ? "…" : "") + text[start..end] + (end < text.Length ? "…" : ""),
            marks.Where(m => m.Start >= start && m.Start + m.Length <= end).Select(m => (m.Start - start + off, m.Length)).ToList());
    }

    /// <summary>Punti da evidenziare in un testo: la frase intera se nel manuale c'è, altrimenti le singole parole.</summary>
    public Func<string, IReadOnlyList<(int Start, int Length)>> Marks(string query)
    {
        var (phrase, words) = Highlighter(query);
        var needle = Needle(phrase);
        bool whole = needle.Length > 0 && _docs.Any(d => d.Flat.Contains(needle, StringComparison.Ordinal));
        return t => whole ? PhraseSpans(t, phrase) : words(t);
    }

    (List<string> Phrase, Func<string, List<(int Start, int Length)>> Words) Highlighter(string query)
    {
        var ts = Terms(query);
        var exact = ts.SelectMany(t => t.Exact).ToHashSet(); var pre = ts.Where(t => t.Partial).Select(t => t.Stem).ToList();
        return (PhraseWords(query), text => Tokens(text).Where(t => { var st = Stem(t.Word); return exact.Contains(st) || pre.Any(p => st.StartsWith(p, StringComparison.Ordinal)); }).Select(t => (t.Pos, t.Len)).ToList());
    }
}
