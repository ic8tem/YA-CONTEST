// YA-CONTEST — GPL-3.0-or-later
// Croce di sintonia RTTY (come l'XY scope di MMTTY e delle vecchie demodulatrici): il segnale passa per due risonatori,
// uno sul mark (asse orizzontale) e uno sullo space (asse verticale). A sintonia giusta le due ellissi sono dritte e in
// croce; fuori sintonia si inclinano e si accorciano, con lo shift sbagliato una delle due sparisce.
namespace YaContest.Rtty;

public sealed class CrossScope
{
    const int Up = 4;             // sovracampionamento: con 12 kHz un tono di 2125 Hz ha meno di 6 punti per giro
    const double BwHz = 70;       // banda dei risonatori: segue i bit da 22 ms e taglia l'altro tono

    struct Reso
    {
        double _b0, _a1, _a2, _x1, _x2, _y1, _y2;
        public Reso(double f, double rate)
        {
            double w = 2 * Math.PI * f / rate, al = Math.Sin(w) * BwHz / (2 * f), a0 = 1 + al;   // passa banda, guadagno 1 al centro
            _b0 = al / a0; _a1 = -2 * Math.Cos(w) / a0; _a2 = (1 - al) / a0; _x1 = _x2 = _y1 = _y2 = 0;
        }
        public double Next(double x)
        {
            double y = _b0 * (x - _x2) - _a1 * _y1 - _a2 * _y2;
            if (Math.Abs(y) < 1e-20) y = 0;
            _x2 = _x1; _x1 = x; _y2 = _y1; _y1 = y;
            return y;
        }
    }

    readonly int _rate;
    readonly float[] _x, _y;
    int _pos;
    Reso _m, _s;
    double _mark, _space;

    /// <param name="milliseconds">tratto di segnale tenuto a vista (almeno due bit, così si vedono tutti e due i toni)</param>
    public CrossScope(int sampleRate, double markHz, double spaceHz, int milliseconds = 60)
    {
        _rate = sampleRate;
        _x = new float[sampleRate * Up / 2 * milliseconds / 1000]; _y = new float[_x.Length];
        Tune(markHz, spaceHz);
    }

    /// <summary>Punti a vista (dal più vecchio con <see cref="Point"/>).</summary>
    public int Count => _x.Length;
    public (float X, float Y) Point(int i) { int k = (_pos + i) % _x.Length; return (_x[k], _y[k]); }

    public void Tune(double markHz, double spaceHz)
    {
        if (markHz == _mark && spaceHz == _space) return;
        _mark = markHz; _space = spaceHz;
        _m = new Reso(markHz, _rate * Up); _s = new Reso(spaceHz, _rate * Up);
    }

    public void Feed(ReadOnlySpan<float> samples)
    {
        foreach (var v in samples)
            for (int k = 0; k < Up; k++)
            {
                // campioni intercalati con zeri: le immagini cadono lontano dai toni e i risonatori le tolgono
                double x = k == 0 ? v * Up : 0, a = _m.Next(x), b = _s.Next(x);
                if ((k & 1) != 0) continue;
                _x[_pos] = (float)a; _y[_pos] = (float)b;
                if (++_pos == _x.Length) _pos = 0;
            }
    }
}
