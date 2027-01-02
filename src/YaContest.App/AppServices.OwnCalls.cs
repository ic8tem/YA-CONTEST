// YA-CONTEST — GPL-3.0-or-later
// Log di un gruppo (IAC): fuori dal programma ogni QSO esce solo col nominativo di chi l'ha fatto. Dove il servizio tiene un
// nominativo solo (Club Log, la chiave di un logbook QRZ) partono solo i suoi, e si dice quanti ne restano fuori.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Il nominativo del log su Club Log: quello delle impostazioni, altrimenti la stazione (in un gruppo il titolare).</summary>
    string ClubLogCall(ContestSession? s) => (_s.ClubLogCallsign.Length > 0 ? _s.ClubLogCallsign : s?.Engine.Group?.Owner ?? _s.Station.Call).ToUpperInvariant();

    /// <summary>La stazione di chi ha fatto il QSO.</summary>
    StationInfo StationFor(ContestSession s, Qso q) => s.Engine.Group == null ? _s.Station : StationOf(s, s.Engine.OperatorOf(q));

    /// <summary>Una via col nominativo di un altro non manda il QSO: in un gruppo, e se quel nominativo è di un'altra stazione di questo PC.</summary>
    bool OnlyMine(ContestSession s, StationInfo me) => s.Engine.Group != null || _s.ManyStations && _router?.NotFor(me).Any(v => _s.Stations.Match(v.StationCall) != null && !StationBook.Same(v.StationCall, me.Call)) == true;

    /// <summary>Nominativi corretti qui (vecchio → nuovo), da mandare alle altre postazioni prima dei QSO cambiati. Dopo il collegamento riparte: si aspetta che sia partito.</summary>
    public void SendCorrection(ContestSession s, IReadOnlyDictionary<string, string> to)
    {
        var l = to.Where(x => x.Key != "?" && !x.Key.Equals(x.Value, StringComparison.OrdinalIgnoreCase)).ToDictionary(x => x.Key, x => x.Value);   // «?» è una persona diversa su ogni PC
        if (l.Count > 0 && s.OwnCalls != null) Safe(() => _link?.PublishCalls(l).Wait(1000));
    }

    /// <summary>Corretto qui seguendo un'altra postazione: lei manda i QSO che conosce, da qui partono solo quelli fatti qui, che può non avere ancora.</summary>
    public void OnCorrectedElsewhere(Qso q)
    {
        if (_link?.Log is { } log && log.GidOf(q.Id) is { } g && log.Get(g)?.Origin == log.Station) OnQsoUpdated(q);
    }

    /// <summary>Il titolare ha cambiato nominativo a log aperto: lo si dice a chi si collega.</summary>
    public void OwnerChanged(string call) { if (_link is { } l) l.Options.LogCall = call; }

    readonly HashSet<string> _leftOut = new();
    readonly List<(string Service, string Op, string Of)> _leftNow = new();
    /// <summary>I QSO di questo operatore non partono per quel servizio: detto una volta per log e per operatore.</summary>
    void LeftOut(string service, string op, string of) { if (_leftOut.Add($"{_w.Session?.FilePath}|{service}|{op}")) _leftNow.Add((service, op, of)); }
    /// <summary>Un avviso solo per il QSO appena registrato, anche se i servizi sono più d'uno.</summary>
    void SayLeftOut()
    {
        if (_leftNow.Count == 0) return;
        _w.Toast(string.Join(" ", _leftNow.GroupBy(x => (x.Op, x.Of)).Select(g => CallShare.Live(string.Join(" e ", g.Select(x => x.Service)), g.Key.Op, g.Key.Of))));
        _leftNow.Clear();
    }

    /// <summary>Mette il QSO in coda per un servizio con un nominativo solo, se l'ha fatto lui. La stazione si fissa adesso: all'invio
    /// può già operare un altro, o essere aperto un altro log. Log = il nominativo del log sul servizio, null = quello del collegamento.</summary>
    void EnqueueFor(SendQueue<(Qso Q, StationInfo Me, string? Log)> queue, ContestSession s, Qso q, string service, string of)
    {
        if (s.Engine.Group == null)
        {
            // un conto di un altro nominativo non riceve niente, neanche con una stazione sola
            if (StationBook.Mine(of, _s.Station.Call)) queue.Enqueue((q, _s.Station.Copy(), null)); else LeftOut(service, _s.Station.Call, of);
            return;
        }
        var op = s.Engine.OperatorOf(q);
        if (op.Equals(of, StringComparison.OrdinalIgnoreCase)) queue.Enqueue((q, StationOf(s, op), of));
        else LeftOut(service, op, of);
    }
}
