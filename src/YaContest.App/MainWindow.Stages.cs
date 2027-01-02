// YA-CONTEST — GPL-3.0-or-later
// Contest a tappe o a serate: all'avvio, se la tappa del log riaperto è finita e ne comincia un'altra, un log nuovo; quello di prima resta intatto.
using YaContest.Core.Contest;

namespace YaContest.App;

public partial class MainWindow
{
    /// <summary>IC-9700: il SUB è comparso o sparito.</summary>
    public void ListenChanged() { _station.ListenChanged(); RefreshAll(); }

    /// <summary>Log scelto dall'operatore: per un giorno, all'avvio, non lo si cambia da soli.</summary>
    public bool OpenByHand(string id, string file)
    {
        if (!OpenContest(id, file)) return false;
        _s.LogByHandUtc = DateTime.UtcNow; _s.Save();
        return true;
    }

    /// <summary>Solo subito dopo la riapertura automatica dell'ultimo log, all'avvio.</summary>
    void StageAtStart()
    {
        if (!_s.NewLogPerStage || PracticeLog.Active || _session is not { ReadOnly: false } s) return;
        try
        {
            var a = ContestStages.AtStartup(s.Def, s.Log, DateTime.UtcNow, s.StartOverrideUtc, _s.LogByHandUtc);
            if (a.Action == StageAction.None) return;
            string day = a.LastQsoUtc.ToString("dd/MM/yyyy"), old = Path.GetFileName(s.FilePath);
            string next = a.NextStart is not { } st ? "" : st > DateTime.UtcNow ? $"comincia il {st:dd/MM} alle {st:HH:mm} UTC" : $"è cominciata il {st:dd/MM} alle {st:HH:mm} UTC";
            // in multi-operatore il log è di tutte le postazioni: non lo si cambia da una sola
            bool made = a.Action == StageAction.NewLog && !_s.MultiOpEnabled && NewEmptyLog("");
            var (title, text) = made
                ? ("Log nuovo per questa tappa", $"{s.Def.Name}: una tappa nuova {next}. Ho aperto un log nuovo, con gli stessi dati di stazione e la stessa categoria.\n\n"
                    + $"Il log di prima ({s.Log.Count} QSO, l'ultimo del {day}) è intatto nel file {old}: si riapre da File › Apri log.")
                : ("Log di un'altra data", $"Il log aperto è {old}: {s.Log.Count} QSO, l'ultimo del {day}." + (next.Length > 0 ? $" Una tappa nuova di {s.Def.Name} {next}." : "")
                    + "\n\nSe adesso è un'altra gara, apri un log nuovo con File › Nuovo contest: altrimenti le stazioni di allora risultano doppie e i numeri continuano.");
            Avalonia.Threading.Dispatcher.UIThread.Post(() => new NoticeDialog(title, text + "\n\nSi può spegnere nella finestra «Dati e categoria di questo contest», voce «Contest a tappe».").Show(this));
        }
        catch (Exception ex) { Diagnostics.Write("Tappe del contest", ex); }
    }
}
