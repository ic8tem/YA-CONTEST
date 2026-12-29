// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Data;

/// <summary>Un candidato N+1 con il suo punteggio di verosimiglianza (più alto = più probabile).</summary>
public sealed record ScpCandidate(string Call, double Score, string Edit);

/// <summary>
/// Database "Super Check Partial": nominativi da MASTER.SCP (testo) e/o Master.dta.
/// Ricerca per sottostringa (con jolly '?') e N+1 (distanza di edit 1) pesato sugli errori tipici del modo.
/// Indici: per lunghezza e per coppia di caratteri adiacenti (come Master.dta).
/// </summary>
public sealed class ScpDatabase
{
    readonly HashSet<string> _set = new(StringComparer.Ordinal);
    string[] _calls = Array.Empty<string>();
    int[][] _byPair = Array.Empty<int[]>();
    Dictionary<int, int[]> _byLen = new();
    bool _dirty = true;

    public int Count => _set.Count;
    public IEnumerable<string> Calls => _set;
    public bool Contains(string call) => _set.Contains(Norm(call));

    static string Norm(string s) => s.Trim().ToUpperInvariant();

    public void Add(string call)
    {
        var c = Norm(call);
        if (c.Length == 0 || c.StartsWith("#")) return;
        if (_set.Add(c)) _dirty = true;
    }

    public void AddRange(IEnumerable<string> calls) { foreach (var c in calls) Add(c); }

    /// <summary>Carica MASTER.SCP: un nominativo per riga, righe con '#' commenti.</summary>
    public void LoadScpText(string text)
    {
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim();
            if (l.Length == 0 || l.StartsWith("#")) continue;
            int sp = l.IndexOfAny(new[] { ' ', '\t', ',', ';' });
            Add(sp > 0 ? l.Substring(0, sp) : l);
        }
    }

    public void LoadScpFile(string path) => LoadScpText(File.ReadAllText(path, System.Text.Encoding.Latin1));

    /// <summary>Carica un Master.dta. Per i file VHF (call+locatore) aggiunge solo il nominativo se splitVhf è vero.</summary>
    public void LoadMasterDta(MasterDta dta, bool splitVhf = false)
    {
        foreach (var c in dta.Calls) Add(splitVhf ? MasterDta.SplitVhf(c).Call : c);
    }

    public static ScpDatabase FromFile(string path)
    {
        var db = new ScpDatabase();
        if (path.EndsWith(".dta", StringComparison.OrdinalIgnoreCase))
        {
            var dta = MasterDta.Load(path);
            db.LoadMasterDta(dta, Path.GetFileName(path).IndexOf("VHF", StringComparison.OrdinalIgnoreCase) >= 0);
        }
        else db.LoadScpFile(path);
        return db;
    }

    readonly object _buildLock = new();
    (string[] Calls, Dictionary<int, int[]> ByLen) _lenSnap = (Array.Empty<string>(), new());

    void Build()
    {
        if (!_dirty) return;
        lock (_buildLock) BuildLocked();
    }

    void BuildLocked()
    {
        if (!_dirty) return;
        _calls = _set.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        var pairs = new List<int>[MasterDta.BucketCount];
        for (int i = 0; i < pairs.Length; i++) pairs[i] = new List<int>();
        var lens = new Dictionary<int, List<int>>();
        for (int i = 0; i < _calls.Length; i++)
        {
            foreach (var b in MasterDta.BucketsOf(_calls[i])) pairs[b].Add(i);
            if (!lens.TryGetValue(_calls[i].Length, out var l)) lens[_calls[i].Length] = l = new List<int>();
            l.Add(i);
        }
        _byPair = pairs.Select(p => p.ToArray()).ToArray();
        _byLen = lens.ToDictionary(k => k.Key, v => v.Value.ToArray());
        _lenSnap = (_calls, _byLen);
        _dirty = false;
    }

    /// <summary>Nominativi lunghi <paramref name="length"/> caratteri (per i candidati della decodifica guidata).</summary>
    public IReadOnlyList<string> CallsOfLength(int length)
    {
        Build();
        var (calls, byLen) = _lenSnap;   // le due tabelle della stessa costruzione (lo skimmer legge da un altro thread)
        if (!byLen.TryGetValue(length, out var idx)) return Array.Empty<string>();
        var res = new string[idx.Length];
        for (int i = 0; i < idx.Length; i++) res[i] = calls[idx[i]];
        return res;
    }

    /// <summary>Nominativi che contengono il frammento (il '?' vale un carattere qualsiasi). Ordinati alfabeticamente.</summary>
    public List<string> PartialMatches(string fragment, int max = 100)
    {
        var f = Norm(fragment);
        var res = new List<string>();
        if (f.Length == 0 || max <= 0) return res;
        Build();
        IEnumerable<int> source;
        // sceglie la coppia senza jolly più rara
        int best = -1, bestCount = int.MaxValue;
        for (int i = 0; i + 1 < f.Length; i++)
        {
            int a = MasterDta.SymbolIndex(f[i]), b = MasterDta.SymbolIndex(f[i + 1]);
            if (a < 0 || b < 0) continue;
            int k = a * MasterDta.Symbols + b;
            if (_byPair[k].Length < bestCount) { bestCount = _byPair[k].Length; best = k; }
        }
        source = best >= 0 ? _byPair[best] : Enumerable.Range(0, _calls.Length);
        bool wild = f.IndexOf('?') >= 0;
        foreach (var i in source)
        {
            var c = _calls[i];
            if (wild ? WildContains(c, f) : c.IndexOf(f, StringComparison.Ordinal) >= 0)
            {
                res.Add(c);
                if (res.Count >= max) break;
            }
        }
        return res;
    }

    static bool WildContains(string s, string pat)
    {
        for (int start = 0; start + pat.Length <= s.Length; start++)
        {
            int j = 0;
            while (j < pat.Length && (pat[j] == '?' || pat[j] == s[start + j])) j++;
            if (j == pat.Length) return true;
        }
        return false;
    }

    /// <summary>
    /// Candidati a distanza di edit 1 (sostituzione, inserimento, cancellazione) ordinati per probabilità
    /// d'errore nel modo indicato ("CW", "RTTY"/"DIGI", "SSB"/"PH"/"FM").
    /// </summary>
    public List<ScpCandidate> NPlusOne(string call, string mode = "CW", int max = 20)
    {
        var c = Norm(call);
        var res = new List<ScpCandidate>();
        if (c.Length < 2) return res;
        Build();
        var m = Confusion.ParseMode(mode);
        for (int len = c.Length - 1; len <= c.Length + 1; len++)
        {
            if (!_byLen.TryGetValue(len, out var idx)) continue;
            foreach (var i in idx)
            {
                var cand = _calls[i];
                if (cand == c) continue;
                var e = EditOne(c, cand, m);
                if (e != null) res.Add(e);
            }
        }
        return res.OrderByDescending(r => r.Score).ThenBy(r => r.Call, StringComparer.Ordinal).Take(max).ToList();
    }

    /// <summary>Confronto «N+1» fra quanto scritto e un nominativo (anche del log): null se distano più di un errore.</summary>
    public static ScpCandidate? Compare(string typed, string cand, string mode = "CW")
    {
        var m = mode switch { "RTTY" => ConfusionMode.RTTY, "SSB" => ConfusionMode.SSB, _ => ConfusionMode.CW };
        return EditOne(Norm(typed), Norm(cand), m);
    }

    static ScpCandidate? EditOne(string typed, string cand, ConfusionMode m)
    {
        if (typed.Length == cand.Length)
        {
            int diff = -1, diff2 = -1;
            for (int i = 0; i < typed.Length; i++)
                if (typed[i] != cand[i]) { if (diff2 >= 0) return null; if (diff >= 0) diff2 = i; else diff = i; }
            if (diff < 0) return null;
            if (diff2 >= 0)
            {
                // due caratteri vicini scambiati (Win-Test «dyslexia», DXLog Damerau-Levenshtein): più frequente scrivendo in fonia
                if (diff2 != diff + 1 || typed[diff] != cand[diff2] || typed[diff2] != cand[diff]) return null;
                return new ScpCandidate(cand, m == ConfusionMode.SSB ? 0.6 : 0.45, $"swap@{diff}");
            }
            double w = Confusion.Substitution(typed[diff], cand[diff], m);
            return new ScpCandidate(cand, w, $"{typed[diff]}→{cand[diff]}@{diff}");
        }
        // cand ha un carattere in più (manca nel ricevuto) o in meno (carattere spurio nel ricevuto)
        string longer = cand.Length > typed.Length ? cand : typed, shorter = ReferenceEquals(longer, cand) ? typed : cand;
        int p = 0;
        while (p < shorter.Length && shorter[p] == longer[p]) p++;
        for (int k = p; k < shorter.Length; k++) if (shorter[k] != longer[k + 1]) return null;
        char ch = longer[p];
        bool missing = cand.Length > typed.Length;
        double sc = Confusion.InsertDelete(ch, m, p == 0 || p == longer.Length - 1);
        return new ScpCandidate(cand, sc, missing ? $"+{ch}@{p}" : $"-{ch}@{p}");
    }
}

public enum ConfusionMode { CW, RTTY, SSB }

/// <summary>Pesi di confusione tra caratteri, per modo. Valori 0..1 (1 = errore molto comune).</summary>
public static class Confusion
{
    static readonly Dictionary<char, string> Morse = new()
    {
        ['A'] = ".-", ['B'] = "-...", ['C'] = "-.-.", ['D'] = "-..", ['E'] = ".", ['F'] = "..-.", ['G'] = "--.", ['H'] = "....",
        ['I'] = "..", ['J'] = ".---", ['K'] = "-.-", ['L'] = ".-..", ['M'] = "--", ['N'] = "-.", ['O'] = "---", ['P'] = ".--.",
        ['Q'] = "--.-", ['R'] = ".-.", ['S'] = "...", ['T'] = "-", ['U'] = "..-", ['V'] = "...-", ['W'] = ".--", ['X'] = "-..-",
        ['Y'] = "-.--", ['Z'] = "--..", ['0'] = "-----", ['1'] = ".----", ['2'] = "..---", ['3'] = "...--", ['4'] = "....-",
        ['5'] = ".....", ['6'] = "-....", ['7'] = "--...", ['8'] = "---..", ['9'] = "----.", ['/'] = "-..-.",
    };

    // ITA2 (Baudot-Murray): codice 5 bit (indice) → carattere, come nelle tabelle di fldigi/MMTTY.
    // Lettere e cifre condividono i codici (shift LTRS/FIGS): Q↔1, W↔2, E↔3, R↔4, T↔5, Y↔6, U↔7, I↔8, O↔9, P↔0, X↔/.
    const string Ita2Letters = "\0E\nA SIU\rDRJNFCKTZLWHYPQOBG\u0001MXV\u0002";
    const string Ita2Figures = "\03\n- '87\r$4',!:(5\")2#6019?&\u0001./;\u0002";
    static readonly Dictionary<char, int> Ita2Ltrs = Build(Ita2Letters, true);
    static readonly Dictionary<char, int> Ita2Figs = Build(Ita2Figures, false);

    static Dictionary<char, int> Build(string table, bool letters)
    {
        var d = new Dictionary<char, int>();
        for (int i = 0; i < table.Length; i++)
        {
            char c = table[i];
            if ((letters && c >= 'A' && c <= 'Z') || (!letters && ((c >= '0' && c <= '9') || c == '/'))) d[c] = i;
        }
        return d;
    }

    static readonly string[] SsbGroups = { "BCDEGPTVZ", "MN", "FSX", "AJK", "IY", "QUW", "5", "59", "17", "40", "68" };

    // Coppie classiche CW citate nelle liste di errori (rinforzo).
    static readonly string[] CwPairs = { "ET", "IS", "SH", "H5", "AN", "UV", "DB", "GW", "MO", "O0", "KR", "BX", "DN", "UA", "WJ", "J1", "V4", "B6", "Z7", "28", "39", "IE", "TM", "AR", "6B" };

    public static ConfusionMode ParseMode(string? mode)
    {
        var m = (mode ?? "").Trim().ToUpperInvariant();
        if (m is "RTTY" or "RY" or "DIGI" or "DG" or "FSK" or "AFSK" or "PSK") return ConfusionMode.RTTY;
        if (m is "SSB" or "PH" or "USB" or "LSB" or "FM" or "AM" or "PHONE") return ConfusionMode.SSB;
        return ConfusionMode.CW;
    }

    public static double Substitution(char a, char b, ConfusionMode mode)
    {
        if (a == b) return 1;
        a = char.ToUpperInvariant(a); b = char.ToUpperInvariant(b);
        switch (mode)
        {
            case ConfusionMode.CW:
            {
                if (!Morse.TryGetValue(a, out var ma) || !Morse.TryGetValue(b, out var mb)) return 0.05;
                // distanza di edit sugli elementi (punto/linea in più o in meno, scambio)
                int d = Lev(ma, mb);
                double w = d switch { 1 => 0.8, 2 => 0.4, 3 => 0.15, _ => 0.05 };
                // conteggio di elementi uguale con punti/linee invertiti (A/N, U/D...) è un errore di timing frequente
                if (ma.Length == mb.Length && Reverse(ma) == mb) w = Math.Max(w, 0.6);
                if (IsPair(CwPairs, a, b)) w = Math.Max(w, 0.9);
                return w;
            }
            case ConfusionMode.RTTY:
            {
                double w = 0.05;
                int ca = Code(a), cb = Code(b);
                if (ca >= 0 && cb >= 0)
                {
                    if (ca == cb) w = 0.95;                 // stesso codice, shift LTRS/FIGS perso
                    else
                    {
                        int h = PopCount(ca ^ cb);
                        w = h switch { 1 => 0.8, 2 => 0.3, _ => 0.05 };
                    }
                }
                return w;
            }
            default:
            {
                foreach (var g in SsbGroups)
                    if (g.Length > 1 && g.IndexOf(a) >= 0 && g.IndexOf(b) >= 0) return g.Length > 4 ? 0.7 : 0.8;
                return 0.05;
            }
        }
    }

    /// <summary>Peso per un carattere in più o in meno (es. in CW una E o una T spuria).</summary>
    public static double InsertDelete(char c, ConfusionMode mode, bool atEdge)
    {
        c = char.ToUpperInvariant(c);
        double w = mode switch
        {
            ConfusionMode.CW => c switch { 'E' or 'T' => 0.75, 'I' or 'A' or 'N' or 'M' => 0.4, _ => 0.15 },
            ConfusionMode.RTTY => 0.2,
            _ => 0.2,
        };
        // inserimenti/omissioni ai bordi (es. /P, prima lettera persa) sono più comuni
        return atEdge ? Math.Min(1, w + 0.1) : w;
    }

    public static int Code(char c) => Ita2Ltrs.TryGetValue(c, out var v) ? v : Ita2Figs.TryGetValue(c, out var f) ? f : -1;
    public static string? MorseOf(char c) => Morse.TryGetValue(char.ToUpperInvariant(c), out var m) ? m : null;

    static bool IsPair(string[] pairs, char a, char b)
    {
        foreach (var p in pairs) if ((p[0] == a && p[1] == b) || (p[0] == b && p[1] == a)) return true;
        return false;
    }

    static string Reverse(string s) { var a = s.ToCharArray(); Array.Reverse(a); return new string(a); }

    static int PopCount(int x) { int n = 0; while (x != 0) { n += x & 1; x >>= 1; } return n; }

    static int Lev(string s, string t)
    {
        var d = new int[s.Length + 1, t.Length + 1];
        for (int i = 0; i <= s.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= t.Length; j++) d[0, j] = j;
        for (int i = 1; i <= s.Length; i++)
            for (int j = 1; j <= t.Length; j++)
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (s[i - 1] == t[j - 1] ? 0 : 1));
        return d[s.Length, t.Length];
    }
}
