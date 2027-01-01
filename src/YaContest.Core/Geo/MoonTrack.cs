// YA-CONTEST — GPL-3.0-or-later
// Inseguimento della Luna, da YA-ROT di IC8TEM (GPL-3.0-or-later): quando rimandare il comando al rotore.
namespace YaContest.Core.Geo;

public sealed class MoonTrack
{
    double? _az, _el;
    /// <summary>La Luna è troppo bassa: si aspetta che salga.</summary>
    public bool Waiting { get; private set; }
    public MoonPos Now { get; private set; }

    public void Reset() { _az = _el = null; Waiting = false; }

    /// <summary>
    /// Direzione da comandare adesso, oppure null se l'antenna va ancora bene. Il comando parte quando la Luna si è spostata di
    /// <paramref name="step"/> gradi dall'ultimo: un rotore mosso a ogni decimo di grado si consuma e basta.
    /// </summary>
    public (double Az, double El)? Next(DateTime utc, double lat, double lon, double minEl, double step)
    {
        Now = MoonEphemeris.At(utc, lat, lon);
        if (Now.El < minEl) { Waiting = true; _az = _el = null; return null; }
        Waiting = false;
        if (_az is double a && _el is double e)
        {
            double d = Math.Abs((Now.Az - a + 540) % 360 - 180) * Math.Cos(Now.El * Math.PI / 180);   // in alto un grado di azimut conta meno
            if (d < step && Math.Abs(Now.El - e) < step) return null;
        }
        _az = Now.Az; _el = Now.El;
        return (Now.Az, Now.El);
    }
}
