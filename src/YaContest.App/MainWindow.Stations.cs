// YA-CONTEST — GPL-3.0-or-later
// Più stazioni sullo stesso PC: aprendo un log va in uso la stazione con cui è nato, e lo si dice. Con una stazione sola qui non succede niente.
using Avalonia.Controls;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    /// <summary>Impostazioni › Stazione: con una sola i suoi dati, con più d'una l'elenco.</summary>
    void OpenStations()
    {
        Window w = _s.ManyStations ? new StationsWindow(_s, _cty) : new StationDialog(_s, _cty);
        _ = w.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(HeaderChanged));
    }

    /// <summary>Il log di stazione; con più stazioni si chiede di quale.</summary>
    async Task OpenStationLog()
    {
        var file = StationLogFile;
        if (_s.ManyStations)
        {
            if (await new StationPickWindow(_s).ShowDialog<string?>(this) is not { } id || !_s.Stations.Stations.TryGetValue(id, out var p)) return;
            file = Path.Combine(Settings.LogDir, p.StationLog);
        }
        OpenContest(ContestDefinition.StationLogId, file);
    }

    /// <summary>Il file chiesto, se è il log di stazione di una delle stazioni (anche se è ancora da creare); altrimenti quello della stazione in uso.</summary>
    string StationLogFor(string? file) => !string.IsNullOrEmpty(file) && _s.Stations.OfStationLog(Path.GetFileName(file)) != null ? file : StationLogFile;

    /// <summary>Vero, e lo dice, se è il log di stazione di una stazione tolta dall'elenco.</summary>
    bool OrphanLog(string file)
    {
        if (!_s.Stations.IsOrphanLog(Path.GetFileName(file))) return false;
        Toast($"{Path.GetFileName(file)} è di una stazione tolta dall'elenco: rimettila in Impostazioni › Stazione, poi riaprilo");
        return true;
    }

    /// <summary>La stazione con cui è nato il log; null = resta quella in uso (log nuovo, o di un nominativo che non è nell'elenco: valgono i dati scritti nel log).</summary>
    string? StationOfLog(ContestDefinition def, string file, ContestHeader? head)
    {
        var b = _s.Stations;
        if (!b.Many) return null;
        if (def.IsStationLog) return b.OfStationLog(Path.GetFileName(file));
        if (head != null) return b.Match(head.Call);
        return File.Exists(file) ? b.FirstId : null;   // un log di tanto tempo fa, senza i suoi dati: allora c'era solo la prima
    }

    /// <summary>Il contest nuovo non si è aperto: si torna alla stazione di prima, col suo log.</summary>
    void BackToStation(string was)
    {
        if (_s.PutInUse(was) && _session is { } s) { _s.UseContest(s.Def.Id); _s.Save(); }
    }

    string? _saidStation;       // nominativo dell'ultimo log aperto
    string _voicesSaid = "";    // nominativo per cui si è già parlato dei messaggi vocali

    /// <summary>A log aperto: se la stazione è cambiata lo dice, e se i messaggi vocali sono di un'altra avvisa.</summary>
    void SayStation()
    {
        var call = _session?.Engine.Group?.Owner ?? _s.Station.Call; var was = _saidStation;
        _saidStation = call;
        if (was == null) { _voicesSaid = call; return; }   // all'avvio: la stazione è quella di prima
        if (!_s.ManyStations) return;
        if (was != call) { _voicesSaid = ""; Toast($"Stazione in uso: {call}"); }
        if (_voicesSaid == call || !ContestModes().Any(m => m is Mode.SSB or Mode.FM or Mode.AM)) return;
        _voicesSaid = call;
        AfterGuide(TellVoices);
    }

    void TellVoices()
    {
        var l = _s.OtherVoices(); var call = _s.Station.Call;
        if (l.Count == 0 || !IsVisible) return;
        var text = $"I messaggi vocali {string.Join(", ", l.Select(x => x.Key))} sono registrati per {string.Join(", ", l.Select(x => x.Call).Distinct())}, e adesso la stazione è {call}. Se dicono il nominativo, in fonia andrebbe in onda quello sbagliato.\n\n"
            + "Registrali di nuovo con Impostazioni › Registra la voce…, oppure scegli altri file nelle macro. Se il nominativo non lo dicono, premi «Vanno bene così».";
        _ = new NoticeDialog("Messaggi vocali di un'altra stazione", text, "Vanno bene così", () => { _s.Stations.VoicesFit(l.Select(x => x.File), call); _s.Save(); }, false).ShowDialog(this);
    }
}
