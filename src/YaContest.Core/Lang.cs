// YA-CONTEST — GPL-3.0-or-later
// Traduzione dell'interfaccia. L'italiano è la lingua di partenza: le chiavi sono i testi italiani, scritti nel codice come sempre.
//  - data/lingue/<codice>.txt (UTF-8), una voce per riga: <chiave italiana><TAB><traduzione>; «\n» = a capo; «# » a inizio riga = commento.
//    Un file con lo stesso nome in <configurazione>/lingue ha la precedenza (per correggere una traduzione senza ricompilare).
//  - Voce mancante: si mostra l'italiano. Con «it» non si carica niente e nessun testo viene toccato.
//  - Le finestre si traducono da sole nel momento in cui una scritta riceve il testo (YaContest.Panadapter/LangUi.cs, metodo di
//    IP-TRX-CTRL e YA-NEC): registri, file, messaggi trasmessi e confronti nel codice restano in italiano com'erano.
//  - I testi con dati dentro hanno chiavi col segnaposto («Trovati {0} QSO»): qui si riconosce il testo già composto, si
//    recuperano i dati e si scrive la frase tradotta intera. Il risultato resta in memoria (cache): un testo ripetuto costa una ricerca.
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core;

public static class Lang
{
    /// <summary>Le 38 lingue: codice, nome nella lingua stessa, cultura per i nomi dei giorni e dei mesi (stesso ordine di YA-PING).</summary>
    public static readonly (string Code, string Name, string Culture)[] Languages =
    {
        ("it", "Italiano", "it-IT"), ("en", "English", "en-GB"), ("de", "Deutsch", "de-DE"), ("fr", "Français", "fr-FR"), ("es", "Español", "es-ES"),
        ("pt", "Português (Portugal)", "pt-PT"), ("pt-br", "Português (Brasil)", "pt-BR"), ("nl", "Nederlands", "nl-NL"), ("sv", "Svenska", "sv-SE"),
        ("nb", "Norsk (bokmål)", "nb-NO"), ("da", "Dansk", "da-DK"), ("is", "Íslenska", "is-IS"), ("et", "Eesti", "et-EE"), ("lv", "Latviešu", "lv-LV"),
        ("lt", "Lietuvių", "lt-LT"), ("pl", "Polski", "pl-PL"), ("cs", "Čeština", "cs-CZ"), ("hu", "Magyar", "hu-HU"), ("ro", "Română", "ro-RO"),
        ("el", "Ελληνικά", "el-GR"), ("ru", "Русский", "ru-RU"), ("uk", "Українська", "uk-UA"), ("tr", "Türkçe", "tr-TR"), ("af", "Afrikaans", "af-ZA"),
        ("ar", "العربية", "ar-EG"), ("he", "עברית", "he-IL"), ("ur", "اردو", "ur-PK"), ("hi", "हिन्दी", "hi-IN"), ("bn", "বাংলা", "bn-BD"),
        ("th", "ไทย", "th-TH"), ("id", "Bahasa Indonesia", "id-ID"), ("tl", "Tagalog", "fil-PH"), ("zh", "中文 (简体)", "zh-CN"),
        ("zh-tw", "中文 (繁體)", "zh-TW"), ("ja", "日本語", "ja-JP"), ("ko", "한국어", "ko-KR"), ("sk", "Slovenčina", "sk-SK"), ("sl", "Slovenščina", "sl-SI"),
    };

    public static string Code { get; private set; } = "it";
    /// <summary>Cartella delle correzioni dell'utente (la imposta il programma; vuota = nessuna).</summary>
    public static string UserDir { get; set; } = "";
    public static string DataDir { get; set; } = Path.Combine(AppContext.BaseDirectory, "data", "lingue");

    sealed record Modello(string[] Parti, int[] Posti, string Trad, int Peso, bool Debole);

    // « per {0}», «{0} delle {1}»: da sole non bastano a riconoscere una frase
    static readonly HashSet<string> Particelle = new(StringComparer.Ordinal)
        { "a", "al", "alla", "alle", "con", "da", "dal", "dalla", "dalle", "del", "della", "delle", "di", "e", "fra", "i", "il", "in", "la", "le", "o", "per", "su", "sui", "sul", "è" };
    static bool SoloParticelle(string[] parti) => parti.SelectMany(p => Regex.Matches(p, @"\p{L}+").Select(x => x.Value)).All(Particelle.Contains);

    /// <summary>Un pezzo di frase (almeno tre parole) che non si sa tradurre.</summary>
    static bool FraseIgnota(Stato st, string s, int prof) => Regex.Matches(s, @"\p{Ll}{2,}").Count >= 3 && Componi(st, s, prof) == null;

    /// <summary>Tutto ciò che dipende dalla lingua, sostituito in blocco (lettura sicura da ogni thread).</summary>
    sealed class Stato
    {
        public readonly Dictionary<string, string> Voci = new(StringComparer.Ordinal);
        public readonly HashSet<string> Valori = new(StringComparer.Ordinal);
        public readonly Dictionary<char, List<Modello>> PerInizio = new(), PerFine = new();
        public readonly List<Modello> Liberi = new();
        public readonly ConcurrentDictionary<string, string?> Cache = new(StringComparer.Ordinal);
    }
    static volatile Stato _st = new();

    public static bool Active => _st.Voci.Count > 0;

    static string? Canonical(string? code)
    {
        foreach (var l in Languages) if (string.Equals(l.Code, code?.Trim(), StringComparison.OrdinalIgnoreCase)) return l.Code;
        return null;
    }

    /// <summary>Lingue da offrire: l'italiano e quelle che hanno il file della traduzione.</summary>
    public static IEnumerable<(string Code, string Name)> Available()
        => Languages.Where(l => l.Code == "it" || FileFor(l.Code) != null).Select(l => (l.Code, l.Name));

    /// <summary>Lingua all'avvio: quella salvata; se non è mai stata scelta quella del sistema (se c'è la traduzione), altrimenti l'italiano.</summary>
    public static void Init(string? saved)
    {
        var c = Canonical(saved);
        if (c == null) { c = Canonical(SystemCode()) ?? "it"; if (c != "it" && FileFor(c) == null) c = "it"; }
        Load(c);
    }

    static string SystemCode()
    {
        try
        {
            var ui = CultureInfo.CurrentUICulture; string name = ui.Name, two = ui.TwoLetterISOLanguageName.ToLowerInvariant();
            if (name.StartsWith("pt-BR", StringComparison.OrdinalIgnoreCase)) return "pt-br";
            if (two == "zh" && (name.Contains("TW") || name.Contains("HK") || name.Contains("MO") || name.Contains("Hant"))) return "zh-tw";
            return two is "no" or "nn" ? "nb" : two == "fil" ? "tl" : two;
        }
        catch { return "it"; }
    }

    static string? FileFor(string code)
    {
        foreach (var d in new[] { UserDir, DataDir })
            try { if (d.Length > 0 && Path.Combine(d, code + ".txt") is var f && File.Exists(f)) return f; } catch { }
        return null;
    }

    static IEnumerable<(string Key, string Val)> Read(string code)
    {
        string[] lines;
        try { lines = FileFor(code) is { } f ? File.ReadAllLines(f, Encoding.UTF8) : Array.Empty<string>(); } catch { yield break; }
        foreach (var l in lines)
        {
            if (l.Length == 0 || l.StartsWith("# ", StringComparison.Ordinal)) continue;   // «#AARRGGBB…» è una chiave, non un commento
            int tab = l.IndexOf('\t');
            if (tab <= 0 || string.IsNullOrWhiteSpace(l[(tab + 1)..])) continue;   // traduzione vuota: resta l'italiano
            yield return (Unescape(l[..tab]), Unescape(l[(tab + 1)..]));
        }
    }

    static string Unescape(string s) => s.Replace("\\n", "\n");

    static readonly Regex Posto = new(@"\{(\d+)(?:[,:][^{}]*)?\}", RegexOptions.CultureInvariant);

    public static void Load(string? code)
    {
        code = Canonical(code) ?? "it";
        var st = new Stato();
        if (code != "it")
            foreach (var (k, v) in Read(code)) { st.Voci[k] = v; st.Valori.Add(v); }
        foreach (var (k, v) in st.Voci)
        {
            if (k == v) continue;
            // pezzi che il codice attacca in coda o in testa ad altri testi (« (percorso lungo)», «⚠ LoTW: »): valgono come «{0} (percorso lungo)»
            bool coda = !char.IsLetterOrDigit(k[0]) && k[0] is ' ' or ',' or ':' or '\n', testa = k[^1] == ' ';
            if (coda || testa) Modello_((coda ? "{98}" : "") + k + (testa ? "{99}" : ""), (coda ? "{98}" : "") + v + (testa ? "{99}" : ""));
            if (k.Contains('{')) Modello_(k, v);
        }
        void Modello_(string k, string v)
        {
            var m = Posto.Matches(k);
            if (m.Count == 0) return;
            var parti = new string[m.Count + 1]; var posti = new int[m.Count]; int da = 0, i = 0;
            foreach (Match x in m) { parti[i] = k[da..x.Index]; posti[i++] = int.Parse(x.Groups[1].Value, CultureInfo.InvariantCulture); da = x.Index + x.Length; }
            parti[i] = k[da..];
            int peso = parti.Sum(p => p.Count(char.IsLetter));
            if (peso < 2) return;   // solo punteggiatura: si riconoscerebbe dappertutto
            var mod = new Modello(parti, posti, v, peso, SoloParticelle(parti));
            if (parti[0].Length > 0) Aggiungi(st.PerInizio, parti[0][0], mod);
            else if (parti[^1].Length > 0) Aggiungi(st.PerFine, parti[^1][^1], mod);
            else st.Liberi.Add(mod);
        }
        foreach (var l in st.PerInizio.Values.Concat(st.PerFine.Values).Append(st.Liberi)) l.Sort((a, b) => b.Peso.CompareTo(a.Peso));
        _st = st; Code = code;

        static void Aggiungi(Dictionary<char, List<Modello>> d, char c, Modello m) { if (!d.TryGetValue(c, out var l)) d[c] = l = new(); l.Add(m); }
    }

    /// <summary>Cultura della lingua scelta, per i nomi dei giorni e dei mesi.</summary>
    public static CultureInfo Culture
    {
        get { try { return CultureInfo.GetCultureInfo(Languages.First(l => l.Code == Code).Culture); } catch { return CultureInfo.InvariantCulture; } }
    }

    /// <summary>Un testo in un'altra lingua, senza cambiare quella in uso (avviso quando si sceglie una lingua nuova).</summary>
    public static string In(string code, string it)
    {
        foreach (var (k, v) in Read(code)) if (k == it) return v;
        return it;
    }

    const int MaxCache = 20000;

    /// <summary>Testo tradotto, anche se è già composto con numeri e nomi; quello che non si riconosce resta in italiano.</summary>
    public static string T(string it) => Try(it) ?? it;

    /// <summary>Come T, accorciato a <paramref name="max"/> caratteri: intestazioni delle tabelle a spaziatura fissa.</summary>
    public static string T(string it, int max) => T(it) is { } t && t.Length > max ? t[..(max - 1)] + "." : T(it);

    /// <summary>Come T, ma null se non c'è niente da cambiare.</summary>
    public static string? Try(string? it)
    {
        var st = _st;
        if (st.Voci.Count == 0 || string.IsNullOrEmpty(it)) return null;
        if (st.Voci.TryGetValue(it, out var t)) return t;
        if (it.Length < 2 || it.Length > 8000 || !Parole(it)) return null;
        if (st.Cache.TryGetValue(it, out var c)) return c;
        if (st.Valori.Contains(it)) return null;
        var r = Componi(st, it, 0);
        if (r == it) r = null;
        if (st.Cache.Count > MaxCache) st.Cache.Clear();   // frequenze e orari cambiano di continuo: non deve crescere senza fine
        st.Cache[it] = r;
        if (r != null) st.Cache.TryAdd(r, null);            // un testo già tradotto che torna indietro non si ritocca
        return r;
    }

    /// <summary>Almeno due lettere minuscole di fila: nominativi, bande, numeri e modi si saltano subito.</summary>
    static bool Parole(string s)
    {
        for (int i = 1; i < s.Length; i++) if (char.IsLower(s[i]) && char.IsLower(s[i - 1])) return true;
        return false;
    }

    static readonly string[] Separatori = { "\n", " · ", " — ", ": ", ", " };

    static string? Componi(Stato st, string s, int prof)
    {
        if (st.Voci.TryGetValue(s, out var t)) return t;
        if (prof > 6 || !Parole(s)) return null;
        // spazi doppi ai bordi (incolonnamenti, «   ·   »): si traduce il testo senza
        if (s.StartsWith("  ", StringComparison.Ordinal) || s.EndsWith("  ", StringComparison.Ordinal))
        {
            var c = s.Trim(' ');
            int i0 = s.IndexOf(c, StringComparison.Ordinal);
            if (c.Length > 0 && Componi(st, c, prof + 1) is { } r) return s[..i0] + r + s[(i0 + c.Length)..];
            if (c.Length > 0 && i0 == 1 && Componi(st, " " + c, prof + 1) is { } r1) return r1 + s[(i0 + c.Length)..];   // « (0 utenti)   »
        }
        // la stessa frase con segni o spazi intorno («⚠ …», «…:»)
        int a = 0, b = s.Length;
        while (a < b && !char.IsLetterOrDigit(s[a])) a++;
        while (b > a && !char.IsLetterOrDigit(s[b - 1])) b--;
        if (b - a > 1)
            for (int i = 0; i <= a; i += Math.Max(1, a))            // coi segni iniziali e senza
                for (int j = s.Length; j >= b; j--)                 // coi segni finali e via via senza
                    if (j - i < s.Length && st.Voci.TryGetValue(s[i..j], out t)) return s[..i] + t + s[j..];

        Modello? m = null; string[]? dati = null;
        string segni = "";
        void Prova(List<Modello>? l, string testo, string davanti)
        {
            if (l == null) return;
            foreach (var x in l)
            {
                if (m != null && x.Peso <= m.Peso) return;
                if (Riconosci(x, testo) is { } d) { m = x; dati = d; segni = davanti; return; }
            }
        }
        st.PerInizio.TryGetValue(s[0], out var l1); st.PerFine.TryGetValue(s[^1], out var l2);
        Prova(l1, s, ""); Prova(l2, s, ""); Prova(st.Liberi, s, "");
        if (a > 0 && a < s.Length && st.PerInizio.TryGetValue(s[a], out var l3)) Prova(l3, s[a..], s[..a]);   // «• Durata del contest: …»
        // una frase corta («{0} inviati») non deve prendersi un testo lungo fatto di pezzi riconosciuti
        if (m is { Peso: < 12 } && Dividi(st, s, prof, true) is { } pezzi) return pezzi;
        // se no una nota in italiano uscirebbe mescolata («DX für le stazioni non USA»)
        if (m is { Debole: true } && dati!.Any(x => FraseIgnota(st, x, prof + 1))) m = null;
        if (m != null)
        {
            var tr = m; var dd = dati!;
            return segni + Posto.Replace(tr.Trad, x =>
            {
                int i = Array.IndexOf(tr.Posti, int.Parse(x.Groups[1].Value, CultureInfo.InvariantCulture));
                return i < 0 ? "" : Componi(st, dd[i], prof + 1) ?? dd[i];
            });
        }
        return Dividi(st, s, prof, false);
    }

    /// <summary>Pezzi uniti da un separatore, tradotti uno per uno; con <paramref name="tutti"/> null se uno solo non si riconosce.</summary>
    static string? Dividi(Stato st, string s, int prof, bool tutti)
    {
        foreach (var sep in Separatori)
        {
            if (!s.Contains(sep, StringComparison.Ordinal)) continue;
            var pz = s.Split(sep); bool cambiato = false;
            for (int i = 0; i < pz.Length; i++)
                if (pz[i].Length > 0 && Componi(st, pz[i], prof + 1) is { } p) { pz[i] = p; cambiato = true; }
                else if ((tutti || sep == ", ") && Parole(pz[i]) && !(tutti && !pz[i].Contains(' ') && pz[i].Any(c => !char.IsLower(c))) && !st.Valori.Contains(pz[i])) return null;   // frase con le virgole tradotta a metà: meglio l'italiano intero
            return cambiato ? string.Join(sep, pz) : null;
        }
        return null;
    }

    /// <summary>I dati al posto dei segnaposto, o null se il testo non corrisponde.</summary>
    static string[]? Riconosci(Modello m, string s)
    {
        var p = m.Parti; int n = m.Posti.Length;
        if (!s.StartsWith(p[0], StringComparison.Ordinal) || !s.EndsWith(p[n], StringComparison.Ordinal)) return null;
        int pos = p[0].Length, fine = s.Length - p[n].Length;
        if (pos > fine) return null;
        var d = new string[n];
        for (int i = 1; i < n; i++)
        {
            int j = p[i].Length == 0 ? pos : s.IndexOf(p[i], pos, fine - pos, StringComparison.Ordinal);
            if (j < 0) return null;
            d[i - 1] = s[pos..j]; pos = j + p[i].Length;
        }
        d[n - 1] = s[pos..fine];
        return d;
    }
}
