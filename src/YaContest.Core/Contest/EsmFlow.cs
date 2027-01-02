// YA-CONTEST — GPL-3.0-or-later
// ESM (Enter Sends Message): che cosa parte quando si preme Invio, secondo il punto del QSO. Il comportamento è quello
// noto dei programmi da contest (N1MM Logger+); il codice è nostro. La stessa risposta serve a evidenziare i tasti F.
using System.Text.RegularExpressions;

namespace YaContest.Core.Contest;

/// <summary>Punto del QSO quando si preme Invio.</summary>
/// <param name="Run">RUN (si chiama CQ) o S&amp;P.</param>
/// <param name="Call">Nominativo nel campo.</param>
/// <param name="Dupe">Già collegato.</param>
/// <param name="Complete">I campi dello scambio ricevuto sono tutti pieni (anche solo coi valori proposti dal programma).</param>
/// <param name="Typed">Almeno un campo dello scambio l'ha scritto o confermato l'operatore.</param>
/// <param name="AnsweredCall">Nominativo a cui si è già mandato qualcosa; "" se non ancora. Vale solo se è la stessa stazione di <paramref name="Call"/>.</param>
/// <param name="InExchange">Il cursore è in un campo dello scambio.</param>
/// <param name="WorkDupes">In RUN un doppio si lavora come gli altri (spesso chi richiama non ha il QSO nel suo log).</param>
/// <param name="B4Key">Tasto con «QSO B4».</param>
/// <param name="Missing">Manca un pezzo solo: "nr" o "loc" (<see cref="IncompleteQso.Piece"/>); "" = si fa ripetere tutto.</param>
/// <param name="NrKey">Tasto con «NR?» (<see cref="EsmFlow.NrKeyOf"/>).</param>
/// <param name="Force">Ctrl+Invio: con lo scambio completo si saluta e si registra comunque, anche un doppio.</param>
public readonly record struct EsmState(bool Run, string Call, bool Dupe, bool Complete, bool Typed, string AnsweredCall, bool InExchange, bool Force = false, bool WorkDupes = false, int B4Key = 7, string Missing = "", int NrKey = 9);

/// <summary>Messaggi da mandare (tasti F, nell'ordine), se si registra e se il cursore passa allo scambio.</summary>
public sealed record EsmStep(int[] Keys, bool Log = false, bool ToExchange = false)
{
    public static readonly EsmStep Nothing = new(Array.Empty<int>());
}

public static class EsmFlow
{
    /// <summary>Messaggio «LOC?»: fra le macro dopo F1–F12 e quelli dei QTC.</summary>
    public const int LocKey = 20;

    /// <summary>Nessun file vocale con «NR?»: il numero lo chiede l'operatore.</summary>
    public const int ByVoice = -1;

    /// <summary>Il tasto F con «NR?». Se non c'è: in CW e RTTY 0 (si manda AGN), in fonia <see cref="ByVoice"/>; mai un tasto che dice altro.</summary>
    public static int NrKeyOf(Func<int, string?> text, bool phone) => MacroActions.KeyWith("NR?", phone ? ByVoice : 0, text);

    public static EsmStep Next(in EsmState s)
    {
        var call = s.Call.Trim();
        // un nominativo corretto resta la stessa stazione; un altro (spot, clic, scritto sopra) non è ancora stato chiamato
        bool answered = EntryLine.SameStation(s.AnsweredCall, call);
        // uno scambio pieno solo di valori proposti (zona, rapporto 599) non è ancora ricevuto: prima si manda il proprio
        bool received = s.Complete && (answered || s.Typed || s.Force);
        // S&P: decide il cursore. Dal nominativo si chiama (e si resta lì, per richiamare); dallo scambio completo, anche solo
        // proposto, si manda il proprio e si registra
        if (!s.Run)
            return call.Length == 0 ? EsmStep.Nothing
                : s.Complete && (s.InExchange || s.Force) ? new(new[] { 2 }, Log: true)
                : new(new[] { 4 });
        if (call.Length == 0) return new(new[] { 1 });                       // CQ
        if (s.Dupe && !s.WorkDupes && !(s.Force && s.Complete)) return new(new[] { s.B4Key });   // QSO B4
        if (!received)
            return answered && s.InExchange && Same(call, s.AnsweredCall)
                ? new(new[] { s.Missing switch { "loc" => LocKey, "nr" when s.NrKey != 0 => s.NrKey, _ => 8 } })   // ho già risposto e manca un pezzo: LOC?, NR? o AGN
                : new(new[] { 5, 2 }, ToExchange: true);                     // suo nominativo e rapporto
        // nominativo corretto dopo la risposta: si ripete giusto prima del TU
        return answered && !Same(call, s.AnsweredCall) ? new(new[] { 5, 3 }, Log: true) : new(new[] { 3 }, Log: true);
    }

    static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
}

/// <summary>Parole delle macro che fanno qualcosa invece di trasmettere: {LOG} registra il QSO, {WIPE} pulisce, {SPOT} manda lo spot.</summary>
public static class MacroActions
{
    static readonly Regex LogRx = new(@"\s*\{LOG\}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    public static bool HasLog(string? text) => text != null && LogRx.IsMatch(text);
    /// <summary>Testo da trasmettere, senza {LOG} e senza gli spazi che lo separavano.</summary>
    public static string WithoutLog(string text) => LogRx.Replace(text, "");
    /// <summary>Il primo tasto F1–F12 con questa parola, o <paramref name="fallback"/>.</summary>
    public static int KeyWith(string word, int fallback, Func<int, string?> text)
    {
        for (int k = 1; k <= 12; k++) if (text(k)?.Contains(word, StringComparison.OrdinalIgnoreCase) == true) return k;
        return fallback;
    }

    /// <summary>Scambia due tasti rimasti com'erano di serie; se uno dei due è stato cambiato non tocca niente.</summary>
    public static bool SwapIfDefault<T>(IDictionary<string, T> d, string a, string b, Func<T, bool> oldA, Func<T, bool> oldB)
    {
        if (!d.TryGetValue(a, out var x) || !d.TryGetValue(b, out var y) || !oldA(x) || !oldB(y)) return false;
        d[a] = y; d[b] = x; return true;
    }

    /// <summary>Messaggio vocale: accende o spegne {LOG} nel suo testo.</summary>
    public static string SetLog(string? text, bool on) => on ? (HasLog(text) ? text! : ((text ?? "").Trim() + " {LOG}").Trim()) : WithoutLog(text ?? "").Trim();
}
