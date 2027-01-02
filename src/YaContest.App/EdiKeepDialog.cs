// YA-CONTEST — GPL-3.0-or-later
// Un file EDI corretto a mano non si riscrive da solo: si chiede, file per file.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Data;

namespace YaContest.App;

public sealed class EdiKeepDialog : Window
{
    /// <summary>Vero solo con «Riscrivi»: chiudere la finestra non cancella le correzioni.</summary>
    public bool Rewrite { get; private set; }

    public EdiKeepDialog(string file)
    {
        Title = "File EDI cambiato a mano"; Width = 540; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        void T(string t, bool bold = false) { var b = Ui.Text(t, 14, bold, "YaText"); b.TextWrapping = TextWrapping.Wrap; sp.Children.Add(b); }
        T("Questo file è stato cambiato dopo che YA-CONTEST l'aveva scritto:");
        T(file, true);
        T("«Tieni il mio»: resta com'è, anche se poi correggi il log. «Riscrivi»: si rifà dal log, e le correzioni fatte a mano nel file si perdono.");
        var keep = new Button { Content = "Tieni il mio", MinWidth = 110, IsDefault = true, IsCancel = true };
        var again = new Button { Content = "Riscrivi", MinWidth = 110 };
        keep.Click += (_, _) => Close(); again.Click += (_, _) => { Rewrite = true; Close(); };
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        row.Children.Add(keep); row.Children.Add(again); sp.Children.Add(row);
        Content = sp;
        Opened += (_, _) => keep.Focus();
    }
}

public sealed partial class AppServices
{
    static string EdiWrittenStore => Path.Combine(Settings.ConfigDir, "edi-scritti.json");

    /// <summary>Scrive i file EDI (e, con <paramref name="report"/>, il rapporto) nella cartella. Quelli cambiati a mano si chiedono a uno a uno; chi è
    /// già stato tenuto resta, e si richiede solo con <paramref name="askAgain"/>. Restituisce i nomi scritti e quelli tenuti.</summary>
    public static async Task<(List<string> Written, List<string> Kept)> WriteEdiAsync(Window owner, List<EdiPackage> packs, string dir, bool report, bool askAgain)
    {
        Directory.CreateDirectory(dir);
        var wf = new WrittenFiles(EdiWrittenStore); List<string> written = new(), kept = new();
        try
        {
            foreach (var p in packs)
                foreach (var (band, text) in p.Files)
                {
                    var name = p.FileNames[band]; var file = Path.Combine(dir, name); var data = System.Text.Encoding.Latin1.GetBytes(text);
                    var st = wf.Check(file, data, Path.Combine(dir, p.ReportName));
                    if (st == WrittenState.Changed || st == WrittenState.Kept && askAgain)
                    {
                        var d = new EdiKeepDialog(name); await d.ShowDialog(owner);
                        if (!d.Rewrite) { wf.Keep(file, DateTime.UtcNow); st = WrittenState.Kept; } else st = WrittenState.Free;
                    }
                    if (st == WrittenState.Kept) { kept.Add(name); continue; }
                    wf.Write(file, data, DateTime.UtcNow); written.Add(name);
                }
            if (report) foreach (var p in packs) await File.WriteAllTextAsync(Path.Combine(dir, p.ReportName), p.Report.Replace("\r\n", "\n").Replace("\n", "\r\n"), new System.Text.UTF8Encoding(true));
        }
        finally { try { wf.Save(); } catch (Exception ex) { Diagnostics.Write("File EDI scritti", ex); } }
        return (written, kept);
    }
}
