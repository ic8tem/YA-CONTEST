// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata delle impostazioni: quando si mostra, da che passo riprende e lo stato di ogni passo. Solo logica, senza
// finestre: qui non si apre niente, non si trasmette e non si manda niente in rete.
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;

namespace YaContest.Core.Model;

public enum GuideStep { Language, Station, Bands, Radio, Transmit, Audio, Macros, Alerts, Vhf, Network, Internet, RotorAmp, Databases, Backup, Updates, Options, Summary }

/// <summary>A posto / da controllare / non usato.</summary>
public enum GuideState { Ok, Check, Unused }

/// <summary>A che punto è la verifica guidata: si salva nelle impostazioni. I passi sono scritti per nome, così l'ordine può cambiare.</summary>
public sealed class SetupGuideProgress
{
    /// <summary>Nuova installazione con la guida non ancora finita: si ripropone all'avvio. Chi aggiorna non l'ha mai.</summary>
    public bool Pending { get; set; }
    /// <summary>Passo da cui riprendere (vuoto = il primo).</summary>
    public string Step { get; set; } = "";
    /// <summary>Passi che l'operatore ha dichiarato di non usare («Non ho il CAT»).</summary>
    public List<string> NotUsed { get; set; } = new();
    /// <summary>Passi saltati con «Salta questo passo»: il riepilogo li ricorda.</summary>
    public List<string> Skipped { get; set; } = new();
    /// <summary>Passi provati e riusciti (audio: il segnale c'è).</summary>
    public List<string> Proved { get; set; } = new();
    /// <summary>Ultime novità già proposte (<see cref="SetupGuide.NewsVersion"/>); 0 = mai: chi viene da una versione di prima.</summary>
    public int News { get; set; }
    /// <summary>Passo da cui riprendere la guida breve delle novità.</summary>
    public string NewsStep { get; set; } = "";
    /// <summary>Dopo un aggiornamento la guida breve si apre da sola, una volta.</summary>
    public bool NewsOn { get; set; } = true;

    public bool IsNotUsed(GuideStep s) => NotUsed.Contains(s.ToString());
    public bool IsSkipped(GuideStep s) => Skipped.Contains(s.ToString());
    public bool IsProved(GuideStep s) => Proved.Contains(s.ToString());
    public void SetNotUsed(GuideStep s, bool on) => Set(NotUsed, s, on);
    public void SetSkipped(GuideStep s, bool on) => Set(Skipped, s, on);
    public void SetProved(GuideStep s, bool on) => Set(Proved, s, on);
    static void Set(List<string> l, GuideStep s, bool on) { l.Remove(s.ToString()); if (on) l.Add(s.ToString()); }

    public GuideStep Current => Parse(Step);
    public GuideStep CurrentNews => Parse(NewsStep);
    static GuideStep Parse(string t) => Enum.TryParse<GuideStep>(t, out var s) && Enum.IsDefined(s) ? s : GuideStep.Language;

    /// <summary>«Finisci dopo» (o finestra chiusa): si ricorda il passo; la ripropone all'avvio solo se era già da finire.</summary>
    public void Later(GuideStep at) => Step = at.ToString();

    /// <summary>Finita, oppure «Non mostrarla più»: non torna da sola; dal menu Aiuto ricomincia dal primo passo.</summary>
    public void Done() { Pending = false; Step = ""; Skipped.Clear(); NewsSeen(); }

    /// <summary>Le novità sono state proposte: la guida breve non si apre più da sola, resta nel menu Aiuto.</summary>
    public void NewsSeen() => News = SetupGuide.NewsVersion;
}

/// <summary>Quello che la guida guarda: lo riempie la finestra dalle impostazioni e dai collegamenti già aperti. Niente password.</summary>
public sealed record SetupFacts
{
    public string LanguageName { get; init; } = "";
    public bool LanguageChanged { get; init; }              // scelta adesso: vale dal prossimo avvio
    public string Call { get; init; } = "";
    public string Locator { get; init; } = "";
    public CtyDat? Cty { get; init; }
    // radio
    public string RigType { get; init; } = "none";
    public string RigName { get; init; } = "";
    public string RigPort { get; init; } = "";
    public bool RigNeedsPort { get; init; }                 // porta COM: la radio finta di Hamlib non la vuole
    public bool RigNeedsAddress { get; init; }              // in rete: manca l'indirizzo
    public bool RigConnected { get; init; }
    public string RigError { get; init; } = "";
    public double RigKHz { get; init; }
    public string RigMode { get; init; } = "";
    /// <summary>La porta scritta nelle impostazioni c'è sul PC?</summary>
    public Func<string, bool> PortExists { get; init; } = _ => true;
    // trasmissione
    public string PttMethod { get; init; } = "cat";
    public string PttPort { get; init; } = "";
    public string CwKeyer { get; init; } = "none";
    public string CwPort { get; init; } = "";
    public string RttyTx { get; init; } = "afsk";
    public string RttyFskPort { get; init; } = "";
    public bool TxViaTci { get; init; }
    // audio
    public int AudioInputs { get; init; }
    public bool AudioInputChosen { get; init; }             // non «predefinito»
    public string AudioInputName { get; init; } = "";
    public bool AudioFromNetwork { get; init; }
    // macro F1–F6
    public IReadOnlyList<string> EmptyMacros { get; init; } = Array.Empty<string>();
    // rete
    public bool ClusterOn { get; init; }
    public string ClusterHost { get; init; } = "";
    public string ClusterStatus { get; init; } = "";
    /// <summary>Servizi accesi che mandano dati fuori (punteggio online, Club Log, QRZ.com).</summary>
    public IReadOnlyList<string> Outgoing { get; init; } = Array.Empty<string>();
    // rotori e amplificatore: nome e cosa manca ("" = completo)
    public IReadOnlyList<(string Name, string Missing)> Devices { get; init; } = Array.Empty<(string, string)>();
    // banche dati e ora
    public bool HasMasterDb { get; init; }
    public DateTime? LastDbUpdateUtc { get; init; }
    public double? ClockOffsetS { get; init; }
    // copia di sicurezza
    public string BackupFolder { get; init; } = "";
    public bool? BackupFolderExists { get; init; }          // null = non ancora guardato
    public string LogFolder { get; init; } = "";
    // bande della postazione, contest VHF e voci sì/no (GuideOptions.cs)
    public List<string>? Bands { get; init; }               // null = mai scelte
    public bool BandsHidden { get; init; } = true;          // le altre si nascondono
    public bool VhfContest { get; init; }                   // il contest aperto è da 50 MHz in su
    public bool VhfNeeded => VhfContest || Bands == null || Bands.Any(StationBands.IsVhf);
    public int Rotors { get; init; }
    public bool VoiceMarks { get; init; }                   // segni delle voci SSB sullo spettro
    /// <summary>La voce con questo nome in Settings è accesa?</summary>
    public Func<string, bool> On { get; init; } = _ => false;
    /// <summary>Collegamenti a internet; si legge solo quando serve (c'è anche il file del modulo VHF).</summary>
    public Func<Net.InternetFacts>? Internet { get; init; }
    // aggiornamenti
    public bool UpdateCheck { get; init; } = true;
    public bool UpdateAuto { get; init; } = true;
}

/// <summary>Stato di un passo e frase che lo spiega.</summary>
public sealed record GuideResult(GuideState State, string Text);

public static class SetupGuide
{
    public static readonly IReadOnlyList<GuideStep> Steps = Enum.GetValues<GuideStep>();

    public static string Title(GuideStep s) => s switch
    {
        GuideStep.Language => "Lingua",
        GuideStep.Station => "Stazione",
        GuideStep.Bands => "Bande di questa postazione",
        GuideStep.Radio => "Radio",
        GuideStep.Transmit => "Trasmissione",
        GuideStep.Audio => "Audio",
        GuideStep.Macros => "Messaggi F1–F6",
        GuideStep.Alerts => "Avvisi in gara",
        GuideStep.Vhf => "Contest VHF",
        GuideStep.Network => "Cluster e rete",
        GuideStep.Internet => "Collegamenti a internet",
        GuideStep.RotorAmp => "Rotore e amplificatore",
        GuideStep.Databases => "Banche dati e ora",
        GuideStep.Backup => "Copia di sicurezza",
        GuideStep.Updates => "Aggiornamenti",
        GuideStep.Options => "Funzioni facoltative",
        _ => "Riepilogo",
    };

    public static string StateName(GuideState s) => s switch { GuideState.Ok => "a posto", GuideState.Check => "da controllare", _ => "non usato" };

    // ------------------------------------------------------------------ quando si mostra
    /// <summary>
    /// Da chiamare alla lettura delle impostazioni: in una nuova installazione (nessun file di impostazioni in quella cartella, anche
    /// portatile) la guida diventa da fare. Con un file già presente, anche di una versione vecchia o rovinato, non cambia niente.
    /// </summary>
    public static SetupGuideProgress OnLoad(SetupGuideProgress? saved, bool settingsFileExisted)
    {
        var p = saved ?? new SetupGuideProgress();
        if (!settingsFileExisted) { p.Pending = true; p.NewsSeen(); }   // la guida intera ha già tutto
        return p;
    }

    /// <summary>All'avvio si apre da sola? Se no per il log o per il contest, resta da fare e si ripropone la volta dopo.</summary>
    public static bool ShowAtStart(SetupGuideProgress p, bool enabled, bool openedWithFile, bool contestRunning) =>
        enabled && p.Pending && !openedWithFile && !contestRunning;

    /// <summary>Le novità da proporre a chi aggiorna: si alza di uno quando una versione porta voci nuove nella guida breve.</summary>
    public const int NewsVersion = 1;

    /// <summary>La guida breve con le sole novità: una volta per chi aggiorna; con un log o in gara aspetta l'avvio dopo.</summary>
    public static bool ShowNews(SetupGuideProgress p, bool openedWithFile, bool contestRunning) =>
        p.NewsOn && !p.Pending && p.News < NewsVersion && !openedWithFile && !contestRunning;

    /// <summary>Il programma è stato aperto con un file (un log): le opzioni cominciano con «-».</summary>
    public static bool OpenedWithFile(IEnumerable<string> args) => args.Any(a => a.Length > 0 && a[0] != '-');

    /// <summary>C'è un contest in corso: siamo dentro l'edizione del log aperto, o l'ultimo QSO è di meno di un'ora fa.</summary>
    public static bool ContestRunning((DateTime Start, DateTime End)? period, DateTime? lastQsoUtc, DateTime nowUtc) =>
        period is { } p && nowUtc >= p.Start && nowUtc < p.End || lastQsoUtc is { } q && Math.Abs((nowUtc - q).TotalMinutes) < 60;

    /// <summary>Lo stesso per un log, che può tenere più serate: conta quella di adesso, non quella con più QSO.</summary>
    public static bool ContestRunning(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null) =>
        log.Count > 0 && (ContestRunning(ContestPeriod.Find(def, category, log, startOverrideUtc), log.Max(q => q.TimeUtc), nowUtc)
            || ContestPeriod.Running(def, category, log, nowUtc, TimeSpan.Zero, startOverrideUtc) == true);

    // ------------------------------------------------------------------ stato dei passi
    public static GuideResult Evaluate(GuideStep step, SetupFacts f, SetupGuideProgress p)
    {
        var r = step switch
        {
            GuideStep.Language => Ok(f.LanguageChanged ? $"{f.LanguageName}: vale dal prossimo avvio del programma." : $"{f.LanguageName}."),
            GuideStep.Station => Station(f),
            GuideStep.Bands => GuideOptions.BandState(f),
            GuideStep.Alerts or GuideStep.Vhf or GuideStep.Options => GuideOptions.State(step, f),
            GuideStep.Radio => Radio(f),
            GuideStep.Transmit => Transmit(f),
            GuideStep.Audio => Audio(f, p),
            GuideStep.Macros => f.EmptyMacros.Count == 0 ? Ok("I messaggi da F1 a F6 ci sono tutti.") : Check("Messaggi vuoti: " + string.Join(", ", f.EmptyMacros) + "."),
            GuideStep.Network => Network(f),
            GuideStep.Internet => Internet(f),
            GuideStep.RotorAmp => RotorAmp(f),
            GuideStep.Databases => Databases(f),
            GuideStep.Backup => Backup(f),
            GuideStep.Updates => Updates(f),
            _ => Ok(""),
        };
        // «non lo uso» vale finché il passo non è configurato davvero
        return r.State == GuideState.Check && p.IsNotUsed(step) && !Configured(step, f) ? new(GuideState.Unused, "Hai detto che non lo usi.") : r;
    }

    static bool Configured(GuideStep s, SetupFacts f) => s switch
    {
        GuideStep.Radio => f.RigType != "none",
        GuideStep.Transmit => f.CwKeyer != "none",
        GuideStep.Audio => f.AudioInputChosen,
        GuideStep.Backup => f.BackupFolder.Trim().Length > 0,
        _ => false,
    };

    /// <summary>Quello che resta da sistemare, in ordine, per il riepilogo.</summary>
    public static List<(GuideStep Step, GuideResult Result)> Remaining(SetupFacts f, SetupGuideProgress p, IReadOnlyList<GuideStep>? pages = null) =>
        (pages ?? Steps).Where(s => s != GuideStep.Summary).Select(s => (s, Evaluate(s, f, p))).Where(x => x.Item2.State == GuideState.Check).ToList();

    static GuideResult Ok(string t) => new(GuideState.Ok, t);
    static GuideResult Check(string t) => new(GuideState.Check, t);
    static GuideResult Unused(string t) => new(GuideState.Unused, t);

    static GuideResult Station(SetupFacts f)
    {
        var call = f.Call.Trim().ToUpperInvariant(); var loc = f.Locator.Trim().ToUpperInvariant();
        if (call.Length == 0) return Check("Manca il nominativo: serve in ogni contest.");
        if (!LocatorDatabase.LooksLikeCall(call)) return Check($"«{call}» non sembra un nominativo: ricontrollalo.");
        if (loc.Length == 0) return Check("Manca il locatore: serve per distanze, direzioni e contest VHF.");
        if (!Locator.IsValid(loc)) return Check($"Il locatore «{loc}» non è valido: due lettere, due cifre, due lettere (es. JN70CN).");
        if (f.Cty?.Lookup(call) is not { } m) return f.Cty == null ? Ok($"{call}, {loc}.") : Check($"Il paese di {call} non è nell'elenco: ricontrolla il nominativo.");
        if (LocatorFarKm(call, loc, m) is int km) return Check($"Il locatore {loc} è a circa {km} km dal centro di {m.Entity.Name}, il paese di {call}: ricontrolla tutti e due.");
        if (loc.Length < 6) return Check($"Il locatore {loc} ha solo 4 caratteri: scrivine 6 per avere distanze giuste.");
        return Ok($"{call}, {loc}, {m.Entity.Name}, zona CQ {m.CqZone}, zona ITU {m.ItuZone}.");
    }

    /// <summary>Raggio (km) attorno al centro dato da cty.dat per i paesi grandi o lunghi; per gli altri vale <see cref="CountryKm"/>.</summary>
    static readonly Dictionary<string, double> BigCountryKm = new(StringComparer.Ordinal)
    {
        ["UA9"] = 5600, ["VE"] = 5300, ["K"] = 4700, ["KL"] = 3000, ["VK"] = 3200, ["BY"] = 3500, ["PY"] = 3500, ["UA"] = 2700, ["CE"] = 3000,
        ["LU"] = 2700, ["VU"] = 2500, ["YB"] = 3200, ["UN"] = 2200, ["XE"] = 2300, ["JA"] = 2200, ["OX"] = 2200, ["FO"] = 2200, ["V6"] = 2200,
        ["LA"] = 1700, ["7X"] = 1800, ["HZ"] = 1700, ["EP"] = 1600, ["JT"] = 1700, ["ZS"] = 1600, ["AP"] = 1500, ["OA"] = 1600, ["HK"] = 1500,
        ["9Q"] = 1700, ["ST"] = 1600, ["5A"] = 1400, ["TT"] = 1500, ["5U"] = 1400, ["TZ"] = 1500, ["5T"] = 1300, ["ET"] = 1400, ["D2"] = 1400,
        ["V5"] = 1400, ["C9"] = 1700, ["XV"] = 1500, ["HS"] = 1400, ["XZ"] = 1500, ["DU"] = 1400, ["ZL"] = 1500, ["CP"] = 1300, ["TA"] = 1400,
        ["SM"] = 1300, ["UR"] = 1300, ["E5/s"] = 1500, ["T31"] = 1500, ["P2"] = 1500, ["5R"] = 1300, ["5Z"] = 1200, ["6O"] = 1400, ["3D2"] = 1200,
    };
    const double CountryKm = 1100;

    /// <summary>Distanza dal centro del paese se il locatore è di sicuro fuori; null se ci può stare (o in mare, /MM).</summary>
    public static int? LocatorFarKm(string call, string loc, CtyMatch m)
    {
        if (call.EndsWith("/MM", StringComparison.Ordinal) || call.EndsWith("/AM", StringComparison.Ordinal)) return null;
        var (lon, lat) = Locator.Center(loc);
        double km = Math.Min(Locator.GreatCircleKm(lat, lon, m.Lat, m.Lon), Locator.GreatCircleKm(lat, lon, m.Entity.Lat, m.Entity.Lon));
        return km > BigCountryKm.GetValueOrDefault(m.Entity.MainPrefix, CountryKm) ? (int)(Math.Round(km / 50) * 50) : null;
    }

    static GuideResult Radio(SetupFacts f)
    {
        if (f.RigType == "none") return Check("Nessuna radio collegata: scegli modello e porta, oppure premi «Non ho il CAT».");
        if (f.RigConnected) return f.RigKHz > 0 ? Ok($"{f.RigName}: {f.RigKHz:0.00} kHz, {f.RigMode}.") : Check($"{f.RigName}: collegata, ma non ha ancora dato la frequenza.");
        if (f.RigNeedsAddress) return Check($"{f.RigName}: manca l'indirizzo in rete.");
        if (f.RigNeedsPort && f.RigPort.Length == 0) return Check($"{f.RigName}: manca la porta COM.");
        if (f.RigNeedsPort && !f.PortExists(f.RigPort)) return Check($"La porta {f.RigPort} ora non c'è: cavo staccato, radio spenta o numero cambiato?");
        return Check($"{f.RigName}: non risponde" + (f.RigError.Length > 0 ? $" ({f.RigError})." : "."));
    }

    static GuideResult Transmit(SetupFacts f)
    {
        if (f.RigType == "ip-trx-ctrl") return Ok("PTT e CW passano dal server accanto alla radio.");
        bool rig = f.RigType != "none";
        // stessa regola del programma: porta vuota = quella dell'altra linea, altrimenti quella del CAT
        string cat = f.RigPort, line = f.CwKeyer is "dtr" or "rts" ? f.CwPort : "";
        bool pttLine = f.PttMethod is "dtr" or "rts";
        string ptt = f.PttPort.Length > 0 ? f.PttPort : line.Length > 0 ? line : cat;
        string cw = f.CwPort.Length > 0 || f.CwKeyer == "winkeyer" ? f.CwPort : pttLine && f.PttPort.Length > 0 ? f.PttPort : cat;
        string fsk = f.RttyFskPort.Length > 0 || f.RttyTx == "fsk-uart" ? f.RttyFskPort : ptt;
        if (!rig && f.CwKeyer == "none" && f.PttMethod is "cat" && !f.TxViaTci) return Check("Il PC non può ancora trasmettere: né PTT né CW. Se trasmetti solo a mano premi «Non trasmetto dal PC».");
        if (f.PttMethod == "cat" && !rig && !f.TxViaTci) return Check("Il PTT è via CAT, ma non c'è nessuna radio collegata.");
        if (pttLine && Bad(ptt, "PTT") is { } e1) return Check(e1);
        if (f.CwKeyer is "dtr" or "rts" && Bad(cw, "CW") is { } e2) return Check(e2);
        if (f.CwKeyer == "winkeyer" && Bad(cw, "WinKeyer") is { } e3) return Check(e3);
        if (f.CwKeyer == "cat" && !rig) return Check("Il CW è via CAT, ma non c'è nessuna radio collegata.");
        if (f.RttyTx.StartsWith("fsk", StringComparison.Ordinal) && Bad(fsk, "FSK") is { } e4) return Check(e4);
        var t = $"PTT {f.PttMethod.ToUpperInvariant()}, CW {(f.CwKeyer == "none" ? "spento" : f.CwKeyer.ToUpperInvariant())}, RTTY {f.RttyTx.ToUpperInvariant()}.";
        return f.CwKeyer == "none" ? Ok(t + " Per mandare il CW dal PC scegli la manipolazione CW.") : Ok(t);

        string? Bad(string port, string what) => port.Length == 0 ? $"{what}: manca la porta COM." : f.PortExists(port) ? null : $"{what}: la porta {port} ora non c'è.";
    }

    static GuideResult Audio(SetupFacts f, SetupGuideProgress p)
    {
        if (f.AudioFromNetwork) return Ok("L'audio arriva dalla radio in rete.");
        if (f.AudioInputs == 0) return Check("Il PC non ha nessun ingresso audio: collega la radio (USB) o una scheda audio.");
        // con «predefinito» un segnale può essere quello del microfono: la prova vale solo su una scheda scelta
        if (!f.AudioInputChosen) return Check("Ingresso «predefinito»: di solito è il microfono del PC, non la radio. Scegli la scheda della radio.");
        return p.IsProved(GuideStep.Audio) ? Ok($"{f.AudioInputName}: il segnale arriva.") : Check($"{f.AudioInputName}: premi «Misura il livello» per vedere se il segnale arriva.");
    }

    /// <summary>Giudizio sulla misura dell'ingresso audio (dB sotto il fondo scala).</summary>
    public static (bool Ok, string Text) AudioLevel(double rmsDb, double peakDb) =>
        peakDb > -1 ? (false, "Segnale troppo forte: abbassa il livello d'uscita USB della radio o il volume dell'ingresso.")
        : rmsDb < -70 ? (false, "Non arriva quasi niente: la radio è accesa? L'ingresso è quello giusto?")
        : (true, $"Il segnale arriva ({rmsDb:0} dB).");

    static GuideResult Network(SetupFacts f)
    {
        var fuori = f.Outgoing.Count > 0 ? $" Accesi da te: {string.Join(", ", f.Outgoing)}." : " Nessun servizio riceve i tuoi QSO o il tuo punteggio. Che cosa esce dal PC: pagina «Collegamenti a internet».";
        if (!f.ClusterOn) return Unused("Cluster spento." + fuori);
        if (f.ClusterHost.Trim().Length == 0) return Check("Il cluster è acceso ma manca l'indirizzo.");
        if (f.Call.Trim().Length == 0) return Check("Il cluster chiede il nominativo: scrivilo nel passo Stazione.");
        return Ok($"Cluster {f.ClusterHost}" + (f.ClusterStatus.Length > 0 ? $" ({f.ClusterStatus})." : ".") + fuori);
    }

    static GuideResult Internet(SetupFacts f)
    {
        var (ok, text) = Net.InternetLinks.Summary(f.Internet?.Invoke() ?? new());
        return ok ? Ok(text) : Check(text);
    }

    static GuideResult RotorAmp(SetupFacts f)
    {
        if (f.Devices.Count == 0) return Unused("Nessun rotore e nessun amplificatore collegati al PC.");
        var bad = f.Devices.Where(d => d.Missing.Length > 0).Select(d => $"{d.Name}: {d.Missing}").ToList();
        return bad.Count > 0 ? Check(string.Join("; ", bad) + ".") : Ok(string.Join(", ", f.Devices.Select(d => d.Name)) + ".");
    }

    static GuideResult Databases(SetupFacts f)
    {
        if (f.Cty == null || f.Cty.Entities.Count == 0) return Check("Manca l'elenco dei paesi (cty.dat): premi «Aggiorna adesso».");
        if (!f.HasMasterDb) return Check("Manca l'elenco dei nominativi (MASTER.SCP): premi «Aggiorna adesso».");
        if (f.ClockOffsetS is double o && Math.Abs(o) > 2) return Check($"L'orologio del PC sbaglia di {Math.Abs(o):0.#} secondi: sincronizza l'ora del sistema.");
        var db = f.LastDbUpdateUtc is { } d ? $"Banche dati controllate il {d:dd/MM/yyyy}." : "Banche dati: quelle incluse nel programma.";
        return f.ClockOffsetS is null ? Check(db + " Ora del PC non ancora controllata.") : Ok(db + " Ora del PC giusta.");
    }

    static GuideResult Backup(SetupFacts f)
    {
        var b = f.BackupFolder.Trim();
        if (b.Length == 0) return Check("Nessuna cartella di copia: se il disco si rompe perdi il log.");
        if (f.BackupFolderExists == false) return Check($"La cartella {b} ora non c'è: chiavetta staccata o nome sbagliato?");
        if (Same(b, f.LogFolder)) return Check("La copia va nella stessa cartella del log: scegline un'altra, meglio su un altro disco.");
        return Ok($"Copia in {b}.");
    }

    static bool Same(string a, string b)
    {
        if (b.Length == 0) return false;
        try { return string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(a)), Path.TrimEndingDirectorySeparator(Path.GetFullPath(b)), StringComparison.OrdinalIgnoreCase); }
        catch { return false; }
    }

    static GuideResult Updates(SetupFacts f) =>
        !f.UpdateCheck ? Unused("Spento: le versioni nuove le cerchi tu da Aiuto › Aggiornamenti del programma.")
        : f.UpdateAuto ? Ok("Le versioni nuove si scaricano da sole e si installano quando chiudi il programma, mai durante un contest.")
        : Ok("Ti avviso quando c'è una versione nuova e decidi tu.");
}
