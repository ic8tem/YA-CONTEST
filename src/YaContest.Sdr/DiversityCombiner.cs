// YA-CONTEST — GPL-3.0-or-later
// Diversity per il CW fra l'audio della radio e quello dell'SDR (o di due ricevitori). I due flussi arrivano con
// ritardi diversi (scheda audio contro USB/rete): il ritardo si stima confrontando gli inviluppi alla nota del CW e
// si compensa. Poi a ogni blocco di 10 ms si sceglie il ricevitore con il rapporto segnale/rumore migliore, con
// isteresi e dissolvenza, così il decodificatore vede un solo tono senza battimenti (una somma di toni con fase
// diversa creerebbe evanescenze). Il rumore si stima dagli istanti di silenzio (minimo mobile dell'inviluppo).
namespace YaContest.Sdr;

public sealed class DiversityCombiner
{
    readonly int _rate, _block;
    readonly double _pitch;
    readonly Queue<float> _a = new(), _b = new();
    readonly Channel _ca = new(), _cb = new();
    readonly List<double> _envA = new(), _envB = new();
    int _lagBlocks;                 // ritardo di B rispetto ad A, in blocchi (positivo = B arriva dopo)
    int _skipA, _skipB;             // campioni ancora da scartare per applicare il ritardo (anche se non sono ancora arrivati)
    int _sel;                       // 0 = A, 1 = B
    double _fade = 1;               // 1 = tutto A, 0 = tutto B
    int _hold;
    readonly int _maxLag;

    /// <summary>Margine (dB) che il secondo ricevitore deve avere per prendere il posto del primo.</summary>
    public double HysteresisDb { get; set; } = 2;
    public double SnrA => _ca.SnrDb;
    public double SnrB => _cb.SnrDb;
    /// <summary>Ritardo stimato di B rispetto ad A (ms).</summary>
    public double LagMs => _lagBlocks * _block * 1000.0 / _rate;
    /// <summary>Quota del tempo in cui ha vinto B (0–1), per la barra in fondo alla finestra.</summary>
    public double ShareB { get; private set; }
    public bool UsingB => _sel == 1;

    public DiversityCombiner(int rate = 12000, double pitchHz = 600, double maxLagMs = 400)
    {
        _rate = rate; _pitch = pitchHz; _block = rate / 100;
        _maxLag = (int)(maxLagMs / 10);
        _ca.Init(rate, pitchHz, _block); _cb.Init(rate, pitchHz, _block);
    }

    public void PushA(float[] x, int n) { lock (_a) for (int i = 0; i < n; i++) _a.Enqueue(x[i]); }
    public void PushB(float[] x, int n) { lock (_a) { for (int i = 0; i < n; i++) _b.Enqueue(x[i]); _lastB = Environment.TickCount64; } }
    long _lastB;

    /// <summary>
    /// Restituisce l'audio combinato pronto (a blocchi di 10 ms). Se il secondo ricevitore è fermo o in forte
    /// ritardo, passa l'audio della radio così com'è.
    /// </summary>
    public float[] Pull()
    {
        var res = new List<float>();
        lock (_a)
        {
            // B senza dati (SDR fermo): la radio passa diretta, senza ritardo
            if (Environment.TickCount64 - _lastB > 1000)
            {
                while (_a.Count > 0) res.Add(_a.Dequeue());
                _b.Clear();
                return res.ToArray();
            }
            // compensazione del ritardo: si scartano i campioni in anticipo del flusso che arriva prima
            int lagSamples = _lagBlocks * _block;
            var blkA = new float[_block]; var blkB = new float[_block];
            while (true)
            {
                while (_skipA > 0 && _a.Count > 0) { _a.Dequeue(); _skipA--; }
                while (_skipB > 0 && _b.Count > 0) { _b.Dequeue(); _skipB--; }
                if (_a.Count < _block || _b.Count < _block) break;
                // deriva fra i due orologi: se una coda cresce troppo si allinea
                if (_a.Count - _b.Count > lagSamples + _block * 30) { for (int i = 0; i < _block; i++) _a.Dequeue(); continue; }
                if (_b.Count - _a.Count > -lagSamples + _block * 30) { for (int i = 0; i < _block; i++) _b.Dequeue(); continue; }
                for (int i = 0; i < _block; i++) { blkA[i] = _a.Dequeue(); blkB[i] = _b.Dequeue(); }
                var ea = _ca.Block(blkA); var eb = _cb.Block(blkB);
                _envA.Add(ea); _envB.Add(eb);
                if (_envA.Count >= 300) { EstimateLag(); if (_envA.Count >= 100) { _envA.RemoveRange(0, 100); _envB.RemoveRange(0, 100); } }
                Choose();
                for (int i = 0; i < _block; i++)
                {
                    double target = _sel == 0 ? 1 : 0;
                    _fade += Math.Clamp(target - _fade, -1.0 / _block, 1.0 / _block);   // dissolvenza in un blocco
                    var a = blkA[i] * _ca.Gain; var b = blkB[i] * _cb.Gain;          // stessi livelli fra i due ricevitori
                    res.Add((float)(a * _fade + b * (1 - _fade)));
                }
            }
        }
        return res.ToArray();
    }

    void Choose()
    {
        ShareB = ShareB * 0.995 + (_sel == 1 ? 0.005 : 0);
        if (_hold > 0) { _hold--; return; }
        double a = _ca.SnrDb, b = _cb.SnrDb;
        int want = _sel == 0 ? (b > a + HysteresisDb ? 1 : 0) : (a > b + HysteresisDb ? 0 : 1);
        if (want != _sel) { _sel = want; _hold = 5; }   // almeno 50 ms prima di tornare indietro
    }

    /// <summary>
    /// Correlazione fra gli inviluppi degli ultimi 3 s per ritardi fino a ±maxLag blocchi. Gli inviluppi sono già presi
    /// col ritardo applicato finora, quindi il risultato è una correzione relativa; si applica solo se la correlazione
    /// normalizzata è netta (con un ricevitore in evanescenza è debole e non deve spostare niente).
    /// </summary>
    void EstimateLag()
    {
        int n = _envA.Count, best = 0; double bestC = double.MinValue;
        double ma = _envA.Average(), mb = _envB.Average();
        double va = _envA.Sum(x => (x - ma) * (x - ma)) / n, vb = _envB.Sum(x => (x - mb) * (x - mb)) / n;
        if (va <= 0 || vb <= 0) return;
        for (int lag = -_maxLag; lag <= _maxLag; lag++)
        {
            double c = 0; int m = 0;
            for (int i = Math.Max(0, -lag); i < n && i + lag < n; i++) { c += (_envA[i] - ma) * (_envB[i + lag] - mb); m++; }
            if (m > n / 2 && c / m > bestC) { bestC = c / m; best = lag; }
        }
        var r = bestC / Math.Sqrt(va * vb);
        if (r > 0.5 && best != 0) Shift(_lagBlocks + best);
    }

    /// <summary>
    /// Applica il ritardo stimato. envB[k+lag] corrisponde a envA[k]: con lag &gt; 0 l'SDR arriva dopo, quindi si
    /// scartano i blocchi più vecchi di B e da lì in poi a[k] si confronta con b[k+lag]; con lag &lt; 0 il contrario.
    /// </summary>
    void Shift(int lag)
    {
        int delta = lag - _lagBlocks;
        if (delta == 0) return;
        // si scarta dal flusso in anticipo; quello che non c'è ancora si scarta appena arriva
        if (delta > 0) { int fromA = Math.Min(_skipA, delta * _block); _skipA -= fromA; _skipB += delta * _block - fromA; }
        else { int fromB = Math.Min(_skipB, -delta * _block); _skipB -= fromB; _skipA += -delta * _block - fromB; }
        _lagBlocks = lag;
        _envA.Clear(); _envB.Clear();
    }

    /// <summary>Misura di un ricevitore: inviluppo alla nota del CW (Goertzel per blocco), rumore e guadagno.</summary>
    sealed class Channel
    {
        double _coef; int _n;
        double _noise = 1e-6, _rms = 1e-3;
        // picco = massimo degli ultimi 20 blocchi (200 ms), così un'evanescenza si vede subito invece che dopo secondi;
        // nelle pause fra le parole calano tutti e due i ricevitori e l'isteresi tiene la scelta
        readonly double[] _recent = new double[20]; int _ri;
        public double SnrDb { get; private set; }
        public double Gain => 0.2 / Math.Max(1e-6, _rms);

        public void Init(int rate, double pitch, int n) { _n = n; _coef = 2 * Math.Cos(2 * Math.PI * pitch / rate); }

        public double Block(float[] x)
        {
            double s1 = 0, s2 = 0, e = 0;
            for (int i = 0; i < _n; i++) { var s = x[i] + _coef * s1 - s2; s2 = s1; s1 = s; e += x[i] * x[i]; }
            var p = Math.Max(1e-12, s1 * s1 + s2 * s2 - _coef * s1 * s2) / (_n * _n);
            _rms = _rms * 0.99 + Math.Sqrt(e / _n) * 0.01;
            // rumore: segue in fretta i minimi e risale piano
            _noise = p < _noise ? _noise * 0.7 + p * 0.3 : _noise * 1.002;
            _recent[_ri] = p; _ri = (_ri + 1) % _recent.Length;
            double peak = Math.Max(_noise, _recent.Max());
            SnrDb = 10 * Math.Log10(peak / _noise);
            return Math.Sqrt(p);
        }
    }
}
