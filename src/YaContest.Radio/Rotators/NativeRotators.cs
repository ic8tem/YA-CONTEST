// YA-CONTEST — GPL-3.0-or-later
// Rotori con protocollo nativo (senza Hamlib). Protocolli adattati da YA-ROT, src/Rotors/Protocols.cs (GPL-3,
// di IC8TEM), a loro volta riscritti dai driver di Hamlib (rotators/gs232a, gs232b, spid, easycomm, prosistel, rotorez).
// Ogni rotore usa una SharedPort (seriale o TCP), quindi anche un rotore sulla stessa porta di un altro apparecchio.
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Rotators;

/// <summary>Base dei rotori: lettura periodica su un thread in sottofondo, comandi in coda, ricollegamento.</summary>
public abstract class RotatorBase : DeviceWorker, IRotator, ISpeedRotator
{
    protected RotatorBase(string name) : base(name) { PollIntervalMs = 500; }

    public abstract string Name { get; }
    public virtual bool CanReadPosition => true;
    public bool HasElevation { get; set; }
    public double? AzimuthDeg { get; private set; }
    public double? ElevationDeg { get; private set; }
    public double? TargetDeg { get; private set; }
    public event Action<IRotator>? PositionChanged;

    public Task ConnectAsync(CancellationToken ct = default) => StartWorkerAsync(ct);
    public Task DisconnectAsync() => Task.Run(StopWorker);

    protected abstract void DoOpen();
    protected abstract void DoClose();
    protected abstract (double Az, double? El)? DoRead();
    protected abstract void DoSet(double az, double? el);
    protected abstract void DoStop();

    protected override void DoConnect() { DoOpen(); DoPoll(); }
    protected override void DoDisconnect() => DoClose();

    protected override void DoPoll()
    {
        if (!CanReadPosition) return;
        var p = DoRead();
        if (p == null) return;
        bool changed = AzimuthDeg != p.Value.Az || ElevationDeg != p.Value.El;
        AzimuthDeg = p.Value.Az; ElevationDeg = p.Value.El;
        if (changed) try { PositionChanged?.Invoke(this); } catch { }
    }

    public Task SetAzimuthAsync(double azimuthDeg, double? elevationDeg = null)
    {
        TargetDeg = azimuthDeg;
        int age = Volatile.Read(ref _stops);
        return Enqueue(() =>
        {
            if (age != Volatile.Read(ref _stops)) return;   // dopo c'è già stato uno STOP: il comando in coda non vale più
            // solo azimut: con un rotore anche in elevazione si ripete quella di adesso, altrimenti molti protocolli lo porterebbero a 0
            DoSet(azimuthDeg, HasElevation ? elevationDeg ?? _elCmd ?? ElevationDeg : null);
            if (HasElevation && elevationDeg != null) _elCmd = elevationDeg;
            if (!CanReadPosition) { AzimuthDeg = azimuthDeg; try { PositionChanged?.Invoke(this); } catch { } }
        });
    }

    double? _elCmd;
    int _stops; Task _last = Task.CompletedTask;   // _last: STOP o velocità ancora da mandare
    public void Stop() => _ = StopAsync().ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted);
    public Task StopAsync() { Interlocked.Increment(ref _stops); return _last = Enqueue(() => { _elCmd = null; DoStop(); }); }

    /// <summary>Lo STOP e il ritorno a velocità piena dati alla chiusura devono arrivare al controllore.</summary>
    public override void Dispose()
    {
        if (Status == DeviceStatus.Connected && !IsWorkerThread) try { _last.Wait(2000); } catch { }
        base.Dispose();
    }

    bool _noSpeed; int _speed = -1;
    protected virtual bool HasSpeed => false;
    /// <summary>Manda la velocità; falso se il controllore la rifiuta (allora non si prova più).</summary>
    protected virtual bool DoSpeed(int percent) => false;
    public bool CanSpeed => HasSpeed && !_noSpeed;
    public void SetSpeed(int percent)
    {
        if (!CanSpeed) return;
        int age = Volatile.Read(ref _stops);
        _last = Enqueue(() =>
        {
            if (age != Volatile.Read(ref _stops)) return;
            if (_noSpeed || percent == _speed) return;
            if (DoSpeed(percent)) _speed = percent; else { _noSpeed = true; Trace?.Invoke("il controllore non accetta la velocità: rampa non usata"); }
        });
    }
}

/// <summary>Base dei rotori su porta (seriale o TCP) con domanda/risposta.</summary>
public abstract class PortRotator : RotatorBase
{
    readonly SharedPort _port;
    readonly bool _release;
    protected PortLink L = null!;

    /// <summary>port: già acquisita dal gestore (con release=true viene rilasciata alla chiusura definitiva).</summary>
    protected PortRotator(string name, SharedPort port, bool release = true) : base(name) { _port = port; _release = release; }

    public SharedPort Port => _port;

    protected override void DoOpen()
    {
        if (!_port.IsOpen) _port.Open();
        L = new PortLink(_port) { Trace = Trace };
    }

    protected override void DoClose() { try { L?.Dispose(); } catch { } }

    /// <summary>Anche chi non legge la posizione deve accorgersi della porta caduta, se no non la riapre più nessuno.</summary>
    protected override void DoPoll()
    {
        if (!_port.IsOpen) throw new IOException(_port.Name + ": porta persa");
        base.DoPoll();
    }

    public override void Dispose()
    {
        base.Dispose();
        if (_release) try { _port.Release(); } catch { }
    }

    protected static string F0(double v) => Math.Round(v).ToString("0", CultureInfo.InvariantCulture);
    protected static string F1(double v) => v.ToString("0.0", CultureInfo.InvariantCulture);
}

// ---------------------------------------------------------------------- Yaesu GS-232A / GS-232B

/// <summary>Comandi GS-232: Maaa (solo azimut), Waaa eee, C / C2 (lettura), S (stop). Overlap fino a 450°.</summary>
public static class Gs232
{
    public static string Move(double az) => $"M{(int)Math.Round(Math.Clamp(az, 0, 450)):000}\r";
    public static string MoveAzEl(double az, double el) => $"W{(int)Math.Round(Math.Clamp(az, 0, 450)):000} {(int)Math.Round(Math.Clamp(el, 0, 180)):000}\r";
    public static string Read(bool withElevation) => withElevation ? "C2\r" : "C\r";
    public const string Stop = "S\r";
    public static string Speed(int x14) => $"X{Math.Clamp(x14, 1, 4)}\r";

    static readonly Regex Num = new(@"(?:AZ\s*=|EL\s*=|\+)\s*(-?\d+(?:\.\d+)?)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>Risposta "+0aaa+0eee" (GS-232A) oppure "AZ=aaa  EL=eee" (GS-232B).</summary>
    public static (double Az, double? El)? Parse(string s)
    {
        var m = Num.Matches(s);
        if (m.Count == 0) return null;
        double az = double.Parse(m[0].Groups[1].Value, CultureInfo.InvariantCulture);
        double? el = m.Count > 1 ? double.Parse(m[1].Groups[1].Value, CultureInfo.InvariantCulture) : null;
        return (az, el);
    }
}

public sealed class Gs232Rotator : PortRotator
{
    readonly bool _b;
    public Gs232Rotator(SharedPort port, bool gs232b = true, bool release = true) : base(gs232b ? "GS-232B" : "GS-232A", port, release) { _b = gs232b; }
    public override string Name => (_b ? "Yaesu GS-232B" : "Yaesu GS-232A") + " su " + Port.Name;

    protected override (double Az, double? El)? DoRead()
    {
        L.Discard(); L.Write(Gs232.Read(HasElevation));
        var r = L.ReadUntil(0x0D, 1500);
        if (r == null) throw new IOException("il controllore GS-232 non risponde");
        var p = Gs232.Parse(Encoding.ASCII.GetString(r)) ?? throw new IOException("risposta GS-232 non valida: " + PortLink.Show(r));
        return (p.Az, HasElevation ? p.El : null);
    }

    protected override void DoSet(double az, double? el)
    {
        L.Discard();
        L.Write(el.HasValue ? Gs232.MoveAzEl(az, el.Value) : Gs232.Move(az));
        L.ReadUntil(0x0D, 300);   // alcune interfacce rispondono con un eco o "?>": si scarta
    }

    protected override void DoStop() { L.Discard(); L.Write(Gs232.Stop); L.ReadUntil(0x0D, 300); }
    protected override bool HasSpeed => _b;
    protected override bool DoSpeed(int percent) { L.Discard(); L.Write(Gs232.Speed((int)Math.Round(percent / 25.0))); L.ReadUntil(0x0D, 300); return true; }
}

// ---------------------------------------------------------------------- SPID Rot2Prog / Rot1Prog

/// <summary>Pacchetti SPID di 13 byte: 'W' H1-H4 PH V1-V4 PV K 0x20; K = 0x1F stato, 0x2F imposta, 0x0F stop.</summary>
public static class Spid
{
    public static byte[] Packet(byte k) { var b = new byte[13]; b[0] = 0x57; b[11] = k; b[12] = 0x20; return b; }
    public static byte[] Status() => Packet(0x1F);
    public static byte[] StopPacket() => Packet(0x0F);

    public static byte[] Set(double az, double el, bool rot2, int ph = 1, int pv = 1)
    {
        var b = Packet(0x2F);
        if (rot2)
        {
            int u = (int)Math.Round(ph * (360 + az));
            b[1] = (byte)(0x30 + u / 1000); b[2] = (byte)(0x30 + u / 100 % 10); b[3] = (byte)(0x30 + u / 10 % 10); b[4] = (byte)(0x30 + u % 10);
            b[5] = (byte)ph;
            int v = (int)Math.Round(pv * (360 + el));
            b[6] = (byte)(0x30 + v / 1000); b[7] = (byte)(0x30 + v / 100 % 10); b[8] = (byte)(0x30 + v / 10 % 10); b[9] = (byte)(0x30 + v % 10);
            b[10] = (byte)pv;
        }
        else
        {
            int u = (int)Math.Round(360 + az);
            b[1] = (byte)(0x30 + u / 100); b[2] = (byte)(0x30 + u / 10 % 10); b[3] = (byte)(0x30 + u % 10); b[4] = 0x30;
        }
        return b;
    }

    static int D(byte x) => x >= 0x30 ? x - 0x30 : x;

    public static (double Az, double? El)? Parse(byte[]? r, bool rot2)
    {
        if (r == null || r.Length < (rot2 ? 12 : 5) || r[0] != 0x57) return null;
        double az = D(r[1]) * 100 + D(r[2]) * 10 + D(r[3]);
        double? el = null;
        if (rot2)
        {
            az += D(r[4]) / 10.0;
            el = D(r[6]) * 100 + D(r[7]) * 10 + D(r[8]) + D(r[9]) / 10.0 - 360;
        }
        return (az - 360, el);
    }
}

public sealed class SpidRotator : PortRotator
{
    readonly bool _rot2;
    int _ph = 1, _pv = 1;
    public SpidRotator(SharedPort port, bool rot2 = true, bool release = true) : base(rot2 ? "SPID Rot2Prog" : "SPID Rot1Prog", port, release) { _rot2 = rot2; }
    public override string Name => (_rot2 ? "SPID Rot2Prog" : "SPID Rot1Prog") + " su " + Port.Name;

    protected override void DoOpen()
    {
        base.DoOpen();
        if (_rot2)
        {
            L.Discard(); L.Write(Spid.Status());
            var r = L.ReadCount(12, 1500);
            if (r != null) { _ph = r[5] == 0 ? 1 : r[5]; _pv = r[10] == 0 ? 1 : r[10]; }
        }
    }

    protected override (double Az, double? El)? DoRead()
    {
        L.Discard(); L.Write(Spid.Status());
        var p = Spid.Parse(L.ReadCount(_rot2 ? 12 : 5, 1500), _rot2) ?? throw new IOException("il controllore SPID non risponde");
        return (p.Az, HasElevation ? p.El : null);
    }

    protected override void DoSet(double az, double? el) { L.Discard(); L.Write(Spid.Set(az, el ?? 0, _rot2, _ph, _pv)); }
    protected override void DoStop() { L.Discard(); L.Write(Spid.StopPacket()); L.ReadCount(_rot2 ? 12 : 5, 800); }
}

// ---------------------------------------------------------------------- EasyComm I / II

public static class EasyComm
{
    public static string Set(double az, double el, bool two) => two
        ? "AZ" + az.ToString("0.0", CultureInfo.InvariantCulture) + " EL" + el.ToString("0.0", CultureInfo.InvariantCulture) + "\n"
        : "AZ" + az.ToString("000.0", CultureInfo.InvariantCulture) + " EL" + el.ToString("000.0", CultureInfo.InvariantCulture) + " UP000 XXX DN000 XXX\n";
    public const string Read = "AZ EL \n";
    public const string Stop = "SA SE \n";
    static readonly Regex Az = new(@"AZ\s*(-?\d+(?:\.\d+)?)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    static readonly Regex El = new(@"EL\s*(-?\d+(?:\.\d+)?)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public static (double Az, double? El)? Parse(string s)
    {
        var a = Az.Match(s);
        if (!a.Success) return null;
        var e = El.Match(s);
        return (double.Parse(a.Groups[1].Value, CultureInfo.InvariantCulture), e.Success ? double.Parse(e.Groups[1].Value, CultureInfo.InvariantCulture) : null);
    }
}

public sealed class EasyCommRotator : PortRotator
{
    readonly bool _two;
    public EasyCommRotator(SharedPort port, bool easyComm2 = true, bool release = true) : base(easyComm2 ? "EasyComm II" : "EasyComm I", port, release) { _two = easyComm2; }
    public override string Name => (_two ? "EasyComm II" : "EasyComm I") + " su " + Port.Name;
    public override bool CanReadPosition => _two;

    protected override (double Az, double? El)? DoRead()
    {
        L.Discard(); L.Write(EasyComm.Read);
        var r = L.ReadUntil(0x0A, 1500) ?? throw new IOException("il controllore EasyComm non risponde");
        var p = EasyComm.Parse(Encoding.ASCII.GetString(r)) ?? throw new IOException("risposta EasyComm non valida: " + PortLink.Show(r));
        return (p.Az, HasElevation ? p.El : null);
    }

    protected override void DoSet(double az, double? el) { L.Discard(); L.Write(EasyComm.Set(az, el ?? 0, _two)); }
    protected override void DoStop()
    {
        if (!_two) throw new NotSupportedException("EasyComm I non ha il comando di STOP");
        L.Discard(); L.Write(EasyComm.Stop);
    }
}

// ---------------------------------------------------------------------- Prosistel

/// <summary>Prosistel: STX &lt;id&gt; &lt;cmd&gt; [valore] CR; posizione: STX id , ? , valore , R|B CR. 9600 8N1.</summary>
public static class Prosistel
{
    public const byte STX = 0x02, CR = 0x0D;
    public static byte[] Cmd(char id, string body)
    {
        var b = new List<byte> { STX, (byte)id }; b.AddRange(Encoding.ASCII.GetBytes(body)); b.Add(CR); return b.ToArray();
    }
    public static byte[] Goto(char id, double deg) => Cmd(id, "G" + ((int)Math.Round(Bearing.Norm360(deg))).ToString(CultureInfo.InvariantCulture));
    public static byte[] Query(char id) => Cmd(id, "?");
    public static byte[] StopSoft(char id) => Cmd(id, "G977");
    public static byte[] StopNow(char id) => Cmd(id, "G999");
    /// <summary>Disattiva l'invio continuo della posizione (CPM), come fa Hamlib.</summary>
    public static byte[] CpmOff(char id) => Cmd(id, "S");

    public static (double Deg, bool? Busy)? Parse(byte[]? r, char id)
    {
        if (r == null) return null;
        var p = Encoding.ASCII.GetString(r).Trim('\x02', '\r', '\n', ' ').Split(',');
        if (p.Length < 3 || p[0].Trim().Length == 0 || char.ToUpperInvariant(p[0].Trim()[0]) != id || p[1].Trim() != "?") return null;
        if (p[2].Trim().Equals("E", StringComparison.OrdinalIgnoreCase)) throw new IOException("il controllore Prosistel segnala un errore" + (p.Length > 3 ? " (codice " + p[3].Trim() + ")" : ""));
        bool? busy = p.Length > 3 ? p[3].Trim() == "B" ? true : p[3].Trim() == "R" ? false : null : null;
        return (double.Parse(p[2].Trim(), CultureInfo.InvariantCulture), busy);
    }
}

public sealed class ProsistelRotator : PortRotator
{
    public ProsistelRotator(SharedPort port, char idAz = 'A', char idEl = 'B', bool release = true) : base("Prosistel", port, release) { IdAz = idAz; IdEl = idEl; }
    public char IdAz { get; }
    public char IdEl { get; }
    public override string Name => "Prosistel su " + Port.Name;
    public bool? Busy { get; private set; }

    byte[]? Tx(byte[] cmd, int waitMs = 1500) { L.Discard(); L.Write(cmd); return L.ReadUntil(Prosistel.CR, waitMs); }

    protected override void DoOpen()
    {
        base.DoOpen();
        Tx(Prosistel.CpmOff(IdAz));
        if (HasElevation) Tx(Prosistel.CpmOff(IdEl));
    }

    protected override (double Az, double? El)? DoRead()
    {
        var a = Prosistel.Parse(Tx(Prosistel.Query(IdAz)), IdAz);
        if (a == null) { try { L.Discard(); Tx(Prosistel.CpmOff(IdAz)); } catch { } return null; }   // risposta spezzata: si riprova al giro dopo
        Busy = a.Value.Busy;
        double? el = HasElevation ? Prosistel.Parse(Tx(Prosistel.Query(IdEl)), IdEl)?.Deg : null;
        return (a.Value.Deg, el);
    }

    protected override void DoSet(double az, double? el)
    {
        Tx(Prosistel.Goto(IdAz, az));
        if (el.HasValue) Tx(Prosistel.Goto(IdEl, el.Value));
    }

    protected override void DoStop()
    {
        Tx(Prosistel.StopNow(IdAz));
        if (HasElevation) Tx(Prosistel.StopNow(IdEl));
    }
}

// ---------------------------------------------------------------------- Hy-Gain DCU-1 / Rotor-EZ

/// <summary>AP1aaa CR va all'azimut; AI1; legge (";aaa"); ";" ferma. 4800 baud. Il DCU-1 originale non legge la posizione.</summary>
public static class Dcu1
{
    public static string Goto(double az) => "AP1" + ((int)Math.Round(Bearing.Norm360(az)) % 360).ToString("000", CultureInfo.InvariantCulture) + "\r";
    public const string Read = "AI1;";
    public const string Stop = ";";
}

public sealed class Dcu1Rotator : PortRotator
{
    bool _noRead;
    public Dcu1Rotator(SharedPort port, bool release = true) : base("DCU-1", port, release) { }
    public override string Name => "Hy-Gain DCU-1 / Rotor-EZ su " + Port.Name;
    public override bool CanReadPosition => !_noRead;

    protected override (double Az, double? El)? DoRead()
    {
        if (_noRead) return null;
        L.Discard(); L.Write(Dcu1.Read);
        var r = L.ReadCount(4, 1000);
        if (r == null && !Port.IsOpen) throw new IOException(Port.Name + ": porta persa");   // non è il controllore che non sa rispondere
        if (r == null) { _noRead = true; Trace?.Invoke("il controllore non risponde ad AI1;: lettura della posizione non disponibile (DCU-1 originale)"); return null; }
        string s = new(Encoding.ASCII.GetString(r).Where(char.IsDigit).ToArray());
        return s.Length == 0 ? null : (double.Parse(s, CultureInfo.InvariantCulture), null);
    }

    protected override void DoSet(double az, double? el) { L.Discard(); L.Write(Dcu1.Goto(az)); }
    protected override void DoStop() { L.Discard(); L.Write(Dcu1.Stop); }
}
