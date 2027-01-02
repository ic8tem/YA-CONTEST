// YA-CONTEST — GPL-3.0-or-later
// Controllo dei file EDI prima dell'invio: le stesse cose che segnalano più spesso i robot di correzione dei contest
// VHF (robot IARU R1/ARI, VHFcc, rapporti UBN): locatori sbagliati o diversi da quelli noti, QSO fuori banda o fuori
// orario, doppi, progressivi, RST incoerenti col codice di modo, intestazione incompleta, punti e ODX ricalcolati.
// Il controllo legge il file EDI già scritto (come fa il robot) e, se c'è, il log del programma per le cose che
// nell'EDI non stanno (frequenza, locatore inviato nel singolo QSO).
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

public enum EdiSeverity { Error = 0, Warning = 1, Info = 2 }

/// <summary>Una segnalazione: gravità, banda, QSO (ora e nominativo, se riguarda un QSO) e testo per l'operatore.</summary>
public sealed record EdiFinding(EdiSeverity Severity, string Band, DateTime? Time, string Call, string Message, long? QsoId = null, string Rule = "")
{
    public string SeverityText => Severity switch { EdiSeverity.Error => "ERRORE", EdiSeverity.Warning => "Avviso", _ => "Nota" };
    public override string ToString() =>
        $"{SeverityText,-7} {Band,-5} {(Time is DateTime t ? t.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture) : ""),-11} {Call,-12} {Message}".TrimEnd();
}

/// <summary>Riga QSO di un file EDI (15 campi separati da «;»).</summary>
public sealed record EdiRecord(int Index, string[] F)
{
    string G(int i) => i < F.Length ? F[i].Trim() : "";
    public string Date => G(0);
    public string Time => G(1);
    public string Call => G(2).ToUpperInvariant();
    public string ModeCode => G(3);
    public string SentRst => G(4);
    public string SentNr => G(5);
    public string RcvdRst => G(6);
    public string RcvdNr => G(7);
    public string Exch => G(8);
    public string Wwl => G(9).ToUpperInvariant();
    public string Points => G(10);
    public string NewExch => G(11);
    public string NewWwl => G(12);
    public string NewDxcc => G(13);
    public bool IsDupe => G(14).Equals("D", StringComparison.OrdinalIgnoreCase);
    public bool IsError => Call == "ERROR";
    public DateTime? When => DateTime.TryParseExact(Date + Time, "yyMMddHHmm", CultureInfo.InvariantCulture,
        DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var d) ? d : null;
    public int? PointsValue => int.TryParse(Points, NumberStyles.Integer, CultureInfo.InvariantCulture, out var p) ? p : null;
}

/// <summary>File EDI letto: intestazione (chiave → valore), note e righe QSO.</summary>
public sealed class EdiFile
{
    public Dictionary<string, string> Header { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<string> Remarks { get; } = new();
    public List<EdiRecord> Records { get; } = new();
    public bool HasSignature { get; private set; }
    /// <summary>Numero dichiarato in «[QSORecords;N]»; null se manca.</summary>
    public int? DeclaredRecords { get; private set; }

    /// <summary>Righe più lunghe dei 75 caratteri previsti dal formato (numero di riga).</summary>
    public List<int> LongLines { get; } = new();
    /// <summary>Righe con caratteri fuori dall'ASCII (numero di riga, caratteri).</summary>
    public List<(int Line, string Chars)> NonAscii { get; } = new();
    /// <summary>Parole chiave dell'intestazione nell'ordine in cui compaiono, ripetizioni comprese.</summary>
    public List<string> HeaderKeys { get; } = new();
    public bool HasRemarks { get; private set; }
    public bool BlankInHeader { get; private set; }

    public string H(string key) => Header.TryGetValue(key, out var v) ? v.Trim() : "";

    public static EdiFile Parse(string text)
    {
        var f = new EdiFile();
        string section = "";
        int line = 0; bool blank = false;
        foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
        {
            var l = raw.TrimEnd('\r'); line++;
            if (l.Length == 0) { blank = true; continue; }
            if (blank && section == "H" && !l.StartsWith("[", StringComparison.Ordinal)) f.BlankInHeader = true;
            blank = false;
            if (l.Length > 75) f.LongLines.Add(line);
            var odd = new string(l.Where(c => c is < ' ' or > '~').Distinct().ToArray());
            if (odd.Length > 0) f.NonAscii.Add((line, odd));
            if (l.StartsWith("[", StringComparison.Ordinal))
            {
                var tag = l.Trim('[', ']', ' ');
                if (tag.StartsWith("REG1TEST", StringComparison.OrdinalIgnoreCase)) { f.HasSignature = true; section = "H"; }
                else if (tag.Equals("Remarks", StringComparison.OrdinalIgnoreCase)) { section = "R"; f.HasRemarks = true; }
                else if (tag.StartsWith("QSORecords", StringComparison.OrdinalIgnoreCase))
                {
                    section = "Q";
                    var p = tag.Split(';');
                    if (p.Length > 1 && int.TryParse(p[1], out var n)) f.DeclaredRecords = n;
                }
                else section = "?";
                continue;
            }
            switch (section)
            {
                case "H":
                    int eq = l.IndexOf('=');
                    if (eq > 0) { f.Header[l[..eq].Trim()] = l[(eq + 1)..]; f.HeaderKeys.Add(l[..eq].Trim()); }
                    break;
                case "R": f.Remarks.Add(l); break;
                case "Q": f.Records.Add(new EdiRecord(f.Records.Count, l.Split(';'))); break;
            }
        }
        return f;
    }
}

/// <summary>Riepilogo di una banda: QSO, punti, ODX, sezione, segnalazioni.</summary>
public sealed record EdiBandSummary(string Band, string PBand, int Qsos, int Dupes, long Points, long ClaimedScore, string OdxCall, string OdxWwl, int OdxKm,
    string Section, int Errors, int Warnings, int ErrorRows = 0);

/// <summary>Dati esterni al file per il controllo (tutti facoltativi).</summary>
public sealed class EdiCheckOptions
{
    /// <summary>Locatore noto del nominativo nelle banche dati (call history, MasterVHF, vhf.csv, CALL3…), senza il log in esame.</summary>
    public Func<string, string?>? KnownLocator { get; set; }
    /// <summary>Il nominativo è in qualche banca dati (call history, Master, vhf.csv…).</summary>
    public Func<string, bool>? KnownCall { get; set; }
    /// <summary>Nominativi noti da un locatore di 6 caratteri.</summary>
    public Func<string, IEnumerable<string>>? CallsFrom { get; set; }
    /// <summary>Locatori già visti per un nominativo e quante volte.</summary>
    public Func<string, IReadOnlyList<(string Locator, int Count)>>? LocatorHistory { get; set; }
    /// <summary>Inizio e fine del contest (UTC), se noti.</summary>
    public DateTime? PeriodStartUtc { get; set; }
    public DateTime? PeriodEndUtc { get; set; }
    /// <summary>Durata del contest in ore, dal regolamento: senza inizio e fine si controlla che i QSO non la superino.</summary>
    public double? DurationHours { get; set; }
    /// <summary>Sezioni ammesse dal regolamento (id delle categorie); vuoto = non controllate.</summary>
    public IReadOnlyList<string> AllowedSections { get; set; } = Array.Empty<string>();
    /// <summary>La sezione è stata scelta dall'operatore (falso = PSect di ripiego SINGLE/MULTI).</summary>
    public bool SectionChosen { get; set; } = true;
    /// <summary>Categoria multi-operatore (servono gli operatori in MOpe1/MOpe2).</summary>
    public bool MultiOp { get; set; }
    /// <summary>Punti attesi di un QSO (banda, mio locatore, suo locatore); null = non ricalcolabili per questo contest.</summary>
    public Func<string, string, string, int?>? ExpectedPoints { get; set; }
    /// <summary>Il regolamento scambia il progressivo (IAC no: lì manca e va bene).</summary>
    public bool SerialExchanged { get; set; } = true;
    /// <summary>Il regolamento scambia il locatore.</summary>
    public bool LocatorExchanged { get; set; } = true;
    /// <summary>Locatore di 4 caratteri ammesso per questa banda e questo nominativo; null = avviso a 50 e 70 MHz, errore sulle altre.</summary>
    public Func<string, string, bool>? Locator4Allowed { get; set; }
    /// <summary>La stessa stazione si può rifare in un altro modo (MQC 144).</summary>
    public bool DupeByMode { get; set; }
    /// <summary>Bonus che il regolamento somma ai punti di un QSO (IAC: 250, 500 o 1000 per un quadrato nuovo).</summary>
    public IReadOnlyCollection<int> BonusPoints { get; set; } = Array.Empty<int>();
    /// <summary>QSO a cui il motore dà 0 punti per un motivo che il controllo non rifà (modo non previsto).</summary>
    public Func<Qso, bool>? SkipPoints { get; set; }
    /// <summary>QSO fuori dai totali dichiarati: dopo la fine, senza il locatore intero, oltre le ore della categoria.</summary>
    public Func<Qso, bool>? NotCounted { get; set; }
    /// <summary>QSO che non occupa il posto di quello buono: la stessa stazione rifatta non è un doppio.</summary>
    public Func<Qso, bool>? NoPlace { get; set; }
    /// <summary>Forma del codice in PClub e che cos'è (IAC: sezione ARI di 3 caratteri); vuota = non controllata.</summary>
    public string ClubPattern { get; set; } = "";
    public string ClubNote { get; set; } = "";
    /// <summary>Perché il regolamento non accetta questo nominativo di stazione («/P» nell'IAC), o null.</summary>
    public Func<string, string?>? BadCall { get; set; }
    /// <summary>Quello che cambia da una banda all'altra: orario della tornata, sezione, punteggio.</summary>
    public Func<string, EdiBandCheck>? ForBand { get; set; }
    /// <summary>Distanza usata per l'ODX (di serie la formula dei robot IARU).</summary>
    public Func<string, string, int>? DistanceKm { get; set; }
}

/// <summary>Dati di una banda per il controllo.</summary>
public sealed class EdiBandCheck
{
    /// <summary>Inizio e fine (esclusa) della gara su questa banda; null = orario non certo, non si controlla.</summary>
    public DateTime? StartUtc { get; init; }
    public DateTime? EndUtc { get; init; }
    /// <summary>Punteggio del regolamento per questo file; null = somma dei punti e dei bonus scritti nell'intestazione.</summary>
    public long? ExpectedScore { get; init; }
    public string ScoreNote { get; init; } = "";
    public bool SectionOfOtherBand { get; init; }
    public bool SectionProposed { get; init; }
    public double? SectionMaxPowerW { get; init; }
    public bool MultiOp { get; init; }
    /// <summary>Più bande nel log e nessuna riga per questa nella tabella «Stazione per banda».</summary>
    public bool StationMissing { get; init; }
    /// <summary>Operatori del file e operatori dei QSO di questa banda.</summary>
    public EdiOperators? Operators { get; init; }
}

public static class EdiChecker
{
    static readonly Regex CallRx = new(@"^([A-Z0-9]{1,4}/)?([A-Z]{1,2}|[0-9][A-Z]{1,2}|[A-Z][0-9])[0-9]{1,4}[A-Z]{1,4}(/[A-Z0-9]{1,4})?$", RegexOptions.Compiled);
    static readonly Regex RstRx = new(@"^[1-5][1-9]([1-9])?[SAM]?$", RegexOptions.Compiled | RegexOptions.IgnoreCase);   // s scatter, a aurora, m multipath (Handbook 11.01, 19.1.2)
    /// <summary>Rapporto dei modi digitali: -12, +03, R-07 (o un RST normale).</summary>
    static readonly Regex DbRx = new(@"^R?[+-][0-9]{1,2}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static bool RstOk(string r, string mode) => RstRx.IsMatch(r) || mode == "7" && DbRx.IsMatch(r);
    static readonly Regex Loc6Rx = new(@"^[A-R]{2}[0-9]{2}[A-X]{2}$", RegexOptions.Compiled);

    /// <summary>Forma di un nominativo (con /P, /M, prefissi come EA8/…).</summary>
    public static bool LooksLikeCall(string call) => CallRx.IsMatch(call.Trim().ToUpperInvariant());

    /// <summary>Base del nominativo per confronti fra fonti: senza /P, /M, /QRP e senza prefisso di paese.</summary>
    public static string BaseCall(string call)
    {
        var parts = call.Trim().ToUpperInvariant().Split('/');
        return parts.OrderByDescending(p => p.Length).ThenBy(p => Array.IndexOf(parts, p)).FirstOrDefault(p => p.Any(char.IsDigit) && p.Any(char.IsLetter)) ?? call;
    }

    static bool IsPortable(string call)
    {
        var c = call.ToUpperInvariant();
        return c.EndsWith("/P") || c.EndsWith("/M") || c.EndsWith("/MM") || c.EndsWith("/AM") || c.EndsWith("/A");
    }

    /// <summary>Distanze oltre le quali un QSO sulla banda è insolito (km): avviso, non errore.</summary>
    public static int? PlausibleMaxKm(string band) => band.ToLowerInvariant() switch
    {
        "2" => 3000, "1.25m" => 3000, "70cm" => 2700, "33cm" => 2500, "23cm" => 2300, "13cm" or "9cm" or "6cm" or "3cm" => 2000,
        "1.2cm" => 700, "6mm" or "4mm" => 350, "2.5mm" or "2mm" or "1.2mm" => 200,
        _ => null,   // 50 e 70 MHz: Es e F2, ogni distanza è possibile
    };

    static bool IsMicrowave(string band) => Band.FromName(band) is { } b && b.LowKHz >= 1_000_000;

    /// <summary>Codici di modo EDI: 0 nessuno, 1 SSB, 2 CW, 3 SSB/CW, 4 CW/SSB, 5 AM, 6 FM, 7 RTTY, 8 SSTV, 9 ATV.</summary>
    static bool ModeMatchesRst(string code, string sent, string rcvd, out string why)
    {
        why = "";
        static int Digits(string r) => r.TakeWhile(char.IsDigit).Count();
        // «s» (scatter), «a» (aurora) e «m» (multipath) valgono in ogni modo, anche in fonia (Handbook 11.01, 19.1.2): 59S è SSB o FM, 58A può
        // essere CW. Da quel lato il numero di cifre non dice il modo
        static bool Free(string r) => r.Length > 0 && char.ToUpperInvariant(r[^1]) is 'S' or 'A' or 'M';
        int s = Digits(sent), r = Digits(rcvd);
        // 7 comprende RTTY (3 cifre) e gli altri digitali (RS, RST o dB): nessun vincolo
        (int, int)? want = code switch { "1" => (2, 2), "2" => (3, 3), "3" => (2, 3), "4" => (3, 2), "5" or "6" => (2, 2), _ => null };
        if (want is not (int ws, int wr)) return true;
        if ((s == ws || Free(sent)) && (r == wr || Free(rcvd))) return true;
        string Name(int n) => n == 2 ? "2 cifre (fonia)" : n == 3 ? "3 cifre (CW)" : $"{n} cifre";
        why = $"codice di modo {code} vuole RST inviato di {Name(ws)} e ricevuto di {Name(wr)}, nel log ci sono «{sent}» e «{rcvd}»";
        return false;
    }

    /// <summary>Locatore inviato nel QSO (dallo scambio inviato), se c'è.</summary>
    public static string SentLocator(Qso q) =>
        q.SentExch.Split(new[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.ToUpperInvariant())
            .FirstOrDefault(x => x.Length >= 6 && Locator.IsValid(x)) is { } l ? l[..6] : "";

    /// <summary>
    /// Controlla tutti i file EDI (chiave = banda) con il log da cui vengono. Le segnalazioni sono in ordine: per
    /// banda, prima gli errori, poi gli avvisi e le note, ciascuno in ordine di tempo.
    /// </summary>
    public static List<EdiFinding> CheckAll(IReadOnlyDictionary<string, string> files, IReadOnlyList<Qso>? log, EdiCheckOptions? o = null)
    {
        o ??= new EdiCheckOptions();
        var res = new List<EdiFinding>();
        var parsed = files.ToDictionary(kv => kv.Key, kv => EdiFile.Parse(kv.Value), StringComparer.OrdinalIgnoreCase);
        foreach (var (band, f) in parsed.OrderBy(kv => Band.FromName(kv.Key)?.LowKHz ?? double.MaxValue))
            res.AddRange(Check(band, f, log, o));

        // fra le bande: un solo locatore e un solo nominativo per tutto il contest (in Europa il locatore non si cambia)
        var locs = parsed.Select(kv => kv.Value.H("PWWLo").ToUpperInvariant()).Where(x => x.Length > 0).Distinct().ToList();
        if (locs.Count > 1)
            res.Add(new(EdiSeverity.Error, "tutte", null, "", $"Locatore della stazione diverso fra le bande ({string.Join(", ", locs)}): nei contest IARU Regione 1 si opera da un solo locatore per tutto il contest.", Rule: "mywwl-bands"));
        var calls = parsed.Select(kv => kv.Value.H("PCall").ToUpperInvariant()).Where(x => x.Length > 0).Distinct().ToList();
        if (calls.Count > 1)
            res.Add(new(EdiSeverity.Warning, "tutte", null, "", $"Nominativo della stazione diverso fra le bande ({string.Join(", ", calls)}).", Rule: "pcall-bands"));

        // stessa stazione fissa con locatori diversi su bande diverse: uno dei due è quasi sempre sbagliato
        var byCall = parsed.SelectMany(kv => kv.Value.Records.Where(r => !r.IsDupe && !r.IsError && r.Wwl.Length >= 6 && Locator.IsValid(r.Wwl))
                .Select(r => (Band: kv.Key, Rec: r)))
            .Where(x => !IsPortable(x.Rec.Call))
            .GroupBy(x => x.Rec.Call);
        foreach (var g in byCall)
        {
            var w = g.Select(x => x.Rec.Wwl[..6]).Distinct().ToList();
            if (w.Count < 2) continue;
            var first = g.OrderBy(x => x.Rec.When).First();
            res.Add(new(EdiSeverity.Warning, "tutte", first.Rec.When, g.Key,
                $"Locatore diverso fra le bande: {string.Join(", ", g.GroupBy(x => x.Rec.Wwl[..6]).Select(x => x.Key + " (" + string.Join("/", x.Select(y => y.Band).Distinct()) + ")"))}. I robot confrontano i log: controlla quale è giusto.",
                QsoIdFor(log, first.Band, first.Rec, parsed[first.Band]), "wwl-bands"));
        }

        // nominativi quasi uguali dallo stesso locatore, su qualunque banda: uno dei due è copiato male
        var sites = parsed.SelectMany(kv => kv.Value.Records.Where(r => !r.IsDupe && !r.IsError && r.When != null && Loc6Rx.IsMatch(r.Wwl)).Select(r => (Band: kv.Key, Rec: r)))
            .GroupBy(x => x.Rec.Wwl);
        foreach (var g in sites)
        {
            var byBase = g.GroupBy(x => BaseCall(x.Rec.Call)).Select(x => (Call: x.Key, N: x.Count(), Known: o.KnownCall?.Invoke(x.Key) == true, First: x.OrderBy(y => y.Rec.When).First())).ToList();
            for (int i = 0; i < byBase.Count; i++)
                for (int j = i + 1; j < byBase.Count; j++)
                {
                    var (a, b) = (byBase[i], byBase[j]);
                    if (Net.CallDistance.Of(a.Call, b.Call) != 1 || a.Known && b.Known) continue;   // due nominativi noti vicini: amici o familiari
                    var bad = a.Known != b.Known ? (a.Known ? b : a) : a.N <= b.N ? a : b; var good = bad.Call == a.Call ? b : a;
                    if (res.Any(x => x.Rule == "call-near" && BaseCall(x.Call) == bad.Call)) continue;
                    res.Add(new(EdiSeverity.Warning, "tutte", bad.First.Rec.When, bad.First.Rec.Call,
                        $"Quasi uguale a {good.Call}, collegato dallo stesso locatore {g.Key}: uno dei due è copiato male?",
                        QsoIdFor(log, bad.First.Band, bad.First.Rec, parsed[bad.First.Band]), "call-near"));
                }
        }
        return Sort(res);
    }

    /// <summary>Parole chiave dell'intestazione EDI (IARU Regione 1), nell'ordine del formato.</summary>
    static readonly string[] HeaderOrder =
    {
        "TName", "TDate", "PCall", "PWWLo", "PExch", "PAdr1", "PAdr2", "PSect", "PBand", "PClub", "RName", "RCall", "RAdr1", "RAdr2", "RPoCo", "RCity", "RCoun", "RPhon", "RHBBS",
        "MOpe1", "MOpe2", "STXEq", "SPowe", "SRXEq", "SAnte", "SAntH", "CQSOs", "CQSOP", "CWWLs", "CWWLB", "CExcs", "CExcB", "CDXCs", "CDXCB", "CToSc", "CODXC",
    };

    /// <summary>Forma del file, come la vuole il formato: utile soprattutto per i file ritoccati a mano o scritti da altri programmi.</summary>
    static void CheckFormat(EdiFile f, Action<EdiSeverity, string, string> h)
    {
        static string Lines(IEnumerable<int> l) => string.Join(", ", l.Take(5)) + (l.Count() > 5 ? "…" : "");
        if (!f.HasRemarks) h(EdiSeverity.Warning, "Manca la riga «[Remarks]» prima dei QSO: alcuni robot la vogliono anche vuota.", "format");
        if (f.BlankInHeader) h(EdiSeverity.Warning, "Righe vuote dentro l'intestazione: alcuni robot si fermano lì.", "format");
        if (f.LongLines.Count > 0) h(EdiSeverity.Info, $"Righe più lunghe di 75 caratteri ({Lines(f.LongLines)}): il formato ne ammette 75 e il resto può andare perso.", "format");
        var foreign = f.NonAscii.Where(x => x.Chars.Any(c => c > 255 || c < ' ')).ToList();
        if (foreign.Count > 0) h(EdiSeverity.Warning, $"Caratteri che il file non può contenere ({string.Join(" ", foreign.SelectMany(x => x.Chars.Where(c => c > 255)).Distinct().Take(8))}), righe {Lines(foreign.Select(x => x.Line))}: diventano «?».", "format");
        else if (f.NonAscii.Count > 0) h(EdiSeverity.Info, $"Lettere accentate o segni speciali alle righe {Lines(f.NonAscii.Select(x => x.Line))}: qualche robot li legge male, meglio senza accenti.", "format");
        foreach (var g in f.HeaderKeys.GroupBy(k => k, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
            h(EdiSeverity.Error, $"«{g.Key}» compare {g.Count()} volte nell'intestazione.", "format");
        var unknown = f.HeaderKeys.Where(k => !HeaderOrder.Contains(k, StringComparer.OrdinalIgnoreCase)).Distinct().ToList();
        if (unknown.Count > 0) h(EdiSeverity.Warning, $"Parole chiave non previste nell'intestazione: {string.Join(", ", unknown)}.", "format");
        var pos = f.HeaderKeys.Select(k => Array.FindIndex(HeaderOrder, x => x.Equals(k, StringComparison.OrdinalIgnoreCase))).Where(i => i >= 0).ToList();
        for (int i = 1; i < pos.Count; i++)
            if (pos[i] < pos[i - 1]) { h(EdiSeverity.Info, $"Intestazione in ordine diverso da quello del formato («{HeaderOrder[pos[i]]}» dopo «{HeaderOrder[pos[i - 1]]}»).", "format"); break; }
    }

    static List<EdiFinding> Sort(List<EdiFinding> l)
    {
        int BandKey(string b) => b == "tutte" ? -1 : (int)Math.Min(int.MaxValue - 1, Band.FromName(b)?.LowKHz ?? int.MaxValue - 1);
        return l.OrderBy(f => BandKey(f.Band)).ThenBy(f => f.Severity).ThenBy(f => f.Time ?? DateTime.MinValue).ToList();
    }

    static long? QsoIdFor(IReadOnlyList<Qso>? log, string band, EdiRecord r, EdiFile f)
    {
        var q = BandQsos(log, band);
        return q != null && q.Count == f.Records.Count && r.Index < q.Count ? q[r.Index].Id : null;
    }

    /// <summary>QSO della banda nello stesso ordine in cui li scrive <see cref="EdiWriter"/>.</summary>
    static List<Qso>? BandQsos(IReadOnlyList<Qso>? log, string band) =>
        log?.Where(q => string.Equals(EdiWriter.BandOf(q), band, StringComparison.OrdinalIgnoreCase)).OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).ToList();

    /// <summary>Controlla il file EDI di una banda.</summary>
    public static List<EdiFinding> Check(string band, string ediText, IReadOnlyList<Qso>? log = null, EdiCheckOptions? o = null) =>
        Sort(Check(band, EdiFile.Parse(ediText), log, o ?? new EdiCheckOptions()));

    static List<EdiFinding> Check(string band, EdiFile f, IReadOnlyList<Qso>? log, EdiCheckOptions o)
    {
        var res = new List<EdiFinding>();
        var bc = o.ForBand?.Invoke(band) ?? new EdiBandCheck { StartUtc = o.PeriodStartUtc, EndUtc = o.PeriodEndUtc?.AddMinutes(1), MultiOp = o.MultiOp };
        var bandQsos = BandQsos(log, band);
        bool mapped = bandQsos != null && bandQsos.Count == f.Records.Count;
        Qso? QsoOf(EdiRecord r) => mapped ? bandQsos![r.Index] : null;
        void H(EdiSeverity s, string msg, string rule) => res.Add(new(s, band, null, "", msg, null, rule));
        void R(EdiSeverity s, EdiRecord r, string msg, string rule) => res.Add(new(s, band, r.When, r.Call, msg, QsoOf(r)?.Id, rule));

        // ---------------------------------------------------------------- intestazione
        if (!f.HasSignature) H(EdiSeverity.Error, "Manca la prima riga «[REG1TEST;1]»: il robot non riconosce il file.", "signature");
        CheckFormat(f, H);
        var pcall = f.H("PCall").ToUpperInvariant();
        if (pcall.Length == 0) H(EdiSeverity.Error, "Manca il nominativo della stazione (PCall).", "pcall");
        else if (!LooksLikeCall(pcall)) H(EdiSeverity.Error, $"Nominativo della stazione «{pcall}» non valido (PCall).", "pcall");
        else if (o.BadCall?.Invoke(pcall) is { } bad) H(EdiSeverity.Error, $"{pcall} (PCall): {bad}.", "pcall");
        var club = f.H("PClub");
        if (o.ClubPattern.Length > 0 && !Regex.IsMatch(club, o.ClubPattern, RegexOptions.IgnoreCase))
            H(club.Length == 0 ? EdiSeverity.Info : EdiSeverity.Warning, (club.Length == 0 ? "Manca PClub" : $"PClub «{club}» non va bene") + $": ci vuole il {o.ClubNote}. Senza, i punti non vanno alla sezione.", "pclub");
        var my = f.H("PWWLo").ToUpperInvariant();
        bool myOk = Loc6Rx.IsMatch(my);
        if (my.Length == 0) H(EdiSeverity.Error, "Manca il locatore della stazione (PWWLo): senza, il robot non calcola le distanze.", "pwwlo");
        else if (!myOk) H(EdiSeverity.Error, $"Locatore della stazione «{my}» non valido: servono 6 caratteri (es. JN70FQ).", "pwwlo");
        if (f.H("TName").Length == 0) H(EdiSeverity.Warning, "Manca il nome del contest (TName).", "tname");
        var tdate = f.H("TDate");
        DateTime? tFrom = null, tTo = null;
        var td = tdate.Split(';');
        if (td.Length == 2 && DateTime.TryParseExact(td[0], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var a)
            && DateTime.TryParseExact(td[1], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var b))
        { tFrom = a; tTo = b.AddDays(1); }
        else H(EdiSeverity.Error, $"Date del contest (TDate) «{tdate}» non nel formato AAAAMMGG;AAAAMMGG.", "tdate");
        var sect = f.H("PSect");
        if (sect.Length == 0) H(EdiSeverity.Error, "Manca la sezione/categoria (PSect).", "psect");
        else if (!o.SectionChosen) H(EdiSeverity.Error, $"Sezione non scelta per questo contest: nel file c'è «{sect}» di ripiego. Sceglila in «Dati e categoria di questo contest».", "psect");
        else if (o.AllowedSections.Count > 0 && !o.AllowedSections.Any(x => x.Equals(sect, StringComparison.OrdinalIgnoreCase)))
            H(EdiSeverity.Warning, $"La sezione «{sect}» non è fra quelle del regolamento ({string.Join(", ", o.AllowedSections)}).", "psect");
        if (sect.Length > 0 && o.SectionChosen && bc.SectionOfOtherBand) H(EdiSeverity.Error, $"La sezione «{sect}» è di un'altra banda: scegli quella dei {EdiWriter.PBandName(band)} nella riga della banda, qui sopra.", "psect");
        else if (o.SectionChosen && bc.SectionProposed) H(EdiSeverity.Info, $"Sezione «{sect}» proposta da quella scelta per il contest: se non è la tua cambiala nella riga della banda, qui sopra.", "psect");
        if (bc.StationMissing) H(EdiSeverity.Warning, $"Nel log ci sono più bande e per questa mancano potenza e antenna: nel file ci sono quelle uniche della stazione ({(f.H("SPowe").Length > 0 ? f.H("SPowe") + " W" : "potenza vuota")}, {(f.H("SAnte").Length > 0 ? f.H("SAnte") : "antenna vuota")}). Scrivile in «Stazione per banda…».", "station");
        if (bc.SectionMaxPowerW is double maxW && double.TryParse(f.H("SPowe"), NumberStyles.Float, CultureInfo.InvariantCulture, out var pw) && pw > maxW)
            H(EdiSeverity.Error, $"Potenza {f.H("SPowe")} W in questa banda, la sezione «{sect}» ne ammette al massimo {maxW:0.#}: correggi la sezione o i watt.", "power");
        var pband = f.H("PBand");
        if (pband.Length == 0) H(EdiSeverity.Error, "Manca la banda (PBand).", "pband");
        else if (!pband.Equals(EdiWriter.PBandName(band), StringComparison.OrdinalIgnoreCase))
            H(EdiSeverity.Error, $"Banda dell'intestazione «{pband}» diversa da quella dei QSO ({EdiWriter.PBandName(band)}).", "pband");
        if (f.H("RName").Length == 0) H(EdiSeverity.Warning, "Manca il nome del responsabile del log (RName).", "rname");
        var mail = f.H("RHBBS");
        if (mail.Length == 0) H(EdiSeverity.Warning, "Manca l'e-mail del responsabile (RHBBS): serve al robot per mandare la conferma e il rapporto UBN.", "rhbbs");
        else if (mail.Contains(' ') || (mail.Contains('@') && !Regex.IsMatch(mail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))) H(EdiSeverity.Warning, $"E-mail del responsabile «{mail}» non valida (RHBBS).", "rhbbs");
        bool multi = bc.MultiOp || sect.Contains("MULTI", StringComparison.OrdinalIgnoreCase);
        var ops = (f.H("MOpe1") + ";" + f.H("MOpe2")).Split(new[] { ';', ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(x => !x.Equals(pcall, StringComparison.OrdinalIgnoreCase)).ToList();
        if (multi && ops.Count == 0) H(EdiSeverity.Warning, "Categoria multi-operatore senza operatori (MOpe1/MOpe2): vanno elencati i nominativi di chi ha operato.", "mope");
        if (!multi && ops.Count > 1)
            H(EdiSeverity.Warning, $"Sezione a singolo operatore ma ci sono più operatori in MOpe1/MOpe2 ({string.Join(", ", ops)}).", "mope");
        if (bc.Operators is { Same: false } who) H(who.Missing.Count > 0 ? EdiSeverity.Warning : EdiSeverity.Info, who.Text() + " Se vuoi cambiarlo usa il pulsante qui sopra.", "mope");
        if (f.DeclaredRecords is null) H(EdiSeverity.Error, "Manca la riga «[QSORecords;N]».", "records");
        else if (f.DeclaredRecords != f.Records.Count) H(EdiSeverity.Error, $"«[QSORecords;{f.DeclaredRecords}]» ma le righe QSO sono {f.Records.Count}.", "records");
        if (f.Records.Count == 0) H(EdiSeverity.Warning, "Nessun QSO in questa banda.", "empty");

        // ---------------------------------------------------------------- QSO
        var seen = new Dictionary<string, EdiRecord>(StringComparer.OrdinalIgnoreCase);
        var sentNrs = new List<(int Nr, EdiRecord R)>();
        long sumPts = 0; int valid = 0;
        int odxKm = -1; EdiRecord? odx = null;
        var wwl4 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var dist = o.DistanceKm ?? Locator.IaruKm;
        DateTime? first = null, last = null;
        foreach (var r in f.Records)
        {
            var q = QsoOf(r);
            if (r.F.Length < 15) { R(EdiSeverity.Error, r, $"Riga QSO con {r.F.Length} campi invece di 15.", "fields"); continue; }
            if (r.When is not DateTime t) { R(EdiSeverity.Error, r, $"Data/ora «{r.Date} {r.Time}» non valida.", "time"); continue; }
            first = first == null || t < first ? t : first; last = last == null || t > last ? t : last;
            if (r.IsError)
            {
                // il numero è stato dato: la sequenza dei progressivi lo comprende
                if (int.TryParse(r.SentNr, out var enr) && enr > 0) sentNrs.Add((enr, r));
                if (q?.XQso == true) R(EdiSeverity.Info, r, $"{(q.Call.Length > 0 ? q.Call : "QSO")} segnato «Non contare»: nel file esce come ERROR, con ora e numero inviato e 0 punti.", "xqso");
                else R(EdiSeverity.Warning, r, "QSO segnato ERROR: non vale punti. Correggi il nominativo nel log se è un QSO buono.", "error");
                continue;
            }

            bool counts = !r.IsDupe && !(q != null && o.NotCounted?.Invoke(q) == true);
            string zero = counts ? "" : " Nel file c'è con 0 punti e non conta nei totali.";

            // orario (fine esclusa: chi chiude alle 14:00 non ha un QSO delle 14:00)
            if (bc.StartUtc is DateTime ps && t < ps.AddMinutes(-0.5) || bc.EndUtc is DateTime pe && t >= pe)
                R(EdiSeverity.Error, r, $"QSO fuori dall'orario del contest ({bc.StartUtc:dd/MM HH:mm}–{bc.EndUtc:dd/MM HH:mm} UTC).{zero}", "period");
            else if (tFrom is DateTime tf && tTo is DateTime tt && (t < tf || t >= tt))
                R(EdiSeverity.Error, r, $"QSO fuori dalle date del contest dichiarate in TDate ({tdate}).", "period");

            // nominativo
            if (r.Call.Length == 0) R(EdiSeverity.Error, r, "Nominativo vuoto.", "call");
            else if (!LooksLikeCall(r.Call)) R(EdiSeverity.Error, r, $"Nominativo «{r.Call}» non ha la forma di un nominativo.", "call");
            else if (r.Call.Equals(pcall, StringComparison.OrdinalIgnoreCase)) R(EdiSeverity.Error, r, "QSO con il proprio nominativo.", "call");
            else if (Loc6Rx.IsMatch(r.Call)) R(EdiSeverity.Warning, r, $"Il nominativo «{r.Call}» ha la forma di un locatore: campi scambiati?", "call");
            if (r.Call.Length > 14) R(EdiSeverity.Warning, r, $"Nominativo di {r.Call.Length} caratteri: il formato ne ammette 14.", "call");
            // nominativo mai visto, quasi uguale a uno noto da quel locatore
            if (LooksLikeCall(r.Call) && !r.IsDupe && Loc6Rx.IsMatch(r.Wwl) && o.KnownCall is { } kc && !kc(r.Call) && !kc(BaseCall(r.Call)) && o.CallsFrom is { } from)
            {
                var mine = BaseCall(r.Call);
                var near = from(r.Wwl).Select(BaseCall).Distinct().Select(c => (c, d: Net.CallDistance.Of(c, mine))).Where(x => x.d is 1 or 2).OrderBy(x => x.d).ToList();
                if (near.Count > 0) R(EdiSeverity.Warning, r, $"Nominativo mai visto; da {r.Wwl} si conosce {near[0].c}: copiato male?", "call-near");
            }

            // doppi
            // (il modo è quello del log; senza log, quello del file: misto 3 e 4 = CW se trasmesso in CW)
            var key = !o.DupeByMode ? r.Call : r.Call + "|" + (q != null ? Contest.RateStats.ModeKey(q.Mode) : r.ModeCode switch { "1" or "3" or "5" or "6" => "SSB", "2" or "4" => "CW", _ => "DIG" });
            if (q != null && !r.IsDupe && o.NoPlace?.Invoke(q) == true) { }
            else if (seen.TryGetValue(key, out var prev))
            {
                if (!r.IsDupe) R(EdiSeverity.Error, r, $"Doppio non segnato: {r.Call} già collegato alle {prev.When:HH:mm} in questa banda{(o.DupeByMode ? " e modo" : "")}. Il robot lo toglie e può penalizzare.", "dupe");
                else R(EdiSeverity.Info, r, $"Doppio (già alle {prev.When:HH:mm}), segnato D con 0 punti: va bene.", "dupe");
                if (r.IsDupe && r.PointsValue is > 0) R(EdiSeverity.Error, r, "Doppio con punti: deve valere 0.", "dupe");
            }
            else
            {
                seen[key] = r;
                if (r.IsDupe) R(EdiSeverity.Warning, r, "Segnato come doppio ma è il primo QSO con questa stazione in banda: perde i punti.", "dupe");
            }

            // RST e progressivi
            if (r.SentRst.Length == 0) R(EdiSeverity.Error, r, "RST inviato mancante.", "rst");
            else if (!RstOk(r.SentRst, r.ModeCode)) R(EdiSeverity.Error, r, $"RST inviato «{r.SentRst}» non valido.", "rst");
            if (r.RcvdRst.Length == 0) R(EdiSeverity.Error, r, "RST ricevuto mancante.", "rst");
            else if (!RstOk(r.RcvdRst, r.ModeCode)) R(EdiSeverity.Error, r, $"RST ricevuto «{r.RcvdRst}» non valido.", "rst");
            if (r.ModeCode.Length == 0 || r.ModeCode == "0") R(EdiSeverity.Warning, r, "Codice di modo mancante o 0.", "mode");
            else if (RstRx.IsMatch(r.SentRst) && RstRx.IsMatch(r.RcvdRst) && !ModeMatchesRst(r.ModeCode, r.SentRst, r.RcvdRst, out var why))
                R(EdiSeverity.Warning, r, "Modo incoerente con gli RST: " + why + ".", "mode");
            if (!o.SerialExchanged) { }   // il contest non scambia il progressivo
            else if (r.SentNr.Length == 0) R(EdiSeverity.Error, r, "Progressivo inviato mancante.", "sentnr");
            else if (!int.TryParse(r.SentNr, out var snr) || snr <= 0) R(EdiSeverity.Error, r, $"Progressivo inviato «{r.SentNr}» non numerico.", "sentnr");
            else sentNrs.Add((snr, r));
            if (!o.SerialExchanged) { }
            else if (r.RcvdNr.Length == 0) R(EdiSeverity.Error, r, "Progressivo ricevuto mancante: per i robot il QSO non è completo.", "rcvdnr");
            else if (!r.RcvdNr.All(char.IsDigit)) R(EdiSeverity.Error, r, $"Progressivo ricevuto «{r.RcvdNr}» non numerico.", "rcvdnr");
            else if (int.Parse(r.RcvdNr, CultureInfo.InvariantCulture) == 0) R(EdiSeverity.Warning, r, "Progressivo ricevuto 000.", "rcvdnr");

            // locatore del corrispondente
            var w = r.Wwl;
            bool wOk = false;
            if (w.Length == 0 && !o.LocatorExchanged) { }
            else if (w.Length == 0) R(EdiSeverity.Error, r, "Locatore mancante: il QSO vale 0 punti.", "wwl");
            else if (!Locator.IsValid(w) || w.Length is not (4 or 6)) R(EdiSeverity.Error, r, $"Locatore «{w}» non valido (lettere A–R, cifre, lettere A–X).", "wwl");
            else if (w.Length == 4)
            {
                if (o.Locator4Allowed is { } four) { if (!four(band, r.Call)) R(EdiSeverity.Error, r, $"Locatore a 4 caratteri «{w}»: servono 6 caratteri{(band == "6" ? " (a 50 MHz 4 bastano solo da fuori Regione 1)" : "")}.{zero}", "wwl"); }
                else if (band is "6" or "4") R(EdiSeverity.Warning, r, $"Locatore a 4 caratteri «{w}»: ammesso su 50/70 MHz solo se il regolamento lo prevede.", "wwl");
                else R(EdiSeverity.Error, r, $"Locatore a 4 caratteri «{w}»: servono 6 caratteri.", "wwl");
            }
            else wOk = true;
            if (w.Length >= 4 && Locator.IsValid(w) && counts) wwl4.Add(w[..4]);

            if (wOk && myOk)
            {
                int km = dist(my, w);
                if (w == my) R(EdiSeverity.Warning, r, $"Locatore uguale al tuo ({my}): controlla di non aver scritto il tuo locatore al posto del suo.", "wwl-own");
                else if (IsMicrowave(band) && km <= 1) R(EdiSeverity.Info, r, $"Distanza {km} km.", "km");
                if (PlausibleMaxKm(band) is int max && km > max)
                    R(EdiSeverity.Warning, r, $"Distanza {km} km insolita su {EdiWriter.PBandName(band)}: controlla il locatore {w}.", "km");
                if (!r.IsDupe && o.ExpectedPoints?.Invoke(band, my, w) is int ep && r.PointsValue is int pv && pv != ep && !o.BonusPoints.Contains(pv - ep) && !(q != null && o.SkipPoints?.Invoke(q) == true))
                    R(EdiSeverity.Warning, r, $"Punti scritti {pv}, ricalcolati {ep}.", "points");
                if (counts && km > odxKm) { odxKm = km; odx = r; }
            }

            // locatore abituale: quasi sempre lo stesso, e questo non si è mai visto
            bool habit = false;
            if (wOk && !IsPortable(r.Call) && o.LocatorHistory?.Invoke(r.Call) is { Count: > 0 } hist)
            {
                var six = hist.Where(x => x.Locator.Length >= 6).GroupBy(x => x.Locator[..6].ToUpperInvariant()).Select(x => (Loc: x.Key, N: x.Sum(y => y.Count))).OrderByDescending(x => x.N).ToList();
                int all = six.Sum(x => x.N);
                if (all >= 3 && six[0].N >= 0.6 * all && six.All(x => x.Loc != w))
                {
                    habit = true;
                    R(EdiSeverity.Warning, r, $"Locatore {w} mai visto per {r.Call}: di solito è {six[0].Loc} ({six[0].N} volte su {all}).", "wwl-habit");
                }
            }

            // locatore noto per quel nominativo
            if (wOk && !habit && o.KnownLocator?.Invoke(r.Call) is { Length: >= 4 } known && Locator.IsValid(known))
            {
                known = known.ToUpperInvariant();
                int n = Math.Min(known.Length, 6);
                if (!w[..Math.Min(n, w.Length)].Equals(known[..n], StringComparison.OrdinalIgnoreCase))
                {
                    bool sq = !w[..4].Equals(known[..4], StringComparison.OrdinalIgnoreCase);
                    var sev = IsPortable(r.Call) ? EdiSeverity.Info : sq ? EdiSeverity.Warning : EdiSeverity.Info;
                    R(sev, r, $"Locatore nel log {w}, nelle banche dati {known}{(sq ? " (quadrato diverso)" : "")}: possibile errore di copiatura.", "wwl-known");
                }
            }

            // dal log del programma: frequenza e locatore inviato
            if (q != null)
            {
                if (q.FreqKHz > 0)
                {
                    var fb = Band.FromKHz(q.FreqKHz);
                    if (fb == null) R(EdiSeverity.Error, r, $"Frequenza {q.FreqKHz:0.#} kHz fuori da ogni banda radioamatoriale.", "freq");
                    else if (!fb.Name.Equals(band, StringComparison.OrdinalIgnoreCase))
                        R(EdiSeverity.Error, r, $"Frequenza {q.FreqKHz:0.#} kHz della banda {EdiWriter.PBandName(fb.Name)}, ma il QSO è nel log dei {EdiWriter.PBandName(band)}.", "freq");
                }
                var sl = SentLocator(q);
                if (sl.Length > 0 && myOk && !sl.Equals(my, StringComparison.OrdinalIgnoreCase))
                    R(EdiSeverity.Error, r, $"Locatore inviato {sl} diverso da quello della stazione {my}: in Europa il locatore non si cambia durante il contest.", "mywwl");
            }

            if (counts) { valid++; sumPts += r.PointsValue ?? 0; }
        }

        // progressivi inviati: in ordine, senza doppioni né buchi
        if (sentNrs.Count > 0)
        {
            foreach (var g in sentNrs.GroupBy(x => x.Nr).Where(g => g.Count() > 1))
                foreach (var x in g.Skip(1)) R(EdiSeverity.Warning, x.R, $"Progressivo inviato {x.Nr:000} usato più volte.", "sentnr");
            var ordered = sentNrs.OrderBy(x => x.R.When).ThenBy(x => x.R.Index).ToList();
            for (int i = 1; i < ordered.Count; i++)
            {
                int d = ordered[i].Nr - ordered[i - 1].Nr;
                if (d < 0) R(EdiSeverity.Warning, ordered[i].R, $"Progressivo inviato {ordered[i].Nr:000} minore del precedente ({ordered[i - 1].Nr:000}).", "sentnr");
                else if (d > 1) R(EdiSeverity.Warning, ordered[i].R, $"Progressivo inviato salta da {ordered[i - 1].Nr:000} a {ordered[i].Nr:000} ({d - 1} mancanti): QSO cancellati o persi?", "sentnr");
            }
            if (ordered[0].Nr != 1) R(EdiSeverity.Info, ordered[0].R, $"Il primo progressivo inviato è {ordered[0].Nr:000} e non 001.", "sentnr");
        }

        // durata
        if (bc.StartUtc == null && o.DurationHours is double dh && first is DateTime f0 && last is DateTime l0 && (l0 - f0).TotalHours > dh + 0.01)
            H(EdiSeverity.Error, $"Fra il primo QSO ({f0:dd/MM HH:mm}) e l'ultimo ({l0:dd/MM HH:mm}) ci sono {(l0 - f0).TotalHours:0.#} ore, ma il contest ne dura {dh:0.#}: ci sono QSO di un'altra occasione?", "period");

        // totali dichiarati
        var cq = f.H("CQSOs").Split(';');
        if (cq.Length >= 1 && int.TryParse(cq[0], out var dq) && dq != valid) H(EdiSeverity.Error, $"CQSOs dichiara {dq} QSO, quelli validi sono {valid}.", "claimed");
        if (long.TryParse(f.H("CQSOP"), out var dp) && dp != sumPts) H(EdiSeverity.Error, $"CQSOP dichiara {dp} punti, la somma dei QSO è {sumPts}.", "claimed");
        var cw = f.H("CWWLs").Split(';');
        if (cw.Length >= 1 && int.TryParse(cw[0], out var dw) && dw != wwl4.Count && dw != f.Records.Count(r => r.NewWwl == "N")) H(EdiSeverity.Warning, $"CWWLs dichiara {dw} quadrati, nel log ce ne sono {wwl4.Count}.", "claimed");
        if (long.TryParse(f.H("CToSc"), out var tot))
        {
            int bm = cq.Length >= 2 && int.TryParse(cq[1], out var m) ? m : 1;
            long bon = new[] { "CWWLB", "CExcB", "CDXCB" }.Sum(k => long.TryParse(f.H(k), out var v) ? v : 0);
            long exp = sumPts * bm + bon;
            if (bc.ExpectedScore is long want) { if (tot != want) H(EdiSeverity.Warning, $"Punteggio dichiarato CToSc={tot}, secondo il regolamento è {want}.", "claimed"); }
            else if (tot != exp) H(EdiSeverity.Warning, $"Punteggio dichiarato CToSc={tot}, ricalcolato {exp} (punti {sumPts} × {bm} + bonus {bon}). Se il regolamento ha altri bonus va bene.", "claimed");
        }
        if (bc.ScoreNote.Length > 0) H(EdiSeverity.Info, bc.ScoreNote, "claimed");
        var codx = f.H("CODXC").Split(';');
        if (odx != null)
        {
            if (codx.Length < 3 || !int.TryParse(codx[2], out var dk)) H(EdiSeverity.Warning, $"ODX (CODXC) mancante: è {odx.Call} {odx.Wwl} {odxKm} km.", "odx");
            else if (Math.Abs(dk - odxKm) > 1)
                H(EdiSeverity.Warning, $"ODX dichiarato {codx[0]} {codx[1]} {dk} km, ricalcolato {odx.Call} {odx.Wwl} {odxKm} km.", "odx");
        }
        return res;
    }

    /// <summary>Riepilogo di una banda dal suo file EDI e dalle segnalazioni.</summary>
    public static EdiBandSummary Summarize(string band, string ediText, IEnumerable<EdiFinding> findings)
    {
        var f = EdiFile.Parse(ediText);
        var mine = findings.Where(x => x.Band.Equals(band, StringComparison.OrdinalIgnoreCase)).ToList();
        var odx = f.H("CODXC").Split(';');
        int.TryParse(odx.Length > 2 ? odx[2] : "", out var km);
        long.TryParse(f.H("CQSOP"), out var pts);
        long.TryParse(f.H("CToSc"), out var tot);
        return new EdiBandSummary(band, f.H("PBand"), f.Records.Count(r => !r.IsDupe && !r.IsError), f.Records.Count(r => r.IsDupe), pts, tot,
            odx.Length > 0 ? odx[0] : "", odx.Length > 1 ? odx[1] : "", km, f.H("PSect"),
            mine.Count(x => x.Severity == EdiSeverity.Error), mine.Count(x => x.Severity == EdiSeverity.Warning), f.Records.Count(r => r.IsError));
    }

    /// <summary>Rapporto in testo (da salvare accanto ai file EDI).</summary>
    public static string Report(string title, string category, IReadOnlyDictionary<string, string> files, IReadOnlyDictionary<string, string> fileNames, IReadOnlyList<EdiFinding> findings)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(title);
        sb.AppendLine($"Categoria: {category}");
        sb.AppendLine($"Controllo del {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
        sb.AppendLine();
        sb.AppendLine("Banda        File                      QSO  Doppi      Punti  Punteggio  ODX                          Sezione   Err. Avv.");
        foreach (var b in files.Keys.OrderBy(k => Band.FromName(k)?.LowKHz ?? double.MaxValue))
        {
            var s = Summarize(b, files[b], findings);
            var odx = s.OdxKm > 0 ? $"{s.OdxCall} {s.OdxWwl} {s.OdxKm} km" : "";
            sb.AppendLine($"{s.PBand,-12} {fileNames.GetValueOrDefault(b, ""),-25} {s.Qsos,4} {s.Dupes,6} {s.Points,10} {s.ClaimedScore,10}  {odx,-28} {s.Section,-9} {s.Errors,4} {s.Warnings,4}");
        }
        int bad = files.Keys.Sum(b => Summarize(b, files[b], findings).ErrorRows), xq = findings.Count(x => x.Rule == "xqso");
        if (bad > 0) sb.AppendLine($"Righe ERROR (0 punti, restano ora e numero inviato): {bad}, di cui {xq} segnate «Non contare» da te.");
        sb.AppendLine();
        int e = findings.Count(x => x.Severity == EdiSeverity.Error), w = findings.Count(x => x.Severity == EdiSeverity.Warning);
        sb.AppendLine(e == 0 && w == 0 ? "Nessun problema trovato." : $"{e} errori, {w} avvisi.");
        foreach (var g in findings.GroupBy(x => x.Band))
        {
            sb.AppendLine();
            sb.AppendLine(g.Key == "tutte" ? "== Tutte le bande" : $"== {EdiWriter.PBandName(g.Key)}");
            foreach (var x in g) sb.AppendLine(x.ToString());
        }
        return sb.ToString();
    }
}
