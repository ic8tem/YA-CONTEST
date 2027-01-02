// YA-CONTEST — GPL-3.0-or-later
// Chiave e firma degli aggiornamenti (docs/PUBBLICARE.md):
//   dotnet run --project tools/firma -- crea                       una volta sola: crea la coppia di chiavi d'uso
//   dotnet run --project tools/firma -- crea-riserva --chiave <file>   una volta sola: crea la coppia di riserva, su una chiavetta
//   dotnet run --project tools/firma -- firma <SHA256SUMS.txt>     a ogni versione: scrive SHA256SUMS.txt.sig e lo ricontrolla
//                                                                    e a ogni pacchetto delle regole: SHA256SUMS-regole-N.txt
//   dotnet run --project tools/firma -- controlla [--chiave <file>]    la chiave privata si apre ed è una delle due del programma; non firma niente
//   opzioni: --chiave <file della chiave privata>   --pubblica <file della chiave pubblica>
// La chiave pubblica di riserva sta accanto a quella d'uso, con «-riserva» nel nome: il programma accetta la firma di una delle due.
// ECDSA P-256 con SHA-256; il .sig è il base64 della firma DER. La chiave privata è PKCS#8 cifrata con una password e sta fuori
// dal repository, che è pubblico: il programma rifiuta le cartelle che ne fanno parte.
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

const int MinPassword = 12;
try { return Run(args); }
catch (Problema p) { Console.Error.WriteLine("ERRORE: " + p.Message); return 1; }
catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Console.Error.WriteLine("ERRORE: " + e.Message); return 1; }

static int Run(string[] args)
{
    string? priv = null, pub = null;
    var resto = new List<string>();
    for (int i = 0; i < args.Length; i++)
        if (args[i] is "--chiave" or "--pubblica")
        {
            if (i + 1 == args.Length) throw new Problema($"dopo {args[i]} serve un file");
            if (args[i] == "--chiave") priv = args[++i]; else pub = args[++i];
        }
        else resto.Add(args[i]);
    if (resto is ["crea-riserva"] && priv == null) throw new Problema("di' dove mettere la chiave di riserva, lontano da quella d'uso: --chiave E:\\chiave-riserva.pem (E: è la chiavetta)");
    priv = Path.GetFullPath(priv ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "YA-CONTEST-chiave", "chiave-privata.pem"));

    if (resto is ["crea"]) { Crea(priv, Path.GetFullPath(pub ?? Pubblica()), null); return 0; }
    if (resto is ["crea-riserva"]) { var uso = Path.GetFullPath(pub ?? Pubblica()); Crea(priv, Riserva(uso), uso); return 0; }
    if (resto is ["firma", var somme]) { Firma(priv, Path.GetFullPath(pub ?? Pubblica()), Path.GetFullPath(somme)); return 0; }
    if (resto is ["controlla"]) { Controlla(priv, Path.GetFullPath(pub ?? Pubblica())); return 0; }
    Console.Error.WriteLine("Uso:  firma crea | crea-riserva | firma <SHA256SUMS.txt> | controlla   [--chiave <file>] [--pubblica <file>]");
    return 2;
}

// uso: null per la chiave d'uso; per quella di riserva la chiave pubblica d'uso, che deve esserci già
static void Crea(string priv, string pub, string? uso)
{
    if (uso != null && Leggi(uso) == null) throw new Problema($"{uso} non c'è: prima si crea la chiave d'uso (firma crea), poi quella di riserva");
    if (InGit(priv) is { } g) throw new Problema($"{priv} è dentro il repository {g}: la chiave privata finirebbe su GitHub. Scegli un'altra cartella.");
    if (File.Exists(priv)) throw new Problema($"{priv} c'è già: non la sostituisco. Chi ha il programma accetta solo gli aggiornamenti firmati con quella chiave.");
    if (File.Exists(pub) && File.ReadAllText(pub).Trim().Length > 0)
        throw new Problema($"{pub} c'è già: una chiave nuova renderebbe inutili gli aggiornamenti di chi ha già il programma (docs/PUBBLICARE.md, «Ho perso la chiave»).");

    Console.WriteLine($"La chiave privata va in: {priv}");
    Console.WriteLine($"Scegli una password di almeno {MinPassword} caratteri (mentre scrivi non si vede niente).");
    var pw = Password("Password: ");
    if (pw.Length < MinPassword) throw new Problema($"password troppo corta: servono almeno {MinPassword} caratteri");
    if (Password("Ancora una volta: ") != pw) throw new Problema("le due password sono diverse: non ho creato niente");

    using var k = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    var pem = k.ExportEncryptedPkcs8PrivateKeyPem(pw, new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 600_000));
    var pubPem = k.ExportSubjectPublicKeyInfoPem();
    Directory.CreateDirectory(Path.GetDirectoryName(priv)!);
    var o = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write };
    if (!OperatingSystem.IsWindows()) o.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
    using (var w = new StreamWriter(priv, new UTF8Encoding(false), o)) w.Write(pem + "\n");

    // prima di scrivere la pubblica: la privata si riapre dal disco con la password e corrisponde
    using (var k2 = Apri(priv, pw))
        if (k2.ExportSubjectPublicKeyInfoPem() != pubPem) throw new Problema("la chiave riletta dal disco non è quella creata");
    Directory.CreateDirectory(Path.GetDirectoryName(pub)!);
    File.WriteAllText(pub, pubPem + "\n");

    Console.WriteLine($"Fatto. Chiave pubblica: {pub}");
    if (uso != null)
    {
        Console.WriteLine("Questa è la chiave di riserva: non si usa mai, serve solo se perdi quella d'uso. Togli la chiavetta e conservala lontano dal PC,");
        Console.WriteLine("con la password su carta in un altro posto. Sul PC non deve restarne una copia.");
    }
    else Console.WriteLine("Adesso copia la chiave privata su una chiavetta e segna la password su carta: se le perdi non c'è modo di rifarle.");
}

static void Firma(string priv, string pub, string somme)
{
    if (!File.Exists(somme)) throw new Problema($"{somme} non c'è");
    if (!File.Exists(priv)) throw new Problema($"la chiave privata {priv} non c'è (se sta altrove: --chiave <file>)");
    if (Leggi(pub) == null) throw new Problema($"la chiave pubblica {pub} non c'è");

    // si firma solo un elenco di impronte, e si fa vedere di che versione è
    var dati = File.ReadAllBytes(somme);
    var righe = Encoding.UTF8.GetString(dati).Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(r => r.TrimEnd('\r')).ToList();
    var nomi = new List<string>();
    foreach (var r in righe)
    {
        var m = Regex.Match(r, @"^[0-9a-f]{64} [ *]([A-Za-z0-9][A-Za-z0-9._+-]*)$");
        if (!m.Success) throw new Problema($"{somme} non è un elenco di impronte: «{(r.Length > 60 ? r[..60] + "…" : r)}»");
        nomi.Add(m.Groups[1].Value);
    }
    if (nomi.Count == 0) throw new Problema($"{somme} è vuoto");
    if (nomi.Distinct().Count() != nomi.Count) throw new Problema($"{somme} ha due righe per lo stesso file");
    Console.WriteLine($"Firmo {Cosa(nomi, somme)}.");

    byte[] firma;
    using (var k = Apri(priv, Password("Password della chiave: ")))
        firma = k.SignData(dati, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
    var sig = somme + ".sig";
    File.WriteAllText(sig, Convert.ToBase64String(firma) + "\n");

    // ricontrollo: dai file su disco, con le chiavi pubbliche che stanno nel programma
    string? quale;
    try { quale = Quale(pub, File.ReadAllBytes(somme), Convert.FromBase64String(File.ReadAllText(sig))); }
    catch { File.Delete(sig); throw; }
    if (quale == null) { File.Delete(sig); throw new Problema($"la chiave privata non è quella di {pub}: il programma rifiuterebbe questa firma. Non ho lasciato nessun file."); }
    Console.WriteLine($"Firma buona, con la chiave {quale}: {sig}");
    Console.WriteLine("Carica questo file nella bozza su GitHub, poi premi «Publish release».");
}

// che cosa si sta per firmare: una versione del programma, o un pacchetto delle regole dei contest (uno solo, mai insieme al programma)
static string Cosa(List<string> nomi, string somme)
{
    if (nomi.Count == 1 && Regex.Match(nomi[0], @"^YA-CONTEST-regole-([1-9]\d*)\.zip$") is { Success: true } regole) return $"le REGOLE DEI CONTEST, pacchetto {regole.Groups[1].Value}";
    var versioni = nomi.Select(n => Regex.Match(n, @"^ya-contest[-_](\d+\.\d+\.\d+)[-_.]", RegexOptions.IgnoreCase).Groups[1].Value).Distinct().ToList();
    if (versioni.Count != 1 || versioni[0].Length == 0) throw new Problema($"{somme} non è di una sola versione di YA-CONTEST: {string.Join(", ", versioni.Select(v => v.Length == 0 ? "nome sconosciuto" : v))}");
    return $"YA-CONTEST {versioni[0]}, {nomi.Count} file";
}

// prova con una firma finta: serve ogni tanto per la chiave di riserva, che non si usa mai
static void Controlla(string priv, string pub)
{
    if (!File.Exists(priv)) throw new Problema($"la chiave privata {priv} non c'è (se sta altrove: --chiave <file>)");
    var dati = Encoding.UTF8.GetBytes("prova della chiave");
    byte[] firma;
    using (var k = Apri(priv, Password("Password della chiave: "))) firma = k.SignData(dati, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
    Console.WriteLine($"Chiave e password a posto: è la chiave {Quale(pub, dati, firma) ?? throw new Problema("la chiave si apre, ma non è nessuna delle due del programma")}.");
}

// la chiave pubblica che riconosce la firma: «d'uso», «di riserva» o null
static string? Quale(string pub, byte[] dati, byte[] firma)
{
    foreach (var (file, nome) in new[] { (pub, "d'uso"), (Riserva(pub), "di riserva") })
    {
        if (Leggi(file) is not { } pem) continue;
        try
        {
            using var p = ECDsa.Create();
            p.ImportFromPem(pem);
            if (p.VerifyData(dati, firma, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence)) return nome;
        }
        catch (Exception e) when (e is ArgumentException or CryptographicException) { throw new Problema($"{file} non è una chiave pubblica"); }
    }
    return null;
}

static string? Leggi(string pub) => File.Exists(pub) && File.ReadAllText(pub) is { } t && t.Trim().Length > 0 ? t : null;

// chiave-aggiornamenti.pub -> chiave-aggiornamenti-riserva.pub, nella stessa cartella
static string Riserva(string pub) => Path.Combine(Path.GetDirectoryName(pub)!, Path.GetFileNameWithoutExtension(pub) + "-riserva" + Path.GetExtension(pub));

static ECDsa Apri(string priv, string pw)
{
    var k = ECDsa.Create();
    try { k.ImportFromEncryptedPem(File.ReadAllText(priv), pw); return k; }
    catch (Exception e) when (e is CryptographicException or ArgumentException) { k.Dispose(); throw new Problema("password sbagliata, o file della chiave rovinato"); }
}

// packaging/chiave-aggiornamenti.pub del repository da cui si lancia il programma
static string Pubblica()
{
    foreach (var da in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        for (var d = new DirectoryInfo(da); d != null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "packaging", "note-release.md"))) return Path.Combine(d.FullName, "packaging", "chiave-aggiornamenti.pub");
    throw new Problema("non trovo il repository di YA-CONTEST: lancia il comando da lì, o indica --pubblica <file>");
}

// cartella del repository git che contiene il file, o null. «.git» è un file nei worktree; i collegamenti si seguono.
static string? InGit(string file)
{
    var visti = new HashSet<string>();
    var da = new Stack<DirectoryInfo>();
    da.Push(new DirectoryInfo(Path.GetDirectoryName(file)!));
    while (da.Count > 0)
        for (DirectoryInfo? d = da.Pop(); d != null && visti.Add(d.FullName); d = d.Parent)
        {
            var g = Path.Combine(d.FullName, ".git");
            if (Directory.Exists(g) || File.Exists(g)) return d.FullName;
            // la radice del disco non è mai un collegamento, e su Windows chiederlo dà errore
            if (d.Parent != null && d.Exists && d.ResolveLinkTarget(true) is DirectoryInfo vero) da.Push(vero);
        }
    return null;
}

// senza eco; se l'ingresso non è la tastiera (prove) si legge una riga
static string Password(string testo)
{
    Console.Write(testo);
    if (Console.IsInputRedirected) { Console.WriteLine(); return Console.ReadLine() ?? ""; }
    var sb = new StringBuilder();
    while (true)
    {
        var t = Console.ReadKey(true);
        if (t.Key == ConsoleKey.Enter) { Console.WriteLine(); return sb.ToString(); }
        if (t.Key == ConsoleKey.Backspace) { if (sb.Length > 0) sb.Length--; }
        else if (!char.IsControl(t.KeyChar)) sb.Append(t.KeyChar);
    }
}

sealed class Problema(string m) : Exception(m);
