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
}

public static class Bearing
{
    public static double Norm360(double a) { a %= 360; return a < 0 ? a + 360 : a; }
}
