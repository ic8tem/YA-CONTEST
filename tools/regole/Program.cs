// Regole dei contest: pacchetto da pubblicare e controllo dei regolamenti cambiati (docs/PUBBLICARE.md). Lo usano i lavori di GitHub.
//   dotnet run --project tools/regole -- controlla                      le definizioni sono a posto? Scrive il numero del pacchetto
//   dotnet run --project tools/regole -- pacchetto <uscita> [prima.zip] zip, impronte e nota (<uscita>/nota.md, fuori dalla cartella «file»)
//   dotnet run --project tools/regole -- regolamenti <stato.json> <rapporto.md> [visti…]   legge i regolamenti sul sito di ogni contest
//   «visti»: identificativi dei contest già riguardati che non vanno corretti, o «tutti»
//   opzione comune: --progetto <cartella>, se non si è già dentro il progetto
// GPL-3.0-or-later
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Net;
using YaContest.Core.Update;

Console.OutputEncoding = new UTF8Encoding(false);
var a = args.ToList(); var root = ".";
if (a.IndexOf("--progetto") is var p and >= 0) { root = a[p + 1]; a.RemoveRange(p, 2); }
var data = RulesData.FromFolder(Path.Combine(root, "data"));
var program = Version.Parse(XDocument.Load(Path.Combine(root, "Directory.Build.props")).Descendants("Version").First().Value.Trim());
try
{
    switch (a.FirstOrDefault())
    {
        case "controlla" when a.Count == 1: return Check();
        case "pacchetto" when a.Count is 2 or 3: return Pack(a[1], a.ElementAtOrDefault(2));
        case "regolamenti" when a.Count >= 3: return await Regulations(a[1], a[2], a.Skip(3).ToList());
        default: Console.Error.WriteLine("uso: regole controlla | pacchetto <uscita> [prima.zip] | regolamenti <stato.json> <rapporto.md> [visti…]"); return 2;
    }
}
catch (Exception ex) when (ex is UpdateRefusedException or IOException or HttpRequestException) { Console.Error.WriteLine("::error::" + ex.Message); return 1; }

int Check()
{
    var bad = data.Problems(program);
    foreach (var b in bad) Console.Error.WriteLine("::error title=Regole dei contest::" + b);
    if (bad.Count == 0) Console.WriteLine($"{data.Contests.Count} contest e {data.Lists.Count} elenchi a posto, pacchetto {data.Manifest.Number}");
    return bad.Count == 0 ? 0 : 1;
}

int Pack(string outDir, string? before)
{
    if (Check() != 0) return 1;
    int n = data.Manifest.Number; var files = Path.Combine(outDir, "file"); Directory.CreateDirectory(files);
    var zip = data.ToZip();
    File.WriteAllBytes(Path.Combine(files, RulesBundle.ZipName(n)), zip);
    File.WriteAllText(Path.Combine(files, RulesBundle.SumsName(n)), $"{Convert.ToHexString(SHA256.HashData(zip)).ToLowerInvariant()}  {RulesBundle.ZipName(n)}\n");
    var t = new StringBuilder($"Regole dei contest per YA-CONTEST {data.Manifest.MinProgram} o più nuovo. **Non è una versione del programma e non c'è niente da scaricare**: YA-CONTEST le prende da solo (Aiuto › Regole dei contest).\n\n");
    if (before == null) t.Append($"Primo pacchetto: {data.Contests.Count} contest.\n");
    else
    {
        var old = RulesData.FromZip(File.ReadAllBytes(before));
        string Row(string id) => (data.Contest(id) ?? old.Contest(id)) is { } j ? $"- {ContestDefinition.FromJson(j).Name} (`{id}`)" + (data.Contest(id) == null ? ": tolto" : old.Contest(id) == null ? ": nuovo" : "") : "- " + id;
        var changed = RulesData.Changed(old, data);
        t.Append(changed.Count == 0 ? $"Nessun contest cambiato dal pacchetto {old.Manifest.Number}.\n" : $"Cambiati dal pacchetto {old.Manifest.Number}:\n\n{string.Join("\n", changed.Select(Row))}\n");
    }
    File.WriteAllText(Path.Combine(outDir, "nota.md"), t.ToString());
    Console.WriteLine(t);
    return 0;
}

async Task<int> Regulations(string statePath, string reportPath, List<string> seen)
{
    var store = RulesWatcher.Store.Load(statePath); bool first = store.Hashes.Count == 0;
    var defs = data.AllContests().ToDictionary(c => c.Id, c => LogRules.Of(0, c.Text, data.List));
    store.Review.RemoveAll(x => seen.Contains("tutti") || seen.Contains(x.ContestId, StringComparer.OrdinalIgnoreCase));
    var list = defs.Values.Select(r => r.Definition()).Where(d => d.RulesUrl.Length > 0).Select(d => (d.Id, d.Name, d.RulesUrl)).ToList();
    var w = new RulesWatcher { Pause = TimeSpan.FromSeconds(double.TryParse(Environment.GetEnvironmentVariable("PAUSA"), out var s) ? s : 2) };
    var res = await w.CheckAsync(list, store);
    store.Update(defs.ToDictionary(d => d.Key, d => d.Value.Fingerprint), store.LastCheckUtc);
    store.Save(statePath);
    // testo della segnalazione: solo nomi e indirizzi delle definizioni
    if (Environment.GetEnvironmentVariable("SEGNALAZIONE") is { Length: > 0 } dir)
    {
        var (body, comment) = RulesIssue.Compose(store.Review, list.ToDictionary(d => d.Id, d => (d.Name, d.RulesUrl)), store.LastChanged.Select(c => c.ContestId).ToList(), store.LastCheckUtc);
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "corpo.md"), body); File.WriteAllText(Path.Combine(dir, "commento.md"), comment);
    }

    var t = new StringBuilder($"## Regolamenti dei contest, {store.LastCheckUtc:dd/MM/yyyy}\n\n");
    if (first) t.Append("Primo controllo: registrata la situazione di partenza. I cambiati si vedono dal prossimo.\n");
    else if (store.Review.Count == 0) t.Append("Nessun regolamento da riguardare.\n");
    else
    {
        t.Append($"**{store.Review.Count} da riguardare.** La pagina è diversa da prima: può essere una regola o solo una data. Un contest esce da questo elenco quando la sua definizione in `data/contests` viene corretta, o scrivendone l'identificativo in «Già riguardati» (Actions › regolamenti › Run workflow).\n\n");
        foreach (var r in store.Review.OrderByDescending(r => r.SinceUtc).ThenBy(r => r.Name)) t.Append($"- {r.Name} (`{r.ContestId}`), dal {r.SinceUtc:dd/MM/yyyy}: {r.Url}\n");
    }
    void Others(string status, string title)
    {
        var l = res.Where(r => r.Status == status).ToList();
        if (l.Count > 0) t.Append($"\n<details><summary>{title}: {l.Count}</summary>\n\n{string.Join("\n", l.Select(r => $"- {r.Name} (`{r.ContestId}`): {r.Url}{(r.Detail.Length > 0 ? " — " + r.Detail : "")}"))}\n\n</details>\n");
    }
    Others("errore", "Pagine che non rispondono"); Others("variabile", "Pagine diverse a ogni lettura, da guardare a mano"); Others("vietato", "Siti che non vogliono essere letti dai programmi"); Others("escluso", "Siti esclusi");
    File.WriteAllText(reportPath, t.ToString());
    Console.WriteLine(t);
    return 0;
}
