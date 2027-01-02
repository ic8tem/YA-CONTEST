// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore: QTC del WAE condivisi, regole di trasmissione dalla definizione del contest, messaggi in coda.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly TransmitHold _txHold = new();
    QtcShare? _qtcShare;
    ContestSession? _qtcSession;

    /// <summary>Regole di trasmissione secondo la categoria scelta nella definizione del contest.</summary>
    public static InterlockRules RulesForContest(ContestDefinition def, string category) => InterlockDefinition.For(def, category);

    // ------------------------------------------------------------------ «TX VIETATO»
    /// <summary>La regola vieta a questa postazione di trasmettere sulla banda e nel modo in cui è; null = si può.</summary>
    public TxBan? Ban { get; private set; }
    (string Band, YaContest.Core.Model.Mode Mode) _banAt;

    /// <summary>Una volta al secondo.</summary>
    void MultiOpTick()
    {
        if (_link == null) return;
        UpdateTxBan(); UpdateNetBar(); SendStatus(); ShowLine(); HomeTick(_link);
    }

    /// <summary>Banda o modo cambiati: il riquadro non aspetta il secondo dopo.</summary>
    public void RadioMoved() { ApplyPttTimes(); AntennaByHand(); if (_link != null && _banAt != (_w.RadioBand, _w.CurrentMode)) UpdateTxBan(); }

    void UpdateTxBan()
    {
        _banAt = (_w.RadioBand, _w.CurrentMode);
        Ban = _link is { } l ? TxBan.From(l.Rules, l.Check(_banAt.Band, _s.MultiOpTx, MultNow(), _banAt.Mode), _banAt.Band, _banAt.Mode) : null;
        _w.ShowTxBan(_s.TxBanBanner ? Ban : null);
    }

    /// <summary>Stazione mult: il nominativo nel campo è un moltiplicatore nuovo? Null = campo vuoto, o questa è la run.</summary>
    bool? MultNow() => _s.MultiOpTx == 2 && _w.EntryCall.Length >= 3 && _w.LastEvaluation is { } ev ? ev.NewMults.Count > 0 : null;

    /// <summary>Tastiera CW o RTTY aperta prima di cambiare banda: il permesso era di quella di prima.</summary>
    bool TypingBanned()
    {
        if (Ban is not { BreaksRule: true } b) return false;
        _w.Toast("TX vietato: " + b.Text(DateTime.UtcNow));
        return true;
    }

    // ------------------------------------------------------------------ rete caduta, postazione principale che cambia
    DateTime? _clashFrom;   // prima caduta di rete da quando il programma è acceso
    readonly HashSet<string> _clashTold = new();
    List<SerialClash> _clashes = new();

    void WatchNetwork(PeerLink link)
    {
        link.MasterMoved += m => Ui(() =>
        {
            if (_link != link) return;
            _s.MultiOpHost = m.Host; _s.MultiOpPort = m.Port; _s.Save();
            _w.Toast($"Multi-op: la postazione principale ora è {m.Station} ({m.Host})");
        });
        link.JoinAsked += d => Ui(() => { if (_link == link && link.JoinPending == d) _w.AskJoin(d, link.MasterStation, () => link.JoinPending == d, c => OnJoinChoice(link, d, c)); });
        WatchEntry(link);
        link.TxLeaseLost += why => Ui(() => { if (_link == link) { AbortTx(); _w.TxLost(why); } });
        int before = 0;
        link.PeersChanged += p => { if (p.Count < before) Ui(() => _clashFrom ??= DateTime.UtcNow.AddMinutes(-1)); before = p.Count; };   // principale: una secondaria è caduta
        link.SyncCompleted += _ => Ui(() => { if (_link == link) CheckSerialClashes(link); });
    }

    // ------------------------------------------------------------------ linea cifrata e da altre case
    void ShowLine() => _w.ShowNetLine(_s.NetLineShow ? _link?.LineText ?? "" : "");

    /// <summary>«cifrato, 45 ms»; vuoto = non collegata direttamente a questa, o non la si vuole vedere.</summary>
    public string LineOf(string station) => _s.NetLineShow ? _link?.LineOf(station)?.ToString() ?? "" : "";

    /// <summary>Porta aperta per internet (0 = spenta), tentativi respinti, minuti che restano per un PC nuovo.</summary>
    public (int Port, int Rejected, int NewMinutes) InternetState => _link is { InternetPort: > 0 } l ? (l.InternetPort, l.Rejected, (int)Math.Ceiling(l.NewAllowedFor?.TotalMinutes ?? 0)) : default;

    /// <summary>Apre o chiude i dieci minuti in cui un PC mai visto può chiedere di entrare da internet.</summary>
    public void LetNewIn() { if (_link is { } l) l.LetNewIn(l.NewAllowedFor == null ? TimeSpan.FromMinutes(10) : TimeSpan.Zero); }

    /// <summary>Il pulsante che riapre la trasmissione quando la linea con la principale di un'altra casa è caduta.</summary>
    (string, Action?) AloneButton(PeerLink l) => ("Trasmetti lo stesso", l.TxStopped ? () => { l.AllowAlone(); UpdateNetBar(); } : null);
    static string AloneNote(PeerLink l) => l.TxStopped ? ". TX fermo: non si sa chi trasmette" : "";

    // ------------------------------------------------------------------ parola segreta e PC di fiducia
    bool _wordStaysEmpty;   // diventata principale di una rete senza parola: crearla adesso taglierebbe fuori le altre in gara

    /// <summary>La chiave di questo PC (creata la prima volta), i PC di fiducia e, sulla principale, la parola segreta se non c'è.</summary>
    (PeerIdentity?, PeerTrust?) NetKeys()
    {
        try
        {
            bool word = _s.MultiOpMaster && _s.MultiOpSecret.Length == 0 && !_wordStaysEmpty, key = PeerIdentity.Load(_s.MultiOpKey) == null;
            if (key) _s.MultiOpKey = PeerIdentity.NewKey();
            if (word) _s.MultiOpSecret = PeerWord.New();
            if (key || word) { _s.Save(); Diagnostics.Apply(_s); }   // prima di usarle: da qui in poi il registro le toglie
            if (word) _w.Toast("Multi-op: creata la parola segreta della rete. Gli altri PC chiedono di entrare e si accettano qui");
            var trust = new PeerTrust(_s.MultiOpTrusted);
            trust.Changed += () => Ui(() => { _s.MultiOpTrusted = trust.All; _s.Save(); });
            return (PeerIdentity.Load(_s.MultiOpKey), trust);
        }
        catch (System.Security.Cryptography.CryptographicException ex) { Diagnostics.Write("Multi-op, chiavi", ex); return (null, null); }   // resta la parola, come nelle versioni vecchie
    }

    void WatchEntry(PeerLink link)
    {
        link.QuestionChanged += _ => Ui(() => { if (_link == link) UpdateNetBar(); });
        link.SecretReceived += w => Ui(() =>
        {
            if (_link != link) return;
            _s.MultiOpSecret = w; _s.Save(); Diagnostics.Apply(_s);
            _w.Toast("Multi-op: questo PC è entrato in rete, parola segreta ricevuta e salvata");
        });
    }

    /// <summary>Le domande sull'ingresso in rete; falso = nessuna.</summary>
    bool EntryBar(PeerLink l)
    {
        if (l.JoinRequest is { } q)
        {
            void Reply(bool ok) { if (l.JoinRequest is { } n && n.Station == q.Station && n.Code == q.Code) n.Reply(ok); }
            var who = q.Station + (q.Call.Length == 0 ? "" : string.Equals(q.Call, l.Options.LogCall, StringComparison.OrdinalIgnoreCase) ? $" ({q.Call})" : $" (ATTENZIONE, altro nominativo: {q.Call})");
            if (q.Internet) who += " da internet";
            if (q.PlainAgain) _w.ShowNetBar($"{who} prima si collegava cifrato e adesso no: ha una versione più vecchia?", ("Sì, fallo entrare", () => Reply(true)), ("Rifiuta", () => Reply(false)));
            else if (q.KeyChanged) _w.ShowNetBar($"{who} si presenta con una chiave diversa da quella di prima" + (q.Code.Length > 0 ? $", codice {q.Code}" : "") + ": è lo stesso PC, reinstallato?", ("È lo stesso PC", () => Reply(true)), ("Rifiuta", () => Reply(false)));
            else _w.ShowNetBar($"{who} chiede di entrare in rete: su quel PC si legge il codice {q.Code}?", ("Accetta", () => Reply(true)), ("Rifiuta", () => Reply(false)));
        }
        else if (l.CodeToConfirm) _w.ShowNetBar($"Chiesto di entrare in rete: senti a voce il codice che si legge sulla postazione principale. Qui è {l.JoinCode}", ("È lo stesso", () => l.ConfirmCode(true)), ("È diverso", () => l.ConfirmCode(false)));
        else if (l.JoinCode is { Length: > 0 } code) _w.ShowNetBar($"Chiesto di entrare in rete: sulla postazione principale controlla il codice {code} e premi Accetta");
        else if (l.Refused is { Length: > 0 } why && (_s.NetDownBar || l.WaitsForOperator || l.TxStopped))
            _w.ShowNetBar($"Non collegato: {why}. Si continua a registrare qui" + AloneNote(l),
                l.MasterKeyAlarm.Length > 0 ? ("È lo stesso PC", l.AcceptMasterKey) : ("Chiedi di nuovo", l.WaitsForOperator ? l.Retry : null), AloneButton(l));
        else return false;
        return true;
    }

    string _notJoined = "";   // collegamento lasciato perdere perché il log era diverso

    void OnJoinChoice(PeerLink link, LogDifference d, JoinChoice c)
    {
        if (_link != link) return;
        switch (c)
        {
            case JoinChoice.Merge: link.Join(); break;
            case JoinChoice.NewLog: _w.NewEmptyLog(d.Theirs.Call); break;   // aprendolo il collegamento riparte
            default:
                StopLink();
                _linkWaits = true;   // aprendo un altro log si riprova
                _notJoined = link.MasterStation;
                UpdateNetBar();
                break;
        }
    }

    /// <summary>QSO riuniti dopo una caduta di rete: progressivi uguali fra postazioni diverse si dicono, e non si cambiano.</summary>
    void CheckSerialClashes(PeerLink l)
    {
        if (_w.Session is not { } s || _clashFrom is not { } from || !s.Def.Sent.Values.Any(x => x.Contains("serial"))) return;
        _clashes.AddRange(SerialClashes.Find(l.Log.Snapshot(), s.SerialPerBand, from).Where(c => _clashTold.Add(s.FilePath + "|" + c)));
        UpdateNetBar();
    }

    string _otherDefsOk = "";   // postazione con regole diverse già detta

    /// <summary>La striscia in alto: una cosa alla volta, la più urgente.</summary>
    void UpdateNetBar()
    {
        var l = _link;
        if (l?.DownSinceUtc is { } d) _clashFrom = _clashFrom is { } c && c < d ? c : d;
        if (l?.Rival is { } r)
            _w.ShowNetBar($"Due postazioni principali: {(r.Station.Length > 0 ? r.Station : "un'altra")} lo è diventata" + (r.SinceUtc is { } t ? $" alle {t:HH:mm}" : "") + " mentre questa era scollegata",
                ("Diventa secondaria", r.Host.Length > 0 ? () => BecomeSecondary(r) : null), ("Resta principale", () => { l.KeepMaster(); SaveLinkLog(); UpdateNetBar(); }));
        else if (l != null && EntryBar(l)) { }
        else if (l?.DownSinceUtc is { } since && (_s.NetDownBar || l.TxStopped) && DateTime.UtcNow - since > TimeSpan.FromSeconds(5))
            _w.ShowNetBar($"Rete caduta dalle {since:HH:mm}: {(l.MasterStation.Length > 0 ? l.MasterStation : "la postazione principale")} non risponde. Si continua a registrare qui" + AloneNote(l),
                ("Diventa principale", () => _w.AskBecomeMaster(l.MasterStation, since, BecomeMaster)), AloneButton(l));
        else if (l == null && _notJoined.Length > 0)
            _w.ShowNetBar($"Non collegato a {_notJoined}: il log di qui non è quello della rete", ("Collega", StartLink));
        else if (QtcSenderNotice(l) is { Length: > 0 } qn)
            _w.ShowNetBar(qn, ("Scegli", () => ChooseQtcSender()), ("Più tardi", () => { _qtcLater = qn; UpdateNetBar(); }));
        else if (l != null && CountryBar()) { }
        else if (_clashes.Count > 0)
            _w.ShowNetBar(_clashes.Count == 1 ? "Un progressivo ripetuto fra postazioni mentre la rete era caduta" : $"{_clashes.Count} progressivi ripetuti fra postazioni mentre la rete era caduta",
                ("Vedi", () => { var list = _clashes; _clashes = new(); UpdateNetBar(); _w.ShowSerialClashes(list); }));
        else if (l is { OtherDefsAt: { Length: > 0 } at } && at != _otherDefsOk)
            _w.ShowNetBar($"{at} ha regole del contest diverse da quelle di qui: punti e moltiplicatori possono non tornare. Su tutti i PC: Aiuto › Regole dei contest",
                ("Va bene così", () => { _otherDefsOk = at; UpdateNetBar(); }));
        else if (BandsShared() is { Key.Length: > 0 } sh && sh.Key != _s.SharedBandsOk)
            _w.ShowNetBar(sh.Text, ("Va bene così", () => { _s.SharedBandsOk = sh.Key; _s.Save(); UpdateNetBar(); }));
        else _w.ShowNetBar("");
    }

    void SaveLinkLog() => _linkSaver?.Flush();

    /// <summary>
    /// QSO arrivati dalle altre postazioni: nel log locale, senza rimandarli in rete. In un log intero che si sincronizza sono migliaia:
    /// entrano a gruppi, e fra un gruppo e l'altro passano i tasti. Il file condiviso lo scrive <see cref="PeerLogSaver"/>.
    /// </summary>
    void QsosFromNetwork(PeerLink l, ContestSession s, QsoShare share)
    {
        var queue = new System.Collections.Concurrent.ConcurrentQueue<string>();
        int posted = 0;
        void Post(Avalonia.Threading.DispatcherPriority p)
        {
            if (Interlocked.Exchange(ref posted, 1) == 0) Avalonia.Threading.Dispatcher.UIThread.Post(Take, p);
        }
        void Take()
        {
            Volatile.Write(ref posted, 0);
            try
            {
                if (_link != l) return;   // nel frattempo si è aperto un altro log: questi entrano riaprendo quello
                bool had = s.Log.Count > 0;
                if (share.Remote(queue, TimeSpan.FromMilliseconds(40)) is { } ex) Diagnostics.Write("Multi-op QSO", ex);
                if (had && s.Log.Count == 0) { l.ResetSerials(); _w.DropSpareSerials(); }
                _linkSaver?.Touch();
            }
            catch (Exception ex) { Diagnostics.Write("Multi-op QSO", ex); }
            if (!queue.IsEmpty) Post(Avalonia.Threading.DispatcherPriority.Background);
        }
        l.QsoChanged += c => { queue.Enqueue(c.Gid); Post(Avalonia.Threading.DispatcherPriority.Normal); };
    }

    /// <summary>Questa postazione prende il posto della principale che non risponde; le altre la trovano dall'annuncio in rete.</summary>
    void BecomeMaster()
    {
        if (_link is not { IsMaster: false, IsConnected: false, DownSinceUtc: not null } l) return;   // nel frattempo la rete è tornata, o la principale c'è e dice di no
        l.Log.Term++; _wordStaysEmpty = _s.MultiOpSecret.Length == 0;
        ChangeRole(true);
    }

    void BecomeSecondary(DiscoveredMaster m)
    {
        _s.MultiOpHost = m.Host; _s.MultiOpPort = m.Port;
        ChangeRole(false);
    }

    void ChangeRole(bool master)
    {
        SaveLinkLog();
        _s.MultiOpMaster = master; _s.Save();
        _w.ClearSerialReservation();
        StopLink(); StartLink();
        UpdateNetBar();
    }

    // ------------------------------------------------------------------ più operatori: il CQ automatico aspetta il QSO di un altro
    readonly QsoTrack _qsoTrack = new();
    string _cqYieldedTo = "";

    /// <summary>Perché il CQ automatico deve aspettare un'altra postazione; null = può partire.</summary>
    public string? CqWaitsQso()
    {
        if (!_s.CqYields || _link?.CqWaitsFor(_w.CurrentBand, _s.MultiOpTx, _w.CurrentMode) is not { } o) return null;
        return o.Call.Length > 0 ? $"CQ: aspetto, {o.Station} è in QSO con {o.Call}" : $"CQ: aspetto, {o.Station} sta trasmettendo";
    }

    /// <summary>Un'altra postazione ha cominciato un QSO a voce o col tasto, senza chiedere il permesso: il CQ in aria qui si ferma, una volta per QSO.</summary>
    void OnPeerStatus(PeerLink l, StationStatus st)
    {
        if (st.QsoCall.Length == 0) { if (_cqYieldedTo == st.Station) _cqYieldedTo = ""; return; }
        if (_link != l || !l.CallingCq || _cqYieldedTo == st.Station || CqWaitsQso() == null) return;
        _cqYieldedTo = st.Station;
        PreemptCq(l, st.Station);
    }

    void PreemptCq(PeerLink l, string who)
    {
        bool one = l.Rules.SingleOperator;
        if (!one && !_s.CqYields) return;
        _w.CqPreempted(who, one); AbortTx();
    }

    // ------------------------------------------------------------------ singolo operatore con due PC: il QSO vince sul CQ
    enum TxKind { Message, Cq, Tune }
    /// <summary>Che cosa si sta mandando: segue il messaggio nelle sue attese, anche su altri thread.</summary>
    readonly AsyncLocal<TxKind> _txKind = new();
    bool? TxIsCq => _txKind.Value switch { TxKind.Cq => true, TxKind.Message => false, _ => null };
    const double WaitTurnSec = 30;
    readonly SemaphoreSlim _txTurn = new(1, 1);

    /// <summary>Quello che si manda fino a Dispose è un CQ: un messaggio di QSO dell'altra radio può interromperlo.</summary>
    public IDisposable AsCq() { _txKind.Value = TxKind.Cq; return new EndCq(this); }
    sealed record EndCq(AppServices S) : IDisposable { public void Dispose() => S._txKind.Value = TxKind.Message; }

    /// <summary>Messaggio messo in coda dietro quello in aria: se è di un QSO, da adesso il CQ davanti non si interrompe più.</summary>
    void QueuedTx()
    {
        if (_link is { } l && TxIsCq == false) _ = l.RequestTransmitAsync(_w.CurrentBand, _s.MultiOpTx, null, _w.CurrentMode, false);
    }

    /// <summary>Permesso di trasmettere. Un messaggio di QSO aspetta la fine del CQ dell'altra radio (con un operatore solo, di qualunque messaggio); Esc lo toglie dall'attesa.</summary>
    async Task<TxDecision> AskTxAsync(PeerLink l, bool? newMult)
    {
        int gen = Volatile.Read(ref _txGen);
        YaContest.Core.Contest.TxPlace Here() => new(_w.CurrentBand, SplitTxKHz ?? _w.FreqKHz, _w.CurrentMode);
        var from = Here();   // in attesa la radio è libera di spostarsi: il messaggio vale solo per dove è stato premuto
        bool Left() => from.Left(Here(), If12Active);
        Task<TxDecision> Ask() => l.RequestTransmitAsync(_w.CurrentBand, _s.MultiOpTx, newMult, _w.CurrentMode, TxIsCq);
        var d = await Ask().ConfigureAwait(false);
        if (!d.Wait) return d;
        _txHold.Leave(() => SetAmpTx(false));   // in attesa non si trasmette: amplificatore e band map restano liberi
        await _txTurn.WaitAsync().ConfigureAwait(false);   // due messaggi in attesa partono nell'ordine in cui sono stati premuti
        try
        {
            Ui(() => _w.Toast($"In attesa: l'altra radio ({d.By}) sta trasmettendo. Parte da solo quando finisce, Esc lo toglie"));
            Ui(() => { _qsoTrack.Waiting = true; SendStatus(); });   // in QSO già adesso: il CQ automatico dell'altro non riparte
            var end = DateTime.UtcNow.AddSeconds(WaitTurnSec);
            d = await YaContest.Core.MultiOp.CqTurn.WaitAsync(d, () => Left() ? Task.FromResult(TxDecision.Deny(YaContest.Core.Contest.TxPlace.MovedText)) : Ask(), l.OnAir,
                by => gen != Volatile.Read(ref _txGen) ? "Messaggio tolto dall'attesa" : DateTime.UtcNow >= end ? $"L'altra radio ({by}) trasmette ancora: messaggio non mandato" : null).ConfigureAwait(false);
            // in attesa anche il MAIN della IC-9700 può aver cambiato banda: finché è in dubbio la banda a schermo resta quella di prima
            return await YaContest.Core.MultiOp.CqTurn.RecheckAsync(d, async () => Left() ? YaContest.Core.Contest.TxPlace.MovedText : await MainProblemAsync().ConfigureAwait(false),
                () => { if (_txHold.Count == 0) l.ReleaseTransmit(); }).ConfigureAwait(false);   // permesso appena avuto e non usato
        }
        finally { _txHold.Enter(() => SetAmpTx(true)); Ui(() => _qsoTrack.Waiting = false); _txTurn.Release(); }
    }

    // ------------------------------------------------------------------ postazioni in rete: stato, messaggi, nominativi passati
    (string, YaContest.Core.Model.Mode, double, bool, bool, int, (string, string, string)) _statusSent;
    DateTime _statusUtc;

    /// <summary>Banda, frequenza, RUN o S&amp;P, TX e QSO in corso di questa postazione: quando cambiano, e comunque ogni 15 secondi.</summary>
    void SendStatus()
    {
        if (_link is not { } l) return;
        var bands = _w.ChosenBands;
        var qso = _qsoTrack.Update(DateTime.UtcNow, _w.EntryCall, _w.FreqKHz, Transmitting && !l.CallingCq && !Tuning);
        var now = (CurrentBand: _w.RadioBand, _w.CurrentMode, Math.Round(_w.FreqKHz, 1), _w.IsRunMode, Transmitting, _s.MultiOpTx, (string.Join(",", bands ?? new()), qso, QtcOnAir));
        if (now == _statusSent && (DateTime.UtcNow - _statusUtc).TotalSeconds < 15) return;
        _statusSent = now; _statusUtc = DateTime.UtcNow;
        l.UpdateStatus(new StationStatus
        {
            Operator = _s.OperatorNow, Band = now.CurrentBand, Mode = now.CurrentMode, FreqKHz = now.Item3, Run = now.IsRunMode, Transmitting = now.Transmitting, QsoCall = qso, QtcTo = QtcOnAir,
            Tx = _s.MultiOpTx, Role = _s.MultiOpTx == 2 ? TxRole.Mult : TxRole.Run, Bands = bands,
        });
    }

    /// <summary>Le altre postazioni con bande anche nostre: solo un avviso, non blocca niente.</summary>
    StationBands.SharedBands BandsShared() => _link is { } l
        ? StationBands.Shared(l.Station, _w.ChosenBands, l.Peers.Select(p => (p.Station, p.Bands)), _w.Session?.Def.Bands ?? new()) : StationBands.SharedBands.None;

    public List<StationRow> Stations() => _link is { } l ? StationRow.Build(l.Station, l.Peers, l.Holders, l.Log.Snapshot()) : new();

    /// <summary>Messaggi mandati e ricevuti da quando il programma è acceso.</summary>
    public List<PeerChatMessage> NetMessages { get; } = new();
    public string NetStation => _link?.Station ?? "";

    void NetMessage(PeerLink l, PeerChatMessage m)
    {
        if (string.Equals(m.From, l.Station, StringComparison.OrdinalIgnoreCase)) return;   // la principale rivede anche i suoi
        NetMessages.Add(m);
        if (m.Pass is { } p) _w.SpotsPanel.Add(PassedSpot(p, m.From));
        if (!_w.ShowNetMessage()) _w.Toast(m.Line(l.Station)[6..]);
    }

    /// <summary>Messaggio a tutti (<paramref name="to"/> vuoto) o a una postazione; senza rete parte appena torna. Falso se il multi-operatore è spento.</summary>
    public bool SendChat(string text, string to = "", PassedCall? pass = null)
    {
        if (_link is not { } l) return false;
        l.SendChat(text, to, pass);
        NetMessages.Add(new PeerChatMessage(DateTime.UtcNow, l.Station, to, text, pass));
        _w.ShowNetMessage(open: false);
        return true;
    }

    /// <summary>Passa il nominativo nel campo e la frequenza a un'altra postazione; restituisce perché no, null se è andato.</summary>
    public string? PassCall(string to)
    {
        var call = _w.EntryCall;
        if (call.Length < 3) return "Scrivi prima il nominativo nel log";
        var p = new PassedCall(call, _w.FreqKHz, _w.CurrentMode);
        return SendChat(p.ToString(), to, p) ? null : "Multi-operatore spento";
    }

    static SpotItem PassedSpot(PassedCall p, string from) => new(p.FreqKHz, p.Call.ToUpperInvariant(), from, "passato da " + from, DateTime.UtcNow, NormalizeSpotMode(p.Mode.ToString()));

    /// <summary>Come un clic sullo spot: un QSO completo nei campi non si perde (MayLeaveQso).</summary>
    public void GoToPassed(PassedCall p, string from) => GoToSpot(PassedSpot(p, from));

    /// <summary>Nome dell'altra postazione che ha registrato il QSO; null se è di questa o non si sa.</summary>
    public string? OtherStationOf(Qso q) => _link is { } l && l.Log.GidOf(q.Id) is { } g && l.Log.Get(g)?.Origin is { Length: > 0 } o && !o.Equals(l.Log.Station, StringComparison.OrdinalIgnoreCase) ? o : null;

    void LinkNotWritten(Exception ex)
    {
        Diagnostics.Write("Multi-op", ex);
        _w.Toast("Multi-op: QSO delle altre postazioni non scritti su disco (" + ex.Message + "). Si riprova riaprendo il log");
    }

    // ------------------------------------------------------------------ QTC: li manda una postazione sola
    string _qtcLater = "";   // avviso rimandato

    /// <summary>Stazione a cui questa postazione sta mandando una serie non ancora salvata.</summary>
    string QtcOnAir => _w.Qtc.SentTo is { Length: > 0 } c ? c : QtcWindow.Current?.SentTo ?? "";

    /// <summary>Questa postazione può cominciare a mandare una serie? Senza multi-operatore sempre.</summary>
    public QtcTurn QtcTurnNow() => _link?.MayStartQtc() ?? QtcTurn.Alone;
    public string QtcSenderLine => _link?.QtcLine ?? "";
    public bool CanChooseQtcSender => _link is { IsMaster: true, QtcTurnRule: QtcTurnRule.One };

    /// <summary>È cominciata una serie: le altre lo sanno subito, non al secondo dopo.</summary>
    public void QtcStarted() => SendStatus();

    /// <summary>Sulla principale chiede chi manda i QTC; <paramref name="then"/> solo se si è scelto.</summary>
    public void ChooseQtcSender(Action? then = null)
    {
        if (!CanChooseQtcSender || _link is not { } l) return;
        var dlg = new QtcSenderDialog(l);
        dlg.Closed += (_, _) => { if (dlg.Done && _link == l) then?.Invoke(); };
        _ = dlg.ShowDialog(_w);
    }

    void QtcSenderIs(PeerLink l, string who)
    {
        if (_link != l) return;
        _linkSaver?.Touch();
        if (who.Length > 0) _w.Toast(string.Equals(who, l.Station, StringComparison.OrdinalIgnoreCase) ? "I QTC li manda questa postazione" : $"I QTC li manda {who}: da qui si possono soltanto ricevere");
        _w.Qtc.Refresh(); QtcWindow.Current?.Refresh();
        UpdateNetBar();
    }

    string QtcSenderNotice(PeerLink? l)
    {
        var t = l?.QtcNotice ?? "";
        if (t.Length == 0) _qtcLater = "";
        return t == _qtcLater ? "" : t;
    }

    /// <summary>QTC del log aperto in comune con le altre postazioni. Prima di link.Start().</summary>
    void StartQtcShare(PeerLink link, ContestSession s)
    {
        if (s.Def.Qtc?.Enabled != true) return;
        var share = _qtcShare = new QtcShare(link, () => s.Qtcs, t => s.FromNetwork(() => s.AddQtc(t)), t => s.FromNetwork(() => s.UpdateQtc(t)), id => s.FromNetwork(() => s.DeleteQtc(id)), s.WasQtcDeleted);
        if (share.Start() is { } notWritten) LinkNotWritten(notWritten);
        _qtcSession = s;
        s.Changed += QtcsChanged;   // salvati, corretti, cancellati, importati o annullati: ogni strada passa di qui
        var queue = new System.Collections.Concurrent.ConcurrentQueue<string>();   // una sincronizzazione intera in un colpo solo
        link.QtcChanged += gid => { queue.Enqueue(gid); Ui(() => QtcsFromNetwork(share, s, queue)); };
    }

    void StopQtcShare()
    {
        if (_qtcSession is { } s) s.Changed -= QtcsChanged;
        _qtcSession = null; _qtcShare = null;
    }

    void QtcsChanged()
    {
        try { _qtcShare?.LocalChanged(); } catch (Exception ex) { Diagnostics.Write("Multi-op QTC", ex); }
    }

    void QtcsFromNetwork(QtcShare share, ContestSession s, System.Collections.Concurrent.ConcurrentQueue<string> queue)
    {
        if (!ReferenceEquals(share, _qtcShare) || queue.IsEmpty) return;
        try
        {
            while (queue.TryDequeue(out var gid))
            {
                if (share.Remote(gid) is not { } q || s.Def.Qtc is not { } r) continue;
                // due postazioni con la stessa stazione nello stesso momento: il limite è di tutte insieme
                var other = QtcRules.OtherOf(q); var (rx, tx) = QtcRules.CountWith(s.Qtcs, other);
                if (rx + tx > r.MaxPerStation) _w.Toast($"QTC con {other}: {rx + tx} su tutte le postazioni, il massimo è {r.MaxPerStation}");
            }
            _linkSaver?.Touch();
        }
        catch (Exception ex) { Diagnostics.Write("Multi-op QTC", ex); }
    }
}
