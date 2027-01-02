// YA-CONTEST — GPL-3.0-or-later
// SO2R: ogni campo della finestra principale è o di riga (si scambia col fuoco) o comune alle due righe. Un campo nuovo dimenticato
// porterebbe il QSO di una radio nell'altra: qui la prova si ferma finché non si sceglie.
using System.Text.RegularExpressions;
using Xunit;

namespace YaContest.Tests;

public class EntrySlotTests
{
    /// <summary>Campi comuni alle due righe: finestra, barre, pannelli, log, avvisi. Il modo carta c'è solo nella riga della radio 1 (PaperHere).</summary>
    const string Common = """
        _afterGuide _altCombo _ampStatus _antBtn _antShown _antText _askedLoc _autoRotTimer _backup _bandBar _bandBarFor _bandNote _bandPanel _bandSeen _bandText _bandTold
        _bandmapColWidth _bandmapHidden _bandsOpen _bkBar _bkNever _bkText _cabWin _catAsking _catShown _catText _catWin _check _clock _closeAsking _closeOk
        _copyFrom _copyOn _cqNo _cqWhy _cty _defs _digital _doubtTimer _ediWin _endNote _esmBtn _esmRun _filterStatus _fitQueued _fitStrip _fk _fkeys _freq
        _grid _groupBar _groupDrawn _guide _guideWaiting _heardStatus _heardWin _holds _joinDlg _layout _line _lists _locAsking _logBox _logLock _main _map
        _meInfo _modeBtn _multWin _netBar _netButtons _netText _netWin _nrStatus _odx _offWin _openWin _other _panWin _pauseGuard _pauseNote _pttText _qtc
        _qtcRx _qtcTold _qtcTx _radioInfo _rateWin _recStatus _remoteStatus _resWarned _roBanner _rows _rowsItem _rowsLogCount _rowsQtcCount _rowsScore
        _rowsSession _row2 _rpt _rptTimer _ruleBar _ruleNote _ruleText _runBtn _s _score _scoreStatus _serials2 _session _shown _spots _station _status _tabs _tag1 _tag2 _timesPlace _title
        _toDo _toastShown _toastTimer _todoBar _todoDrawn _todoGone _todoGoneOf _told _tuneBtn _tuneTimer _txBan _txClosing _txLine _verBar _verLog _verText
        _vhfAlerts _visiting _wpmBox _wpmDown _wpmText _wpmUp _zoom
        _codeAsks _codeText _codeBtns _codeBar _codeId _codeAt
        _find _findInfo _findClose _findBar _search _found _findTimer _toPublish _publishing _addWin _addItem
        _paper _rigNow _paperKHz _paperFile _paperTold _paperBar _paperBox _paperDate _paperNrLabel _paperTime _paperNr _paperItem
        _followWait _wpmSet _netLine _firstLog _practiceBanner _rules _logRules _refLists _saidStation _voicesSaid
        """;

    static string AppDir => Path.Combine(ContestRoundsTests.Root(), "src", "YaContest.App");
    static readonly Regex Field = new(@"^    (?:(?:readonly|volatile|public|internal|private) )*(?:\([^)]*\)\??|[\w.]+(?:<.*?>)?(?:\[\])?\??) (_\w+)(?= = |;|,)");
    static readonly Regex More = new(@", (_\w+)(?= = |;|,)");

    static HashSet<string> Fields()
    {
        var all = new HashSet<string>();
        foreach (var f in Directory.GetFiles(AppDir, "MainWindow*.cs"))
        {
            bool mine = false;
            foreach (var l in File.ReadLines(f))
            {
                if (Regex.IsMatch(l, @"^public (sealed )?partial class MainWindow\b")) mine = true; else if (l.StartsWith('}')) mine = false;
                if (!mine || l.Contains("=>") && !Regex.IsMatch(l, " = .*=>") || Regex.IsMatch(l, @"^    (static|const|event|public event|using|return)\b")) continue;
                if (Field.Match(l) is not { Success: true } m) continue;
                all.Add(m.Groups[1].Value);
                foreach (Match x in More.Matches(l[(m.Index + m.Length)..])) all.Add(x.Groups[1].Value);
            }
        }
        return all;
    }

    [Fact]
    public void EveryWindowField_IsOfALineOrCommon()
    {
        var src = File.ReadAllText(Path.Combine(AppDir, "MainWindow.Lines.cs"));
        var swaps = Regex.Matches(src, @"\((_?\w+), o\.(\w+)\) = \(o\.(\w+), (_?\w+)\)").ToList();
        Assert.All(swaps, m => { Assert.Equal(m.Groups[1].Value, m.Groups[4].Value); Assert.Equal(m.Groups[2].Value, m.Groups[3].Value); });
        var line = swaps.Select(m => m.Groups[1].Value).ToList();
        Assert.Equal(line.Count, line.Distinct().Count());                       // scambiato due volte tornerebbe com'era
        var common = Common.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var fields = Fields();
        Assert.True(fields.Count > 150, $"trovati solo {fields.Count} campi: è cambiata la forma del sorgente");
        Assert.Empty(line.Intersect(common));
        Assert.Empty(fields.Except(line).Except(common));                        // nuovo: riga (MainWindow.Lines.cs) o comune (qui sopra)?
        Assert.Empty(common.Except(fields));
        Assert.Empty(line.Except(fields).Except(new[] { "Stack" }));             // proprietà
    }
}
