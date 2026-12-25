// YA-CONTEST — GPL-3.0-or-later
// WAE RTTY: ricerca delle righe QTC («0000 IC8TEM 999», «0000-IC8TEM-999») nel testo ricevuto, anche disturbato.
// Una piccola rete neurale (models/qtcnet.bin, addestrata da tools/qtcnet/train.py su testo RTTY sintetico guastato come fa la
// propagazione) dà a ogni carattere la probabilità di essere ora, nominativo, numero, separatore o altro; un percorso ottimo
// (Viterbi) sceglie le righe. Poi si rimettono in cifre o in lettere i caratteri arrivati nel registro sbagliato.
// C# puro, senza librerie: gira anche su Windows 7.
using System.Text;
using System.Text.RegularExpressions;
using YaContest.Core.Data;

namespace YaContest.Core.Contest;

/// <summary>Riga QTC trovata. Sure = letta pulita; altrimenti va controllata (corretta, incerta o incompleta: i campi mancanti sono vuoti).</summary>
public sealed record QtcHit(string Time, string Call, string Nr, bool Sure, int Start, int End);

public static class QtcNet
{
    const int O = 0, T = 1, C = 2, N = 3, S = 4;
    static readonly Lazy<Model?> Net = new(Load);
    /// <summary>Falso se il modello manca: restano le sole righe pulite.</summary>
    public static bool Available => Net.Value != null;

    sealed class Model
    {
        public int W, Nc, H1, H2, K;
        public float[] E = null!, G = null!, B1 = null!, W2 = null!, B2 = null!, W3 = null!, B3 = null!;
    }

    static Model? Load()
    {
        using var s = typeof(QtcNet).Assembly.GetManifestResourceStream("qtcnet.bin");
        if (s == null) return null;
        using var r = new BinaryReader(s);
        if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "QTCN") return null;
        var m = new Model { W = r.ReadInt32(), Nc = r.ReadInt32(), H1 = r.ReadInt32(), H2 = r.ReadInt32(), K = r.ReadInt32() };
        float[] M(int n) { float k = r.ReadSingle(); var b = r.ReadBytes(n); var a = new float[n]; for (int i = 0; i < n; i++) a[i] = (sbyte)b[i] * k; return a; }
        int win = 2 * m.W + 1;
        m.E = M(win * m.Nc * m.H1); m.G = M(win * m.H1); m.B1 = M(m.H1); m.W2 = M(m.H1 * m.H2); m.B2 = M(m.H2); m.W3 = M(m.H2 * m.K); m.B3 = M(m.K);
        return m;
    }

    // simbolo = lettera dello stesso codice Baudot (0–25), 26 spazio, 27 a capo, 28 fuori dal testo; registro figure sì/no
    static (int Sym, bool Fig) Symbol(char ch)
    {
        ch = char.ToUpperInvariant(ch);
        if (ch is >= 'A' and <= 'Z') return (ch - 'A', false);
        if (ch == '\n') return (27, false);
        if (ch <= ' ') return (26, false);
        var l = Ita2Shift.ToLetters(ch.ToString())[0];
        return l is >= 'A' and <= 'Z' ? (l - 'A', true) : (26, false);
    }

    /// <summary>Logaritmo della probabilità di ogni classe per ogni carattere.</summary>
    static float[,]? Run(string text)
    {
        if (Net.Value is not { } m) return null;
        int n = text.Length, win = 2 * m.W + 1;
        var sy = text.Select(Symbol).ToArray();
        var res = new float[n, m.K];
        var a1 = new float[m.H1]; var a2 = new float[m.H2]; var z = new float[m.K];
        for (int i = 0; i < n; i++)
        {
            Array.Copy(m.B1, a1, m.H1);
            for (int p = 0; p < win; p++)
            {
                int j = i + p - m.W; var (sm, fig) = j < 0 || j >= n ? (28, false) : sy[j];
                int e = (p * m.Nc + sm) * m.H1, g = p * m.H1;
                for (int h = 0; h < m.H1; h++) a1[h] += m.E[e + h];
                if (fig) for (int h = 0; h < m.H1; h++) a1[h] += m.G[g + h];
            }
            Array.Copy(m.B2, a2, m.H2);
            for (int h = 0; h < m.H1; h++) if (a1[h] > 0) for (int k = 0; k < m.H2; k++) a2[k] += a1[h] * m.W2[h * m.H2 + k];
            Array.Copy(m.B3, z, m.K);
            for (int h = 0; h < m.H2; h++) if (a2[h] > 0) for (int k = 0; k < m.K; k++) z[k] += a2[h] * m.W3[h * m.K + k];
            float mx = z.Max(), sum = 0;
            for (int k = 0; k < m.K; k++) sum += MathF.Exp(z[k] - mx);
            for (int k = 0; k < m.K; k++) res[i, k] = MathF.Max(-12, z[k] - mx - MathF.Log(sum));
        }
        return res;
    }

    // stati del percorso: 0 altro · 1–5 ora · 6–7 separatore · 8–22 nominativo · 23–24 separatore · 25–29 numero
    const int T1 = 1, Tn = 5, S1 = 6, C1 = 8, Cn = 22, S2 = 23, N1 = 25, Nn = 29, States = 30;
    static int ClassOf(int st) => st == 0 ? O : st <= Tn ? T : st < C1 ? S : st <= Cn ? C : st < N1 ? S : N;

    static readonly List<(int From, float Cost)>[] Prev = BuildPrev();
    static List<(int, float)>[] BuildPrev()
    {
        var p = new List<(int, float)>[States];
        for (int i = 0; i < States; i++) p[i] = new();
        void A(int from, int to, float cost = 0) => p[to].Add((from, cost));
        A(0, 0); A(0, T1); A(0, C1, 5);                                  // riga senza ora: possibile ma costa
        for (int i = T1; i < Tn; i++) A(i, i + 1, i >= T1 + 3 ? 2 : 0);
        for (int i = T1 + 1; i <= Tn; i++) { float c = i == T1 + 3 ? 0 : 1.5f; A(i, S1, c); A(i, C1, c + 2); }   // separatore perso
        A(S1, S1 + 1); A(S1 + 1, S1 + 1); A(S1, C1); A(S1 + 1, C1);
        for (int i = C1; i < Cn; i++) A(i, i + 1);
        for (int i = C1 + 2; i <= Cn; i++) { A(i, S2); A(i, N1, 2); A(i, 0, 5); }                                // riga senza numero
        A(S2, S2 + 1); A(S2 + 1, S2 + 1); A(S2, N1); A(S2 + 1, N1); A(S2, 0, 5); A(S2 + 1, 0, 5);
        for (int i = N1; i < Nn; i++) A(i, i + 1, i >= N1 + 3 ? 2 : 0);
        for (int i = N1; i <= Nn; i++) { A(i, 0); A(i, T1, 1); }
        return p;
    }

    static readonly Regex CallRx = new(@"^(?:[A-Z0-9]{1,4}/)?(?:[A-Z]{1,2}|[0-9][A-Z]|[A-Z][0-9])[0-9]{1,3}[A-Z]{1,4}(?:/[A-Z0-9]{1,4})?$", RegexOptions.Compiled);
    public static bool LooksLikeCall(string c) => CallRx.IsMatch(c);

    /// <summary>
    /// Righe QTC nel testo. <paramref name="known"/>: il nominativo è noto (log, MASTER.SCP): sceglie fra due letture possibili e
    /// una riga corretta resta comunque da controllare.
    /// </summary>
    public static List<QtcHit> Find(string text, Func<string, bool>? known = null)
    {
        var hits = new List<QtcHit>();
        text = text.ToUpperInvariant();
        // righe pulite: la forma basta
        foreach (var (l, a, b) in QtcRules.ParseLinesAt(text)) if (LooksLikeCall(l.Call)) hits.Add(new QtcHit(l.Time, l.Call, l.Nr, true, a, b));
        if (Run(text) is not { } lp) return hits;
        int n = text.Length;
        var score = new float[States]; var next = new float[States]; var back = new byte[n, States];
        Array.Fill(score, float.NegativeInfinity); score[0] = 0;
        for (int i = 0; i < n; i++)
        {
            for (int s = 0; s < States; s++)
            {
                float best = float.NegativeInfinity; int from = 0;
                foreach (var (f, c) in Prev[s]) if (score[f] - c > best) { best = score[f] - c; from = f; }
                // una riga QTC non attraversa l'a capo
                next[s] = text[i] == '\n' && s != 0 ? float.NegativeInfinity : best + lp[i, ClassOf(s)];
                back[i, s] = (byte)from;
            }
            (score, next) = (next, score);
        }
        int end = 0;
        for (int s = 1; s < States; s++) if ((s >= N1 || s >= C1 + 2 && s < N1) && score[s] - (s < N1 ? 5 : 0) > score[end]) end = s;
        var path = new int[n];
        for (int i = n - 1, s = end; i >= 0; i--) { path[i] = s; s = back[i, s]; }
        for (int i = 0; i < n;)
        {
            if (path[i] == 0) { i++; continue; }
            int a = i; i++;
            while (i < n && path[i] != 0 && !(path[i] == T1 && path[i - 1] >= C1) ) i++;
            string Part(int k) => new(Enumerable.Range(a, i - a).Where(j => ClassOf(path[j]) == k).Select(j => text[j]).ToArray());
            float conf = Enumerable.Range(a, i - a).Average(j => lp[j, ClassOf(path[j])]);
            if (hits.Any(h => h.Sure && h.Start < i && h.End > a)) continue;   // già letta pulita
            if (conf < -0.9f) continue;                                       // troppo incerta: meglio chiederla
            string tm = Digits(Part(T)), call = FixCall(Part(C), known), nr = Digits(Part(N));
            if (tm.Length == 3) tm = "0" + tm;
            if (!(tm.Length == 4 && string.CompareOrdinal(tm, "2359") <= 0 && tm[2] < '6')) tm = "";
            if (nr.Length > 4) nr = "";
            if (nr == "599" && text[..a].TrimEnd().EndsWith("599")) continue;   // scambi, non QTC
            if (call.Length < 3 || (tm.Length == 0 ? 1 : 0) + (nr.Length == 0 ? 1 : 0) + (LooksLikeCall(call) ? 0 : 1) > 1) continue;
            hits.Add(new QtcHit(tm, call, nr, false, a, i));
        }
        return hits.OrderBy(h => h.Start).ToList();
    }

    /// <summary>Cifre, anche arrivate in lettere (Q→1 … P→0); "" se resta altro.</summary>
    static string Digits(string w)
    {
        var d = new string(w.Select(Ita2Shift.DigitOf).ToArray());
        return d.All(char.IsDigit) ? d : "";
    }

    /// <summary>Nominativo con i caratteri nel registro giusto: si prova ogni carattere com'è e nell'altro registro e si tiene la forma
    /// da nominativo con meno cambi (a pari cambi quella nota).</summary>
    static string FixCall(string w, Func<string, bool>? known)
    {
        if (LooksLikeCall(w) || w.Length is < 3 or > 12) return w;
        var alt = w.Select(c => { var l = Ita2Shift.ToLetters(c.ToString())[0]; var f = Ita2Shift.DigitOf(c); return char.IsLetter(c) ? f : l; }).ToArray();
        string? best = null; double bs = double.MaxValue;
        for (int mask = 1; mask < 1 << w.Length; mask++)
        {
            int flips = 0; bool ok = true; var a = w.ToCharArray();
            for (int i = 0; i < a.Length && ok; i++) if ((mask >> i & 1) != 0) { ok = alt[i] != a[i]; a[i] = alt[i]; flips++; }
            if (!ok || flips >= bs + 1) continue;
            var c = new string(a);
            if (!LooksLikeCall(c)) continue;
            double sc = flips - (known?.Invoke(c) == true ? 1.5 : 0);
            if (sc < bs) { bs = sc; best = c; }
        }
        return best ?? new string(w.Where(c => char.IsLetterOrDigit(c) || c == '/').ToArray());
    }
}

/// <summary>Lettura man mano che il testo arriva: una riga si consegna quando è finita (a capo, o abbastanza testo dopo).</summary>
public sealed class QtcReader
{
    const int Margin = 14;   // caratteri dopo la riga prima di fidarsi, se non c'è l'a capo
    readonly StringBuilder _buf = new();
    int _seen;
    public Func<string, bool>? Known { get; set; }

    public void Reset() { _buf.Clear(); _seen = 0; }

    /// <summary>Testo appena decodificato → righe finite e intestazioni «QTC n/m».</summary>
    public (List<QtcHit> Rows, (int Serial, int Count)? Header) Feed(string chars)
    {
        var rows = new List<QtcHit>(); (int, int)? head = null;
        foreach (var ch in chars)
        {
            if (ch is '\n' or '\r') { Take(true, rows, ref head); Reset(); continue; }
            _buf.Append(ch);
        }
        if (_buf.Length - _seen >= 4) { Take(false, rows, ref head); _seen = _buf.Length; }
        if (_buf.Length > 240) { _buf.Remove(0, 80); _seen = _buf.Length; }
        return (rows, head);
    }

    void Take(bool complete, List<QtcHit> rows, ref (int, int)? head)
    {
        if (_buf.Length < 6) return;
        var t = _buf.ToString();
        if (QtcRules.ParseHeader(complete ? t : t[..(t.LastIndexOf(' ') + 1)]) is { } h) head = h;
        int cut = 0;
        foreach (var r in QtcNet.Find(t, Known))
        {
            // pulita: basta lo spazio dopo il numero; dalla rete: serve vedere cosa segue. Incompleta: solo a fine riga
            bool full = r.Time.Length > 0 && r.Nr.Length > 0;
            if (!complete && (r.Sure ? r.End >= t.Length : !full || r.End + Margin > t.Length)) continue;
            rows.Add(r); cut = Math.Max(cut, r.End);
        }
        if (cut > 0) { _buf.Remove(0, cut); _seen = 0; }
    }
}
