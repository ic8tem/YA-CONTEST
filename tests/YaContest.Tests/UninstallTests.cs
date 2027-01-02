// YA-CONTEST — GPL-3.0-or-later
// Disinstallazione su Windows (installer/YA-CONTEST.iss): i file che toglie, uno per uno, sono quelli che il programma scrive con impostazioni e
// password; log, registrazioni e copie di riserva non compaiono mai. Il copione non si esegue qui: lo prova tools/prove-pubblicazione/prova-setup.sh.
using System.Text.RegularExpressions;
using YaContest.Core.Data;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class UninstallTests
{
    static readonly Lazy<string> Part = new(() =>
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!;
        var t = File.ReadAllText(Path.Combine(d, "installer", "YA-CONTEST.iss")).Replace("\r", "");
        return t[t.IndexOf("{ Disinstallazione.", StringComparison.Ordinal)..];
    });

    static string Proc(string name) => Regex.Match(Part.Value, $@"\n(?:procedure|function) {name}\b[\s\S]*?\nend;\n").Value;

    [Fact]
    public void Toglie_solo_impostazioni_e_password()
    {
        var want = new List<string> { ProfileSettings.Vhf, ProfileSettings.Vhf + ".tmp", SystemProtector.KeyFileName };
        foreach (var f in new[] { ProfileSettings.Main, ProfileSettings.Messages })
        {
            var good = Path.GetFileName(new SettingsFile(f, _ => true).GoodCopy);
            want.AddRange(new[] { f, f + ".tmp", good, good + ".tmp" });
        }
        var body = Proc("TogliImpostazioni");
        Assert.Equal(want.OrderBy(x => x), Regex.Matches(body, @"Togli\(Dove \+ '\\([^']+)', Restano\)").Select(m => m.Groups[1].Value).OrderBy(x => x));
        Assert.Equal(new[] { "impostazioni.illeggibile-", "messaggi.illeggibile-" }, Regex.Matches(body, "TogliMessiDaParte\\(Dove, '([^']+)'").Select(m => m.Groups[1].Value));
        Assert.Equal(ProfileSettings.Vhf, VhfInternet.FileName);
    }

    [Fact]
    public void Niente_cartelle_intere_e_niente_log()
    {
        Assert.DoesNotContain("DelTree", Part.Value); Assert.DoesNotContain("RemoveDir", Part.Value);
        Assert.Single(Regex.Matches(Part.Value, @"\bDeleteFile\("));                       // una sola strada, da Togli
        Assert.DoesNotMatch(@"Togli\w*\([^)]*(log|audio|WAV|voce|dati|\.yalog|\.adi)", Part.Value);
        Assert.Contains("Togli(Dove + '\\' + Nomi[I], Restano)", Proc("TogliMessiDaParte")); Assert.Contains("if ConData(F.Name, Inizio) then", Proc("TogliMessiDaParte"));
    }

    [Fact]
    public void In_silenzio_niente_e_di_serie_no()
    {
        var p = Proc("CurUninstallStepChanged");
        Assert.True(p.IndexOf("if (Passo <> usPostUninstall) or UninstallSilent then exit;", StringComparison.Ordinal) is > 0 and var guard && guard < p.IndexOf("MsgBox", StringComparison.Ordinal));
        Assert.Contains("MB_YESNO or MB_DEFBUTTON2) = IDYES then TogliImpostazioni(Dove)", p);
        Assert.Single(Regex.Matches(Part.Value, @"TogliImpostazioni\(Dove\)"));            // solo dopo il sì
        // Inno senza BOM: niente lettere accentate nei testi
        Assert.DoesNotMatch(@"'[^'\n]*[^\x00-\x7F][^'\n]*'", Part.Value);
    }
}
