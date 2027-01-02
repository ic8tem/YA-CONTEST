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
