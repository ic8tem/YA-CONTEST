// YA-CONTEST — GPL-3.0-or-later
// Invio dei QSO a LoTW con TQSL (il programma dell'ARRL, che firma il log col certificato dell'operatore): si prepara un ADIF
// con i soli campi che servono e si chiama tqsl dalla riga di comando. YA-CONTEST non vede mai certificato e password.
// Opzioni ed esiti: https://lotw.arrl.org/lotw-help/cmdline/
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using YaContest.Core.Export;
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Net;

/// <summary>Una «Station Location» di TQSL: nome e nominativo.</summary>
public sealed record LotwLocation(string Name, string Call);

/// <summary>Esito di TQSL. Uploaded: i QSO risultano su LoTW (inviati ora o già inviati prima).</summary>
public sealed record LotwResult(int Code, string Message, string Output)
{
    /// <summary>0 tutto inviato · 9 e 14 inviati i nuovi, gli altri c'erano già o erano fuori dalle date del certificato.</summary>
    public bool Uploaded => Code is 0 or 9 or 14;
}

public static class LotwUploader
{
    /// <summary>Il programma tqsl: percorso indicato, o i posti di serie. Null se non c'è.</summary>
    public static string? FindTqsl(string? configured = null)
    {
        if (!string.IsNullOrWhiteSpace(configured)) return File.Exists(configured) ? configured : null;
        var list = new List<string>();
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            foreach (var v in new[] { "ProgramFiles(x86)", "ProgramFiles" })
            { if (Environment.GetEnvironmentVariable(v) is { Length: > 0 } d) list.Add(Path.Combine(d, "TrustedQSL", "tqsl.exe")); }
        else
        {
            list.Add("/Applications/tqsl.app/Contents/MacOS/tqsl"); list.Add("/Applications/TrustedQSL/tqsl.app/Contents/MacOS/tqsl");
            list.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "").Split(':').Where(d => d.Length > 0).Append("/usr/bin").Append("/usr/local/bin").Select(d => Path.Combine(d, "tqsl")));
        }
        return list.FirstOrDefault(File.Exists);
    }

    static string StationDataPath => RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
        ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TrustedQSL", "station_data")
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".tqsl", "station_data");

    /// <summary>Le Station Location create in TQSL.</summary>
    public static List<LotwLocation> Locations(string? path = null)
    {
        path ??= StationDataPath;
        try { return File.Exists(path) ? ParseLocations(File.ReadAllText(path)) : new(); } catch { return new(); }
    }

    public static List<LotwLocation> ParseLocations(string xml) => XDocument.Parse(xml).Descendants("StationData")
        .Select(e => new LotwLocation((string?)e.Attribute("name") ?? "", ((string?)e.Element("CALL") ?? "").Trim().ToUpperInvariant()))
        .Where(l => l.Name.Length > 0).ToList();

    /// <summary>ADIF per TQSL: solo quello che LoTW confronta (niente scambi, note o dati dell'operatore).</summary>
    /// <param name="group">Log di un gruppo: <paramref name="myCall"/> è chi ha fatto i QSO e vale sempre.</param>
    public static string BuildAdif(string myCall, IEnumerable<Qso> qsos, bool group = false)
    {
        var sb = new StringBuilder("YA-CONTEST LoTW\r\n<ADIF_VER:5>3.1.4 <PROGRAMID:10>YA-CONTEST <EOH>\r\n");
        void F(string n, string v) { if (v.Length > 0) sb.Append('<').Append(n).Append(':').Append(v.Length.ToString(CultureInfo.InvariantCulture)).Append('>').Append(v).Append(' '); }
        foreach (var q in qsos.OrderBy(q => q.TimeUtc))
        {
            var (mode, sub) = q.Mode == Mode.DIGI ? AdifWriter.AdifMode(q) : AdifWriter.AdifMode(q.Mode);
            F("CALL", q.Call.ToUpperInvariant());
            F("QSO_DATE", q.TimeUtc.ToString("yyyyMMdd", CultureInfo.InvariantCulture)); F("TIME_ON", q.TimeUtc.ToString("HHmmss", CultureInfo.InvariantCulture));
            F("BAND", AdifWriter.AdifBand(q.Band.Length > 0 ? q.Band : Band.FromKHz(q.FreqKHz)?.Name ?? ""));
            if (q.FreqKHz > 0) F("FREQ", (q.FreqKHz / 1000).ToString("0.000###", CultureInfo.InvariantCulture));
            F("MODE", mode); F("SUBMODE", sub);
            if (q.PropMode is { } prop and not "SAT") F("PROP_MODE", prop);   // col satellite LoTW vuole anche quale
            F("STATION_CALLSIGN", (q.Station.Length > 0 && !group ? q.Station : myCall).ToUpperInvariant());
            sb.Append("<EOR>\r\n");
        }
        return sb.ToString();
    }

    /// <summary>-d niente finestra delle date, -u firma e invia, -a compliant salta i doppioni e i QSO fuori certificato, -x esce alla fine.</summary>
    public static string[] Arguments(string location, string adifPath) => new[] { "-d", "-u", "-a", "compliant", "-x", "-l", location, adifPath };

    /// <summary>Firma e invia con TQSL. TQSL può chiedere in una sua finestra la password del certificato.</summary>
    public static async Task<LotwResult> UploadAsync(string tqsl, string location, string myCall, IReadOnlyCollection<Qso> qsos, CancellationToken ct = default, bool group = false)
    {
        if (PracticeLog.Silent) throw new InvalidOperationException(PracticeLog.WhyNotSent);
        var file = Path.Combine(Path.GetTempPath(), $"ya-contest-lotw-{Guid.NewGuid():N}.adi");
        try
        {
            File.WriteAllText(file, BuildAdif(myCall, qsos, group), new UTF8Encoding(false));
            var psi = new ProcessStartInfo(tqsl) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true, RedirectStandardOutput = true };
            foreach (var a in Arguments(location, file)) psi.ArgumentList.Add(a);
            using var p = Process.Start(psi) ?? throw new InvalidOperationException("tqsl non parte");
            var err = p.StandardError.ReadToEndAsync(); var std = p.StandardOutput.ReadToEndAsync();
            try { await p.WaitForExitAsync(ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { try { p.Kill(); } catch { } throw; }
            return Parse(p.ExitCode, await err.ConfigureAwait(false) + await std.ConfigureAwait(false));
        }
        finally { try { File.Delete(file); } catch { } }
    }

    static readonly Regex FinalRx = new(@"Final Status:\s*(.*?)\s*\((\d+)\)", RegexOptions.Compiled);

    /// <summary>L'ultima riga di TQSL è «Final Status: descrizione (codice)»; se manca vale il codice d'uscita.</summary>
    public static LotwResult Parse(int exitCode, string output)
    {
        var m = FinalRx.Matches(output).LastOrDefault();
        int code = m != null ? int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : exitCode;
        return new LotwResult(code, code switch
        {
            0 => "inviati",
            1 => "invio annullato in TQSL",
            2 => "LoTW ha rifiutato il log",
            3 => "risposta inattesa di LoTW: riprova più tardi",
            4 => "errore di TQSL",
            5 => "errore della libreria di TQSL (Station Location o certificato)",
            6 or 7 => "TQSL non riesce ad aprire il file",
            8 => "nessun QSO elaborato: già inviati, o fuori dalle date del certificato",
            9 or 14 => "inviati i nuovi; gli altri c'erano già o sono fuori dalle date del certificato",
            10 => "comando non riconosciuto da TQSL: aggiorna TQSL",
            11 => "LoTW non raggiungibile: controlla la rete",
            13 => "archivio degli invii di TQSL occupato: chiudi TQSL e riprova",
            15 => "password del certificato sbagliata",
            _ => $"errore {code}",
        }, output.Trim());
    }
}
