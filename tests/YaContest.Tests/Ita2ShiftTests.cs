using YaContest.Core.Data;
using Xunit;

namespace YaContest.Tests;

public class Ita2ShiftTests
{
    [Theory]
    [InlineData("TOO", "599")]
    [InlineData("QPQ", "101")]
    [InlineData("PPY", "006")]
    [InlineData("1Q3", "113")]
    [InlineData("599", "599")]
    public void Riga_alta_in_cifre(string w, string expected) => Assert.Equal(expected, new string(w.Select(Ita2Shift.DigitOf).ToArray()));

    [Theory]
    [InlineData("QPQ", "101")]
    [InlineData("IC8TEM", "8:853.")]
    [InlineData("8:853.", "ICITEM")]     // la cifra 8 torna I: si vede che il nominativo era in figure
    [InlineData("599", "TOO")]
    [InlineData("-?", "AB")]
    public void Tasto_destro_scambia(string w, string expected) => Assert.Equal(expected, Ita2Shift.Toggle(w));

    [Fact]
    public void Doppio_scambio_torna_uguale_per_lettere_e_cifre()
    {
        foreach (var w in new[] { "QWERTYUIOP", "1234567890", "TOO", "ABCDEFGHIJKLMNOPQRTUVWXYZ" })
            Assert.Equal(w, Ita2Shift.Toggle(Ita2Shift.Toggle(w)));
    }

    [Theory]
    [InlineData("TOO", "rst", "599")]
    [InlineData("TO", "rst", "59")]
    [InlineData("POO", "rst", "POO")]         // 099 non è un RST: resta com'è
    [InlineData("QPQ", "serial", "101")]
    [InlineData("QR", "cqzone", "14")]
    [InlineData("TP", "cqzone", "TP")]        // 50: non è una zona CQ
    [InlineData("TP", "ituzone", "50")]
    [InlineData("QR", "province", "QR")]      // campi alfabetici: mai
    [InlineData("TOO", "text", "TOO")]
    [InlineData("IC8TEM", "serial", "IC8TEM")] // altre lettere: non è un numero perso
    [InlineData("101", "serial", "101")]
    public void Copia_nel_campo(string w, string kind, string expected) => Assert.Equal(expected, Ita2Shift.ForField(w, kind));
}
