// YA-CONTEST — GPL-3.0-or-later
// La protezione del sistema per password e chiavi, sulla strada di IP-DESK-CTRL (IC8TEM, GPL-3: Core/Identity.cs, KeyStore).
//   Windows: DPAPI dell'utente, la stessa di ProtectedData, chiamata direttamente (niente pacchetti; va anche su Windows 7).
//   macOS: una chiave a caso nel Portachiavi (comando security).
//   Linux, o Mac senza Portachiavi: la stessa chiave in un file che legge solo l'utente, mescolata con macchina e utente:
//   il profilo copiato su un altro PC non si apre.
// Chi non riesce a cifrare o ad aprire risponde null: non si ferma mai niente.
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace YaContest.Core.Data;

/// <summary>Chi custodisce le password.</summary>
public enum SecretGuard
{
    Windows,
    Keychain,
    /// <summary>Chiave in un file che legge solo l'utente.</summary>
    UserFile,
    /// <summary>Come sopra, ma il disco non ha permessi: il file lo leggono tutti.</summary>
    OpenFile,
    None,
}

public interface ISecretProtector
{
    SecretGuard Guard { get; }
    /// <summary>Il testo cifrato, su una riga e senza spazi; null se non si può.</summary>
    string? Protect(string plain);
    /// <summary>Null se non è di questo PC e di questo utente, o se è rovinato.</summary>
    string? Unprotect(string entry);
}

public static class SystemProtector
{
    public const string KeyFileName = "chiave-password.key";

    public static ISecretProtector For(string profile)
    {
        if (OperatingSystem.IsWindows()) return new WindowsProtector();
        var file = new SecretKeyFile(Path.Combine(profile, KeyFileName));
        return new KeyProtector(Who(), OperatingSystem.IsMacOS() ? new ISecretKeyStore[] { new MacKeychain(), file } : new ISecretKeyStore[] { file });
    }

    /// <summary>Questa macchina e questo utente. Non il nome del PC: si cambia, e le password non si aprirebbero più.</summary>
    static string Who()
    {
        foreach (var f in new[] { "/etc/machine-id", "/var/lib/dbus/machine-id" })
            try { if (File.Exists(f) && File.ReadAllText(f).Trim() is { Length: > 0 } id) return id + "|" + Environment.UserName; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return "|" + Environment.UserName;
    }
}

/// <summary>DPAPI: la chiave è di Windows, legata all'utente e al PC.</summary>
public sealed class WindowsProtector : ISecretProtector
{
    const string Tag = "w1:";
    const int NoWindow = 1;   // CRYPTPROTECT_UI_FORBIDDEN
    static readonly byte[] Salt = Encoding.UTF8.GetBytes("YA-CONTEST password v1");

    [StructLayout(LayoutKind.Sequential)]
    struct Blob { public int Size; public IntPtr Data; }

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool CryptProtectData(ref Blob data, string? description, ref Blob salt, IntPtr reserved, IntPtr prompt, int flags, out Blob result);
    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool CryptUnprotectData(ref Blob data, IntPtr description, ref Blob salt, IntPtr reserved, IntPtr prompt, int flags, out Blob result);
    [DllImport("kernel32.dll")]
    static extern IntPtr LocalFree(IntPtr p);

    public SecretGuard Guard => SecretGuard.Windows;
    public string? Protect(string plain) => Call(Encoding.UTF8.GetBytes(plain), true) is { } b ? Tag + Convert.ToBase64String(b) : null;

    public string? Unprotect(string entry)
    {
        if (!entry.StartsWith(Tag, StringComparison.Ordinal)) return null;
        byte[] b; try { b = Convert.FromBase64String(entry[Tag.Length..]); } catch (FormatException) { return null; }
        return Call(b, false) is { } p ? Encoding.UTF8.GetString(p) : null;
    }

    static unsafe byte[]? Call(byte[] data, bool protect)
    {
        if (data.Length == 0) return null;
        Blob res = default;
        try
        {
            fixed (byte* d = data, s = Salt)
            {
                var from = new Blob { Size = data.Length, Data = (IntPtr)d }; var salt = new Blob { Size = Salt.Length, Data = (IntPtr)s };
                bool ok = protect ? CryptProtectData(ref from, null, ref salt, IntPtr.Zero, IntPtr.Zero, NoWindow, out res)
                                  : CryptUnprotectData(ref from, IntPtr.Zero, ref salt, IntPtr.Zero, IntPtr.Zero, NoWindow, out res);
                if (!ok || res.Data == IntPtr.Zero) return null;
            }
            var b = new byte[res.Size]; Marshal.Copy(res.Data, b, 0, b.Length);
            return b;
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException) { return null; }
        finally { if (res.Data != IntPtr.Zero) LocalFree(res.Data); }
    }
}

/// <summary>Dove sta la chiave a caso (32 byte) quando il sistema non cifra da solo.</summary>
public interface ISecretKeyStore
{
    SecretGuard Guard { get; }
    /// <summary>Null se non c'è o adesso non si legge.</summary>
    byte[]? Read();
    /// <summary>La crea, la scrive e la rilegge; se intanto l'ha creata un'altra copia del programma vale quella. Null se non si può.</summary>
    byte[]? Create();
}

/// <summary>AES-256-GCM con una chiave custodita altrove.</summary>
public sealed class KeyProtector : ISecretProtector
{
    const string Tag = "k1:";
    const int NonceSize = 12, TagSize = 16;
    static readonly byte[] Salt = Encoding.UTF8.GetBytes("YA-CONTEST password v1");
    readonly string _who;
    readonly ISecretKeyStore[] _stores;
    readonly object _gate = new();
    List<(byte[] Key, ISecretKeyStore Store)>? _keys;

    /// <param name="who">Macchina e utente: con un altro valore la stessa chiave non apre niente.</param>
    /// <param name="stores">Il primo che risponde cifra; per aprire si provano tutti.</param>
    public KeyProtector(string who, params ISecretKeyStore[] stores) { _who = who; _stores = stores; }

    public SecretGuard Guard { get { lock (_gate) return Keys().Count > 0 ? _keys![0].Store.Guard : _failed ? SecretGuard.None : _stores[0].Guard; } }
    bool _failed;

    byte[] Mine(byte[] key) => HKDF.DeriveKey(HashAlgorithmName.SHA256, key, 32, Salt, Encoding.UTF8.GetBytes(_who));
    List<(byte[] Key, ISecretKeyStore Store)> Keys() =>
        _keys ??= _stores.Select(s => (Key: s.Read(), Store: s)).Where(x => x.Key != null).Select(x => (Mine(x.Key!), x.Store)).ToList();

    public string? Protect(string plain)
    {
        byte[] key;
        lock (_gate)
        {
            if (Keys().Count == 0)
                foreach (var s in _stores) if (s.Create() is { } made) { _keys!.Add((Mine(made), s)); break; }
            _failed = _keys!.Count == 0;
            if (_failed) return null;
            key = _keys[0].Key;
        }
        var p = Encoding.UTF8.GetBytes(plain); var r = new byte[NonceSize + TagSize + p.Length];
        RandomNumberGenerator.Fill(r.AsSpan(0, NonceSize));
        using var g = Gcm(key);
        g.Encrypt(r.AsSpan(0, NonceSize), p, r.AsSpan(NonceSize + TagSize), r.AsSpan(NonceSize, TagSize));
        return Tag + Convert.ToBase64String(r);
    }

    public string? Unprotect(string entry)
    {
        if (!entry.StartsWith(Tag, StringComparison.Ordinal)) return null;
        byte[] b; try { b = Convert.FromBase64String(entry[Tag.Length..]); } catch (FormatException) { return null; }
        if (b.Length < NonceSize + TagSize) return null;
        List<(byte[] Key, ISecretKeyStore Store)> keys; lock (_gate) keys = Keys().ToList();
        foreach (var (key, _) in keys)
            try
            {
                var p = new byte[b.Length - NonceSize - TagSize];
                using var g = Gcm(key);
                g.Decrypt(b.AsSpan(0, NonceSize), b.AsSpan(NonceSize + TagSize), b.AsSpan(NonceSize, TagSize), p);
                return Encoding.UTF8.GetString(p);
            }
            catch (CryptographicException) { }   // un'altra chiave, un altro PC o un testo rovinato
        return null;
    }

    static AesGcm Gcm(byte[] key) =>
#if NET8_0_OR_GREATER
        new(key, TagSize);
#else
        new(key);
#endif
}

/// <summary>La chiave in un file accanto alle impostazioni, leggibile solo dall'utente.</summary>
public sealed class SecretKeyFile : ISecretKeyStore
{
    readonly string _path;
    public SecretKeyFile(string path) => _path = path;
    public SecretGuard Guard => PrivateFile.IsPrivate(_path) ? SecretGuard.UserFile : SecretGuard.OpenFile;

    static byte[]? Parse(string t) { try { return Convert.FromBase64String(t.Trim()) is { Length: 32 } b ? b : null; } catch (FormatException) { return null; } }

    public byte[]? Read()
    {
        try { return File.Exists(_path) ? Parse(File.ReadAllText(_path)) : null; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }

    public byte[]? Create()
    {
        try
        {
            if (File.Exists(_path))
            {
                if (Parse(File.ReadAllText(_path)) is { } had) return had;
                File.Move(_path, $"{_path}.rovinata-{DateTime.UtcNow:yyyyMMdd-HHmmss}");   // non è una chiave: si mette da parte
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
            var tmp = $"{_path}.{Environment.ProcessId}.tmp";
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                PrivateFile.Restrict(tmp);   // prima di scriverci
                fs.Write(Encoding.ASCII.GetBytes(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)))); fs.Flush(true);
            }
            try { File.Move(tmp, _path, false); }
            catch (IOException) when (File.Exists(_path)) { File.Delete(tmp); }   // l'ha appena creata un'altra copia
            return Parse(File.ReadAllText(_path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return null; }
    }
}

/// <summary>La chiave nel Portachiavi di macOS, col comando security del sistema.</summary>
public sealed class MacKeychain : ISecretKeyStore
{
    const int NotFound = 44;   // errSecItemNotFound: solo allora se ne crea una
    const string Item = "-s YA-CONTEST -a impostazioni";
    readonly Func<string, string?, (int Exit, string Out)> _run;

    /// <param name="run">Argomenti e ingresso → codice d'uscita e testo; solo per le prove.</param>
    public MacKeychain(Func<string, string?, (int Exit, string Out)>? run = null) => _run = run ?? Run;
    public SecretGuard Guard => SecretGuard.Keychain;

    (int Exit, byte[]? Key) Find()
    {
        var (exit, text) = _run($"find-generic-password {Item} -w", null);
        try { return (exit, exit == 0 && Convert.FromHexString(text.Trim()) is { Length: 32 } k ? k : null); }
        catch (FormatException) { return (exit, null); }
    }

    public byte[]? Read() => Find().Key;

    public byte[]? Create()
    {
        var (exit, key) = Find();
        if (key != null || exit != NotFound) return key;   // chiuso a chiave o rifiutato: non si tocca
        // la chiave passa dall'ingresso del comando: fra gli argomenti la vedrebbero gli altri programmi
        _run("-i", $"add-generic-password {Item} -w {Convert.ToHexString(RandomNumberGenerator.GetBytes(32))}\n");
        return Find().Key;
    }

    static (int, string) Run(string args, string? input)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo("/usr/bin/security", args)
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true })!;
            var text = p.StandardOutput.ReadToEndAsync(); _ = p.StandardError.ReadToEndAsync();
            if (input != null) p.StandardInput.Write(input);
            p.StandardInput.Close();
            // il Portachiavi chiuso chiede la password in una finestra sua: si aspetta un po', poi si va avanti senza
            if (!p.WaitForExit(20_000)) { p.Kill(); return (-1, ""); }
            return (p.ExitCode, text.Wait(2000) ? text.Result : "");
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or IOException) { return (-1, ""); }
    }
}
