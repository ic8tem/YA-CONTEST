// YA-CONTEST — GPL-3.0-or-later
// Stazioni degli spot per la mappa VHF: cluster e chat ON4KST (chi ci ha scritto una frequenza: le altre il modulo VHF non le manda),
// sulla banda in uso e coi filtri della band map. Si fa a pezzi di pochi millisecondi, mai mentre la mappa non si vede.
using System.Diagnostics;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly Dictionary<string, (string Loc, DateTime At)> _mapLoc = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, SpotItem> _mapSpots = new(StringComparer.OrdinalIgnoreCase);
    string _mapBand = "";

    /// <summary>Ogni secondo: linea grigia al minuto nuovo; stazioni ogni 5 secondi, o subito se cambia la banda o resta da fare.</summary>
    void MapTick()
    {
        var map = _w.Map;
        if (!map.OnScreen) return;
        map.SunTick(DateTime.UtcNow);
        if (!map.WantsStations) return;
        var band = _w.CurrentBand;
        if (_ticks % 5 == 0 || band != _mapBand || map.StationsStale) { _mapBand = band; FillMapStations(band); }
    }

    void FillMapStations(string band)
    {
        var now = DateTime.UtcNow; var sw = Stopwatch.StartNew();
        var visible = SpotVisibility(); var state = Looks();
        bool more = false;

        bool Fits(SpotItem s)
        {
            if (s.IsBeacon || s.FreqKHz < 50000 || Band.FromKHz(s.FreqKHz)?.Name != band || !SpotFresh(s, now) || !SpotAllowed(s)) return false;
            bool known = _spotStatus.TryLast(s, state, now, out var v, out var fresh);
            if (!fresh && sw.ElapsedMilliseconds < 8) { v.Status = SpotStatus(s, out _, out v.Points); known = true; }
            else if (!fresh) more = true;   // per ora l'ultimo stato noto
            return known && v.Status is not ("doppio" or BandGaps.NotWorkable) && visible(s, v.Status, v.Points);   // i doppi hanno già il pallino del QSO
        }

        string Known(string call, bool strict)
        {
            if (NoDb || call.Length < 3) return "";
            var key = strict ? call : call + "|";
            bool had = _mapLoc.TryGetValue(key, out var c);
            if (had && now - c.At < TimeSpan.FromMinutes(5)) return c.Loc;
            if (sw.ElapsedMilliseconds >= 16) { more = true; return had ? c.Loc : ""; }
            LocatorResult? db = null;
            if (strict) try { lock (_locLock) db = _locators.Lookup(call); } catch { }
            var loc = MapStations.CertainLocator(null, null, null, KnownLocator(call), db);
            if (_mapLoc.Count > 4000) _mapLoc.Clear();
            _mapLoc[key] = (loc, now);
            return loc;
        }

        var all = new List<(MapStation St, SpotItem Spot)>();
        void Add(SpotItem s, string chatLoc, bool chat)
        {
            if (!Fits(s)) return;
            // in chat vale il locatore dell'elenco utenti: quello scritto in un messaggio può essere di chi lo riceve
            var said = chat ? "" : s.Comment;
            bool written = SpotDistance.DxLocator(said).Length > 0;
            var loc = MapStations.CertainLocator(chatLoc, said, written ? Known(s.Spotter.TrimEnd('-', '#').Split('-')[0], false) : null);
            if (loc.Length == 0) loc = Known(s.Call, true);
            if (loc.Length > 0) all.Add((new MapStation(s.Call, loc, chat, s.FreqKHz, s.Time), s));
        }
        foreach (var s in _w.SpotsPanel.Spots.OrderByDescending(x => x.Time)) Add(s, "", false);
        foreach (var k in KstSpots) Add(KstSpotItem(k), k.Locator, true);

        var picked = MapStations.Pick(all.Select(x => x.St));
        _mapSpots.Clear();
        foreach (var st in picked) _mapSpots[st.Call] = all.First(x => ReferenceEquals(x.St, st)).Spot;
        _w.Map.SetStations(picked, more);
    }

    /// <summary>Clic su una stazione della mappa: mai sopra quello che è già scritto nella riga, mai un cambio di frequenza in trasmissione.</summary>
    public void MapStationClicked(string call)
    {
        if (!_mapSpots.TryGetValue(call, out var s) || _w.PaperBlocks()) return;
        switch (MapStations.Click(_w.LineWritten, Transmitting || RadioOnAir))
        {
            case MapClick.Refused: _w.Toast($"{call} non va nel campo: nella riga c'è già scritto qualcosa. Finisci il QSO o cancella la riga (Alt+W)"); break;
            case MapClick.CallOnly:
                _w.PutText(s.Call, spot: true);
                _w.Toast($"{s.Call} nel campo. In trasmissione la frequenza non cambia: la stazione è su {s.FreqKHz:0.0} kHz");
                break;
            default: GoToSpot(s); break;
        }
    }
}
