// YA-CONTEST — GPL-3.0-or-later
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core.Data;

/// <summary>
/// Formato binario Master.dta (CT/K1EA, N1MM, Win-Test): standard di fatto per il "check partial".
/// <para>Struttura (verificata sui file reali Master/ITA/JA/USVE/EU/VHF):</para>
/// <list type="bullet">
/// <item>intestazione di 1370 int32 little-endian: 37×37 = 1369 offset di inizio "bucket" più un offset finale (= lunghezza del file);</item>
/// <item>alfabeto di 37 simboli: A–Z (0–25), 0–9 (26–35), '/' (36); bucket(c1,c2) = idx(c1)·37 + idx(c2);</item>
/// <item>ogni bucket contiene, terminati da NUL, i nominativi che contengono la coppia adiacente c1c2
///   (una sola volta per coppia distinta), in ordine alfabetico DECRESCENTE (ordinale ASCII);</item>
/// <item>alcuni file mettono in testa ai bucket una voce "fissa" (es. la voce di versione VERyyyymmdd o
///   il nominativo dell'autore): <see cref="PinnedFirst"/> le conserva per riprodurre il file byte per byte.</item>
/// </list>
/// Variante VHF (MasterVHF.dta): ogni voce è nominativo + locatore a 6 caratteri concatenati (es. F6BYVJN28AK).
/// </summary>
public sealed class MasterDta
{
    public const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789/";
    public const int Symbols = 37;
    public const int BucketCount = Symbols * Symbols;   // 1369
    public const int HeaderInts = BucketCount + 1;      // 1370

    static readonly Regex VerRx = new(@"^VER\d{8}$", RegexOptions.Compiled);
    static readonly Regex VhfRx = new(@"^(?<call>[A-Z0-9/]{3,}?)(?<loc>[A-R]{2}[0-9]{2}[A-X]{2})$", RegexOptions.Compiled);

    /// <summary>Insieme dei nominativi unici (esclusa la voce di versione).</summary>
    public SortedSet<string> Calls { get; } = new(StringComparer.Ordinal);
    /// <summary>Voce di versione "VERyyyymmdd" se presente, altrimenti null.</summary>
    public string? Version { get; set; }
    /// <summary>Voci che nel file originale stanno in testa ai propri bucket fuori dall'ordine decrescente.</summary>
    public List<string> PinnedFirst { get; } = new();

    public static int SymbolIndex(char c)
    {
        if (c >= 'A' && c <= 'Z') return c - 'A';
        if (c >= 'a' && c <= 'z') return c - 'a';
        if (c >= '0' && c <= '9') return 26 + c - '0';
        return c == '/' ? 36 : -1;
    }

    public static string BucketName(int bucket) => $"{Alphabet[bucket / Symbols]}{Alphabet[bucket % Symbols]}";

    /// <summary>Bucket (coppie adiacenti distinte) in cui compare una voce.</summary>
    public static IEnumerable<int> BucketsOf(string call)
    {
        var seen = new HashSet<int>();
        for (int i = 0; i + 1 < call.Length; i++)
        {
            int a = SymbolIndex(call[i]), b = SymbolIndex(call[i + 1]);
            if (a < 0 || b < 0) continue;
            int k = a * Symbols + b;
            if (seen.Add(k)) yield return k;
        }
    }

    public static MasterDta Load(string path) => Read(File.ReadAllBytes(path));

    public static MasterDta Read(byte[] data)
    {
        if (data.Length < HeaderInts * 4) throw new InvalidDataException("Master.dta troppo corto");
        var offs = new int[HeaderInts];
        for (int i = 0; i < HeaderInts; i++) offs[i] = BitConverter.ToInt32(data, i * 4);
        if (!BitConverter.IsLittleEndian) for (int i = 0; i < HeaderInts; i++) offs[i] = System.Buffers.Binary.BinaryPrimitives.ReverseEndianness(offs[i]);
        var m = new MasterDta();
        var pinned = new HashSet<string>(StringComparer.Ordinal);
        var all = new HashSet<string>(StringComparer.Ordinal);
        for (int b = 0; b < BucketCount; b++)
        {
            int start = offs[b], end = offs[b + 1];
            if (start < HeaderInts * 4 || end > data.Length || end < start) throw new InvalidDataException($"Master.dta: offset non valido nel bucket {b}");
            string? prev = null; string? first = null; int idx = 0;
            int p = start;
            while (p < end)
            {
                int z = Array.IndexOf(data, (byte)0, p, end - p);
                if (z < 0) z = end;
                if (z > p)
                {
                    var s = Encoding.Latin1.GetString(data, p, z - p);
                    all.Add(s);
                    if (idx == 0) first = s;
                    else if (idx == 1 && first != null && string.CompareOrdinal(first, s) < 0) pinned.Add(first);
                    prev = s; idx++;
                }
                p = z + 1;
            }
        }
        foreach (var s in all)
        {
            if (VerRx.IsMatch(s)) m.Version = s; else m.Calls.Add(s);
        }
        m.PinnedFirst.AddRange(pinned.OrderBy(x => x, StringComparer.Ordinal));
        return m;
    }

    /// <summary>Scrive il file. Le voci di <see cref="PinnedFirst"/> vanno in testa ai loro bucket, come nell'originale.</summary>
    public byte[] ToBytes()
    {
        var entries = new HashSet<string>(StringComparer.Ordinal);
        foreach (var c in Calls) { var u = c.Trim().ToUpperInvariant(); if (u.Length > 0) entries.Add(u); }
        if (!string.IsNullOrEmpty(Version)) entries.Add(Version!);
        var pins = PinnedFirst.Where(entries.Contains).ToList();
        var pinSet = new HashSet<string>(pins, StringComparer.Ordinal);
        var buckets = new List<string>[BucketCount];
        for (int i = 0; i < BucketCount; i++) buckets[i] = new List<string>();
        foreach (var e in entries) if (!pinSet.Contains(e)) foreach (var b in BucketsOf(e)) buckets[b].Add(e);
        using var ms = new MemoryStream();
        var header = new int[HeaderInts];
        ms.Position = HeaderInts * 4;
        for (int b = 0; b < BucketCount; b++)
        {
            header[b] = (int)ms.Position;
            buckets[b].Sort((x, y) => string.CompareOrdinal(y, x));
            var head = pins.Where(p => BucketsOf(p).Contains(b));
            foreach (var s in head.Concat(buckets[b]))
            {
                var bytes = Encoding.Latin1.GetBytes(s);
                ms.Write(bytes, 0, bytes.Length); ms.WriteByte(0);
            }
        }
        header[BucketCount] = (int)ms.Position;
        ms.Position = 0;
        foreach (var h in header) { var hb = BitConverter.GetBytes(h); if (!BitConverter.IsLittleEndian) Array.Reverse(hb); ms.Write(hb, 0, 4); }
        return ms.ToArray();
    }

    public void Save(string path) => File.WriteAllBytes(path, ToBytes());

    public static MasterDta FromCalls(IEnumerable<string> calls, string? version = null)
    {
        var m = new MasterDta { Version = version };
        foreach (var c in calls) { var u = c.Trim().ToUpperInvariant(); if (u.Length > 0 && !u.StartsWith("#")) m.Calls.Add(u); }
        return m;
    }

    /// <summary>Separa una voce MasterVHF (nominativo + locatore a 6) in nominativo e locatore. Se non c'è locatore, Locator è "".</summary>
    public static (string Call, string Locator) SplitVhf(string entry)
    {
        var u = entry.Trim().ToUpperInvariant();
        var m = VhfRx.Match(u);
        return m.Success ? (m.Groups["call"].Value, m.Groups["loc"].Value) : (u, "");
    }

    /// <summary>Combina nominativo e locatore come in MasterVHF.dta.</summary>
    public static string JoinVhf(string call, string locator) => call.Trim().ToUpperInvariant() + (locator ?? "").Trim().ToUpperInvariant();

    /// <summary>Per i file VHF: nominativo → locatori (un nominativo può comparire con più locatori).</summary>
    public Dictionary<string, List<string>> VhfLocators()
    {
        var d = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in Calls)
        {
            var (c, l) = SplitVhf(e);
            if (l.Length == 0) continue;
            if (!d.TryGetValue(c, out var list)) d[c] = list = new List<string>();
            if (!list.Contains(l)) list.Add(l);
        }
        return d;
    }
}
