// YA-CONTEST — GPL-3.0-or-later
// La pagina «Collegamenti a internet» del programma principale legge le scelte del modulo VHF: nomi, valori di serie e pagine devono essere i suoi.
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Vhf.Tests;

public class InternetLinksVhfTests
{
    [Fact]
    public void Nomi_valori_di_serie_e_pagine_sono_quelli_del_modulo()
    {
        var s = new VhfSettings(); var none = new VhfInternet();
        foreach (var l in InternetLinks.All.Where(l => l.Group == LinkGroup.Vhf))
        {
            if (l.Key.Length > 0) Assert.Equal(Assert.IsType<bool>(typeof(VhfSettings).GetProperty(l.Key)?.GetValue(s)), none.On(l.Key));
            foreach (var n in l.Needs ?? Array.Empty<string>()) Assert.Equal("", typeof(VhfSettings).GetProperty(n)?.GetValue(s));
            Assert.StartsWith("VHF:", l.Open); Assert.True(Enum.TryParse<VhfGuidePage>(l.Open[4..], out _), l.Open);
        }
    }
}
