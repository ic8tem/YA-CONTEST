// YA-CONTEST — GPL-3.0-or-later
// Audio di un modo ricavato dalla IF: come IqCwChannel, ma si dice quale nota corrisponde alla frequenza della radio e in
// che verso (RTTY in FSK o AFSK = banda laterale inferiore), così i toni escono dove li darebbe la radio in quel modo.
namespace YaContest.Sdr;

public sealed class IfNoteChannel
{
    readonly IqCwChannel _ch; readonly double _shift; readonly bool _inv;
    float[] _nq = Array.Empty<float>();

    /// <param name="radioOffsetHz">frequenza della radio meno centro dell'I/Q</param>
    /// <param name="noteHz">nota audio di un segnale esattamente alla frequenza della radio</param>
    /// <param name="inverted">un segnale più alto in frequenza dà una nota più bassa</param>
    /// <param name="centreHz">centro del canale in audio</param>
    public IfNoteChannel(double inRate, double radioOffsetHz, double noteHz, bool inverted, double centreHz, double outRate, double bandwidthHz)
    {
        _inv = inverted; _shift = inverted ? noteHz - centreHz : centreHz - noteHz;
        _ch = new IqCwChannel(inRate, 0, centreHz, outRate, bandwidthHz);
        Follow(radioOffsetHz);
    }

    /// <summary>La radio si è spostata: <paramref name="radioOffsetHz"/> dal centro dell'I/Q.</summary>
    public void Follow(double radioOffsetHz) { double f = radioOffsetHz + _shift; _ch.Offset = _inv ? -f : f; }

    public float[] Process(float[] i, float[] q, int n)
    {
        if (!_inv) return _ch.Process(i, q, n);
        if (_nq.Length < n) _nq = new float[n];
        for (int k = 0; k < n; k++) _nq[k] = -q[k];
        return _ch.Process(i, _nq, n);
    }
}
