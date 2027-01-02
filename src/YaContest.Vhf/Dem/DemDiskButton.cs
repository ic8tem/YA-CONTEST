// YA-CONTEST — GPL-3.0-or-later
// Impostazioni: quanto disco occupa il terreno scaricato, e «Svuota». Il primo clic chiede conferma.
using Avalonia.Controls;

namespace YaContest.Vhf.Dem;

static class DemDiskButton
{
    internal static string Size(long bytes) => bytes == 0 ? "0 MB" : bytes < 1L << 30 ? $"{Math.Max(1, Math.Round(bytes / 1048576.0)):0} MB" : $"{bytes / 1073741824.0:0.0} GB";

    public static Button Build(string dir)
    {
        var b = new Button(); bool sure = false; long size = CopernicusDem.DiskBytes(dir);
        void Show() { b.Content = sure ? $"Sicuro? Cancella {Size(size)}" : $"Svuota ({Size(size)})"; b.IsEnabled = size > 0; }
        b.Click += (_, _) => { if (sure) size = CopernicusDem.EmptyDisk(dir); sure = !sure; Show(); };
        b.LostFocus += (_, _) => { sure = false; Show(); };
        ToolTip.SetTip(b, "Toglie dal disco il terreno Copernicus scaricato. Con lo scaricamento acceso le zone che servono si riscaricano.");
        Show();
        return b;
    }
}
