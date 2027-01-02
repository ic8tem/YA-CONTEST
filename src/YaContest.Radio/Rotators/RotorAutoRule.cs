// YA-CONTEST — GPL-3.0-or-later
// Quando il rotore gira da solo verso la stazione scritta: una scelta per gruppo di bande. In HF di serie mai: i lobi
// sono larghi e si girerebbe a ogni nominativo; da 50 MHz in su decide l'operatore.
namespace YaContest.Radio.Rotators;

public enum RotorAutoMode { Never = 0, OutOfLobe = 1, Always = 2 }
public enum RotorBandGroup { Hf = 0, Vhf50 = 1, Vhf144 = 2 }

public static class RotorAutoRule
{
    /// <summary>HF (fino a 30 MHz), 50–70 MHz, da 144 MHz in su.</summary>
    public static RotorBandGroup Group(double kHz) => kHz < 30000 ? RotorBandGroup.Hf : kHz < 100000 ? RotorBandGroup.Vhf50 : RotorBandGroup.Vhf144;

    /// <summary>La direzione è fuori dal lobo dell'antenna (posizione non nota = non si sa, quindi no).</summary>
    public static bool OutOfLobe(double az, double? rotorAz, double beamWidth, bool bidirectional = false)
    {
        if (rotorAz is not double r) return false;
        double d = Math.Abs(RotorPlanner.AngDiff(az, r));
        if (bidirectional) d = Math.Min(d, 180 - d);
        return d > Math.Clamp(beamWidth, 5, 180) / 2 + 1e-9;
    }

    /// <summary>Vero se il rotore deve girare da solo. Con «fuori dal fascio» e posizione non nota si gira: non c'è altro modo di saperlo.
    /// Mentre si chiama CQ (<paramref name="run"/>) mai: chi aspetta nella direzione di prima non sentirebbe più.</summary>
    public static bool Turn(RotorAutoMode mode, double az, double? rotorAz, double beamWidth, bool bidirectional = false, bool run = false) => run ? false : mode switch
    {
        RotorAutoMode.Always => true,
        RotorAutoMode.OutOfLobe => rotorAz == null || OutOfLobe(az, rotorAz, beamWidth, bidirectional),
        _ => false,
    };

    /// <summary>L'antenna è già a <paramref name="az"/>, o ci sta andando (<paramref name="target"/>). Posizione non nota: si considera arrivata.</summary>
    public static bool Settled(double az, double? rotorAz, double? target, bool bidirectional = false)
    {
        if ((target ?? rotorAz) is not double r) return true;
        double d = Math.Abs(RotorPlanner.AngDiff(az, r));
        return (bidirectional ? Math.Min(d, 180 - d) : d) <= 6;   // molti controllori si fermano qualche grado prima
    }
}

/// <summary>
/// Memoria della rotazione automatica. Dopo uno STOP, un comando a mano o un fermo di sicurezza l'antenna non riparte da sola per
/// la stazione di prima: serve un altro nominativo. Vale anche per il comando che stava aspettando la fine della scrittura.
/// </summary>
public sealed class RotorAutoMemory
{
    readonly HashSet<string> _held = new(StringComparer.OrdinalIgnoreCase);
    string _typed = "", _call = "", _band = ""; bool _chain, _went; double? _az;

    /// <summary>Nominativo nel campo, a ogni tasto, anche vuoto. Chi dopo lo STOP corregge o completa un tasto alla volta scrive ancora la stessa stazione.</summary>
    public void Typed(string call)
    {
        if (call == _typed) return;
        _chain = _chain && call.Length > 0 && OneKey(_typed, call);
        _typed = call;
    }

    /// <summary>STOP, comando a mano, fermo di sicurezza.</summary>
    public void Hand(string call)
    {
        Typed(call); _az = null;
        if (call.Length > 0) { _held.Clear(); _held.Add(call); _chain = true; }
        if (_call.Length > 0) _held.Add(_call);   // l'antenna poteva andare ancora verso l'ultima chiesta da sola
    }

    /// <summary>Girata dal giro d'ascolto: l'antenna non è più dove l'aveva lasciata la rotazione automatica, ma nessuno ha fermato niente.</summary>
    public void Moved() => _az = null;

    /// <summary>La stazione è quella di prima dello STOP (o il suo inizio, mentre la si riscrive).</summary>
    public bool Held(string call) => _chain && call == _typed || call.Length > 0 && _held.Any(h => h.StartsWith(call, StringComparison.OrdinalIgnoreCase));

    /// <summary>Non girare: stazione fermata a mano, o stessa direzione di prima. <paramref name="settled"/> = l'antenna è già lì o ci sta andando.</summary>
    public bool Skip(string call, string band, double az, bool settled) => Held(call)
        || _az is double l && Math.Abs(RotorPlanner.AngDiff(az, l)) < 3
           && (!_went || settled || band == _band && call.StartsWith(_call, StringComparison.OrdinalIgnoreCase));   // un rifiuto, o la stessa stazione, non si ripete

    /// <summary>Comando automatico dato; <paramref name="went"/> falso = rifiutato.</summary>
    public void Sent(string call, string band, double az, bool went)
    {
        (_call, _band, _az, _went) = (call, band, az, went);
        if (went) { _held.Clear(); _chain = false; }
    }

    static bool OneKey(string a, string b)
    {
        if (a.Length > b.Length) (a, b) = (b, a);
        if (b.Length != a.Length + 1) return false;
        int i = 0; while (i < a.Length && a[i] == b[i]) i++;
        return a[i..] == b[(i + 1)..];
    }
}
