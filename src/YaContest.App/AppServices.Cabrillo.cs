// YA-CONTEST — GPL-3.0-or-later
// Cabrillo pronto per l'invio: categoria e punteggio che conta davvero (CategoryAdvisor), controlli (CabrilloCheck), indirizzo e
// scadenza. La finestra è CabrilloWindow; il file si scrive solo quando l'operatore preme Salva.
using System.Text;
using YaContest.Core.Contest;
using YaContest.Core.Export;

namespace YaContest.App;

/// <summary>Il Cabrillo del contest aperto, col suo controllo.</summary>
public sealed class CabrilloPackage
{
    public string Title { get; init; } = "";
    public string FileName { get; init; } = "";
    public string Text { get; init; } = "";
    public string Category { get; init; } = "";
    /// <summary>Null se il controllo della categoria è spento.</summary>
    public CategoryReport? Report { get; init; }
    public long ClaimedScore { get; init; }
    public long LogScore { get; init; }
    /// <summary>Ore ammesse superate (HF): il punteggio delle sole ore ammesse e quello con tutti i QSO; null = non superate, o conto spento.</summary>
    public AllowedHours? Hours { get; init; }
    public long HoursScore { get; init; }
    public long AllHoursScore { get; init; }
    public List<EdiFinding> Findings { get; init; } = new();
    public DateTime? DeadlineUtc { get; init; }
    public LogSubmission? Submission { get; init; }
    public string RulesUrl { get; init; } = "";
}

public sealed partial class AppServices
{
    static bool IsEdi(ContestDefinition d) => string.Equals(d.LogFormat, "edi", StringComparison.OrdinalIgnoreCase);

    /// <summary>«Quale categoria?» sul contest aperto; null se non si riesce a calcolare.</summary>
    /// <param name="only">Solo i QSO e i QTC delle ore ammesse; null = tutti.</param>
    public CategoryReport? CategoryReportFor(ContestSession s, AllowedHours? only = null)
    {
        try
        {
            var c = Category();
            // contest con log EDI: la categoria è la sezione scelta
            if (IsEdi(s.Def) && s.Def.Rules?.Categories.FirstOrDefault(r => r.Id == _s.EdiSectionFor(s.Def.Id)) is { } sec) c = CategoryAdvisor.FromRule(sec, c);
            var log = s.LogOf(_s.Station.Call); var qtcs = s.Qtcs.ToList();
            return CategoryAdvisor.Build(OwnEngine(s), only?.Keep(log) ?? log, only?.Keep(qtcs) ?? qtcs, c);
        }
        catch (Exception ex) { Diagnostics.Write("Quale categoria", ex); return null; }
    }

    /// <summary>Superate le ore ammesse in HF: il limite e il punteggio delle sole ore ammesse, nella categoria scelta se <paramref name="rep"/> la controlla.</summary>
    (AllowedHours Hours, long Score)? HoursClaim(ContestSession s, CategoryReport? rep)
    {
        if (!_s.AllowedHoursScore || s.AllowedHoursScore(RulesCategory(s)) is not { } h) return null;
        if (rep is not { Current.Outside: > 0 }) return (h, h.Score.Score);
        return CategoryReportFor(s, h) is { } only ? (h, only.Current.Score) : null;
    }

    /// <summary>Il motore per il log di chi opera adesso: in un gruppo solo i suoi QSO.</summary>
    ScoringEngine OwnEngine(ContestSession s) => s.Engine.Group == null ? s.Engine : s.Engine.Alone(_s.Station);

    /// <summary>L'operatore passa a un'altra categoria: cambia banda e modo (e la sezione EDI) nei dati di questo contest.</summary>
    public void SwitchCategory(CategoryOption o, Action after)
    {
        if (_w.Session is not { } s || _w.Refused()) return;
        var h = _s.HeaderFor(s.Def.Id);
        h.Category = ContestCategory.With(h.Category, o.Band, o.Mode);
        if (IsEdi(s.Def) && o.InRules) h.EdiSection = o.RuleId;
        _s.Save();
        _w.ApplyHeader(after);
        _w.Toast("Categoria: " + _s.Category);
    }

    CabrilloOptions CabrilloOptionsFor(ContestSession s)
    {
        var o = new CabrilloOptions
        {
            Contest = s.Def.Cabrillo.Length > 0 ? s.Def.Cabrillo : s.Def.Id, Category = Category(), ClaimedScore = s.Score.Score,
            CreatedBy = "YA-CONTEST " + Version, ExactVhfFrequency = s.Def.Distance != null,
            Location = CabrilloLocation(),
            ModeCodes = new Dictionary<string, string>(s.Def.CabrilloModes, StringComparer.OrdinalIgnoreCase),
            // chi ha fatto ogni QSO: due trasmettitori, o run e mult dove la definizione ammette la stazione mult (CQ WW, Russian DX…)
            TransmitterId = s.Def.Id.StartsWith("WRTC") || _s.Category.ToUpperInvariant().Contains("MULTI-TWO") || Category() is { Operator: "MULTI-OP", Transmitter: "TWO" }
                || RulesForContest(s.Def, RulesCategory(s)).LogsTransmitter,
            PointsColumn = s.Def.CabrilloPoints, V2 = s.Def.CabrilloV2,
            // RST davanti allo scambio solo se il contest lo prevede (non Sweepstakes, Field Day, NAQP, QSO party...)
            SentRst = s.Def.Sent.Count == 0 || s.Def.Sent.Values.Any(l => l.Contains("rst")),
            RcvdRst = s.Def.Rcvd.Count == 0 || s.Def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "rst")),
            // "eu031" → "EU-031" solo se il contest ha un campo IOTA (i VK Shires "NA4" restano così)
            IotaForm = s.Def.Sent.Values.Any(l => l.Contains("iota")) || s.Def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "iota")),
            Grid4 = s.Def.Sent.Values.Any(l => l.Contains("locator4")) && !s.Def.Sent.Values.Any(l => l.Contains("locator")),
            RcvdExchOf = s.Engine.RcvdWithPaddedSerials,   // progressivo ricevuto "7" → "007"
        };
        if (s.Def.Cabrillo == "CQ-WW-RTTY")
        {
            // CQ WW RTTY: zona + stato/provincia per W/VE, «DX» per tutti gli altri (cqwwrtty.com/cabrillo.htm)
            static IList<string> Dx(IList<string> f) { var l = f.ToList(); if (l.Count == 2) l.Add("DX"); return l; }
            o.SentFields = q => Dx(CabrilloWriter.DefaultSent(q, o));
            o.RcvdFields = q => Dx(CabrilloWriter.DefaultRcvd(q, o));
        }
        if (s.Def.Cabrillo == "RSGB-IOTA")
            o.ExtraHeaders.Add(new("CATEGORY-DXPEDITION", _s.Category.ToUpperInvariant().Contains("NON-DXPEDITION") || !_s.Category.ToUpperInvariant().Contains("DXPEDITION") ? "NON-DXPEDITION" : "DXPEDITION"));
        return o;
    }

    /// <summary>Prepara (in memoria) il Cabrillo del contest aperto e lo controlla; null se non c'è un contest aperto.</summary>
    /// <param name="allHours">Superate le ore ammesse, dichiara lo stesso il punteggio di tutti i QSO.</param>
    public CabrilloPackage? BuildCabrillo(bool allHours = false)
    {
        if (_w.Session is not { } s) return null;
        var share = OwnCalls.Share(s.Engine, s.Log, _s.Station.Call);   // un Cabrillo ha un nominativo solo
        var log = share.Qsos.OrderBy(q => q.TimeUtc).ToList();
        var o = CabrilloOptionsFor(s);
        var rep = _s.CategoryCheck ? CategoryReportFor(s) : null;
        if (rep != null) o.ClaimedScore = rep.Current.Score;
        long all = o.ClaimedScore ?? 0;
        var hrs = HoursClaim(s, rep);
        if (hrs is { } hc && !allHours) o.ClaimedScore = hc.Score;   // i QSO restano tutti nel file
        var period = ContestPeriod.Find(s.Def, RulesCategory(s), log, s.StartOverrideUtc);
        List<EdiFinding> f;
        try { f = CabrilloCheck.Check(OwnEngine(s), _s.Station, log, o, RulesCategory(s), period, s.Qtcs); }
        catch (Exception ex)
        {
            Diagnostics.Write("Controllo Cabrillo", ex);   // il controllo non deve impedire di salvare
            f = new() { new EdiFinding(EdiSeverity.Warning, "", null, "", "Controllo non riuscito: " + ErrorText.Of(ex)) };
        }
        if (share.Left.Length > 0) f.Insert(0, new EdiFinding(EdiSeverity.Warning, "", null, "", share.Left + " Passa all'altro operatore per fare il suo file"));
        return new CabrilloPackage
        {
            Title = $"{s.Def.Name} — {_s.Station.Call}", Category = _s.Category,
            FileName = LogNames.Export(_s.Station.Call, _s.Station.Locator, s.Def.Id, log.FirstOrDefault()?.TimeUtc ?? DateTime.UtcNow) + ".log",
            Text = CabrilloWriter.Write(_s.Station, o, log, s.Qtcs), Report = rep, ClaimedScore = o.ClaimedScore ?? 0, LogScore = s.Score.Score, Findings = f,
            Hours = hrs?.Hours, HoursScore = hrs?.Score ?? 0, AllHoursScore = all,
            DeadlineUtc = period is { } p ? ContestPeriod.Deadline(s.Def, p.End) : null, Submission = s.Def.Rules?.Submission, RulesUrl = s.Def.RulesUrl,
        };
    }

    /// <summary>«Salva con nome» del Cabrillo preparato; vero se il file è stato scritto.</summary>
    public async Task<bool> SaveCabrilloAsync(CabrilloPackage p, Avalonia.Platform.Storage.IStorageProvider from)
    {
        if (!await SaveText(p.FileName, "Cabrillo", "*.log;*.cbr", p.Text, from)) return false;
        if (_w.Session is { } s && s.Log.Any(q => q.Counts && s.Engine.IsMine(q) && !s.IsSent("lotw", q)))
            _w.Toast("Cabrillo salvato. I QSO per LoTW e QRZ: File › Invia i QSO a LoTW e QRZ");
        return true;
    }
}
