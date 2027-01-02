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

    /// <summary>Il tasto di una risposta: l'iniziale del nome (L, T).</summary>
    public static char Key(CodeChoice c) => char.ToUpperInvariant(c.Name[0]);

    /// <summary>La risposta di un tasto («L»); null per tutti gli altri, Invio compreso.</summary>
    public CodeChoice? ByKey(string key) => key.Length == 1 ? Choices.FirstOrDefault(c => Key(c) == char.ToUpperInvariant(key[0])) : null;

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
