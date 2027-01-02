// YA-CONTEST — GPL-3.0-or-later
// Riflesso dell'aereo da proporre: il più forte che arriva fra 2 e 15 minuti, il tempo di scriverlo in chat e di mettersi d'accordo.
// Un minuto prima c'è l'avviso a video. Qui si sceglie e basta: l'antenna e la radio non si muovono, in chat non parte niente.
namespace YaContest.Vhf.Air;

/// <summary>Un riflesso in arrivo, dal calcolo interno o da AirScout.</summary>
/// <param name="AtUtc">Quando comincia la parte forte; se non passa dalla zona forte, la finestra.</param>
/// <param name="Seconds">Quanto dura; 0 = non si sa (AirScout non lo dice).</param>
/// <param name="Text">Messaggio pronto per la chat.</param>
public sealed record AsChoice(string Plane, DateTime AtUtc, int Seconds, string Text)
{
    public const int MinMinutes = 2, MaxMinutes = 15;

    bool InTime(DateTime now) => AtUtc >= now.AddMinutes(MinMinutes) && AtUtc <= now.AddMinutes(MaxMinutes);

    /// <summary>Il riflesso più forte fra 2 e 15 minuti, di un elenco già in ordine di forza; null se non ce n'è.</summary>
    public static AsChoice? Best(IEnumerable<AsChoice> byStrength, DateTime now) => byStrength.FirstOrDefault(c => c.InTime(now));

    /// <summary>Calcolo interno, dal più forte: più secondi nella zona forte, poi più vicino alla linea, poi più lungo.</summary>
    public static List<AsChoice> From(GeoPoint me, GeoPoint dx, IEnumerable<ScatterWindow> windows, string band, double mhz) =>
        windows.Select(w => (W: w, S: SideScatter.Strong(me, dx, w, mhz)))
            .OrderByDescending(x => x.S.Seconds).ThenBy(x => x.W.CrossKm).ThenByDescending(x => x.W.Seconds)
            .Select(x =>
            {
                var w = x.S.Seconds > 0 ? x.W with { StartUtc = x.S.StartUtc, EndUtc = x.S.StartUtc.AddSeconds(x.S.Seconds) } : x.W;
                return new AsChoice(w.Plane.Label, w.StartUtc, w.Seconds, Scatter.KstText(w, band));
            }).ToList();

    /// <summary>AirScout, dal più forte: potenziale, poi grandezza dell'aereo, poi il primo. I minuti contano dall'ora della risposta.</summary>
    public static List<AsChoice> From(AsNearest n, DateTime receivedUtc, string band) =>
        n.Planes.Where(p => p.Potential > 0).OrderByDescending(p => p.Potential).ThenByDescending(p => Size(p.Category)).ThenBy(p => p.Minutes)
            .Select(p => new AsChoice(p.Flight, receivedUtc.AddMinutes(Math.Max(0, p.Minutes)), 0, Scatter.KstText(p, band, receivedUtc))).ToList();

    static int Size(string category) => category.Trim().ToUpperInvariant() switch { "S" => 4, "H" => 3, "M" => 2, "L" => 1, _ => 0 };
}

/// <summary>
/// Avviso un minuto prima del riflesso proposto. La proposta cambia finché mancano più di 2 minuti; da lì è ferma, e se ne corregge solo
/// l'ora coi dati nuovi dello stesso aereo.
/// </summary>
public sealed class AsAlarm
{
    public static readonly TimeSpan Lead = TimeSpan.FromMinutes(1);
    /// <summary>Durata mostrata quando non si conosce.</summary>
    const int UnknownSeconds = 60;

    string _key = "", _closed = "";

    /// <summary>Il riflesso di cui si avviserà, o si sta avvisando.</summary>
    public AsChoice? Next { get; private set; }

    /// <param name="key">Stazione e banda: se cambiano si ricomincia.</param>
    /// <param name="byStrength">Riflessi di adesso, dal più forte. Senza dati sugli aerei non si chiama: resta quello che c'era.</param>
    public void Update(string key, IReadOnlyList<AsChoice> byStrength, DateTime now)
    {
        if (key != _key) { _key = key; _closed = ""; Next = null; }
        if (Next is { } n && n.AtUtc - now < TimeSpan.FromMinutes(AsChoice.MinMinutes))
        {
            if (n.AtUtc <= now && now <= End(n)) return;   // in corso
            if (n.AtUtc > now && byStrength.Where(c => c.Plane == n.Plane && Math.Abs((c.AtUtc - n.AtUtc).TotalMinutes) < 3).ToList() is { Count: > 0 } same)
            {
                if (!same.Any(c => Math.Abs((c.AtUtc - n.AtUtc).TotalSeconds) <= 10)) Next = same[0];   // l'ora si corregge solo se cambia davvero
                return;
            }
        }
        Next = AsChoice.Best(byStrength, now);   // anche quando l'aereo ha virato e non passa più, o è già passato
    }

    static DateTime End(AsChoice c) => c.AtUtc.AddSeconds(c.Seconds > 0 ? c.Seconds : UnknownSeconds);

    /// <summary>L'avviso da mostrare adesso: da un minuto prima alla fine del riflesso, se non è stato chiuso.</summary>
    /// <param name="key">Stazione e banda di adesso: se non sono quelle dell'ultimo <see cref="Update"/> il riflesso era di un'altra.</param>
    public AsChoice? Due(string key, DateTime now) => key == _key && Next is { } n && n.Plane != _closed && now >= n.AtUtc - Lead && now <= End(n) ? n : null;

    /// <summary>Chiuso dall'operatore: di questo aereo non si avvisa più.</summary>
    public void Close() => _closed = Next?.Plane ?? "";
}
