// YA-CONTEST — GPL-3.0-or-later
// Uscita USB della radio, audio (AF) o IF a 12 kHz: si legge com'è adesso, si cambia solo se serve e si rilegge per
// essere sicuri. Va chiamato quando Hamlib non sta parlando (IRig.ExclusiveAsync); le risposte non arrivano a Hamlib.
using YaContest.Radio.Ports;

namespace YaContest.Radio.Icom;

public enum IfSwitchResult
{
    /// <summary>Era già come serviva: non è stato mandato nessun comando.</summary>
    Already,
    /// <summary>Cambiata, e la radio lo conferma.</summary>
    Changed,
    /// <summary>La radio dice che è rimasta com'era.</summary>
    Refused,
    /// <summary>Comando mandato, ma la radio non ha risposto.</summary>
    NoAnswer,
}

public static class IcomIfSwitch
{
    /// <summary>Uscita USB in uso: true = IF, false = audio, null = nessuna risposta o radio che non ha la voce.</summary>
    public static bool? Read(SharedPort port, IcomRadioProfile p, int timeoutMs = 250)
    {
        if (IcomIfOutput.MenuItem(p) is not int item) return null;
        using var s = new Session(port);
        return s.Ask(p, item, timeoutMs);
    }

    public static IfSwitchResult Set(SharedPort port, IcomRadioProfile p, bool ifOut, int timeoutMs = 250)
    {
        if (IcomIfOutput.MenuItem(p) is not int item || IcomIfOutput.Select(p, ifOut) is not { } cmd) return IfSwitchResult.NoAnswer;
        using var s = new Session(port);
        if (s.Ask(p, item, timeoutMs) == ifOut) return IfSwitchResult.Already;
        bool? now = null;
        for (int k = 0; k < 2; k++)
        {
            s.Send(cmd, timeoutMs);
            now = s.Ask(p, item, timeoutMs);
            if (now == ifOut) return IfSwitchResult.Changed;
        }
        return now == null ? IfSwitchResult.NoAnswer : IfSwitchResult.Refused;
    }

    /// <summary>
    /// Mentre si parla con la radio a mano, Hamlib non riceve niente: una conferma (FB) che non ha chiesto le farebbe
    /// credere sbagliata la risposta dopo. La presa dello scopio, se c'è, continua a ricevere.
    /// </summary>
    sealed class Session : IDisposable
    {
        readonly SharedPort _port; readonly Func<byte[], byte[]>? _prev, _mine;
        readonly List<byte> _buf = new(); readonly AutoResetEvent _got = new(false);

        public Session(SharedPort port)
        {
            _port = port; _prev = port.RxFilter;
            _mine = d => { _prev?.Invoke(d); lock (_buf) _buf.AddRange(d); _got.Set(); return Array.Empty<byte>(); };
            port.RxFilter = _mine;
        }

        /// <summary>Manda un comando e aspetta la conferma (FB) o il rifiuto (FA).</summary>
        public void Send(byte[] cmd, int timeoutMs) => Talk(cmd, timeoutMs, b => Ack(b) ? true : null);
        public bool? Ask(IcomRadioProfile p, int item, int timeoutMs)
            => Talk(new byte[] { 0xFE, 0xFE, p.CivAddr, 0xE0, 0x1A, 0x05, (byte)(item >> 8), (byte)item, 0xFD }, timeoutMs, b => Find(b, item));

        bool? Talk(byte[] cmd, int timeoutMs, Func<List<byte>, bool?> parse)
        {
            lock (_buf) _buf.Clear();
            _port.Write(cmd);
            long end = Environment.TickCount64 + timeoutMs;
            while (true)
            {
                lock (_buf) if (parse(_buf) is { } v) return v;
                int left = (int)(end - Environment.TickCount64);
                if (left <= 0) return null;
                _got.WaitOne(left);
            }
        }

        public void Dispose() { if (_port.RxFilter == _mine) _port.RxFilter = _prev; }
    }

    static bool Ack(List<byte> b)
    {
        for (int k = 0; k + 5 < b.Count; k++)
            if (b[k] == 0xFE && b[k + 1] == 0xFE && b[k + 2] == 0xE0 && (b[k + 4] is 0xFB or 0xFA) && b[k + 5] == 0xFD) return true;
        return false;
    }

    /// <summary>Risposta alla voce <paramref name="item"/> in un flusso CI-V (l'eco della domanda, senza valore, non conta).</summary>
    public static bool? Find(IReadOnlyList<byte> b, int item)
    {
        for (int k = 0; k + 9 < b.Count; k++)
            if (b[k] == 0xFE && b[k + 1] == 0xFE && b[k + 2] == 0xE0 && b[k + 4] == 0x1A && b[k + 5] == 0x05 && b[k + 6] == (byte)(item >> 8) && b[k + 7] == (byte)item && b[k + 9] == 0xFD)
                return b[k + 8] == 1;
        return null;
    }
}
