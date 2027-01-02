// YA-CONTEST — GPL-3.0-or-later
// QSO che arrivano da WSJT-X e simili: il modo vero, l'ammissione al contest, rapporto e numero attaccati («570007 JO22DB»), l'operatore.
// In un contest che non prevede quel modo il QSO non entra nel log: resta in quello di WSJT-X.
using System.Text.RegularExpressions;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Net;

public static class WsjtxContest
{
    /// <summary>Il modo del programma per il nome dato da WSJT-X; quelli senza un nome qui (Q65, JT65…) sono <see cref="Mode.DIGI"/>.</summary>
    public static Mode ModeOf(string name)
    {
        var n = name.Trim().ToUpperInvariant();
        return n.StartsWith("PSK") || n.StartsWith("BPSK") || n.StartsWith("QPSK") ? Mode.PSK : AdifReader.MapMode(n, "");
    }

    /// <summary>
    /// Lo stato di WSJT-X può cambiare il modo del programma? Senza radio sì; con la radio solo se anche lei è in un modo digitale
    /// (<paramref name="radio"/>: il modo della radio come lo intende il contest): in SSB o in CW comanda la radio.
    /// </summary>
    public static bool MayFollow(Mode? radio) => radio is not (Mode.CW or Mode.SSB or Mode.FM or Mode.AM);

    /// <summary>
    /// Perché il contest non ammette questo QSO digitale, o null se lo ammette. Si guardano i modi del contest (il nome vero: Q65 non
    /// passa per RTTY) e i divieti legati al modo, anche per banda e per ora (IAC: digitali solo a 50 MHz).
    /// </summary>
    public static string? Refused(ScoringEngine engine, Qso q, string modeName)
    {
        var def = engine.Def;
        if (def.IsStationLog || q.Mode is Mode.CW or Mode.SSB or Mode.FM or Mode.AM) return null;
        // il divieto riguarda il modo se in CW o in SSB il motivo sarebbe un altro, o nessuno
        string? In(Mode m) => engine.ForbiddenReason(new Qso { TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = m, Call = q.Call, RcvdExch = q.RcvdExch, SentNr = q.SentNr });
        if (engine.ForbiddenReason(q) is { } why && (In(Mode.CW) != why || In(Mode.SSB) != why)) return why;
        return def.AllowsMode(q.Mode) && (q.Mode != Mode.DIGI || AllowsOther(def, modeName)) ? null : "modi previsti: " + string.Join(", ", def.Modes);
    }

    /// <summary>Un digitale senza un nome nel programma: serve «DIGI», il suo nome nell'elenco, o un contest dove «digitale» è un modo solo.</summary>
    static bool AllowsOther(ContestDefinition def, string name) =>
        def.Modes.Count == 0 || def.Id is "DX" or "DXPEDITION" || def.Points.Any(p => p.When.Mode?.Contains("DIG") == true)
        || def.Modes.Any(x => x.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)
            || x.ToUpperInvariant() is not ("CW" or "SSB" or "PH" or "USB" or "LSB" or "FM" or "AM" or "RTTY" or "PSK" or "FT8" or "FT4" or "MSK144" or "JT6M" or "FSK441"));

    public static string RefusedText(Qso q, string modeName, string from, string why) =>
        $"{q.Call} non registrato: qui {modeName.Trim().ToUpperInvariant()} non è ammesso ({why}). Il QSO resta nel log di {from}";

    /// <summary>Rapporto e progressivo attaccati, come li manda il modo «EU VHF Contest»: 570007 = 57 e 7.</summary>
    public static (string Rst, int Nr)? Glued(string token) =>
        Regex.IsMatch(token, "^5[1-9][0-9]{4}$") ? (token[..2], int.Parse(token[2..])) : null;

    /// <param name="khz">Frequenza vera (dopo il transverter).</param>
    /// <param name="op">Chi opera adesso (OPON), o il nominativo della stazione.</param>
    /// <param name="nextSerial">Prossimo progressivo per una banda: vale se WSJT-X non dice quello trasmesso.</param>
    public static Qso Build(WsjtxQsoLogged m, ScoringEngine engine, double khz, string currentBand, string op, Func<string, int> nextSerial)
    {
        var name = m.Mode.Trim().ToUpperInvariant();
        var q = new Qso
        {
            TimeUtc = m.TimeOff == default ? DateTime.UtcNow : m.TimeOff, FreqKHz = khz, Band = Band.FromKHz(khz)?.Name ?? currentBand,
            Mode = ModeOf(name), Call = m.DxCall.ToUpperInvariant(), Operator = m.OperatorCall.Trim().Length > 0 ? m.OperatorCall.Trim().ToUpperInvariant() : op,
            SentRst = m.ReportSent, RcvdRst = m.ReportReceived, Comment = "da " + m.Id,
            DigitalMode = AdifWriter.DigitalName(name), PropMode = AdifWriter.PropName(m.AdifPropagationMode),
        };
        q.SentNr = nextSerial(q.Band);
        var sent = m.ExchangeSent.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        var parts = engine.SentExchangeParts(q.SentNr, q.Mode);
        int si = parts.FindIndex(p => p.Kind == "serial");
        if (si >= 0 && sent.Count > 0 && Glued(sent[0]) is { } gs)
        {
            q.SentRst = gs.Rst; q.SentNr = gs.Nr;
            sent[0] = gs.Rst; sent.Insert(1, gs.Nr.ToString("000"));
        }
        // il numero inviato è quello che WSJT-X ha trasmesso davvero, non il prossimo del programma
        else if (si >= 0 && sent.Count == parts.Count && sent[si].Length <= 5 && sent[si].All(char.IsDigit)) q.SentNr = int.Parse(sent[si]);
        if (sent.Count == 0)
        {
            // il rapporto inviato è quello di WSJT-X (es. -10), non 599: così le righe del Cabrillo tornano
            sent = engine.SentExchange(q.SentNr, q.Mode).Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            if (sent.Count > 0 && sent[0] is "599" or "59" && m.ReportSent.Length > 0) sent[0] = m.ReportSent;
        }
        q.SentExch = string.Join(" ", sent);

        var fields = engine.FieldsFor(q.Call);
        var tokens = new Queue<string>(m.ExchangeReceived.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (tokens.Count > 0 && fields.Any(f => f.Kind == "serial") && Glued(tokens.Peek()) is { } gr)
        {
            q.RcvdRst = gr.Rst;
            tokens = new Queue<string>(new[] { gr.Nr.ToString() }.Concat(tokens.Skip(1)));
        }
        var grid = m.DxGrid.Trim().ToUpperInvariant();
        var rcvd = new List<string>();
        foreach (var f in fields)
        {
            if (f.Kind == "rst") { rcvd.Add(q.RcvdRst); if (tokens.Count > 0 && tokens.Peek() == q.RcvdRst.ToUpperInvariant()) tokens.Dequeue(); }
            else if (f.Kind is "locator" or "locator4")
            {
                // dallo scambio se c'è un locatore, altrimenti dal locatore che WSJT-X ha decodificato (DxGrid)
                var loc = tokens.Count > 0 && Geo.Locator.IsValid(tokens.Peek()) ? tokens.Dequeue() : grid;
                if (f.Kind == "locator4" && loc.Length > 4) loc = loc[..4];
                rcvd.Add(Geo.Locator.IsValid(loc) ? loc : "");
            }
            else rcvd.Add(tokens.Count > 0 ? tokens.Dequeue() : "");
        }
        q.RcvdExch = rcvd.ToArray();
        return q;
    }
}
