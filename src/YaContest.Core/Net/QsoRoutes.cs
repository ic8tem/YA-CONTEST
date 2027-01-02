// YA-CONTEST — GPL-3.0-or-later
// Vie d'invio dei QSO via UDP verso altri programmi, quante se ne vogliono, ognuna con formato e porta propri:
//   n1mm  → XML contactinfo/contactreplace/contactdelete di N1MM (HamConnect di HamAward sulla 12060, programmi di
//           statistica e mappe);
//   wsjtx → messaggio "Logged ADIF" (tipo 12) del protocollo WSJT-X, come lo manda WSJT-X ai log di stazione
//           (Log4OM, Swisslog, ecc. in ascolto sulla 2237 o su un'altra porta);
//   adif  → testo ADIF di un solo QSO (log che accettano l'ADIF in UDP, es. "ADIF message" di Log4OM).
// Le correzioni e le cancellazioni si propagano solo nel formato N1MM (gli altri non le prevedono).
using System.Net;
using System.Net.Sockets;
using System.Text;
using YaContest.Core.Export;
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Net;

public sealed class QsoRoute
{
    public string Name { get; set; } = "";
    public bool Enabled { get; set; }
    /// <summary>n1mm | wsjtx | adif</summary>
    public string Format { get; set; } = "n1mm";
    /// <summary>host:porta (es. 127.0.0.1:12060); più destinazioni separate da spazio o punto e virgola.</summary>
    public string Target { get; set; } = "127.0.0.1:12060";
    /// <summary>Nominativo da mandare al posto del proprio (es. stazione speciale di un Award su HamAward); vuoto = il proprio.</summary>
    public string StationCall { get; set; } = "";

    public static List<QsoRoute> Defaults(bool n1mmOn, string n1mmTarget) => new()
    {
        new() { Name = "HamConnect (HamAward) / N1MM", Enabled = n1mmOn, Format = "n1mm", Target = n1mmTarget.Length > 0 ? n1mmTarget : "127.0.0.1:12060" },
        new() { Name = "Log di stazione (WSJT-X ADIF)", Enabled = false, Format = "wsjtx", Target = "127.0.0.1:2237" },
    };
}

public sealed class QsoRouter : IDisposable
{
    readonly UdpClient _udp = new();
    readonly List<(QsoRoute Route, List<IPEndPoint> Eps)> _routes = new();
    public const string ClientId = "YA-CONTEST";

    public QsoRouter(IEnumerable<QsoRoute> routes)
    {
        _udp.EnableBroadcast = true;
        foreach (var r in routes.Where(r => r.Enabled))
        {
            var eps = ParseTargets(r.Target, r.Format == "wsjtx" ? 2237 : 12060);
            if (eps.Count > 0) _routes.Add((r, eps));
        }
    }

    public int Count => _routes.Count;

    public static List<IPEndPoint> ParseTargets(string spec, int defPort)
    {
        var l = new List<IPEndPoint>();
        foreach (var t in (spec ?? "").Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var i = t.LastIndexOf(':');
            var host = i > 0 ? t[..i] : t;
            int port = i > 0 && int.TryParse(t[(i + 1)..], out var p) && p is > 0 and < 65536 ? p : defPort;
            if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) host = "127.0.0.1";
            if (IPAddress.TryParse(host, out var ip)) l.Add(new IPEndPoint(ip, port));
        }
        return l;
    }

    /// <summary>Pacchetti da mandare per un QSO nuovo su una via (per i test e per l'invio).</summary>
    public static byte[] Build(QsoRoute r, Qso q, StationInfo me, string contestName, AdifOptions adif)
    {
        var call = r.StationCall.Trim().Length > 0 ? r.StationCall.Trim().ToUpperInvariant() : me.Call;
        switch (r.Format)
        {
            case "wsjtx":
                return WsjtxCodec.Encode(new WsjtxLoggedAdif(ClientId, AdifFor(q, me, call, adif)));
            case "adif":
                return Encoding.UTF8.GetBytes(AdifFor(q, me, call, adif));
            default:
                return Encoding.UTF8.GetBytes(new N1mmBroadcaster().BuildContactInfo(N1mmContact.FromQso(q, call, contestName)));
        }
    }

    /// <summary>ADIF di un solo QSO, col nominativo di stazione scelto per la via.</summary>
    static string AdifFor(Qso q, StationInfo me, string stationCall, AdifOptions o)
    {
        var st = me;
        if (!stationCall.Equals(me.Call, StringComparison.OrdinalIgnoreCase))
        {
            st = me.Copy();
            st.Call = stationCall;
        }
        return AdifWriter.Write(st, o, new[] { q });
    }

    /// <summary>In un gruppo una via col nominativo di un altro non manda il QSO: uscirebbe sotto chi non l'ha fatto.</summary>
    static bool Foreign(QsoRoute r, StationInfo me) => r.StationCall.Trim().Length > 0 && !r.StationCall.Trim().Equals(me.Call, StringComparison.OrdinalIgnoreCase);
    /// <summary>Le vie che in un gruppo non mandano i QSO di <paramref name="me"/>.</summary>
    public IEnumerable<QsoRoute> NotFor(StationInfo me) => _routes.Select(x => x.Route).Where(r => Foreign(r, me));

    void SendTo(List<IPEndPoint> eps, byte[] b)
    {
        if (PracticeLog.Active) return;
        foreach (var ep in eps) { try { _udp.Send(b, b.Length, ep); } catch { } }
    }

    /// <param name="me">La stazione di chi ha fatto il QSO.</param>
    /// <param name="group">Log di un gruppo: il nominativo della via non prende il posto di quello di chi ha fatto il QSO.</param>
    public void Logged(Qso q, StationInfo me, string contestName, AdifOptions adif, bool group = false)
    {
        if (q.IsDupe) return;
        foreach (var (r, eps) in _routes.Where(x => !group || !Foreign(x.Route, me))) SendTo(eps, Build(r, q, me, contestName, adif));
    }

    /// <summary>QSO corretto: solo le vie N1MM (contactreplace, preceduto dal delete come fa N1MM).</summary>
    public void Updated(Qso q, StationInfo me, string contestName, bool group = false)
    {
        foreach (var (r, eps) in _routes.Where(x => x.Route.Format == "n1mm" ))
        {
            var c = N1mmContact.FromQso(q, r.StationCall.Trim().Length > 0 ? r.StationCall.Trim().ToUpperInvariant() : me.Call, contestName);
            var n = new N1mmBroadcaster();
            SendTo(eps, Encoding.UTF8.GetBytes(n.BuildContactDelete(c)));
            if (group && Foreign(r, me)) continue;   // passato a un altro operatore: lì non ci deve più essere
            SendTo(eps, Encoding.UTF8.GetBytes(n.BuildContactReplace(c)));
        }
    }

    /// <summary>QSO cancellato: solo le vie N1MM.</summary>
    public void Deleted(Qso q, StationInfo me, string contestName)
    {
        foreach (var (r, eps) in _routes.Where(x => x.Route.Format == "n1mm"))
        {
            var c = N1mmContact.FromQso(q, r.StationCall.Trim().Length > 0 ? r.StationCall.Trim().ToUpperInvariant() : me.Call, contestName);
            SendTo(eps, Encoding.UTF8.GetBytes(new N1mmBroadcaster().BuildContactDelete(c)));
        }
    }

    public void Dispose() => _udp.Dispose();
}
