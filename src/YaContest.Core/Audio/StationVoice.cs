// YA-CONTEST — GPL-3.0-or-later
// Più stazioni sullo stesso PC: la voce di ognuna. La prima usa i file generali, come sempre; dalla seconda in poi le registrazioni stanno in
// una cartella della stazione, coi nomi dei tasti («F1.wav», «SP_F2.wav», «CQWWSSB_F1.wav»). I messaggi sono gli stessi per tutte, e
// registrare per una stazione non tocca né i file né i messaggi delle altre. Un file generale, o della cartella di un operatore, si suona
// per un'altra stazione solo se l'operatore ha detto che va bene: dal file non si sa se dice il nominativo, e quello sbagliato non va in aria.
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.Audio;

/// <param name="Path">Il file da suonare, per esteso; "" se il tasto non ne ha.</param>
/// <param name="Of">La stazione per cui è registrato, se non è quella in uso: allora non si trasmette. "" = va bene.</param>
public sealed record VoiceFile(string Path, string Of = "");

/// <param name="Call">Nominativo in aria.</param>
/// <param name="Operator">Cartella con la voce di chi opera, per esteso; "" = nessuna.</param>
/// <param name="Contest">Id del contest aperto; "" se i messaggi dei contest sono esclusi.</param>
public sealed record StationVoice(StationBook Book, string Call, string WavDir, string Operator, string Contest, Func<string, bool> Exists)
{
    /// <summary>Cartella della stazione, per esteso; "" per la prima, che usa i file generali.</summary>
    public string Folder => Book.VoiceFolder(Call) is { Length: > 0 } f ? Path.Combine(WavDir, f) : "";
    public bool Own => Folder.Length > 0;
    /// <summary>Dove si registra: la cartella dell'operatore dentro quella della stazione, se ne ha una.</summary>
    public string Write => !Own || Operator.Length == 0 ? (Own ? Folder : Operator)
        : Path.Combine(Folder, OperatorVoice.FolderName(Operator.TrimEnd('/', '\\').Split('/', '\\')[^1]));
    IEnumerable<string> Folders => Own ? new[] { Write, Folder }.Distinct() : Enumerable.Empty<string>();

    /// <summary>Nome del file di un tasto nella cartella di una stazione.</summary>
    /// <param name="contest">Id del contest; "" = il messaggio generale.</param>
    public static string Name(string contest, string key) => (contest.Length > 0 ? OperatorVoice.FolderName(contest) + "_" : "") + key.Replace('.', '_') + ".wav";

    /// <summary>Come si chiama un file nell'elenco delle voci: il percorso dentro la cartella WAV, o il solo nome se sta altrove. Vale anche su un altro PC.</summary>
    public static string Id(string path, string wavDir)
    {
        if (string.IsNullOrWhiteSpace(path)) return "";
        string full = Path.GetFullPath(path), root = Path.GetFullPath(wavDir).TrimEnd('/', '\\') + Path.DirectorySeparatorChar;
        return full.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? full[root.Length..] : Path.GetFileName(full);
    }

    /// <summary>La registrazione fatta per questa stazione, per esteso; "" se non c'è.</summary>
    public string Recorded(bool contest, string key) =>
        contest && Contest.Length == 0 ? "" : Folders.Select(d => Path.Combine(d, Name(contest ? Contest : "", key))).FirstOrDefault(Exists) ?? "";

    /// <summary>Come <see cref="MessageChoice.VoiceKey"/>, contando anche le registrazioni della stazione.</summary>
    public string Key(string key, bool run, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest)
    {
        bool C(string k) => contest?.Voice.GetValueOrDefault(k) is { IsEmpty: false } || Recorded(true, k).Length > 0;
        bool G(string k) => general.GetValueOrDefault(k) is { IsEmpty: false } || Recorded(false, k).Length > 0;
        var sp = MacroSeries.Sp + key;
        return run ? key : C(sp) ? sp : C(key) ? key : G(sp) ? sp : key;
    }

    /// <summary>Come <see cref="MessageChoice.Voice"/>. Un tasto registrato solo per questa stazione prende {LOG}, {NR} e nominativo dal messaggio che partiva al suo posto.</summary>
    public (MessageSource From, VoiceMessage? Message) Pick(string key, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest)
    {
        var p = MessageChoice.Voice(key, general, contest);
        if (!Own) return p;
        bool only = p.From == MessageSource.Contest || Recorded(true, key).Length > 0;
        var from = only ? MessageSource.Contest : MessageSource.General;
        if (p.Message is { IsEmpty: false } || Recorded(only, key).Length == 0) return (from, p.Message);
        bool sp = key.StartsWith(MacroSeries.Sp, StringComparison.Ordinal);
        var like = sp && key != VoiceTarget.SpF1 ? Pick(key[MacroSeries.Sp.Length..], general, contest).Message : null;
        var label = new[] { p.Message?.Label, like?.Label, key == VoiceTarget.SpF1 ? "S&P" : "" }.FirstOrDefault(l => !string.IsNullOrWhiteSpace(l)) ?? "";
        return (from, new VoiceMessage { Label = label, Text = like?.Text ?? "", Composed = like?.Composed == true, WavPath = like?.WavPath ?? "" });
    }

    /// <summary>Il file di un tasto, e se si può trasmettere da questa stazione.</summary>
    /// <param name="key">«F2» o «SP.F2».</param>
    /// <param name="wav">Percorso per esteso di un file generale.</param>
    public VoiceFile File(string key, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest, Func<string, string> wav)
    {
        var (from, v) = Pick(key, general, contest); bool only = from == MessageSource.Contest;
        var mine = Recorded(only, key);
        // il messaggio del contest senza un file suo suona quello generale: anche qui
        if (mine.Length == 0 && only && string.IsNullOrWhiteSpace(contest?.Voice.GetValueOrDefault(key)?.WavPath)) mine = Recorded(false, key);
        if (mine.Length > 0) return Judge(mine, true);
        var all = wav((v?.WavPath ?? "").Trim());
        var f = Judge(OperatorVoice.File(all, key, v?.Composed == true, Operator, Exists), !Own);
        return f.Of.Length > 0 && all.Length > 0 && all != f.Path && Exists(all) && Judge(all, !Own) is { Of.Length: 0 } ok ? ok : f;
    }

    /// <param name="sure">Il file è al suo posto: se non si sa per chi è registrato, è di questa stazione.</param>
    VoiceFile Judge(string path, bool sure) => path.Length == 0 || !Exists(path) ? new(path) : new(path, Book.VoiceOf(Id(path, WavDir), Call, sure));

    /// <summary>I tasti che adesso suonerebbero la voce di un'altra stazione, e quindi non partono: tasto, file (<see cref="Id"/>), per esteso, di chi.</summary>
    public List<(string Key, string File, string Path, string Of)> Others(IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest, Func<string, string> wav)
    {
        var run = Enumerable.Range(1, 12).Select(k => $"F{k}").Concat(general.Keys).Concat(contest?.Voice.Keys ?? Enumerable.Empty<string>()).Where(k => !k.StartsWith(MacroSeries.Sp, StringComparison.Ordinal)).Distinct().ToList();
        return run.Concat(run.Select(k => Key(k, false, general, contest))).Distinct().Select(k => (k, f: File(k, general, contest, wav)))
            .Where(x => x.f.Of.Length > 0).Select(x => (x.k, Id(x.f.Path, WavDir), x.f.Path, x.f.Of)).ToList();
    }

    /// <summary>Cartella delle lettere e delle cifre con cui dire un testo: la prima che le ha tutte. Una lettera non dice il nominativo di nessuno, e quelle generali vanno sempre bene.</summary>
    public string LettersDir(string text, string general) =>
        Folders.Select(d => OperatorVoice.LettersDir(text, d, "", Exists)).FirstOrDefault(d => d.Length > 0) ?? OperatorVoice.LettersDir(text, Operator, general, Exists);

    /// <summary>Le cartelle da cui possono venire le lettere, oltre a quella generale.</summary>
    public List<string> LetterFolders => Folders.Append(Operator).Where(d => d.Length > 0).ToList();
}
