// YA-CONTEST — GPL-3.0-or-later
// Registrazione della propria voce: pulizia (rumble, silenzi, clic del mouse, volume uguale, bordi morbidi), giudizio su com'è
// venuta, salvataggio senza perdere niente, e l'elenco delle voci da registrare. Niente scheda audio: i campioni li dà chi lo usa.
namespace YaContest.Core.Audio;

public enum TakeProblem { None, Empty, TooLow, Clipped, Cut, TooLong }

/// <summary>Una registrazione: com'è arrivata dal microfono e ripulita.</summary>
public sealed record VoiceTake(float[] Raw, float[] Clean, int Rate, TakeProblem Problem)
{
    /// <summary>Si può tenere: negli altri casi c'è solo un consiglio.</summary>
    public bool Usable => Clean.Length > 0;

    public string Advice => Problem switch
    {
        TakeProblem.Empty => "Non ho sentito la voce: controlla il microfono scelto e rifai",
        TakeProblem.TooLow => "Il livello è basso: avvicinati al microfono, o alzalo in Windows, e rifai",
        TakeProblem.Clipped => "Il livello è troppo alto e la voce è distorta: allontanati dal microfono, o abbassalo in Windows, e rifai",
        TakeProblem.Cut => "La voce comincia o finisce tagliata: lascia mezzo secondo di silenzio prima e dopo, e rifai",
        TakeProblem.TooLong => "È lunga per una lettera sola: il messaggio durerebbe molto. Se vuoi, rifai",
        _ => $"Buona, {Clean.Length / (double)Rate:0.0} secondi. Riascoltala, poi tienila",
    };
}

public static class VoiceCleaner
{
    /// <summary>Livello del parlato in tutti i file (dB sotto il massimo, sulle sole parti forti): lettere e messaggi escono uguali.</summary>
    public const double TargetDb = -20;
    /// <summary>I picchi non superano questo valore, qualunque sia il livello.</summary>
    public const float MaxPeak = 0.95f;
    /// <summary>Silenzio lasciato prima e dopo la voce (ms): le consonanti deboli non si tagliano e fra due lettere resta un respiro.</summary>
    public const int BeforeMs = 40, AfterMs = 80;
    const int ClickMs = 50, ClickGapMs = 120;   // un colpo breve e isolato all'inizio o alla fine è il mouse, non la voce

    /// <param name="letter">Una lettera o una cifra, non un messaggio: se è lunga lo si dice.</param>
    /// <param name="denoise">Riduzione del rumore (stessa lunghezza, niente ritardo); null = nessuna.</param>
    public static VoiceTake Make(float[] raw, int rate, bool letter, Func<float[], float[]>? denoise = null)
    {
        var x = NoRumble(raw, rate);
        if (Speech(x, rate) == null) return new(raw, Array.Empty<float>(), rate, TakeProblem.Empty);   // prima della rete: sul solo rumore inventerebbe qualcosa
        if (denoise != null) x = denoise(x);
        if (Speech(x, rate) is not { } s) return new(raw, Array.Empty<float>(), rate, TakeProblem.Empty);
        int from = Math.Max(0, s.From - BeforeMs * rate / 1000), to = Math.Min(x.Length, s.To + AfterMs * rate / 1000);
        var y = x[from..to];
        double g = Math.Pow(10, Math.Min(40, TargetDb - LevelDb(y, rate)) / 20);
        float top = y.Max(v => Math.Abs(v)); if (top * g > MaxPeak) g = MaxPeak / top;
        for (int i = 0; i < y.Length; i++) y[i] *= (float)g;
        Fade(y, rate, 10, 25);
        float peak = raw.Max(v => Math.Abs(v)); int hot = raw.Count(v => Math.Abs(v) >= 0.985f);
        var p = hot >= 8 ? TakeProblem.Clipped : s.Cut ? TakeProblem.Cut : peak < 0.03f ? TakeProblem.TooLow : letter && y.Length > 2 * rate ? TakeProblem.TooLong : TakeProblem.None;
        return new(raw, y, rate, p);
    }

    /// <summary>Via la continua e il rimbombo sotto circa 70 Hz (due filtri del primo ordine).</summary>
    public static float[] NoRumble(float[] x, int rate)
    {
        double a = Math.Exp(-2 * Math.PI * 70 / rate); var y = (float[])x.Clone();
        for (int pass = 0; pass < 2 && y.Length > 0; pass++)
        {
            double last = y[0], o = 0;
            for (int i = 0; i < y.Length; i++) { double v = y[i]; o = a * (o + v - last); last = v; y[i] = (float)o; }
        }
        return y;
    }

    static double[] FramesDb(float[] x, int rate)
    {
        int f = rate / 100; var db = new double[x.Length / f];
        for (int i = 0; i < db.Length; i++)
        {
            double s = 0; for (int k = i * f; k < (i + 1) * f; k++) s += x[k] * (double)x[k];
            db[i] = s > 0 ? Math.Max(-120, 10 * Math.Log10(s / f)) : -120;
        }
        return db;
    }

    /// <summary>Dove comincia e dove finisce la voce (campioni); null se non c'è. Cut = comincia o finisce col bordo della registrazione.</summary>
    public static (int From, int To, bool Cut)? Speech(float[] x, int rate)
    {
        var db = FramesDb(x, rate); int n = db.Length, f = rate / 100;
        if (n < 10) return null;
        var sorted = db.OrderBy(v => v).ToArray();
        double floor = sorted[n / 10], top = sorted[n - 4];   // tre trame sole (30 ms) possono essere un clic
        if (top < -55 || top - floor < 10) return null;
        double thr = Math.Min(Math.Max(floor + 8, top - 35), top - 6);
        var runs = new List<(int From, int To)>();
        for (int i = 0; i < n; i++)
            if (db[i] > thr) { if (runs.Count > 0 && runs[^1].To == i) runs[^1] = (runs[^1].From, i + 1); else runs.Add((i, i + 1)); }
        bool Short((int From, int To) r) => (r.To - r.From) * 10 <= ClickMs;
        while (runs.Count > 1 && Short(runs[0]) && (runs[1].From - runs[0].To) * 10 >= ClickGapMs) runs.RemoveAt(0);
        while (runs.Count > 1 && Short(runs[^1]) && (runs[^1].From - runs[^2].To) * 10 >= ClickGapMs) runs.RemoveAt(runs.Count - 1);
        if (runs.Count == 0 || runs.Count == 1 && Short(runs[0])) return null;
        return (runs[0].From * f, runs[^1].To * f, runs[0].From == 0 || runs[^1].To == n);
    }

    /// <summary>Livello medio delle sole parti forti (entro 10 dB dalla più forte): le pause di un messaggio non contano.</summary>
    public static double LevelDb(float[] x, int rate)
    {
        var db = FramesDb(x, rate); if (db.Length == 0) return -120;
        double top = db.Max(); return 10 * Math.Log10(db.Where(v => v > top - 10).Average(v => Math.Pow(10, v / 10)));
    }

    /// <summary>Entrata e uscita a coseno: i bordi arrivano a zero.</summary>
    static void Fade(float[] y, int rate, int inMs, int outMs)
    {
        int a = Math.Min(inMs * rate / 1000, y.Length / 2), b = Math.Min(outMs * rate / 1000, y.Length / 2);
        for (int i = 0; i < a; i++) y[i] *= (float)(0.5 - 0.5 * Math.Cos(Math.PI * i / a));
        for (int i = 0; i < b; i++) y[^(i + 1)] *= (float)(0.5 - 0.5 * Math.Cos(Math.PI * i / b));
    }

    /// <summary>Copia coi bordi smussati di 3 ms: file fatti con altri programmi si uniscono senza schiocchi.</summary>
    public static float[] Soften(float[] x, int rate) { var y = (float[])x.Clone(); Fade(y, rate, 3, 3); return y; }

    /// <summary>Indicatore del microfono: dB del picco e che cosa ne pensa.</summary>
    public static (double Db, string Say) MicLevel(double peak)
    {
        double db = peak > 1e-5 ? 20 * Math.Log10(peak) : -100;
        return (db, db > -1 ? "troppo alto" : db > -30 ? "va bene" : db > -55 ? "basso" : "silenzio");
    }
}

/// <summary>Scrive le registrazioni senza perdere niente: gli originali, e i file che c'erano prima, restano nella cartella «originali».</summary>
public static class VoiceStore
{
    public const string Originals = "originali";

    public static void Save(string path, VoiceTake t, DateTime now)
    {
        var old = Path.Combine(Path.GetDirectoryName(path)!, Originals); Directory.CreateDirectory(old);
        string name = Path.GetFileNameWithoutExtension(path), stamp = now.ToString("yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture);
        string Free(string n) { var f = Path.Combine(old, n + ".wav"); for (int i = 2; File.Exists(f); i++) f = Path.Combine(old, $"{n}_{i}.wav"); return f; }
        QsoAudioFiles.WriteWav(Free($"{name}_{stamp}"), Pcm(t.Raw), t.Rate);
        var tmp = path + ".nuovo"; QsoAudioFiles.WriteWav(tmp, Pcm(t.Clean), t.Rate);   // un disco pieno non lascia un file a metà al posto di quello buono
        if (File.Exists(path)) File.Copy(path, Free($"{name}_prima_{stamp}"));
        File.Move(tmp, path, true);
    }

    static short[] Pcm(float[] x) => Array.ConvertAll(x, v => (short)Math.Clamp(Math.Round(v * 32767), short.MinValue, short.MaxValue));
}

/// <summary>Una cosa da registrare: una lettera, una cifra o il messaggio di un tasto.</summary>
/// <param name="Id">«A», «7», «/», «F1» oppure «SP.F1».</param>
/// <param name="Say">Che cosa dire.</param>
public sealed record VoiceItem(string Id, string Title, string Say)
{
    public bool Letter => Id.Length == 1;
    /// <summary>Messaggio per S&amp;P, facoltativo.</summary>
    public bool Sp => Id.StartsWith(Contest.MacroSeries.Sp, StringComparison.Ordinal);
}

/// <summary>Procedura guidata: una voce alla volta, avanti, indietro, salta, e si riprende da dove si era.</summary>
public sealed class VoiceGuide
{
    static readonly string[] Words =
    {
        "Alfa", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot", "Golf", "Hotel", "India", "Juliett", "Kilo", "Lima", "Mike", "November", "Oscar", "Papa",
        "Quebec", "Romeo", "Sierra", "Tango", "Uniform", "Victor", "Whiskey", "X-ray", "Yankee", "Zulu",
        "zero (o «oh»)", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "stroke",
    };

    readonly Func<VoiceItem, bool> _done;
    public IReadOnlyList<VoiceItem> Items { get; }
    public int Index { get; private set; }
    public VoiceItem Current => Items[Index];
    public int DoneCount => Items.Count(_done);
    public bool IsDone(VoiceItem i) => _done(i);

    /// <param name="label">Che cosa dire col tasto («F1», «SP.F1»).</param>
    /// <param name="resume">Voce a cui si era arrivati l'ultima volta; se non c'è, la prima che manca.</param>
    public VoiceGuide(Func<string, string> label, Func<VoiceItem, bool> done, string resume = "")
    {
        _done = done;
        Items = VoiceLetters.All.Select((c, i) => new VoiceItem(c.ToString(), c == '/' ? "Barra «/»" : i < 26 ? $"Lettera {c}" : $"Cifra {c}", Words[i]))
            .Concat(new[] { "", Contest.MacroSeries.Sp }.SelectMany(sp => Enumerable.Range(1, 12).Select(k => new VoiceItem($"{sp}F{k}", (sp.Length > 0 ? "Messaggio S&P F" : "Messaggio F") + k, label($"{sp}F{k}"))))).ToList();
        int at = Find(x => x.Id == resume); Index = Math.Max(0, at >= 0 ? at : Find(x => !done(x)));
    }

    int Find(Func<VoiceItem, bool> f) { for (int i = 0; i < Items.Count; i++) if (f(Items[i])) return i; return -1; }

    public void Go(int index) => Index = Math.Clamp(index, 0, Items.Count - 1);

    /// <summary>Alla voce seguente. <paramref name="missing"/>: solo quelle che mancano. Falso se non ce ne sono altre.</summary>
    public bool Next(bool missing)
    {
        for (int i = Index + 1; i < Items.Count; i++) if (!missing || !_done(Items[i])) { Index = i; return true; }
        return false;
    }

    /// <summary>La procedura non si apre, e si ferma, mentre si trasmette; "" se si può.</summary>
    public static string Blocked(bool transmitting, bool cqLoop) =>
        transmitting ? "Stai trasmettendo: la voce si registra a trasmissione finita" : cqLoop ? "Il CQ automatico è acceso: fermalo con Esc, poi registra la voce" : "";
}
