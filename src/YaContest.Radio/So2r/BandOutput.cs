// YA-CONTEST — GPL-3.0-or-later
// Quando la banda di una radio può andare al commutatore (BAND1/BAND2 e AUX col codice di banda): mai mentre qualcosa è in aria. Chi cambia banda in
// trasmissione, anche a pedale, trova l'uscita cambiata al ritorno in ricezione; chi accende il commutatore dopo la radio la riceve subito.
namespace YaContest.Radio.So2r;

public sealed class BandOutput
{
    readonly object _lock = new();
    readonly double[] _want = new double[2], _sent = new double[2];
    readonly Func<bool> _ready, _onAir;
    readonly Action<int, double> _send;
    bool _held;

    /// <param name="ready">Il commutatore è aperto e vuole la banda.</param>
    /// <param name="onAir">Qualcosa trasmette, o non lo si è ancora accertato.</param>
    /// <param name="send">Radio (1 o 2) e frequenza (kHz). Mai in trasmissione.</param>
    public BandOutput(Func<bool> ready, Func<bool> onAir, Action<int, double> send) { _ready = ready; _onAir = onAir; _send = send; }

    /// <summary>Ultimo comando (Environment.TickCount64), per dare tempo ai relè prima del PTT.</summary>
    public long SwitchedAt { get; private set; } = long.MinValue / 2;

    /// <summary>La radio è su questa frequenza.</summary>
    public void Follow(int radio, double khz) { if (khz > 0) lock (_lock) { _want[radio - 1] = khz; Settle(); } }

    /// <summary>La radio non c'è più.</summary>
    public void Forget(int radio) { lock (_lock) _want[radio - 1] = _sent[radio - 1] = 0; }

    /// <summary>Le bande si ridicono: è cambiato che cosa porta AUX.</summary>
    public void Again() { lock (_lock) { Array.Clear(_sent); Settle(); } }

    /// <summary>Di tanto in tanto, e appena il commutatore è pronto.</summary>
    public void Tick() { lock (_lock) Settle(); }

    /// <summary>Subito prima del PTT di questa radio: la banda è arrivata e da qui non si muove più. Falso = c'è ancora qualcosa in aria.</summary>
    public bool Hold(int radio) { lock (_lock) { if (!_held) { Settle(); _held = !Waiting(radio); } return _held; } }

    /// <summary>Il programma trasmette: fermo tutto.</summary>
    public void Lock() { lock (_lock) _held = true; }
    /// <summary>Il programma ha finito.</summary>
    public void Release() { lock (_lock) { _held = false; Settle(); } }

    bool Waiting(int radio) => _ready() && _want[radio - 1] is > 0 and var k && (_sent[radio - 1] <= 0 || Otrsp.BandStartMHz(_sent[radio - 1]) != Otrsp.BandStartMHz(k));

    void Settle()
    {
        if (_held || !Waiting(1) && !Waiting(2) || _onAir()) return;
        for (int radio = 1; radio <= 2; radio++)
        {
            if (!Waiting(radio)) continue;
            double k = _sent[radio - 1] = _want[radio - 1];
            SwitchedAt = Environment.TickCount64;
            _send(radio, k);
        }
    }
}
