// YA-CONTEST — GPL-3.0-or-later
// Messaggi F1–F12 oltre a quelli generali: la serie di un contest e il profilo di un operatore. Facoltativi: un tasto che la serie non ha
// prende il messaggio generale.
// Chi vince, tasto per tasto: il TESTO è del contest, poi dell'operatore, poi generale; la VOCE e la VELOCITÀ sono dell'operatore.
// In S&P si guarda una serie alla volta: il suo messaggio S&P, poi il suo di RUN, e solo dopo la serie seguente. Quello che si è scritto per
// un contest vince sempre, anche su un messaggio S&P generale: altrimenti in S&P partirebbe uno scambio che per quel contest è sbagliato.
using System.Text.Json;
using System.Text.Json.Serialization;
using YaContest.Core.Export;

namespace YaContest.Core.Contest;

public enum MessageSource { General, Contest, Operator }

public sealed class VoiceMessage
{
    public string Label { get; set; } = "";
    public string Text { get; set; } = "";
    public string WavPath { get; set; } = "";
    /// <summary>Se vero, il messaggio è composto con la voce registrata lettera per lettera (es. il nominativo).</summary>
    public bool Composed { get; set; }
    /// <summary>Niente da mandare né da registrare: in S&amp;P vale il messaggio di RUN, in una serie di contest quello generale.</summary>
    [JsonIgnore]
    public bool IsEmpty => string.IsNullOrWhiteSpace(WavPath) && string.IsNullOrWhiteSpace(Text) && !Composed;
}

/// <summary>I messaggi cambiati per un contest; le chiavi sono quelle dei messaggi generali («CW.F1», «SP.CW.F1»; in fonia «F1», «SP.F1»).</summary>
public sealed class ContestMessages
{
    /// <summary>Nome del contest, per mostrarlo anche quando è aperto un altro log.</summary>
    public string Name { get; set; } = "";
    public Dictionary<string, string> Macros { get; set; } = new();
    public Dictionary<string, VoiceMessage> Voice { get; set; } = new();
    [JsonIgnore] public bool IsEmpty => Macros.Count == 0 && Voice.Count == 0;
}

/// <summary>Profilo di un operatore: la sua voce (una cartella), i suoi testi CW e RTTY, la sua velocità.</summary>
public sealed class OperatorProfile
{
    /// <summary>Cartella con la sua voce, dentro la cartella WAV o per esteso; vuota = la voce generale.</summary>
    public string VoiceFolder { get; set; } = "";
    /// <summary>Velocità del CW; 0 = quella generale.</summary>
    public int CwWpm { get; set; }
    public Dictionary<string, string> Macros { get; set; } = new();
    [JsonIgnore] public bool IsEmpty => Macros.Count == 0 && CwWpm <= 0 && string.IsNullOrWhiteSpace(VoiceFolder);
}

/// <summary>Un messaggio scelto: da quale serie viene, con quale chiave, e il testo.</summary>
public readonly record struct MessagePick(MessageSource From, string Key, string Text)
{
    /// <summary>È la versione S&amp;P del tasto.</summary>
    public bool IsSp => Key.StartsWith(MacroSeries.Sp, StringComparison.Ordinal);
}

public static class MessageChoice
{
    /// <summary>Il messaggio CW o RTTY di un tasto («CW.F2»), fra quello del contest, dell'operatore e generale.</summary>
    public static MessagePick Text(string key, bool run, IReadOnlyDictionary<string, string> general, ContestMessages? contest, OperatorProfile? op)
    {
        var keys = run ? new[] { key } : new[] { MacroSeries.Sp + key, key };
        foreach (var (from, d) in new (MessageSource, IReadOnlyDictionary<string, string>?)[] { (MessageSource.Contest, contest?.Macros), (MessageSource.Operator, op?.Macros), (MessageSource.General, general) })
            foreach (var k in keys)
                if (d?.GetValueOrDefault(k) is { } t && !string.IsNullOrWhiteSpace(t)) return new(from, k, t);
        return new(MessageSource.General, key, general.GetValueOrDefault(key) ?? "");
    }

    /// <summary>In fonia, il tasto («F2» o «SP.F2») del messaggio in uso, con lo stesso ordine: contest S&amp;P, contest RUN, generale S&amp;P, generale RUN.</summary>
    public static string VoiceKey(string key, bool run, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest)
    {
        var sp = MacroSeries.Sp + key;
        if (run) return key;
        if (contest?.Voice.GetValueOrDefault(sp) is { IsEmpty: false }) return sp;
        if (contest?.Voice.GetValueOrDefault(key) is { IsEmpty: false }) return key;
        return general.GetValueOrDefault(sp) is { IsEmpty: false } ? sp : key;
    }

    /// <summary>Il messaggio vocale di un tasto («F2», «SP.F2»): quello del contest, se c'è, altrimenti il generale. L'etichetta o il file che mancano sono quelli generali.</summary>
    public static (MessageSource From, VoiceMessage? Message) Voice(string key, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest)
    {
        var g = general.GetValueOrDefault(key);
        if (contest?.Voice.GetValueOrDefault(key) is not { IsEmpty: false } c) return (MessageSource.General, g);
        if (g == null) return (MessageSource.Contest, c);
        static string Or(string a, string b) => string.IsNullOrWhiteSpace(a) ? b : a;
        return (MessageSource.Contest, new VoiceMessage { Label = Or(c.Label, g.Label), Text = c.Text, WavPath = Or(c.WavPath, g.WavPath), Composed = c.Composed });
    }
}

/// <summary>
/// La voce di un operatore: una cartella con i file che si chiamano come quelli generali. Il messaggio resta quello del contest o generale,
/// cambia solo chi lo dice; un file che manca si prende da quelli generali.
/// </summary>
public static class OperatorVoice
{
    /// <summary>Cartella per esteso; "" = nessuna.</summary>
    public static string Folder(string? folder, string wavDir) =>
        string.IsNullOrWhiteSpace(folder) ? "" : Path.IsPathRooted(folder.Trim()) ? folder.Trim() : Path.Combine(wavDir, folder.Trim());

    /// <summary>Nome di cartella per un nominativo («IK0ABC/P» → «IK0ABC-P»).</summary>
    public static string FolderName(string call)
    {
        var bad = Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\', ':' }).ToHashSet();
        return new string(call.Trim().ToUpperInvariant().Select(c => bad.Contains(c) ? '-' : c).ToArray());
    }

    /// <summary>
    /// Il file da suonare. Un tasto senza file prende «F1.wav» … «F12.wav» dell'operatore, se c'è; non la voce composta (dice il nominativo)
    /// e non i tasti di S&amp;P (lì senza file si parla al microfono).
    /// </summary>
    /// <param name="general">File del messaggio, per esteso; "" se non ne ha.</param>
    /// <param name="key">«F2» o «SP.F2».</param>
    public static string File(string general, string key, bool composed, string folder, Func<string, bool> exists)
    {
        if (folder.Length == 0) return general;
        if (general.Length > 0) { var own = Path.Combine(folder, Path.GetFileName(general)); return exists(own) ? own : general; }
        if (composed || key.StartsWith(MacroSeries.Sp, StringComparison.Ordinal)) return "";
        var mine = Path.Combine(folder, key + ".wav");
        return exists(mine) ? mine : "";
    }

    /// <summary>File di una lettera o cifra registrata: «a.wav», «9.wav», «stroke.wav».</summary>
    public static string Letter(char c) => (c == '/' ? "stroke" : c.ToString().ToLowerInvariant()) + ".wav";

    /// <summary>Da dove si prendono le lettere di un testo: dalla cartella dell'operatore solo se ci sono tutte, per non mescolare due voci in un nominativo.</summary>
    public static string LettersDir(string text, string folder, string general, Func<string, bool> exists)
    {
        var need = text.Where(c => char.IsLetterOrDigit(c) || c == '/').Select(char.ToUpperInvariant).Distinct().ToList();
        return folder.Length > 0 && need.Count > 0 && need.All(c => exists(Path.Combine(folder, Letter(c)))) ? folder : general;
    }
}

/// <summary>Le serie dei contest e i profili degli operatori. Stanno in un file loro: una versione che non li conosce non li tocca.</summary>
public sealed class MessageStore
{
    /// <summary>Spento: le serie dei contest restano, ma non si usano.</summary>
    public bool ContestsOn { get; set; } = true;
    /// <summary>Spento: i profili degli operatori restano, ma non si usano.</summary>
    public bool OperatorsOn { get; set; } = true;
    /// <summary>Id del contest → messaggi.</summary>
    public Dictionary<string, ContestMessages> Contests { get; set; } = new();
    /// <summary>Nominativo → profilo.</summary>
    public Dictionary<string, OperatorProfile> Operators { get; set; } = new();

    [JsonIgnore] public bool IsDefault => ContestsOn && OperatorsOn && Contests.Count == 0 && Operators.Count == 0;

    /// <summary>La serie da usare; null se non c'è o se è esclusa.</summary>
    public ContestMessages? Contest(string id) => ContestsOn ? Contests.GetValueOrDefault(id) : null;
    /// <summary>Il profilo da usare; null senza operatore, senza profilo o se sono esclusi.</summary>
    public OperatorProfile? Operator(string call) => OperatorsOn ? Operators.GetValueOrDefault(KeyOf(call)) : null;

    /// <summary>Chiave del profilo: il nominativo com'è scritto o, se non c'è, lo stesso con o senza /P; altrimenti quello scritto.</summary>
    public string KeyOf(string call)
    {
        var c = call.Trim().ToUpperInvariant();
        if (c.Length == 0 || Operators.ContainsKey(c)) return c;
        var b = EdiChecker.BaseCall(c);
        return Operators.Keys.FirstOrDefault(k => EdiChecker.BaseCall(k) == b) ?? c;
    }

    /// <summary>Scrive un testo nella serie del contest o nel profilo, che nasce se non c'è; vuoto = torna il messaggio generale.</summary>
    /// <param name="id">Id del contest o nominativo.</param>
    /// <param name="name">Nome del contest.</param>
    public void SetText(MessageSource to, string id, string name, string key, string? text)
    {
        var macros = to == MessageSource.Contest ? Open(id, name).Macros : OpenOperator(id).Macros;
        if (string.IsNullOrWhiteSpace(text)) macros.Remove(key); else macros[key] = text;
        Clean();
    }

    /// <summary>Scrive un messaggio vocale nella serie del contest; vuoto = torna quello generale.</summary>
    public void SetVoice(string id, string name, string key, VoiceMessage? v)
    {
        var voice = Open(id, name).Voice;
        if (v is not { IsEmpty: false }) voice.Remove(key); else voice[key] = v;
        Clean();
    }

    public ContestMessages Open(string id, string name)
    {
        if (!Contests.TryGetValue(id, out var c)) Contests[id] = c = new ContestMessages();
        if (name.Length > 0) c.Name = name;
        return c;
    }

    public OperatorProfile OpenOperator(string call)
    {
        var k = KeyOf(call);
        if (!Operators.TryGetValue(k, out var p)) Operators[k] = p = new OperatorProfile();
        return p;
    }

    /// <summary>Toglie le serie e i profili rimasti vuoti.</summary>
    public void Clean()
    {
        foreach (var k in Contests.Where(x => x.Value.IsEmpty || x.Key.Length == 0).Select(x => x.Key).ToList()) Contests.Remove(k);
        foreach (var k in Operators.Where(x => x.Value.IsEmpty || x.Key.Length == 0).Select(x => x.Key).ToList()) Operators.Remove(k);
    }

    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    public string ToText() => JsonSerializer.Serialize(this, Opts);

    /// <summary>Legge il file; null (o un'eccezione) se non si capisce. Le voci nulle si saltano.</summary>
    public static MessageStore? Parse(string text)
    {
        if (JsonSerializer.Deserialize<MessageStore>(text, Opts) is not { } s) return null;
        var contests = s.Contests ?? new(); var operators = s.Operators ?? new();
        s.Contests = new(); s.Operators = new();
        foreach (var (id, c) in contests)
        {
            if (c == null) continue;
            c.Name ??= ""; c.Macros = NoNulls(c.Macros); c.Voice = NoNulls(c.Voice);
            foreach (var v in c.Voice.Values) { v.Label ??= ""; v.Text ??= ""; v.WavPath ??= ""; }
            s.Contests[id] = c;
        }
        foreach (var (call, p) in operators)
        {
            if (p == null) continue;
            p.VoiceFolder ??= ""; p.Macros = NoNulls(p.Macros);
            s.Operators[call.Trim().ToUpperInvariant()] = p;
        }
        return s;
    }

    static Dictionary<string, T> NoNulls<T>(Dictionary<string, T>? d) where T : class =>
        d == null ? new() : d.Where(x => x.Value != null).ToDictionary(x => x.Key, x => x.Value);

    public MessageStore Clone() => Parse(ToText())!;
}

/// <summary>Contest e operatore di cui si usano i messaggi. Durante un messaggio restano quelli di prima: il cambio entra alla fine.</summary>
public sealed class MessageUse
{
    public string Contest { get; private set; } = "";
    public string ContestName { get; private set; } = "";
    /// <summary>Vuoto = nessun operatore indicato: messaggi, voce e velocità generali.</summary>
    public string Operator { get; private set; } = "";

    /// <summary>Segue il log aperto e chi opera. Vero se il cambio c'è ma deve aspettare la fine della trasmissione.</summary>
    public bool Follow(string contest, string name, string op, bool sending)
    {
        op = op.Trim().ToUpperInvariant();
        if (contest == Contest && op == Operator) { ContestName = name; return false; }
        if (sending) return true;
        Contest = contest; ContestName = name; Operator = op;
        return false;
    }
}
