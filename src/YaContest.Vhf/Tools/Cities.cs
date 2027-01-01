// YA-CONTEST — GPL-3.0-or-later
// Città d'Europa e del Mediterraneo per dire dove guarda l'antenna: nome, sigla del paese, latitudine e longitudine
// arrotondate a due decimali (dati geografici di pubblico dominio, scritti a mano).
using System.Globalization;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tools;

public readonly record struct City(string Name, string Country, double Lat, double Lon);

public static class Cities
{
    const string Table = """
IT Gorizia 45.94 13.62|Pordenone 45.96 12.66|Arezzo 43.46 11.88|Avellino 40.91 14.79|Benevento 41.13 14.78|Matera 40.67 16.60|Crotone 39.08 17.13|Pesaro 43.91 12.91|Lucca 43.84 10.50|Alessandria 44.91 8.61|Varese 45.82 8.83|Nuoro 40.32 9.33|Frosinone 41.64 13.35|Macerata 43.30 13.45|Ascoli Piceno 42.85 13.58|Teramo 42.66 13.70|Cremona 45.13 10.02|Pavia 45.19 9.16|Asti 44.90 8.21|Sondrio 46.17 9.87|Rovigo 45.07 11.79|Terni 42.56 12.65|Rieti 42.40 12.86|Isernia 41.59 14.23|Vibo Valentia 38.68 16.10|Ragusa 36.93 14.73|Caltanissetta 37.49 14.06|Oristano 39.90 8.59|Pistoia 43.93 10.92|Cortina 46.54 12.14|Roma 41.90 12.50|Milano 45.46 9.19|Napoli 40.85 14.27|Torino 45.07 7.69|Palermo 38.12 13.36|Genova 44.41 8.93|Bologna 44.49 11.34|Firenze 43.77 11.25|Bari 41.12 16.87|Catania 37.50 15.09|Venezia 45.44 12.32|Verona 45.44 10.99|Messina 38.19 15.55|Padova 45.41 11.88|Trieste 45.65 13.77|Brescia 45.54 10.22|Parma 44.80 10.33|Modena 44.65 10.93|Reggio Emilia 44.70 10.63|Ravenna 44.42 12.20|Rimini 44.06 12.57|Forlì 44.22 12.04|Ferrara 44.84 11.62|Perugia 43.11 12.39|Ancona 43.62 13.52|Pescara 42.46 14.21|L'Aquila 42.35 13.40|Foggia 41.46 15.54|Lecce 40.35 18.17|Brindisi 40.63 17.94|Taranto 40.47 17.24|Potenza 40.64 15.80|Cosenza 39.30 16.25|Reggio Calabria 38.11 15.65|Catanzaro 38.91 16.59|Salerno 40.68 14.77|Latina 41.47 12.90|Livorno 43.55 10.31|Pisa 43.72 10.40|Siena 43.32 11.33|Grosseto 42.76 11.11|La Spezia 44.10 9.82|Savona 44.31 8.48|Imperia 43.89 8.03|Cuneo 44.39 7.55|Aosta 45.74 7.32|Novara 45.45 8.62|Bergamo 45.70 9.67|Como 45.81 9.08|Piacenza 45.05 9.70|Mantova 45.16 10.79|Trento 46.07 11.12|Bolzano 46.50 11.35|Udine 46.06 13.24|Belluno 46.14 12.22|Treviso 45.67 12.24|Vicenza 45.55 11.55|Cagliari 39.22 9.12|Sassari 40.73 8.56|Olbia 40.92 9.50|Campobasso 41.56 14.66|Viterbo 42.42 12.11|Trapani 38.02 12.51|Siracusa 37.07 15.29|Agrigento 37.31 13.58
MT Valletta 35.90 14.51
CH Sion 46.23 7.36|Luzern 47.05 8.31|St. Gallen 47.42 9.38|Zürich 47.38 8.54|Bern 46.95 7.45|Genève 46.20 6.15|Basel 47.56 7.59|Lugano 46.01 8.96|Chur 46.85 9.53
AT Villach 46.61 13.85|Lienz 46.83 12.77|Bregenz 47.50 9.75|St. Pölten 48.20 15.62|Wien 48.21 16.37|Graz 47.07 15.44|Linz 48.31 14.29|Salzburg 47.80 13.05|Innsbruck 47.27 11.40|Klagenfurt 46.62 14.31
SI Celje 46.23 15.26|Kranj 46.24 14.36|Novo Mesto 45.80 15.17|Murska Sobota 46.66 16.17|Ljubljana 46.06 14.51|Maribor 46.55 15.65|Koper 45.55 13.73
HR Poreč 45.23 13.60|Pula 44.87 13.85|Karlovac 45.49 15.55|Varaždin 46.31 16.34|Bjelovar 45.90 16.84|Slavonski Brod 45.16 18.02|Šibenik 43.73 15.90|Gospić 44.55 15.37|Zagreb 45.81 15.98|Split 43.51 16.44|Rijeka 45.33 14.44|Zadar 44.12 15.23|Osijek 45.55 18.69|Dubrovnik 42.65 18.09
BA Tuzla 44.54 18.67|Zenica 44.20 17.91|Bihać 44.82 15.87|Sarajevo 43.86 18.41|Banja Luka 44.77 17.19|Mostar 43.34 17.81
RS Subotica 46.10 19.67|Kragujevac 44.01 20.91|Užice 43.86 19.84|Zrenjanin 45.38 20.39|Beograd 44.82 20.46|Novi Sad 45.25 19.84|Niš 43.32 21.90
ME Podgorica 42.44 19.26
AL Vlorë 40.47 19.49|Shkodër 42.07 19.51|Korçë 40.62 20.78|Tirana 41.33 19.82
MK Skopje 41.99 21.43|Ohrid 41.12 20.80
XK Prishtina 42.66 21.17
GR Athína 37.98 23.73|Thessaloníki 40.64 22.94|Pátra 38.25 21.73|Ioánnina 39.67 20.85|Lárisa 39.64 22.42|Irákleio 35.34 25.14|Kérkyra 39.62 19.91
BG Sofia 42.70 23.32|Plovdiv 42.14 24.75|Varna 43.21 27.91|Burgas 42.50 27.47
RO Arad 46.17 21.32|Oradea 47.05 21.92|Sibiu 45.79 24.15|București 44.43 26.10|Cluj-Napoca 46.77 23.59|Timișoara 45.75 21.23|Iași 47.16 27.59|Constanța 44.17 28.64|Craiova 44.32 23.80|Brașov 45.65 25.61
MD Chișinău 47.01 28.86
HU Nagykanizsa 46.45 16.99|Székesfehérvár 47.19 18.42|Szombathely 47.23 16.62|Kaposvár 46.36 17.80|Kecskemét 46.91 19.69|Budapest 47.50 19.04|Debrecen 47.53 21.63|Szeged 46.25 20.15|Pécs 46.07 18.23|Győr 47.69 17.65|Miskolc 48.10 20.78
SK Bratislava 48.15 17.11|Košice 48.72 21.26|Žilina 49.22 18.74|Banská Bystrica 48.74 19.15
CZ Praha 50.08 14.43|Brno 49.20 16.61|Ostrava 49.83 18.28|Plzeň 49.75 13.38|České Budějovice 48.97 14.47|Hradec Králové 50.21 15.83
PL Warszawa 52.23 21.01|Kraków 50.06 19.94|Wrocław 51.11 17.03|Poznań 52.41 16.93|Gdańsk 54.35 18.65|Katowice 50.26 19.02|Łódź 51.76 19.46|Szczecin 53.43 14.55|Lublin 51.25 22.57|Białystok 53.13 23.16|Rzeszów 50.04 22.00
DE Berlin 52.52 13.40|Hamburg 53.55 10.00|München 48.14 11.58|Köln 50.94 6.96|Frankfurt 50.11 8.68|Stuttgart 48.78 9.18|Leipzig 51.34 12.37|Dresden 51.05 13.74|Nürnberg 49.45 11.08|Hannover 52.37 9.74|Bremen 53.08 8.80|Dortmund 51.51 7.47|Kassel 51.31 9.48|Erfurt 50.98 11.03|Freiburg 48.00 7.85|Ulm 48.40 9.99|Karlsruhe 49.01 8.40|Regensburg 49.01 12.10|Passau 48.57 13.46|Würzburg 49.79 9.93|Rostock 54.09 12.10|Kiel 54.32 10.13|Magdeburg 52.13 11.63|Saarbrücken 49.24 6.99|Münster 51.96 7.63
LU Luxembourg 49.61 6.13
BE Bruxelles 50.85 4.35|Antwerpen 51.22 4.40|Liège 50.63 5.57
NL Amsterdam 52.37 4.90|Rotterdam 51.92 4.48|Groningen 53.22 6.57|Eindhoven 51.44 5.48|Enschede 52.22 6.89
FR Paris 48.86 2.35|Marseille 43.30 5.37|Lyon 45.76 4.84|Toulouse 43.60 1.44|Nice 43.70 7.27|Nantes 47.22 -1.55|Strasbourg 48.57 7.75|Bordeaux 44.84 -0.58|Lille 50.63 3.07|Dijon 47.32 5.04|Grenoble 45.19 5.72|Montpellier 43.61 3.88|Clermont-Ferrand 45.78 3.08|Limoges 45.83 1.26|Brest 48.39 -4.49|Rennes 48.11 -1.68|Nancy 48.69 6.18|Reims 49.26 4.03|Ajaccio 41.93 8.74|Bastia 42.70 9.45|Perpignan 42.70 2.90|Tours 47.39 0.69|Caen 49.18 -0.37
GB London 51.51 -0.13|Birmingham 52.48 -1.90|Manchester 53.48 -2.24|Edinburgh 55.95 -3.19|Glasgow 55.86 -4.25|Cardiff 51.48 -3.18|Bristol 51.45 -2.59|Norwich 52.63 1.30|Newcastle 54.98 -1.61|Plymouth 50.38 -4.14|Belfast 54.60 -5.93|Aberdeen 57.15 -2.09|Leeds 53.80 -1.55
IE Dublin 53.35 -6.26|Cork 51.90 -8.47|Galway 53.27 -9.06
DK København 55.68 12.57|Aarhus 56.16 10.20|Aalborg 57.05 9.92|Odense 55.40 10.39
SE Stockholm 59.33 18.07|Göteborg 57.71 11.97|Malmö 55.60 13.00|Linköping 58.41 15.62|Umeå 63.83 20.26|Sundsvall 62.39 17.31
NO Oslo 59.91 10.75|Bergen 60.39 5.32|Trondheim 63.43 10.40|Stavanger 58.97 5.73|Kristiansand 58.15 8.00
FI Helsinki 60.17 24.94|Tampere 61.50 23.76|Turku 60.45 22.27|Oulu 65.01 25.47
EE Tallinn 59.44 24.75|Tartu 58.38 26.72
LV Riga 56.95 24.11
LT Vilnius 54.69 25.28|Kaunas 54.90 23.90|Klaipėda 55.71 21.13
BY Minsk 53.90 27.56|Brest (BY) 52.10 23.69
UA Kyiv 50.45 30.52|Lviv 49.84 24.03|Odesa 46.48 30.73|Kharkiv 49.99 36.23|Uzhhorod 48.62 22.29|Dnipro 48.46 35.05
RU Moskva 55.76 37.62|Sankt-Peterburg 59.94 30.31|Kaliningrad 54.71 20.51
ES Madrid 40.42 -3.70|Barcelona 41.39 2.17|Valencia 39.47 -0.38|Sevilla 37.39 -5.98|Zaragoza 41.65 -0.89|Bilbao 43.26 -2.93|Málaga 36.72 -4.42|Murcia 37.98 -1.13|Palma 39.57 2.65|A Coruña 43.37 -8.40|Valladolid 41.65 -4.72|Alicante 38.35 -0.48
PT Lisboa 38.72 -9.14|Porto 41.15 -8.61|Faro 37.02 -7.93
TR İstanbul 41.01 28.98|İzmir 38.42 27.14|Ankara 39.93 32.86|Edirne 41.68 26.56
TN Tunis 36.81 10.18|Sfax 34.74 10.76
DZ Alger 36.75 3.06|Annaba 36.90 7.77|Oran 35.70 -0.63
LY Tripoli 32.89 13.19
MA Rabat 34.02 -6.84|Casablanca 33.57 -7.59
""";

    static List<City>? _all;
    public static IReadOnlyList<City> All => _all ??= Load();

    static List<City> Load()
    {
        var l = new List<City>();
        foreach (var line in Table.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            foreach (var x in line[3..].Split('|'))
            {
                int b = x.LastIndexOf(' '), a = x.LastIndexOf(' ', b - 1);
                l.Add(new City(x[..a], line[..2], double.Parse(x[(a + 1)..b], CultureInfo.InvariantCulture), double.Parse(x[(b + 1)..], CultureInfo.InvariantCulture)));
            }
        return l;
    }

    /// <summary>La città più vicina a un punto, entro <paramref name="maxKm"/>; "" se non ce n'è.</summary>
    public static string Near(double lat, double lon, double maxKm = 40)
    {
        string best = ""; double bd = maxKm; var p = new GeoPoint(lat, lon);
        foreach (var c in All)
        {
            if (Math.Abs(c.Lat - lat) > 1) continue;
            double d = Geo.Km(p, new GeoPoint(c.Lat, c.Lon));
            if (d < bd) { bd = d; best = c.Name; }
        }
        return best;
    }
}
