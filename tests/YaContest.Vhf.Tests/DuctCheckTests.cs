// YA-CONTEST — GPL-3.0-or-later
// Verifica dei condotti: giudizio, altezza dell'antenna, bande, ore e dati mancanti.
using Xunit;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tests;

public class DuctCheckTests
{
    static readonly GeoPoint Me = new(41, 14);
    static readonly DateTime T = new(2027, 1, 3, 9, 0, 0, DateTimeKind.Utc);
    static CellDuct D(float b, float t, float lambda = 5, float deficit = 20, bool surface = false, bool weak = false) => new(b, t, lambda, deficit, surface, weak);
    static DuctCell C(params CellDuct[] d) => new(50, d);

    /// <summary>Verso est per 500 km; la cella dipende dai chilometri dalla stazione.</summary>
    static DuctNow East(Func<double, DuctCell?> at, double antenna = 200, double mhz = 144.3, double km = 500) =>
        DuctCheck.Path((la, lo) => at(Geo.Km(Me, new GeoPoint(la, lo))), Me, 90, km, mhz, antenna, 10, T);

    static void Is(DuctVerdict v, DuctReason r, DuctNow x) => Assert.Equal((v, r), (x.Verdict, x.Reason));

    [Fact]
    public void Probabile_con_condotto_unito_e_antenna_dentro()
    {
        var x = East(_ => C(D(0, 300)));
        Is(DuctVerdict.Likely, DuctReason.None, x);
        Assert.Equal((0.0, 300.0, 0.0), (x.Base, x.Top, x.Gap));
        Assert.Equal(500, x.ReachKm, 6);
        // il condotto che sale piano da una cella all'altra è sempre lo stesso
        Is(DuctVerdict.Likely, DuctReason.None, East(km => C(D((float)km / 5, 300 + (float)km / 5)), 150));
    }

    [Fact]
    public void Senza_dati_non_si_inventa_niente()
    {
        Is(DuctVerdict.NoData, DuctReason.NoProfiles, East(_ => null));
        Is(DuctVerdict.NoData, DuctReason.NoProfiles, East(km => km < 1 ? null : C(D(0, 300))));          // manca proprio la stazione
        Is(DuctVerdict.NoData, DuctReason.NoProfiles, East(km => km > 300 ? null : C(D(0, 300))));        // manca un terzo della tratta
        Is(DuctVerdict.Likely, DuctReason.None, East(km => km is > 190 and < 210 ? null : C(D(0, 300)))); // un punto solo in mezzo
        Is(DuctVerdict.No, DuctReason.NoDuct, East(_ => C()));                                            // dati buoni, nessun condotto
    }

    [Fact]
    public void Antenna_sotto_e_sopra_il_condotto()
    {
        Assert.Equal(170, DuctCheck.CriticalGap(20), 9);
        // base a 400 m, deficit 20: dal basso si entra fino a 170 m sotto
        Is(DuctVerdict.Likely, DuctReason.None, East(_ => C(D(150, 400)), 50));
        var near = East(km => C(D(400, 600), D(0, 100)), 200);
        Is(DuctVerdict.Possible, DuctReason.AntennaOut, East(_ => new DuctCell(300, new[] { D(400, 600) }), 200));
        Is(DuctVerdict.No, DuctReason.TooHigh, East(_ => C(D(1500, 1700)), 200));
        var over = East(_ => C(D(0, 100)), 260);
        Assert.Equal(-160, over.Gap, 6);                                         // antenna sopra di 160 m: entra ancora
        Is(DuctVerdict.Likely, DuctReason.None, over);
        Is(DuctVerdict.Possible, DuctReason.AntennaOut, East(_ => C(D(0, 100)), 400));
        Is(DuctVerdict.No, DuctReason.TooHigh, East(_ => C(D(0, 100)), 900));
        // il corrispondente a 60 m sul mare non arriva a un condotto a 400 m
        Is(DuctVerdict.Possible, DuctReason.FarOut, East(_ => C(D(400, 600)), 450));
        // quota dell'antenna ignota: suolo del modello più 10 m
        Assert.Equal(40, East(_ => C(D(100, 300)), double.NaN).Gap, 6);
        Assert.Equal(DuctVerdict.Likely, near.Verdict);                          // fra due condotti vale quello raggiungibile
        Assert.Equal(100, near.Top);
    }

    [Fact]
    public void Tratta_coperta_in_parte()
    {
        var part = East(km => C(km < 280 ? new[] { D(0, 300) } : Array.Empty<CellDuct>()));
        Is(DuctVerdict.Possible, DuctReason.Partial, part);
        Assert.InRange(part.ReachKm, 200, 280);
        Is(DuctVerdict.No, DuctReason.TooShort, East(km => C(km < 120 ? new[] { D(0, 300) } : Array.Empty<CellDuct>())));
        Is(DuctVerdict.No, DuctReason.TooShort, East(km => C(km > 300 ? new[] { D(0, 300) } : Array.Empty<CellDuct>())));   // solo lontano
        // due condotti a quote diverse non fanno un condotto solo
        Is(DuctVerdict.Possible, DuctReason.Partial, East(km => C(km < 280 ? D(0, 300) : D(1500, 1700))));
    }

    [Fact]
    public void Banda_rimescolamento_e_strati_sottili()
    {
        var thin = C(D(0, 100, lambda: 0.8f));                                   // tiene 432 e 1296, a 144 niente nemmeno «morbido»
        Is(DuctVerdict.Likely, DuctReason.None, East(_ => thin, 50, 432.2));
        Is(DuctVerdict.Possible, DuctReason.ThinForBand, East(_ => thin, 50));   // 0,8 m su 2,08: fra un terzo e uno
        Is(DuctVerdict.No, DuctReason.ThinForBand, East(_ => C(D(0, 100, lambda: 0.5f)), 50));
        Is(DuctVerdict.No, DuctReason.ThinForBand, East(_ => C(D(0, 39)), 20));  // meno di 40 m
        Is(DuctVerdict.Possible, DuctReason.Weak, East(_ => C(D(0, 300, surface: true, weak: true))));
        // senza climatologia P.453 gli strati stimati fra due livelli possono essere gonfiati: mai «probabile»
        Is(DuctVerdict.Possible, DuctReason.NoClimate, East(_ => C(D(0, 300) with { Guess = true })));
        Assert.Equal(0, DuctCheck.Mhz("20"));
        Assert.Equal(144.3, DuctCheck.Mhz("2"));
    }

    [Fact]
    public void Zona_della_stazione()
    {
        DuctNow Z(Func<double, double, DuctCell?> f, double ant = 100) => DuctCheck.Zone(f, Me, 1, 144.3, ant, 10, T);
        Is(DuctVerdict.Likely, DuctReason.None, Z((_, _) => C(D(0, 300))));
        Is(DuctVerdict.No, DuctReason.NoDuct, Z((_, _) => C()));
        Is(DuctVerdict.NoData, DuctReason.NoProfiles, Z((_, _) => null));
        Is(DuctVerdict.NoData, DuctReason.NoProfiles, Z((la, lo) => la == 41 ? C(D(0, 300)) : null));      // troppo poche celle intorno
        Is(DuctVerdict.Possible, DuctReason.Partial, Z((la, lo) => la == 41 && lo == 14 ? C(D(0, 300)) : C()));
        Is(DuctVerdict.No, DuctReason.TooHigh, Z((_, _) => C(D(1500, 1700))));
    }

    [Fact]
    public void Ore_in_cui_vale()
    {
        DuctNow N(int h, DuctVerdict v, double reach = 0) => new(T.AddHours(h), v, DuctReason.None, 0, 0, 0, reach);
        var p = DuctCheck.Period(new[] { N(0, DuctVerdict.No), N(3, DuctVerdict.Possible), N(6, DuctVerdict.Likely, 300), N(9, DuctVerdict.Likely, 500), N(12, DuctVerdict.NoData), N(15, DuctVerdict.Likely) });
        Assert.Equal((DuctVerdict.Likely, T.AddHours(6), T.AddHours(9), T.AddHours(9)), (p.Best.Verdict, p.From, p.To, p.Best.Utc));
        Assert.True(p.Includes(T.AddHours(10.5)));
        Assert.False(p.Includes(T.AddHours(4)));
        // «no» con pochi dati non si dice
        Assert.Equal(DuctVerdict.NoData, DuctCheck.Period(new[] { N(0, DuctVerdict.No), N(3, DuctVerdict.NoData), N(6, DuctVerdict.NoData) }).Best.Verdict);
        Assert.Equal(DuctVerdict.No, DuctCheck.Period(new[] { N(0, DuctVerdict.No), N(3, DuctVerdict.No), N(6, DuctVerdict.NoData) }).Best.Verdict);
        Assert.Equal(DuctVerdict.NoData, DuctCheck.Period(Array.Empty<DuctNow>()).Best.Verdict);
    }
}
