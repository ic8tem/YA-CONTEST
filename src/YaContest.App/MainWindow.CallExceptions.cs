// YA-CONTEST — GPL-3.0-or-later
// «Questo nominativo è di…»: eccezioni dell'operatore al paese di cty.dat, dal tasto destro sul log e sulla band map.
using Avalonia.Controls;
using YaContest.Core.Contest;
using YaContest.Core.Geo;

namespace YaContest.App;

public sealed partial class MainWindow
{
    static string CallExceptionsPath => Path.Combine(Settings.ConfigDir, CallExceptions.FileName);

    /// <summary>Le eccezioni stanno in un file a parte: cty.dat si può aggiornare senza perderle.</summary>
    void AttachCallExceptions()
    {
        if (_cty == null) return;
        try { _cty.Exceptions = CallExceptions.Load(CallExceptionsPath); } catch (Exception ex) { Diagnostics.Write("Eccezioni", ex); }
    }

    /// <summary>Un log del multi-operatore ha i suoi paesi corretti, uguali su tutte le postazioni: valgono finché è aperto.</summary>
    void UseLogCountries(ContestSession s)
    {
        if (_cty == null) return;
        bool had = _cty.InLog is { Count: > 0 };   // il log nuovo è stato contato coi paesi di quello di prima
        _cty.InLog = s.Countries;
        if (had || s.Countries.Count > 0) s.Rescore();
    }

    /// <summary>Le voci del tasto destro per un nominativo: assegnargli il paese e, se c'è già, togliere l'eccezione.</summary>
    public IEnumerable<MenuItem> CallExceptionItems(string call)
    {
        if (_cty == null || string.IsNullOrWhiteSpace(call)) yield break;
        var now = _cty.Lookup(call)?.Entity.Name ?? "paese sconosciuto";
        var set = new MenuItem { Header = $"{call} è di… (ora: {now})" };
        set.Click += async (_, _) =>
        {
            var dlg = new CallExceptionDialog(_cty, call);
            if (await dlg.ShowDialog<bool>(this) && dlg.Result is { } e) CallExceptionsChanged(e.Call, e);
        };
        yield return set;
        if (_cty.Correction(call) is not { } ex) yield break;
        var del = new MenuItem { Header = $"Togli l'eccezione: {ex.Call} di nuovo come in cty.dat" };
        del.Click += (_, _) => { _cty.Exceptions?.Remove(ex.Call); CallExceptionsChanged(ex.Call, null); };
        yield return del;
    }

    /// <param name="to">Il paese scelto; null = di nuovo come in cty.dat.</param>
    void CallExceptionsChanged(string call, CallException? to)
    {
        try { _cty!.Exceptions?.Save(CallExceptionsPath); }
        catch (Exception ex) { Diagnostics.Write("Eccezioni", ex); Toast("Eccezione valida fino alla chiusura del programma, file non scritto: " + ex.Message); }
        bool shared = Services?.CountryCorrected(call.Trim().ToUpperInvariant(), to) == true;
        CountriesRescored();
        if (shared) Toast($"{call}: {_cty!.Lookup(call)?.Entity.Name ?? "paese sconosciuto"}, per tutte le postazioni");
    }

    /// <summary>Un nominativo ha cambiato paese, qui o su un'altra postazione: punti, moltiplicatori e spot si rifanno.</summary>
    public void CountriesRescored()
    {
        _session?.Rescore();
        Services?.CountriesChanged();
        RefreshAll();
    }

    public void ShowCountryNews(IReadOnlyList<string> lines) => _ = new NoticeDialog("Paesi corretti dalle altre postazioni",
        string.Join("\n", lines.Take(30)) + (lines.Count > 30 ? $"\n… e altri {lines.Count - 30}" : "")
        + "\n\nValgono per tutte le postazioni, solo in questo log. Per cambiarne uno: tasto destro sullo spot, o Ctrl+tasto destro sul QSO.").ShowDialog(this);

    /// <summary>Avvisi sul nominativo scritto: paese che non si trova e stessa stazione già a log con o senza /P, /QRP, /M, /A.</summary>
    IEnumerable<string> CallWarnings(string call)
    {
        if (_session == null) yield break;
        if (_s.UnknownCountryWarn && _session.Engine.IsUnknownCountry(call)) yield return "paese sconosciuto: controlla il nominativo";
        if (_s.CallVariantWarn && _session.Engine.WorkedVariant(Candidate(), _session.Log) is { } q) yield return $"già collegato come {q.Call} alle {q.TimeUtc:HH:mm}";
    }
}

public sealed partial class AppServices
{
    /// <summary>Un nominativo ha cambiato paese: proposte e stato degli spot si rifanno.</summary>
    public void CountriesChanged() { ResetLocCountries(); InvalidateSpotHints(); BandmapFiltersChanged(); }
}

/// <summary>Scelta del paese di un nominativo, con le zone facoltative.</summary>
public sealed class CallExceptionDialog : FormDialog
{
    readonly CtyDat _cty;
    readonly TextBox _callBox, _find, _cq, _itu;
    readonly ListBox _list = new() { Height = 260 };
    /// <summary>Quello che si è scelto.</summary>
    public CallException? Result { get; private set; }

    public CallExceptionDialog(CtyDat cty, string call) : base("Questo nominativo è di…", 560, 560)
    {
        _cty = cty;
        var ex = cty.Correction(call);
        _callBox = Row("Nominativo", Tb(ex?.Call ?? CallVariants.Base(call), true), "Vale anche con /P, /M e /QRP. Con più postazioni in rete vale per tutte, in questo log.");
        _find = Row("Cerca il paese", Tb(""), "Nome come in cty.dat (in inglese) o prefisso.");
        Wide(_list);
        _cq = Row("Zona CQ", Tb(ex?.CqZone?.ToString()), "Facoltativa: vuota = quella del paese.");
        _itu = Row("Zona ITU", Tb(ex?.ItuZone?.ToString()), "Facoltativa: vuota = quella del paese.");
        _find.TextChanged += (_, _) => Fill(null);
        Fill(ex?.Prefix ?? cty.Lookup(call)?.Entity.MainPrefix);
        Opened += (_, _) => { _find.Focus(); if (_list.SelectedItem is { } it) _list.ScrollIntoView(it); };
    }

    void Fill(string? select)
    {
        var f = (_find.Text ?? "").Trim();
        var items = _cty.Entities.Where(e => f.Length == 0 || e.Name.Contains(f, StringComparison.OrdinalIgnoreCase) || e.MainPrefix.StartsWith(f, StringComparison.OrdinalIgnoreCase))
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .Select(e => new ListBoxItem { Tag = e.MainPrefix, Content = $"{e.Name}  ({e.MainPrefix}){(e.IsWaeOnly ? "  solo WAE" : "")}   CQ {e.CqZone}  ITU {e.ItuZone}" }).ToList();
        _list.ItemsSource = items;
        _list.SelectedItem = items.FirstOrDefault(i => (string)i.Tag! == select) ?? (f.Length > 0 ? items.FirstOrDefault() : null);
    }

    static int? Zone(TextBox t) => int.TryParse(t.Text, out var z) ? z : null;
    static bool Bad(TextBox t, int max) => !string.IsNullOrWhiteSpace(t.Text) && !(Zone(t) is int z && z >= 1 && z <= max);

    protected override string? Check() =>
        (_callBox.Text ?? "").Trim() is var c && (c.Length < 3 || !c.All(ch => char.IsLetterOrDigit(ch) || ch == '/')) ? "Nominativo non valido."
        : _list.SelectedItem == null ? "Scegli il paese." : Bad(_cq, 40) ? "Zona CQ: da 1 a 40, o vuota." : Bad(_itu, 90) ? "Zona ITU: da 1 a 90, o vuota." : null;

    protected override void Apply() =>
        (_cty.Exceptions ??= new()).Set(Result = new CallException(_callBox.Text!, (string)((ListBoxItem)_list.SelectedItem!).Tag!, Zone(_cq), Zone(_itu)));
}
