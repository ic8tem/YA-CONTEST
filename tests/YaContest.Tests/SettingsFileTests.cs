using System.Text.Json.Nodes;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using Xunit;

namespace YaContest.Tests;

/// <summary>File delle impostazioni rotto, occupato o scritto da due copie del programma; domande all'avvio e alla chiusura.</summary>
public class SettingsFileTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "yac_imp_" + Guid.NewGuid().ToString("N"));
    string F => Path.Combine(_dir, "impostazioni.json");
    public SettingsFileTests() => Directory.CreateDirectory(_dir);
    public void Dispose() => Directory.Delete(_dir, true);

    static readonly DateTime Now = new(2027, 1, 2, 10, 0, 0, DateTimeKind.Utc);
    SettingsFile New() => new(F, t => JsonNode.Parse(t) is JsonObject);
    (SettingsFile File, string? Text) Open() { var f = New(); return (f, f.Load(TimeSpan.Zero, Now)); }
    JsonNode Disk() => JsonNode.Parse(File.ReadAllText(F))!;

    [Fact]
    public void File_che_manca_e_file_buono()
    {
        var (f, t) = Open();
        Assert.Null(t); Assert.Equal(SettingsRead.Missing, f.State); Assert.False(f.FromGoodCopy);
        Assert.Null(f.SaveNow("{\"A\":1}"));
        (f, t) = Open();
        Assert.Equal(SettingsRead.Ok, f.State); Assert.Equal("{\"A\":1}", t);
        Assert.Equal("{\"A\":1}", File.ReadAllText(f.GoodCopy));
        Assert.False(File.Exists(F + ".tmp")); Assert.False(File.Exists(F + ".lock"));
    }

    [Theory]
    [InlineData("")]                       // vuoto
    [InlineData("\0\0\0\0\0\0\0\0")]       // pieno di zeri: mancata la corrente
    [InlineData("{\"A\":1,\"B\":")]        // scritto a metà
    [InlineData("null")]
    public void File_rotto_si_mette_da_parte_e_si_riprende_la_copia_buona(string rotto)
    {
        File.WriteAllText(F, "{\"A\":1}"); Open();
        File.WriteAllText(F, rotto);
        var (f, t) = Open();
        Assert.Equal(SettingsRead.Broken, f.State); Assert.True(f.FromGoodCopy); Assert.Equal("{\"A\":1}", t);
        Assert.Equal(rotto, File.ReadAllText(f.BrokenCopy));
        Assert.Equal(rotto, File.ReadAllText(F));   // leggere non tocca niente
        f.SaveNow("{\"A\":2}");
        Assert.Equal(2, (int)Disk()["A"]!);
        Assert.Equal(rotto, File.ReadAllText(f.BrokenCopy));
    }

    [Fact]
    public void File_rotto_senza_copia_buona_si_conserva_lo_stesso()
    {
        File.WriteAllText(F, "{\"A\":");
        var (f, t) = Open();
        Assert.Null(t); Assert.False(f.FromGoodCopy); Assert.True(File.Exists(f.BrokenCopy));
    }

    [Fact]
    public void File_occupato_non_si_tocca_mai()
    {
        if (!OperatingSystem.IsWindows()) return;   // altrove i blocchi non sono obbligatori
        File.WriteAllText(F, "{\"A\":1}"); Open();
        SettingsFile f; string? t;
        using (new FileStream(F, FileMode.Open, FileAccess.Read, FileShare.None)) (f, t) = Open();
        Assert.Equal(SettingsRead.Busy, f.State); Assert.True(f.FromGoodCopy); Assert.Equal("{\"A\":1}", t); Assert.Equal("", f.BrokenCopy);
        f.SaveNow("{\"A\":9}");   // adesso si potrebbe scrivere, ma nessuno sa che cosa c'era dentro
        Assert.Equal("{\"A\":1}", File.ReadAllText(F));
    }

    [Fact]
    public async Task File_occupato_per_poco_si_aspetta()
    {
        if (!OperatingSystem.IsWindows()) return;
        File.WriteAllText(F, "{\"A\":1}");
        var hold = new FileStream(F, FileMode.Open, FileAccess.Read, FileShare.None);
        _ = Task.Run(async () => { await Task.Delay(300); hold.Dispose(); });
        var f = New();
        Assert.Equal("{\"A\":1}", await Task.Run(() => f.Load(TimeSpan.FromSeconds(20), Now)));
        Assert.Equal(SettingsRead.Ok, f.State);
    }

    [Fact]
    public void Due_copie_aperte_chi_chiude_per_ultima_non_rimette_le_vecchie()
    {
        File.WriteAllText(F, "{\"Tema\":\"Notte\",\"Macro\":{\"F1\":\"CQ\",\"F2\":\"5NN\",\"F3\":\"TU\"},\"Bande\":[\"20\"],\"Vol\":1}");
        var (a, _) = Open(); var (b, _) = Open();
        // la prima cambia una macro, ne toglie una e cambia le bande
        a.SaveNow("{\"Tema\":\"Notte\",\"Macro\":{\"F1\":\"CQ TEST\",\"F2\":\"5NN\"},\"Bande\":[\"20\",\"40\"],\"Vol\":1}");
        // la seconda ha ancora in mano le vecchie, e ha cambiato solo il volume e un'altra macro
        b.SaveNow("{\"Tema\":\"Notte\",\"Macro\":{\"F1\":\"CQ\",\"F2\":\"599\",\"F3\":\"TU\"},\"Bande\":[\"20\"],\"Vol\":5}");
        var d = Disk();
        Assert.Equal("CQ TEST", (string)d["Macro"]!["F1"]!); Assert.Equal("599", (string)d["Macro"]!["F2"]!); Assert.Null(d["Macro"]!["F3"]);
        Assert.Equal(2, d["Bande"]!.AsArray().Count); Assert.Equal(5, (int)d["Vol"]!);
        // e chiudendo senza altre modifiche non cambia niente
        b.SaveNow("{\"Tema\":\"Notte\",\"Macro\":{\"F1\":\"CQ\",\"F2\":\"599\",\"F3\":\"TU\"},\"Bande\":[\"20\"],\"Vol\":5}");
        a.SaveNow("{\"Tema\":\"Chiaro\",\"Macro\":{\"F1\":\"CQ TEST\",\"F2\":\"5NN\"},\"Bande\":[\"20\",\"40\"],\"Vol\":1}");
        d = Disk();
        Assert.Equal("Chiaro", (string)d["Tema"]!); Assert.Equal(5, (int)d["Vol"]!); Assert.Equal("599", (string)d["Macro"]!["F2"]!);
    }

    [Fact]
    public void Le_voci_di_una_versione_piu_nuova_restano()
    {
        var r = JsonNode.Parse(SettingsFile.Merge("{\"Nuova\":7,\"A\":1}", "{\"Nuova\":3,\"A\":1}", "{\"A\":2}"))!;
        Assert.Equal(7, (int)r["Nuova"]!); Assert.Equal(2, (int)r["A"]!);
        Assert.Equal("{\"A\":2}", SettingsFile.Merge("{\"A\":", "{}", "{\"A\":2}"));   // rotto nel frattempo: si riscrive tutto
    }

    [Fact]
    public async Task Salvataggi_ravvicinati_in_sottofondo_resta_l_ultimo()
    {
        var (f, _) = Open();
        for (int i = 0; i < 200; i++) f.Save($"{{\"A\":{i}}}");
        Assert.Null(f.SaveNow("{\"A\":200}"));
        await Task.Delay(50);
        Assert.Equal(200, (int)Disk()["A"]!);
    }

    [Fact]
    public void Salvataggio_rifiutato_si_dice_una_volta_e_poi_entra_tutto()
    {
        var (f, _) = Open(); int told = 0; f.Failed += _ => told++;
        Directory.CreateDirectory(F + ".tmp");   // il file provvisorio non si può creare
        Assert.NotNull(f.SaveNow("{\"A\":1}")); Assert.NotNull(f.SaveNow("{\"A\":1,\"B\":2}"));
        Assert.Equal(1, told);
        Directory.Delete(F + ".tmp");
        Assert.Null(f.SaveNow("{\"A\":1,\"B\":2}"));
        Assert.Equal(2, (int)Disk()["B"]!);
    }

    [Fact]
    public void Log_dell_ultima_volta_che_non_si_trova()
    {
        string std = Path.Combine(_dir, "log"), usb = Path.Combine(_dir, "chiavetta", "a.yalog"), own = Path.Combine(std, "b.yalog");
        static bool No(string _) => false;
        Assert.True(StartStop.LogGone(usb, true, std, No)); Assert.True(StartStop.LogGone(own, true, std, No));
        Assert.False(StartStop.LogGone(usb, true, std, _ => true));
        Assert.False(StartStop.LogGone(own, false, std, No));   // contest aperto e mai scritto
        Assert.True(StartStop.LogGone(usb, null, std, No)); Assert.False(StartStop.LogGone(own, null, std, No));   // impostazioni di prima
        Assert.False(StartStop.LogGone("", null, std, No));
    }

    [Fact]
    public void Chiusura_si_chiede_solo_quando_serve()
    {
        Assert.Empty(StartStop.BeforeClosing(false, false, " "));
        Assert.Single(StartStop.BeforeClosing(true, false, ""));
        Assert.Contains("DL1ABC", StartStop.BeforeClosing(false, false, "DL1ABC").Single());
        Assert.Equal(3, StartStop.BeforeClosing(true, true, "DL1ABC").Count);
    }
}
