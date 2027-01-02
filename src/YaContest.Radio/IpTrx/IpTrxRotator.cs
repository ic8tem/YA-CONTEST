// YA-CONTEST — GPL-3.0-or-later
// Rotore della stazione remota attraverso il server IP-TRX-CTRL (dalla 0.6.5): posizione e comandi passano dallo stesso
// collegamento cifrato della radio. Settori vietati, corsa e motori restano al programma che pilota il rotore laggiù.
using YaContest.Radio.Rotators;

namespace YaContest.Radio.IpTrx;

public sealed class IpTrxRotator : IRotator, INamedRotor
{
    readonly IpTrxClient _c;
    readonly int _index;
    DeviceStatus _status = DeviceStatus.Disconnected;

    /// <summary>number: 1–4 come sul server; 0 = tutti insieme, ognuno con lo scostamento impostato sul server.</summary>
    public IpTrxRotator(IpTrxClient client, int number)
    {
        _c = client; _index = number - 1;
        _c.RotorsChanged += OnChanged;
        _c.StateChanged += OnState;
    }

    /// <summary>Stato mandato dal server (con «tutti» quello del primo).</summary>
    RemoteRotor? State { get { var l = _c.Rotors; int i = Math.Max(0, _index); return i < l.Count ? l[i] : null; } }

    public string RemoteName => _index < 0 ? "" : State?.Name ?? "";
    public string RemoteColor => State?.Color ?? "";
    public string Name => RemoteName.Length > 0 ? RemoteName : _index < 0 ? "IP-TRX-CTRL" : "IP-TRX-CTRL " + (_index + 1);
    public DeviceStatus Status => !_c.Connected ? DeviceStatus.Connecting : State is not { } s ? DeviceStatus.Error : s.Error.Length > 0 ? DeviceStatus.Error : DeviceStatus.Connected;
    public string LastError => !_c.Connected ? "server IP-TRX-CTRL non collegato" : State is { } s ? s.Error : "il server non ha questo rotore (serve IP-TRX-CTRL 0.6.5 o successivo, con i rotori impostati)";
    public double? AzimuthDeg => State is { } s && !float.IsNaN(s.Az) ? s.Az : null;
    public double? ElevationDeg => State is { HasElevation: true } s && !float.IsNaN(s.El) ? s.El : null;
    public double? TargetDeg { get; private set; }
    public bool CanReadPosition => true;
    public event Action<IRotator>? PositionChanged;
    public event Action<DeviceStatus, string>? StatusChanged;

    void OnState(IpTrxState st, string text) => OnChanged();

    void OnChanged()
    {
        try { PositionChanged?.Invoke(this); } catch { }
        var s = Status;
        if (s == _status) return;
        _status = s;
        try { StatusChanged?.Invoke(s, LastError); } catch { }
    }

    public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask;   // il collegamento è quello della radio
    public Task DisconnectAsync() => Task.CompletedTask;

    public Task SetAzimuthAsync(double azimuthDeg, double? elevationDeg = null)
    {
        if (!_c.Connected || State == null) return Task.FromException(new InvalidOperationException(LastError));
        if (_c.ListenOnly) return Task.FromException(new InvalidOperationException("sei in solo ascolto: i rotori remoti si possono solo fermare"));
        TargetDeg = azimuthDeg;
        _c.RotorGoto(_index, Bearing.Norm360(azimuthDeg));
        return Task.CompletedTask;
    }

    public void Stop() => _c.RotorStop(_index);
    public Task StopAsync()
    {
        if (!_c.Connected) return Task.FromException(new IOException(LastError));
        Stop(); return Task.CompletedTask;
    }

    public void Dispose() { _c.RotorsChanged -= OnChanged; _c.StateChanged -= OnState; }
}

/// <summary>Larghezze del filtro proposte per il modo della radio remota (le stesse del menu FIL di IP-TRX-CTRL).</summary>
public static class IpTrxFilters
{
    static readonly int[] Cw = { 50, 100, 200, 250, 300, 400, 500, 600, 800, 1000, 1200, 1800, 2400, 3000, 3600 };
    static readonly int[] Ssb = { 1800, 2100, 2400, 2700, 3000, 3600, 4000 };
    static readonly int[] Data = { 500, 1000, 2000, 2400, 2700, 3000, 3600 };
    static readonly int[] AmFm = { 3000, 4000, 6000, 8000, 9000 };

    public static IReadOnlyList<int> Widths(string rawMode)
    {
        var m = rawMode.ToUpperInvariant();
        return m.Length == 0 ? Array.Empty<int>() : m.StartsWith("CW") ? Cw : m.StartsWith("PKT") || m.StartsWith("RTTY") || m.StartsWith("PSK") ? Data
            : m is "USB" or "LSB" ? Ssb : AmFm;
    }
}
