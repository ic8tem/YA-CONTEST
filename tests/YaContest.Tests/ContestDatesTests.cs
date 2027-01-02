// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using Xunit;

namespace YaContest.Tests;

public class ContestDatesTests
{
    static readonly DateOnly Today = new(2026, 12, 25);

    [Theory]
    [InlineData("secondo weekend completo di marzo, 12:00–11:59Z", "≈ sab 13–14 mar 2027")]
    [InlineData("ultimo weekend completo di gennaio, sab 06:00 – dom 18:00 UTC", "≈ sab 30–31 gen 2027")]     // il 31 è domenica
    [InlineData("ultimo weekend completo di ottobre, 48 h", "≈ sab 30–31 ott 2027")]
    [InlineData("domenica del terzo weekend completo di agosto, 18:00 – 23:59 UTC", "≈ dom 22 ago 2027")]
    [InlineData("primo weekend completo di dicembre, venerdì 2200 – domenica 1559", "≈ ven 3–5 dic 2027")]
    [InlineData("secondo weekend completo di maggio (2026: 9–10 maggio; 2027: 8–9 maggio)", "sab 8–9 mag 2027")]
    [InlineData("date fissate dal RDRC (2026: 31 ottobre–1 novembre; 2027: 31 luglio–1 agosto)", "sab 31 lug – 1 ago 2027")]
    [InlineData("terza domenica di ogni mese, 08:00–12:00 UTC", "≈ dom 17 gen 2027")]
    [InlineData("144 MHz 1° martedì, 432 MHz 2° martedì, 50 MHz 2° giovedì", "≈ mar 5 gen 2027")]
    [InlineData("secondo martedì del primo mese di ogni trimestre, 18:00–19:29 UTC", "≈ mar 12 gen 2027")]
    [InlineData("ogni settimana, 60 minuti: mercoledì 13:00–14:00, giovedì 03:00–04:00 UTC", "≈ mer 30 dic 2026")]
    [InlineData("ogni 26 dicembre in due tappe", "≈ sab 26 dic 2026")]
    [InlineData("26 dicembre. 2026: sabato 26/12; 2027: domenica 26/12", "sab 26 dic 2026")]
    [InlineData("terza domenica di febbraio. 2026: 15/2; 2027 (presunta, non annunciata): 21/2", "≈ dom 21 feb 2027")]
    [InlineData("ogni mese. 2027 (calcolate dalla regola, calendario 2027 non pubblicato): 144 MHz 5/1, 2/2", "≈ mar 5 gen 2027")]
    [InlineData("lunedì di Pasqua, 15:00–17:29 UTC", "≈ lun 29 mar 2027")]
    [InlineData("domenica di Pasqua, 08:00–14:00 UTC", "≈ dom 28 mar 2027")]
    [InlineData("dal 1 maggio 00:00 al 31 luglio 23:59 UTC", "≈ sab 1 mag – 31 lug 2027")]
    [InlineData("una domenica di aprile, 08:00–14:00 UTC (2026: 26 aprile)", "apr 2027 (giorno da fissare)")]
    [InlineData("2026: 18–19 luglio, sabato 1400Z – domenica 1400Z", "sab 18–19 lug 2026 (passata)")]
    [InlineData("mercoledì 12 agosto 2026, 16:30–19:30Z (eclissi)", "mer 12 ago 2026 (passata)")]
    [InlineData("1° contest: sabato 14 febbraio 2026 CW+SSB; 2° contest: sabato 21 novembre 2026 solo CW", "sab 21 nov 2026 (passata)")]
    [InlineData("DA VERIFICARE: data non controllata sul regolamento ufficiale", "—")]
    [InlineData("", "—")]
    public void Next_date(string when, string expected) => Assert.Equal(expected, ContestDates.Next(when, Array.Empty<string>(), Today).ToString());

    /// <summary>Date 2027 dei quattro contest ricontrollati il 2027-01-02.</summary>
    [Theory]
    [InlineData("OKOMDXSSB", "≈ sab 10–11 apr 2027")]
    [InlineData("HELVETIA", "sab 24–25 apr 2027")]
    [InlineData("PORTUGALDAY", "sab 12–13 giu 2027")]
    [InlineData("EUHFC", "sab 7 ago 2027")]
    public void Date_2027_DalleDefinizioni(string id, string expected) => Assert.Equal(expected, ContestDates.Next(PauseGuardTests.Def(id), Today).ToString());

    [Fact]
    public void Text_shared_by_two_modes()
    {
        const string t = "CW secondo weekend completo di agosto, SSB secondo weekend completo di settembre (2027: CW 14–15 agosto, SSB 11–12 settembre)";
        Assert.Equal("sab 14–15 ago 2027", ContestDates.Next(t, new[] { "CW" }, Today).ToString());
        Assert.Equal("sab 11–12 set 2027", ContestDates.Next(t, new[] { "SSB" }, Today).ToString());
        const string f = "CW: ultimo weekend completo di gennaio; SSB: ultimo weekend completo di febbraio; 2200Z venerdì – 2200Z domenica";
        Assert.Equal("≈ ven 29–31 gen 2027", ContestDates.Next(f, new[] { "CW" }, Today).ToString());
        Assert.Equal("≈ ven 26–28 feb 2027", ContestDates.Next(f, new[] { "SSB" }, Today).ToString());
        const string r = "SSB ultimo weekend completo di ottobre, CW ultimo weekend completo di novembre, 48 h";
        Assert.Equal("≈ sab 27–28 nov 2027", ContestDates.Next(r, new[] { "CW" }, Today).ToString());
        Assert.Equal("≈ sab 30–31 ott 2027", ContestDates.Next(r, new[] { "SSB" }, Today).ToString());
    }

    [Fact]
    public void Running_contest_is_still_the_next_one()
    {
        const string t = "secondo weekend completo di marzo";
        Assert.Equal(new DateOnly(2027, 3, 13), ContestDates.Next(t, Array.Empty<string>(), new DateOnly(2027, 3, 14)).Start);
        Assert.Equal(2028, ContestDates.Next(t, Array.Empty<string>(), new DateOnly(2027, 3, 15)).Start.Year);
    }

    /// <summary>Tutte le definizioni: nessun errore, e quasi tutte con una data.</summary>
    [Fact]
    public void Every_definition()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "data", "contests"))) dir = dir.Parent;
        var all = ContestDefinition.LoadFolder(Path.Combine(dir!.FullName, "data", "contests")).ToList();
        var k = all.Select(d => ContestDates.Next(d, Today)).ToList();
        Assert.All(k.Where(x => x.Kind is DateKind.Published or DateKind.Computed), x => Assert.True(x.End >= Today && x.Start <= x.End));
        Assert.True(k.Count(x => x.Kind is DateKind.Published or DateKind.Computed) > 0.85 * all.Count);
    }
}
