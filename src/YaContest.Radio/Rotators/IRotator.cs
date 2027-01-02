// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Radio.Rotators;

/// <summary>Un rotore d'antenna. Metodi non bloccanti; eventi da un thread in sottofondo.</summary>
public interface IRotator : IDisposable
{
    string Name { get; }
    DeviceStatus Status { get; }
    string LastError { get; }
    /// <summary>Azimut letto (gradi), null se non leggibile (alcuni controllori non lo dicono).</summary>
    double? AzimuthDeg { get; }
    double? ElevationDeg { get; }
    /// <summary>Ultimo azimut comandato.</summary>
    double? TargetDeg { get; }
    bool CanReadPosition { get; }
    event Action<IRotator>? PositionChanged;
    event Action<DeviceStatus, string>? StatusChanged;
    Task ConnectAsync(CancellationToken ct = default);
    Task DisconnectAsync();
    Task SetAzimuthAsync(double azimuthDeg, double? elevationDeg = null);
    /// <summary>Ferma il rotore (non bloccante).</summary>
    void Stop();
    /// <summary>Ferma il rotore e dice com'è andata: finisce quando il comando è uscito, fallisce se non è arrivato.</summary>
    Task StopAsync() { Stop(); return Task.CompletedTask; }
    /// <summary>La posizione letta è di adesso, non quella di prima che il collegamento cadesse.</summary>
    bool PositionFresh => Status == DeviceStatus.Connected;
}

public static class Bearing
{
    public static double Norm360(double a) { a %= 360; return a < 0 ? a + 360 : a; }

    /// <summary>
    /// Rotori con overlap (corsa oltre 360°, fino a <paramref name="maxAzimuthDeg"/>, es. 450°): fra la destinazione
    /// <paramref name="targetDeg"/> (0–360) e le sue copie +360° (o +180° per un'antenna bidirezionale, con
    /// <paramref name="periodDeg"/> = 180) che stanno entro la corsa, sceglie quella più vicina alla posizione attuale
    /// <paramref name="currentDeg"/> (che il rotore può dire anche oltre 360°). Con corsa fino a 360° o posizione
    /// sconosciuta restituisce la destinazione normale.
    /// </summary>
    public static double Overlap(double targetDeg, double? currentDeg, double maxAzimuthDeg, double periodDeg = 360)
    {
        double t = Norm360(targetDeg) % periodDeg;
        if (maxAzimuthDeg <= 360 || currentDeg is not double p || double.IsNaN(p)) return periodDeg < 360 ? t : Norm360(targetDeg);
        double best = t;
        for (double c = t + periodDeg; c <= maxAzimuthDeg + 1e-9; c += periodDeg)
            if (Math.Abs(c - p) < Math.Abs(best - p) - 1e-9) best = c;
        return best;
    }
}
