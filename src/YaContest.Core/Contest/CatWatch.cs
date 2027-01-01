// YA-CONTEST — GPL-3.0-or-later
// CAT caduto in gara: la frequenza sullo schermo è l'ultima letta e la radio può essere altrove. Qui si decide quando dirlo,
// quando chiedere la banda e quali QSO sono da rivedere. Senza una radio configurata non si usa.
using System.Text.Json;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class CatWatch
{
    /// <summary>Radio mai collegata da quando il programma è partito: si aspetta questo tempo prima di darla per persa.</summary>
    public static readonly TimeSpan StartWait = TimeSpan.FromSeconds(20);
    /// <summary>Interruzione più corta di così: il QSO che finisce adesso era già cominciato sulla frequenza letta, niente domanda.</summary>
    public static readonly TimeSpan Blip = TimeSpan.FromSeconds(5);

    DateTime _since;
    bool _ever, _confirmed;

    public CatWatch(DateTime nowUtc) => _since = nowUtc;

    public bool Connected { get; private set; }

    /// <summary>Stato del collegamento; vero se il CAT è appena tornato dopo essere caduto (lo schermo va riallineato).</summary>
    public bool Update(bool connected, DateTime nowUtc)
    {
        if (connected == Connected) return false;
        bool back = connected && _ever;
        Connected = connected; _confirmed = false;
        if (connected) _ever = true; else _since = nowUtc;
        return back;
    }

    public bool Lost(DateTime nowUtc) => !Connected && (_ever || nowUtc - _since > StartWait);
    /// <summary>Il QSO registrato adesso è da rivedere.</summary>
    public bool Doubtful(DateTime nowUtc) => Lost(nowUtc) && nowUtc - _since > Blip;
    /// <summary>Primo QSO senza CAT: si chiede su che banda si è. Dopo la risposta non si chiede più finché il CAT non torna.</summary>
    public bool Ask(DateTime nowUtc) => Doubtful(nowUtc) && !_confirmed;
    /// <summary>Banda e modo detti dall'operatore: risposta alla domanda, o un comando di banda, frequenza o modo a CAT perso.</summary>
    public void Confirm() { if (!Connected) _confirmed = true; }

    /// <summary>
    /// Copia del QSO sulla banda e nel modo giusti. Il progressivo resta quello trasmesso; cambiando fra fonia e CW il rapporto di
    /// serie (59 o 599) segue il modo, uno scritto a mano resta.
    /// </summary>
    public static Qso Move(Qso q, string band, double khz, Mode mode, ScoringEngine engine)
    {
        var n = JsonSerializer.Deserialize<Qso>(JsonSerializer.Serialize(q))!;
        n.Band = band; n.FreqKHz = khz; n.Mode = mode;
        static string Rst(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
        string was = Rst(q.Mode), now = Rst(mode);
        if (was == now) return n;
        string Fix(string x) => x == was ? now : x;
        n.SentRst = Fix(n.SentRst); n.RcvdRst = Fix(n.RcvdRst);
        var sent = n.SentExch.Split(' '); sent[0] = Fix(sent[0]); n.SentExch = string.Join(" ", sent);
        var f = engine.FieldsFor(n.Call, n.RcvdExch);
        for (int i = 0; i < f.Count && i < n.RcvdExch.Length; i++) if (f[i].Kind == "rst") n.RcvdExch[i] = Fix(n.RcvdExch[i]);
        return n;
    }
}
