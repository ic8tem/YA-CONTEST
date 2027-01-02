// YA-CONTEST — GPL-3.0-or-later
// QSO scritti con la loro ora: «Aggiungi un QSO…» e «Modo carta». Ora, progressivo mandato e gli stessi controlli della registrazione.
using YaContest.Core.Data;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Il progressivo mandato scritto a mano, e quello che il contatore farebbe da solo.</summary>
/// <param name="Next">Il prossimo del contatore su quella banda.</param>
/// <param name="Busy">Numero già dato al QSO in corso nella riga, 0 = nessuno.</param>
public sealed record ManualNumber(int Next, int Busy, bool PerBand);

public static class ManualQso
{
    /// <summary>Un orologio un po' avanti non è un'ora nel futuro.</summary>
    public static readonly TimeSpan Ahead = TimeSpan.FromMinutes(10);

    public const string BadTime = "Ora non valida: scrivila come 18:05 o 1805; per un altro giorno con la data, 2026-10-24 18:05.";
    public const string BadNumber = "Progressivo mandato non valido: scrivi un numero.";

    /// <summary>
    /// Ora UTC scritta dall'operatore. Con la sola ora il giorno è quello più vicino al QSO di prima (<paramref name="last"/>: dopo le
    /// 23:58 le 00:03 sono del giorno dopo), o ad adesso se è il primo, e mai nel futuro. Null = non si capisce.
    /// </summary>
    public static DateTime? Time(string? text, DateTime? last, DateTime nowUtc)
    {
        var t = (text ?? "").Trim();
        if (t.Length == 3 && t.All(char.IsDigit)) t = "0" + t;   // 905 = 09:05
        var near = last ?? nowUtc;
        if (QsoEdit.Time(t, near) is not DateTime d) return null;
        if (QsoEdit.Time(t, near.AddDays(1)) == d) return d;   // c'era anche la data
        var c = new[] { d.AddDays(-1), d, d.AddDays(1) }.OrderBy(x => (x - near).Duration()).ToList();
        return c.Cast<DateTime?>().FirstOrDefault(x => x <= nowUtc + Ahead) ?? d;
    }

    /// <summary>Il QSO com'è nel log quando lo registra la riga normale: scambio inviato composto dal regolamento, rapporto cambiato compreso.</summary>
    public static Qso Build(ScoringEngine engine, DateTime utc, string band, Mode mode, string call, IEnumerable<string> rcvd, string sentRst, int sentNr, string op, bool cutNumbers = false, double khz = 0)
    {
        var q = new Qso
        {
            TimeUtc = utc, Band = band, FreqKHz = khz, Mode = mode, Call = call.Trim().ToUpperInvariant(), RcvdExch = rcvd.Select(x => (x ?? "").Trim().ToUpperInvariant()).ToArray(),
            SentNr = sentNr, SentRst = sentRst.Trim().Length > 0 ? sentRst.Trim().ToUpperInvariant() : QsoEdit.DefaultRst(mode), Operator = op,
        };
        var f = engine.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++)
        {
            if (cutNumbers && f[i].Kind == "serial") q.RcvdExch[i] = ScoringEngine.CutNumbers(q.RcvdExch[i]);
            if (f[i].Kind == "rst" && q.RcvdRst.Length == 0) q.RcvdRst = q.RcvdExch[i];
        }
        q.SentExch = string.Join(" ", engine.SentExchangeParts(sentNr, mode).Select(p => p.Kind == "rst" ? q.SentRst : p.Text));
        return q;
    }

    /// <summary>I dubbi sul QSO, gli stessi della registrazione: si può salvare lo stesso. Il log dev'essere quello di chi opera.</summary>
    public static List<string> Warnings(ScoringEngine engine, Qso q, IReadOnlyCollection<Qso> log, ValueLists? lists, DateTime nowUtc, ManualNumber? number)
    {
        var l = new List<string>();
        if (EntryLine.BrokenCall(q.Call) is { } call) l.Add(call);
        if (ExchangeCheck.Invalid(engine, q.Call, (string[])q.RcvdExch.Clone(), q.Band, false, lists) is { } bad) l.Add(bad.Message);
        else if (IncompleteQso.Missing(engine, q) is { Count: > 0 } m) l.Add("manca " + string.Join(", ", m));
        if (Future(q.TimeUtc, nowUtc) is { } f) l.Add(f);
        try
        {
            var ev = engine.Evaluate(q, log);
            if (ev.IsDupe) l.Add($"{q.Call} è già nel log su questa banda: vale 0 punti");
            l.AddRange(ev.RuleWarnings);
        }
        catch (ArgumentException) { }   // dati illeggibili: lo dicono i controlli di sopra
        if (number != null && NumberWarning(number, q.SentNr, log, q.Band) is { } nr) l.Add(nr);
        return l.Distinct().ToList();
    }

    public static string? Future(DateTime utc, DateTime nowUtc) => utc > nowUtc + Ahead ? $"le {utc:HH:mm} UTC del {utc:dd/MM/yyyy} non sono ancora passate" : null;

    /// <summary>Il numero da proporre: il prossimo del contatore, saltando quello già dato al QSO in corso.</summary>
    public static int Free(ManualNumber n) => Math.Max(n.Next, n.Busy + 1);

    /// <summary>Il numero da proporre dopo il <paramref name="nr"/> appena registrato: chi ricopia un pezzo di carta in mezzo al log va avanti di uno in uno.</summary>
    public static int After(int nr, ManualNumber n, IEnumerable<Qso> log, string band) =>
        nr > 0 && nr + 1 < Free(n) && nr + 1 != n.Busy && SerialNumbers.UsedBy(log, band, n.PerBand, nr + 1) == null ? nr + 1 : Free(n);

    /// <summary>Progressivo scritto a mano: già usato, del QSO in corso, o così alto da spostare il contatore. Null = va bene.</summary>
    public static string? NumberWarning(ManualNumber n, int nr, IEnumerable<Qso> log, string band)
    {
        if (nr <= 0) return "manca il progressivo mandato";
        if (SerialNumbers.UsedBy(log, band, n.PerBand, nr) is { } was) return $"il numero {nr:000} l'hai già mandato a {was.Call} alle {was.TimeUtc:HH:mm}";
        if (nr == n.Busy) return $"il numero {nr:000} è già del QSO che stai facendo adesso";
        int free = Free(n);
        return nr > free ? $"il numero {nr:000} è più avanti del prossimo ({free:000}): da qui in poi il contatore riparte da {nr + 1:000}" : null;
    }
}

/// <summary>
/// «Modo carta»: si scrive nella riga normale un log fatto sulla carta, ogni QSO con la sua ora. Resta acceso finché l'operatore non lo
/// spegne; non si salva da nessuna parte, così riaprendo il programma è spento.
/// </summary>
public sealed class PaperMode
{
    public const string Banner = "MODO CARTA — non trasmette, non segue la radio, non manda punteggi né spot";
    public const string NoTx = "Modo carta acceso: il programma non trasmette. Si spegne col pulsante nella striscia in alto";
    public const string NoNet = "Modo carta acceso: spot, autospot e comandi al cluster non partono";

    public bool On { get; private set; }
    /// <summary>Ora dell'ultimo QSO scritto: la data della seguente si ricava da qui.</summary>
    public DateTime? LastUtc { get; private set; }

    /// <param name="lastInLog">Ora dell'ultimo QSO del log: di solito la carta continua da lì.</param>
    public void Start(DateTime? lastInLog) { On = true; LastUtc = lastInLog; }
    public void Stop() { On = false; LastUtc = null; }

    /// <summary>L'ora scritta, null se non si capisce o manca.</summary>
    public DateTime? At(string? text, DateTime nowUtc) => ManualQso.Time(text, LastUtc, nowUtc);
    public void Logged(DateTime utc) => LastUtc = utc;
}
