// YA-CONTEST — GPL-3.0-or-later
// Banco di prova da console per i test end-to-end: usa le stesse classi dell'app (ContestSession,
// ScoringEngine, CabrilloWriter, AdifWriter, EdiWriter, CsvWriter) senza finestre.
// Serve dove i selettori di file di Avalonia non si possono pilotare sotto Xvfb (menu File › Esporta).
//
// Uso: dotnet run -- <cartella dati (data/)> <cartella uscita> [log.yalog contestId call locator]...
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;

var dataDir = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "data");
var outDir = args.Length > 1 ? args[1] : Path.Combine(Path.GetTempPath(), "ya-e2e-out");
Directory.CreateDirectory(outDir);
var cty = CtyDat.Load(Path.Combine(dataDir, "cty.dat"));
var defs = ContestDefinition.LoadFolder(Path.Combine(dataDir, "contests"));
ContestDefinition Def(string id) => defs.First(d => d.Id == id);
int fails = 0;
void Check(bool ok, string what) { Console.WriteLine((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }
StationInfo Me(string call, string loc, string prov = "RM") => new() { Call = call, Locator = loc, CqZone = 15, ItuZone = 28, Province = prov, AriAsc = "C08", Name = "Test", Email = "test@example.invalid" };
string Tmp(string name) { var p = Path.Combine(outDir, name); if (File.Exists(p)) File.Delete(p); return p; }
Qso NewQso(ContestSession s, string call, string band, double khz, Mode mode, params string[] rcvd)
{
    var q = new Qso { TimeUtc = DateTime.UtcNow, FreqKHz = khz, Band = band, Mode = mode, Call = call, RcvdExch = rcvd, IsRun = true, Operator = s.Me.Call };
    q.SentNr = s.NextSerial(band); q.SentExch = s.Engine.SentExchange(q.SentNr, mode); q.SentRst = "599";
    return q;
}

// ---------------------------------------------------------------- 1. modifica + annulla (come QsoEditDialog.Apply)
{
    var f = Tmp("edit_undo.yalog");
    var s = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    var q = s.Add(NewQso(s, "DL1ABC", "20", 14025, Mode.CW, "599", "14"));
    // QsoEditDialog.Apply modifica l'oggetto del log (row.Q) e poi chiama Update
    q.Call = "DL2ABC";
    s.Update(q);
    s.Undo();
    Check(s.Log[0].Call == "DL1ABC", $"annulla modifica in memoria: atteso DL1ABC, trovato {s.Log[0].Call}");
    var s2 = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    Check(s2.Log[0].Call == "DL1ABC", $"annulla modifica dopo riapertura: atteso DL1ABC, trovato {s2.Log[0].Call}");
}

// ---------------------------------------------------------------- 2. progressivo dopo una cancellazione
{
    var f = Tmp("serial.yalog");
    var s = new ContestSession(Def("CQWPXCW"), Me("IU0TEST", "JN61FW"), cty, f);
    for (int i = 0; i < 10; i++) s.Add(NewQso(s, $"DL{i}ABC", "20", 14025, Mode.CW, "599", (100 + i).ToString()));
    s.Delete(s.Log[4].Id);   // l'operatore cancella il QSO 5 (era un errore)
    var next = s.NextSerial("20");
    var used = s.Log.Select(x => x.SentNr).ToHashSet();
    Check(!used.Contains(next), $"progressivo dopo cancellazione: il prossimo è {next:000}, già inviato a {s.Log.FirstOrDefault(x => x.SentNr == next)?.Call}");
}

// ---------------------------------------------------------------- 3. riga troncata da crash + ripresa
{
    var f = Tmp("crash.yalog");
    var s = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    for (int i = 0; i < 20; i++) s.Add(NewQso(s, $"K{i}AA", "20", 14025, Mode.CW, "599", "5"));
    File.AppendAllText(f, "{\"Op\":\"add\",\"Q\":{\"Id\":21,\"Call\":\"TRONC");   // scrittura interrotta
    var s2 = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    Check(s2.Log.Count == 20, $"ripresa con riga troncata: {s2.Log.Count} QSO (attesi 20)");
    var q = s2.Add(NewQso(s2, "W1AW", "20", 14025, Mode.CW, "599", "5"));
    var s3 = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    Check(s3.Log.Count == 21 && s3.Log.Any(x => x.Call == "W1AW"), $"QSO dopo la riga troncata riletto: {s3.Log.Count} QSO (attesi 21) — l'ultima riga del file era senza a capo");
    Check(s2.Undo() == true, "annulla subito dopo la ripresa (stessa sessione)");
}

// ---------------------------------------------------------------- 4. esportazioni dai log veri della simulazione
for (int a = 2; a + 3 < args.Length; a += 4)
{
    var (logPath, id, call, loc) = (args[a], args[a + 1], args[a + 2], args[a + 3]);
    var me = Me(call, loc);
    var s = new ContestSession(Def(id), me, cty, logPath);
    var log = s.Log.OrderBy(q => q.TimeUtc).ToList();
    Console.WriteLine($"--- {id} {call}: {log.Count} QSO, {s.Qtcs.Count} QTC, punteggio {s.Score.Score}");
    var co = new CabrilloOptions
    {
        Contest = s.Def.Cabrillo.Length > 0 ? s.Def.Cabrillo : s.Def.Id, ClaimedScore = s.Score.Score, CreatedBy = "YA-CONTEST e2e",
        ExactVhfFrequency = s.Def.Distance != null, Location = "DX", ModeCodes = new Dictionary<string, string>(s.Def.CabrilloModes, StringComparer.OrdinalIgnoreCase),
        PointsColumn = s.Def.CabrilloPoints,
    };
    var cab = CabrilloWriter.Write(me, co, log, s.Qtcs);
    File.WriteAllText(Path.Combine(outDir, $"{id}_{call}.log"), cab);
    var qsoLines = cab.Split('\n').Count(l => l.StartsWith("QSO:"));
    Check(qsoLines == log.Count, $"Cabrillo {id}: {qsoLines} righe QSO: (attese {log.Count})");
    var qtcLines = cab.Split('\n').Count(l => l.StartsWith("QTC:"));
    if (s.Qtcs.Count > 0) Check(qtcLines == s.Qtcs.Count, $"Cabrillo {id}: {qtcLines} righe QTC: (attese {s.Qtcs.Count})");
    var back = CabrilloReader.Parse(cab);
    Check(back.Qsos.Count == log.Count, $"Cabrillo {id} riletto: {back.Qsos.Count} QSO");
    var adi = AdifWriter.Write(me, new AdifOptions { ContestId = s.Def.Cabrillo, ProgramVersion = "e2e" }, log);
    File.WriteAllText(Path.Combine(outDir, $"{id}_{call}.adi"), adi);
    var adiBack = AdifReader.Parse(adi);
    Check(adiBack.Count == log.Count, $"ADIF {id} riletto: {adiBack.Count} QSO");
    Check(adiBack.Zip(log).All(p => p.First.Call == p.Second.Call && p.First.Band == p.Second.Band), $"ADIF {id}: nominativi e bande coincidono");
    File.WriteAllText(Path.Combine(outDir, $"{id}_{call}.csv"), CsvWriter.Write(log));
    if (s.Def.Distance != null)
    {
        var edi = EdiWriter.WriteAll(me, new EdiOptions { TName = s.Def.Name, StartDate = log.FirstOrDefault()?.TimeUtc, EndDate = log.LastOrDefault()?.TimeUtc, RCall = call }, log);
        foreach (var (band, text) in edi) File.WriteAllText(Path.Combine(outDir, $"{id}_{call}_{band}.edi"), text, Encoding.Latin1);
        Check(edi.Count > 0, $"EDI {id}: {edi.Count} file ({string.Join(",", edi.Keys)})");
        foreach (var (band, text) in edi)
        {
            var recs = text.Split('\n').SkipWhile(l => !l.StartsWith("[QSORecords")).Skip(1).TakeWhile(l => !l.StartsWith("[END")).Count(l => l.Trim().Length > 0);
            Check(recs == log.Count(q => q.Band == band), $"EDI {id} banda {band}: {recs} righe QSO (attese {log.Count(q => q.Band == band)})");
        }
    }
}

// ---------------------------------------------------------------- 5. tempi con un log grande (ogni QSO ricalcola tutto)
{
    var f = Tmp("big.yalog");
    var s = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    var calls = new[] { "DL", "F", "G", "EA", "OK", "SP", "YU", "LZ", "UA", "W", "JA", "VK", "PY", "LU", "ZS", "OH", "SM", "ON", "PA", "HB9" };
    var sw = Stopwatch.StartNew();
    var marks = new List<string>();
    for (int i = 0; i < 3000; i++)
    {
        var t0 = sw.Elapsed;
        s.Add(NewQso(s, $"{calls[i % calls.Length]}{i % 9 + 1}{(char)('A' + i / 26 % 26)}{(char)('A' + i % 26)}{(char)('A' + i / 676 % 26)}", "20", 14025, Mode.CW, "599", "14"));
        if (i is 499 or 999 or 1999 or 2999) marks.Add($"QSO {i + 1}: {(sw.Elapsed - t0).TotalMilliseconds:0.0} ms per Add");
    }
    foreach (var m in marks) Console.WriteLine("INFO " + m);
    var t1 = Stopwatch.StartNew();
    for (int i = 0; i < 20; i++) s.Engine.Evaluate(NewQso(s, "ZZ9ZZ", "20", 14025, Mode.CW, "599", "14"), s.Log);
    Console.WriteLine($"INFO Evaluate (a ogni tasto nel campo nominativo) con 3000 QSO: {t1.Elapsed.TotalMilliseconds / 20:0.0} ms");
    var t2 = Stopwatch.StartNew();
    var s2 = new ContestSession(Def("CQWWCW"), Me("IU0TEST", "JN61FW"), cty, f);
    Console.WriteLine($"INFO riapertura log da 3000 QSO: {t2.Elapsed.TotalMilliseconds:0} ms");
}

Console.WriteLine(fails == 0 ? "TUTTO OK" : $"{fails} controlli falliti");
return fails == 0 ? 0 : 1;
