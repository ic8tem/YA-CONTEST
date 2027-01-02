// YA-CONTEST — GPL-3.0-or-later
// SO2R: un progressivo solo per due righe, senza doppioni e senza buchi. Con più PC in rete i numeri li dà il master (SerialWait), non questa classe.
namespace YaContest.Core.So2r;

/// <summary>
/// Il numero si lega alla riga quando serve (primo messaggio che lo manda; in fonia, nominativo scritto) e resta suo fino al log. Un QSO lasciato
/// a metà lo restituisce, e lo prende il QSO seguente, su una riga o sull'altra: come oggi con una radio, dove il numero cambia solo registrando.
/// Dal solo thread dell'interfaccia.
/// </summary>
public sealed class So2rSerials
{
    readonly Func<string, int> _next;
    readonly Func<string, int, bool> _inLog;
    readonly Func<bool> _perBand;
    readonly (string Key, int Nr)?[] _mine = new (string, int)?[3];
    readonly Dictionary<string, SortedSet<int>> _back = new(StringComparer.OrdinalIgnoreCase);

    /// <param name="next">Il prossimo progressivo secondo il log (ContestSession.NextSerial).</param>
    /// <param name="inLog">Numero già nel log: di quella banda, se i progressivi sono per banda.</param>
    /// <param name="perBand">Progressivi separati per banda (ContestSession.SerialPerBand).</param>
    public So2rSerials(Func<string, int> next, Func<string, int, bool> inLog, Func<bool> perBand) { _next = next; _inLog = inLog; _perBand = perBand; }

    string Key(string band) => _perBand() ? band.ToUpperInvariant() : "";

    /// <summary>La riga ha un numero tutto suo su questa banda.</summary>
    public bool Has(int radio, string band) => _mine[radio] is { } m && m.Key == Key(band) && !_inLog(band, m.Nr);

    /// <summary>Numero da mostrare nella riga: il suo, o quello che prenderebbe adesso.</summary>
    public int Show(int radio, string band) => Has(radio, band) ? _mine[radio]!.Value.Nr : Free(radio, band);

    /// <summary>Il numero serve adesso: da qui è di questa riga. Cambiata banda con i progressivi per banda, il vecchio torna libero.</summary>
    public int Take(int radio, string band)
    {
        if (Has(radio, band)) return _mine[radio]!.Value.Nr;
        Back(radio);
        int n = Free(radio, band);
        if (_back.TryGetValue(Key(band), out var b)) b.Remove(n);
        _mine[radio] = (Key(band), n);
        return n;
    }

    /// <summary>Il numero del QSO dopo quello di questa riga, per chi chiude un QSO e ne comincia un altro con lo stesso messaggio («TU NOW»).</summary>
    public int Following(int radio, string band)
    {
        int n = _next(band);
        while (_inLog(band, n) || _mine.Any(m => m is { } x && x.Key == Key(band) && x.Nr == n)) n++;
        return n == Show(radio, band) ? n + 1 : n;
    }

    /// <summary>Questo numero è già stato mandato per il QSO della riga.</summary>
    public void Bind(int radio, string band, int nr)
    {
        Back(radio);
        if (_back.TryGetValue(Key(band), out var b)) b.Remove(nr);
        _mine[radio] = (Key(band), nr);
    }

    /// <summary>QSO lasciato (campi puliti) senza registrarlo: il numero torna libero.</summary>
    public void Back(int radio)
    {
        if (_mine[radio] is not { } m) return;
        _mine[radio] = null;
        if (!_back.TryGetValue(m.Key, out var b)) _back[m.Key] = b = new();
        b.Add(m.Nr);
    }

    /// <summary>QSO nel log con questo numero; se è un altro (corretto a mano) quello della riga torna libero.</summary>
    public void Logged(int radio, int nr) { if (_mine[radio] is { } m && m.Nr == nr) _mine[radio] = null; else Back(radio); }

    /// <summary>Altro contest, log svuotato o riaperto: si riparte dal log.</summary>
    public void Clear() { _mine[1] = _mine[2] = null; _back.Clear(); }

    int Free(int radio, string band)
    {
        int other = _mine[So2rFocus.Other(radio)] is { } o && o.Key == Key(band) ? o.Nr : 0;
        int n = _next(band);
        while (n == other || _inLog(band, n)) n++;
        return _back.TryGetValue(Key(band), out var b) ? b.Where(x => x != other && !_inLog(band, x)).Append(n).Min() : n;
    }
}
