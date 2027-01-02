// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore: le stazioni viste in casa (segnate nella band map, sentite dagli skimmer) e i paesi corretti a mano passano fra le postazioni.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed partial class AppServices
{
    // ------------------------------------------------------------------ stazioni viste in casa
    readonly HomeSpotBox _homeBox = new();

    /// <summary>
    /// Una stazione segnata o sentita SU QUESTO PC, da dire alle altre postazioni. La chiamano solo il segno «non chiamata» e gli skimmer di qui:
    /// gli spot del cluster, della chat e delle altre postazioni non passano mai da qui, e da qui al cluster non va niente.
    /// </summary>
    void ShareSpot(string call, double khz, string mode, bool heard, string comment = "")
    {
        if (!_s.NetSpots || _link == null || heard && comment.Contains('?')) return;   // nominativo da verificare: prima si decide qui
        _homeBox.Offer(new HomeSpot { Call = call.ToUpperInvariant(), FreqKHz = khz, Mode = mode, Heard = heard, Comment = comment.Length > 80 ? comment[..80] : comment }, DateTime.UtcNow);
    }

    /// <summary>Una volta al secondo.</summary>
    void HomeTick(PeerLink l)
    {
        if (!_s.NetSpots) { _homeBox.Clear(); _w.SpotsPanel.Remove(x => x.IsFromNet); return; }
        if (_homeBox.Waiting > 0 && l.SpotsWanted && _homeBox.Take(DateTime.UtcNow) is { Count: > 0 } go) l.PublishSpots(go);
    }

    void HomeSpotsIn(IReadOnlyList<HomeSpot> spots)
    {
        if (!_s.NetSpots) return;
        var def = _w.Session?.Def; var now = DateTime.UtcNow;
        foreach (var s in spots)
        {
            if (Band.FromKHz(s.FreqKHz) is not { } band || def is { Bands.Count: > 0 } && !def.Bands.Contains(band.Name)) continue;
            if (s.Call.Equals(MyCall, StringComparison.OrdinalIgnoreCase) || DropFt8 && Ft8Spots.Is(s.FreqKHz, s.Mode, s.Comment)) continue;
            var item = new SpotItem(s.FreqKHz, s.Call, s.By, s.Comment, now.AddSeconds(-s.Age), s.Mode, s.Heard ? SpotItem.NetSkimmer : SpotItem.Net);
            if (s.Heard)
            {
                NoteAssistance("lo skimmer di un'altra postazione");
                if (!SkimmerShown(s.FreqKHz, !item.HeardInQso, false)) continue;
            }
            if (HomeSpots.AlreadyHere(_w.SpotsPanel.Spots.Where(x => x.Call == s.Call).Select(x => new SpotHere(x.Call, x.FreqKHz, x.Time, !x.IsFromNet && x.Source != LeftMark)), s, now)) continue;
            // la stessa stazione sentita dalla stessa postazione altrove nella banda: vale l'ultima
            _w.SpotsPanel.Remove(x => x.IsFromNet && x.Call == s.Call && x.Spotter == s.By && x.Mode == s.Mode && Band.FromKHz(x.FreqKHz)?.Name == band.Name);
            _w.SpotsPanel.Add(item);
        }
    }

    // ------------------------------------------------------------------ paesi corretti a mano
    readonly CountryNews _countryNews = new();

    /// <summary>Come questa postazione si chiama in rete.</summary>
    string NetName => (_s.MultiOpStation.Length > 0 ? _s.MultiOpStation : Environment.MachineName).ToUpperInvariant();

    /// <summary>Prima di link.Start(): le eccezioni che questo operatore aveva già entrano nel log condiviso, o i punti degli altri non tornerebbero.</summary>
    void StartHome(PeerLink link, ContestSession s)
    {
        _homeBox.Clear(); _countryNews.Clear();
        link.Log.Countries = s.Countries;
        link.SpotsReceived += l => Ui(() => { if (_link == link) HomeSpotsIn(l); });
        link.CountriesChanged += ch => Ui(() =>
        {
            // se intanto si è aperto un altro log, queste sono già nell'elenco di quello di prima: le riporta la rete quando si riapre
            if (_link != link || !ReferenceEquals(_w.Session, s)) return;
            if (_countryNews.Add(ch, _w.Cty, link.Station, DateTime.UtcNow) && !_s.NetCountryNotice) _countryNews.Clear();
            CountriesApply(s);
            UpdateNetBar();
        });
        if (s.Countries.Seed(_w.Cty?.Exceptions?.All ?? Array.Empty<CallException>(), link.Station).Count > 0) CountriesApply(s);
    }

    void CountriesApply(ContestSession s)
    {
        try { s.SaveCountries(); }
        catch (Exception ex) { Diagnostics.Write("Paesi corretti", ex); _w.Toast("Paesi corretti non ancora scritti nel log: " + ErrorText.Of(ex) + ". Riprovo col prossimo QSO"); }
        _w.CountriesRescored();
    }

    /// <summary>
    /// L'operatore di qui ha detto di che paese è un nominativo (null = di nuovo come in cty.dat). In un log del multi-operatore vale per tutti; negli altri non
    /// c'è niente da fare. Vero se è andato anche alle altre postazioni, o ci andrà al prossimo collegamento.
    /// </summary>
    public bool CountryCorrected(string call, CallException? to)
    {
        if (_w.Session is not { ReadOnly: false } s || _link == null && s.Countries.Count == 0) return false;
        var r = to == null ? s.Countries.Remove(call, NetName, DateTime.UtcNow) : s.Countries.Set(to, NetName, DateTime.UtcNow);
        _countryNews.Add(new[] { new CountryChange(null, r) }, _w.Cty, r.By, DateTime.UtcNow);   // decisa qui: se c'era un avviso su questo nominativo, non vale più
        _link?.PublishCountries(new[] { r });
        try { s.SaveCountries(); } catch (Exception ex) { Diagnostics.Write("Paesi corretti", ex); }   // resta in memoria e si riprova col prossimo QSO
        return _link != null;
    }

    /// <summary>«La postazione RUN2 ha messo TM5X in Corsica»; falso = niente da dire.</summary>
    bool CountryBar()
    {
        if (!_countryNews.Waiting(DateTime.UtcNow)) return false;
        bool many = _countryNews.Items.Count > 1;
        _w.ShowNetBar(_countryNews.Text(_w.Cty), ("Va bene", () => { _countryNews.Clear(); UpdateNetBar(); }),
            ("Vedi", many ? () => _w.ShowCountryNews(_countryNews.Lines(_w.Cty)) : null),
            (many ? "Annulla tutti" : "Annulla", UndoCountries));
        return true;
    }

    void UndoCountries()
    {
        if (_link is not { } l || _w.Session is not { } s) return;
        var back = _countryNews.Undo(s.Countries, l.Station, DateTime.UtcNow);
        l.PublishCountries(back);
        if (back.Count > 0) { CountriesApply(s); _w.Toast("Annullato, anche sulle altre postazioni: " + string.Join(", ", back.Select(r => r.Call))); }
        UpdateNetBar();
    }
}
