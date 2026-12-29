// YA-CONTEST — GPL-3.0-or-later
// Verifica dei nominativi trovati dagli skimmer (CW, RTTY, scopio, audio) in giro per la banda, prima di metterli in band
// map. Un nominativo conosciuto (MASTER.SCP, call history, log, cluster, chat) è verificato. Uno sconosciuto si mostra come
// «da verificare» solo se è stato ripetuto o chiama CQ; diventa verificato quando lo si risente più volte nel tempo.
// Le copie sbagliate di una stazione già verificata sulla stessa frequenza («IK1ABC» letto «IK1AB» o «IT1ABC») si scartano.
namespace YaContest.Rtty.Cw;

public enum CallVerdict { Rejected, ToCheck, Verified }

public sealed class CallVerifier
{
    sealed class Entry { public string Call = "", Mode = ""; public double KHz; public DateTime First, Last; public int Hits; public bool Ok; }
    readonly List<Entry> _l = new();

    /// <summary>Distanza (kHz) entro cui due segnali sono la stessa stazione.</summary>
    public double SameKHz { get; set; } = 0.3;
    /// <summary>Dopo quanto si dimentica una stazione che non si sente più.</summary>
    public TimeSpan Forget { get; set; } = TimeSpan.FromMinutes(15);
    /// <summary>Volte e tempo per cui uno sconosciuto risentito uguale sulla stessa frequenza diventa verificato.</summary>
    public int HitsToVerify { get; set; } = 3;
    public TimeSpan TimeToVerify { get; set; } = TimeSpan.FromSeconds(60);

    /// <param name="known">true = in un elenco; false = in nessuno; null = nessun elenco caricato (contano solo le ripetizioni).</param>
    /// <param name="wrong">Nominativi già mostrati sulla stessa frequenza che ora risultano copie sbagliate di questo.</param>
    public CallVerdict Check(string call, string mode, double kHz, bool? known, bool prefixOk, bool repeated, bool calling, DateTime now, out List<string> wrong)
    {
        wrong = new();
        if (!prefixOk) return CallVerdict.Rejected;
        _l.RemoveAll(e => now - e.Last > Forget);
        var near = _l.Where(e => e.Mode == mode && Math.Abs(e.KHz - kHz) <= SameKHz).ToList();
        var me = near.FirstOrDefault(e => e.Call == call);
        // copia sbagliata di chi è già lì: vale solo se quella stazione è verificata e questo nominativo non è in un elenco
        if (known != true && me?.Ok != true && near.Any(e => e.Ok && Similar(e.Call, call))) return CallVerdict.Rejected;
        if (me == null) _l.Add(me = new Entry { Call = call, Mode = mode, First = now, Last = DateTime.MinValue });
        if ((now - me.Last).TotalSeconds >= 5) me.Hits++;   // la stessa chiamata non conta due volte
        me.KHz = kHz; me.Last = now;
        me.Ok |= known == true || known == null && repeated || me.Hits >= HitsToVerify && now - me.First >= TimeToVerify;
        if (!me.Ok) return repeated || calling && known == null || me.Hits >= 2 ? CallVerdict.ToCheck : CallVerdict.Rejected;
        var ok = me;
        foreach (var e in near) if (e != ok && !e.Ok && Similar(call, e.Call)) { wrong.Add(e.Call); _l.Remove(e); }
        return CallVerdict.Verified;
    }

    /// <summary>Verificato in questo momento su qualunque frequenza.</summary>
    public bool IsVerified(string call) => _l.Any(e => e.Ok && e.Call == call);

    public void Clear() => _l.Clear();

    /// <summary>Una copia dell'altro con un errore: una lettera diversa, persa o in più, oppure un pezzo iniziale o finale.</summary>
    public static bool Similar(string a, string b)
    {
        if (a == b) return false;
        if (a.Length < b.Length) (a, b) = (b, a);
        if (b.Length >= 3 && (a.StartsWith(b, StringComparison.Ordinal) || a.EndsWith(b, StringComparison.Ordinal)))
            return !(a.Length > b.Length && a[b.Length] == '/' && a.StartsWith(b, StringComparison.Ordinal));   // IK1ABC e IK1ABC/P sono due cose diverse
        if (a.Length - b.Length > 1) return false;
        int i = 0; while (i < b.Length && a[i] == b[i]) i++;
        int off = a.Length == b.Length ? 1 : 0;
        return string.CompareOrdinal(a, i + 1, b, i + off, a.Length) == 0;
    }
}
