// YA-CONTEST — GPL-3.0-or-later
// Nominativi in attesa (call stacking): chi ha risposto al CQ mentre si lavorava un altro.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>
/// Coda dei nominativi in attesa: il primo arrivato è il primo lavorato, ognuno compare una volta sola. Vale per la
/// frequenza su cui è nata: se la radio si sposta le stazioni non ci sono più e la coda si vuota (<see cref="Moved"/>).
/// </summary>
public sealed class CallStack
{
    /// <summary>Spostamento della radio (kHz) oltre il quale chi aspettava non sente più.</summary>
    public const double MaxMoveKHz = 1.0;

    readonly List<string> _calls = new();
    double _freqKHz;
    string _taken = "";
    int _takenAt;

    public IReadOnlyList<string> Calls => _calls;
    public int Count => _calls.Count;

    /// <summary>Mette in fondo il nominativo; falso se non può esserlo (corto, senza lettere o senza cifre) o c'è già.</summary>
    public bool Add(string? call, double freqKHz)
    {
        var c = (call ?? "").Trim().ToUpperInvariant();
        if (c.Length < 3 || !c.Any(char.IsLetter) || !c.Any(char.IsDigit) || _calls.Contains(c)) return false;
        if (_calls.Count == 0) _freqKHz = freqKHz;
        _calls.Add(c);
        return true;
    }

    public bool Remove(string? call)
    {
        var c = (call ?? "").Trim().ToUpperInvariant();
        int i = _calls.IndexOf(c);
        if (i < 0) return false;
        _calls.RemoveAt(i);
        _taken = c; _takenAt = i; return true;
    }

    /// <summary>Il nominativo appena tolto non è andato nel campo (c'era un QSO da registrare): torna al suo posto.</summary>
    public void PutBack(string call)
    {
        if (_calls.Contains(call)) return;
        _calls.Insert(Math.Min(_takenAt, _calls.Count), call);
    }

    /// <summary>Il nominativo è appena uscito dalla coda (lo dice una volta sola): è un'altra stazione anche se somiglia a quella nel campo.</summary>
    public bool Taken(string call)
    {
        bool t = _taken.Length > 0 && _taken == call;
        _taken = ""; return t;
    }

    public void Clear() => _calls.Clear();

    /// <summary>Toglie e restituisce il prossimo da lavorare; quelli per cui <paramref name="skip"/> è vero (già collegati) si scartano.</summary>
    public string? Next(Func<string, bool>? skip = null)
    {
        while (_calls.Count > 0)
        {
            var c = _calls[0]; _calls.RemoveAt(0);
            if (skip?.Invoke(c) != true) { _taken = c; _takenAt = 0; return c; }
        }
        return null;
    }

    /// <summary>La radio è ora su <paramref name="freqKHz"/>: vero se la coda è stata vuotata perché si è spostata.</summary>
    public bool Moved(double freqKHz)
    {
        if (_calls.Count == 0 || Math.Abs(freqKHz - _freqKHz) <= MaxMoveKHz) return false;
        _calls.Clear();
        return true;
    }

    Mode _mode;
    bool _run;

    /// <summary>
    /// Da chiamare a ogni cambio della radio: la coda vale su questa frequenza, in questo modo e finché si chiama CQ. Restituisce
    /// perché è stata vuotata, null se non è successo niente.
    /// </summary>
    public string? Check(double freqKHz, Mode mode, bool run)
    {
        var why = _calls.Count == 0 ? null : Moved(freqKHz) ? "Frequenza cambiata" : mode != _mode ? "Modo cambiato" : _run && !run ? "S&P" : null;
        _mode = mode; _run = run;
        if (why != null) _calls.Clear();
        return why;
    }
}
