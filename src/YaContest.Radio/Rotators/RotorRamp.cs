// YA-CONTEST — GPL-3.0-or-later
// Rampa di velocità del rotore, da YA-ROT di IC8TEM (GPL-3.0-or-later), src/Rotors/RotorController.cs: parte al 50 % e poi al
// 75 %, va al 100 %, e prima di arrivare scende al 75 % e al 50 %. I secondi d'arrivo sono di giro alla velocità piena.
namespace YaContest.Radio.Rotators;

/// <summary>Apparecchio che sa cambiare velocità di rotazione.</summary>
public interface ISpeedRotator
{
    /// <summary>Falso se il tipo non ce l'ha, o se il controllore ha rifiutato il comando.</summary>
    bool CanSpeed { get; }
    void SetSpeed(int percent);
}

public static class RotorRamp
{
    /// <summary>Velocità di serie finché non è misurata (gradi al secondo).</summary>
    public const double DefaultDps = 4;

    /// <summary>Velocità (50, 75 o 100 %) dopo <paramref name="elapsed"/> secondi dalla partenza, con <paramref name="toGo"/> gradi da fare.</summary>
    public static int Percent(RotorConfig c, double elapsed, double toGo, double cruiseDps)
    {
        int start = elapsed < c.RampStart50 ? 50 : elapsed < c.RampStart50 + c.RampStart75 ? 75 : 100;
        double left = Math.Abs(toGo) / (cruiseDps > 0.3 ? cruiseDps : DefaultDps);
        int end = left < c.RampStop50 ? 50 : left < c.RampStop50 + c.RampStop75 ? 75 : 100;
        return Math.Min(start, end);
    }
}
