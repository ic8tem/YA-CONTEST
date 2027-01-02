// YA-CONTEST — GPL-3.0-or-later
// File EDI scritti dal programma e poi corretti a mano: si riconoscono dall'impronta (SHA-256) di ciò che il programma aveva scritto, tenuta
// in un file delle impostazioni e non nella cartella dei log da mandare.
using System.Security.Cryptography;
using System.Text.Json;

namespace YaContest.Core.Data;

public enum WrittenState
{
    /// <summary>Non c'è, è come l'aveva scritto il programma o è già uguale a quello nuovo: si scrive.</summary>
    Free,
    /// <summary>L'ha cambiato qualcun altro: prima si chiede.</summary>
    Changed,
    /// <summary>Cambiato a mano, e l'operatore ha già detto di tenerlo così com'è adesso.</summary>
    Kept,
}

public sealed class WrittenFiles
{
    public const int Max = 1000;

    public sealed class Entry { public string Ours { get; set; } = ""; public string Kept { get; set; } = ""; public DateTime WhenUtc { get; set; } }

    readonly string _store;
    readonly Dictionary<string, Entry> _m;

    public WrittenFiles(string store)
    {
        _store = store; _m = new(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        try { foreach (var (k, v) in JsonSerializer.Deserialize<Dictionary<string, Entry>>(File.ReadAllText(store)) ?? new()) _m[k] = v; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }   // non si sa niente: si guardano le date
    }

    static string Hash(byte[] d) => Convert.ToHexString(SHA256.HashData(d));

    /// <param name="next">Ciò che si sta per scrivere.</param>
    /// <param name="report">Rapporto del controllo, scritto sempre dopo i file EDI: per quelli di una versione di prima, senza impronta, un file
    /// più nuovo del rapporto è stato cambiato a mano.</param>
    public WrittenState Check(string file, byte[] next, string? report = null)
    {
        file = Path.GetFullPath(file);
        if (!File.Exists(file)) return WrittenState.Free;
        var now = Hash(File.ReadAllBytes(file));
        if (now == Hash(next)) return WrittenState.Free;
        if (_m.TryGetValue(file, out var e)) return now == e.Ours ? WrittenState.Free : now == e.Kept ? WrittenState.Kept : WrittenState.Changed;
        return report != null && File.Exists(report) && File.GetLastWriteTimeUtc(file) <= File.GetLastWriteTimeUtc(report).AddSeconds(2) ? WrittenState.Free : WrittenState.Changed;
    }

    /// <summary>Scrive il file e ne ricorda l'impronta.</summary>
    public void Write(string file, byte[] data, DateTime nowUtc)
    {
        file = Path.GetFullPath(file);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllBytes(file, data);
        _m[file] = new Entry { Ours = Hash(data), WhenUtc = nowUtc };
    }

    /// <summary>L'operatore tiene il suo: finché non lo cambia di nuovo non si chiede più e non si riscrive.</summary>
    public void Keep(string file, DateTime nowUtc)
    {
        file = Path.GetFullPath(file);
        if (!_m.TryGetValue(file, out var e)) _m[file] = e = new Entry();
        e.Kept = Hash(File.ReadAllBytes(file)); e.WhenUtc = nowUtc;
    }

    public void Save()
    {
        foreach (var k in _m.OrderByDescending(x => x.Value.WhenUtc).Skip(Max).Select(x => x.Key).ToList()) _m.Remove(k);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_store))!);
        var tmp = _store + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_m)); File.Move(tmp, _store, true);
    }
}
