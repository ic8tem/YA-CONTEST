// YA-CONTEST — GPL-3.0-or-later
// Dove va la registrazione di un messaggio F1–F12 (di RUN o di S&P): per tutti i contest o solo per quello aperto, con la voce di tutti
// o con quella di chi opera. Registrare un tasto non cambia mai quello che dicono gli altri tasti, gli altri contest o gli altri operatori.
using YaContest.Core.Contest;

namespace YaContest.Core.Audio;

/// <summary>Il posto di una registrazione.</summary>
/// <param name="Path">Il file da scrivere.</param>
/// <param name="Message">Il messaggio da mettere sul tasto; null = quello che c'è va già bene.</param>
/// <param name="Common">Con la cartella di un operatore e un nome nuovo: il file della voce di tutti che serve agli altri, se non c'è ancora.</param>
/// <param name="CommonFrom">Da quale file si copia, cioè quello che si sentiva prima; "" = dalla registrazione stessa.</param>
public sealed record VoicePlace(string Path, VoiceMessage? Message, string Common = "", string CommonFrom = "");

/// <summary>La scelta fatta una volta per procedura.</summary>
/// <param name="To">General = per tutti i contest, Contest = solo per quello aperto.</param>
/// <param name="Folder">Cartella con la voce di chi opera, per esteso; "" = la voce di tutti.</param>
public sealed record VoiceTarget(MessageSource To, string Contest, string ContestName, string Folder)
{
    /// <summary>Nominativo della stazione, se le sue registrazioni stanno in una cartella sua (<see cref="StationVoice"/>): i messaggi non cambiano mai. "" = come sempre.</summary>
    public string Station { get; init; } = "";
    string StationFile(string key) => Path.Combine(Folder, StationVoice.Name(To == MessageSource.Contest ? Contest : "", key));

    /// <summary>Si chiede solo se il contest aperto ha messaggi suoi, e se sono in uso; altrimenti si registra per tutti.</summary>
    public static bool Ask(MessageStore store, string contest) => contest.Length > 0 && store.Contest(contest) is { IsEmpty: false };

    /// <summary>Con un messaggio suo, in S&amp;P F1 non chiama più CQ.</summary>
    public const string SpF1 = MacroSeries.Sp + "F1";
    static bool IsSp(string key) => key.StartsWith(MacroSeries.Sp, StringComparison.Ordinal);
    static string Run(string key) => IsSp(key) ? key[MacroSeries.Sp.Length..] : key;
    static string Name(string? wav) => Path.GetFileName((wav ?? "").Trim());
    static bool Same(string a, string b) => a.Length > 0 && a.Equals(b, StringComparison.OrdinalIgnoreCase);
    static VoiceMessage? Full(IReadOnlyDictionary<string, VoiceMessage>? d, string key) => d?.GetValueOrDefault(key) is { IsEmpty: false } v ? v : null;
    static VoiceMessage With(VoiceMessage v, string wav) => new() { Label = v.Label, Text = v.Text, Composed = v.Composed, WavPath = wav };

    IReadOnlyDictionary<string, VoiceMessage>? Series(IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest) => To == MessageSource.Contest ? contest?.Voice : general;

    /// <summary>Un altro tasto suona lo stesso file: nella cartella dell'operatore serve un nome diverso, o cambierebbe anche quello.</summary>
    bool Shared(string key, string name, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest) =>
        general.Any(x => (To == MessageSource.Contest || x.Key != key) && Same(Name(x.Value.WavPath), name))
        || To == MessageSource.Contest && contest?.Voice.Any(x => x.Key != key && Same(Name(x.Value.WavPath), name)) == true;

    /// <param name="key">«F2» o «SP.F2».</param>
    /// <param name="wav">Percorso per esteso di un file della voce di tutti.</param>
    public VoicePlace Place(string key, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest, Func<string, string> wav)
    {
        if (Station.Length > 0) return new(StationFile(key), null);
        var series = Series(general, contest); var own = Full(series, key);
        if (Folder.Length > 0)
        {
            var name = Name(own?.WavPath);
            if (name.Length > 0 && !Shared(key, name, general, contest)) return new(Path.Combine(Folder, name), null);
            // un tasto generale senza file prende «F1.wav» dalla cartella dell'operatore (OperatorVoice.File); non in S&P e non se dice il nominativo
            if (name.Length == 0 && To == MessageSource.General && !IsSp(key) && own?.Composed != true) return new(Path.Combine(Folder, key + ".wav"), null);
        }
        // tasto nuovo nella serie: {LOG}, {NR} e nominativo sono quelli del messaggio che partiva al suo posto, o col solo file il QSO non si registrerebbe più
        // F1 in S&P no: un'etichetta «CQ» copiata da RUN farebbe partire il CQ col messaggio nuovo (MacroSeries.F1CallsCq)
        bool fromRun = IsSp(key) && key != SpF1;
        var like = own != null ? null
            : (fromRun ? Full(series, Run(key)) : null) ?? (To == MessageSource.Contest ? Full(general, key) ?? (fromRun ? Full(general, Run(key)) : null) : null);
        var heard = (own ?? like)?.WavPath ?? "";
        if (string.IsNullOrWhiteSpace(heard) && To == MessageSource.Contest) heard = general.GetValueOrDefault(key)?.WavPath ?? "";
        var file = (To == MessageSource.Contest ? $"voce_{OperatorVoice.FolderName(Contest)}_" : "voce_") + key.Replace('.', '_') + ".wav";
        var m = With(own ?? like ?? new VoiceMessage(), file);
        if (series?.GetValueOrDefault(key)?.Label is { Length: > 0 } label) m.Label = label;
        if (key == SpF1 && m.Label.Length == 0) m.Label = "S&P";
        return Folder.Length == 0 ? new(wav(file), m) : new(Path.Combine(Folder, file), m, wav(file), string.IsNullOrWhiteSpace(heard) ? "" : wav(heard.Trim()));
    }

    /// <summary>La registrazione che c'è già per questa scelta, per esteso; "" se non c'è.</summary>
    public string Recorded(string key, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest, Func<string, string> wav, Func<string, bool> exists)
    {
        var own = Full(Series(general, contest), key); var name = Name(own?.WavPath);
        string f = Station.Length > 0 ? StationFile(key) : Folder.Length == 0 ? (name.Length > 0 ? wav(own!.WavPath.Trim()) : "")
            : name.Length > 0 ? (To == MessageSource.Contest && general.Values.Any(v => Same(Name(v.WavPath), name)) ? "" : Path.Combine(Folder, name))
            : To == MessageSource.General && !IsSp(key) && own?.Composed != true ? Path.Combine(Folder, key + ".wav") : "";
        return f.Length > 0 && exists(f) ? f : "";
    }

    /// <summary>L'etichetta del tasto per questa scelta; "" se non ne ha.</summary>
    public string Label(string key, IReadOnlyDictionary<string, VoiceMessage> general, ContestMessages? contest) =>
        new[] { To == MessageSource.Contest ? contest?.Voice.GetValueOrDefault(key) : null, general.GetValueOrDefault(key) }.Select(v => v?.Label.Trim() ?? "").FirstOrDefault(l => l.Length > 0) ?? "";

    /// <summary>Finestra dei messaggi aperta sotto la procedura: entra il file nuovo, quello che si è già scritto nei campi resta.</summary>
    public static VoiceMessage Merge(VoiceMessage? typed, VoiceMessage saved) => With(typed is { IsEmpty: false } ? typed : saved, saved.WavPath);

    /// <summary>La scelta, scritta in vista nella finestra.</summary>
    /// <param name="who">Nominativo di chi opera, se registra la sua voce.</param>
    public string Text(string who) => (To == MessageSource.Contest ? $"I messaggi che registri valgono solo in {ContestName}" : "I messaggi che registri valgono per tutti i contest")
        + (Station.Length > 0 ? $", solo con la stazione {Station}" : Folder.Length > 0 && who.Length > 0 ? $", con la voce di {who}" : "") + ".";
}
