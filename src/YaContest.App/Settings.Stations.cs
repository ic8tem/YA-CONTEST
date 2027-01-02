// YA-CONTEST — GPL-3.0-or-later
// Più stazioni sullo stesso PC. Quella in uso resta in GeneralCall, GeneralLocator, General e ContestHeaders, come prima: una 0.9.x legge
// quelle e continua con l'ultima scelta. Le altre stanno in stazioni.json, che una 0.9.x non conosce e non tocca (StationBook, nel Core).
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class Settings
{
    static readonly SettingsFile StDisk = new(Path.Combine(ConfigDir, ProfileSettings.Stations), t => StationBook.Parse(t) != null);
    static readonly Lazy<string?> StRead = new(() => StDisk.Load(TimeSpan.FromSeconds(3), DateTime.UtcNow));

    StationBook? _stations;
    bool _stFile;
    /// <summary>L'elenco delle stazioni; vuoto finché non se ne aggiunge una seconda.</summary>
    [JsonIgnore]
    public StationBook Stations
    {
        get
        {
            if (_stations is { } b) return b;
            _stations = new();
            try { _stFile = StRead.Value != null; if (StRead.Value is { } t) _stations = StationBook.Parse(t) ?? new(); }
            catch (Exception ex) { Diagnostics.Write("Lettura delle stazioni", ex); }
            _stations.Follow(GeneralStation());   // una 0.9.x può averne scelta un'altra
            return _stations;
        }
    }

    [JsonIgnore] public bool ManyStations => Stations.Many;

    /// <summary>
    /// Mette in uso un'altra stazione: i suoi dati generali, e i dati che aveva scelto contest per contest; quelli della stazione di prima
    /// restano da parte con lei. <see cref="Station"/>, cioè il log aperto, cambia quando si apre il suo log.
    /// </summary>
    public bool PutInUse(string? id)
    {
        var b = Stations;
        if (id == null || id == b.Now || !b.Stations.TryGetValue(id, out var to)) return false;
        b.Follow(GeneralStation()); b.LearnVoices(VoiceFiles());
        if (b.Current is { } old) old.Contests = ContestHeaders.ToDictionary(x => x.Key, x => (JsonObject)JsonSerializer.SerializeToNode(x.Value, Opts)!);
        ContestHeaders = new();
        foreach (var (contest, h) in to.Contests)
            try { if (h.Deserialize<ContestHeader>(Opts) is { } x) ContestHeaders[contest] = x; }
            catch (JsonException ex) { Diagnostics.Write("Dati del contest di una stazione", ex); }
        to.Contests = new();
        b.Now = id;
        General = to.Info.Copy(); GeneralCall = General.Call; GeneralLocator = General.Locator;
        Station.LicenseYear = General.LicenseYear; Station.State = General.State;   // questi due l'intestazione del log non li ha
        return true;
    }

    /// <summary>Aggiunge una stazione all'elenco e ne restituisce la chiave; quella in uso resta la stessa.</summary>
    public string AddStation(StationInfo s)
    {
        var g = GeneralStation();
        if (Stations.IsDefault)
        {
            // nome, e-mail, club e operatori finora stavano solo nei dati del contest
            var st = _owner ?? Station;
            if (g.Name.Length == 0) g.Name = st.Name; if (g.Email.Length == 0) g.Email = st.Email;
            if (g.Club.Length == 0) g.Club = st.Club; if (g.Operators.Length == 0) g.Operators = st.Operators;
        }
        var id = Stations.Add(s, g); Stations.LearnVoices(VoiceFiles());
        return id;
    }

    /// <summary>
    /// Dati con cui comincia un contest nuovo: con più stazioni nominativo, locatore, zone e intestazione sono quelli della stazione scelta,
    /// non quelli dell'ultimo log di quel contest, che poteva essere di un'altra.
    /// </summary>
    /// <param name="station">La stazione scelta, anche se non è ancora in uso; null = quella in uso.</param>
    public ContestHeader StartHeader(string id, string? station = null)
    {
        if (!ManyStations) return HeaderFor(id);
        var g = GeneralStation(); ContestHeader h;
        if (station != null && station != Stations.Now && Stations.Stations.TryGetValue(station, out var p))
        {
            g = p.Info; h = new() { Category = Category };
            try { h = p.Contests.GetValueOrDefault(id)?.Deserialize<ContestHeader>(Opts) ?? h; } catch (JsonException) { }
        }
        else h = HeaderFor(id).Clone();
        h.Call = h.Locator = ""; h.CqZone = h.ItuZone = null; h.Section = h.Province = h.AriAsc = h.IotaRef = h.MemberNr = h.Antenna = h.Address = null; h.PowerW = null;
        h.Name = g.Name; h.Email = g.Email; h.Club = g.Club; h.Operators = g.Operators;
        return h;
    }

    // ------------------------------------------------------------------ conti
    /// <summary>Ogni stazione ha la sua chiave QRZ; anche se ne è rimasta una sola: quella nelle impostazioni può essere della stazione tolta.</summary>
    [JsonIgnore] public bool QrzPerStation => !Stations.IsDefault;
    /// <summary>Di chi è <see cref="QrzLogbookKey"/>; si guarda solo con <see cref="QrzPerStation"/>.</summary>
    [JsonIgnore] public string QrzOwner => QrzLogbookCall.Length > 0 ? QrzLogbookCall : Stations.First;

    /// <summary>La chiave del logbook QRZ per i QSO di questo nominativo; vuota se non c'è: con quella di un altro non si manda.</summary>
    public string QrzKeyOf(string call)
    {
        if (!QrzPerStation || StationBook.Mine(QrzOwner, call)) return QrzLogbookKey;
        return (QrzOperators.FirstOrDefault(o => o.Call.Equals(call, StringComparison.OrdinalIgnoreCase)) ?? QrzOperators.FirstOrDefault(o => StationBook.Same(o.Call, call)))?.LogbookKey ?? "";
    }

    // ------------------------------------------------------------------ voce
    /// <summary>Il nominativo che si dice in fonia. Dove ognuno usa il suo è quello del titolare: la voce degli altri sta nelle cartelle degli operatori.</summary>
    [JsonIgnore]
    public string VoiceCall => !OwnCalls || !ContestHeaders.TryGetValue(LastContest, out var h) ? Station.Call : h.Call.Length > 0 ? h.Call : GeneralCall;

    /// <summary>La voce della stazione in uso; null senza elenco: allora tutto è come sempre.</summary>
    [JsonIgnore]
    public StationVoice? StationVoiceNow => Stations.IsDefault ? null : new(Stations, VoiceCall, WavDir, VoiceFolderNow, Messages.ContestsOn ? InUse.Contest : "", File.Exists);

    static string VoiceId(string path) => StationVoice.Id(path, WavDir);
    /// <summary>I file WAV generali di tutti i messaggi, anche dei contest.</summary>
    IEnumerable<string> VoiceFiles() => Voice.Values.Concat(Messages.Contests.Values.SelectMany(c => c.Voice.Values)).Select(v => VoiceId(WavFile((v.WavPath ?? "").Trim())));
    public void VoiceRecorded(string path) { if (!Stations.IsDefault) Stations.Recorded(VoiceId(path), VoiceCall); }
    public void VoiceCopied(string from, string to) { if (!Stations.IsDefault) Stations.CopiedVoice(VoiceId(from), VoiceId(to)); }

    /// <summary>I messaggi vocali in uso registrati per un'altra stazione: non si trasmettono.</summary>
    public List<(string Key, string File, string Path, string Of)> OtherVoices() => StationVoiceNow?.Others(Voice, Messages.Contest(InUse.Contest), WavFile) ?? new();

    /// <summary>La registrazione di questo tasto fatta per la stazione in uso, per esteso; "" se non c'è.</summary>
    /// <param name="contest">Id del contest di cui si guardano i messaggi; "" = quelli generali.</param>
    public string StationWav(string contest, string key) => StationVoiceNow is { Own: true } st ? (st with { Contest = contest }).Recorded(contest.Length > 0, key) : "";

    /// <summary>File WAV scelto per un tasto: si copia fra i dati. Restituisce il nome da scrivere nel messaggio; null se vale solo per la stazione in uso, e il messaggio resta com'è.</summary>
    public string? TakeWav(string path, string contest, string key)
    {
        bool own = StationVoiceNow is { Own: true };
        var dir = own ? StationVoiceNow!.Write : WavDir; var name = own ? StationVoice.Name(contest, key) : Path.GetFileName(path); var to = Path.Combine(dir, name);
        Directory.CreateDirectory(dir);
        if (!string.Equals(Path.GetFullPath(path), Path.GetFullPath(to), StringComparison.OrdinalIgnoreCase)) { File.Copy(path, to, true); VoiceRecorded(to); }
        return own ? null : name;
    }

    // ------------------------------------------------------------------ file
    void SaveStations(bool wait)
    {
        var b = Stations;
        if (!_stFile && b.IsDefault) return;   // una stazione sola: niente file
        b.Follow(GeneralStation()); b.LearnVoices(VoiceFiles());
        _stFile = true;
        var text = b.ToText();
        if (!wait) StDisk.Save(text);
        else if (StDisk.SaveNow(text) is { } ex) Diagnostics.Write("Salvataggio delle stazioni", ex);
    }

    /// <summary>I dati personali delle altre stazioni, per il registro dettagliato: lì non si scrivono.</summary>
    [JsonIgnore] public string StationsText => Stations.ToText();

    /// <summary>stazioni.json rotto o occupato: che cosa è successo, da dire all'avvio. Null se si è letto bene o non c'è.</summary>
    public static string? StationsProblem()
    {
        _ = StRead.Value;
        var now = StDisk.FromGoodCopy ? "Ho ripreso quello dell'ultimo avvio riuscito." : "Per ora c'è solo la stazione in uso.";
        return StDisk.State switch
        {
            SettingsRead.Broken => "Il file con l'elenco delle stazioni (stazioni.json) è rovinato e non si legge. " + now + " I log non sono stati toccati."
                + (StDisk.BrokenCopy.Length > 0 ? "\n\nIl file rovinato è stato messo da parte: " + StDisk.BrokenCopy : ""),
            SettingsRead.Busy => "Un altro programma tiene occupato il file con l'elenco delle stazioni (stazioni.json). " + now + " Se lo cambi adesso non si salva: chiudi YA-CONTEST e riaprilo fra poco.",
            _ => null,
        };
    }
}
