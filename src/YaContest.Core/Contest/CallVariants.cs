// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>
/// IK1ABC e IK1ABC/P (/QRP, /M, /A): per i contest sono stazioni diverse, ma spesso è un nominativo copiato a metà. Prefissi e
/// suffissi che dicono un altro paese, un'altra area o il mare (DL/IK1ABC, IK1ABC/4, /MM) restano fuori: lì cambia davvero.
/// </summary>
public static class CallVariants
{
    static readonly string[] Suffixes = { "/P", "/QRP", "/M", "/A" };

    /// <summary>Il nominativo senza /P, /QRP, /M e /A in fondo.</summary>
    public static string Base(string call)
    {
        var c = (call ?? "").Trim().ToUpperInvariant();
        while (Suffixes.FirstOrDefault(s => c.Length > s.Length && c.EndsWith(s, StringComparison.Ordinal)) is { } s) c = c[..^s.Length];
        return c;
    }

    public static bool AreVariants(string a, string b) =>
        !a.Trim().Equals(b.Trim(), StringComparison.OrdinalIgnoreCase) && Base(a) == Base(b);
}
