// YA-CONTEST — GPL-3.0-or-later
// Da uno a quattro rotori d'antenna: configurazione, scelta della strada (corsa, overlap, fine corsa a Sud, settori
// vietati), stop di sicurezza e scelta dei rotori da muovere secondo la banda. Idee riprese da YA-ROT di IC8TEM
// (GPL-3.0-or-later): rotori multipli con scostamento, settori vietati, nord passante, sicurezza sul movimento.
using System.Globalization;

namespace YaContest.Radio.Rotators;

/// <summary>Un rotore nelle impostazioni.</summary>
public sealed class RotorConfig
{
    public bool Enabled { get; set; } = true;
    public string Name { get; set; } = "";
    /// <summary>Colore della lancetta (#RRGGBB); vuoto = quello del tema (o del server remoto).</summary>
    public string Color { get; set; } = "";
    /// <summary>none | ya-rot | ya-rot-net | ip-trx-ctrl | hamlib | gs232 | spid | easycomm | prosistel | dcu1 | pstrotator | n1mm</summary>
    public string Type { get; set; } = "none";
    public int HamlibModel { get; set; } = 1;
    public string Port { get; set; } = "";
    /// <summary>host:porta dei tipi in rete; vuoto = quello di serie del tipo.</summary>
    public string Host { get; set; } = "";
    /// <summary>Rotore della stazione remota (ip-trx-ctrl): 1–4, 0 = tutti insieme.</summary>
    public int RemoteNumber { get; set; } = 1;
    /// <summary>Gradi aggiunti quando si girano più rotori insieme (180 = antenna posteriore).</summary>
    public double Offset { get; set; }
    /// <summary>Correzione della lettura: azimut dell'antenna = letto + AzOffset.</summary>
    public double AzOffset { get; set; }
    public int MinAz { get; set; }
    /// <summary>Fine della corsa in gradi del controllore; oltre 360 = overlap.</summary>
    public int MaxAz { get; set; } = 360;
    /// <summary>Rotore «nord passante»: il fine corsa è a Sud.</summary>
    public bool NorthPassing { get; set; }
    /// <summary>Bande servite (nomi di Band); vuoto = tutte.</summary>
    public List<string> Bands { get; set; } = new();
    /// <summary>Settori vietati, in senso orario: «300-20; 90-110».</summary>
    public string Sectors { get; set; } = "";
    public int BeamWidth { get; set; } = 30;
    public bool Bidirectional { get; set; }

    /// <summary>Il programma comanda direttamente il controllore, quindi sa da che parte girerà l'antenna.</summary>
    public bool KnowsPath => Type is "gs232" or "spid" or "easycomm" or "hamlib" or "prosistel" or "dcu1";
    /// <summary>Il controllore accetta comandi oltre 360°.</summary>
    public bool TakesOverlap => Type is "gs232" or "spid" or "easycomm" or "hamlib";

    /// <summary>Lista dal rotore unico delle versioni fino alla 0.9.1.</summary>
    public static List<RotorConfig> FromSingle(string type, int hamlibModel, string port, string host, int maxAz)
    {
        var l = new List<RotorConfig>();
        if (type is "none" or "") return l;
        var c = new RotorConfig { Type = type, HamlibModel = hamlibModel, Port = port, Host = type is "ya-rot" or "pstrotator" or "n1mm" ? host.Trim() : "" };
        if (c.TakesOverlap) c.MaxAz = Math.Clamp(maxAz, 360, 450);
        l.Add(c);
        return l;
    }

    /// <summary>Settori vietati scritti dall'utente; <paramref name="ok"/> falso se qualche pezzo non si legge.</summary>
    public static List<(double From, double Width)> ParseSectors(string? text, out bool ok)
    {
        ok = true;
        var l = new List<(double, double)>();
        foreach (var part in (text ?? "").Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var p = part.Trim();
            if (p.Length == 0) continue;
            var ab = p.Split('-', '–');
            if (ab.Length != 2 || !double.TryParse(ab[0].Trim(' ', '°'), NumberStyles.None, CultureInfo.InvariantCulture, out var a)
                || !double.TryParse(ab[1].Trim(' ', '°'), NumberStyles.None, CultureInfo.InvariantCulture, out var b) || a > 360 || b > 360) { ok = false; continue; }
            double w = Bearing.Norm360(b - a);
            if (w > 0) l.Add((Bearing.Norm360(a), w)); else ok = false;
        }
        return l;
    }
}

public enum RotorRefusal { None, OutOfTravel, ForbiddenSector }

/// <summary>Scelta del comando da mandare a un rotore.</summary>
public static class RotorPlanner
{
    /// <summary>
    /// Comando per portare l'antenna a <paramref name="antennaAz"/> partendo dalla lettura <paramref name="reading"/> (null se
    /// sconosciuta): la strada più breve dentro la corsa, che non finisce in un settore vietato e, se la strada è nota, non lo
    /// attraversa. Da dentro un settore vietato si può sempre uscire. null = rifiutato, con il motivo.
    /// </summary>
    public static double? Plan(RotorConfig c, double antennaAz, double? reading, out RotorRefusal why)
    {
        why = RotorRefusal.None;
        var sectors = RotorConfig.ParseSectors(c.Sectors, out _);
        double wanted = Bearing.Norm360(antennaAz - c.AzOffset);
        if (!c.KnowsPath)
        {
            // il giro lo decide un altro programma: si controlla solo dove si va
            var ends = c.Bidirectional ? new[] { wanted, Bearing.Norm360(wanted + 180) } : new[] { wanted };
            foreach (var e in ends.OrderBy(e => reading is double r ? Math.Abs(AngDiff(e, r)) : 0))
                if (!sectors.Any(s => Inside(e + c.AzOffset, s))) return e;
            why = RotorRefusal.ForbiddenSector;
            return null;
        }
        // corsa in gradi continui: di serie 0–360 (o fino a 450), col fine corsa a Sud 180–540
        double min = c.NorthPassing ? 180 : Math.Clamp(c.MinAz, 0, 359);
        double max = c.NorthPassing ? 540 : Math.Clamp(c.MaxAz, 1, c.TakesOverlap ? 450 : 360);
        double full = c.NorthPassing ? 540 : 360;   // il giro completo esatto coincide con l'inizio: 0, non 360
        double? from = reading is double p && !double.IsNaN(p) ? c.NorthPassing ? 180 + Bearing.Norm360(p - 180) : p : null;
        double? best = null; bool any = false;
        for (double t = wanted; t <= max + 1e-9; t += c.Bidirectional ? 180 : 360) Try(t);
        if (c.Bidirectional && wanted >= 180) Try(wanted - 180);
        if (best is double b) return c.NorthPassing ? Bearing.Norm360(b) : b;
        why = any ? RotorRefusal.ForbiddenSector : RotorRefusal.OutOfTravel;
        return null;

        void Try(double t)
        {
            if (t < min - 1e-9 || t > max + 1e-9 || (max <= full && t >= full - 1e-9)) return;
            any = true;
            if (sectors.Any(s => Inside(t + c.AzOffset, s))) return;
            if (from is double f && sectors.Any(s => !Inside(f + c.AzOffset, s) && Crosses(f + c.AzOffset, t + c.AzOffset, s))) return;
            if (best is not double cur || (from is double g ? Math.Abs(t - g) < Math.Abs(cur - g) - 1e-9 : t < cur)) best = t;
        }
    }

    static bool Inside(double az, (double From, double Width) s) { double d = Bearing.Norm360(az - s.From); return d > 1e-9 && d < s.Width - 1e-9; }

    static bool Crosses(double a, double b, (double From, double Width) s)
    {
        double lo = Math.Min(a, b), hi = Math.Max(a, b);
        for (double f = s.From - 720; f < hi; f += 360) if (f + s.Width > lo + 1e-9 && f < hi - 1e-9) return true;
        return false;
    }

    public static double AngDiff(double a, double b) { double d = (a - b) % 360; return d > 180 ? d - 360 : d < -180 ? d + 360 : d; }
}

/// <summary>Repeated: il rotore non è partito e il comando è stato ripetuto (il giro continua).</summary>
public enum RotorAlarm { None, Stalled, TooLong, Repeated }

/// <summary>Un rotore acceso: apparecchio, configurazione, movimento in corso.</summary>
public sealed class RotorUnit : IDisposable
{
    readonly object _lock = new();
    double _command, _lastPos;
    int _repeats;
    DateTime _started, _moved;

    public RotorUnit(RotorConfig config, IRotator rotator) { Config = config; Rotator = rotator; }
    public RotorConfig Config { get; }
    public IRotator Rotator { get; }
    public string Name => Config.Name.Length > 0 ? Config.Name : (Rotator as INamedRotor)?.RemoteName is { Length: > 0 } n ? n : Rotator.Name;
    public string Color => Config.Color.Length > 0 ? Config.Color : (Rotator as INamedRotor)?.RemoteColor ?? "";

    /// <summary>Azimut dell'antenna (0–360, lettura corretta); null se il rotore non lo dice.</summary>
    public double? Azimuth => Rotator.AzimuthDeg is double a ? Bearing.Norm360(a + Config.AzOffset) : null;
    /// <summary>Destinazione dell'antenna finché gira.</summary>
    public double? Target { get; private set; }
    public bool Moving { get; private set; }
    public RotorAlarm Alarm { get; private set; }
    /// <summary>Errore dell'ultimo comando; vuoto se è andato.</summary>
    public string CommandError { get; private set; } = "";
    /// <summary>La lettura è oltre il giro completo.</summary>
    public bool InOverlap => Rotator.AzimuthDeg is > 360;

    public bool ServesBand(string band) => Config.Bands.Count == 0 || Config.Bands.Contains(band, StringComparer.OrdinalIgnoreCase);

    /// <summary>Gira l'antenna verso <paramref name="az"/>; se è vietato non manda niente e dice perché.</summary>
    public RotorRefusal Goto(double az, DateTime? now = null)
    {
        var cmd = RotorPlanner.Plan(Config, az, Rotator.AzimuthDeg ?? Rotator.TargetDeg, out var why);
        if (cmd is not double c) return why;
        lock (_lock)
        {
            _command = c; _started = _moved = now ?? DateTime.UtcNow; _lastPos = Rotator.AzimuthDeg ?? double.NaN;
            Target = Bearing.Norm360(c + Config.AzOffset); Moving = true; Alarm = RotorAlarm.None; CommandError = ""; _repeats = 0;
        }
        Send(c);
        return RotorRefusal.None;
    }

    void Send(double c) => _ = Rotator.SetAzimuthAsync(c).ContinueWith(t =>
    {
        var ex = t.Exception!.InnerException ?? t.Exception;
        lock (_lock) { CommandError = ex.Message; Moving = false; }
    }, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);

    public void Stop()
    {
        lock (_lock) { Moving = false; Target = null; Alarm = RotorAlarm.None; }
        Rotator.Stop();
    }

    /// <summary>
    /// Controllo del movimento (una volta al secondo): arrivato, oppure STOP se la posizione non cambia per
    /// <paramref name="stallSec"/> o se il giro dura più di <paramref name="maxSec"/> (0 = controllo spento). Senza una posizione
    /// letta non si può giudicare: il giro si considera finito dopo il tempo massimo, senza allarme.
    /// Se il rotore non parte (comando perso) il comando si ripete a un terzo e a due terzi del tempo di blocco: lo STOP arriva
    /// comunque quando arrivava prima, un motore bloccato non resta alimentato di più.
    /// </summary>
    public RotorAlarm Tick(DateTime now, int stallSec, int maxSec)
    {
        double? again = null;
        lock (_lock)
        {
            if (!Moving) return RotorAlarm.None;
            double running = (now - _started).TotalSeconds;
            if (!Rotator.CanReadPosition || Rotator.AzimuthDeg is not double p)
            {
                if (running > (maxSec > 0 ? maxSec : 120)) { Moving = false; Target = null; }
                return RotorAlarm.None;
            }
            if (Math.Abs(RotorPlanner.AngDiff(p, _command)) <= 5)
            {
                // arrivato (molti controllori si fermano qualche grado prima)
                Moving = false; Target = null; return RotorAlarm.None;
            }
            if (double.IsNaN(_lastPos)) _lastPos = p;
            else if (Math.Abs(p - _lastPos) >= 1) { _lastPos = p; _moved = now; _repeats = 2; }   // partito: da qui in poi non si ripete
            // apparecchio scollegato: la posizione è vecchia, non è un blocco del rotore
            if (Rotator.Status != DeviceStatus.Connected) { _moved = now; if (maxSec <= 0 || running <= maxSec) return RotorAlarm.None; }
            Alarm = maxSec > 0 && running > maxSec ? RotorAlarm.TooLong : stallSec > 0 && (now - _moved).TotalSeconds > stallSec ? RotorAlarm.Stalled : RotorAlarm.None;
            if (Alarm != RotorAlarm.None) { Moving = false; Target = null; }
            else if (stallSec >= 6 && _repeats < 2 && running >= stallSec * (_repeats + 1) / 3.0) { _repeats++; again = _command; }
        }
        if (again is double c) { Send(c); return RotorAlarm.Repeated; }
        if (Alarm == RotorAlarm.None) return Alarm;
        Rotator.Stop();
        return Alarm;
    }

    public void Dispose() => Rotator.Dispose();
}

/// <summary>Nome e colore dati dal server (rotori della stazione remota).</summary>
public interface INamedRotor
{
    string RemoteName { get; }
    string RemoteColor { get; }
}

/// <summary>I rotori accesi e quale si comanda.</summary>
public sealed class RotorSet : IDisposable
{
    readonly List<RotorUnit> _units = new();
    public const int Max = 4;
    public IReadOnlyList<RotorUnit> Units => _units;
    /// <summary>Rotore comandato: null = quelli della banda in uso.</summary>
    public RotorUnit? Selected { get; set; }

    public RotorUnit Add(RotorConfig c, IRotator r) { var u = new RotorUnit(c, r); _units.Add(u); return u; }

    /// <summary>
    /// Rotori da muovere: quello scelto, altrimenti quelli della banda; se nessuno è associato alla banda, tutti.
    /// </summary>
    public IReadOnlyList<RotorUnit> For(string band)
    {
        if (Selected is { } s && _units.Contains(s)) return new[] { s };
        var l = _units.Where(u => u.ServesBand(band)).ToList();
        return l.Count > 0 ? l : _units;
    }

    /// <summary>Rotore di riferimento della banda (mappa, modulo VHF, RadioInfo): prima quelli legati proprio a lei.</summary>
    public RotorUnit? Primary(string band) => For(band).OrderBy(u => u.Config.Bands.Count == 0 ? 1 : 0).FirstOrDefault();

    /// <summary>Gira i rotori della banda; se sono più d'uno ognuno aggiunge il suo scostamento. Restituisce i rifiuti.</summary>
    public IReadOnlyList<(RotorUnit Unit, RotorRefusal Why)> Turn(string band, double az)
    {
        var l = For(band);
        var no = new List<(RotorUnit, RotorRefusal)>();
        foreach (var u in l)
        {
            var why = u.Goto(Bearing.Norm360(az + (l.Count > 1 ? u.Config.Offset : 0)));
            if (why != RotorRefusal.None) no.Add((u, why));
        }
        return no;
    }

    /// <summary>Ferma tutti i rotori, qualunque sia quello scelto.</summary>
    public void StopAll() { foreach (var u in _units) try { u.Stop(); } catch { } }

    public void Dispose() { foreach (var u in _units) try { u.Dispose(); } catch { } _units.Clear(); }
}
