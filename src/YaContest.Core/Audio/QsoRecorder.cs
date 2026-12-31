// YA-CONTEST — GPL-3.0-or-later
// Registratore dei QSO: tiene in memoria gli ultimi secondi dell'audio della radio e, a ogni QSO registrato, scrive un file
// WAV che va da qualche secondo prima a qualche secondo dopo. Niente dipendenze dalla scheda audio: i campioni li dà chi lo usa.
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Core.Audio;

/// <summary>Cambio di frequenza di campionamento con filtro passa basso (sinc finestrato), a blocchi, per audio mono.</summary>
public sealed class MonoResampler
{
    const int Half = 10;                       // lobi della sinc per lato
    readonly double _step, _cut; readonly int _reach;
    readonly List<float> _buf = new(); double _pos;
    public MonoResampler(int from, int to)
    {
        _step = (double)from / to; _cut = Math.Min(1, 1 / _step) * 0.94;
        _reach = (int)Math.Ceiling(Half / _cut) + 1;
        _buf.AddRange(new float[_reach]); _pos = _reach;
    }
    public void Process(ReadOnlySpan<float> x, List<short> output)
    {
        foreach (var v in x) _buf.Add(v);
        while (_pos + _reach < _buf.Count)
        {
            int c = (int)_pos; double sum = 0;
            for (int i = c - _reach + 1; i <= c + _reach; i++)
            {
                double d = (i - _pos) * _cut, a = Math.Abs(d);
                if (a >= Half) continue;
                double s = a < 1e-9 ? 1 : Math.Sin(Math.PI * d) / (Math.PI * d);
                sum += _buf[i] * s * (0.5 + 0.5 * Math.Cos(Math.PI * d / Half));
            }
            output.Add((short)Math.Clamp(Math.Round(sum * _cut * 32767), short.MinValue, short.MaxValue));
            _pos += _step;
        }
        int drop = (int)_pos - _reach; if (drop > 0) { _buf.RemoveRange(0, drop); _pos -= drop; }
    }
}

public sealed class QsoRecorder
{
    /// <summary>8 kHz bastano per voce, CW e RTTY (fino a 4 kHz): circa 1 MB al minuto.</summary>
    public const int Rate = 8000;

    sealed record Pending(string Path, long From, long To);

    readonly object _gate = new();
    readonly short[] _ring;
    readonly List<Pending> _pending = new();
    readonly List<short> _tmp = new();
    readonly Action<string, short[]> _write;
    MonoResampler? _rs; int _rsRate;
    long _total;

    public int BeforeS { get; }
    public int AfterS { get; }
    /// <summary>Quanti secondi di audio sono arrivati finora.</summary>
    public double Seconds { get { lock (_gate) return (double)_total / Rate; } }

    /// <param name="write">Scrive un pezzo sul disco (percorso, campioni a <see cref="Rate"/>); chiamato fuori dal blocco, sul thread di chi dà l'audio.</param>
    public QsoRecorder(int beforeS, int afterS, Action<string, short[]> write)
    {
        BeforeS = Math.Clamp(beforeS, 1, 120); AfterS = Math.Clamp(afterS, 0, 120); _write = write;
        _ring = new short[(BeforeS + AfterS + 10) * Rate];
    }

    public void Push(ReadOnlySpan<float> x, int rate)
    {
        List<(string, short[])>? ready = null;
        lock (_gate)
        {
            if (_rs == null || _rsRate != rate) { _rs = new MonoResampler(rate, Rate); _rsRate = rate; }
            _tmp.Clear(); _rs.Process(x, _tmp);
            foreach (var s in _tmp) _ring[_total++ % _ring.Length] = s;
            for (int i = _pending.Count - 1; i >= 0; i--)
                if (_pending[i].To <= _total) { (ready ??= new()).Add((_pending[i].Path, Cut(_pending[i]))); _pending.RemoveAt(i); }
        }
        if (ready != null) foreach (var (p, d) in ready) _write(p, d);
    }

    /// <summary>QSO registrato adesso: il pezzo si scrive quando sono passati i secondi dopo.</summary>
    public void Mark(string path)
    {
        lock (_gate) _pending.Add(new(path, Math.Max(0, _total - (long)BeforeS * Rate), _total + (long)AfterS * Rate));
    }

    /// <summary>Fine dell'ascolto: i pezzi in attesa si scrivono con l'audio che c'è.</summary>
    public void Flush()
    {
        List<(string, short[])> ready;
        lock (_gate) { ready = _pending.Select(p => (p.Path, Cut(p))).ToList(); _pending.Clear(); }
        foreach (var (p, d) in ready) if (d.Length > 0) _write(p, d);
    }

    short[] Cut(Pending p)
    {
        long to = Math.Min(p.To, _total), from = Math.Max(p.From, Math.Max(0, _total - _ring.Length));
        var a = new short[Math.Max(0, to - from)];
        for (long i = 0; i < a.Length; i++) a[i] = _ring[(from + i) % _ring.Length];
        return a;
    }
}

/// <summary>File audio dei QSO: cartella accanto al log, nome dal momento e dal nominativo, tetto di spazio.</summary>
public static class QsoAudioFiles
{
    public static string Folder(string logPath) => Path.Combine(Path.GetDirectoryName(logPath) ?? "", Path.GetFileNameWithoutExtension(logPath) + "_audio");

    static string Stamp(Qso q) => q.TimeUtc.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
    static string Safe(string s) => new(s.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray());

    public static string NameOf(Qso q) => $"{Stamp(q)}_{Safe(q.Call)}_{Safe(q.Band)}_{q.Mode}.wav";

    /// <summary>File del QSO, anche se dopo si è corretto il nominativo o la banda; null se non c'è.</summary>
    public static string? Find(string logPath, Qso q)
    {
        var dir = Folder(logPath); var exact = Path.Combine(dir, NameOf(q));
        if (File.Exists(exact)) return exact;
        if (!Directory.Exists(dir)) return null;
        var same = Directory.GetFiles(dir, Stamp(q) + "_*.wav");
        return same.Length == 1 ? same[0] : null;
    }

    public static void WriteWav(string path, short[] pcm, int rate)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var bw = new BinaryWriter(File.Create(path));
        int n = pcm.Length * 2;
        bw.Write("RIFF"u8.ToArray()); bw.Write(36 + n); bw.Write("WAVEfmt "u8.ToArray()); bw.Write(16);
        bw.Write((short)1); bw.Write((short)1); bw.Write(rate); bw.Write(rate * 2); bw.Write((short)2); bw.Write((short)16);
        bw.Write("data"u8.ToArray()); bw.Write(n);
        var b = new byte[n]; Buffer.BlockCopy(pcm, 0, b, 0, n); bw.Write(b);
    }

    static readonly System.Text.RegularExpressions.Regex NameRx = new(@"^\d{8}_\d{6}_[A-Za-z0-9\-]+_[A-Za-z0-9\-]+_[A-Za-z0-9]+\.wav$");

    /// <summary>Oltre il tetto toglie le registrazioni più vecchie di quella cartella (solo i file con il nostro nome). Restituisce quante.</summary>
    public static int Trim(string dir, long maxBytes)
    {
        if (maxBytes <= 0 || !Directory.Exists(dir)) return 0;
        var files = new DirectoryInfo(dir).GetFiles("*.wav").Where(f => NameRx.IsMatch(f.Name)).OrderBy(f => f.Name, StringComparer.Ordinal).ToList();
        long tot = files.Sum(f => f.Length); int n = 0;
        foreach (var f in files) { if (tot <= maxBytes) break; long l = f.Length; try { f.Delete(); tot -= l; n++; } catch (IOException) { } catch (UnauthorizedAccessException) { } }
        return n;
    }
}
