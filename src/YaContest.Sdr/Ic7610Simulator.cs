// YA-CONTEST — GPL-3.0-or-later
// IC-7610 simulato al posto della libreria D3XX: per i test e per provare il panadapter senza radio (YA_FAKE_IC7610=1).
// Risponde ai comandi CI-V come la radio (FB), tiene le trame ricevute e genera I/Q int16 con portanti a offset scelti.
namespace YaContest.Sdr;

public sealed class Ic7610Simulator : ID3xx
{
    /// <summary>Portanti (Hz dal centro, ampiezza 0..1) nell'I/Q generato.</summary>
    public List<(double OffsetHz, double Amp)> Tones { get; } = new();
    public double NoiseAmp { get; set; } = 0.001;
    /// <summary>La radio è collegata (false = non compare nell'elenco).</summary>
    public volatile bool Present = true;
    /// <summary>Le letture I/Q falliscono (cavo staccato durante il flusso).</summary>
    public volatile bool FailReads;
    /// <summary>L'apertura fallisce (permessi mancanti su Linux).</summary>
    public bool DenyOpen { get; set; }
    /// <summary>Letture al ritmo reale di 1,92 MS/s (per il programma); spento nei test (più veloce possibile).</summary>
    public bool RealTime { get; set; }
    /// <summary>Trame CI-V ricevute dalla radio simulata, nell'ordine.</summary>
    public List<byte[]> Frames { get; } = new();
    public bool IqOn { get; private set; }
    public int Opens { get; private set; }
    public string Name => "simulatore IC-7610";

    long _n;
    readonly Random _rnd = new(7);

    public int ListDevices(out List<FtDeviceInfo> devices)
    {
        devices = Present ? new() { new FtDeviceInfo(0, FtDeviceInfo.FlagSuperSpeed, 600, Ic7610Iq.DeviceId, "23001123", Ic7610Iq.DeviceDescription) } : new();
        return FtStatus.Ok;
    }

    public int Open(FtDeviceInfo device, out IFtDevice? handle)
    {
        handle = null;
        if (!Present) return FtStatus.DeviceNotFound;
        if (DenyOpen) return FtStatus.DeviceNotOpened;
        Opens++;
        handle = new Dev(this);
        return FtStatus.Ok;
    }

    sealed class Dev : IFtDevice
    {
        readonly Ic7610Simulator _s;
        readonly Queue<byte> _reply = new();
        volatile bool _closed, _abort, _reading;
        public Dev(Ic7610Simulator s) => _s = s;

        public int WritePipe(byte pipe, byte[] buf, int len, out int written, int timeoutMs)
        {
            written = 0;
            if (_closed || !_s.Present) return FtStatus.DeviceNotConnected;
            if (pipe != Ic7610Iq.PipeCmdOut) return FtStatus.InvalidParameter;
            var f = buf.Take(len).ToArray();
            lock (_s.Frames) _s.Frames.Add(f);
            // FE FE 98 E0 1A 0B xx FD: accende/spegne; FE FE 98 E0 1A 0B FD: domanda
            if (f.Length >= 7 && f[4] == 0x1A && f[5] == 0x0B)
            {
                byte[] r;
                if (f[6] == 0xFD) r = new byte[] { 0xFE, 0xFE, 0xE0, 0x98, 0x1A, 0x0B, (byte)(_s.IqOn ? 1 : 0), 0xFD };
                else { _s.IqOn = f[6] == 1; r = new byte[] { 0xFE, 0xFE, 0xE0, 0x98, 0xFB, 0xFD, 0xFF, 0xFF }; }
                lock (_reply) foreach (var x in r) _reply.Enqueue(x);
            }
            written = len;
            return FtStatus.Ok;
        }

        public int ReadPipe(byte pipe, byte[] buf, int len, out int got, int timeoutMs)
        {
            got = 0;
            if (_closed) return FtStatus.InvalidHandle;
            if (pipe == Ic7610Iq.PipeCmdIn)
            {
                lock (_reply) while (_reply.Count > 0 && got < len) buf[got++] = _reply.Dequeue();
                return got > 0 ? FtStatus.Ok : FtStatus.Timeout;
            }
            if (pipe != Ic7610Iq.PipeIq) return FtStatus.InvalidParameter;
            _reading = true;
            try { return ReadIq(buf, len, out got, timeoutMs); }
            finally { _reading = false; }
        }

        int ReadIq(byte[] buf, int len, out int got, int timeoutMs)
        {
            got = 0;
            if (_abort) { _abort = false; return FtStatus.OperationAborted; }
            if (!_s.Present || _s.FailReads) return FtStatus.DeviceNotConnected;
            if (!_s.IqOn) { Thread.Sleep(Math.Min(timeoutMs, 50)); return FtStatus.Timeout; }
            int samples = Math.Min(len, 64 * 1024) / 4;
            if (_s.RealTime) Thread.Sleep((int)(1000.0 * samples / Ic7610Iq.Rate));
            for (int k = 0; k < samples; k++)
            {
                double t = (_s._n + k) / Ic7610Iq.Rate, re = (_s._rnd.NextDouble() - 0.5) * 2 * _s.NoiseAmp, im = (_s._rnd.NextDouble() - 0.5) * 2 * _s.NoiseAmp;
                foreach (var (f, a) in _s.Tones) { re += a * Math.Cos(2 * Math.PI * f * t); im += a * Math.Sin(2 * Math.PI * f * t); }
                short I = (short)Math.Clamp(Math.Round(re * 32767), -32768, 32767), Q = (short)Math.Clamp(Math.Round(im * 32767), -32768, 32767);
                buf[4 * k] = (byte)I; buf[4 * k + 1] = (byte)(I >> 8); buf[4 * k + 2] = (byte)Q; buf[4 * k + 3] = (byte)(Q >> 8);
            }
            _s._n += samples;
            got = samples * 4;
            return FtStatus.Ok;
        }

        // come la libreria: interrompe solo una lettura in corso
        public int AbortPipe(byte pipe) { if (pipe == Ic7610Iq.PipeIq && _reading) _abort = true; return FtStatus.Ok; }
        public int SetPipeTimeout(byte pipe, int ms) => FtStatus.Ok;
        public void Dispose() => _closed = true;
    }
}
