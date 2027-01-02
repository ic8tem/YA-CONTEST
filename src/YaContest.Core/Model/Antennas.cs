// YA-CONTEST — GPL-3.0-or-later
// Le antenne banda per banda: nome libero, bande servite, numero d'uscita (facoltativo) e, con due radio, a quale serve. Qui si decide quale antenna
// è in uso e quando si può cambiare: mai mentre si trasmette, e mai la stessa a due radio. Dove va il numero (RadioInfo, commutatore SO2R) lo sa chi
// chiama. Con la tabella spenta o vuota non succede niente.
using System.Text.Json.Serialization;

namespace YaContest.Core.Model;

public sealed class AntennaRow
{
    public string Name { get; set; } = "";
    public List<string> Bands { get; set; } = new();
    /// <summary>Uscita del commutatore, 1–255; null = antenna che si cambia a mano.</summary>
    public int? Output { get; set; }
    /// <summary>Radio che la può usare: 1, 2, o 0 = tutt'e due.</summary>
    public int Radio { get; set; }

    [JsonIgnore] public bool IsEmpty => Name.Trim().Length == 0 && Bands.Count == 0 && Output == null;
    public bool Serves(int radio, string band) => (Radio == 0 || Radio == radio) && Bands.Contains(band, StringComparer.OrdinalIgnoreCase);
    /// <summary>È la stessa antenna: stesso nome, o stessa uscita.</summary>
    public bool Is(AntennaRow? o) => o != null && (Name.Equals(o.Name, StringComparison.OrdinalIgnoreCase) || Output != null && Output == o.Output);
}

/// <param name="Name">Antenna in uso; vuoto = nessuna.</param>
/// <param name="After">Trasmissione in corso e banda già cambiata: l'antenna che arriva alla fine (vuoto = nessuna). Null = niente in sospeso.</param>
/// <param name="All">Le antenne della banda per questa radio; Busy = in uso all'altra.</param>
public sealed record AntennaView(string Band, string Name, string? After, IReadOnlyList<(string Name, bool Busy)> All)
{
    public bool CanChange => All.Count > 1;
}

public sealed class AntennaSwitch
{
    public const string InTx = "In trasmissione: l'antenna non si cambia";
    public const int MaxOutput = 255;

    sealed class Side { public string Band = ""; public AntennaRow? Now; public bool Waiting, Told, Force = true; }

    readonly Side[] _sides = { new(), new() };
    readonly object _lock = new();
    readonly Func<bool> _onAir;
    readonly Action<int, AntennaRow?> _send;
    readonly Action<string> _say;
    IReadOnlyList<AntennaRow> _rows = Array.Empty<AntennaRow>();
    IDictionary<string, string> _last = new Dictionary<string, string>();
    bool _held;

    /// <param name="onAir">Qualcosa trasmette, o non si sa ancora se ha smesso: programma, PTT a mano, radio.</param>
    /// <param name="send">Radio (1 o 2) e antenna nuova; null = nessuna. Mai in trasmissione.</param>
    /// <param name="say">Avviso: la banda non ha un'antenna. Una volta per arrivo sulla banda.</param>
    public AntennaSwitch(Func<bool> onAir, Action<int, AntennaRow?> send, Action<string> say) { _onAir = onAir; _send = send; _say = say; }

    /// <summary>Tabella accesa e non vuota.</summary>
    public bool On { get; private set; }
    /// <summary>Almeno un'antenna ha un numero d'uscita: il programma comanda qualcosa.</summary>
    public bool Numbered { get { lock (_lock) return On && _rows.Any(a => a.Output != null); } }
    /// <summary>Ultimo cambio (Environment.TickCount64), per dare tempo ai relè prima del PTT.</summary>
    public long SwitchedAt { get; private set; } = long.MinValue / 2;

    public static string Key(int radio, string band) => radio + "|" + band;
    static string Label(string band) => StationBands.Label(band);

    /// <summary>La tabella è cambiata, o si parte. <paramref name="last"/> = ultima antenna scelta per radio e banda: la si aggiorna a ogni scelta.</summary>
    public void Setup(bool on, IReadOnlyList<AntennaRow>? rows, IDictionary<string, string> last)
    {
        lock (_lock)
        {
            _rows = rows ?? Array.Empty<AntennaRow>(); _last = last;
            On = on && _rows.Count > 0;
            foreach (var s in _sides) { s.Waiting = s.Band.Length > 0; s.Force = true; s.Told = false; if (!On) s.Now = null; }
            Settle();
        }
    }

    /// <summary>La radio è su questa banda; vuoto = la radio non c'è più e lascia la sua antenna. In trasmissione si aspetta la fine.</summary>
    public void Follow(int radio, string band)
    {
        lock (_lock)
        {
            var s = _sides[radio - 1];
            if (band != s.Band) { s.Band = band; s.Waiting = true; s.Told = false; }
            if (s.Waiting) Settle();
        }
    }

    /// <summary>Il commutatore si è appena collegato: le antenne in uso gli si ridicono.</summary>
    public void Resend()
    {
        lock (_lock)
        {
            foreach (var s in _sides) if (s.Band.Length > 0) s.Waiting = s.Force = true;
            Settle();
        }
    }

    /// <summary>Di tanto in tanto: un cambio rimasto in sospeso parte quando non trasmette più nessuno.</summary>
    public void Tick() { lock (_lock) Settle(); }

    /// <summary>Subito prima del PTT di questa radio: l'antenna della banda è al suo posto e da qui non si muove più. Falso = la radio è ancora in aria con quella di prima.</summary>
    public bool Hold(int radio)
    {
        lock (_lock)
        {
            if (!_held) { Settle(); _held = !On || !_sides[radio - 1].Waiting; }
            return _held;
        }
    }

    /// <summary>Il programma trasmette: fermo tutto.</summary>
    public void Lock() { lock (_lock) _held = true; }
    /// <summary>Il programma ha finito: se non c'è altro in aria partono i cambi in sospeso.</summary>
    public void Release() { lock (_lock) { _held = false; Settle(); } }

    /// <summary>Numero d'uscita dell'antenna in uso; 0 = nessuno.</summary>
    public int Output(int radio) { lock (_lock) return On ? _sides[radio - 1].Now?.Output ?? 0 : 0; }

    /// <summary>Che cosa mostrare; null = tabella spenta.</summary>
    public AntennaView? View(int radio)
    {
        lock (_lock)
        {
            var (s, other) = (_sides[radio - 1], _sides[2 - radio].Now);
            if (!On) return null;
            var after = s.Waiting && Best(radio)?.Name is var to && to != s.Now?.Name ? (to ?? "") : null;
            return new(s.Band, s.Now?.Name ?? "", after, For(radio).Select(a => (a.Name, a.Is(other))).ToList());
        }
    }

    /// <summary>La prossima antenna della banda, saltando quella in uso all'altra radio.</summary>
    /// <returns>Perché non si può, o null.</returns>
    public string? Next(int radio)
    {
        lock (_lock)
        {
            var (s, other) = (_sides[radio - 1], _sides[2 - radio].Now);
            var all = For(radio);
            int at = all.FindIndex(a => a.Name == s.Now?.Name);
            var to = Enumerable.Range(1, all.Count).Select(k => all[(at + k) % all.Count]).FirstOrDefault(a => a.Name != s.Now?.Name && !a.Is(other));
            if (to != null) return Choose(radio, to.Name);
            return all.FirstOrDefault(a => a.Is(other)) is { } busy ? Busy(busy, radio) : null;
        }
    }

    /// <summary>L'operatore sceglie un'antenna per la banda di adesso: la si ritrova tornando qui.</summary>
    /// <returns>Perché non si può, o null.</returns>
    public string? Choose(int radio, string name)
    {
        lock (_lock)
        {
            var (s, other) = (_sides[radio - 1], _sides[2 - radio]);
            if (For(radio).FirstOrDefault(a => a.Name == name) is not { } to) return $"«{name}» non serve i {Label(s.Band)}";
            if (_held || _onAir()) return InTx;
            if (to.Is(other.Now)) return Busy(to, radio);
            _last[Key(radio, s.Band)] = to.Name;
            s.Waiting = false;
            if (Put(radio, to) && other.Now == null && other.Band.Length > 0) other.Waiting = true;   // ne ho lasciata una che gli serve?
            Settle();
            return null;
        }
    }

    static string Busy(AntennaRow a, int radio) => $"«{a.Name}» è in uso alla radio {3 - radio}";

    List<AntennaRow> For(int radio) => On && _sides[radio - 1].Band is { Length: > 0 } b ? _rows.Where(a => a.Serves(radio, b)).ToList() : new();

    /// <summary>L'ultima scelta su questa banda, o la prima della tabella; mai quella dell'altra radio.</summary>
    AntennaRow? Best(int radio)
    {
        var free = For(radio).Where(a => !a.Is(_sides[2 - radio].Now)).ToList();
        return (_last.TryGetValue(Key(radio, _sides[radio - 1].Band), out var n) ? free.FirstOrDefault(a => a.Name == n) : null) ?? free.FirstOrDefault();
    }

    bool Put(int radio, AntennaRow? a)
    {
        var s = _sides[radio - 1];
        bool same = !s.Force && s.Now?.Name == a?.Name && s.Now?.Output == a?.Output;
        s.Now = a;
        if (same) return false;
        s.Force = false; SwitchedAt = Environment.TickCount64;
        _send(radio, a);
        return true;
    }

    void Settle()
    {
        if (!On || !_sides.Any(s => s.Waiting) || _held || _onAir()) return;
        // una radio lascia la sua antenna prima che la prenda l'altra; chi era rimasto senza riprova
        for (int pass = 0; pass < 3; pass++)
        {
            bool moved = false;
            for (int radio = 1; radio <= 2; radio++)
            {
                var s = _sides[radio - 1];
                if (!s.Waiting && (s.Now != null || s.Band.Length == 0)) continue;
                s.Waiting = false;
                moved |= Put(radio, Best(radio));
            }
            if (!moved) break;
        }
        for (int radio = 1; radio <= 2; radio++)
        {
            var s = _sides[radio - 1];
            if (s.Now != null) s.Told = false;
            else if (s.Band.Length > 0 && !s.Told)
            {
                s.Told = true;
                _say(For(radio).FirstOrDefault() is { } busy ? $"{Label(s.Band)}, radio {radio} senza antenna: {Busy(busy, radio)}" : $"{Label(s.Band)}: nessuna antenna nella tabella");
            }
        }
    }

    // ------------------------------------------------------------------ tabella
    /// <summary>Perché la tabella non va bene, o null.</summary>
    /// <param name="box">Il numero va al commutatore SO2R al posto del codice di banda: ci vuole per tutte.</param>
    public static string? Problem(IReadOnlyList<AntennaRow> rows, bool box)
    {
        for (int i = 0; i < rows.Count; i++)
        {
            var a = rows[i];
            if (a.Name.Trim().Length == 0) return $"Riga {i + 1}: manca il nome dell'antenna";
            if (a.Bands.Count == 0) return $"«{a.Name}»: scegli almeno una banda";
            if (a.Output is < 1 or > MaxOutput) return $"«{a.Name}»: l'uscita va da 1 a {MaxOutput}";
            if (box && a.Output == null) return $"«{a.Name}»: manca l'uscita. Se il numero va al commutatore SO2R ci vuole per tutte";
            if (rows.Take(i).FirstOrDefault(a.Is) is { } b)
                return a.Name.Equals(b.Name, StringComparison.OrdinalIgnoreCase) ? $"Due antenne si chiamano «{a.Name}»" : $"«{b.Name}» e «{a.Name}» hanno la stessa uscita, {a.Output}: un'antenna per più bande va su una riga sola";
        }
        return null;
    }
}
