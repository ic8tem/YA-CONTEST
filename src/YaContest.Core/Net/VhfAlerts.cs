// YA-CONTEST — GPL-3.0-or-later
// Avvisi a video del modulo VHF, uguali nei due programmi: sked vicini (Vai, Aspetta, chiudi), «Ti hanno scritto» (messaggi
// diretti a me nella chat ON4KST) e chat caduta. Restano finché l'operatore non risponde: niente si muove né parte da solo.
// L'elenco lo tiene il modulo, che lo manda intero al principale a ogni cambio; le risposte date di là tornano qui.
using System.Globalization;
using System.Text.Json.Serialization;

namespace YaContest.Core.Net;

/// <summary>Una voce dell'elenco degli avvisi.</summary>
public sealed class VhfLinkAlert
{
    public const string Sked = "sked", Message = "msg", ChatLost = "chat", Clash = "clash", Plane = "plane";
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    /// <summary>"sked", "msg" (messaggio diretto a me), "chat" (collegamento caduto), "clash" (due sked troppo vicini: Call è quello da spostare) o "plane" (riflesso di un aereo verso Call).</summary>
    [JsonPropertyName("kind")] public string Kind { get; set; } = "";
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("loc")] public string Loc { get; set; } = "";
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    [JsonPropertyName("mode")] public string Mode { get; set; } = "";
    /// <summary>Ora dello sked, del messaggio, della caduta o del riflesso.</summary>
    [JsonPropertyName("time")] public DateTime TimeUtc { get; set; }
    [JsonPropertyName("text")] public string Text { get; set; } = "";
    /// <summary>«Vai» gira anche il rotore (scelta nel riquadro degli sked).</summary>
    [JsonPropertyName("rotate")] public bool Rotate { get; set; }

    /// <summary>Sked andato a vuoto: c'è anche «Riprova».</summary>
    [JsonPropertyName("retry")] public bool Retry { get; set; }

    /// <summary>La riga da mostrare, col tempo che manca contato adesso.</summary>
    public string Line(DateTime now)
    {
        if (Kind == Message) return $"✉ {Call} ti ha scritto ({TimeUtc:HH:mm}): {Text}";
        if (Kind == ChatLost) return $"⚠ La chat ON4KST è caduta alle {TimeUtc:HH:mm} UTC";
        if (Kind == Clash) return $"⚠ Sked a meno di 5 minuti: {Text}";
        if (Kind == Plane)
        {
            int s = (int)Math.Ceiling((TimeUtc - now).TotalSeconds);
            return $"✈ {(s > 0 ? $"Fra {s} s" : "ADESSO")}: riflesso verso {Call} · {TimeUtc:HH:mm:ss} UTC · {Text}";
        }
        var who = Call + (FreqKHz > 0 ? " · " + (FreqKHz / 1000).ToString("0.000", CultureInfo.InvariantCulture) + " MHz" : "") + (Mode.Length > 0 ? " " + Mode : "")
            + (Loc.Length > 0 ? " · " + Loc : "") + $" · {TimeUtc:HH:mm} UTC";
        var left = (TimeUtc - now).TotalSeconds;
        return left > 0 ? $"⏰ Fra {(int)Math.Ceiling(left / 60)} min: sked con {who}" : left > -120 ? $"⏰ ADESSO: sked con {who}" : $"⏰ Da {(int)(-left / 60)} min: sked con {who}" + (Retry ? " · QSO non fatto" : "");
    }
}

/// <summary>Messaggio "alerts": tutti gli avvisi aperti (vuoto = nessuno).</summary>
public sealed class VhfLinkAlerts
{
    public const int Max = 30;
    [JsonPropertyName("t")] public string T { get; set; } = "alerts";
    [JsonPropertyName("items")] public List<VhfLinkAlert> Items { get; set; } = new();
}

/// <summary>Messaggio "alert": che cosa si è fatto nel principale con un avviso.</summary>
public sealed class VhfLinkAlertDone
{
    public const string Go = "go", Wait = "wait", Close = "close", Reply = "reply";
    [JsonPropertyName("t")] public string T { get; set; } = "alert";
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    /// <summary>"go" (andato), "wait" (riavvisa fra <see cref="Minutes"/>), "close", "reply" (apri la risposta nel modulo, o prepara il messaggio per spostare o riprovare, senza mandarlo).</summary>
    [JsonPropertyName("action")] public string Action { get; set; } = "";
    [JsonPropertyName("minutes")] public int Minutes { get; set; }
}

/// <summary>Messaggio "qsos": le stazioni collegate com'è il log adesso (correzioni, cancellazioni, QSO delle altre postazioni).</summary>
public sealed class VhfLinkQsos
{
    [JsonPropertyName("t")] public string T { get; set; } = "qsos";
    [JsonPropertyName("qsos")] public List<VhfLinkQso> Qsos { get; set; } = new();
}

/// <summary>Quali QSO conosce già il modulo: l'elenco intero riparte solo se il log è davvero diverso.</summary>
public sealed class VhfWorkedSync
{
    readonly HashSet<string> _sent = new(StringComparer.OrdinalIgnoreCase);
    static string Key(VhfLinkQso q) => q.Call + "|" + q.Band + "|" + q.Loc;

    public void Reset(IEnumerable<VhfLinkQso> all) { lock (_sent) { _sent.Clear(); foreach (var q in all) _sent.Add(Key(q)); } }
    public void Sent(VhfLinkQso q) { lock (_sent) _sent.Add(Key(q)); }

    /// <summary>Vero se il modulo va aggiornato con <paramref name="now"/>, che da qui in poi è quello che sa.</summary>
    public bool Differs(IReadOnlyCollection<VhfLinkQso> now)
    {
        lock (_sent)
        {
            if (_sent.SetEquals(now.Select(Key))) return false;
            _sent.Clear(); foreach (var q in now) _sent.Add(Key(q));
            return true;
        }
    }
}

/// <summary>Elenco degli avvisi nel modulo (thread dell'interfaccia: nessun lock).</summary>
public sealed class VhfAlerts
{
    /// <summary>Scelte di «Aspetta», in minuti; <see cref="KeyWait"/> è quella del tasto rapido.</summary>
    public static readonly int[] WaitMinutes = { 2, 5, 10 };
    public const int KeyWait = 5;
    /// <summary>Di un messaggio ripetuto dallo storico della chat non si avvisa se è più vecchio di così.</summary>
    public const int HistoryMinutes = 30;
    const int MaxMessages = 20, MaxText = 200;

    readonly List<VhfLinkAlert> _msgs = new();
    readonly HashSet<string> _seen = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, DateTime> _answered = new(StringComparer.OrdinalIgnoreCase);
    VhfLinkAlert? _chat;

    /// <summary>Riflesso in arrivo verso la stazione scelta; lo mette e lo toglie il modulo.</summary>
    public VhfLinkAlert? Plane { get; set; }

    static string Base(string call) => call.Trim().ToUpperInvariant().Split('/').OrderByDescending(p => p.Length).First();

    /// <summary>
    /// Messaggio scritto a me: una voce per stazione, coi testi uno dopo l'altro. Dallo storico (dopo una caduta) solo quelli
    /// recenti, non già visti e a cui non ho risposto.
    /// </summary>
    public bool OnMessage(string call, string text, DateTime timeUtc, bool history, DateTime now)
    {
        call = call.Trim().ToUpperInvariant(); text = text.Trim();
        if (call.Length < 3 || text.Length == 0) return false;
        bool isNew = _seen.Add($"{call}|{timeUtc:ddHHmm}|{text}");
        if (history && (!isNew || (now - timeUtc).TotalMinutes > HistoryMinutes || _answered.TryGetValue(Base(call), out var a) && timeUtc <= a)) return false;
        var m = _msgs.FirstOrDefault(x => Base(x.Call) == Base(call));
        if (m == null)
        {
            _msgs.Add(m = new VhfLinkAlert { Id = "m" + Guid.NewGuid().ToString("N")[..11], Kind = VhfLinkAlert.Message, Call = call });
            if (_msgs.Count > MaxMessages) _msgs.RemoveAt(0);
        }
        m.Text = m.Text.Length > 0 ? m.Text + " / " + text : text;
        if (m.Text.Length > MaxText) m.Text = "…" + m.Text[^(MaxText - 1)..];   // resta l'ultima parte: è la più nuova
        if (timeUtc > m.TimeUtc) m.TimeUtc = timeUtc;
        return true;
    }

    /// <summary>Ho scritto a quella stazione: la sua voce è a posto (dallo storico solo se la mia risposta è venuta dopo).</summary>
    public bool Answered(string call, DateTime timeUtc, bool history = false)
    {
        var b = Base(call);
        if (b.Length < 3) return false;
        if (!_answered.TryGetValue(b, out var old) || timeUtc > old) _answered[b] = timeUtc;
        return _msgs.RemoveAll(x => Base(x.Call) == b && (!history || x.TimeUtc <= timeUtc)) > 0;
    }

    public void Lost(DateTime now) => _chat ??= new VhfLinkAlert { Id = "chat", Kind = VhfLinkAlert.ChatLost, TimeUtc = now };
    public void Back() => _chat = null;
    /// <summary>Avvisi della chat spenti nelle impostazioni.</summary>
    public void ClearChat() { _msgs.Clear(); _chat = null; }

    /// <summary>Chiude una voce (per uno sked vale solo per questo avviso: quello all'ora arriva lo stesso).</summary>
    public bool Close(string id, SkedBook book)
    {
        if (_chat?.Id == id) { _chat = null; return true; }
        if (ClashOf(id, book) is { } p) { p.Second.ClashOk = p.First.Id; return true; }
        if (book.Items.FirstOrDefault(x => x.Id == id) is { Alerting: true } s) { s.Alerting = false; return true; }
        return _msgs.RemoveAll(x => x.Id == id) > 0;
    }

    const string ClashId = "x:";
    /// <summary>La coppia di sked vicini di un avviso, o null.</summary>
    public static (Sked First, Sked Second)? ClashOf(string id, SkedBook book) =>
        id.StartsWith(ClashId, StringComparison.Ordinal) && id[ClashId.Length..].Split(':') is [var a, var b]
        && book.Items.FirstOrDefault(x => x.Id == a) is { } f && book.Items.FirstOrDefault(x => x.Id == b) is { } s ? (f, s) : null;

    /// <summary>Messaggio da preparare nella casella della chat per un avviso (a chi, che cosa); null se non c'è niente da proporre.</summary>
    public static (string Call, string Text)? Prepare(string id, SkedBook book, DateTime now)
    {
        if (ClashOf(id, book) is { } p) { var m = SkedBook.ToMove(p.First, p.Second); return (m.Call, book.MoveText(m, now)); }
        return book.Items.FirstOrDefault(x => x.Id == id) is { Open: true } s ? (s.Call, book.RetryText(s, now)) : null;
    }

    /// <summary>Avvisi aperti: prima gli sked per ora, poi il riflesso di un aereo (dura un minuto), la chat caduta, chi mi ha scritto.</summary>
    /// <param name="clashAt">Ora a cui cercare gli sked troppo vicini; null = non si cercano.</param>
    public List<VhfLinkAlert> List(SkedBook book, bool rotate, Func<string, string> locOf, DateTime? clashAt = null)
    {
        var l = book.Items.Where(x => x.Open && x.Alerting).OrderBy(x => x.Missed).ThenBy(x => x.TimeUtc).Select(s => new VhfLinkAlert
        {
            Id = s.Id, Kind = VhfLinkAlert.Sked, Call = s.Call, Loc = s.Locator.Length > 0 ? s.Locator : locOf(s.Call), FreqKHz = s.FreqKHz, Mode = s.Mode, TimeUtc = s.TimeUtc, Rotate = rotate, Retry = s.Missed,
        }).ToList();
        if (Plane != null) l.Insert(l.FindIndex(x => x.Retry) is >= 0 and var i ? i : l.Count, Plane);   // prima degli sked andati a vuoto, che aspettano
        if (_chat != null) l.Add(_chat);
        l.AddRange(_msgs.OrderBy(x => x.TimeUtc));   // chi ha scritto aspetta: prima degli sked da spostare
        if (clashAt is { } now)
            l.AddRange(book.Clashes(now).Select(p => new VhfLinkAlert
            {
                Id = ClashId + p.First.Id + ":" + p.Second.Id, Kind = VhfLinkAlert.Clash, Call = SkedBook.ToMove(p.First, p.Second).Call, TimeUtc = p.Second.TimeUtc,
                Text = $"{p.First.Call} {p.First.TimeUtc:HH:mm} · {p.Second.Call} {p.Second.TimeUtc:HH:mm} UTC",
            }));
        return l.Count > VhfLinkAlerts.Max ? l.GetRange(0, VhfLinkAlerts.Max) : l;
    }
}
