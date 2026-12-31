// YA-CONTEST — GPL-3.0-or-later
// Registratore dei QSO (facoltativo): per ogni QSO un pezzo di audio della radio, da riascoltare dal log. L'audio è quello
// dell'ingresso scelto per i decodificatori (scheda audio, oppure audio di rete della radio); il disegno sta in QsoRecorder.
using YaContest.Core.Audio;
using YaContest.Core.Model;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    QsoRecorder? _rec; RttyEngine? _recCap; System.Threading.Timer? _recTimer; Action<float[], int, int>? _recLan;
    string _recSource = ""; DateTime _recRetry; int _recWrites; volatile bool _replaying;

    /// <summary>Il registratore riceve l'audio e scrive un pezzo per ogni QSO.</summary>
    public bool RecorderRunning => _rec != null;

    string RecorderWanted()
    {
        if (!_s.RecOn || _w.Session == null || _if12 != null) return "";   // con la IF a 12 kHz dalla scheda non arriva audio da ascoltare
        var how = $"{_s.RecBeforeS}/{_s.RecAfterS}";
        return _lanAudio != null ? "lan " + how : $"card{_s.AudioInDevice} {how}";
    }

    /// <summary>Ogni secondo: accende, spegne o sposta il registratore secondo impostazioni e sorgente dell'audio.</summary>
    void RecorderTick()
    {
        var want = RecorderWanted();
        if (want == _recSource || DateTime.UtcNow < _recRetry) return;
        StopRecorder();
        if (want.Length == 0) { _w.SetRecStatus("", null); return; }
        try
        {
            var r = new QsoRecorder(_s.RecBeforeS, _s.RecAfterS, SaveClip);
            if (want.StartsWith("lan", StringComparison.Ordinal))
            {
                _recLan = (x, n, rate) => { if (_rec == r) r.Push(x.AsSpan(0, n), rate); };
                LanAudioIn += _recLan;
            }
            else
            {
                var cap = new RttyEngine(12000, decoders: RttyDecoders.None);
                try { cap.StartCapture(_s.AudioInDevice, 0); } catch { cap.Dispose(); throw; }
                _recCap = cap;
                var buf = new float[cap.SampleRate * 2]; int busy = 0;
                // fuori dal thread dell'interfaccia: la libreria tiene solo 2 s
                _recTimer = new System.Threading.Timer(_ =>
                {
                    if (Interlocked.Exchange(ref busy, 1) != 0) return;
                    try { lock (cap) { if (_recCap != cap) return; int n; while ((n = cap.ReadRaw(buf)) > 0) r.Push(buf.AsSpan(0, n), cap.SampleRate); } }
                    catch (Exception ex) { Diagnostics.Write("Registratore", ex); }
                    finally { Volatile.Write(ref busy, 0); }
                }, null, 200, 200);
            }
            _rec = r; _recSource = want;
            _w.SetRecStatus("● REC", "Registratore acceso: per ogni QSO un file audio, da riascoltare col tasto destro sul log");
        }
        catch (Exception ex)
        {
            Diagnostics.Write("Registratore", ex); StopRecorder();
            _recRetry = DateTime.UtcNow.AddSeconds(30);
            _w.SetRecStatus("REC —", "Registratore: " + ErrorText.Of(ex));
        }
    }

    void StopRecorder()
    {
        _recTimer?.Dispose(); _recTimer = null;
        if (_recLan != null) { LanAudioIn -= _recLan; _recLan = null; }
        var cap = _recCap; _recCap = null;
        if (cap != null) lock (cap) Safe(cap.Dispose);
        var r = _rec; _rec = null; _recSource = "";
        if (r != null) Safe(r.Flush);
    }

    void RecordQso(Qso q)
    {
        if (_rec == null || _w.Session == null) return;
        _rec.Mark(Path.Combine(QsoAudioFiles.Folder(_w.Session.FilePath), QsoAudioFiles.NameOf(q)));
    }

    void SaveClip(string path, short[] pcm)
    {
        long max = (long)(Math.Clamp(_s.RecMaxGB, 0.1, 500) * 1e9);
        bool trim = Interlocked.Increment(ref _recWrites) % 20 == 1;
        void Work()
        {
            try { QsoAudioFiles.WriteWav(path, pcm, QsoRecorder.Rate); if (trim) QsoAudioFiles.Trim(Path.GetDirectoryName(path)!, max); }
            catch (Exception ex) { Diagnostics.Write("Registratore", ex); Ui(() => _w.Toast("Audio del QSO non salvato: " + ErrorText.Of(ex))); }
        }
        if (_rec == null) Work(); else _ = Task.Run(Work);   // in chiusura si scrive subito
    }

    /// <summary>File audio del QSO, null se non c'è.</summary>
    public string? RecordingOf(Qso q) => _w.Session is { } s ? QsoAudioFiles.Find(s.FilePath, q) : null;
    public bool Replaying => _replaying && RttyEngine.IsPlaying;

    /// <summary>Riascolta un QSO sull'uscita del PC (la stessa della riduzione del rumore), mai su quella verso la radio.</summary>
    public void Replay(Qso q)
    {
        if (RecordingOf(q) is not { } path) { _w.Toast(_rec != null && DateTime.UtcNow - q.TimeUtc < TimeSpan.FromSeconds(_s.RecAfterS + 2) ? "L'audio di questo QSO è ancora in registrazione" : "Nessuna registrazione per questo QSO"); return; }
        try
        {
            if (RttyEngine.IsPlaying) { if (!_replaying) { _w.Toast("Sta trasmettendo: riascolta dopo"); return; } RttyEngine.StopPlaying(); }
            int dev = -1;
            if (_s.DenoiseOutDevice.Length > 0) dev = RttyEngine.PlaybackDevices().ToList().FindIndex(d => d.Name == _s.DenoiseOutDevice);
            if (dev == _s.AudioOutDevice && dev >= 0) { _w.Toast("L'uscita scelta è quella verso la radio: scegli le cuffie del PC in Impostazioni › Radio, keyer e audio › Audio"); return; }
            var (x, rate) = Wav.Read(path);
            float peak = x.Length == 0 ? 0 : x.Max(Math.Abs); if (peak > 0.001f) { float g = 0.6f / peak; for (int i = 0; i < x.Length; i++) x[i] *= g; }
            _replaying = true;
            RttyEngine.Play(x, rate, dev);
            _w.Toast($"▶ {q.Call} {q.TimeUtc:HH:mm} ({x.Length / Math.Max(1, rate)} s)");
        }
        catch (Exception ex) { _replaying = false; _w.Toast("Riascolto non riuscito: " + ErrorText.Of(ex)); }
    }

    public void StopReplay() { if (!_replaying) return; _replaying = false; Safe(RttyEngine.StopPlaying); }
}
