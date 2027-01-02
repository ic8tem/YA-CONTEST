// YA-CONTEST — GPL-3.0-or-later
// SO2R: impostazioni della seconda radio e controllo che non si pesti i piedi con la prima.
namespace YaContest.Core.So2r;

/// <summary>Come si collega una radio, per il confronto. Porte vuote = non usate.</summary>
public sealed record RadioWiring(string RigType, string RigPort, string RigHost, string PttMethod, string PttPort, string CwKeyer, string CwPort, string FskMode = "afsk", string FskPort = "");

/// <summary>
/// Seconda radio (SO2R). «same» = come la prima: stesso metodo, e stessa porta se la sua è vuota; è il caso delle scatole SO2R, che portano un
/// keyer e un PTT soli alla radio che trasmette. Di serie è spenta e non cambia niente.
/// </summary>
public sealed class SecondRadio
{
    public bool On { get; set; }
    public string RigType { get; set; } = "none";       // none | hamlib | rigctld
    public int HamlibModel { get; set; } = 1;
    public string RigPort { get; set; } = "";
    public int RigBaud { get; set; } = 19200;
    public bool Bridge { get; set; } = true;            // porta condivisa col ponte interno, come la prima
    public string RigctldHost { get; set; } = "127.0.0.1:4533";
    public string PttMethod { get; set; } = "same";     // same | cat | dtr | rts | vox
    public string PttPort { get; set; } = "";
    public string CwKeyer { get; set; } = "same";       // same | none | dtr | rts | cat
    public string CwPort { get; set; } = "";
    public string FskPort { get; set; } = "";           // vuoto = la stessa della prima
    public int AudioOut { get; set; } = -2;             // uscita audio; -2 = la stessa della prima
    public int AudioChannel { get; set; }               // 0 tutt'e due, 1 sinistro, 2 destro

    /// <summary>I collegamenti veri, sciolti i «same».</summary>
    public RadioWiring Wiring(RadioWiring first)
    {
        var ptt = PttMethod == "same" ? first.PttMethod : PttMethod;
        var cw = CwKeyer == "same" ? first.CwKeyer : CwKeyer;
        return new(RigType, RigType == "hamlib" && HamlibModel > 10 ? RigPort : "", RigType == "rigctld" ? RigctldHost : "", ptt,
            ptt is "dtr" or "rts" ? Or(PttPort, PttMethod == "same" ? first.PttPort : RigPort) : "", cw,
            cw is "dtr" or "rts" or "winkeyer" ? Or(CwPort, CwKeyer == "same" ? first.CwPort : RigPort) : "",
            first.FskMode, first.FskMode.StartsWith("fsk", StringComparison.Ordinal) ? Or(FskPort, first.FskPort) : "");
    }

    static string Or(string a, string b) => a.Trim().Length > 0 ? a : b;

    /// <summary>Perché la seconda radio non può partire, o trasmetterebbe insieme alla prima. Vuoto = va bene.</summary>
    /// <param name="box">C'è il commutatore SO2R: PTT, tasto e FSK in comune vanno solo alla radio scelta.</param>
    public List<string> Problems(RadioWiring first, bool box)
    {
        var l = new List<string>();
        var me = Wiring(first);
        bool Same(string a, string b) => a.Trim().Length > 0 && string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        if (first.RigType is "ip-trx-ctrl") l.Add("con la radio remota IP-TRX-CTRL la seconda radio non si può usare");
        if (first.RigType == "none") l.Add("manca il CAT della prima radio");
        if (RigType is not ("hamlib" or "rigctld")) l.Add("manca il CAT della seconda radio");
        if (RigType == "hamlib" && HamlibModel > 10 && RigPort.Trim().Length == 0) l.Add("manca la porta CAT della seconda radio");
        if (Same(me.RigPort, first.RigPort)) l.Add($"le due radio hanno la stessa porta CAT, {RigPort.Trim()}");
        if (Same(me.RigHost, first.RigHost)) l.Add($"le due radio hanno lo stesso rigctld, {RigctldHost.Trim()}");
        foreach (var a in Lines(me))
            foreach (var b in Lines(first).Where(b => b.Line == a.Line && Same(a.Port, b.Port)))
                if (a.Use != b.Use) l.Add($"la linea {a.Line} di {a.Port.Trim()} serve già per {b.Use} della prima radio, non può fare anche {a.Use} della seconda");
                else if (!box) l.Add($"{a.Use} delle due radio è sulla stessa linea, {a.Line} di {a.Port.Trim()}: serve il commutatore SO2R");
        if (!box && me.CwKeyer == "winkeyer" && Same(me.CwPort, first.CwPort)) l.Add($"il WinKeyer su {me.CwPort.Trim()} è uno solo per due radio: serve il commutatore SO2R");
        if (!box && me.FskMode == "fsk-uart" && Same(me.FskPort, first.FskPort)) l.Add($"l'FSK delle due radio esce dalla stessa porta, {me.FskPort.Trim()}: serve il commutatore SO2R");
        return l;
    }

    static IEnumerable<(string Port, string Line, string Use)> Lines(RadioWiring w)
    {
        if (w.PttMethod is "dtr" or "rts") yield return (w.PttPort, w.PttMethod.ToUpperInvariant(), "il PTT");
        if (w.CwKeyer is "dtr" or "rts") yield return (w.CwPort, w.CwKeyer.ToUpperInvariant(), "il CW");
        if (w.FskMode is "fsk-dtr" or "fsk-rts") yield return (w.FskPort, w.FskMode[4..].ToUpperInvariant(), "l'FSK");
    }
}
