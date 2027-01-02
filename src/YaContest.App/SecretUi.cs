// YA-CONTEST — GPL-3.0-or-later
// Password cifrate sul disco (SettingsSecrets): che cosa si vede nelle finestre, e che cosa non parte quando una password non si è aperta.
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Core.Net;

namespace YaContest.App;

public static class SecretUi
{
    /// <summary>Casella di una password. <paramref name="name"/>: la voce delle impostazioni.</summary>
    public static TextBox Box(string? value, string name) => Mark(new TextBox { Text = value ?? "", PasswordChar = '•' }, name);

    /// <summary>Se la voce era cifrata per un altro PC, la casella vuota lo dice.</summary>
    public static TextBox Mark(TextBox box, string name)
    {
        if (Settings.SecretLost(name)) box.Watermark = Lang.T("da riscrivere: era cifrata per un altro PC");
        return box;
    }

    /// <summary>Dove sono le password su questo PC.</summary>
    public static TextBlock Note() { var t = Ui.Text(Settings.SecretsNote, 12); t.TextWrapping = TextWrapping.Wrap; return t; }
}

public sealed partial class AppServices
{
    /// <summary>Con la password vuota la radio vedrebbe un tentativo sbagliato: non ci si prova.</summary>
    bool RigPasswordLost => _s.RigLanPassword.Length == 0 && Settings.SecretLost(nameof(Settings.RigLanPassword));
    const string RigPasswordLostText = "la password era cifrata per un altro PC, riscrivila in Impostazioni › Radio";

    /// <summary>Senza i server la cui password non si è aperta: rifiuterebbero ogni invio.</summary>
    List<ScoreServer> WithPassword(List<ScoreServer> all)
    {
        static string Voice(ScoreServer v) => v.Service switch
        {
            ScoreService.Cosb => nameof(OnlineScoreSettings.CosbPassword), ScoreService.ContestRun => nameof(OnlineScoreSettings.ContestRunPassword), _ => nameof(OnlineScoreSettings.CustomPassword),
        };
        var ok = all.Where(v => v.User.Length == 0 || v.Password.Length > 0 || !Settings.SecretLost(Voice(v))).ToList();
        if (ok.Count < all.Count) _w.Toast("Punteggio online: password da riscrivere per " + string.Join(", ", all.Except(ok).Select(v => v.Name)) + " (Impostazioni › Rete)");
        return ok;
    }
}
