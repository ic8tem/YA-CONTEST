// YA-CONTEST — GPL-3.0-or-later
// Messaggi vocali che dicono il progressivo: il numero è quello del QSO in corso, prenotato prima di parlare. Registrazione guidata.
using Avalonia.Controls;
using YaContest.Core.Audio;
using YaContest.Core.Contest;

namespace YaContest.App;

public partial class MainWindow
{
    /// <summary>
    /// Uno o più tasti vocali di fila. Se dicono il progressivo si prenota prima il numero, come per le macro CW con «#»: quello che
    /// si sente è quello che va nel log, anche con più postazioni.
    /// </summary>
    /// <param name="keys">Tasti della serie in uso (<see cref="Vk"/>).</param>
    /// <param name="label">Che cosa scrivere nella barra; null = niente.</param>
    /// <returns>Il messaggio partito; null se aspetta ancora il numero dalla principale.</returns>
    TxAttempt? SendVoice(int[] keys, string? label = null)
    {
        bool number = Services is { } sv && keys.Any(sv.SaysNumber);
        TxAttempt? tx = null;
        void Go()
        {
            var q = Candidate();
            int nr = number ? NumberToSay(q.SentNr) : 0;
            if (label != null) _txLine.Text = nr > 0 ? $"{label} {SpokenNumber.Text(nr, _s.CwSerialLeadingZeros)}" : label;
            tx = NoteTx(Services?.PlayVoice(keys, q.Call, nr));
        }
        if (number && CallText.Trim().Length >= 3) WithSerial(Go); else Go();
        return tx;
    }

    /// <summary>Il numero da dire; 0 se questo contest, da questa stazione, non lo manda.</summary>
    int NumberToSay(int nr) => _session is { } s && SpokenNumber.InExchange(s.Engine, _mode) ? nr : 0;

    /// <summary>Impostazioni › Registra la voce…: c'è se non è esclusa (finestra delle macro, sezione Fonia).</summary>
    MenuItem VoiceGuideItem()
    {
        var it = new MenuItem { Header = "Registra la voce…", IsVisible = _s.VoiceGuideOn };
        it.Click += async (_, _) => { await OpenVoiceGuide(this); RefreshRadio(); _call.Focus(); };
        it.AttachedToVisualTree += (_, _) => it.IsVisible = _s.VoiceGuideOn;
        return it;
    }

    /// <summary>La registrazione guidata; mai mentre si trasmette o col CQ automatico acceso.</summary>
    public async Task OpenVoiceGuide(Window owner)
    {
        if (Services is not { } sv) return;
        if (sv.VoiceGuideBlocked() is { Length: > 0 } why) { Toast(why); return; }
        await new VoiceGuideWindow(_s, sv).ShowDialog(owner);
    }
}
