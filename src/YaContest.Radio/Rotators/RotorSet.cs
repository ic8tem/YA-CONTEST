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
    /// <summary>Gradi oltre il giro completo per un «nord passante» (l'overlap sta a Sud); per gli altri vale <see cref="MaxAz"/>.</summary>
    public int NorthOverlap { get; set; }
    /// <summary>Bande servite (nomi di Band); vuoto = tutte.</summary>
    public List<string> Bands { get; set; } = new();
    /// <summary>Settori vietati, in senso orario: «300-20; 90-110». Solo gradi: li leggono così anche le versioni precedenti.</summary>
    public string Sectors { get; set; } = "";
    /// <summary>Gli stessi settori, uno per riga e col nome («120-150 tetto del vicino»); non vale se i gradi sono altri.</summary>
    public string SectorNames { get; set; } = "";
    /// <summary>Settori vietati da usare.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public IReadOnlyList<RotorSector> SectorList
    {
        get
        {
            if (_sectorKey == (Sectors, SectorNames) && _sectors != null) return _sectors;
            var l = RotorSectors.Parse(Sectors, out _); var named = RotorSectors.Parse(SectorNames, out _);
            _sectors = RotorSectors.Plain(named) == RotorSectors.Plain(l) ? named : l; _sectorKey = (Sectors, SectorNames);
            return _sectors;
        }
    }
    IReadOnlyList<RotorSector>? _sectors; (string, string) _sectorKey;
    /// <summary>Settori come si scrivono nella finestra; falso se qualche riga non si legge (allora non cambia niente).</summary>
    public bool SetSectors(string? text)
    {
        var l = RotorSectors.Parse(text, out bool ok);
        if (!ok) return false;
        Sectors = RotorSectors.Plain(l); SectorNames = l.Any(x => x.Name.Length > 0) ? RotorSectors.Lines(l) : "";
        return true;
    }
    public int BeamWidth { get; set; } = 30;
    public bool Bidirectional { get; set; }
    /// <summary>Rotore anche in elevazione (serve per inseguire la Luna).</summary>
    public bool Elevation { get; set; }
    /// <summary>Rampa: partenza e arrivo al 50 % e al 75 % della velocità, per i secondi indicati.</summary>
    public bool Ramp { get; set; }
    public double RampStart50 { get; set; } = 1;
    public double RampStart75 { get; set; } = 1;
    public double RampStop75 { get; set; } = 2;
    public double RampStop50 { get; set; } = 1;
    /// <summary>Tipi che sanno cambiare velocità: la rampa vale solo per loro.</summary>
    public bool TakesSpeed => Type is "gs232" or "ya-rot-net";
    public bool TakesElevation => Type is "gs232" or "spid" or "easycomm" or "hamlib" or "prosistel" or "ya-rot" or "ya-rot-net" or "pstrotator";

    /// <summary>Il programma comanda direttamente il controllore, quindi sa da che parte girerà l'antenna.</summary>
    public bool KnowsPath => Type is "gs232" or "spid" or "easycomm" or "hamlib" or "prosistel" or "dcu1";
    /// <summary>Il controllore accetta comandi oltre 360°.</summary>
    public bool TakesOverlap => Type is "gs232" or "spid" or "easycomm" or "hamlib";
    /// <summary>Anche oltre 540°, per l'overlap a Sud di un «nord passante» (il GS-232 si ferma a 450).</summary>
    public bool TakesNorthOverlap => Type is "spid" or "easycomm" or "hamlib";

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
        return RotorSectors.Parse(text, out ok).Select(s => (s.From, s.Width)).ToList();
    }
}

public enum RotorRefusal { None, OutOfTravel, ForbiddenSector }

/// <summary>Scelta del comando da mandare a un rotore.</summary>
public static class RotorPlanner
{
    /// <summary>
    /// Comando per portare l'antenna a <paramref name="antennaAz"/> partendo dalla lettura <paramref name="reading"/> (null se
    /// sconosciuta): la strada più breve dentro la corsa, che non finisce in un settore vietato e, se la strada è nota, non lo
    /// attraversa. Da dentro un settore vietato si può sempre uscire. null = rifiutato, con il motivo (e in <paramref name="hit"/> i settori).
    /// </summary>
    public static double? Plan(RotorConfig c, double antennaAz, double? reading, out RotorRefusal why, double? el = null, List<RotorSector>? hit = null)
    {
        // antenna alzata: il lobo di dietro guarda sotto terra, le due direzioni non sono più la stessa cosa
        bool both = c.Bidirectional && !(c.Elevation && el is > 5);
        why = RotorRefusal.None;
        var sectors = c.SectorList;
        double wanted = Bearing.Norm360(antennaAz - c.AzOffset);
        if (!c.KnowsPath)
        {
            // il giro lo decide un altro programma: si controlla solo dove si va
            var ends = both ? new[] { wanted, Bearing.Norm360(wanted + 180) } : new[] { wanted };
            foreach (var e in ends.OrderBy(e => reading is double r ? Math.Abs(AngDiff(e, r)) : 0))
                if (!Hit(sectors.Where(s => s.Contains(e + c.AzOffset)))) return e;
            why = RotorRefusal.ForbiddenSector;
            return null;
        }
        var (min, max) = Travel(c);
        double full = c.NorthPassing ? 540 : 360;   // il giro completo esatto coincide con l'inizio: 0, non 360
        double? from = reading is double p && !double.IsNaN(p) ? Continuous(c, p) : null;
        double? best = null; bool any = false;
        for (double t = wanted; t <= max + 1e-9; t += both ? 180 : 360) Try(t);
        if (both && wanted >= 180) Try(wanted - 180);
        if (best is double b) return Command(c, b);
        why = any ? RotorRefusal.ForbiddenSector : RotorRefusal.OutOfTravel;
        return null;

        void Try(double t)
        {
            if (t < min - 1e-9 || t > max + 1e-9 || (max <= full && t >= full - 1e-9)) return;
            any = true;
            if (Hit(sectors.Where(s => s.Contains(t + c.AzOffset)))) return;
            if (from is double f && Hit(sectors.Where(s => !s.Contains(f + c.AzOffset) && Crosses(f + c.AzOffset, t + c.AzOffset, s)))) return;
            if (best is not double cur || (from is double g ? Math.Abs(t - g) < Math.Abs(cur - g) - 1e-9 : t < cur)) best = t;
        }

        bool Hit(IEnumerable<RotorSector> l)
        {
            bool found = false;
            foreach (var s in l) { found = true; if (hit?.Contains(s) == false) hit.Add(s); }
            return found;
        }
    }

    /// <summary>Corsa in gradi continui: di serie 0–360 (o fino a 450); col fine corsa a Sud 180–540, più l'overlap.</summary>
    static (double Min, double Max) Travel(RotorConfig c) => c.NorthPassing ? (180, 540 + NorthOverlap(c)) : (Math.Clamp(c.MinAz, 0, 359), Math.Clamp(c.MaxAz, 1, c.TakesOverlap ? 450 : 360));
    static int NorthOverlap(RotorConfig c) => c.NorthPassing && c.TakesNorthOverlap ? Math.Clamp(c.NorthOverlap, 0, 90) : 0;

    /// <summary>Gradi da mandare al controllore: un «nord passante» riceve 0–360, e i gradi continui solo nell'overlap.</summary>
    public static double Command(RotorConfig c, double t) => !c.KnowsPath || c.NorthPassing && !(NorthOverlap(c) > 0 && t >= 540) ? Bearing.Norm360(t) : t;

    /// <summary>La lettura è nell'overlap, oltre il giro completo.</summary>
    public static bool InOverlap(RotorConfig c, double reading) => c.KnowsPath && c.NorthPassing ? NorthOverlap(c) > 0 && reading > 540 : reading > 360;

    /// <summary>
    /// Giro libero: fin dove si può andare in quel verso (+1 orario, −1 antiorario) dalla lettura <paramref name="reading"/>,
    /// in gradi continui: il fine corsa o il bordo di un settore vietato. Se la strada la decide un altro programma si va a
    /// passi di 90°. null = da quella parte non c'è più corsa.
    /// </summary>
    public static double? FreeEnd(RotorConfig c, double reading, int dir)
    {
        var (min, max) = Travel(c);
        double from = Continuous(c, reading);
        // il giro completo esatto per il controllore è di nuovo l'inizio: ci si ferma un grado prima
        double end = dir > 0 ? (Math.Abs(max - min - 360) < 1e-9 || max is 360 or 540 ? max - 1 : max) : min;
        if (!c.KnowsPath) { from = Bearing.Norm360(reading); end = from + dir * 90; }
        foreach (var s in c.SectorList)
        {
            // da dentro si può sempre uscire: la copia del settore che contiene l'antenna resta dietro, le altre fermano
            for (double f = s.From - c.AzOffset - 720; f <= 1080; f += 360)
                if (dir > 0 && f >= from - 1e-9 && f < end) end = f;
                else if (dir < 0 && f + s.Width <= from + 1e-9 && f + s.Width > end) end = f + s.Width;
        }
        return (end - from) * dir > 2 ? end : null;
    }

    /// <summary>La lettura in gradi continui della corsa.</summary>
    public static double Continuous(RotorConfig c, double reading) => c.KnowsPath && c.NorthPassing && !(NorthOverlap(c) > 0 && reading >= 540) ? 180 + Bearing.Norm360(reading - 180) : reading;

    static bool Crosses(double a, double b, RotorSector s)
    {
        double lo = Math.Min(a, b), hi = Math.Max(a, b);
        for (double f = s.From - 720; f < hi; f += 360) if (f + s.Width > lo + 1e-9 && f < hi - 1e-9) return true;
        return false;
    }

    public static double AngDiff(double a, double b) { double d = (a - b) % 360; return d > 180 ? d - 360 : d < -180 ? d + 360 : d; }
}

/// <summary>Repeated: il rotore non è partito e il comando è stato ripetuto (il giro continua). WrongWay: gira dalla parte opposta a quella chiesta.</summary>
public enum RotorAlarm { None, Stalled, TooLong, Repeated, WrongWay }

/// <summary>Un rotore acceso: apparecchio, configurazione, movimento in corso.</summary>
public sealed partial class RotorUnit : IDisposable
{
    readonly object _lock = new();
    double _command, _lastPos;
    int _repeats, _free;
    double _freeEnd;
    double _coast;           // secondi in cui l'antenna, già in movimento, può ancora andare per inerzia nel verso di prima
    int _way; double _mark;   // verso che l'operatore ha chiesto a un programma esterno, e il punto più avanti raggiunto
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
    /// <summary>Fermato per sicurezza: si muove solo con un comando a mano. Lo toglie il primo comando accettato, non lo STOP.</summary>
    public bool NeedsHand { get; internal set; }
    /// <summary>Errore dell'ultimo comando; vuoto se è andato.</summary>
    public string CommandError { get; private set; } = "";
    /// <summary>La lettura è oltre il giro completo.</summary>
    public bool InOverlap => Rotator.AzimuthDeg is double a && RotorPlanner.InOverlap(Config, a);

    public bool ServesBand(string band) => Config.Bands.Count == 0 || Config.Bands.Contains(band, StringComparer.OrdinalIgnoreCase);

    /// <summary>Gira l'antenna verso <paramref name="az"/>; se è vietato non manda niente e dice perché.</summary>
    public RotorRefusal Goto(double az, DateTime? now = null, double? el = null)
    {
        var cmd = RotorPlanner.Plan(Config, az, Rotator.AzimuthDeg ?? Rotator.TargetDeg, out var why, Config.Elevation ? el ?? Rotator.ElevationDeg : null);
        if (cmd is not double c) return why;
        RampStart(now ?? DateTime.UtcNow, Rotator.AzimuthDeg is double here ? RotorPlanner.AngDiff(c, here) : 0);
        lock (_lock)
        {
            ForgetStop(); _free = _way = 0; _command = c; _started = _moved = now ?? DateTime.UtcNow; _lastPos = Rotator.AzimuthDeg ?? double.NaN; _nudge = null;
            Target = Bearing.Norm360(c + Config.AzOffset); Moving = true; NeedsHand = false; Alarm = RotorAlarm.None; CommandError = ""; _repeats = 0;
        }
        Send(c, Config.Elevation ? el : null);
        return RotorRefusal.None;
    }

    /// <summary>Giro libero in corso: +1 orario, −1 antiorario, 0 = no.</summary>
    public int FreeTurn => _free;

    /// <summary>Gira in un verso finché non si preme STOP, o fino al fine corsa; falso se non si può.</summary>
    public bool Free(int dir, DateTime? now = null)
    {
        dir = Math.Sign(dir);
        if (dir == 0 || !Rotator.CanReadPosition || Rotator.AzimuthDeg is not double p || RotorPlanner.FreeEnd(Config, p, dir) is not double end) return false;
        RampStart(now ?? DateTime.UtcNow, dir);
        lock (_lock)
        {
            ForgetStop(); _coast = Moving ? 4 : 0; _free = dir; _way = Config.KnowsPath ? 0 : dir; _mark = p; _freeEnd = end; _nudge = null; _command = RotorPlanner.Command(Config, end);
            _started = _moved = now ?? DateTime.UtcNow; _lastPos = p;
            Target = Bearing.Norm360(end + Config.AzOffset); Moving = true; NeedsHand = false; Alarm = RotorAlarm.None; CommandError = ""; _repeats = 0;
        }
        Send(_command);
        return true;
    }

    (double Az, DateTime At)? _nudge;   // ultimo passo: i clic in fila si sommano

    /// <summary>
    /// Passo di pochi gradi da dov'è l'antenna; se un passo è appena stato dato, o il rotore gira verso una meta, dalla meta.
    /// A fine corsa si rifiuta: per un grado non si fa il giro dall'altra parte.
    /// </summary>
    public RotorRefusal Nudge(double deg, DateTime? now = null)
    {
        var t = now ?? DateTime.UtcNow;
        double? from = _nudge is { } n && (t - n.At).TotalSeconds < 5 ? n.Az : Moving && _free == 0 && Target is double g ? g : Azimuth;
        if (from is not double f || !Rotator.CanReadPosition || Rotator.AzimuthDeg is not double p) return RotorRefusal.OutOfTravel;
        double to = Bearing.Norm360(f + deg);
        if (Config.KnowsPath)
        {
            if (RotorPlanner.Plan(Config, to, p, out var why, Rotator.ElevationDeg) is not double c) return why;
            double turn = RotorPlanner.Continuous(Config, c) - RotorPlanner.Continuous(Config, p), wanted = RotorPlanner.AngDiff(to, Bearing.Norm360(p + Config.AzOffset));
            if (Math.Abs(turn - wanted) > 90) return RotorRefusal.OutOfTravel;
        }
        else if (RotorPlanner.Plan(Config, to, p, out var why2, Rotator.ElevationDeg) is not double e) return why2;
        else if (Math.Abs(RotorPlanner.AngDiff(e + Config.AzOffset, to)) > 90) return RotorRefusal.ForbiddenSector;   // l'altro capo dell'antenna: per un passo non si fa mezzo giro
        bool was = Moving;
        var no = Goto(to, t);
        if (no == RotorRefusal.None)
            lock (_lock) { _nudge = (to, t); if (!Config.KnowsPath) { _coast = was ? 4 : 0; _way = Math.Sign(RotorPlanner.AngDiff(_command, p)); _mark = p; } }
        return no;
    }

    /// <summary>Prova: 10° in senso orario, o antiorario se di là non si può. Dice il verso preso (0 = rifiutata da tutte e due le parti).</summary>
    public (int Dir, RotorRefusal Why) TestTurn(DateTime? now = null)
    {
        _nudge = null;   // si parte da dov'è l'antenna, non dalla meta di un passo precedente
        if (Nudge(10, now) is var why && why == RotorRefusal.None) return (1, why);
        return Nudge(-10, now) == RotorRefusal.None ? (-1, RotorRefusal.None) : (0, why);
    }

    // ---- rampa di velocità (RotorRamp)
    bool _ramping; int _rampPct = 100, _rampDir; double _rampPos, _cruise; DateTime _rampAt, _rampMoved, _rampRead;
    ISpeedRotator? Speedy => Config.Ramp && Config.TakesSpeed && Rotator is ISpeedRotator { CanSpeed: true } s ? s : null;
    /// <summary>Velocità in uso mentre la rampa lavora; null = a velocità piena o senza rampa.</summary>
    public int? RampPercent => _ramping && _rampPct < 100 ? _rampPct : null;

    void RampStart(DateTime now, double turn)
    {
        if (Speedy is not { } s || Rotator.AzimuthDeg is not double) return;   // senza posizione non si saprebbe quando accelerare
        int dir = Math.Sign(turn);
        lock (_lock)
        {
            // già in corsa nello stesso verso (passi in fila, Luna): non si riparte piano
            if (_ramping && dir == _rampDir) { _rampMoved = now; return; }
            _ramping = true; _rampDir = dir; _rampAt = _rampMoved = _rampRead = now; _rampPos = Rotator.AzimuthDeg ?? 0;
            _rampPct = RotorRamp.Percent(Config, 0, double.MaxValue, _cruise);
        }
        s.SetSpeed(_rampPct);
    }

    /// <summary>Da chiamare quattro volte al secondo mentre il rotore gira. Alla fine la velocità torna al 100 %.</summary>
    public void RampTick(DateTime now)
    {
        if (!_ramping || Speedy is not { } s || Rotator.AzimuthDeg is not double p) { RampEnd(); return; }
        int want;
        lock (_lock)
        {
            double d = Math.Abs(RotorPlanner.AngDiff(p, _rampPos)), dt = (now - _rampRead).TotalSeconds;
            if (d >= 1)
            {
                if (_rampPct == 100 && dt > 0.2 && d / dt is > 0.3 and < 30) _cruise = _cruise > 0 ? _cruise * 0.8 + d / dt * 0.2 : d / dt;
                _rampPos = p; _rampMoved = _rampRead = now;
            }
            double togo = Config.KnowsPath ? Math.Abs(RotorPlanner.Continuous(Config, p) - (_free != 0 ? _freeEnd : RotorPlanner.Continuous(Config, _command))) : Math.Abs(RotorPlanner.AngDiff(p, _command));
            bool still = (now - _rampMoved).TotalSeconds > (Moving ? 4 : 2);
            if (togo < 1 || still) { _ramping = false; want = 100; }
            else want = RotorRamp.Percent(Config, (now - _rampAt).TotalSeconds, togo, _cruise);
            if (want == _rampPct) return;
            _rampPct = want;
        }
        s.SetSpeed(want);
    }

    void RampEnd() { if (!_ramping) return; _ramping = false; _rampPct = 100; Speedy?.SetSpeed(100); }

    void Send(double c, double? el = null) => _ = Rotator.SetAzimuthAsync(c, el).ContinueWith(t =>
    {
        var ex = t.Exception!.InnerException ?? t.Exception;
        lock (_lock) { CommandError = ex.Message; Moving = false; _free = 0; }
    }, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);

    /// <summary>Manda lo STOP. Se è arrivato e se l'antenna si è fermata lo dice <see cref="TickStop"/>.</summary>
    public void Stop(DateTime? now = null)
    {
        lock (_lock) { Moving = false; Target = null; Alarm = RotorAlarm.None; _free = _way = 0; _nudge = null; }
        BeginStop(now ?? DateTime.UtcNow, auto: false); RampEnd();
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
            if (_free != 0 && !Config.KnowsPath && Math.Abs(RotorPlanner.AngDiff(p, _command)) <= 45
                && RotorPlanner.FreeEnd(Config, p, _free) is double go && Math.Abs(RotorPlanner.AngDiff(go, _command)) > 10)
            {   // la strada la decide un altro programma: si sposta la meta più avanti, sempre a meno di mezzo giro
                _freeEnd = go; _command = RotorPlanner.Command(Config, go); Target = Bearing.Norm360(go + Config.AzOffset); again = _command;
            }
            // nel giro libero la meta può essere a quasi un giro da qui: si confrontano i gradi della corsa, non la direzione
            else if (_free != 0 && Config.KnowsPath ? Math.Abs(RotorPlanner.Continuous(Config, p) - _freeEnd) <= 5 : Math.Abs(RotorPlanner.AngDiff(p, _command)) <= 5)
            {
                // passo su un programma esterno: la lettura può essere ancora quella di partenza, si guarda prima da che parte va
                if (_way != 0 && _free == 0 && running < 6) return RotorAlarm.None;
                _free = _way = 0;
                // arrivato (molti controllori si fermano qualche grado prima)
                Moving = false; Target = null; return RotorAlarm.None;
            }
            if (double.IsNaN(_lastPos)) _lastPos = p;
            else if (Math.Abs(p - _lastPos) >= 1) { _lastPos = p; _moved = now; _repeats = 2; }   // partito: da qui in poi non si ripete
            // apparecchio scollegato: la posizione è vecchia, non è un blocco del rotore
            if (Rotator.Status != DeviceStatus.Connected) { _moved = now; if (maxSec <= 0 || running <= maxSec) return RotorAlarm.None; }
            Alarm = maxSec > 0 && running > maxSec ? RotorAlarm.TooLong : stallSec > 0 && (now - _moved).TotalSeconds > stallSec ? RotorAlarm.Stalled : RotorAlarm.None;
            if (_way != 0 && Alarm == RotorAlarm.None)
            {   // il giro lo fa un altro programma: se per il suo fine corsa prende l'altra strada, si ferma
                double d = RotorPlanner.AngDiff(p, _mark) * _way;
                if (d > 0 || running < _coast) _mark = p; else if (d < -8) Alarm = RotorAlarm.WrongWay;
            }
            if (Alarm != RotorAlarm.None) { NeedsHand = true; Moving = false; Target = null; _free = _way = 0; again = null; _nudge = null; }
            else if (again == null && stallSec >= 6 && _repeats < 2 && running >= stallSec * (_repeats + 1) / 3.0) { _repeats++; again = _command; }
        }
        if (again is double c) { Send(c); return _free != 0 && !Config.KnowsPath ? RotorAlarm.None : RotorAlarm.Repeated; }
        if (Alarm == RotorAlarm.None) return Alarm;
        BeginStop(now, auto: true); RampEnd();
        return Alarm;
    }

    /// <summary>Il giro libero dura finché non si preme STOP: a programma chiuso lo STOP non c'è più, quindi si ferma qui.</summary>
    public void Dispose() { if (_free != 0 || _stop is StopPhase.Sending or StopPhase.Failed) Stop(); else RampEnd(); Rotator.Dispose(); }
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

    public RotorUnit Add(RotorConfig c, IRotator r)
    {
        var u = new RotorUnit(c, r) { NeedsHand = _needHand.Contains(Key(c)) }; _units.Add(u);
        if (_stopDue.Remove(Key(c))) u.Stop();   // non è ancora collegato: lo si ritenta finché arriva, come prima
        return u;
    }
    // il fermo di sicurezza resta anche quando i rotori si riaprono (un OK in qualunque finestra delle impostazioni)
    readonly HashSet<(string, string, string, int)> _needHand = new();
    readonly HashSet<(string, string, string, int)> _stopDue = new();   // STOP non ancora arrivato: passa al rotore riaperto
    static (string, string, string, int) Key(RotorConfig c) => (c.Type, c.Port, c.Host, c.RemoteNumber);

    /// <summary>
    /// Rotori da muovere: quello scelto, altrimenti quelli della banda. Vuoto se nessuno la serve: allora non si muove niente.
    /// </summary>
    public IReadOnlyList<RotorUnit> For(string band)
    {
        if (Selected is { } s && _units.Contains(s)) return new[] { s };
        return _units.Where(u => u.ServesBand(band)).ToList();
    }

    string? _band;
    /// <summary>Banda in uso: se è cambiata il comando passa ai rotori di quella banda. Nessuna antenna si muove né si ferma.</summary>
    public void SetBand(string band)
    {
        if (_band != null && !_band.Equals(band, StringComparison.OrdinalIgnoreCase)) Selected = null;
        _band = band;
    }

    /// <summary>Rotore di riferimento della banda (mappa, modulo VHF, RadioInfo): prima quelli legati proprio a lei.</summary>
    public RotorUnit? Primary(string band) => For(band).OrderBy(u => u.Config.Bands.Count == 0 ? 1 : 0).FirstOrDefault();

    /// <summary>Perché <paramref name="u"/> ha rifiutato (con «Tutti» la sua direzione ha in più lo scostamento).</summary>
    public string WhyNot(RotorUnit u, string band, double az, RotorRefusal why) =>
        RotorSectors.WhyNot(u.Config, az + (For(band).Count > 1 ? u.Config.Offset : 0), u.Rotator.AzimuthDeg ?? u.Rotator.TargetDeg, why, u.Config.Elevation ? u.Rotator.ElevationDeg : null);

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

    public void Dispose()
    {
        foreach (var u in _units)
        {
            bool due = u.StopLost;
            if (due) _stopDue.Add(Key(u.Config)); else _stopDue.Remove(Key(u.Config));
            if (u.NeedsHand || due) _needHand.Add(Key(u.Config)); else _needHand.Remove(Key(u.Config));
            try { u.Dispose(); } catch { }
        }
        _units.Clear();
    }
}
