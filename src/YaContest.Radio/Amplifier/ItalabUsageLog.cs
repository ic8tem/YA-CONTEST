// YA-CONTEST — GPL-3.0-or-later
// Derivato da PC Controller 1K di IC8TEM (UsageLog.cs), riusato con il permesso dell'autore.
using System.Globalization;
using System.Text;

namespace YaContest.Radio.Amplifier;

/// <summary>
/// Registro eventi e ore di utilizzo dell'amplificatore, nella cartella indicata (es. Dati\Amplificatore):
///   eventi_AAAA-MM.csv      un evento per riga (data;ora;evento;dettaglio)
///   sessioni.csv            una riga per sessione (riepilogo alla chiusura)
///   totali.txt              contatori cumulativi (ore programma, ore collegato, ore in trasmissione)
///   sessione_in_corso.txt   salvataggio ogni minuto, recuperato se il programma si chiude male
/// CSV con separatore ';' e virgola decimale (si aprono in Excel). Stesso formato del programma originale, quindi la
/// cartella LOG di PC Controller 1K si può continuare a usare. Thread-safe.
/// </summary>
public sealed class ItalabUsageLog
{
    public const double SwrWarn = 2.0;     // ROS da segnalare come "alto"
    const double TxMinW = 5;               // potenza minima per considerare l'amplificatore in trasmissione
    static readonly TimeSpan PowerStale = TimeSpan.FromSeconds(2);
    static readonly string[] BandNames = ItalabBands.PositionNames;
    static readonly string[] AlarmNames = { "", "", "RESET", "ON AIR", "SWR", "PWR", "CURR", "TEMP" };

    readonly object _lock = new();
    readonly Func<DateTime> _now;

    public ItalabUsageLog(string folder, Func<DateTime>? clock = null)
    {
        Folder = folder;
        _now = clock ?? (() => DateTime.Now);
    }

    public string Folder { get; }
    string SessionsFile => Path.Combine(Folder, "sessioni.csv");
    string TotalsFile => Path.Combine(Folder, "totali.txt");
    string CheckpointFile => Path.Combine(Folder, "sessione_in_corso.txt");
    string EventsFile => Path.Combine(Folder, $"eventi_{_now():yyyy-MM}.csv");

    // ---- sessione ----
    DateTime _start, _last;
    TimeSpan _connected, _tx;
    readonly TimeSpan[] _txBand = new TimeSpan[BandNames.Length + 1]; // ultimo = banda sconosciuta
    double _pMax, _swrMax, _swrSum, _swrTime, _tMin = double.NaN, _tMax = double.NaN;
    readonly int[] _alarmCount = new int[8];
    int _txCount, _swrHighCount;
    DateTime _lastCheckpoint;
    bool _started;

    // ---- stato attuale ----
    bool _isConnected, _onAir, _inTx;
    int _band = -1;
    double _pwr, _ref;
    DateTime _powerTime = DateTime.MinValue;
    readonly bool[] _alarmOn = new bool[8];

    // ---- trasmissione in corso ----
    DateTime _txStart;
    double _txPMax, _txSwrMax, _txSwrSum, _txSwrTime;
    bool _txSwrWarned;

    // ================= ciclo di vita =================

    public void Start()
    {
        lock (_lock)
        {
            if (_started) return;
            _started = true;
            try { Directory.CreateDirectory(Folder); } catch { }
            RecoverInterruptedSession();
            _start = _last = _lastCheckpoint = _now();
            Event("PROGRAMMA", "avvio");
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            if (!_started) return;
            _started = false;
            Tick();
            if (_inTx) EndTx(_now());
            if (_isConnected) Event("SCOLLEGATO", "chiusura programma");
            _isConnected = false;
            var end = _now();
            var totals = LoadTotals();
            totals["ore_programma"] += (end - _start).TotalHours;
            totals["ore_connesso"] += _connected.TotalHours;
            totals["ore_trasmissione"] += _tx.TotalHours;
            totals["sessioni"] += 1;
            SaveTotals(totals);
            AppendSession(SessionRow(end, totals, interrupted: false));
            Event("PROGRAMMA", "chiusura - " + Summary(end, totals));
            try { File.Delete(CheckpointFile); } catch { }
        }
    }

    /// <summary>Da chiamare circa una volta al secondo (lo fa ItalabAmplifier).</summary>
    public void Tick()
    {
        lock (_lock)
        {
            if (!_started) return;
            var now = _now();
            var dt = now - _last;
            _last = now;
            if (dt < TimeSpan.Zero || dt > TimeSpan.FromMinutes(5)) dt = TimeSpan.Zero; // cambio ora / sospensione

            if (_isConnected) _connected += dt;
            bool tx = _isConnected && (_onAir || FreshPower >= TxMinW);
            if (tx && !_inTx) BeginTx(now);
            else if (!tx && _inTx) EndTx(now);

            if (_inTx)
            {
                _tx += dt;
                _txBand[_band >= 0 && _band < BandNames.Length ? _band : BandNames.Length] += dt;
                double swr = CurrentSwr();
                if (!double.IsNaN(swr) && !double.IsInfinity(swr))
                {
                    double s = dt.TotalSeconds;
                    _swrSum += swr * s; _swrTime += s;
                    _txSwrSum += swr * s; _txSwrTime += s;
                }
            }

            if (now - _lastCheckpoint >= TimeSpan.FromMinutes(1))
            {
                _lastCheckpoint = now;
                try { File.WriteAllText(CheckpointFile, SessionRow(now, LoadTotals(), interrupted: true), Encoding.UTF8); } catch { }
            }
        }
    }

    // ================= eventi =================

    public void Connected(string port, string mode)
    {
        lock (_lock) { Tick(); _isConnected = true; Event("COLLEGATO", $"{port} ({mode})"); }
    }

    public void Disconnected(string why)
    {
        lock (_lock)
        {
            if (!_isConnected) return;
            Tick();
            if (_inTx) EndTx(_now());
            _isConnected = false;
            Event("SCOLLEGATO", why);
        }
    }

    public void PortError(string msg) { lock (_lock) Event("ERRORE PORTA", msg); }
    public void Note(string what, string detail) { lock (_lock) Event(what, detail); }
    public void Command(string what) { lock (_lock) Event("COMANDO PC", what); }

    public void Band(int n)
    {
        lock (_lock)
        {
            if (n == _band) return;
            Tick();
            _band = n;
            Event("BANDA", n >= 0 && n < BandNames.Length ? BandNames[n] + " m" : "sconosciuta");
        }
    }

    public void AutoMode(bool auto) { lock (_lock) Event("MODO", auto ? "AUTO" : "MANUALE"); }
    public void Operate(bool on) { lock (_lock) Event("OPERATE", on ? "ON" : "OFF"); }

    /// <summary>Spie P2..P7 (2 RESET, 3 ON AIR, 4 SWR, 5 PWR, 6 CURR, 7 TEMP); registra solo i cambi di stato.</summary>
    public void Indicator(int n, bool on)
    {
        lock (_lock)
        {
            if (n < 2 || n > 7 || _alarmOn[n] == on) return;
            _alarmOn[n] = on;
            if (n == 3)
            {
                Tick();
                _onAir = on;
                Tick();
                return;   // ON AIR: si registra come trasmissione, non come allarme
            }
            if (on) _alarmCount[n]++;
            string ctx = $"banda {BandLabel}, {Fmt(_pwr, 0)} W diretta, {Fmt(_ref, 0)} W riflessa, ROS {SwrText(CurrentSwr())}";
            Event(on ? "ALLARME " + AlarmNames[n] : "FINE ALLARME " + AlarmNames[n], on ? ctx : "");
        }
    }

    public void Power(double pwrW, double refW)
    {
        lock (_lock)
        {
            _pwr = pwrW; _ref = refW; _powerTime = _now();
            if (!_inTx) return;
            _txPMax = Math.Max(_txPMax, pwrW);
            _pMax = Math.Max(_pMax, pwrW);
            double swr = CurrentSwr();
            if (double.IsNaN(swr)) return;
            _txSwrMax = Math.Max(_txSwrMax, swr);
            _swrMax = Math.Max(_swrMax, swr);
            if (swr >= SwrWarn && !_txSwrWarned)
            {
                _txSwrWarned = true;
                _swrHighCount++;
                Event("ROS ALTO", $"ROS {SwrText(swr)}, banda {BandLabel}, {Fmt(pwrW, 0)} W diretta, {Fmt(refW, 0)} W riflessa");
            }
        }
    }

    public void Temperature(double t)
    {
        lock (_lock)
        {
            if (double.IsNaN(_tMin) || t < _tMin) _tMin = t;
            if (double.IsNaN(_tMax) || t > _tMax) _tMax = t;
        }
    }

    // ================= trasmissioni =================

    void BeginTx(DateTime now)
    {
        _inTx = true;
        _txCount++;
        _txStart = now;
        _txPMax = _txSwrMax = _txSwrSum = _txSwrTime = 0;
        _txSwrWarned = false;
    }

    void EndTx(DateTime now)
    {
        _inTx = false;
        var d = now - _txStart;
        string avg = _txSwrTime > 0 ? SwrText(_txSwrSum / _txSwrTime) : "--";
        string max = _txSwrMax > 0 ? SwrText(_txSwrMax) : "--";
        Event("TX", $"durata {Dur(d)}, banda {BandLabel}, Pmax {Fmt(_txPMax, 0)} W, ROS max {max}, ROS medio {avg}");
    }

    double FreshPower => _now() - _powerTime <= PowerStale ? _pwr : 0;

    double CurrentSwr() => _now() - _powerTime > PowerStale ? double.NaN : ItalabStatus.ComputeSwr(_pwr, _ref, TxMinW);

    string BandLabel => _band >= 0 && _band < BandNames.Length ? BandNames[_band] + " m" : "?";

    // ================= riepiloghi =================

    const string SessionHeader =
        "inizio;fine;durata programma;tempo collegato;tempo TX;trasmissioni;" +
        "TX 160;TX 80;TX 40;TX 30/20;TX 17/15;TX 12/10;TX 6;TX banda ?;" +
        "Pmax W;ROS max;ROS medio;ROS alto (volte);all. SWR;all. PWR;all. CURR;all. TEMP;T min;T max;" +
        "totale ore programma;totale ore collegato;totale ore TX;note";

    string SessionRow(DateTime end, Dictionary<string, double> totals, bool interrupted)
    {
        double addProg = interrupted ? (end - _start).TotalHours : 0;   // nei totali salvati non c'è ancora
        double addConn = interrupted ? _connected.TotalHours : 0;
        double addTx = interrupted ? _tx.TotalHours : 0;
        var f = new List<string>
        {
            _start.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), end.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            Dur(end - _start), Dur(_connected), Dur(_tx), _txCount.ToString(CultureInfo.InvariantCulture),
        };
        f.AddRange(_txBand.Select(Dur));
        f.Add(Fmt(_pMax, 0));
        f.Add(_swrMax > 0 ? SwrText(_swrMax) : "");
        f.Add(_swrTime > 0 ? SwrText(_swrSum / _swrTime) : "");
        f.Add(_swrHighCount.ToString(CultureInfo.InvariantCulture));
        for (int a = 4; a <= 7; a++) f.Add(_alarmCount[a].ToString(CultureInfo.InvariantCulture));
        f.Add(double.IsNaN(_tMin) ? "" : Fmt(_tMin, 1));
        f.Add(double.IsNaN(_tMax) ? "" : Fmt(_tMax, 1));
        f.Add(Fmt(totals["ore_programma"] + addProg, 2));
        f.Add(Fmt(totals["ore_connesso"] + addConn, 2));
        f.Add(Fmt(totals["ore_trasmissione"] + addTx, 2));
        f.Add(interrupted ? "sessione interrotta (recuperata dall'ultimo salvataggio)" : "");
        return string.Join(";", f);
    }

    string Summary(DateTime end, Dictionary<string, double> totals) =>
        $"programma {Dur(end - _start)}, collegato {Dur(_connected)}, TX {Dur(_tx)} in {_txCount} trasmissioni, " +
        $"Pmax {Fmt(_pMax, 0)} W, ROS max {(_swrMax > 0 ? SwrText(_swrMax) : "--")}, " +
        $"ROS medio {(_swrTime > 0 ? SwrText(_swrSum / _swrTime) : "--")}; " +
        $"totali: {Fmt(totals["ore_programma"], 1)} h programma, {Fmt(totals["ore_trasmissione"], 1)} h TX";

    void AppendSession(string row)
    {
        try
        {
            bool head = !File.Exists(SessionsFile);
            File.AppendAllText(SessionsFile, (head ? SessionHeader + "\r\n" : "") + row + "\r\n", Encoding.UTF8);
        }
        catch { }
    }

    void RecoverInterruptedSession()
    {
        try
        {
            if (!File.Exists(CheckpointFile)) return;
            var row = File.ReadAllText(CheckpointFile).Trim();
            File.Delete(CheckpointFile);
            if (row.Length == 0) return;
            AppendSession(row);
            var f = row.Split(';');
            if (f.Length < 5) return;
            var totals = LoadTotals();
            totals["ore_programma"] += ParseDur(f[2]).TotalHours;
            totals["ore_connesso"] += ParseDur(f[3]).TotalHours;
            totals["ore_trasmissione"] += ParseDur(f[4]).TotalHours;
            totals["sessioni"] += 1;
            SaveTotals(totals);
            Event("PROGRAMMA", $"recuperata sessione interrotta del {f[0]}");
        }
        catch { }
    }

    Dictionary<string, double> LoadTotals()
    {
        var d = new Dictionary<string, double>
        {
            ["ore_programma"] = 0, ["ore_connesso"] = 0, ["ore_trasmissione"] = 0, ["sessioni"] = 0,
        };
        try
        {
            if (File.Exists(TotalsFile))
                foreach (var line in File.ReadAllLines(TotalsFile))
                {
                    var kv = line.Split('=', 2);
                    if (kv.Length == 2 && d.ContainsKey(kv[0].Trim()) &&
                        double.TryParse(kv[1].Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
                        d[kv[0].Trim()] = v;
                }
        }
        catch { }
        return d;
    }

    void SaveTotals(Dictionary<string, double> d)
    {
        try
        {
            var sb = new StringBuilder();
            sb.Append("# Amplificatore Italab - contatori cumulativi (ore)\r\n");
            foreach (var kv in d) sb.Append(kv.Key).Append('=').Append(kv.Value.ToString("0.0000", CultureInfo.InvariantCulture)).Append("\r\n");
            File.WriteAllText(TotalsFile, sb.ToString());
        }
        catch { }
    }

    void Event(string what, string detail)
    {
        try
        {
            var now = _now();
            bool head = !File.Exists(EventsFile);
            File.AppendAllText(EventsFile,
                (head ? "data;ora;evento;dettaglio\r\n" : "") +
                $"{now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)};{now.ToString("HH:mm:ss", CultureInfo.InvariantCulture)};{what};{detail.Replace(';', ',')}\r\n", Encoding.UTF8);
        }
        catch { }
    }

    // ================= formati =================

    public static string Fmt(double v, int dec) =>
        v.ToString("F" + dec, CultureInfo.InvariantCulture).Replace('.', ',');

    static string SwrText(double swr) =>
        double.IsNaN(swr) ? "--" : double.IsInfinity(swr) ? ">50" : Fmt(swr, 2);

    static string Dur(TimeSpan t) => $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}";

    static TimeSpan ParseDur(string s)
    {
        var p = s.Split(':');
        return p.Length == 3 && int.TryParse(p[0], out var h) && int.TryParse(p[1], out var m) && int.TryParse(p[2], out var sec)
            ? new TimeSpan(h, m, sec) : TimeSpan.Zero;
    }
}
