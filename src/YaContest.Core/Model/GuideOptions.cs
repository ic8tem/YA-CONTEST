// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata: le voci sì/no delle pagine «Avvisi in gara», «Contest VHF» e «Funzioni facoltative», e quali pagine servono a
// questa postazione. Una voce nuova si aggiunge qui: la finestra la mostra da sé, col valore di Settings che ha quel nome.
namespace YaContest.Core.Model;

/// <param name="Key">Nome della proprietà in Settings.</param>
/// <param name="Text">Una riga: che cosa cambia in gara.</param>
/// <param name="When">Quando la voce serve; null = sempre.</param>
public sealed record GuideOption(string Key, GuideStep Page, string Title, string Text, Func<SetupFacts, bool>? When = null);

public static class GuideOptions
{
    /// <summary>Accese di serie quelle nelle pagine per argomento, spente di serie quelle in «Funzioni facoltative».</summary>
    public static readonly IReadOnlyList<GuideOption> All = new GuideOption[]
    {
        new("RuleBanner", GuideStep.Alerts, "Modo o banda non ammessi", "Una riga sotto i campi se il regolamento non li vuole. È solo un avviso: il QSO si registra lo stesso."),
        new("LateZero", GuideStep.Alerts, "Fine della gara", "Conto alla rovescia negli ultimi 15 minuti, dove date e durata sono certe. I QSO fatti dopo restano nel log e valgono 0."),
        new("SsbWorkedGrey", GuideStep.Alerts, "Voci già collegate in grigio", "Una voce sullo spettro accanto a chi hai già collegato diventa grigia, «forse IK2ABC», e Ctrl+Su/Giù la salta.", f => f.VoiceMarks),

        new("EsmAskMissing", GuideStep.Vhf, "Manca un pezzo: chiede solo quello", "Con ESM, mentre chiami CQ, Invio manda LOC? o NR? invece di AGN. Se mancano tutti e due resta AGN."),
        new("UnfinishedList", GuideStep.Vhf, "QSO a metà nell'elenco «Da finire»", "La stazione sparisce: Alt+A la mette da parte e il numero torna libero. Un clic rimette frequenza e campi."),
        new("MarkUnconfirmedLoc", GuideStep.Vhf, "Locatore mai sentito", "Il QSO col locatore proposto dal programma, e non confermato da te, va fra quelli da rivedere."),
        new("LocatorCountryWarn", GuideStep.Vhf, "Locatore che non torna col paese", "Avviso giallo mentre scrivi, per esempio JN41 con una stazione tedesca. Non ferma Invio."),
        new("CqCallingWarn", GuideStep.Vhf, "CQ vicino alla frequenza di chiamata", "Avviso se il CQ automatico parte vicino a 144,300 o alle altre frequenze di chiamata. Il CQ parte lo stesso."),

        new("RotorShowSectors", GuideStep.RotorAmp, "Settori vietati in rosso", "Si vedono sulle rose e sulla mappa. Anche senza il rosso l'antenna non ci va.", f => f.Rotors > 0),

        new("FreeEntry", GuideStep.Options, "Scrittura libera, come TACLog", "Scrivi tutto il QSO nel campo del nominativo, in qualsiasi ordine: IC8FAX JN70CN 59R 014. Invio mette ogni pezzo al suo posto."),
        new("SpaceSkipsRst", GuideStep.Options, "Spazio salta i rapporti", "Dal nominativo vai subito al numero o al locatore; il 59 o 599 è già scritto. Tab passa sempre per tutti i campi."),
        new("HeardOn", GuideStep.Options, "Riascolto degli ultimi 30 secondi", "Alt+Y riascolta ciò che hai appena ricevuto, Alt+Maiusc+Y lo salva in un file. Finché non salvi, resta solo in memoria."),
        new("BandmapHideFar", GuideStep.Options, "Nascondi gli spot lontani", "Dai 50 MHz in su la band map tiene solo le stazioni entro la distanza scritta qui sotto, e quelle senza locatore noto.", f => f.VhfNeeded),
    };

    /// <summary>Le voci di una pagina che servono qui; con <paramref name="all"/> tutte.</summary>
    public static List<GuideOption> For(GuideStep page, SetupFacts f, bool all = false) => All.Where(o => o.Page == page && (all || o.When?.Invoke(f) != false)).ToList();

    /// <summary>Le pagine arrivate con questa versione, per la guida breve di chi aggiorna.</summary>
    static readonly GuideStep[] News = { GuideStep.Bands, GuideStep.Alerts, GuideStep.Vhf, GuideStep.RotorAmp, GuideStep.Options, GuideStep.Summary };

    /// <summary>
    /// Le pagine da mostrare: quelle utili alle bande e agli apparati di questa postazione. <paramref name="news"/> = solo le novità;
    /// <paramref name="all"/> («Mostra tutto») = la guida intera.
    /// </summary>
    public static List<GuideStep> Pages(SetupFacts f, bool news, bool all) => SetupGuide.Steps.Where(s => all || s switch
    {
        GuideStep.Vhf => f.VhfNeeded,
        GuideStep.Bands => !news || f.Bands == null,        // chi le ha appena scelte nella finestra d'avvio non se le ritrova
        GuideStep.RotorAmp => !news || f.Rotors > 0,
        _ => !news || News.Contains(s),
    }).ToList();

    /// <summary>La pagina da cui riprendere; se non c'è più (bande cambiate) la prima dopo.</summary>
    public static GuideStep Resume(GuideStep at, IReadOnlyList<GuideStep> pages) => pages.FirstOrDefault(p => p >= at, pages[0]);

    public static GuideStep Move(GuideStep at, int by, IReadOnlyList<GuideStep> pages)
    {
        int i = 0; while (i < pages.Count - 1 && pages[i] < at) i++;
        return pages[Math.Clamp(i + by, 0, pages.Count - 1)];
    }

    internal static GuideResult State(GuideStep page, SetupFacts f)
    {
        var l = For(page, f); var on = l.Where(o => f.On(o.Key)).ToList();
        if (page == GuideStep.Options) return on.Count == 0 ? new(GuideState.Unused, "Tutte spente, come di serie.") : new(GuideState.Ok, "Accese: " + string.Join("; ", on.Select(o => o.Title)) + ".");
        return on.Count == l.Count ? new(GuideState.Ok, "Tutto acceso, come di serie.")
            : on.Count == 0 ? new(GuideState.Unused, "Tutto spento.") : new(GuideState.Ok, "Spento: " + string.Join("; ", l.Except(on).Select(o => o.Title)) + ".");
    }

    internal static GuideResult BandState(SetupFacts f) =>
        f.Bands == null ? new(GuideState.Ok, "Bande non scelte: si vedono tutte.")
        : new(GuideState.Ok, $"{StationBands.Summary(f.Bands)}." + (f.BandsHidden ? "" : " Le altre non si nascondono."));
}
