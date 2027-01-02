// YA-CONTEST — GPL-3.0-or-later
// Registratore dei QSO (facoltativo): per ogni QSO un pezzo di audio della radio, da riascoltare dal log. Con la stessa cattura, e a parte,
// gli ultimi 30 secondi ricevuti (facoltativi, solo in memoria): un tasto li riascolta, uno li salva. L'audio è quello
// dell'ingresso scelto per i decodificatori (scheda audio, oppure audio di rete della radio); il disegno sta in QsoRecorder.
using YaContest.Core.Audio;
using YaContest.Core.Model;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    QsoRecorder? _rec; RttyEngine? _recCap; System.Threading.Timer? _recTimer; Action<float[], int, int>? _recLan;
    string _recSource = ""; DateTime _recRetry; int _recWrites; volatile bool _replaying;

    /// <summary>Secondi del riascolto.</summary>
    public const int HeardSeconds = 30;

    string RecorderWanted()
    {
        bool rec = _s.RecOn && _w.Session != null;
        if (!rec && !_s.HeardOn || _if12 != null) return "";   // con la IF a 12 kHz dalla scheda non arriva audio da ascoltare
        var how = (rec ? $"{_s.RecBeforeS}/{_s.RecAfterS}" : "-") + (_s.HeardOn ? " 30" : "");
        return _lanAudio != null ? "lan " + how : $"card{_s.AudioInDevice} {how}";
    }

    /// <summary>Ogni secondo: accende, spegne o sposta il registratore secondo impostazioni e sorgente dell'audio.</summary>
    void RecorderTick()
    {
        if (_replaying) { if (Transmitting) StopReplay(); else if (!RttyEngine.IsPlaying) { _replaying = false; _hearing = null; } _w.SetHeardStatus(HeardText()); }
        var want = RecorderWanted();
        if (want == _recSource || DateTime.UtcNow < _recRetry) return;
        StopRecorder();
        if (want.Length == 0) { _w.SetRecStatus("", null); _w.SetHeardStatus(""); return; }
        try
        {
            bool rec = _s.RecOn && _w.Session != null;
            var r = new QsoRecorder(rec ? _s.RecBeforeS : 1, rec ? _s.RecAfterS : 0, SaveClip, _s.HeardOn ? HeardSeconds : 0);
            if (want.StartsWith("lan", StringComparison.Ordinal))
            {
                _recLan = (x, n, rate) => { if (_rec == r) Listen(r, x.AsSpan(0, n), rate); };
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
                    try { lock (cap) { if (_recCap != cap) return; int n; while ((n = cap.ReadRaw(buf)) > 0) Listen(r, buf.AsSpan(0, n), cap.SampleRate); } }
                    catch (Exception ex) { Diagnostics.Write("Registratore", ex); }
                    finally { Volatile.Write(ref busy, 0); }
                }, null, 200, 200);
            }
            _rec = r; _recSource = want;
            _w.SetRecStatus(rec ? "● REC" : "", "Registratore acceso: per ogni QSO un file audio, da riascoltare col tasto destro sul log");
            _w.SetHeardStatus(HeardText());
        }
        catch (Exception ex)
        {
            Diagnostics.Write("Registratore", ex); StopRecorder();
            _recRetry = DateTime.UtcNow.AddSeconds(30);
            _w.SetRecStatus("REC —", "Registratore: " + ErrorText.Of(ex)); _w.SetHeardStatus("");
        }
    }

    /// <summary>Audio arrivato, fuori dal thread dell'interfaccia: in trasmissione, anche col pedale, il riascolto tace e nella memoria non va niente.</summary>
    void Listen(QsoRecorder r, ReadOnlySpan<float> x, int rate)
    {
        bool tx = Transmitting;
        if (tx) StopReplay();
        r.Push(x, rate, !tx);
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
        if (_rec == null || !_s.RecOn || _w.Session == null) return;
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
            var (x, rate) = Wav.Read(path);
            PlayBack(x, rate, $"▶ {q.Call} {q.TimeUtc:HH:mm} ({x.Length / Math.Max(1, rate)} s)");
        }
        catch (Exception ex) { _w.Toast("Riascolto non riuscito: " + ErrorText.Of(ex)); }
    }

    /// <summary>Sull'uscita per l'ascolto, mai in trasmissione e mai sulla scheda verso la radio. Vero se è partito.</summary>
    bool PlayBack(float[] x, int rate, string say)
    {
        try
        {
            if (Transmitting || RttyEngine.IsPlaying && !_replaying) { _w.Toast("Sta trasmettendo: riascolta dopo"); return false; }
            if (RttyEngine.IsPlaying) RttyEngine.StopPlaying();
            var outs = RttyEngine.PlaybackDevices().ToList();
            int dev = _s.DenoiseOutDevice.Length > 0 ? outs.FindIndex(d => d.Name == _s.DenoiseOutDevice) : -1;
            int real = dev >= 0 ? dev : outs.FindIndex(d => d.IsDefault);   // «predefinito» può essere proprio la scheda della radio
            if (real == _s.AudioOutDevice && real >= 0) { _w.Toast("L'uscita scelta è quella verso la radio: scegli le cuffie del PC in Impostazioni › Radio, keyer e audio › Audio"); return false; }
            float peak = x.Length == 0 ? 0 : x.Max(Math.Abs); if (peak > 0.001f) { float g = 0.6f / peak; for (int i = 0; i < x.Length; i++) x[i] *= g; }
            _hearing = null; _replaying = true;
            RttyEngine.Play(x, rate, dev);
            _w.Toast(say);
            return true;
        }
        catch (Exception ex) { _replaying = false; _w.Toast("Riascolto non riuscito: " + ErrorText.Of(ex)); return false; }
    }

    public void StopReplay() { if (!_replaying) return; _replaying = false; _hearing = null; Safe(RttyEngine.StopPlaying); }

    // ------------------------------------------------------------------ ultimi 30 secondi ricevuti
    short[]? _hearing;   // quelli che si stanno riascoltando: salvando adesso si salvano questi

    string HeardText() => !_s.HeardOn || _rec == null ? "" : Replaying ? "■ 30 s" : "↺ 30 s";

    /// <summary>L'audio da riascoltare o da salvare; null, con l'avviso, se non c'è.</summary>
    short[]? HeardNow()
    {
        var why = !_s.HeardOn ? "Il riascolto degli ultimi 30 secondi è spento: si accende in Impostazioni › Radio, keyer e audio › Audio"
            : _if12 != null ? "Con la IF a 12 kHz dalla scheda non arriva audio da riascoltare"
            : _rec == null ? "Riascolto non pronto: controlla l'ingresso audio in Impostazioni › Radio, keyer e audio › Audio" : "";
        if (why.Length == 0 && _rec!.Heard() is { Length: > QsoRecorder.Rate } pcm) return pcm;
        _w.Toast(why.Length > 0 ? why : "Non c'è ancora audio da riascoltare");
        return null;
    }

    /// <summary>Alt+Y: riascolta gli ultimi 30 secondi ricevuti; ripremuto, smette.</summary>
    public void ReplayHeard()
    {
        if (Replaying) { StopReplay(); _w.SetHeardStatus(HeardText()); return; }
        if (HeardNow() is not { } pcm) return;
        if (PlayBack(Array.ConvertAll(pcm, v => v / 32768f), QsoRecorder.Rate, $"▶ Ultimi {pcm.Length / QsoRecorder.Rate} secondi ricevuti: Alt+Y ferma, Alt+Maiusc+Y salva")) _hearing = pcm;
        _w.SetHeardStatus(HeardText());
    }

    /// <summary>Alt+Maiusc+Y: li salva in un file nella cartella audio del log; durante il riascolto salva quelli che si sentono.</summary>
    public void SaveHeard()
    {
        if ((Replaying && _hearing != null ? _hearing : HeardNow()) is not { } pcm) return;
        var dir = QsoAudioFiles.Folder(_w.Session?.FilePath ?? Path.Combine(Settings.LogDir, "ascolto"));
        var path = Path.Combine(dir, QsoAudioFiles.HeardName(DateTime.UtcNow, _w.EntryCall, _w.CurrentBand, _w.CurrentMode));
        _ = Task.Run(() =>
        {
            try { QsoAudioFiles.WriteWav(path, pcm, QsoRecorder.Rate); _w.Toast($"Salvati {pcm.Length / QsoRecorder.Rate} secondi: {path}"); }
            catch (Exception ex) { Diagnostics.Write("Registratore", ex); _w.Toast("Ascolto non salvato: " + ErrorText.Of(ex)); }
        });
    }
}
