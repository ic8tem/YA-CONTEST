// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using System.Text.Json.Serialization;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>
/// Definizione di un contest, letta da un file JSON in data/contests.
/// Il motore punteggi (ScoringEngine) è generico: tutte le regole stanno qui.
/// </summary>
public sealed class ContestDefinition
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>Altro nome con cui è conosciuto (es. «A1 Contest» per il Marconi VHF): si vede e si cerca nell'elenco, ma nei log resta il nome ufficiale.</summary>
    public string AltName { get; set; } = "";
    [JsonIgnore] public string ListName => AltName.Length > 0 ? $"{Name} ({AltName})" : Name;
    public const string StationLogId = "STATION";
    /// <summary>Log di stazione: i QSO di ogni giorno, non un contest (niente doppi, numeri, Cabrillo e punteggio online).</summary>
    [JsonIgnore] public bool IsStationLog => Id == StationLogId;
    public string Cabrillo { get; set; } = "";
    public string Sponsor { get; set; } = "";
    public string RulesUrl { get; set; } = "";
    public string RulesVersion { get; set; } = "";
    /// <summary>Regola della data, testo libero per il calendario (es. "ultimo weekend completo di novembre").</summary>
    public string When { get; set; } = "";
    /// <summary>Perché il contest non si propone più (nessuna classifica da più di 3 anni); vuoto = si propone. La definizione resta:
    /// i log già fatti si aprono, si contano e si importano come prima.</summary>
    public string Retired { get; set; } = "";
    /// <summary>I contest da proporre per un log nuovo.</summary>
    public static List<ContestDefinition> Offered(IEnumerable<ContestDefinition> all) => all.Where(d => d.Retired.Length == 0).ToList();
    public List<string> Modes { get; set; } = new();
    public List<string> Bands { get; set; } = new();

    /// <summary>
    /// Il contest prevede questo modo? SSB vale per tutta la fonia (FM e AM comprese); DIGI per tutti i digitali, e così un
    /// elenco con RTTY se i punti parlano del gruppo «DIG» (QSO party: «digitale» è un modo solo); un QSO segnato solo DIGI va
    /// bene dove c'è un modo digitale qualsiasi. Senza elenco di modi, nel log di stazione e nei QSO generici vanno bene tutti.
    /// </summary>
    public bool AllowsMode(Mode m)
    {
        if (Modes.Count == 0 || IsStationLog || Id is "DX" or "DXPEDITION") return true;
        bool phone = m is Mode.SSB or Mode.FM or Mode.AM, digital = !phone && m != Mode.CW;
        foreach (var x in Modes)
            switch (x.ToUpperInvariant())
            {
                case "CW": if (m == Mode.CW) return true; break;
                case "SSB" or "PH" or "USB" or "LSB": if (phone) return true; break;
                case "FM" or "AM": if (x.Equals(m.ToString(), StringComparison.OrdinalIgnoreCase)) return true; break;
                case "RTTY" or "PSK" or "FT8" or "FT4" or "MSK144" or "JT6M" or "FSK441":
                    if (digital && (m == Mode.DIGI || x.Equals(m.ToString(), StringComparison.OrdinalIgnoreCase) || Points.Any(p => p.When.Mode?.Contains("DIG") == true))) return true;
                    break;
                default: if (digital) return true; break;
            }
        return false;
    }

    /// <summary>band | bandmode | bandExactMode (PSK e RTTY distinti) | mode | contest | none (mai doppi: log di stazione)</summary>
    public string Dupe { get; set; } = "band";
    /// <summary>Se impostato, la stessa stazione si può rilavorare in ogni periodo di tanti minuti dall'inizio dell'ora (AGB: 15).</summary>
    public int? DupePeriodMinutes { get; set; }
    /// <summary>Suffissi di stazione mobile che si possono ricollegare sulla stessa banda da un altro quadrato (FT4 Field Day: /M, /MM).</summary>
    public List<string> DupeGridSuffixes { get; set; } = new();
    /// <summary>Tipi di stazione usati nelle regole (es. "W/VE", "IT", "RU", "EU", "ISLAND").</summary>
    public Dictionary<string, StationType> StationTypes { get; set; } = new();
    /// <summary>Cosa invio io, per tipo della MIA stazione ("*" = tutti). Valori: rst, serial, powerW (RSGB: "1W5", "QRO"), cqzone, ituzone, locator, locator4, section, power, agcwclass (A/B/C dalla potenza), text:XYZ, iota, year, member, memberOpt (numero socio o niente), memberNm (numero socio o NM), name.</summary>
    public Dictionary<string, List<string>> Sent { get; set; } = new() { ["*"] = new() { "rst", "serial" } };
    /// <summary>Progressivo inviato da 001 su ogni banda (IARU R1 VHF/UHF/µW e quasi tutti i contest VHF a km) invece che unico per tutto il
    /// contest. Assente = come prima: per banda nei contest a distanza (<see cref="Distance"/>), unico negli altri.</summary>
    public bool? SerialPerBand { get; set; }
    /// <summary>Il progressivo riparte da 001 su ogni banda: <see cref="SerialPerBand"/> se scritto nella definizione, altrimenti sì nei contest a distanza.</summary>
    [JsonIgnore] public bool IsSerialPerBand => SerialPerBand ?? Distance != null;
    /// <summary>Come <see cref="IsSerialPerBand"/>, ma nella categoria scelta: CQ WPX, unico per il multi-single e da 001 su ogni banda
    /// per multi-two e multi-multi (<see cref="CategoryRule.SerialPerBand"/>).</summary>
    public bool IsSerialPerBandIn(string? cabrilloCategory) =>
        Rules?.Categories.Any(c => c.SerialPerBand != null) == true && RulesChecker.MatchCategory(this, cabrilloCategory ?? "")?.SerialPerBand is bool b ? b : IsSerialPerBand;
    /// <summary>Campi ricevuti, per tipo della stazione CORRISPONDENTE ("*" = tutti).</summary>
    public Dictionary<string, List<ExchangeField>> Rcvd { get; set; } = new();
    /// <summary>Regole dei punti: vale la prima che corrisponde.</summary>
    public List<PointRule> Points { get; set; } = new();
    /// <summary>Punti a distanza (VHF, Stew Perry): se presente sostituisce Points.</summary>
    public DistanceRule? Distance { get; set; }
    /// <summary>Fattori che moltiplicano i punti del singolo QSO (es. ×2 se l'altro è QRP).</summary>
    public List<FactorRule> PointFactors { get; set; } = new();
    /// <summary>Punti aggiunti a ogni QSO che corrisponde, dopo i fattori; valgono tutte le regole (9A DX: +2 tra le 23:00 e le 04:59 UTC).</summary>
    public List<PointRule> PointAdds { get; set; } = new();
    public List<MultRule> Mults { get; set; } = new();
    /// <summary>Bonus una tantum (es. IAC: primo QSO con un quadrato italiano).</summary>
    public List<BonusRule> Bonuses { get; set; } = new();
    /// <summary>pointsTimesMults | sumPoints | pointsPlusBonus (punti + bonus dei moltiplicatori) | qsoPlusQtcTimesMults | pointsTimesMultsTimesContinents
    /// | pointsTimesMultsPlusBonus (QSO party: punti × moltiplicatori × fattore di potenza + bonus dei moltiplicatori con BonusPoints, es. stazioni bonus con peso 0)</summary>
    /// <remarks>Anche: qsosTimesPointsTimesMults (Volta RTTY: QSO validi × somma dei punti × moltiplicatori);
    /// sumBandPointsTimesMults (AGCW QRP/QRP-Party: somma per banda di punti della banda × moltiplicatori della banda).</remarks>
    public string Score { get; set; } = "pointsTimesMults";
    /// <summary>Si somma ai moltiplicatori prima del calcolo (Field Day di Ferragosto: km × (referenze + 1)); di serie 0.</summary>
    public double MultOffset { get; set; }
    /// <summary>Limiti delle classi di potenza per <see cref="PowerScoreFactor"/>: QRP fino a QrpMaxW, LOW fino a LowPowerMaxW.</summary>
    public double QrpMaxW { get; set; } = 5;
    public double LowPowerMaxW { get; set; } = 100;
    /// <summary>Fattore finale in base alla mia potenza (Stew Perry): "LOW" → 1.5, "QRP" → 3.</summary>
    public Dictionary<string, double> PowerScoreFactor { get; set; } = new();
    public QtcRule? Qtc { get; set; }
    /// <summary>cabrillo | edi | adif</summary>
    public string LogFormat { get; set; } = "cabrillo";
    public string Notes { get; set; } = "";
    /// <summary>Vietate le banche dati di nominativi (Master.dta, SCP, call history): es. WRTC, regola 12.5.</summary>
    public bool NoCallDatabases { get; set; }
    /// <summary>Codici modo Cabrillo propri del contest (es. {"PSK":"PS"}).</summary>
    public Dictionary<string, string> CabrilloModes { get; set; } = new();
    /// <summary>Il Cabrillo ha in fondo a ogni riga QSO la colonna dei punti del QSO (Volta RTTY: "pts", 3 cifre).</summary>
    public bool CabrilloPoints { get; set; }
    /// <summary>Testata Cabrillo 2.0 (riga CATEGORY unica) e campi facoltativi mancanti lasciati vuoti, come chiede il CQ Bande Basse.</summary>
    public bool CabrilloV2 { get; set; }
    /// <summary>Paesi (prefisso cty principale) divisi in aree di chiamata per le sorgenti "callArea" e "dxccCallArea" (paese DXCC o area) e la relazione
    /// "sameCallArea"/"otherCallArea"; vuoto = elenco predefinito del motore (K, VE, VK, ZL, ZS, JA, BY, PY, UA9, UA0, UA).
    /// Volta RTTY: solo K, VE, VK, ZL, JA.</summary>
    public List<string> CallAreaCountries { get; set; } = new();
    /// <summary>L'area è la prima cifra dopo le lettere del prefisso e non l'ultima, 0 se non c'è (SAC: SM100A = SM1, 7S3A = SM3).</summary>
    public bool CallAreaFirstDigit { get; set; }
    /// <summary>Il resto del regolamento, oltre al punteggio: QSO non ammessi, tempi, categorie, segmenti, invio del log
    /// (docs/REGOLE-SCHEMA.md). Facoltativo: senza, il programma non fa questi controlli.</summary>
    public ContestRules? Rules { get; set; }
    /// <summary>Contest riservato alle stazioni di questi paesi (prefisso principale di cty.dat, es. ["ON"]): nella scelta del
    /// contest, se il mio nominativo è di un altro paese, il contest si vede in grigio con <see cref="EligibleLabel"/>
    /// (resta selezionabile). Vuoto = aperto a tutti.</summary>
    public List<string> EligibleCountries { get; set; } = new();
    /// <summary>Come <see cref="EligibleCountries"/> ma per continente (es. ["NA"]); vale se corrisponde l'uno o l'altro.</summary>
    public List<string> EligibleContinents { get; set; } = new();
    /// <summary>Motivo mostrato nella scelta del contest (es. «solo stazioni in Belgio»).</summary>
    public string EligibleLabel { get; set; } = "";

    /// <summary>
    /// Null se la stazione può partecipare al contest (o il contest è aperto a tutti, o il paese non è noto); altrimenti il
    /// motivo da mostrare («solo stazioni in Belgio»). <paramref name="myCountry"/>: prefisso principale di cty.dat
    /// (le entità solo-WAE valgono anche come il loro paese DXCC: IT9 → I).
    /// </summary>
    public string? NotEligibleReason(string? myCountry, string? myContinent)
    {
        if (EligibleCountries.Count == 0 && EligibleContinents.Count == 0) return null;
        if (string.IsNullOrWhiteSpace(myCountry)) return null;
        var c = myCountry.Trim();
        var dxcc = c switch { "IG9" or "IT9" => "I", "GM/s" => "GM", "JW/b" => "JW", "4U1V" => "OE", "TA1" => "TA", _ => c };
        bool ok = EligibleCountries.Any(x => x.Equals(c, StringComparison.OrdinalIgnoreCase) || x.Equals(dxcc, StringComparison.OrdinalIgnoreCase))
               || (!string.IsNullOrEmpty(myContinent) && EligibleContinents.Contains(myContinent.Trim(), StringComparer.OrdinalIgnoreCase));
        if (ok) return null;
        return EligibleLabel.Length > 0 ? EligibleLabel : "solo stazioni di " + string.Join(", ", EligibleCountries.Concat(EligibleContinents));
    }

    public List<string> SentFor(string myType) => Sent.TryGetValue(myType, out var l) ? l : Sent.GetValueOrDefault("*") ?? new();

    public List<ExchangeField> RcvdFor(IEnumerable<string> hisTypes)
    {
        foreach (var t in hisTypes) if (Rcvd.TryGetValue(t, out var l)) return l;
        return Rcvd.GetValueOrDefault("*") ?? new() { new ExchangeField { Id = "rst", Kind = "rst" }, new ExchangeField { Id = "nr", Kind = "serial" } };
    }

    static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static ContestDefinition FromJson(string json) => JsonSerializer.Deserialize<ContestDefinition>(json, Json) ?? throw new InvalidDataException("Definizione vuota");
    public string ToJson() => JsonSerializer.Serialize(this, Json);

    public static List<ContestDefinition> LoadFolder(string dir)
    {
        var list = new List<ContestDefinition>();
        if (!Directory.Exists(dir)) return list;
        foreach (var f in Directory.GetFiles(dir, "*.json").OrderBy(x => x))
        {
            try { list.Add(FromJson(File.ReadAllText(f))); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"{f}: {ex.Message}"); }
        }
        return list;
    }
}

/// <summary>Un tipo di stazione: vale se il paese (prefisso cty principale) o il continente corrispondono, o se un campo ricevuto rispetta un'espressione.</summary>
public sealed class StationType
{
    public List<string> Countries { get; set; } = new();
    public List<string> Continents { get; set; } = new();
    /// <summary>Campo ricevuto e regex che deve rispettare (solo per la stazione corrispondente).</summary>
    public string? Field { get; set; }
    public string? Regex { get; set; }
    /// <summary>Suffissi del nominativo (es. "/MM").</summary>
    public List<string> CallSuffixes { get; set; } = new();
    /// <summary>Espressione che il nominativo deve rispettare (CQ Bande Basse: stazioni IQ e IY).</summary>
    public string? CallRegex { get; set; }
    /// <summary>Stazione senza paese (CQ WW: marittime mobili «/MM» valgono solo come moltiplicatore di zona). Vale con
    /// <see cref="CallSuffixes"/>: nessun paese né moltiplicatore di paese, nessun continente da cty.dat; la zona viene solo
    /// dallo scambio ricevuto e il continente (per i punti) dalla zona CQ quando questa sta in un solo continente,
    /// altrimenti la stazione vale come altro continente.</summary>
    public bool NoCountry { get; set; }
    /// <summary>Solo per la MIA stazione: vale se la potenza impostata è &gt; PowerMinW e ≤ PowerMaxW
    /// (classi di potenza AGCW: QRP-Contest VLP/QRP/MP/QRO, Handtastenparty A/B/C, QRP/QRP-Party A/B).</summary>
    public double? PowerMinW { get; set; }
    public double? PowerMaxW { get; set; }
    /// <summary>Solo per la MIA stazione: vale se "Club e numero socio" rispetta l'espressione (AGCW YL-CW-Party: "Y" = YL, come nel CQMM).</summary>
    public string? MemberRegex { get; set; }
    /// <summary>Solo per la MIA stazione: vale se il mio stato (StationInfo.State, o Section se State è vuoto) è nell'elenco:
    /// QSO party, stazioni "in-state" (es. ["CA"]).</summary>
    public List<string> MyStates { get; set; } = new();
}

public sealed class ExchangeField
{
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
    /// <summary>rst | serial | cqzone | ituzone | locator | locator4 | section | state | province | asc | iota | power | year | text | number | qth | ref (referenza di POTA, SOTA, WWFF o castelli: <see cref="Activation"/>)</summary>
    public string Kind { get; set; } = "text";
    /// <summary>Nome di un elenco di valori ammessi (es. "it_prov", "asc", "arrl_sections").</summary>
    public string? List { get; set; }
    /// <summary>Un valore fuori da <see cref="List"/> non blocca la registrazione: resta com'è scritto, con un avviso nella riga
    /// e nei QSO da rivedere di File › Verifica del regolamento (UBA DX: sezione UBA non in elenco; SP DX RTTY: powiat).</summary>
    public bool ListWarnOnly { get; set; }
    public bool Optional { get; set; }
    /// <summary>Sigle che in questo contest sono lo stesso moltiplicatore: sigla scritta → sigla che conta (ARRL DX: NL → NF).
    /// Nel log resta quella scritta. Sta qui e non nell'elenco perché in altri contest le stesse sigle sono separate.</summary>
    public Dictionary<string, string>? Same { get; set; }
    /// <summary>Sigle che da certi nominativi possono voler dire due moltiplicatori: si chiede all'operatore (CQ 160, ARRL DX: «NL» da un VO2).
    /// Vince su <see cref="Same"/>, che resta per chi ha un programma più vecchio.</summary>
    public List<AskRule>? Ask { get; set; }
    /// <summary>Nel Cabrillo va la sigla dell'elenco ufficiale e non quella ricevuta, se il regolamento lo chiede (Sweepstakes, regola 4.5: «send and
    /// log the abbreviations in the ARRL Contest Multipliers List»): NT → TER. Nel log resta quella ricevuta.</summary>
    public bool CabrilloListCode { get; set; }
    /// <summary>Campo "ituzone" in cui le stazioni delle associazioni mandano la loro sigla invece della zona (IARU HF: DARC, AC, R1).</summary>
    public bool Hq { get; set; }

    /// <summary>Il valore ricevuto come conta per punti e moltiplicatori: sigle equivalenti riunite (<see cref="Same"/>), IOTA
    /// nella forma ufficiale, numeri tagliati sciolti in zone, anni e numeri («T5» = 05), zone senza lo zero davanti («08» = 8).</summary>
    public string Canonical(string? raw)
    {
        var v = (raw ?? "").Trim().ToUpperInvariant();
        if (v.Length == 0) return v;
        if (Same != null && Same.TryGetValue(v, out var same)) return same;
        switch (Kind)
        {
            case "iota": return ScoringEngine.NormIota(v);
            case "year": v = ScoringEngine.CutNumbers(v); return v.Length == 1 && char.IsDigit(v[0]) ? "0" + v : v;
            case "number": return v.Any(char.IsDigit) ? ScoringEngine.CutNumbers(v) : v;
            case "cqzone" or "ituzone":
                // una sigla HQ di sole lettere resta tale, anche se fatta solo di N, T, O e A
                return (!Hq || v.Any(char.IsDigit)) && int.TryParse(ScoringEngine.CutNumbers(v), out var z) ? z.ToString() : v;
            default: return v;
        }
    }
}

public sealed class Condition
{
    /// <summary>Tipo della mia stazione (prefisso "!" = non; "A|B" = oppure; "A&amp;!B" = e).</summary>
    public string? My { get; set; }
    /// <summary>Tipo della stazione corrispondente.</summary>
    public string? His { get; set; }
    /// <summary>sameCountry | sameContinent | otherContinent | sameCqZone | sameItuZone | naNa | sameIota | sameCommonwealthArea | any; prefisso "!" = non.</summary>
    public string? Rel { get; set; }
    public List<string>? Band { get; set; }
    public List<string>? Mode { get; set; }
    /// <summary>Fascia oraria UTC "HH:MM-HH:MM" (estremi inclusi al minuto, può scavalcare la mezzanotte: 9A DX "23:00-04:59").</summary>
    public string? Utc { get; set; }
}

public sealed class PointRule
{
    public Condition When { get; set; } = new();
    public int Points { get; set; }
    /// <summary>Punti presi dal valore numerico di un campo ricevuto (CQ-WE: gli «anni di servizio»); se assente o non numerico, Points.</summary>
    public string? FromField { get; set; }
    /// <summary>Tabella dei punti per zona CQ: riga = mia zona, colonna = zona del corrispondente (dallo scambio),
    /// entrambe da 1. Se presente sostituisce Points; zona fuori tabella = 0 punti (Volta RTTY).</summary>
    public List<List<int>>? CqZoneTable { get; set; }
}

public sealed class FactorRule
{
    public Condition When { get; set; } = new();
    public double Factor { get; set; } = 1;
}

public sealed class DistanceRule
{
    /// <summary>iaru (km da centri, 111,2 km/°, tronca +1) | stew (1 + 1 ogni StepKm, default 500, km tra quadrati a 4 car.) | locator4
    /// | km4 (km arrotondati tra i centri dei quadrati a 4 car., R 6378,16; FT4 Field Day)
    /// | makrothen (km troncati tra quadrati a 4 car., R 6378,16, × fattore banda troncato; stesso quadrato 100) | raem (coordinate scambiate)</summary>
    public string Method { get; set; } = "iaru";
    /// <summary>Fattore per banda (IAC ≥2,3 GHz, Contest Sezioni V-U-SHF).</summary>
    public Dictionary<string, double> BandFactor { get; set; } = new();
    /// <summary>Punti per un QSO nello stesso quadrato grande (MGM 50/70: 50).</summary>
    public int? SameSquarePoints { get; set; }
    /// <summary>Bande in cui il regolamento accetta da tutti un locatore di 4 caratteri (NAC: 50 e 70 MHz); vuoto = mai (ZRS). Null = la regola
    /// del VHF Handbook: a 50 MHz, da chi è fuori dalla Regione 1.</summary>
    public List<string>? Locator4Bands { get; set; }
    /// <summary>Metodo "stew": km per ogni punto oltre il primo (default 500; WW Digi 3000).</summary>
    public int? StepKm { get; set; }
    /// <summary>Contest Lazio (ARI Roma): km × il coefficiente più alto tra le due stazioni
    /// (Nord 1, Centro 2, Sud/Lazio/isole 4, estero 2).</summary>
    public bool ItalianAreaFactor { get; set; }
}

public sealed class MultRule
{
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
    /// <summary>cqzone | ituzone | dxcc | waeDxcc | waeCallArea | wpx | locator4 | continent | rcvd:&lt;campo&gt; | callArea | commonwealthArea | call
    /// | firstLetter:&lt;campo&gt; (prima lettera del campo ricevuto, cifre iniziali saltate: distretto DARC dal DOK nel WAG, "60CHILD" → C)</summary>
    public string Source { get; set; } = "dxcc";
    /// <summary>band | bandmode | mode | contest | bandperiod (banda e turno di <see cref="ContestDefinition.DupePeriodMinutes"/>)</summary>
    public string Per { get; set; } = "band";
    /// <summary>La finestra dei moltiplicatori mostra i modi fatti anche se il moltiplicatore vale una volta per banda (ARI DX).</summary>
    public bool ShowModes { get; set; }
    public Condition? When { get; set; }
    /// <summary>Peso del moltiplicatore per banda (WAE: 80→4, 40→3, altre→2). Chiave "*" = default.</summary>
    public Dictionary<string, double> BandWeight { get; set; } = new();
    /// <summary>Valori esclusi (es. "I", "IS" per gli italiani in ARI DX).</summary>
    public List<string> Exclude { get; set; } = new();
    /// <summary>Regex che il valore deve rispettare per contare (es. solo numeri per le zone IARU).</summary>
    public string? Regex { get; set; }
    /// <summary>Punti bonus per i primi BonusCount QSO con ciascun valore (per banda/modo/contest secondo Per);
    /// con Score "pointsPlusBonus" il punteggio è punti + bonus (RSGB 1.8 MHz: +5 per ogni distretto e DXCC; Commonwealth: +20 ai primi 3 QSO con ogni Call Area per banda).</summary>
    public int BonusPoints { get; set; }
    public int BonusCount { get; set; } = 1;
    /// <summary>Moltiplicatore extra (+1) per ogni valore lavorato su almeno tante bande diverse (Volta RTTY: 4).</summary>
    public int? ExtraAtBands { get; set; }
    /// <summary>Condizione dei QSO che contano per il moltiplicatore extra (Volta RTTY: "otherContinent").</summary>
    public Condition? ExtraWhen { get; set; }
}

public sealed class BonusRule
{
    public string Label { get; set; } = "";
    /// <summary>Come nei moltiplicatori: locator4, rcvd:campo...</summary>
    public string Source { get; set; } = "locator4";
    public Dictionary<string, int> Values { get; set; } = new();
    public Condition? When { get; set; }
}

public sealed class QtcRule
{
    public bool Enabled { get; set; } = true;
    public int MaxPerStation { get; set; } = 10;
    /// <summary>euFromDx (CW/SSB: solo i non europei li inviano agli europei) | anyOtherContinent (RTTY)</summary>
    public string Direction { get; set; } = "euFromDx";
}


/// <summary>Regolamento oltre al punteggio (docs/REGOLE-SCHEMA.md).</summary>
public sealed class ContestRules
{
    /// <summary>Regolamento da cui è stata compilata questa sezione (URL e versione/anno) e data della verifica.</summary>
    public string Source { get; set; } = "";
    /// <summary>QSO non ammessi (es. ARI DX: italiani con italiani). Il programma avvisa ma lascia registrare.</summary>
    public List<ForbiddenRule> Forbidden { get; set; } = new();
    /// <summary>Cluster, chat e skimmer ammessi a tutte le categorie (CQBBI): nessun avviso sulla categoria NON-ASSISTED.</summary>
    public bool AssistanceFree { get; set; }
    /// <summary>Modi in cui il regolamento vieta l'autospot ("*" = tutti, "CW", "SSB", "DIGI"): prima di mandarlo il programma chiede conferma.</summary>
    public List<string> SelfSpotForbidden { get; set; } = new();
    /// <summary>Avvisi all'operatore su QSO che restano validi (es. nominativo con /P dove serve la call area).</summary>
    public List<ForbiddenRule> Cautions { get; set; } = new();
    /// <summary>Durata del contest e limiti comuni a tutte le categorie (le categorie possono ridefinirli).</summary>
    public ContestTiming? Timing { get; set; }
    /// <summary>Ogni nominativo personale lo opera solo il titolare (IAC): in gruppo ogni operatore ha il suo log. Null = non lo dice.</summary>
    public OwnCallRule? OwnCalls { get; set; }
    /// <summary>Categorie ammesse con i loro limiti.</summary>
    public List<CategoryRule> Categories { get; set; } = new();
    /// <summary>Segmenti di banda: vietati, o ammessi per un modo (fuori = avviso).</summary>
    public List<BandSegment> Segments { get; set; } = new();
    /// <summary>Come e entro quando si manda il log.</summary>
    public LogSubmission? Submission { get; set; }
    /// <summary>Controlli sullo scambio ricevuto.</summary>
    public ExchangeChecks? Checks { get; set; }
}

public sealed class ForbiddenRule
{
    public Condition When { get; set; } = new();
    /// <summary>Spiegazione mostrata all'operatore (es. "QSO tra stazioni italiane non ammessi").</summary>
    public string Reason { get; set; } = "";
}

public sealed class ContestTiming
{
    /// <summary>Durata in ore dall'inizio alla fine (es. 48).</summary>
    public double? DurationHours { get; set; }
    /// <summary>Ore di attività al massimo (es. WPX single-op 36 su 48); null = tutte.</summary>
    public double? MaxOperatingHours { get; set; }
    /// <summary>Che cosa dice il regolamento dei QSO fatti oltre le ore ammesse: «first» = contano solo le prime ore, «block» = conta un blocco
    /// scelto dall'operatore (PODXS: il programma non lo calcola). Null = non è scritto, e il programma lo dice (<see cref="AllowedHours"/>).</summary>
    public string? OverHours { get; set; }
    /// <summary>Contest a tornate: orari diversi per banda o per stagione (<see cref="ContestRounds"/>). Vincono su DurationHours e StartTimeUtc.</summary>
    public List<ContestRound> Rounds { get; set; } = new();
    /// <summary>Pausa minima perché conti come «off-time» (es. 60 minuti); null = nessuna regola.</summary>
    public int? MinOffTimeMinutes { get; set; }
    /// <summary>Ora d'inizio UTC «HH:mm» (es. "00:00", "12:00"); null = dal testo di <c>when</c> o dal primo QSO.</summary>
    public string? StartTimeUtc { get; set; }
    /// <summary>Pause (off-time) al massimo, contando solo quelle fra il primo e l'ultimo QSO (ARRL RTTY Roundup: 2; il log checker
    /// prende le più lunghe e le altre contano come attività); null = nessun limite.</summary>
    public int? MaxOffPeriods { get; set; }
    /// <summary>Periodi di attività al massimo (VHF «6 ore»: 2 periodi separati da una pausa di almeno MinOffTimeMinutes); null = nessun limite.</summary>
    public int? MaxOperatingPeriods { get; set; }
    /// <summary>Ogni minuto del contest è attività o pausa (Stew Perry): anche i minuti prima del primo QSO e dopo l'ultimo
    /// contano come attività se il buco è più corto della pausa minima.</summary>
    public bool CalendarMinutes { get; set; }
    /// <summary>Bande con sessioni a tempo e pausa obbligatoria (CQ Bande Basse, 160 m: 10 minuti e 10 di pausa).</summary>
    public List<BandSession> BandSessions { get; set; } = new();
    /// <summary>Limiti da confermare sul regolamento ufficiale (mostrati come «provvisori»).</summary>
    public bool Provisional { get; set; }
    /// <summary>Spiegazione delle regole sui tempi (in italiano), mostrata nella finestra delle ore di attività.</summary>
    public string Notes { get; set; } = "";
}

public sealed class CategoryRule
{
    /// <summary>Identificativo breve (es. "SOAB-HP").</summary>
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
    /// <summary>Campi Cabrillo: CATEGORY-OPERATOR (SINGLE-OP, MULTI-OP, CHECKLOG), -TRANSMITTER (ONE, TWO, LIMITED, UNLIMITED, SWL),
    /// -POWER (HIGH, LOW, QRP), -ASSISTED (ASSISTED, NON-ASSISTED), -BAND (ALL, 160M…), -MODE (CW, SSB, RTTY, MIXED…), -OVERLAY.</summary>
    public string? Operator { get; set; }
    public string? Transmitter { get; set; }
    public string? Power { get; set; }
    public string? Assisted { get; set; }
    public string? Band { get; set; }
    /// <summary>Bande interne di una categoria che ne copre più d'una ma non tutte (Romagna «1296F»: 23cm, 13cm, 6cm).</summary>
    public List<string> Bands { get; set; } = new();
    /// <summary>Codice da scrivere in PSect per banda, dove non è l'identificativo (IAC 5IT: 2,3 GHz → 51IT, 5,7 GHz → 52IT…).</summary>
    public Dictionary<string, string> EdiSections { get; set; } = new();
    public string? Mode { get; set; }
    public string? Overlay { get; set; }
    /// <summary>CATEGORY-STATION (FIXED, PORTABLE…; più valori separati da «|») e CATEGORY-TIME (12-HOURS, 24-HOURS…).</summary>
    public string? Station { get; set; }
    public string? Time { get; set; }
    /// <summary>Contano solo le ore d'orologio UTC con più punti, al massimo tante, anche non di seguito (FT4 Field Day: 12 o 24).</summary>
    public int? BestClockHours { get; set; }
    /// <summary>Progressivi da 001 su ogni banda in questa categoria (CQ WPX M/2 e M/M); null = come dice il contest.</summary>
    public bool? SerialPerBand { get; set; }
    /// <summary>Potenza massima in watt (es. LOW 100, QRP 5).</summary>
    public double? PowerMaxW { get; set; }
    /// <summary>Limiti di tempo propri della categoria (sostituiscono quelli di Timing).</summary>
    public double? MaxOperatingHours { get; set; }
    /// <summary>QSO oltre le ore ammesse in questa categoria (vedi <see cref="ContestTiming.OverHours"/>).</summary>
    public string? OverHours { get; set; }
    /// <summary>Tipo di stazione (<c>stationTypes</c>, «!F» = tutti gli altri) a cui è riservata la categoria (Coupe du REF: i francesi e gli
    /// stranieri hanno le loro; UBA: i belgi); null = a tutti.</summary>
    public string? For { get; set; }
    public int? MinOffTimeMinutes { get; set; }
    /// <summary>Le ore ammesse sono di seguito dal primo QSO, pause comprese (Marconi 144 «6 ore»): niente si scala.</summary>
    public bool ConsecutiveHours { get; set; }
    /// <summary>Contano solo le prime ore dal primo QSO (con le pause ammesse), quelle dopo valgono 0: «band» = ogni banda ha le sue, «log» = le
    /// stesse per tutte. Null = la definizione non lo dice e si conta tutto.</summary>
    public string? CountFirstHours { get; set; }
    /// <summary>Regola dei 10 minuti (multi-single): una banda per almeno 10 minuti dal primo QSO su di essa.</summary>
    public bool TenMinuteRule { get; set; }
    /// <summary>La regola dei 10 minuti vale anche per il cambio di modo (IARU HF: «band and mode»).</summary>
    public bool TenMinuteIncludesMode { get; set; }
    /// <summary>Cambi di banda al massimo per ora d'orologio (es. 8); null = nessun limite.</summary>
    public int? MaxBandChangesPerHour { get; set; }
    /// <summary>Pause al massimo e periodi di attività al massimo propri della categoria (vedi <see cref="ContestTiming"/>).</summary>
    public int? MaxOffPeriods { get; set; }
    public int? MaxOperatingPeriods { get; set; }
    public string Notes { get; set; } = "";
}

public sealed class BandSegment
{
    public string Band { get; set; } = "";
    /// <summary>Modo a cui vale (CW, SSB, RTTY…); null = tutti.</summary>
    public string? Mode { get; set; }
    public double MinKHz { get; set; }
    public double MaxKHz { get; set; }
    /// <summary>Vero: in questo tratto il contest non si fa. Falso: per il modo indicato il contest si fa solo qui.</summary>
    public bool Forbidden { get; set; }
    public string Reason { get; set; } = "";
    /// <summary>A chi vale il segmento (es. solo Regione 1: {"my": "R1"} con il tipo R1 in stationTypes); null = a tutti.</summary>
    public Condition? When { get; set; }
}

public sealed class LogSubmission
{
    /// <summary>web | email | robot | other</summary>
    public string Method { get; set; } = "web";
    /// <summary>Indirizzo web o email.</summary>
    public string Address { get; set; } = "";
    /// <summary>Giorni dalla fine del contest entro cui mandare il log.</summary>
    public int? DeadlineDays { get; set; }
    /// <summary>Ora UTC «HH:mm» in cui scade l'ultimo giorno («entro le 23:59 del mercoledì»); assente = giorni esatti dalla fine.</summary>
    public string? DeadlineTimeUtc { get; set; }
    /// <summary>Ultimo giorno di caricamento su contest.ari.it (giorno d'inizio della gara → giorno, aaaa-MM-gg), se non è la scadenza del regolamento.</summary>
    public Dictionary<string, string> RobotDeadlines { get; set; } = new();
    /// <summary>Nome del file EDI voluto dal regolamento, con {call}, {section}, {code}, {month}, {yyyyMM}; assente = quello del programma.</summary>
    public string? FileName { get; set; }
    /// <summary>Valori di {code}: «sezione banda» o solo «banda» (Repubblica Ceca: «SO 2» → 01; Romagna: «1296F 13cm» → 2300F).</summary>
    public Dictionary<string, string> FileCodes { get; set; } = new();
    /// <summary>Sottocategorie da scrivere nelle note del file EDI, non in PSect (IAC: NEWBIE, PORTATILE): sono anche fra le categorie.</summary>
    public List<string> Remarks { get; set; } = new();
    /// <summary>Forma del codice di sezione in PClub (espressione regolare) e che cosa è, per chi lo deve scrivere.</summary>
    public string ClubPattern { get; set; } = "";
    public string ClubNote { get; set; } = "";
    /// <summary>cabrillo | edi | adif | other</summary>
    public string Format { get; set; } = "cabrillo";
    public string Notes { get; set; } = "";
}

public sealed class ExchangeChecks
{
    /// <summary>Il progressivo ricevuto da una stazione deve crescere (stesso nominativo, QSO successivi).</summary>
    public bool SerialIncreasing { get; set; }
    /// <summary>La zona ricevuta deve essere quella del nominativo secondo cty.dat (avviso, non errore: le eccezioni esistono).</summary>
    public bool ZoneMatchesCall { get; set; }
    /// <summary>
    /// Scambio misto (ARRL 10 m: W/VE/XE mandano stato o provincia, i DX un progressivo). Se arriva l'altro tipo (un DX che
    /// manda una sigla, un W/VE/XE che manda un numero) il QSO si accetta come scritto con un avviso che non blocca;
    /// un numero al posto dello stato non dà moltiplicatore (regex del moltiplicatore).
    /// </summary>
    public bool MixedExchange { get; set; }
    /// <summary>
    /// La sezione ARRL/RAC ricevuta deve tornare con l'area del nominativo (ARRL 160 m): se non torna il QSO si accetta
    /// come scritto, con un avviso che non blocca e la riga nei «QSO da rivedere».
    /// </summary>
    public bool SectionMatchesCall { get; set; }
}
