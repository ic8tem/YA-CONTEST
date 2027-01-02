// YA-CONTEST — GPL-3.0-or-later
// Log di prova: per imparare il programma senza andare in aria. Finché è aperto non si trasmette e non si manda niente a nessuno: lo
// chiedono qui i punti più bassi, cioè tasto, PTT e audio verso la radio (YaContest.Radio) e chi spedisce in rete (Net, MultiOp, Export).
// Rilasciare il PTT, fermare un messaggio e leggere la radio si può sempre.
namespace YaContest.Core.Contest;

public static class PracticeLog
{
    public const string Id = "PROVA";
    public static bool Is(string? contestId) => contestId == Id;

    /// <summary>È sempre lo stesso file, che si riconosce anche nella cartella dei log.</summary>
    public const string FileName = Id + "_log.yalog";

    static volatile bool _active;
    /// <summary>Il log aperto è quello di prova. Vale per tutto il programma: si accende prima di aprirlo e si spegne quando ne è aperto un altro.</summary>
    public static bool Active { get => _active; set => _active = value; }

    static volatile bool _held;
    /// <summary>Versione di prova (TrialProfile) con un altro YA-CONTEST aperto: radio, porte e rete sono sue, qui si tace.</summary>
    public static bool Held { get => _held; set => _held = value; }
    /// <summary>Non si trasmette e non si manda niente, per il log di prova o perché è aperto l'altro programma.</summary>
    public static bool Silent => _active || _held;
    public static string WhyNoTx => _active ? NoTx : HeldNoTx;
    public static string WhyNotSent => _active ? NotSent : HeldNotSent;
    public const string HeldNoTx = "È aperto l'altro YA-CONTEST: da questa prova non si trasmette";
    public const string HeldNotSent = "È aperto l'altro YA-CONTEST: da questa prova non si manda niente in rete";

    public const string NoTx = "Log di prova: non si trasmette";
    public const string NotSent = "Log di prova: non si manda niente in rete";
    public const string NoExport = "Log di prova: non si esporta e non si invia";
    public const string Banner = "LOG DI PROVA — non si trasmette, non si manda niente in rete e non si esporta: i QSO scritti qui non contano";

    /// <summary>Che cosa sarebbe andato in aria.</summary>
    public static string WouldSend(string text) => "PROVA, non trasmesso: " + text;

    /// <summary>Prima di andare in trasmissione. È un «no», non un guasto: chi chiama non resta con un rilascio da ritentare.</summary>
    public static void Check() { if (Silent) throw new InvalidOperationException(WhyNoTx); }

    /// <summary>Non sta in data/contests: non è un contest da scegliere dall'elenco.</summary>
    public static ContestDefinition Definition { get; } = new()
    {
        Id = Id, Name = "Log di prova",
        Modes = new() { "CW", "SSB", "RTTY", "DIGI" },
        Bands = new() { "160", "80", "60", "40", "30", "20", "17", "15", "12", "10", "6", "4", "2", "70cm", "23cm" },
        Dupe = "bandmode",
        Rcvd = new() { ["*"] = new() { new ExchangeField { Id = "rst", Kind = "rst", Label = "RST" }, new ExchangeField { Id = "nr", Kind = "serial", Label = "Nr" } } },
        Points = new() { new PointRule { When = new Condition { Rel = "any" }, Points = 1 } },
        Mults = new() { new MultRule { Id = "dxcc", Label = "DXCC", Source = "dxcc", Per = "band" } },
    };

    /// <summary>Cancella il log di prova e i file che lo accompagnano. Un file che non si chiama «PROVA_….yalog» non si tocca: falso.</summary>
    public static bool Delete(string log)
    {
        if (!Path.GetFileName(log).StartsWith(Id + "_", StringComparison.OrdinalIgnoreCase) || !log.EndsWith(".yalog", StringComparison.OrdinalIgnoreCase)) return false;
        foreach (var x in new[] { "", ".multiop.json", ".qtc.json", ".qtc2.json" }) if (File.Exists(log + x)) File.Delete(log + x);
        return true;
    }
}
