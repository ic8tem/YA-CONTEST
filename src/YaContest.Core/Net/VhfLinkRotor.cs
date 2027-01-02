// YA-CONTEST — GPL-3.0-or-later
// Collegamento con il modulo VHF, parte del rotore e del CQ (vedi VhfLink.cs). Chi non conosce questi tipi li ignora.
//   → {"t":"cq","on","count","pause"}    CQ in corso (anche nella pausa), quanti ne sono finiti, secondi di ascolto dopo ognuno
//   → {"t":"sectors","show","both","list":[{"from","width","name"}]}   settori vietati del rotore della banda, in azimut veri
//   → {"t":"rotorno","az","why"}         il comando «rotor» del modulo è stato rifiutato
//   → {"t":"tourresume"}                 «Riprendi» premuto nella finestra principale
//   ← {"t":"cqhold","on"}                il giro d'ascolto sta per girare o gira: il prossimo CQ automatico aspetta
//   ← {"t":"tour","paused","az"}         giro in pausa perché l'antenna è stata portata altrove, e la direzione di prima
//   ← {"t":"beams","deg":{"2":30,…}}     larghezza del fascio per banda scritta nel modulo
using System.Text.Json.Serialization;

namespace YaContest.Core.Net;

public sealed class VhfLinkCq
{
    [JsonPropertyName("t")] public string T { get; set; } = "cq";
    [JsonPropertyName("on")] public bool On { get; set; }
    [JsonPropertyName("count")] public int Count { get; set; }
    [JsonPropertyName("pause")] public double Pause { get; set; }
}

public sealed class VhfLinkSector
{
    [JsonPropertyName("from")] public double From { get; set; }
    [JsonPropertyName("width")] public double Width { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    public bool Contains(double az) { double d = ((az - From) % 360 + 360) % 360; return d > 1e-9 && d < Width - 1e-9; }
}

public sealed class VhfLinkSectors
{
    [JsonPropertyName("t")] public string T { get; set; } = "sectors";
    /// <summary>Si disegnano in rosso.</summary>
    [JsonPropertyName("show")] public bool Show { get; set; } = true;
    /// <summary>Antenna bidirezionale: una direzione è vietata solo se lo è anche quella opposta.</summary>
    [JsonPropertyName("both")] public bool Both { get; set; }
    [JsonPropertyName("list")] public List<VhfLinkSector> List { get; set; } = new();
    /// <summary>Il settore che vieta questa direzione; null se ci si può andare.</summary>
    public VhfLinkSector? At(double az) => List.FirstOrDefault(s => s.Contains(az)) is { } hit && (!Both || List.Any(s => s.Contains(az + 180))) ? hit : null;
}

/// <summary>
/// Il CQ è in corso? Con la ripetizione automatica finché dura; a mano (F1, o il microfono in RUN a campo vuoto) ancora un
/// minuto dopo l'ultimo. Con un nominativo nel campo il minuto non corre.
/// </summary>
public sealed class CqTracker
{
    public const int ByHandSeconds = 60;
    public bool On { get; private set; }
    /// <summary>CQ finiti dall'avvio.</summary>
    public int Count { get; private set; }
    bool _sending, _mic, _run; DateTime _until;
    DateTime? _tail;   // fine dell'ultimo messaggio del programma: la radio può dirsi in aria ancora per un po' (CAT in ritardo, semi break-in)
    const double TailSeconds = 3;

    /// <summary>Parte un CQ del programma.</summary>
    public void Started(DateTime now) { On = _sending = true; _mic = false; _until = now.AddSeconds(ByHandSeconds); }
    /// <summary>Parte un messaggio che non è un CQ: la sua fine non conta.</summary>
    public void OtherMessage() => _sending = false;
    /// <summary>Finita una trasmissione del programma.</summary>
    public void Finished(DateTime now)
    {
        _tail = now; _mic = false;
        if (!_sending) return;
        _sending = false; Count++; _until = now.AddSeconds(ByHandSeconds);
    }

    /// <summary>Una volta al secondo. <paramref name="byRadio"/> = in aria col microfono o col tasto, non per un messaggio del programma.</summary>
    public void Tick(DateTime now, bool run, bool loop, bool byRadio, bool fieldEmpty)
    {
        if (_run && !run) { On = _sending = _mic = false; }
        _run = run;
        if (!byRadio || _tail is { } t && (now - t).TotalSeconds >= TailSeconds) _tail = null;
        if (_tail != null) byRadio = false;
        if (byRadio && run && fieldEmpty) _mic = On = true;
        else if (_mic && !byRadio) { _mic = false; if (fieldEmpty) Count++; }
        if (!On) return;
        // un CQ che non è mai partito (manca la voce, manca il keyer) non tiene ferma l'antenna per sempre
        if (loop || _mic || !fieldEmpty) _until = now.AddSeconds(ByHandSeconds);
        else if (now >= _until) On = _sending = false;
    }
}

/// <summary>Il CQ automatico aspetta l'antenna, ma non per sempre: con un rotore fermo dopo <see cref="MaxSeconds"/> si chiama lo stesso.</summary>
public sealed class CqHold
{
    public const int MaxSeconds = 90;
    bool _on; DateTime? _since;
    public void Set(bool on) { if (on != _on) _since = null; _on = on; }
    /// <summary>Da chiedere quando il CQ dovrebbe partire: vero = aspetta ancora.</summary>
    public bool Wait(DateTime now)
    {
        if (!_on) return false;
        _since ??= now;
        if ((now - _since.Value).TotalSeconds < MaxSeconds) return true;
        Set(false); return false;
    }
}
