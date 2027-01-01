// YA-CONTEST — GPL-3.0-or-later
// Dagli spot: «ti hanno spottato» (anche con frequenza o nominativo sbagliati) e aperture di banda in HF. Spot mandati: l'ultimo
// QSO, e la conferma dell'autospot dove il regolamento lo vieta.
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly SelfSpots _self = new();
    readonly Dictionary<string, DateTime> _selfTold = new();
    /// <summary>Aperture ricavate dagli spot (finestra Visualizza › Aperture di banda).</summary>
    public BandOpenings Openings { get; } = new();

    string MyCall => _w.Session?.Me.Call is { Length: > 0 } c ? c : _s.Station.Call;
    public string MyContinent => _w.Cty?.Lookup(MyCall)?.Continent ?? "";

    void SelfSpotTick() { if (_w.IsRunMode) _self.NoteRun(SplitTxKHz ?? _w.FreqKHz, DateTime.UtcNow); }

    /// <summary>Vero la prima volta e poi dopo <paramref name="minutes"/> minuti: lo stesso avviso non si ripete a ogni spot.</summary>
    bool TellOnce(string key, double minutes)
    {
        var now = DateTime.UtcNow;
        if (_selfTold.TryGetValue(key, out var t) && now - t < TimeSpan.FromMinutes(minutes)) return false;
        _selfTold[key] = now; return true;
    }

    void NoteSelfSpot(Spot s)
    {
        if (!_s.SelfSpotAlert) return;
        var hit = _self.Check(s, MyCall, _w.CurrentMode, DateTime.UtcNow);
        if (hit.Kind == SelfSpotKind.None) return;
        if (Diagnostics.On(LogTopic.Spots)) Diagnostics.Trace(LogTopic.Spots, "Spot di questa stazione", $"{hit.Kind}: {s.Call} {s.FreqKHz:0.0} da {s.Spotter}");
        var f = s.FreqKHz.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        var mine = hit.MyFreqKHz.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        var by = s.Spotter.TrimEnd('#', '-');
        switch (hit.Kind)
        {
            case SelfSpotKind.WrongFreq:
                if (TellOnce("f" + Math.Round(s.FreqKHz), 5)) _w.Toast($"⚠ {by} ti ha spottato su {f}, ma chiami su {mine}");
                break;
            case SelfSpotKind.WrongCall:
                if (TellOnce("c" + s.Call, 5)) _w.Toast($"⚠ {by} ti ha spottato come {s.Call} su {f}: nominativo sbagliato, ripetilo più spesso");
                break;
            case SelfSpotKind.Good when s.IsRbn:   // gli skimmer sono tanti: uno ogni 10 minuti per banda
                if (TellOnce("r" + Band.FromKHz(s.FreqKHz)?.Name, 10)) _w.Toast($"L'RBN ti sente: {by} su {f}, {s.Snr ?? 0} dB");
                break;
            default:
                if (TellOnce("g" + by + Band.FromKHz(s.FreqKHz)?.Name, 2)) _w.Toast($"{by} ti ha spottato su {f} {s.Comment}".TrimEnd());
                break;
        }
    }

    /// <summary>Alt+F3 a campo vuoto: l'ultimo QSO fatto qui, con la sua frequenza (non quella di adesso), se ha meno di 10 minuti.</summary>
    public void SpotLastQso()
    {
        var session = _w.Session;
        List<Qso> log = new();
        if (session != null) lock (session.Log) log = session.Log.ToList();
        // in multi-operatore i QSO delle altre postazioni non contano (l'identificativo comincia col nome della postazione)
        var link = _link;
        bool Mine(Qso q) => link?.Log.GidOf(q.Id) is not { } gid || gid.StartsWith(link.Log.Station + "#", StringComparison.OrdinalIgnoreCase);
        if (SpotRules.LastQso(log, DateTime.UtcNow, out var why, Mine) is { } q) SpotCurrent(q.Call, q.FreqKHz);
        else _w.Toast(why);
    }

    bool _selfAsking;

    /// <summary>Il regolamento vieta l'autospot: si manda solo dopo una conferma. Invio ed Esc annullano.</summary>
    async void AskSelfSpot(string cmd)
    {
        if (_selfAsking) return;
        _selfAsking = true;
        try
        {
            bool send = false;
            var d = new Window { Title = "Self-spot", Width = 460, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
            d.Res(Window.BackgroundProperty, "YaPanel");
            var no = new Button { Content = "Annulla (Esc)", IsDefault = true, IsCancel = true, MinWidth = 110 };
            var yes = new Button { Content = "Manda lo stesso", MinWidth = 110 };
            no.Click += (_, _) => d.Close(); yes.Click += (_, _) => { send = true; d.Close(); };
            d.Content = new StackPanel
            {
                Margin = new Avalonia.Thickness(14), Spacing = 12,
                Children =
                {
                    new TextBlock { Text = $"Il regolamento di questo contest ({_w.Session?.Def.Name}) vieta di segnalarsi da soli sul cluster: si rischia la squalifica. Mandare «{cmd}»?", TextWrapping = TextWrapping.Wrap },
                    new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, HorizontalAlignment = HorizontalAlignment.Right, Children = { yes, no } },
                },
            };
            d.Opened += (_, _) => no.Focus();
            await d.ShowDialog(_w);
            if (send) await SendCluster(cmd, "Self-spot inviato: " + cmd); else _w.Toast("Self-spot non inviato");
        }
        catch (Exception ex) { Diagnostics.Write("Self-spot", ex); }
        finally { _selfAsking = false; }
    }

    /// <summary>Skimmer che sentono questa stazione (finestra Visualizza › Dove mi sentono).</summary>
    public HeardBy Heard { get; } = new();

    void NoteHeard(Spot s)
    {
        if (!s.IsRbn || s.Snr is not int snr || Band.FromKHz(s.FreqKHz) is not { } band) return;
        if (!YaContest.Core.Export.EdiChecker.BaseCall(s.Call).Equals(YaContest.Core.Export.EdiChecker.BaseCall(MyCall), StringComparison.OrdinalIgnoreCase)) return;
        var sk = s.Spotter.TrimEnd('#', '-'); var call = sk.Contains('-') ? sk[..sk.IndexOf('-')] : sk;
        var c = _w.Cty?.Lookup(call); var now = DateTime.UtcNow;
        Heard.Add(new HeardSpot(s.TimeUtc > now ? now : s.TimeUtc, sk, c?.Entity.MainPrefix ?? "", c?.Continent ?? "", band.Name, s.FreqKHz, snr));
    }

    void NoteOpening(Spot s)
    {
        if (_w.Cty is not { } cty || s.FreqKHz > 30000) return;
        var spotter = s.Spotter.TrimEnd('#', '-');
        if (spotter.Contains('-')) spotter = spotter[..spotter.IndexOf('-')];
        if (cty.Lookup(s.Call) is not { } dx || cty.Lookup(spotter) is not { } sp) return;
        Openings.Add(s.FreqKHz, s.Call, dx.Continent, sp.Continent, MyContinent, s.TimeUtc > DateTime.UtcNow ? DateTime.UtcNow : s.TimeUtc);
    }
}
