// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class BandScore
{
    public string Band { get; init; } = "";
    public string Mode { get; init; } = "ALL";
    public int Qsos { get; set; }
    public int Points { get; set; }
    public Dictionary<string, int> Mults { get; } = new();
}

public sealed class ScoreResult
{
    public int Qsos { get; set; }
    public int Dupes { get; set; }
    public int Qtcs { get; set; }
    public long Points { get; set; }
    /// <summary>Punti bonus dei moltiplicatori con BonusPoints (RSGB 1.8 MHz, Commonwealth).</summary>
    public long Bonus { get; set; }
    public double Mults { get; set; }
    public Dictionary<string, int> MultsById { get; } = new();
    public int Continents { get; set; }
    public long Score { get; set; }
    public List<BandScore> ByBand { get; } = new();
    public int OdxKm { get; set; }
    public string OdxCall { get; set; } = "";
    public string Formula { get; set; } = "";
    /// <summary>Calcolato aggiungendo QSO in coda al calcolo precedente (i QSO già in log non sono cambiati).</summary>
    public bool Incremental { get; set; }
    /// <summary>Numero del ricalcolo completo da cui deriva: due risultati con lo stesso numero vengono dallo stesso log,
    /// con al più QSO aggiunti in coda (la tabella del log può aggiungere solo le righe nuove).</summary>
    public long Generation { get; set; }
}

/// <summary>Esito della valutazione di un QSO non ancora registrato (riga di inserimento).</summary>
public sealed class Evaluation
{
    public bool IsDupe { get; set; }
    public int Points { get; set; }
    public List<string> NewMults { get; } = new();
    /// <summary>Quanto valgono i moltiplicatori nuovi su questa banda col peso del regolamento (WAE: ×4 sugli 80 m, ×3 sui 40, ×2
    /// sulle altre); uguale al numero di moltiplicatori nuovi nei contest senza pesi per banda.</summary>
    public double MultWeight { get; set; }
    public string Country { get; set; } = "";
    public string Continent { get; set; } = "";
    public int CqZone { get; set; }
    public int ItuZone { get; set; }
    public int? DistanceKm { get; set; }
    public int? Azimuth { get; set; }
    public List<string> HisTypes { get; } = new();
    /// <summary>Per ogni banda del contest: "dupe", "mult", "new", o "" se non lavorabile.</summary>
    public Dictionary<string, string> BandStatus { get; } = new();
    /// <summary>Avvisi del regolamento (QSO non ammesso, fuori segmento): il QSO si può registrare lo stesso.</summary>
    public List<string> RuleWarnings { get; } = new();
}

/// <summary>Motore punteggi generico guidato da ContestDefinition. Ricalcola sempre tutto il log: niente "rescore" manuale.</summary>
public sealed class ScoringEngine
{
    public ContestDefinition Def { get; }
    public StationInfo Me { get; }
    readonly CtyDat? _cty;
    readonly List<string> _myTypes;
    readonly bool[] _modeOk;   // per ogni Mode: il contest lo prevede

    public ScoringEngine(ContestDefinition def, StationInfo me, CtyDat? cty)
    {
        Def = def; Me = me; _cty = cty;
        _modeOk = Enum.GetValues<Mode>().Select(def.AllowsMode).ToArray();
        if (cty != null && !string.IsNullOrEmpty(me.Call))
        {
            var m = cty.Lookup(me.Call);
            if (m != null)
            {
                if (string.IsNullOrEmpty(me.Country)) me.Country = m.Entity.MainPrefix;
                if (string.IsNullOrEmpty(me.Continent)) me.Continent = m.Continent;
                if (me.CqZone == 0) me.CqZone = m.CqZone;
                if (me.ItuZone == 0) me.ItuZone = m.ItuZone;
            }
        }
        _myTypes = TypesOf(me.Call, me.Country, me.Continent, null, Array.Empty<string>());
        // tipi basati su un campo dello scambio: per la mia stazione valgono i miei dati (es. IOTA)
        foreach (var (name, t) in def.StationTypes)
            if (t.Field != null && !_myTypes.Contains(name))
            {
                var mine = t.Field.Contains("iota", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(me.IotaRef) ? NormIota(me.IotaRef) : null;
                if (!string.IsNullOrEmpty(mine) && (t.Regex == null || Rx(t.Regex).IsMatch(mine))) _myTypes.Add(name);
            }
        // tipi della mia stazione dati dalla potenza o da "Club e numero socio" (classi AGCW, YL)
        foreach (var (name, t) in def.StationTypes)
        {
            if (_myTypes.Contains(name)) continue;
            bool byPower = t.PowerMinW != null || t.PowerMaxW != null, byMember = t.MemberRegex != null;
            if (!byPower && !byMember) continue;
            bool ok = (!byPower || ((t.PowerMinW == null || me.PowerW > t.PowerMinW) && (t.PowerMaxW == null || me.PowerW <= t.PowerMaxW)))
                   && (!byMember || Rx(t.MemberRegex!).IsMatch(me.MemberNr ?? ""));
            if (ok) _myTypes.Add(name);
        }
        // QSO party: la mia stazione è "in-state" se il mio stato (o sezione) è tra quelli del tipo
        var myState = (me.State.Length > 0 ? me.State : me.Section).Trim();
        foreach (var (name, t) in def.StationTypes)
            if (t.MyStates.Count > 0 && myState.Length > 0 && !_myTypes.Contains(name) && t.MyStates.Contains(myState, StringComparer.OrdinalIgnoreCase)) _myTypes.Insert(0, name);   // in testa: il suo scambio prevale su quello W/VE
    }

    public IReadOnlyList<string> MyTypes => _myTypes;

    /// <summary>cty.dat usato dal motore (null se non caricato).</summary>
    public CtyDat? Cty => _cty;

    /// <summary>Un motore uguale e indipendente (stessa definizione, copia della stazione, stesso cty.dat): per calcoli a parte,
    /// come il punteggio di un overlay, senza toccare lo stato del calcolo incrementale di questo.</summary>
    public ScoringEngine Twin() => new(Def, Me.Copy(), _cty) { BestClockHours = BestClockHours, Hours = Hours, End = End, Group = Group };

    /// <summary>Il motore di un operatore solo, coi suoi dati: gli si dà il log con i suoi QSO (file EDI).</summary>
    public ScoringEngine Alone(StationInfo op) => new(Def, op, _cty) { BestClockHours = BestClockHours, Hours = Hours, End = End };

    OperatorGroup? _group;
    /// <summary>Operatori che usano ognuno il suo nominativo in questo log (<see cref="OwnCalls"/>): doppi, bonus, ore e punti sono di
    /// ciascuno, e il punteggio è quello di <see cref="Me"/>. Null = un log solo.</summary>
    public OperatorGroup? Group { get => _group; set { if (ReferenceEquals(value, _group)) return; _group = value; _state = null; } }

    /// <summary>Di chi è un QSO. Un nominativo solo valutato (spot, campo d'inserimento), senza operatore, è di chi opera adesso.</summary>
    public string OperatorOf(Qso q) => _group == null || q.Id == 0 && q.Operator.Length == 0 ? Me.Call : _group.Of(q);
    /// <summary>Il QSO è dell'operatore di adesso (sempre, dove il log è uno solo).</summary>
    public bool IsMine(Qso q) => _group == null || OperatorOf(q).Equals(Me.Call, StringComparison.OrdinalIgnoreCase);
    /// <summary>Il mio locatore in quel QSO.</summary>
    string MyLocator(Qso q) => _group == null || IsMine(q) ? Me.Locator : _group.LocatorOf(OperatorOf(q));

    ContestEnd? _end;
    /// <summary>Fine della gara, se è certa (<see cref="ContestEnd.For"/>): i QSO dopo valgono 0 e non occupano niente. Null = nessun limite.</summary>
    public ContestEnd? End { get => _end; set { if (ReferenceEquals(value, _end)) return; _end = value; _state = null; } }

    /// <summary>«dopo la fine della gara (14:00): 0 punti», o null.</summary>
    public string? LateWarning(Qso q) => _end?.EndedBefore(q.TimeUtc, q.Band) is { } e ? $"dopo la fine della gara ({e:HH:mm} UTC): 0 punti" : null;

    bool Ended(Qso q) => _end?.EndedBefore(q.TimeUtc, q.Band) != null;

    /// <summary>Contano solo le ore d'orologio UTC con più punti, al massimo tante (null = tutte): dipende dalla categoria,
    /// vedi <see cref="RulesChecker.BestClockHours"/>. Vale per i contest a somma di punti.</summary>
    public int? BestClockHours { get; set; }

    /// <summary>Categoria a ore: i QSO oltre quelle ammesse restano nel log e valgono 0 (null = contano tutti). Vedi <see cref="CountedHours.For"/>.</summary>
    public CountedHours? Hours { get; set; }

    List<string> TypesOf(string call, string country, string continent, IList<ExchangeField>? fields, string[] rcvd)
    {
        var res = new List<string>();
        foreach (var (name, t) in Def.StationTypes)
        {
            bool ok = false;
            if (t.Countries.Count > 0 && t.Countries.Contains(country, StringComparer.OrdinalIgnoreCase)) ok = true;
            if (t.Continents.Count > 0 && t.Continents.Contains(continent, StringComparer.OrdinalIgnoreCase)) ok = true;
            if (t.CallSuffixes.Count > 0 && t.CallSuffixes.Any(s => call.EndsWith(s, StringComparison.OrdinalIgnoreCase))) ok = true;
            if (t.CallRegex != null && Rx(t.CallRegex).IsMatch(call)) ok = true;
            if (t.Field != null && fields != null)
            {
                int i = fields.ToList().FindIndex(f => f.Id == t.Field);
                var v = i >= 0 && i < rcvd.Length ? fields[i].Canonical(rcvd[i]) : "";   // "EU5" scritto a mano = EU-005: è un'isola
                ok = ok || (t.Regex != null ? Rx(t.Regex).IsMatch(v) : v.Length > 0);
            }
            if (ok) res.Add(name);
        }
        return res;
    }

    sealed record Ctx(Qso Q, List<string> His, CtyMatch? Cty, IList<ExchangeField> Fields);

    /// <summary>Il nominativo è di un tipo di stazione senza paese (CQ WW: «/MM»): vale solo per la zona ricevuta.</summary>
    public bool IsZoneOnly(string call) =>
        !string.IsNullOrEmpty(call) && Def.StationTypes.Values.Any(t => t.NoCountry && t.CallSuffixes.Any(s => call.Trim().EndsWith(s, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Continente di una zona CQ che sta tutta in un continente (mare compreso); "" per le zone a cavallo di due
    /// continenti (20 Mediterraneo orientale e Mar Nero, 28 Indonesia e Malesia, 40 Artico) o sconosciute.</summary>
    public static string CqZoneContinent(int zone) => zone switch
    {
        >= 1 and <= 8 => "NA",
        >= 9 and <= 13 => "SA",
        >= 14 and <= 16 => "EU",
        >= 17 and <= 19 or >= 21 and <= 26 => "AS",
        27 or >= 29 and <= 32 => "OC",
        >= 33 and <= 39 => "AF",
        _ => "",
    };

    Ctx Prepare(Qso q)
    {
        bool zoneOnly = IsZoneOnly(q.Call);
        // stazione senza paese (/MM nel CQ WW): né paese né zona da cty.dat, che darebbero quelli del nominativo di casa
        var m = zoneOnly ? null : _cty?.Lookup(q.Call);
        q.Country = m?.Entity.MainPrefix ?? "";
        q.Continent = m?.Continent ?? "";
        q.CqZone = m?.CqZone ?? 0;
        q.ItuZone = m?.ItuZone ?? 0;
        // prima: tipi senza campi (per sapere quali campi aspettarsi), poi con i campi
        var pre = TypesOf(q.Call, q.Country, q.Continent, null, q.RcvdExch);
        var fields = Def.RcvdFor(pre);
        var his = TypesOf(q.Call, q.Country, q.Continent, fields, q.RcvdExch);
        fields = Def.RcvdFor(his);
        // zone dallo scambio, se presenti
        for (int i = 0; i < fields.Count && i < q.RcvdExch.Length; i++)
        {
            // una zona che non esiste (128) non vale come moltiplicatore e non diventa quella di cty.dat
            if (fields[i].Kind is not ("cqzone" or "ituzone") || !int.TryParse(fields[i].Canonical(q.RcvdExch[i]), out var z)) continue;
            if (fields[i].Kind == "cqzone") q.CqZone = z is >= 1 and <= 40 ? z : 0;
            else q.ItuZone = z is >= 1 and <= 90 ? z : 0;
        }
        if (zoneOnly) q.Continent = CqZoneContinent(q.CqZone);   // punti dal luogo: il continente della zona ricevuta
        return new Ctx(q, his, m, fields);
    }

    bool Match(Condition? c, Ctx x)
    {
        if (c == null) return true;
        if (c.My != null && !TypeMatch(c.My, _myTypes)) return false;
        if (c.His != null && !TypeMatch(c.His, x.His)) return false;
        if (c.Band != null && !c.Band.Contains(x.Q.Band, StringComparer.OrdinalIgnoreCase)) return false;
        if (c.Mode != null && !c.Mode.Contains(ModeGroup(x.Q.Mode), StringComparer.OrdinalIgnoreCase) && !c.Mode.Contains(x.Q.Mode.ToString(), StringComparer.OrdinalIgnoreCase)) return false;
        if (c.Rel != null && (c.Rel.StartsWith('!') ? Relation(c.Rel[1..], x) : !Relation(c.Rel, x))) return false;
        if (c.Utc != null && !InUtcRange(c.Utc, x.Q.TimeUtc)) return false;
        return true;
    }

    /// <summary>"HH:MM-HH:MM", estremi inclusi; se l'inizio è dopo la fine la fascia scavalca la mezzanotte.</summary>
    static bool InUtcRange(string spec, DateTime t)
    {
        var p = spec.Split('-');
        if (p.Length != 2 || !TimeSpan.TryParse(p[0], out var a) || !TimeSpan.TryParse(p[1], out var b)) return false;
        var m = new TimeSpan(t.Hour, t.Minute, 0);
        return a <= b ? m >= a && m <= b : m >= a || m <= b;
    }

    static bool TypeMatch(string spec, List<string> types)
    {
        // "A|B" = A oppure B; "A&!B" = A e non B (l'"e" lega più dell'"oppure")
        foreach (var alt in spec.Split('|'))
        {
            bool all = true;
            foreach (var part in alt.Split('&'))
            {
                var s = part.Trim();
                bool neg = s.StartsWith('!'); if (neg) s = s[1..];
                bool has = types.Contains(s, StringComparer.OrdinalIgnoreCase);
                if (neg ? has : !has) { all = false; break; }
            }
            if (all) return true;
        }
        return false;
    }

    bool Relation(string rel, Ctx x) => rel switch
    {
        "any" => true,
        "sameCountry" => x.Q.Country.Length > 0 && string.Equals(x.Q.Country, Me.Country, StringComparison.OrdinalIgnoreCase),
        "otherCountry" => !string.Equals(x.Q.Country, Me.Country, StringComparison.OrdinalIgnoreCase),
        "sameContinent" => string.Equals(x.Q.Continent, Me.Continent, StringComparison.OrdinalIgnoreCase) && !string.Equals(x.Q.Country, Me.Country, StringComparison.OrdinalIgnoreCase),
        "sameContinentAny" => string.Equals(x.Q.Continent, Me.Continent, StringComparison.OrdinalIgnoreCase),
        "otherContinent" => !string.Equals(x.Q.Continent, Me.Continent, StringComparison.OrdinalIgnoreCase),
        "sameCqZone" => x.Q.CqZone == Me.CqZone,
        "sameItuZone" => x.Q.ItuZone == Me.ItuZone,
        "sameItuZoneOtherContinent" => x.Q.ItuZone == Me.ItuZone && !string.Equals(x.Q.Continent, Me.Continent, StringComparison.OrdinalIgnoreCase),
        "sameContinentOtherItuZone" => x.Q.ItuZone != Me.ItuZone && string.Equals(x.Q.Continent, Me.Continent, StringComparison.OrdinalIgnoreCase),
        "otherContinentOtherItuZone" => x.Q.ItuZone != Me.ItuZone && !string.Equals(x.Q.Continent, Me.Continent, StringComparison.OrdinalIgnoreCase),
        "naNa" => Me.Continent == "NA" && x.Q.Continent == "NA" && !string.Equals(x.Q.Country, Me.Country, StringComparison.OrdinalIgnoreCase),
        "sameCommonwealthArea" => CommonwealthArea(x.Q.Call, x.Q.Country) is { Length: > 0 } a && a == CommonwealthArea(Me.Call, Me.Country),
        // stesso paese DXCC (entità WAE comprese nel paese DXCC) o, per i paesi divisi in aree, stessa area (Volta RTTY)
        "sameCallArea" => DxccFold(CallAreaOf(x.Q.Call, x.Q.Country)) is { Length: > 0 } ca && string.Equals(ca, DxccFold(CallAreaOf(Me.Call, Me.Country)), StringComparison.OrdinalIgnoreCase),
        "otherCallArea" => !Relation("sameCallArea", x),
        "sameIota" => Field(x, "iota") is { Length: > 0 } io && string.Equals(io, NormIota(Me.IotaRef), StringComparison.OrdinalIgnoreCase),
        _ => false,
    };

    internal static string ModeGroup(Mode m) => m switch
    {
        Mode.SSB or Mode.FM or Mode.AM => "PH",
        Mode.CW => "CW",
        _ => "DIG",
    };

    static string Field(Ctx x, string id)
    {
        for (int i = 0; i < x.Fields.Count; i++)
            if (x.Fields[i].Id == id || x.Fields[i].Kind == id)
                return i < x.Q.RcvdExch.Length ? Counted(x.Fields[i], x.Q, i) : "";
        return "";
    }

    /// <summary>Il valore che conta per punti e moltiplicatori; "" se la sigla va chiesta all'operatore e non ha ancora risposto.</summary>
    static string Counted(ExchangeField f, Qso q, int i) =>
        AskOf(f, q, i) is { } a ? a.Choices.FirstOrDefault(c => c.Code.Equals(q.RcvdAs, StringComparison.OrdinalIgnoreCase))?.Code ?? "" : f.Canonical(q.RcvdExch[i]);

    static AskRule? AskOf(ExchangeField f, Qso q, int i)
    {
        if (f.Ask == null || i >= q.RcvdExch.Length) return null;
        var v = (q.RcvdExch[i] ?? "").Trim();
        return f.Ask.FirstOrDefault(a => a.Value.Equals(v, StringComparison.OrdinalIgnoreCase) && Rx(a.Call).IsMatch(CtyDat.EffectiveCall(q.Call.Trim().ToUpperInvariant())));
    }

    /// <summary>La domanda da fare all'operatore su questo QSO (<see cref="ExchangeField.Ask"/>), con la risposta se c'è già; null = niente da chiedere.</summary>
    public CodeQuestion? QuestionFor(Qso q)
    {
        if (!Def.Rcvd.Values.Any(l => l.Any(f => f.Ask != null))) return null;
        var fs = FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < fs.Count; i++)
            if (AskOf(fs[i], q, i) is { } a)
                return new CodeQuestion(q.Call.Trim().ToUpperInvariant(), a, Counted(fs[i], q, i) is { Length: > 0 } code ? code : null);
        return null;
    }

    /// <summary>Riferimento IOTA nella forma ufficiale "EU-031": "EU031", "eu 31" e simili sono lo stesso
    /// riferimento (stesso moltiplicatore, stessa isola per i punti).</summary>
    public static string NormIota(string? s)
    {
        var m = Regex.Match((s ?? "").Trim(), @"^([A-Za-z]{2})[\s\-]*([0-9]{1,3})$");
        return m.Success ? m.Groups[1].Value.ToUpperInvariant() + "-" + m.Groups[2].Value.PadLeft(3, '0') : (s ?? "").Trim().ToUpperInvariant();
    }

    /// <summary>Anello di quadrati fra due locatori: max(differenza di quadrati in longitudine, in latitudine) + 1.</summary>
    public static int SquareRing(string a, string b)
    {
        static (int X, int Y) Sq(string l) { l = l.ToUpperInvariant(); return ((l[0] - 'A') * 10 + (l[2] - '0'), (l[1] - 'A') * 10 + (l[3] - '0')); }
        var (ax, ay) = Sq(a); var (bx, by) = Sq(b);
        int dx = Math.Abs(ax - bx); dx = Math.Min(dx, 180 - dx);   // giro del mondo in longitudine
        return Math.Max(dx, Math.Abs(ay - by)) + 1;
    }

    /// <summary>Locatore come si scambia e come sta nell'EDI: al più 6 caratteri. Con 8 i km partirebbero da un altro punto.</summary>
    static string Six(string loc) => loc.Length > 6 ? loc[..6] : loc;

    /// <summary>Km dei contest ARI: raggio 6378,137 km, arrotondati, minimo 1, dai centri dei locatori di 6 caratteri.</summary>
    public static int AriKm(string my, string his) => Math.Max(1, (int)Math.Round(Locator.Km(Six(my), Six(his)) / 111.2 * (6378.137 * Math.PI / 180), MidpointRounding.AwayFromZero));

    int BasePoints(Ctx x)
    {
        if (Def.Distance?.Method == "raem") return RaemPoints(x);
        if (Def.Distance != null)
        {
            var loc = Field(x, "locator");
            if (loc.Length == 0) loc = Field(x, "locator4");
            loc = IaruLocator(loc, x.Q.Band);
            var here = MyLocator(x.Q);
            if (!Locator.IsValid(loc) || !Locator.IsValid(here)) return 0;
            x.Q.DistanceKm = Locator.IaruKm(here, loc);
            double pts;
            switch (Def.Distance.Method)
            {
                case "stew":
                    var km4 = Locator.Km(here[..4], loc[..4]);
                    pts = 1 + Math.Floor(km4 / (Def.Distance.StepKm ?? 500)); break;   // WW Digi: StepKm 3000
                case "km4":
                    if (loc[..4].Equals(here[..4], StringComparison.OrdinalIgnoreCase)) { x.Q.DistanceKm = 0; return Def.Distance.SameSquarePoints ?? 0; }
                    x.Q.DistanceKm = (int)Math.Round(Locator.Km(here[..4], loc[..4]) / 111.2 * (6378.16 * Math.PI / 180), MidpointRounding.AwayFromZero);
                    return x.Q.DistanceKm;
                case "makrothen":
                    // Makrothen RTTY: km tra i centri dei quadrati a 4 caratteri (sfera di raggio 6378,16 km) troncati,
                    // × fattore di banda e di nuovo troncati; stesso quadrato 100 punti senza fattore
                    if (loc[..4].Equals(here[..4], StringComparison.OrdinalIgnoreCase)) { x.Q.DistanceKm = 0; return Def.Distance.SameSquarePoints ?? 100; }
                    x.Q.DistanceKm = (int)Math.Floor(Locator.Km(here[..4], loc[..4]) / 111.2 * (6378.16 * Math.PI / 180));
                    return (int)Math.Floor(x.Q.DistanceKm * Def.Distance.BandFactor.GetValueOrDefault(x.Q.Band, 1.0) + 1e-9);
                case "locator4":
                    pts = Def.Distance.SameSquarePoints is int sp && loc[..4] == here[..4] ? sp : Locator.IaruKm(here[..4] + "MM", loc[..4] + "MM");
                    break;
                case "ari":
                    // come QARTest nei contest ARI (IAC, Lazio...): raggio 6378,137 km, arrotondato, minimo 1.
                    // Verificato su 162 QSO di 4 log EDI: coincide su tutti.
                    x.Q.DistanceKm = AriKm(here, loc);
                    pts = x.Q.DistanceKm; break;
                case "squareRing":
                    // Contest Lombardia: anelli di quadrati (locatore a 4 caratteri) attorno al proprio: 1 punto nello stesso
                    // quadrato, 2 negli 8 vicini, 3 nell'anello dopo e così via
                    pts = SquareRing(here, loc); break;
                case "arrl":
                    // ARRL 222 MHz e Up / 10 GHz e Up: km tra i centri dei locatori arrotondati, stesso locatore = 1 km
                    // (verificato sull'esempio del regolamento 222 MHz: 147, 5, 346, 347, 1 km)
                    x.Q.DistanceKm = Math.Max(1, (int)Math.Round(Locator.Km(Six(here), Six(loc)), MidpointRounding.AwayFromZero));
                    pts = x.Q.DistanceKm; break;
                case "arrlDigi":
                    // ARRL International Digital: 1 punto + 1 ogni 500 km (per eccesso, minimo 1) tra i centri dei quadrati a 4 car.
                    pts = 1 + Math.Max(1, Math.Ceiling(Locator.Km(here[..4], loc[..4]) / 500)); break;
                default: pts = x.Q.DistanceKm; break;
            }
            if (Def.Distance.BandFactor.TryGetValue(x.Q.Band, out var bf)) pts *= bf;
            if (Def.Distance.ItalianAreaFactor)
                pts *= Math.Max(AreaFactor(Me.Call, Me.Province), AreaFactor(x.Q.Call, Field(x, "province")));
            return (int)Math.Round(pts);
        }
        foreach (var r in Def.Points)
            if (Match(r.When, x))
            {
                if (r.FromField != null && int.TryParse(Field(x, r.FromField), out var fv)) return Math.Max(0, fv);
                return r.CqZoneTable != null ? TablePoints(r.CqZoneTable, Me.CqZone, x.Q.CqZone) : r.Points;
            }
        return 0;
    }

    // cache propria delle espressioni delle definizioni: quella di .NET tiene solo 15 voci e una definizione
    // come il 7QP (259 contee + 9 tipi di stazione) la svuota a ogni QSO, ricompilando tutto
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Regex> RxCache = new();
    static Regex Rx(string pattern) => RxCache.GetOrAdd(pattern, p => new Regex(p, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));

    static readonly Regex RaemRx = new(@"^\s*(\d{1,2})\s*([NS])\s*(\d{1,3})\s*([OEW])\s*$", RegexOptions.IgnoreCase);

    /// <summary>Coordinate RAEM "57N85O" (O/E = est, W = ovest) in gradi con segno; null se non valide.</summary>
    public static (int Lat, int Lon)? ParseRaemCoords(string s)
    {
        var m = RaemRx.Match(s ?? "");
        if (!m.Success) return null;
        int la = int.Parse(m.Groups[1].Value), lo = int.Parse(m.Groups[3].Value);
        return (char.ToUpperInvariant(m.Groups[2].Value[0]) == 'S' ? -la : la, char.ToUpperInvariant(m.Groups[4].Value[0]) == 'W' ? -lo : lo);
    }

    /// <summary>Le mie coordinate RAEM dal centro del locatore, arrotondate al grado (es. JN70DS → "41N14O").</summary>
    string RaemCoords()
    {
        if (!Locator.IsValid(Me.Locator)) return "";
        var (lon, lat) = Locator.Center(Me.Locator);
        int la = (int)Math.Round(lat, MidpointRounding.AwayFromZero), lo = (int)Math.Round(lon, MidpointRounding.AwayFromZero);
        return $"{Math.Abs(la)}{(la < 0 ? "S" : "N")}{Math.Abs(lo)}{(lo < 0 ? "W" : "O")}";
    }

    /// <summary>RAEM: 50 punti + 1 per grado di differenza di latitudine e di longitudine tra le coordinate scambiate,
    /// +100 se il corrispondente passa una latitudine ≥ 66° (circolo polare). La stazione RAEM (+300) va in PointAdds.</summary>
    int RaemPoints(Ctx x)
    {
        var his = ParseRaemCoords(Field(x, "coords"));
        var mine = ParseRaemCoords(RaemCoords());
        if (his is not { } h || mine is not { } m) return 50;
        int dlon = Math.Abs(h.Lon - m.Lon); if (dlon > 180) dlon = 360 - dlon;
        return 50 + Math.Abs(h.Lat - m.Lat) + dlon + (Math.Abs(h.Lat) >= 66 ? 100 : 0);
    }

    /// <summary>Punti dalla tabella per zona CQ (riga = mia zona, colonna = sua, da 1); fuori tabella 0.</summary>
    static int TablePoints(List<List<int>> t, int myZone, int hisZone) =>
        myZone >= 1 && myZone <= t.Count && hisZone >= 1 && hisZone <= t[myZone - 1].Count ? t[myZone - 1][hisZone - 1] : 0;

    static readonly HashSet<string> Umbria = new(StringComparer.OrdinalIgnoreCase) { "PG", "TR" };

    /// <summary>Coefficiente di zona del Contest Lazio: I1-IX1-I2-I3-IN3-IV3-I4 = 1; I5-I6-IØ Umbria = 2;
    /// I7-I8-IT9-ISØ-IØ Lazio = 4; estero = 2. Con /n conta l'area indicata.</summary>
    double AreaFactor(string call, string province)
    {
        var c = (call ?? "").ToUpperInvariant();
        var m = _cty?.Lookup(c);
        var pfx = m?.Entity.MainPrefix ?? "";
        if (pfx is not ("I" or "IS" or "IT9" or "IG9")) return 2;
        if (pfx is "IS" or "IT9" or "IG9") return 4;
        char d = default;
        foreach (var part in c.Split('/').Skip(1)) if (part.Length == 1 && char.IsDigit(part[0])) d = part[0];
        if (d == default) d = CtyDat.EffectiveCall(c).FirstOrDefault(char.IsDigit);
        return d switch
        {
            '1' or '2' or '3' or '4' => 1,
            '5' or '6' => 2,
            '7' or '8' or '9' => 4,
            '0' => Umbria.Contains(province ?? "") ? 2 : 4,
            _ => 2,
        };
    }

    /// <summary>Moltiplicatori del QSO. Per un QSO già fatto (<paramref name="logged"/>) la zona che fa parte dello scambio deve
    /// essere stata ricevuta: senza, quella di cty.dat dà i punti ma non il moltiplicatore. Per gli spot resta una previsione.</summary>
    IEnumerable<(MultRule Rule, string Value)> MultValues(Ctx x, bool logged = false)
    {
        foreach (var r in Def.Mults)
        {
            if (!Match(r.When, x)) continue;
            if (logged && r.Source is "cqzone" or "ituzone" && ZoneMissing(x, r.Source)) continue;
            var v = MultValue(r.Source, x);
            if (string.IsNullOrEmpty(v)) continue;
            if (r.Exclude.Contains(v, StringComparer.OrdinalIgnoreCase)) continue;
            if (r.Regex != null && !Rx(r.Regex).IsMatch(v)) continue;
            yield return (r, v);
        }
    }

    /// <summary>Lo scambio prevede questa zona ma nel QSO manca o non è un numero (se non fa parte dello scambio: false, si usa cty.dat).</summary>
    static bool ZoneMissing(Ctx x, string kind)
    {
        bool asked = false;
        for (int i = 0; i < x.Fields.Count; i++)
        {
            if (x.Fields[i].Kind != kind) continue;
            if (i < x.Q.RcvdExch.Length && int.TryParse(x.Fields[i].Canonical(x.Q.RcvdExch[i]), out _)) return false;
            asked = true;
        }
        return asked;
    }

    string MultValue(string source, Ctx x)
    {
        if (source.StartsWith("rcvd:")) return Field(x, source[5..]);
        if (source.StartsWith("firstLetter:")) { var f = Field(x, source[12..]); var c = f.FirstOrDefault(ch => ch is >= 'A' and <= 'Z'); return c == default ? "" : c.ToString(); }
        switch (source)
        {
            case "cqzone": return x.Q.CqZone > 0 ? x.Q.CqZone.ToString() : "";
            case "ituzone": return x.Q.ItuZone > 0 ? x.Q.ItuZone.ToString() : "";
            case "dxcc": return x.Cty?.Entity.IsWaeOnly == true ? DxccOfWae(x) : x.Q.Country;
            case "waeDxcc": return x.Q.Country;   // include le entità WAE (*IG9, *4U1V, ...)
            case "continent": return x.Q.Continent;
            case "wpx": return Wpx.Prefix(x.Q.Call);
            case "call": return CtyDat.EffectiveCall(x.Q.Call).ToUpperInvariant();   // ogni stazione è un moltiplicatore (es. INORC)
            case "digitLetter": return DigitLetter(x.Q.Call);   // HSKC: ultima cifra del prefisso + prima lettera del suffisso
            case "locator2":   // campo del locatore (WW Digi: "JN70" → "JN")
                var l2 = Field(x, "locator"); if (l2.Length == 0) l2 = Field(x, "locator4");
                return l2.Length >= 4 && Locator.IsValid(l2[..4]) ? l2[..2].ToUpperInvariant() : "";
            case "locator4":
                var l = Field(x, "locator"); if (l.Length == 0) l = Field(x, "locator4");
                return l.Length >= 4 && Locator.IsValid(l[..4]) ? l[..4] : "";
            case "callArea":
            case "waeCallArea":
                return CallArea(x);
            case "dxccCallArea": return DxccFold(CallArea(x));   // paese DXCC, o area per i paesi divisi in aree (Volta RTTY)
            case "commonwealthArea": return CommonwealthArea(x.Q.Call, x.Q.Country);
            default: return "";
        }
    }

    /// <summary>Moltiplicatore dell'Hungarian Straight Key Contest: ultima cifra del prefisso + lettera che la segue
    /// (HA5ABC → 5A, HG2007PAX → 7P, HA/DJ7EJ/M → 7E); senza suffisso le ultime due lettere/cifre (HL22 → 22, TM380 → 80, TX9 → X9).</summary>
    public static string DigitLetter(string call)
    {
        var c = (call ?? "").ToUpperInvariant().Split('/').OrderByDescending(p => p.Length).FirstOrDefault() ?? "";
        int i = c.LastIndexOfAny("0123456789".ToCharArray());
        if (i < 0 || c.Length < 2) return "";
        return i < c.Length - 1 ? c.Substring(i, 2) : c[^2..];
    }

    /// <summary>Entità solo-WAE ricondotte al paese DXCC (IT9 → I, GM/s → GM...); gli altri valori restano come sono.</summary>
    static string DxccFold(string p) => p switch { "IG9" => "I", "IT9" => "I", "GM/s" => "GM", "JW/b" => "JW", "4U1V" => "OE", "TA1" => "TA", _ => p };

    string DxccOfWae(Ctx x)
    {
        // per il DXCC un'entità solo-WAE (es. *IG9) appartiene al paese DXCC "padre": ripieghiamo sul prefisso senza asterisco
        // cty.dat elenca IG9 come entità WAE; il DXCC è I. Senza tabella padre/figlio usiamo il primo carattere utile.
        var p = x.Cty?.Entity.MainPrefix ?? x.Q.Country;
        return p switch { "IG9" => "I", "IT9" => "I", "GM/s" => "GM", "JW/b" => "JW", "4U1V" => "OE", "TA1" => "TA", _ => p };
    }

    static readonly HashSet<string> AreaCountries = new(StringComparer.OrdinalIgnoreCase) { "K", "VE", "VK", "ZL", "ZS", "JA", "BY", "PY", "UA9", "UA0", "UA" };

    string CallArea(Ctx x) => CallAreaOf(x.Q.Call, x.Q.Country);

    /// <summary>Area di chiamata (es. "K5", "JA2", "VE3") per i paesi divisi in aree (Def.CallAreaCountries o elenco
    /// predefinito); per gli altri il paese stesso.</summary>
    string CallAreaOf(string fullCall, string country)
    {
        var c = country ?? "";
        if (Def.CallAreaCountries.Count > 0 ? !Def.CallAreaCountries.Contains(c, StringComparer.OrdinalIgnoreCase) : !AreaCountries.Contains(c)) return c;
        fullCall ??= "";
        // area = ultima cifra del prefisso WPX (JARL e Volta): 7K1ABC → 1, 8J20XYZ → 0, JA1RL/3 → 3;
        // un prefisso senza cifra davanti (VK/JA1YRL) vale 0 come nel WPX: VK0
        var parts = fullCall.Split('/');
        foreach (var p in parts.Skip(1)) if (p.Length == 1 && char.IsDigit(p[0])) return c + p;
        var wpx = Geo.Wpx.Prefix(fullCall);
        if (Def.CallAreaFirstDigit)
        {
            // la cifra iniziale di 7S, 8S, 5P fa parte della sigla del paese, non è l'area
            int i = 0;
            while (i < wpx.Length && char.IsDigit(wpx[i])) i++;
            while (i < wpx.Length && !char.IsDigit(wpx[i])) i++;
            return c + (i < wpx.Length ? wpx[i] : '0');
        }
        var d = wpx.LastOrDefault(char.IsDigit);
        if (d == default) d = CtyDat.EffectiveCall(fullCall).FirstOrDefault(char.IsDigit);
        return d == default ? c : c + d;
    }

    /// <summary>Commonwealth Call Area (elenco RSGB http://www.rsgbcc.org/hf/information/codes.shtml): di norma l'entità DXCC;
    /// Canada, Australia, Nuova Zelanda e Sudafrica divisi per cifra (VE1–VE9, VO1, VO2, VY0–VY2, VK1–VK8, ZL1–ZL4, ZL0, ZL6, ZS1–ZS6, ZS0).</summary>
    public static string CommonwealthArea(string call, string country)
    {
        if (string.IsNullOrEmpty(country)) return "";
        if (country == "GM/s") return "GM";
        if (country is not ("VE" or "VK" or "ZL" or "ZS")) return country;
        var c = (call ?? "").ToUpperInvariant();
        var eff = CtyDat.EffectiveCall(c);
        char d = default;
        foreach (var part in c.Split('/').Skip(1)) if (part.Length == 1 && char.IsDigit(part[0])) d = part[0];
        int i = eff.IndexOfAny("0123456789".ToCharArray());
        if (d == default) { if (i < 0) return country; d = eff[i]; }
        if (country == "VE")
        {
            var letters = i > 0 ? eff[..i] : "";
            if (letters is "VO" && d is '1' or '2') return "VO" + d;
            if (letters is "VY" && d is '0' or '1' or '2') return "VY" + d;
            return "VE" + d;
        }
        return country + d;
    }

    string? _ownRefs;
    /// <summary>Log «Attivazione»: le mie referenze di adesso. Cambiando parco la stessa stazione non è più un doppio.</summary>
    public string? OwnRefs { get => _ownRefs; set { if (value == _ownRefs) return; _ownRefs = value; _state = null; } }

    /// <summary>Chiave dei doppi; con DupePeriodMinutes la stessa stazione torna lavorabile in ogni periodo (AGB: 15 minuti).</summary>
    string DupeKey(Qso q) => DupeKeyBase(q) + RoverGrid(q) + (Activation.Is(Def) ? "|" + (q.MyRefs ?? OwnRefs) : "") + (Def.DupePeriodMinutes is int pm && pm > 0 ? $"|{(long)(q.TimeUtc - DateTime.UnixEpoch).TotalMinutes / pm}" : "");

    /// <summary>Turno di DupePeriodMinutes in cui cade l'ora (0 se il contest non ha turni).</summary>
    static long PeriodOf(ContestDefinition def, DateTime utc) => def.DupePeriodMinutes is int pm && pm > 0 ? (long)(utc - DateTime.UnixEpoch).TotalMinutes / pm : 0;

    /// <summary>cty.dat non conosce il nominativo (e il regolamento non prevede stazioni senza paese, come le /MM del CQ WW).</summary>
    public bool IsUnknownCountry(string call) => _cty != null && call.Trim().Length >= 3 && !IsZoneOnly(call) && _cty.Lookup(call) == null;

    /// <summary>
    /// L'ultimo QSO con la stessa stazione scritta con o senza /P, /QRP, /M, /A (<see cref="CallVariants"/>) che, se il nominativo
    /// fosse uguale, farebbe di questo un doppio: stessa banda, e stesso modo dove conta. Solo un avviso, i nominativi restano due
    /// stazioni. Si chiede per il nominativo nella riga, non per gli spot: basta scorrere il log.
    /// </summary>
    public Qso? WorkedVariant(Qso candidate, IReadOnlyList<Qso> log)
    {
        var b = CallVariants.Base(candidate.Call);
        if (b.Length < 3 || Def.Dupe == "none") return null;   // log di stazione: niente doppi, niente avviso
        for (int i = log.Count - 1; i >= 0; i--)
        {
            var q = log[i];
            if (!q.Call.StartsWith(b, StringComparison.OrdinalIgnoreCase) || !CallVariants.AreVariants(q.Call, candidate.Call) || !Scored(q) || !IsMine(q)) continue;
            var probe = new Qso { Id = candidate.Id, Call = q.Call, Band = candidate.Band, Mode = candidate.Mode, TimeUtc = candidate.TimeUtc, RcvdExch = q.RcvdExch };
            if (DupeKey(probe).Equals(DupeKey(q), StringComparison.OrdinalIgnoreCase)) return q;
        }
        return null;
    }

    static readonly System.Text.RegularExpressions.Regex Grid4Rx = new(@"^[A-R]{2}[0-9]{2}", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    /// <summary>Rover (/R): da un quadrato nuovo è un QSO nuovo (ARRL VHF, CQ VHF), il quadrato entra nella chiave dei doppi.</summary>
    string RoverGrid(Qso q)
    {
        if (!q.Call.EndsWith("/R", StringComparison.OrdinalIgnoreCase) && !Def.DupeGridSuffixes.Any(s => q.Call.EndsWith(s, StringComparison.OrdinalIgnoreCase))) return "";
        foreach (var v in q.RcvdExch) if (v != null && Grid4Rx.IsMatch(v)) return "|" + v[..4].ToUpperInvariant();
        return "";
    }

    string DupeKeyBase(Qso q) => Def.Dupe switch
    {
        "bandExactMode" => $"{q.Call}|{q.Band}|{q.Mode}",   // PSK63 e RTTY distinti (RSGB AFS/80m CC Data)
        "bandmode" => $"{q.Call}|{q.Band}|{ModeGroup(q.Mode)}",
        "mode" => $"{q.Call}|{ModeGroup(q.Mode)}",
        "contest" => q.Call,
        "none" => $"#{q.Id}|{q.TimeUtc.Ticks}",   // log di stazione: ogni QSO è buono
        _ => $"{q.Call}|{q.Band}",
    };

    string MultKey(MultRule r, Qso q, string v) => r.Per switch
    {
        "bandmode" => $"{r.Id}|{q.Band}|{ModeGroup(q.Mode)}|{v}",
        "mode" => $"{r.Id}|{ModeGroup(q.Mode)}|{v}",
        "contest" => $"{r.Id}|{v}",
        "bandperiod" => $"{r.Id}|{q.Band}|{v}|{PeriodOf(Def, q.TimeUtc)}",   // campionato ucraino: regioni nuove a ogni turno
        _ => $"{r.Id}|{q.Band}|{v}",
    };

    static string BaseCall(string call) => CtyDat.EffectiveCall(call) == call ? call : call.Split('/').OrderByDescending(p => p.Length).First();

    /// <summary>
    /// Stato del calcolo dopo l'ultimo <see cref="Score"/>: serve ad aggiungere un QSO senza ricalcolare tutto il log
    /// (<see cref="ScoreAppended"/>) e a <see cref="Evaluate"/> per non rileggere il log a ogni tasto.
    /// </summary>
    sealed class ScoreState
    {
        public readonly HashSet<string> Dupes = new(StringComparer.OrdinalIgnoreCase);
        public readonly HashSet<string> Mults = new(StringComparer.OrdinalIgnoreCase);
        public readonly HashSet<string> Bonuses = new(StringComparer.OrdinalIgnoreCase);
        public readonly HashSet<string> Continents = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, BandScore> ByBand = new();
        /// <summary>Punti e moltiplicatori per categoria di modo (CW, fonia, digitale): per i contest che sommano i punteggi delle categorie.</summary>
        public readonly Dictionary<string, (long Pts, int Mults)> ByModeCat = new();
        public readonly Dictionary<string, int> BonusCounts = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, HashSet<string>> ExtraBands = new(StringComparer.OrdinalIgnoreCase);
        public readonly HashSet<string> ExtraDone = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, int> MultsById = new();
        public double WeightedMults;
        public long Points, BonusPts;
        /// <summary>Punti per ora d'orologio UTC.</summary>
        public readonly Dictionary<long, long> ByHour = new();
        public int Valid, Qsos, Dupes_, OdxKm;
        public string OdxCall = "";
        public DateTime MaxTime = DateTime.MinValue;
        /// <summary>Il log come era quando è stato calcolato (stesso ordine): riferimento e campi che contano.</summary>
        public readonly List<QsoPrint> Prints = new();
        public object? Source;
        public StationPrint Me;
        public long Generation;
        public CountedHours.Clock? Clock;
        /// <summary>Con più operatori, il conto di ciascuno: qui resta solo quello che serve a sapere se il log è ancora lo stesso.</summary>
        public readonly Dictionary<string, ScoreState> Parts = new(StringComparer.OrdinalIgnoreCase);
    }

    ScoreState Part(ScoreState st, string op, bool add = false)
    {
        if (_group == null) return st;
        if (st.Parts.TryGetValue(op, out var p)) return p;
        p = new ScoreState { Generation = st.Generation, Clock = Hours?.NewClock() };
        return add ? st.Parts[op] = p : p;   // chi non ha ancora QSO ha un conto vuoto
    }

    /// <summary>Punteggio di un operatore dopo l'ultimo calcolo; di tutto il log dove non si opera ognuno col suo nominativo.</summary>
    public ScoreResult ScoreOf(string op) => _state is { } st ? Finish(Part(st, op), null) : new ScoreResult();

    readonly record struct QsoPrint(Qso Q, string Call, string Band, Mode Mode, string[] Rcvd, string? As, string? MyRefs, DateTime Time, bool XQso)
    {
        public static QsoPrint Of(Qso q) => new(q, q.Call, q.Band, q.Mode, q.RcvdExch, q.RcvdAs, q.MyRefs, q.TimeUtc, q.XQso);
        public bool Same(Qso q) => ReferenceEquals(q, Q) && ReferenceEquals(q.Call, Call) && ReferenceEquals(q.Band, Band) && q.Mode == Mode && ReferenceEquals(q.RcvdExch, Rcvd) && q.RcvdAs == As && q.MyRefs == MyRefs && q.TimeUtc == Time && q.XQso == XQso;
    }

    readonly record struct StationPrint(string Call, string Country, string Continent, int Cq, int Itu, string Locator, string Iota, string Province, double Power, string Member, string State, string Section)
    {
        public static StationPrint Of(StationInfo m) => new(m.Call, m.Country, m.Continent, m.CqZone, m.ItuZone, m.Locator, m.IotaRef, m.Province, m.PowerW, m.MemberNr, m.State, m.Section);
    }

    ScoreState? _state;
    long _generation;

    /// <summary>Ricalcola punti, doppi e moltiplicatori di tutto il log e restituisce il punteggio.</summary>
    public ScoreResult Score(IEnumerable<Qso> log, IEnumerable<Qtc>? qtcs = null)
    {
        var st = new ScoreState { Source = log, Me = StationPrint.Of(Me), Generation = ++_generation, Clock = Hours?.NewClock() };
        var list = log as IReadOnlyList<Qso> ?? log.ToList();
        foreach (var q in list) st.Prints.Add(QsoPrint.Of(q));
        foreach (var q in list.OrderBy(q => q.TimeUtc)) Add(st, q);
        _state = st;
        return Finish(Part(st, Me.Call), qtcs);
    }

    /// <summary>
    /// Punteggio dopo l'aggiunta in fondo al log di QSO non anteriori a quelli già calcolati (il caso normale durante il
    /// contest), o dopo un cambio dei soli QTC: aggiorna lo stato dell'ultimo <see cref="Score"/> senza rileggere il log.
    /// Restituisce null se il log non è quello calcolato più QSO in coda (modifiche, cancellazioni, QSO fuori ordine):
    /// allora serve <see cref="Score"/>. Il risultato è identico a quello di <see cref="Score"/>.
    /// </summary>
    public ScoreResult? ScoreAppended(IReadOnlyList<Qso> log, IEnumerable<Qtc>? qtcs = null)
    {
        var st = _state;
        if (st == null || !ReferenceEquals(st.Source, log) || log.Count < st.Prints.Count || st.Me != StationPrint.Of(Me)) return null;
        int n = st.Prints.Count;
        // i QSO già calcolati non devono essere cambiati (confronto di riferimenti: microsecondi anche a 10000 QSO)
        for (int i = 0; i < n; i++) if (!st.Prints[i].Same(log[i])) return null;
        var t = st.MaxTime;
        for (int i = n; i < log.Count; i++) { if (log[i].TimeUtc < t) return null; t = log[i].TimeUtc; }
        for (int i = n; i < log.Count; i++) { st.Prints.Add(QsoPrint.Of(log[i])); Add(st, log[i]); }
        var r = Finish(Part(st, Me.Call), qtcs);
        r.Incremental = true;
        return r;
    }

    void Add(ScoreState st, Qso q)
    {
        if (q.TimeUtc > st.MaxTime) st.MaxTime = q.TimeUtc;
        Accumulate(Part(st, OperatorOf(q), add: true), q);
    }

    void Accumulate(ScoreState st, Qso q)
    {
        q.NewMults.Clear(); q.Bonuses.Clear();
        var x = Prepare(q);
        // X-QSO: non conta e non occupa il posto del QSO buono (la stazione si può rilavorare)
        if (q.XQso) { q.IsDupe = false; q.Points = 0; return; }
        // modo che il contest non prevede, o gara già finita: resta fra i QSO ma vale 0 e non occupa il posto del QSO buono
        if (!_modeOk[(int)q.Mode] || Ended(q)) { q.IsDupe = false; q.Points = 0; st.Qsos++; Row(st, q.Band).Qsos++; return; }
        // senza il locatore intero il QSO non vale finché non lo si completa: la stazione si può ricollegare, e quello buono conta
        if (Half(x))
        {
            q.Points = 0; q.DistanceKm = 0; q.IsDupe = st.Dupes.Contains(DupeKey(q));
            if (q.IsDupe) st.Dupes_++; else { st.Qsos++; Row(st, q.Band).Qsos++; }
            st.Clock?.Add(q);   // il collegamento c'è stato: le ore corrono lo stesso
            return;
        }
        q.IsDupe = !st.Dupes.Add(DupeKey(q));
        if (q.IsDupe) { q.Points = 0; st.Dupes_++; st.Clock?.Add(q); return; }
        st.Qsos++;
        if (st.Clock?.Add(q) == true) { q.Points = 0; Row(st, q.Band).Qsos++; return; }
        double p = BasePoints(x);
        foreach (var f in Def.PointFactors) if (Match(f.When, x)) p *= f.Factor;
        foreach (var a in Def.PointAdds) if (Match(a.When, x)) p += a.Points;
        int pts = (int)Math.Round(p);
        foreach (var b in Def.Bonuses)
        {
            if (!Match(b.When, x)) continue;
            var v = MultValue(b.Source, x);
            if (v.Length > 0 && b.Values.TryGetValue(v, out var bonus) && st.Bonuses.Add($"{b.Label}|{v}")) { pts += bonus; q.Bonuses.Add($"+{bonus} {v}"); }
        }
        q.Points = pts; st.Points += pts; if (pts > 0) st.Valid++;
        long hour = q.TimeUtc.Ticks / TimeSpan.TicksPerHour; st.ByHour[hour] = st.ByHour.GetValueOrDefault(hour) + pts;
        // un QSO a 0 punti (es. UA/EW nello SP DX RTTY) non vale nemmeno come continente
        if (pts > 0 && !string.IsNullOrEmpty(q.Continent)) st.Continents.Add(q.Continent);
        var bs = Row(st, q.Band);
        bs.Qsos++; bs.Points += pts;
        var mcat = ModeGroup(q.Mode); var mc = st.ByModeCat.GetValueOrDefault(mcat); st.ByModeCat[mcat] = (mc.Pts + pts, mc.Mults);
        foreach (var (r, v) in MultValues(x, logged: true))
        {
            var mk = MultKey(r, q, v);
            if (r.ExtraAtBands is int need && Match(r.ExtraWhen, x))
            {
                // moltiplicatore extra: stesso valore su almeno "need" bande (Volta RTTY: altro continente su 4 bande)
                var ek = $"{r.Id}|{v}";
                if (!st.ExtraBands.TryGetValue(ek, out var eb)) st.ExtraBands[ek] = eb = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (eb.Add(q.Band) && eb.Count >= need && st.ExtraDone.Add(ek))
                {
                    q.NewMults.Add($"Extra {(r.Label.Length > 0 ? r.Label : r.Id)} {v}");
                    st.WeightedMults += 1;
                    st.MultsById[r.Id + "+"] = st.MultsById.GetValueOrDefault(r.Id + "+") + 1;
                }
            }
            if (r.BonusPoints != 0)
            {
                int n = st.BonusCounts.GetValueOrDefault(mk);
                if (n < Math.Max(1, r.BonusCount)) { st.BonusCounts[mk] = n + 1; st.BonusPts += r.BonusPoints; }
            }
            if (!st.Mults.Add(mk)) continue;
            q.NewMults.Add($"{(r.Label.Length > 0 ? r.Label : r.Id)} {v}");
            double w = r.BandWeight.TryGetValue(q.Band, out var bw) ? bw : r.BandWeight.TryGetValue("*", out var dw) ? dw : 1;
            st.WeightedMults += w;
            st.MultsById[r.Id] = st.MultsById.GetValueOrDefault(r.Id) + 1;
            bs.Mults[r.Id] = bs.Mults.GetValueOrDefault(r.Id) + 1;
            var mm = st.ByModeCat.GetValueOrDefault(mcat); st.ByModeCat[mcat] = (mm.Pts, mm.Mults + 1);
        }
        if (q.DistanceKm > st.OdxKm) { st.OdxKm = q.DistanceKm; st.OdxCall = q.Call; }
    }

    static BandScore Row(ScoreState st, string band) => st.ByBand.TryGetValue(band, out var b) ? b : st.ByBand[band] = new BandScore { Band = band };

    /// <summary>Il QSO conta per doppi e moltiplicatori: non è un X-QSO, è in un modo del contest, non è dopo la fine e ha il locatore intero.</summary>
    bool Scored(Qso q) => q.Counts && _modeOk[(int)q.Mode] && !Ended(q) && !IsHalf(q);

    /// <summary>QSO che resta nel log ma non occupa niente: fatto dopo la fine della gara, o senza il locatore intero. Nei file da mandare vale 0 e
    /// non entra nei totali.</summary>
    public bool IsVoid(Qso q) => Ended(q) || IsHalf(q);

    /// <summary>Contest a chilometri: il locatore ricevuto manca, o ha 4 caratteri dove ne servono 6. Il QSO vale 0 finché non lo si completa.</summary>
    public bool IsHalf(Qso q) => Def.Distance != null && Half(Prepare(q));

    bool Half(Ctx x)
    {
        if (Def.Distance == null) return false;
        for (int i = 0; i < x.Fields.Count; i++)
            if (x.Fields[i] is { Optional: false, Kind: "locator" or "locator4" } f) return !LocatorComplete(f, x.Q.Exch(i), x.Q.Band, x.Q.Call);
        return false;
    }

    /// <summary>Il locatore c'è tutto: 6 caratteri, o 4 dove il contest li accetta.</summary>
    public bool LocatorComplete(ExchangeField f, string? value, string band, string call)
    {
        var v = (value ?? "").Trim();
        return v.Length >= 4 && Locator.IsValid(v) && (v.Length >= 6 || v.Length == 4 && (f.Kind == "locator4" || AllowsLocator4(band, call)));
    }

    /// <summary>Avviso per un modo che il contest non prevede («SSB non previsto da questo contest: 0 punti»), o null.</summary>
    public string? ModeWarning(Mode m) => _modeOk[(int)m] ? null : $"{m} non previsto da questo contest: 0 punti";

    /// <summary>Avviso per una banda che il contest non ha; il punteggio non cambia. Null nel log di stazione e nei QSO generici.</summary>
    public string? BandWarning(string band) =>
        band.Length == 0 || Def.Bands.Count == 0 || Def.IsStationLog || Def.Id is "DX" or "DXPEDITION" || Def.Bands.Contains(band, StringComparer.OrdinalIgnoreCase) ? null
            : $"{BandTimes.Name(band)} non è fra le bande di questo contest";

    /// <summary>
    /// Perché su questa banda e in questo modo il contest non ammette QSO, qualunque sia la stazione: banda o modo non previsti, o
    /// modo vietato lì (es. FM a 144 MHz). Serve prima ancora di scrivere il nominativo. Null = ammesso.
    /// </summary>
    public string? NotAllowed(string band, Mode mode, DateTime utc)
    {
        if ((BandWarning(band) ?? ModeWarning(mode)) is { } w) return w;
        var x = Prepare(new Qso { Band = band, Mode = mode, TimeUtc = utc });
        return Def.Rules?.Forbidden.FirstOrDefault(r => r.When is { Mode: not null, His: null, Rel: null } && Match(r.When, x)) is { } f ? ForbiddenText(f) : null;
    }

    static string ForbiddenText(ForbiddenRule r) => r.Reason.Length > 0 ? r.Reason : "QSO non ammesso dal regolamento";

    /// <summary>Risultato dallo stato (copiato: lo stato continua a cambiare con i QSO successivi).</summary>
    ScoreResult Finish(ScoreState st, IEnumerable<Qtc>? qtcs)
    {
        var res = new ScoreResult { Qsos = st.Qsos, Dupes = st.Dupes_, OdxKm = st.OdxKm, OdxCall = st.OdxCall, Generation = st.Generation };
        foreach (var (k, v) in st.MultsById) res.MultsById[k] = v;
        long points = st.Points, bonusPts = st.BonusPts; int valid = st.Valid; double weightedMults = st.WeightedMults + Def.MultOffset;   // es. Ferragosto: km × (referenze + 1)
        res.Qtcs = qtcs?.Count() ?? 0;
        res.Points = points;
        res.Bonus = bonusPts;
        res.Mults = weightedMults;
        res.Continents = st.Continents.Count;
        foreach (var b in st.ByBand.Values.OrderBy(b => Array.FindIndex(Band.All, x => x.Name == b.Band)))
        {
            var c = new BandScore { Band = b.Band, Mode = b.Mode, Qsos = b.Qsos, Points = b.Points };
            foreach (var (k, v) in b.Mults) c.Mults[k] = v;
            res.ByBand.Add(c);
        }
        double factor = Def.PowerScoreFactor.Count > 0 ? PowerFactor() : 1;
        res.Score = Def.Score switch
        {
            "sumPoints" => (long)Math.Round(points * factor),
            "pointsPlusBonus" => points + bonusPts,
            "pointsTimesMultsPlusBonus" => (long)Math.Round(points * weightedMults * factor) + bonusPts,   // QSO party: bonus dopo i moltiplicatori
            "qsosTimesPointsTimesMults" => (long)Math.Round(valid * points * weightedMults),
            "sumBandPointsTimesMults" => res.ByBand.Sum(b => (long)b.Points * b.Mults.Values.Sum()),
            "sumModePointsTimesMults" => st.ByModeCat.Values.Sum(c => c.Pts * c.Mults),
            "qsoPlusQtcTimesMults" => (long)Math.Round((valid + res.Qtcs) * weightedMults),
            "pointsTimesMultsTimesContinents" => (long)Math.Round(points * weightedMults * Math.Max(1, res.Continents)),
            _ => (long)Math.Round(points * (Def.Mults.Count == 0 ? 1 : weightedMults) * factor),
        };
        res.Formula = Def.Score switch
        {
            "sumPoints" => factor != 1 ? $"{points} × {factor}" : $"{points}",
            "pointsPlusBonus" => $"{points} + {bonusPts}",
            "pointsTimesMultsPlusBonus" => (factor != 1 ? $"{points} × {weightedMults} × {factor}" : $"{points} × {weightedMults}") + $" + {bonusPts}",
            "qsosTimesPointsTimesMults" => $"{valid} × {points} × {weightedMults}",
            "sumBandPointsTimesMults" => string.Join(" + ", res.ByBand.Select(b => $"{b.Points} × {b.Mults.Values.Sum()}")),
            "sumModePointsTimesMults" => string.Join(" + ", st.ByModeCat.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value.Pts} × {k.Value.Mults}")),
            "qsoPlusQtcTimesMults" => $"({valid} + {res.Qtcs}) × {weightedMults}",
            "pointsTimesMultsTimesContinents" => $"{points} × {weightedMults} × {res.Continents}",
            _ => Def.Mults.Count == 0 ? $"{points}" : $"{points} × {weightedMults}",
        };
        if (BestClockHours is int best && best < st.ByHour.Count && Def.Score == "sumPoints")
        {
            res.Score = (long)Math.Round(st.ByHour.Values.OrderByDescending(v => v).Take(best).Sum() * factor);
            res.Formula = $"{res.Formula} → {res.Score} ({best}/{st.ByHour.Count} h)";
        }
        return res;
    }

    /// <summary>Lo stato dell'ultimo calcolo vale per questo log (stessi QSO, nello stesso ordine, non modificati)? Con più operatori, quello di chi opera.</summary>
    ScoreState? StateFor(IReadOnlyCollection<Qso> log)
    {
        var st = _state;
        if (st == null || log.Count != st.Prints.Count || st.Me != StationPrint.Of(Me)) return null;
        int i = 0;
        foreach (var q in log) if (!st.Prints[i++].Same(q)) return null;
        return Part(st, Me.Call);
    }

    /// <summary>QSO oltre le ore della categoria.</summary>
    public HashSet<Qso> Late(IEnumerable<Qso> log) => Hours is not { } h ? new() : _group == null ? h.Late(log.Where(Timed))
        : log.Where(Timed).GroupBy(OperatorOf, StringComparer.OrdinalIgnoreCase).SelectMany(g => h.Late(g)).ToHashSet();

    /// <summary>QSO che fa correre le ore della categoria: anche i doppi e quelli da completare, non gli X-QSO né quelli fuori gara.</summary>
    bool Timed(Qso q) => !q.XQso && _modeOk[(int)q.Mode] && !Ended(q);

    CountedHours.Clock? ClockOf(IEnumerable<Qso> log)
    {
        var c = Hours?.NewClock();
        if (c != null) foreach (var q in log.Where(Timed).OrderBy(q => q.TimeUtc)) c.Add(q);
        return c;
    }

    double PowerFactor()
    {
        string cls = Me.PowerW <= Def.QrpMaxW ? "QRP" : Me.PowerW <= Def.LowPowerMaxW ? "LOW" : "HIGH";
        return Def.PowerScoreFactor.TryGetValue(cls, out var f) ? f : 1;
    }

    /// <summary>Valuta un QSO in corso di inserimento rispetto al log esistente.</summary>
    /// <summary>Motivo per cui il regolamento non ammette questo QSO (Rules.Forbidden), o null.</summary>
    public string? ForbiddenReason(Qso q)
    {
        if (Def.Rules?.Forbidden is not { Count: > 0 } rules) return null;
        var x = Prepare(q);
        foreach (var r in rules) if (Match(r.When, x)) return ForbiddenText(r);
        return null;
    }

    /// <summary>Avviso su un QSO che resta valido (Rules.Cautions), o null.</summary>
    public string? CautionFor(Qso q)
    {
        if (Def.Rules?.Cautions is not { Count: > 0 } rules) return null;
        var x = Prepare(q);
        return rules.FirstOrDefault(r => Match(r.When, x))?.Reason;
    }

    /// <summary>Banda in pausa obbligatoria all'ora di questo QSO (Rules.Timing.BandSessions), o null.</summary>
    public string? BandPauseWarning(Qso q, IEnumerable<Qso> log)
    {
        if (Def.Rules?.Timing?.BandSessions.FirstOrDefault(s => s.Band.Equals(q.Band, StringComparison.OrdinalIgnoreCase)) is not { } rule) return null;
        var st = BandSessionStatus.Compute(rule, log.Where(x => x.Id != q.Id || q.Id == 0), q.TimeUtc);
        return st.FreeAtUtc is { } f ? $"{rule.Band} m in pausa obbligatoria fino alle {f:HH:mm} UTC" : null;
    }

    /// <summary>Avviso se la frequenza è in un segmento vietato o fuori da quello ammesso per il modo (Rules.Segments), o null.</summary>
    public string? SegmentWarning(Qso q)
    {
        if (Def.Rules?.Segments is not { Count: > 0 } segs || q.FreqKHz <= 0) return null;
        var mode = q.Mode.ToString();
        var x = Prepare(q);
        segs = segs.Where(s => s.When == null || Match(s.When, x)).ToList();   // es. segmenti della sola Regione 1
        bool ModeIs(BandSegment s) => s.Mode == null || s.Mode.Equals(mode, StringComparison.OrdinalIgnoreCase)
                                      || s.Mode.Equals("SSB", StringComparison.OrdinalIgnoreCase) && q.Mode is Mode.SSB or Mode.FM or Mode.AM;
        var onBand = segs.Where(s => s.Band.Equals(q.Band, StringComparison.OrdinalIgnoreCase) && ModeIs(s)).ToList();
        foreach (var s in onBand.Where(s => s.Forbidden))
            if (q.FreqKHz >= s.MinKHz && q.FreqKHz <= s.MaxKHz) return s.Reason.Length > 0 ? s.Reason : $"{s.MinKHz:0.#}–{s.MaxKHz:0.#} kHz fuori dal contest";
        var allowed = onBand.Where(s => !s.Forbidden).ToList();
        if (allowed.Count > 0 && !allowed.Any(s => q.FreqKHz >= s.MinKHz && q.FreqKHz <= s.MaxKHz))
            return allowed[0].Reason.Length > 0 ? allowed[0].Reason : $"{mode} ammesso solo in " + string.Join(", ", allowed.Select(s => $"{s.MinKHz:0.#}–{s.MaxKHz:0.#}"));
        return null;
    }

    /// <summary>
    /// Scambio misto (Rules.Checks.MixedExchange, ARRL 10 m): il valore scritto in un campo è dell'altro tipo (sigla dove
    /// la stazione dovrebbe mandare il progressivo, numero dove dovrebbe mandare stato o provincia).
    /// </summary>
    public bool IsMixedExchangeValue(string kind, string? value)
    {
        if (Def.Rules?.Checks?.MixedExchange != true) return false;
        var v = (value ?? "").Trim();
        if (v.Length == 0 || v.Length > 6 || !v.All(char.IsLetterOrDigit)) return false;
        return kind switch
        {
            "serial" => v.Any(char.IsLetter),
            "state" or "province" or "section" => v.All(char.IsDigit),
            _ => false,
        };
    }

    /// <summary>Avviso (che non blocca) per lo scambio misto dell'altro tipo: «accettato come scritto»; null se non serve.</summary>
    public string? MixedExchangeWarning(Qso q)
    {
        if (Def.Rules?.Checks?.MixedExchange != true) return null;
        var x = Prepare(q);
        for (int i = 0; i < x.Fields.Count && i < q.RcvdExch.Length; i++)
        {
            var f = x.Fields[i];
            var v = (q.RcvdExch[i] ?? "").Trim().ToUpperInvariant();
            if (!IsMixedExchangeValue(f.Kind, v)) continue;
            return f.Kind == "serial"
                ? $"{q.Call} dovrebbe mandare il progressivo, non «{v}» — accettato come scritto"
                : $"{q.Call} dovrebbe mandare stato o provincia, non «{v}» — accettato come scritto, senza moltiplicatore";
        }
        return null;
    }

    /// <summary>
    /// Sezione ARRL/RAC ricevuta che non torna con l'area del nominativo (Rules.Checks.SectionMatchesCall, ARRL 160 m):
    /// sezione scritta, area e sezioni attese; null se torna, se manca o se l'area non si sa.
    /// </summary>
    public (string Got, string Area, IReadOnlyList<string> Expected)? SectionMismatch(Qso q)
    {
        if (Def.Rules?.Checks?.SectionMatchesCall != true) return null;
        var x = Prepare(q);
        var got = Field(x, "section");
        if (got.Length == 0) return null;
        if (ArrlSectionArea.Expected(q.Call, _cty) is not { } exp) return null;
        return exp.Sections.Contains(got, StringComparer.OrdinalIgnoreCase) ? null : (got, exp.Area, exp.Sections);
    }

    /// <summary>Avviso per <see cref="SectionMismatch"/>: «sezione STX: per W1ABC (area 1) attesa CT, EMA… — accettata come scritta».</summary>
    public string? SectionWarning(Qso q) => SectionMismatch(q) is { } m
        ? $"sezione {m.Got}: per {q.Call.Trim().ToUpperInvariant()} ({m.Area}) attesa {string.Join(", ", m.Expected)} — accettata come scritta"
        : null;

    public Evaluation Evaluate(Qso candidate, IReadOnlyCollection<Qso> log)
    {
        var ev = new Evaluation();
        var late = LateWarning(candidate);
        bool ok = _modeOk[(int)candidate.Mode] && late == null;
        if (late != null) ev.RuleWarnings.Add(late);
        if ((ForbiddenReason(candidate) ?? ModeWarning(candidate.Mode)) is { } why) ev.RuleWarnings.Add(why);
        if (BandWarning(candidate.Band) is { } noBand) ev.RuleWarnings.Add(noBand);
        if (SegmentWarning(candidate) is { } seg) ev.RuleWarnings.Add(seg);
        if (CautionFor(candidate) is { } caution) ev.RuleWarnings.Add(caution);
        if (BandPauseWarning(candidate, log) is { } pause) ev.RuleWarnings.Add(pause);
        if (MixedExchangeWarning(candidate) is { } mix) ev.RuleWarnings.Add(mix);
        if (SectionWarning(candidate) is { } sec) ev.RuleWarnings.Add(sec);
        var x = Prepare(candidate);
        ev.Country = x.Cty?.Entity.Name ?? ""; ev.Continent = candidate.Continent;
        ev.CqZone = candidate.CqZone; ev.ItuZone = candidate.ItuZone;
        ev.HisTypes.AddRange(x.His);
        // doppi e moltiplicatori già fatti: dallo stato dell'ultimo Score se vale per questo log (niente rilettura
        // del log a ogni tasto, a ogni spot del cluster), altrimenti dal log
        var st = StateFor(log);
        if (st == null && _group != null) log = log.Where(IsMine).ToList();   // gli altri operatori hanno un log loro
        var dupeKeys = st?.Dupes ?? new HashSet<string>(log.Where(Scored).Select(DupeKey), StringComparer.OrdinalIgnoreCase);
        ev.IsDupe = ok && dupeKeys.Contains(DupeKey(candidate));
        double p = BasePoints(x);
        foreach (var f in Def.PointFactors) if (Match(f.When, x)) p *= f.Factor;
        foreach (var a in Def.PointAdds) if (Match(a.When, x)) p += a.Points;
        int evPts = (int)Math.Round(p);
        if (!ev.IsDupe && Def.Bonuses.Count > 0)
        {
            // bonus una tantum (IAC: primo QSO con un quadrato italiano) se non è già nel log
            HashSet<string>? taken = st?.Bonuses;
            if (taken == null)
            {
                taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var q in log.Where(Scored))
                {
                    var y = Prepare(q);
                    foreach (var b in Def.Bonuses)
                        if (Match(b.When, y) && MultValue(b.Source, y) is { Length: > 0 } v0 && b.Values.ContainsKey(v0)) taken.Add($"{b.Label}|{v0}");
                }
            }
            foreach (var b in Def.Bonuses)
            {
                if (!Match(b.When, x)) continue;
                var v = MultValue(b.Source, x);
                if (v.Length > 0 && b.Values.TryGetValue(v, out var bonus) && !taken.Contains($"{b.Label}|{v}")) evPts += bonus;
            }
        }
        bool over = Hours != null && ok && (st?.Clock ?? ClockOf(log))?.IsLate(candidate) == true;
        if (over) ev.RuleWarnings.Add($"oltre le {Hours!.HoursOn(candidate.Band):0.#} ore della categoria: resta nel log, 0 punti");
        ev.Points = ev.IsDupe || !ok || over || Half(x) ? 0 : evPts;
        if (candidate.DistanceKm > 0) ev.DistanceKm = candidate.DistanceKm;
        var loc = Field(x, "locator"); if (loc.Length == 0) loc = Field(x, "locator4");
        loc = IaruLocator(loc, candidate.Band);
        if (Locator.IsValid(loc) && Locator.IsValid(Me.Locator)) { ev.DistanceKm ??= Locator.IaruKm(Me.Locator, loc); ev.Azimuth = Locator.Azimuth(Me.Locator, loc); }
        // da 50 MHz in su il centro del paese non è una direzione: senza locatore resta sconosciuta
        else if (x.Cty != null && Locator.IsValid(Me.Locator) && !(Band.FromName(candidate.Band) is { LowKHz: >= 50000 }))
        {
            var (lo, la) = Locator.Center(Me.Locator);
            ev.DistanceKm = (int)Locator.GreatCircleKm(la, lo, x.Cty.Lat, x.Cty.Lon);
            ev.Azimuth = Locator.AzimuthDeg(la, lo, x.Cty.Lat, x.Cty.Lon);
        }
        var have = st?.Mults ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var extraBands = st?.ExtraBands ?? new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        if (st == null)
        foreach (var q in log.Where(Scored))
        {
            var qx = Prepare(q);
            foreach (var (r, v) in MultValues(qx, logged: true))
            {
                have.Add(MultKey(r, q, v));
                if (r.ExtraAtBands != null && Match(r.ExtraWhen, qx))
                {
                    if (!extraBands.TryGetValue($"{r.Id}|{v}", out var eb)) extraBands[$"{r.Id}|{v}"] = eb = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    eb.Add(q.Band);
                }
            }
        }
        Prepare(candidate);
        if (ok && !ev.IsDupe)
            foreach (var (r, v) in MultValues(x))
            {
                if (!have.Contains(MultKey(r, candidate, v)))
                {
                    ev.NewMults.Add($"{(r.Label.Length > 0 ? r.Label : r.Id)} {v}");
                    ev.MultWeight += r.BandWeight.TryGetValue(candidate.Band, out var bw) ? bw : r.BandWeight.TryGetValue("*", out var dw) ? dw : 1;
                }
                // moltiplicatore extra: questa banda porta il valore alla soglia di bande
                if (r.ExtraAtBands is int need && Match(r.ExtraWhen, x))
                {
                    var eb = extraBands.GetValueOrDefault($"{r.Id}|{v}") ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    if (eb.Count == need - 1 && !eb.Contains(candidate.Band)) { ev.NewMults.Add($"Extra {(r.Label.Length > 0 ? r.Label : r.Id)} {v}"); ev.MultWeight += 1; }
                }
            }
        // stato per ciascuna banda del contest
        foreach (var b in Def.Bands)
        {
            if (!ok) { ev.BandStatus[b] = ""; continue; }
            var probe = new Qso { Call = candidate.Call, Band = b, Mode = candidate.Mode, RcvdExch = candidate.RcvdExch, TimeUtc = candidate.TimeUtc };
            var px = Prepare(probe);
            if (dupeKeys.Contains(DupeKey(probe))) { ev.BandStatus[b] = "dupe"; continue; }
            bool mult = MultValues(px).Any(mv => !have.Contains(MultKey(mv.Rule, probe, mv.Value)));
            ev.BandStatus[b] = mult ? "mult" : "new";
        }
        return ev;
    }

    /// <summary>Il regolamento pesa i moltiplicatori per banda (WAE: ×4/×3/×2).</summary>
    public bool HasBandWeights => Def.Mults.Any(r => r.BandWeight.Values.Any(w => Math.Abs(w - 1) > 1e-9));

    /// <summary>Etichetta breve del peso dei moltiplicatori nuovi («+4 molt.»), "" se non c'è o se il contest non pesa per banda.</summary>
    public string MultWeightLabel(Evaluation ev) =>
        ev.IsDupe || ev.MultWeight <= 0 || !HasBandWeights ? "" : "+" + ev.MultWeight.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " molt.";

    /// <summary>Gruppi di modo del contest ("CW", "PH", "DIG") nell'ordine della definizione.</summary>
    public IReadOnlyList<string> ModeGroups => Def.Modes.Select(m => m.ToUpperInvariant() switch
    {
        "CW" => "CW",
        "SSB" or "PH" or "USB" or "LSB" or "FM" or "AM" => "PH",
        _ => "DIG",
    }).Distinct().ToList();

    static Mode RepresentativeMode(string group) => group switch { "CW" => Mode.CW, "PH" => Mode.SSB, _ => Mode.RTTY };

    /// <summary>Nome del gruppo di modo per i messaggi: "CW", "SSB", "DIGI".</summary>
    public static string ModeGroupName(string group) => group switch { "PH" => "SSB", "DIG" => "DIGI", _ => group };

    /// <summary>
    /// Moltiplicatori che contano per modo (Per = bandmode o mode, es. IOTA) già lavorati in almeno un modo e mancanti in un
    /// altro modo del contest, per il QSO candidato (nominativo, banda e scambio): "EU-005 lavorata in CW su 20 m, manca in SSB".
    /// </summary>
    public List<OtherModeMult> OtherModeMults(Qso candidate, IReadOnlyCollection<Qso> log)
    {
        var res = new List<OtherModeMult>();
        var groups = ModeGroups;
        if (groups.Count < 2 || !Def.Mults.Any(r => r.Per is "bandmode" or "mode")) return res;
        var have = HaveMults(log);
        foreach (var g in groups)
        {
            var probe = new Qso { Call = candidate.Call, Band = candidate.Band, Mode = RepresentativeMode(g), FreqKHz = candidate.FreqKHz, RcvdExch = candidate.RcvdExch, TimeUtc = candidate.TimeUtc };
            var px = Prepare(probe);
            foreach (var (r, v) in MultValues(px))
            {
                if (r.Per is not ("bandmode" or "mode")) continue;
                var label = r.Label.Length > 0 ? r.Label : r.Id;
                var item = res.FirstOrDefault(o => o.RuleId == r.Id && o.Value == v);
                if (item == null) res.Add(item = new OtherModeMult(r.Id, label, v, r.Per == "bandmode" ? candidate.Band : "", new(), new()));
                (have.Contains(MultKey(r, probe, v)) ? item.WorkedModes : item.MissingModes).Add(g);
            }
        }
        res.RemoveAll(o => o.WorkedModes.Count == 0 || o.MissingModes.Count == 0);
        return res;
    }

    /// <summary>Chiavi dei moltiplicatori già nel log (dallo stato dell'ultimo calcolo, se vale per questo log).</summary>
    HashSet<string> HaveMults(IReadOnlyCollection<Qso> log)
    {
        var st = StateFor(log);
        if (st != null) return st.Mults;
        var have = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var q in log.Where(q => Scored(q) && IsMine(q)))
        {
            var qx = Prepare(q);
            foreach (var (r, v) in MultValues(qx, logged: true)) have.Add(MultKey(r, q, v));
        }
        return have;
    }

    /// <summary>Scambio da inviare, già composto (es. "599 15", "59 001 JN70FQ").</summary>
    /// <summary>Moltiplicatori che un QSO porta (tipo, valore), anche se non nuovi: per la tabella per banda e per modo.</summary>
    public List<(string Id, string Label, string Value)> MultValuesOf(Qso q)
    {
        if (!_modeOk[(int)q.Mode] || Ended(q)) return new();
        var x = Prepare(q);
        if (Half(x)) return new();
        return MultValues(x, logged: true).Where(t => t.Value.Length > 0)
            .Select(t => (t.Rule.Id, t.Rule.Label.Length > 0 ? t.Rule.Label : t.Rule.Id, t.Value)).ToList();
    }

    public string SentExchange(int serial, Mode mode) => string.Join(" ", SentExchangeParts(serial, mode).Select(p => p.Text));

    /// <summary>
    /// Scambio da inviare in CW, come lo batte il keyer: l'RST 599 diventa sempre 5NN; il progressivo (e solo lui) perde gli
    /// zeri iniziali se <paramref name="leadingZeros"/> è falso e prende i numeri tagliati scelti (<paramref name="cutSerial"/>:
    /// "" nessuno, "T" 0 → T, "TN" anche 9 → N). Zone, locatori, la potenza (ARRL DX: «5NN 100», mai «5NN 1TT») e gli
    /// altri campi restano come scritti: nel CQ WW «5NN 15».
    /// </summary>
    public string SentExchangeCw(int serial, string cutSerial = "", bool leadingZeros = true) =>
        string.Join(" ", SentExchangeParts(serial, Mode.CW).Select(p => p.Kind switch
        {
            "rst" => p.Text == "599" ? "5NN" : p.Text,
            "serial" => CutSerial(leadingZeros ? p.Text : serial.ToString(), cutSerial),
            _ => p.Text,
        }));

    /// <summary>Numeri tagliati nel progressivo CW: "T" = 0 → T, "TN" = 0 → T e 9 → N, altro = cifre.</summary>
    public static string CutSerial(string s, string cut) => cut switch
    {
        "T" => s.Replace('0', 'T'),
        "TN" => s.Replace('0', 'T').Replace('9', 'N'),
        _ => s,
    };

    /// <summary>Le parti dello scambio da inviare, ciascuna col suo tipo (rst, serial, cqzone, locator…), vuote escluse.</summary>
    public List<(string Kind, string Text)> SentExchangeParts(int serial, Mode mode)
    {
        var my = _myTypes.Count > 0 ? _myTypes : new List<string> { "*" };
        List<string>? spec = null;
        foreach (var t in my) if (Def.Sent.TryGetValue(t, out var l)) { spec = l; break; }
        spec ??= Def.SentFor("*");
        var parts = new List<(string Kind, string Text)>();
        foreach (var s in spec)
        {
            parts.Add((s, s switch
            {
                "rst" => mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599",
                "serial" => serial.ToString("000"),
                "cqzone" => Me.CqZone.ToString("00"),
                "ituzone" => Me.ItuZone.ToString("00"),
                "locator" => Six(Me.Locator).ToUpperInvariant(),
                "locator4" => Me.Locator.Length >= 4 ? Me.Locator[..4].ToUpperInvariant() : "",
                "province" => Me.Province.Length > 0 ? Me.Province : Me.Section == "DX" ? "" : Me.Section,
                "asc" => Me.AriAsc.Length > 0 ? Me.AriAsc : Me.Section == "DX" ? "" : Me.Section,
                "section" or "state" => Me.Section,
                // potenza esattamente come scritta nei dati della stazione (scelta dell'utente: niente 1K/KW automatici,
                // e in CW niente numeri tagliati: solo 599 → 5NN)
                "power" => Me.PowerW.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                "powerW" => PowerW(Me.PowerW),
                "agcwclass" => Me.PowerW <= 5 ? "A" : Me.PowerW <= 50 ? "B" : "C",   // AGCW VHF/UHF: A ≤5 W, B >5–50 W, C >50 W
                "qrpqro" => Me.PowerW <= 5 ? "QRP" : "QRO",   // Contest MQC: QRP fino a 5 W
                "iota" => Me.IotaRef,
                "dxcc" => Me.Country,   // prefisso DXCC principale (QSO party: le stazioni DX inviano il prefisso, es. "I")
                "coords" => RaemCoords(),   // RAEM: latitudine e longitudine arrotondate al grado (es. 41N14O)
                "member" => Me.MemberNr.Length > 0 ? Me.MemberNr : serial.ToString("000"),   // sigla del club + numero socio, altrimenti progressivo
                "memberOpt" => Me.MemberNr,                                   // numero socio solo se c'è (AGCW HNYC)
                "memberNm" => Me.MemberNr.Length > 0 ? Me.MemberNr : "NM",   // numero socio o NM (HSC, AGCW QRP-Contest)
                "licyear" => Me.LicenseYear > 0 ? (Me.LicenseYear % 100).ToString("00") : "",   // EUHFC: anno della prima licenza
                "name" => Me.Name,                                            // nome (AGCW Handtastenparty, YL-CW-Party)
                // continente (CQMM: + M socio CWJF, Q QRP, Y YL, C multi-op, scritti in "Club e numero socio")
                "continent" => Me.Continent.ToUpperInvariant() + (Me.MemberNr is "M" or "Q" or "Y" or "C" ? Me.MemberNr : ""),
                _ when s.StartsWith("text:") => s[5..],
                _ => "",
            }));
        }
        return parts.Where(p => p.Text.Length > 0).ToList();
    }

    /// <summary>Potenza con la W al posto della virgola (RSGB Low Power: "1W5", "10W"; oltre 10 W "QRO").</summary>
    public static string PowerW(double w)
    {
        if (w > 10) return "QRO";
        var r = Math.Round(w, 1);
        int whole = (int)Math.Floor(r); int dec = (int)Math.Round((r - whole) * 10);
        return dec == 0 ? $"{whole}W" : $"{whole}W{dec}";
    }

    /// <summary>
    /// IARU R1 a 50 e 70 MHz: per i QSO fuori dalla Regione 1 il locatore ricevuto può essere di 4 caratteri, si
    /// completa con "MM" (VHF Handbook). Gli altri casi restano come sono.
    /// </summary>
    public string IaruLocator(string loc, string band) =>
        Def.Distance?.Method == "iaru" && loc.Length == 4 && band is "6" or "4" ? loc.ToUpperInvariant() + "MM" : loc;

    /// <summary>Il locatore di 4 caratteri è ammesso da questa stazione: a 50 MHz da chi è fuori dalla Regione 1 (VHF Handbook), e da
    /// tutti sulle bande dove lo dice il regolamento del contest (NAC a 50 e 70 MHz).</summary>
    public bool AllowsLocator4(string band, string call) =>
        Def.Distance is { } d && (d.Locator4Bands is { } l ? l.Contains(band, StringComparer.OrdinalIgnoreCase) : d.Method == "iaru" && band == "6" && !ItuRegion.IsRegion1(call, _cty));

    /// <summary>Numeri abbreviati del CW nel progressivo: N = 9, T = 0 (anche O), A = 1 ("1TN" → "109"). Solo se il risultato è tutto cifre.</summary>
    public static string CutNumbers(string v)
    {
        if (v.Length == 0 || v.All(char.IsDigit)) return v;
        var r = new string(v.ToUpperInvariant().Select(c => c switch { 'N' => '9', 'T' or 'O' => '0', 'A' => '1', _ => c }).ToArray());
        return r.All(char.IsDigit) ? r : v;
    }

    /// <summary>Progressivo a 3 cifre: gli zeri mancanti si aggiungono davanti ("7" → "007"), mai dietro ("102" resta "102").</summary>
    public static string PadSerial(string v) => v.Length is > 0 and < 3 && v.All(char.IsDigit) ? v.PadLeft(3, '0') : v;

    /// <summary>Scambio ricevuto come va nel Cabrillo: progressivi a 3 cifre e, dove il regolamento la chiede, la sigla dell'elenco ufficiale
    /// (<see cref="ExchangeField.CabrilloListCode"/>).</summary>
    public string[] RcvdWithPaddedSerials(Qso q)
    {
        var f = FieldsFor(q.Call, q.RcvdExch);
        var r = (string[])q.RcvdExch.Clone();
        for (int i = 0; i < r.Length && i < f.Count; i++)
            if (r[i] != null) r[i] = f[i].Kind == "serial" ? PadSerial(r[i]) : f[i].CabrilloListCode ? f[i].Canonical(r[i]) : r[i];
        return r;
    }

    public IList<ExchangeField> FieldsFor(string call, string[]? rcvd = null)
    {
        var m = IsZoneOnly(call) ? null : _cty?.Lookup(call);
        var types = TypesOf(call, m?.Entity.MainPrefix ?? "", m?.Continent ?? "", null, rcvd ?? Array.Empty<string>());
        var f = Def.RcvdFor(types);
        types = TypesOf(call, m?.Entity.MainPrefix ?? "", m?.Continent ?? "", f, rcvd ?? Array.Empty<string>());
        return Def.RcvdFor(types);
    }
}

/// <summary>Un moltiplicatore per modo lavorato in alcuni modi e mancante in altri (gruppi "CW", "PH", "DIG").</summary>
public sealed record OtherModeMult(string RuleId, string Label, string Value, string Band, List<string> WorkedModes, List<string> MissingModes)
{
    /// <summary>"IOTA EU-005 lavorata in CW su 20 m, manca in SSB".</summary>
    public string Message =>
        $"{Label} {Value} lavorata in {string.Join("/", WorkedModes.Select(ScoringEngine.ModeGroupName))}{(Band.Length > 0 ? $" su {Band} m" : "")}, manca in {string.Join("/", MissingModes.Select(ScoringEngine.ModeGroupName))}";
}
