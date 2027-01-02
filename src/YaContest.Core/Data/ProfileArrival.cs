// YA-CONTEST — GPL-3.0-or-later
// «Riprendi da un altro PC», seconda metà: all'apertura, prima che il programma legga le impostazioni, il profilo arrivato prende il posto di
// quello che c'era. Lo scambio sono due cambi di nome di cartella: se manca la corrente in mezzo, la volta dopo si finisce o si torna indietro.
//  «YA-CONTEST.arrivo/profilo»   il profilo nuovo, preparato da ProfileImport.Stage
//  «YA-CONTEST.arrivo/arrivo.json»  che cosa contiene e a che punto è lo scambio; manca = preparazione interrotta, non vale
//  «YA-CONTEST-prima-DATA»       il profilo che c'era, intero: non si cancella mai
using System.Text.Json;

namespace YaContest.Core.Data;

public enum ArrivalState
{
    /// <summary>Il profilo dell'altro PC è in uso.</summary>
    Done,
    /// <summary>Pronto ma non ancora scambiato (gara, altra copia aperta): si riprova alla prossima apertura.</summary>
    Waiting,
    /// <summary>Non riuscito: è in uso il profilo di prima.</summary>
    Failed,
}

/// <param name="Notes">Che cosa va scelto di nuovo su questo PC.</param>
/// <param name="Copy">Dove sta il profilo che c'era prima; vuoto se non c'era.</param>
public sealed record ArrivalResult(ArrivalState State, string Text, IReadOnlyList<string> Notes, string Copy)
{
    /// <summary>È la copia fatta dalla versione di prova (TrialProfile): porte e schede sono le stesse, è lo stesso PC.</summary>
    public bool Trial { get; init; }
}

public static class ProfileArrival
{
    /// <summary>Elenco di ciò che va riscelto, lasciato nel profilo nuovo: si rilegge quando serve.</summary>
    public const string NotesFile = "ripreso-da-un-altro-pc.txt";

    internal sealed class Note
    {
        public DateTime PreparedUtc { get; set; }
        public int Logs { get; set; }
        public int Qsos { get; set; }
        /// <summary>I file arrivati: gli altri che si trovano nella cartella d'attesa sono di questo PC.</summary>
        public List<string> Files { get; set; } = new();
        public List<string> Notes { get; set; } = new();
        /// <summary>Dove va il profilo che c'era. Se la cartella esiste, il primo dei due cambi di nome è fatto.</summary>
        public string Copy { get; set; } = "";
        /// <summary>Cartelle grandi che non si copiano: dopo lo scambio si spostano dal profilo di prima (da, a).</summary>
        public Dictionary<string, string> Move { get; set; } = new();
        public int Both { get; set; }
        /// <summary>Copiato dalla versione di prova, sullo stesso PC.</summary>
        public bool Trial { get; set; }
    }

    static string Root(string profile) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(profile)) + ".arrivo";
    internal static string Fresh(string profile) => Path.Combine(Root(profile), "profilo");
    static string NoteFile(string profile) => Path.Combine(Root(profile), "arrivo.json");
    static string Native(string root, string name) => Path.Combine(root, name.Replace('/', Path.DirectorySeparatorChar));
    static bool Disk(Exception ex) => ex is IOException or UnauthorizedAccessException;

    internal static void Save(string profile, Note a)
    {
        var f = NoteFile(profile); var tmp = f + ".tmp";
        using (var w = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None)) { JsonSerializer.Serialize(w, a); w.Flush(true); }
        File.Move(tmp, f, true);
    }

    /// <summary>C'è un profilo pronto che aspetta la prossima apertura.</summary>
    public static bool IsWaiting(string profile) => File.Exists(NoteFile(profile));

    /// <summary>Lascia perdere il profilo preparato: si toglie solo la cartella d'attesa. Falso se lo scambio è già a metà (lo finisce la prossima apertura).</summary>
    public static bool Cancel(string profile)
    {
        var root = Root(profile);
        if (!Directory.Exists(root)) return true;
        if (Read(profile) is { Copy.Length: > 0 } a && Directory.Exists(a.Copy)) return false;
        try { File.Delete(NoteFile(profile)); Directory.Delete(root, true); return true; }   // prima il foglio: da lì in poi non vale più
        catch (Exception ex) when (Disk(ex)) { return !File.Exists(NoteFile(profile)); }
    }

    /// <summary>Null se il foglio manca o è scritto a metà; eccezione se c'è ma adesso non si lascia leggere.</summary>
    static Note? Read(string profile)
    {
        try { return JsonSerializer.Deserialize<Note>(File.ReadAllText(NoteFile(profile))); }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException or JsonException) { return null; }
    }

    /// <summary>Da chiamare all'apertura, prima di leggere le impostazioni. Null = niente da fare.</summary>
    public static ArrivalResult? Apply(string profile, DateTime nowUtc)
    {
        profile = Path.TrimEndingDirectorySeparator(Path.GetFullPath(profile));
        if (!Directory.Exists(Root(profile))) return null;
        Note? a = null;
        try
        {
            a = Read(profile);
            if (a == null) { Cancel(profile); return null; }   // preparazione interrotta: il profilo di prima non è mai stato toccato
            var fresh = Fresh(profile);
            if (Directory.Exists(fresh))
            {
                if (a.Copy.Length > 0 && Directory.Exists(a.Copy))
                {
                    // interrotto fra i due cambi di nome; se intanto qualcuno ha rifatto la cartella (il modulo VHF aperto da solo) si tiene anche quella
                    if (Directory.Exists(profile)) Rename(profile, FreeName(profile, nowUtc));
                }
                else if (Directory.Exists(profile))
                {
                    if (WhyNot(profile, a.PreparedUtc, nowUtc) is { } why)
                        return new(ArrivalState.Waiting, $"{Who(a)} è pronto, ma non è ancora al suo posto: {why}. Ci va da solo alla prossima apertura.", Array.Empty<string>(), "") { Trial = a.Trial };
                    Merge(profile, fresh, a);
                    a.Copy = FreeName(profile, nowUtc); Save(profile, a);
                    Rename(profile, a.Copy);
                }
                try { Rename(fresh, profile); }
                catch (Exception ex) when (Disk(ex)) { if (a.Copy.Length > 0 && Directory.Exists(a.Copy) && !Directory.Exists(profile)) Rename(a.Copy, profile); throw; }
            }
            return Finish(profile, a);
        }
        catch (Exception ex) when (Disk(ex) || ex is InvalidDataException or JsonException or ArgumentException or NotSupportedException)
        {
            return new(ArrivalState.Failed, $"{Who(a)} non si riesce a mettere al suo posto: {ex.Message}\n\nÈ in uso quello di prima, intero. Si riprova alla prossima apertura; per lasciar perdere: File › Riprendi da un altro PC…", Array.Empty<string>(), "") { Trial = a?.Trial == true };
        }
    }

    static string Who(Note? a) => a?.Trial == true ? "Il profilo copiato dal tuo YA-CONTEST" : "Il profilo dell'altro PC";

    static string FreeName(string profile, DateTime nowUtc)
    {
        var s = $"{profile}-prima-{nowUtc:yyyyMMdd-HHmmss}"; var to = s;
        for (int n = 2; Directory.Exists(to) || File.Exists(to); n++) to = s + "-" + n;
        return to;
    }

    /// <summary>Un antivirus o il modulo VHF che si sta chiudendo può tenere la cartella per un momento: si riprova per due secondi.</summary>
    static void Rename(string from, string to)
    {
        for (int i = 0; ; i++)
            try { Directory.Move(from, to); return; }
            catch (Exception ex) when (i < 10 && Disk(ex) && Directory.Exists(from) && !Directory.Exists(to)) { Thread.Sleep(200); }
    }

    static string? WhyNot(string profile, DateTime prepared, DateTime nowUtc)
    {
        var log = Path.Combine(profile, "log");
        foreach (var d in new[] { profile, log })
            if (Directory.Exists(d))
                foreach (var f in Directory.GetFiles(d, "*.lock"))
                {
                    using var l = LogLock.TryTake(f[..^".lock".Length], out bool busy);
                    if (busy) return "un'altra copia di YA-CONTEST o il modulo VHF è aperto";
                }
        // dopo la preparazione si è continuato a fare QSO, e l'ultimo è di poco fa: può essere una gara
        if (Directory.Exists(log) && new DirectoryInfo(log).GetFiles("*.yalog").Any(f => f.LastWriteTimeUtc > prepared && nowUtc - f.LastWriteTimeUtc < TimeSpan.FromHours(1)))
            return "in un log c'è un QSO di meno di un'ora fa";
        return null;
    }

    static bool SameBytes(string a, string b)
    {
        using var x = File.OpenRead(a); using var y = File.OpenRead(b);
        return x.Length == y.Length && ProfilePump.Run(x, Stream.Null, long.MaxValue).Sha == ProfilePump.Run(y, Stream.Null, long.MaxValue).Sha;
    }

    /// <summary>Mette nel profilo arrivato ciò che c'è solo su questo PC. Due log con lo stesso nome e dentro cose diverse restano tutti e due:
    /// quello di qui prende «_di-questo-PC». Si può rifare da capo quante volte si vuole.</summary>
    static void Merge(string profile, string fresh, Note a)
    {
        var came = new HashSet<string>(a.Files, ProfileNames.Same);
        foreach (var i in ProfileNames.Scan(fresh)) if (!came.Contains(i.Name)) File.Delete(i.Source);   // messi da un tentativo di prima: si rifanno
        var mine = ProfileNames.Scan(profile);
        var taken = new HashSet<string>(came.Concat(mine.Select(i => i.Name)).Select(ProfileNames.LogStem).OfType<string>(), ProfileNames.Same);
        var renamed = new Dictionary<string, string>(ProfileNames.Same);
        foreach (var i in mine.Where(i => ProfileNames.IsLog(i.Name) && came.Contains(i.Name)))
        {
            var theirs = a.Files.First(f => ProfileNames.Same.Equals(f, i.Name));   // può cambiare solo per le maiuscole, e su Linux conta
            if (SameBytes(i.Source, Native(fresh, theirs))) continue;
            var stem = ProfileNames.LogStem(i.Name)!; var to = stem + "_di-questo-PC";
            for (int n = 2; !taken.Add(to); n++) to = $"{stem}_di-questo-PC-{n}";
            renamed[stem] = to;
        }
        a.Both = renamed.Count; a.Move.Clear();
        foreach (var i in mine)
        {
            var stem = ProfileNames.LogStem(i.Name); var name = i.Name;
            if (stem != null && renamed.TryGetValue(stem, out var other)) name = other + name[stem.Length..];
            else if (came.Contains(name)) continue;   // vale quello arrivato; il mio resta nella copia
            if (ProfileNames.IsRecording(i.Name)) { a.Move[i.Name[..i.Name.IndexOf('/', 4)]] = name[..name.IndexOf('/', 4)]; continue; }   // anche molti GB: si spostano dopo
            var dst = Native(fresh, name);
            Directory.CreateDirectory(Path.GetDirectoryName(dst)!);
            File.Copy(i.Source, dst, true);
        }
        foreach (var d in new[] { "dem", "tropo" }) a.Move[d] = d;   // terreno e mappe già scaricati
        foreach (var n in new[] { "edi-scritti.json", SystemProtector.KeyFileName })   // la seconda c'è dove il sistema non custodisce password: apre la chiave di rete che si tiene qui sotto
            if (Path.Combine(profile, n) is var f && File.Exists(f)) { var to = Path.Combine(fresh, n); File.Copy(f, to, true); if (n == SystemProtector.KeyFileName) ProfileSpace.OnlyMine(to); }
        var set = Path.Combine(fresh, ProfileSettings.Main); var old = Path.Combine(profile, ProfileSettings.Main);
        if (came.Contains(ProfileSettings.Main) && File.Exists(old)) Write(set, ProfileSettings.KeepIdentity(ProfileExport.ReadText(set), ProfileExport.ReadText(old)));
    }

    static void Write(string file, string text)
    {
        File.WriteAllText(file + ".tmp", text); ProfileSpace.OnlyMine(file + ".tmp");
        File.Move(file + ".tmp", file, true);
    }

    /// <summary>Il profilo nuovo è al suo posto: il resto, se non riesce, non toglie niente a nessuno.</summary>
    static ArrivalResult Finish(string profile, Note a)
    {
        var notes = a.Notes.Select(n => n.Length > 600 ? n[..600] + "…" : n).ToList();
        bool had = a.Copy.Length > 0 && Directory.Exists(a.Copy);
        if (had)
            foreach (var (from, to) in a.Move)
            {
                string f = Native(a.Copy, from), t = Native(profile, to);
                if (!Directory.Exists(f)) continue;
                if (Directory.Exists(t)) { if (from.StartsWith("log/", StringComparison.Ordinal)) notes.Add($"Registrazioni di questo PC rimaste nella copia di prima: {f}"); continue; }
                try { Directory.Move(f, t); } catch (Exception ex) when (Disk(ex)) { notes.Add($"Cartella rimasta nella copia di prima: {f}"); }
            }
        var text = $"{Who(a)} è pronto: {a.Logs} log, {a.Qsos} QSO."
            + (a.Both > 0 ? $"\n\nLog con lo stesso nome ma diversi: {a.Both}. Ci sono tutti e due; quello che era qui finisce con «_di-questo-PC»." : "")
            + (had ? $"\n\n{(a.Trial ? "Il profilo che la prova aveva prima" : "Quello che c'era prima su questo PC")} non è stato cancellato: è in\n{a.Copy}" : "");
        if (!a.Trial) try { File.WriteAllText(Path.Combine(profile, NotesFile), text + "\n\nDa scegliere di nuovo su questo PC:\n" + string.Join("\n", notes.Select(n => "- " + n)) + "\n"); } catch (Exception ex) when (Disk(ex)) { }
        try { File.Delete(NoteFile(profile)); Directory.Delete(Root(profile), true); } catch (Exception ex) when (Disk(ex)) { }
        return new(ArrivalState.Done, text, notes, had ? a.Copy : "") { Trial = a.Trial };
    }

    /// <summary>Perché adesso non si può né portare né riprendere; null se si può.</summary>
    public static string? Hold(bool contest, bool transmitting, bool readOnly) =>
        transmitting ? "Stai trasmettendo: aspetta la fine, poi riprova."
        : contest ? "C'è un contest in corso, o l'ultimo QSO è di meno di un'ora fa: questo si fa a gara finita."
        : readOnly ? "Questo log è aperto in un'altra copia di YA-CONTEST: chiudi una delle due, poi riprova."
        : null;
}
