// YA-CONTEST — GPL-3.0-or-later
// File di un'attivazione, uno per ogni mia referenza: ADIF per POTA, WWFF e castelli DCI, CSV V2 per il SOTA. Li manda l'operatore: qui si
// scrivono soltanto. Campi da docs.pota.app (ADIF for POTA), WWFF Global Rules 5.10 e FAQ del DCI, letti il 2/1/2027; il CSV V2 viene dal
// forum ufficiale del SOTA, perché la pagina del sito non si è potuta leggere.
using System.Globalization;
using System.Text;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Un file pronto per il sito (o il coordinatore) di un programma.</summary>
/// <param name="Left">QSO lasciati fuori: doppi per il programma, o con un ripetitore.</param>
public sealed record ActivationFile(ActivationRef Ref, string FileName, string Text, int Qsos, int Left);

public static class ActivationFiles
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    /// <summary>Dove si manda il log di un programma.</summary>
    public static (string Url, string How) Site(RefProgram p) => p switch
    {
        RefProgram.Pota => ("https://pota.app", "si carica dal tuo profilo sul sito POTA"),
        RefProgram.Sota => ("https://www.sotadata.org.uk", "si carica da attivatore sul sito SOTA"),
        RefProgram.Wwff => ("https://wwff.co", "si manda al coordinatore WWFF del tuo paese"),
        _ => ("https://www.diplomaradio.it", "entro 7 giorni, con foto e modulo; controlla prima il nome del file"),
    };

    /// <summary>
    /// I file di tutto il log: uno per referenza, e per POTA, SOTA e WWFF uno per giorno UTC, così chi passa la mezzanotte ha due attivazioni
    /// distinte. I QSO annullati restano fuori.
    /// </summary>
    /// <param name="own">Le referenze del log, per i QSO che non ne hanno di scritte.</param>
    /// <returns>I file, e le referenze per cui non se ne può fare uno.</returns>
    public static (List<ActivationFile> Files, List<string> Without) Build(IEnumerable<Qso> log, StationInfo me, string? own, string version)
    {
        var all = log.Where(q => !q.XQso).OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).SelectMany(q => Activation.Mine(q, own).Select(r => (Q: q, R: r))).ToList();
        var files = new List<ActivationFile>();
        foreach (var g in all.Where(x => x.R.Program is not (RefProgram.Unknown or RefProgram.Wca)).GroupBy(x => x.R))
            foreach (var day in g.Select(x => x.Q).GroupBy(q => g.Key.Program == RefProgram.Dci ? default : q.TimeUtc.Date))
            {
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase); var l = day.ToList();
                var ok = l.Where(q => Activation.Valid(g.Key.Program, q) && (Activation.DupeKey(g.Key.Program, q) is not { } k || seen.Add(k))).ToList();
                if (ok.Count == 0) continue;
                files.Add(new(g.Key, FileName(g.Key, me.Call, day.Key, l.SelectMany(q => Activation.Mine(q, own)).FirstOrDefault(r => r.Program == RefProgram.Wca)),
                    g.Key.Program == RefProgram.Sota ? Csv(ok, me, g.Key) : Adif(ok, me, g.Key, version), ok.Count, l.Count - ok.Count));
            }
        var without = all.Where(x => x.R.Program == RefProgram.Unknown).Select(x => x.R.Code).Distinct().Select(c => $"«{c}»: non so di quale programma è").ToList();
        if (!files.Any(f => f.Ref.Program == RefProgram.Dci)) without.AddRange(all.Where(x => x.R.Program == RefProgram.Wca).Select(x => x.R.Code).Distinct().Select(c => $"{c}: la referenza WCA va insieme a quella DCI"));
        return (files, without);
    }

    static string Safe(string s) => s.Trim().ToUpperInvariant().Replace('/', '-');

    static string FileName(ActivationRef r, string call, DateTime day, ActivationRef? wca) => r.Program switch
    {
        RefProgram.Wwff => $"{Safe(call)}@{r.Code}{day.ToString("yyyyMMdd", Inv)}.adi",   // regole WWFF: callsign@referenceYYYYMMDD
        RefProgram.Dci => $"{r.Code[4..]}_{Safe(call)}_01{(wca == null ? "" : $"-({wca.Code})")}.adi".ToLowerInvariant(),   // 01: numero dell'attivazione, da correggere a mano
        RefProgram.Sota => $"{Safe(call)}_{Safe(r.Code)}_{day.ToString("yyyyMMdd", Inv)}.csv",
        _ => $"{Safe(call)}@{r.Code.Replace('@', '_')}-{day.ToString("yyyyMMdd", Inv)}.adi",
    };

    static string Adif(List<Qso> log, StationInfo me, ActivationRef r, string version)
    {
        var sb = new StringBuilder("YA-CONTEST: attivazione " + r.Name + " " + r.Code + "\r\n");
        void F(string n, string? v) => AdifWriter.F(sb, n, v);
        F("ADIF_VER", "3.1.4"); F("PROGRAMID", "YA-CONTEST"); F("PROGRAMVERSION", version); sb.Append("<EOH>\r\n");
        foreach (var q in log)
        {
            var their = Activation.Theirs(q).Where(x => x.Program == r.Program).Select(x => x.Code).ToList();
            if (their.Count == 0) their.Add("");
            // POTA: un record per ogni parco del corrispondente; negli altri programmi ne vale uno
            foreach (var t in r.Program == RefProgram.Pota ? their : their.Take(1))
            {
                F("STATION_CALLSIGN", (q.Station.Length > 0 ? q.Station : me.Call).ToUpperInvariant()); F("OPERATOR", q.Operator.Trim().ToUpperInvariant());
                F("CALL", q.Call.ToUpperInvariant()); F("QSO_DATE", q.TimeUtc.ToString("yyyyMMdd", Inv)); F("TIME_ON", q.TimeUtc.ToString("HHmmss", Inv));
                F("BAND", AdifWriter.AdifBand(q.Band)); if (q.FreqKHz > 0) F("FREQ", (q.FreqKHz / 1000).ToString("0.000###", Inv));
                var (m, s) = AdifWriter.AdifMode(q);
                F("MODE", m); if (m != "SSB") F("SUBMODE", s);   // USB e LSB non sono un modo per i programmi
                F("PROP_MODE", q.PropMode); F("RST_SENT", q.SentRst); F("RST_RCVD", q.RcvdRst);
                F("MY_SIG", r.Name); F("MY_SIG_INFO", r.Code);
                if (r.Program == RefProgram.Wwff) F("MY_WWFF_REF", r.Code);
                if (t.Length > 0) { F("SIG", r.Name); F("SIG_INFO", t); if (r.Program == RefProgram.Wwff) F("WWFF_REF", t); }
                if (r.Program == RefProgram.Dci) F("COMMENT", r.Code);   // l'ADIF non ha un campo per i castelli
                sb.Append("<EOR>\r\n");
            }
        }
        return sb.ToString();
    }

    /// <summary>V2, mio nominativo, mia cima, data, ora, banda, modo, nominativo, cima del corrispondente, commento (vuoto).</summary>
    static string Csv(List<Qso> log, StationInfo me, ActivationRef r)
    {
        var sb = new StringBuilder();
        foreach (var q in log)
            sb.Append(string.Join(",", "V2", (q.Station.Length > 0 ? q.Station : me.Call).ToUpperInvariant(), r.Code, q.TimeUtc.ToString("dd'/'MM'/'yyyy", Inv), q.TimeUtc.ToString("HHmm", Inv),
                SotaBand(q.Band), q.Mode is Mode.CW or Mode.SSB or Mode.FM or Mode.AM ? q.Mode.ToString() : "DATA", q.Call.ToUpperInvariant(),
                Activation.Theirs(q).FirstOrDefault(x => x.Program == RefProgram.Sota)?.Code ?? "", "")).Append("\r\n");
        return sb.ToString();
    }

    static string SotaBand(string b) => b switch
    {
        "160" => "1.8MHz", "80" => "3.5MHz", "60" => "5MHz", "40" => "7MHz", "30" => "10MHz", "20" => "14MHz", "17" => "18MHz", "15" => "21MHz", "12" => "24MHz", "10" => "28MHz",
        "6" => "50MHz", "4" => "70MHz", "2" => "144MHz", "1.25m" => "220MHz", "70cm" => "433MHz", "33cm" => "900MHz", "23cm" => "1240MHz", "13cm" => "2.3GHz", "9cm" => "3.4GHz",
        "6cm" => "5.6GHz", "3cm" => "10GHz", "1.2cm" => "24GHz", "6mm" => "47GHz", "4mm" => "76GHz", _ => b,
    };
}
