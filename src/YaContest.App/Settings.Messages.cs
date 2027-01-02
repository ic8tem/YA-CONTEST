// YA-CONTEST — GPL-3.0-or-later
// Messaggi in uso: quelli generali stanno in impostazioni.json come sempre; le serie dei contest e i profili degli operatori in
// messaggi.json. Così una versione 0.9.x, che non li conosce, non li cancella e ritrova i messaggi generali come li ha lasciati.
using System.Text.Json.Serialization;
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Core.Data;

namespace YaContest.App;

public sealed partial class Settings
{
    static readonly SettingsFile MsgDisk = new(Path.Combine(ConfigDir, "messaggi.json"), t => MessageStore.Parse(t) != null);
    static readonly Lazy<string?> MsgRead = new(() => MsgDisk.Load(TimeSpan.FromSeconds(3), DateTime.UtcNow));

    MessageStore? _messages;
    bool _msgFile;   // il file c'è: da qui si scrive anche se le serie sono tornate vuote
    /// <summary>Serie dei contest e profili degli operatori. Per cambiarli si lavora su una copia e si rimette tutta: la voce li legge da un altro thread.</summary>
    [JsonIgnore]
    public MessageStore Messages
    {
        get
        {
            if (_messages is { } m) return m;
            try { _msgFile = MsgRead.Value != null; if (MsgRead.Value is { } t) return _messages = MessageStore.Parse(t) ?? new(); }
            catch (Exception ex) { Diagnostics.Write("Lettura delle serie di messaggi", ex); }
            return _messages = new();
        }
        set => _messages = value;
    }

    /// <summary>Contest e operatore di cui si usano i messaggi (cambiano a trasmissione finita).</summary>
    [JsonIgnore] public MessageUse InUse { get; } = new();

    /// <summary>L'operatore di cui caricare il profilo: quello di OPON, o chi è di turno dove ognuno usa il suo nominativo. Vuoto = messaggi generali.</summary>
    [JsonIgnore] public string MessageOperator => OwnCalls ? Station.Call : CurrentOperator;
    [JsonIgnore] public OperatorProfile? ProfileNow => Messages.Operator(InUse.Operator);

    /// <summary>Velocità del CW in uso: quella dell'operatore, se nel suo profilo c'è; PagSu e PagGiù cambiano quella.</summary>
    [JsonIgnore]
    public int WpmNow
    {
        get => ProfileNow is { CwWpm: > 0 } p ? Math.Clamp(p.CwWpm, 10, 60) : CwWpm;
        set { if (ProfileNow is { CwWpm: > 0 } p) p.CwWpm = value; else CwWpm = value; }
    }

    // ------------------------------------------------------------------ il messaggio di un tasto
    // serie S&P facoltativa: «SP.CW.F2», «SP.RTTY.F2», «SP.F2»; un tasto vuoto è quello di RUN
    /// <summary>Macro CW o RTTY in uso, e da quale serie viene.</summary>
    public MessagePick Pick(string group, int k, bool run) => MessageChoice.Text($"{group}.F{k}", run, Macros, Messages.Contest(InUse.Contest), ProfileNow);
    public string MacroFor(string group, int k, bool run) => Pick(group, k, run).Text;
    /// <summary>Numero del tasto vocale in uso (oltre 100 = versione S&amp;P), per <see cref="VoiceFor"/> e PlayVoice.</summary>
    public int VoiceKey(int k, bool run)
    {
        var name = MacroSeries.VoiceName(k); var c = Messages.Contest(InUse.Contest);
        return (StationVoiceNow is { Own: true } st ? st.Key(name, run, Voice, c) : MessageChoice.VoiceKey(name, run, Voice, c)) == name ? k : k + MacroSeries.SpVoice;
    }
    public VoiceMessage? VoiceFor(int k) => VoicePick(k).Message;
    public (MessageSource From, VoiceMessage? Message) VoicePick(int k) => StationVoiceNow is { Own: true } st
        ? st.Pick(MacroSeries.VoiceName(k), Voice, Messages.Contest(InUse.Contest)) : MessageChoice.Voice(MacroSeries.VoiceName(k), Voice, Messages.Contest(InUse.Contest));

    /// <summary>Cartella con la voce dell'operatore; "" = nessuna.</summary>
    [JsonIgnore] public string VoiceFolderNow => OperatorVoice.Folder(ProfileNow?.VoiceFolder, WavDir);
    /// <summary>File WAV del tasto vocale, per esteso, con la voce di chi opera se c'è; "" se non ne ha.</summary>
    public string VoicePath(int k) => VoiceFileOf(k).Path;
    /// <summary>Lo stesso, e di chi è se è di un'altra stazione: allora non si trasmette.</summary>
    public VoiceFile VoiceFileOf(int k)
    {
        if (StationVoiceNow is { } st) return st.File(MacroSeries.VoiceName(k), Voice, Messages.Contest(InUse.Contest), WavFile);
        var v = VoiceFor(k);
        return new(OperatorVoice.File(WavFile((v?.WavPath ?? "").Trim()), MacroSeries.VoiceName(k), v?.Composed == true, VoiceFolderNow, File.Exists));
    }

    // ------------------------------------------------------------------ che cosa c'è scritto in una serie (anche se adesso non si usa)
    /// <summary>«di questo contest», «di IK0ABC», «generale», dopo la parola «messaggio».</summary>
    public string SourceName(MessageSource from) => from switch { MessageSource.Contest => "di questo contest", MessageSource.Operator => "di " + InUse.Operator, _ => "generale" };
    string IdOf(MessageSource from) => from == MessageSource.Operator ? InUse.Operator : InUse.Contest;

    public string OwnText(MessageSource from, string key) => (from switch
    {
        MessageSource.Contest => Messages.Contests.GetValueOrDefault(InUse.Contest)?.Macros,
        MessageSource.Operator => Messages.Operators.GetValueOrDefault(Messages.KeyOf(InUse.Operator))?.Macros,
        _ => Macros,
    })?.GetValueOrDefault(key) ?? "";

    public VoiceMessage? OwnVoice(MessageSource from, string key) =>
        (from == MessageSource.Contest ? Messages.Contests.GetValueOrDefault(InUse.Contest)?.Voice : Voice)?.GetValueOrDefault(key);

    /// <summary>Scrive un testo in una serie. Vuoto: nei messaggi generali di S&amp;P, e nelle altre serie, il tasto si toglie.</summary>
    public void SetText(MessageSource to, string key, string text)
    {
        if (to != MessageSource.General) { var m = Messages.Clone(); m.SetText(to, IdOf(to), InUse.ContestName, key, text); Messages = m; }
        else if (key.StartsWith(MacroSeries.Sp) && string.IsNullOrWhiteSpace(text)) Macros.Remove(key);
        else Macros[key] = text;
    }

    public void SetVoice(MessageSource to, string key, VoiceMessage v)
    {
        if (to == MessageSource.Contest) { var m = Messages.Clone(); m.SetVoice(InUse.Contest, InUse.ContestName, key, v); Messages = m; }
        else if (key.StartsWith(MacroSeries.Sp) && v.IsEmpty) Voice.Remove(key);
        else Voice[key] = v;
    }

    // ------------------------------------------------------------------ file
    void SaveMessages(bool wait)
    {
        if (_messages is not { } m || !_msgFile && m.IsDefault) return;   // mai usate: niente file
        _msgFile = true;
        var text = m.ToText();
        if (!wait) MsgDisk.Save(text);
        else if (MsgDisk.SaveNow(text) is { } ex) Diagnostics.Write("Salvataggio delle serie di messaggi", ex);
    }

    /// <summary>messaggi.json rotto o occupato: che cosa è successo, da dire all'avvio. Null se si è letto bene o non c'è.</summary>
    public static string? MessagesProblem()
    {
        _ = MsgRead.Value;
        var now = MsgDisk.FromGoodCopy ? "Ho ripreso quelli dell'ultimo avvio riuscito." : "Per ora si usano solo i messaggi generali.";
        return MsgDisk.State switch
        {
            SettingsRead.Broken => "Il file con i messaggi dei contest e degli operatori (messaggi.json) è rovinato e non si legge. " + now + " I messaggi generali e i log non sono stati toccati."
                + (MsgDisk.BrokenCopy.Length > 0 ? "\n\nIl file rovinato è stato messo da parte: " + MsgDisk.BrokenCopy : ""),
            SettingsRead.Busy => "Un altro programma tiene occupato il file con i messaggi dei contest e degli operatori (messaggi.json). " + now + " Se li cambi adesso non si salvano: chiudi YA-CONTEST e riaprilo fra poco.",
            _ => null,
        };
    }
}
