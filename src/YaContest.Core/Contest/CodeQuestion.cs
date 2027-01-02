// YA-CONTEST — GPL-3.0-or-later
// Una sigla ricevuta che nel contest può voler dire due moltiplicatori: «NL» da una stazione del Labrador, dove Labrador e Terranova
// sono separati. Il programma non indovina: lo chiede all'operatore e intanto il QSO è nel log senza moltiplicatore.
using System.Text.Json;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Una delle risposte possibili: la sigla che conta (LB) e il nome da mostrare (Labrador).</summary>
public sealed class CodeChoice
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}

/// <summary>Quando una sigla va chiesta: <see cref="Value"/> ricevuta da un nominativo che rispetta <see cref="Call"/>.</summary>
public sealed class AskRule
{
    public string Value { get; set; } = "";
    /// <summary>Espressione sul nominativo senza /P e simili (VO2, e i prefissi speciali del Labrador: CH2, CY2, VD2, XJ2, XN2).</summary>
    public string Call { get; set; } = "";
    public List<CodeChoice> Choices { get; set; } = new();
}

/// <summary>La domanda su un QSO. <paramref name="Answer"/>: la sigla già scelta, null se non si è ancora risposto.</summary>
public sealed record CodeQuestion(string Call, AskRule Rule, string? Answer)
{
    public bool Open => Answer == null;
    public IReadOnlyList<CodeChoice> Choices => Rule.Choices;

    /// <summary>«NL da VO2AC: Labrador o Terranova?»</summary>
    public string Text => $"{Rule.Value} da {Call}: {string.Join(" o ", Choices.Select(c => c.Name))}?";

    /// <summary>Motivo fra i QSO da rivedere.</summary>
    public string Review => Text + " Finché non si sceglie non dà il moltiplicatore";

    /// <summary>Alt+1, Alt+2: la risposta in quel posto. I tasti senza il solo Alt non scelgono mai: sono del nominativo che si sta scrivendo.</summary>
    /// <param name="key">Nome del tasto («D1»); quelli del tastierino no, su Windows con Alt scrivono un carattere.</param>
    /// <param name="alt">Alt premuto, e nessun altro modificatore.</param>
    public CodeChoice? ByShortcut(string key, bool alt) => alt && key.Length == 2 && key[0] == 'D' && key[1] is >= '1' and <= '9' ? Choices.ElementAtOrDefault(key[1] - '1') : null;

    /// <summary>Dopo la scelta: «VO2AC: NL vale Labrador (LB)».</summary>
    public string Done(string code) => $"{Call}: {Rule.Value} vale {Choices.FirstOrDefault(c => c.Code == code)?.Name} ({code})";

    /// <summary>Il QSO con la risposta (null = da decidere). È una copia: quello ricevuto non cambia.</summary>
    public static Qso With(Qso q, string? code)
    {
        var c = JsonSerializer.Deserialize<Qso>(JsonSerializer.Serialize(q))!;
        c.RcvdAs = code;
        return c;
    }

    /// <summary>Dove non si può chiedere (WSJT-X, importazione): una frase per i QSO entrati senza risposta; "" se non ce ne sono.</summary>
    public static string Pending(ScoringEngine engine, IEnumerable<Qso> added)
    {
        var l = added.Where(q => q.Counts).Select(engine.QuestionFor).Where(x => x is { Open: true }).ToList();
        return l.Count switch
        {
            0 => "",
            1 => $"⚠ {l[0]!.Text} Si sceglie con Ctrl+tasto destro sul QSO; fino ad allora niente moltiplicatore",
            _ => $"⚠ {l.Count} QSO con una sigla da chiarire ({l[0]!.Text}): sono fra i QSO da rivedere (File › Verifica del regolamento)",
        };
    }
}

/// <summary>Le domande in attesa, una alla volta nell'ordine dei QSO. Cambiato log si ricomincia da capo.</summary>
public sealed class CodeAsks
{
    readonly List<long> _ids = new();
    object? _log;

    public void Add(object log, long id)
    {
        if (!ReferenceEquals(log, _log)) { _ids.Clear(); _log = log; }
        if (!_ids.Contains(id)) _ids.Add(id);
    }

    public void Done(long id) => _ids.Remove(id);

    /// <summary>La prima ancora aperta. Salta i QSO cancellati, corretti, diventati doppi o già decisi da un'altra postazione; null = niente da chiedere.</summary>
    public (long Id, CodeQuestion Ask)? Now(object? log, ScoringEngine? engine, IEnumerable<Qso>? qsos)
    {
        if (_ids.Count == 0) return null;
        if (engine == null || qsos == null || !ReferenceEquals(log, _log)) { _ids.Clear(); return null; }
        while (_ids.Count > 0)
        {
            if (qsos.FirstOrDefault(x => x.Id == _ids[0]) is { Counts: true } q && engine.QuestionFor(q) is { Open: true } ask) return (q.Id, ask);
            _ids.RemoveAt(0);
        }
        return null;
    }
}
