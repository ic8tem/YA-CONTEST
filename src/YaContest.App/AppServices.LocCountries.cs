// YA-CONTEST — GPL-3.0-or-later
// Paesi delle stazioni note in ogni quadrato, per l'avviso «JN41: qui non si conoscono stazioni DL».
using YaContest.Core.Data;

namespace YaContest.App;

public sealed partial class AppServices
{
    LocatorCountries? _locCountries;
    Task? _locCountriesTask;

    /// <summary>Si prepara in sottofondo la prima volta che serve (circa un secondo); null finché non è pronta o se l'avviso è spento.</summary>
    public LocatorCountries? LocCountries
    {
        get
        {
            if (!_s.LocatorCountryWarn || _w.Cty is not { } cty) return null;
            _locCountriesTask ??= Task.Run(() =>
            {
                try { _locCountries = new LocatorCountries(_locators, cty, _locLock); }
                catch (Exception ex) { Diagnostics.Write("Paesi dei quadrati", ex); }
            });
            return _locCountries;
        }
    }

    /// <summary>Banche dati ricaricate: si rifà alla prossima richiesta.</summary>
    void ResetLocCountries() { _locCountries = null; _locCountriesTask = null; }
}
