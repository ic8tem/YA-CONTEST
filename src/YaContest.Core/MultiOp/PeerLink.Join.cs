// YA-CONTEST — GPL-3.0-or-later
// Chi può entrare in rete, e il motivo vero quando non si entra. Vedi PeerTrust.cs.
using System.Globalization;
using System.Security.Cryptography;

namespace YaContest.Core.MultiOp;

public sealed partial class PeerLink
{
    static readonly TimeSpan StepTimeout = TimeSpan.FromSeconds(10);

    // ------------------------------------------------------------------ che cosa vede l'interfaccia
    volatile string _why = "", _joinCode = "", _keyAlarm = "";
    volatile bool _waitForMe, _wordJustCame;

    /// <summary>Secondaria: la principale risponde ma non ci fa entrare, e questo è il motivo; vuoto = collegata, o la rete è caduta davvero.
    /// Finché c'è non si diventa principale: ce ne sarebbero due.</summary>
    public string Refused { get { lock (_lock) return _why; } }
    /// <summary>Secondaria: le sei cifre da leggere anche sulla principale, mentre si aspetta che accetti.</summary>
    public string JoinCode { get => _joinCode; private set => _joinCode = value; }
    /// <summary>Secondaria: la principale con questo nome ha una chiave diversa da quella conosciuta. Vuoto = niente.</summary>
    public string MasterKeyAlarm => _keyAlarm;
    /// <summary>Secondaria: non si riprova da soli, deve deciderlo l'operatore (<see cref="Retry"/>, <see cref="AcceptMasterKey"/>).</summary>
    public bool WaitsForOperator => _waitForMe && Refused.Length > 0;
    /// <summary>Secondaria: la principale ha passato la parola della rete; da salvare.</summary>
    public event Action<string>? SecretReceived;
    /// <summary>Cambia qualcosa di quello che si chiede all'operatore.</summary>
    public event Action<PeerLink>? QuestionChanged;

    readonly List<PeerJoinRequest> _asking = new();
    /// <summary>Principale: il primo PC che aspetta una risposta (<see cref="PeerJoinRequest.Reply"/>).</summary>
    public PeerJoinRequest? JoinRequest { get { lock (_lock) return _asking.FirstOrDefault(); } }

    /// <summary>Riprova subito a collegarsi, anche dopo un rifiuto.</summary>
    public void Retry() { try { _wake.Release(); } catch (SemaphoreFullException) { } }

    /// <summary>L'operatore dice che la principale è la stessa di prima, reinstallata.</summary>
    public void AcceptMasterKey()
    {
        if (_keyAlarm.Length == 0) return;
        Options.Trust?.Forget(_keyAlarm); _keyAlarm = "";
        Retry();
    }

    // ------------------------------------------------------------------ motivi
    /// <summary>L'ora di chi ha mandato il messaggio e quella di qui.</summary>
    static string ClockText(PeerProtocol.Envelope e)
    {
        var now = DateTime.UtcNow; var t = PeerProtocol.TimeOf(e); var d = (t - now).Duration();
        var f = d.TotalHours >= 12 ? "dd/MM/yyyy HH:mm" : "HH:mm";
        string H(DateTime x) => x.ToString(f, CultureInfo.InvariantCulture);
        return $"gli orologi dei due PC non vanno d'accordo ({H(now)} UTC qui, {H(t)} UTC là): regola quello sbagliato";
    }

    const string NoWordHere = "la parola segreta della rete qui non è quella giusta";
    const string NoWordThere = "la postazione principale non ha la parola segreta: scrivila anche là (Impostazioni › Rete), o toglila qui";
    const string MuteText = "la postazione principale chiude senza dire il perché (ha una versione vecchia): di solito la parola segreta è diversa, o l'orologio di uno dei due PC è sbagliato";
    /// <summary>La legge anche una versione vecchia che non ha la parola: deve dire che cosa fare da lì.</summary>
    const string WordText = "serve la parola segreta della rete: aggiorna YA-CONTEST su questo PC e chiedi di entrare, o scrivi la parola in Impostazioni › Rete";

    /// <summary>Il collegamento si è chiuso prima del benvenuto: se ha chiuso l'altro non è «rete caduta».</summary>
    static string WhyNot(PeerConnection c) => c.LastInvalid is { } raw
        ? c.LastDrop == PeerProtocol.Drop.Clock ? ClockText(raw) : c.LastDrop == PeerProtocol.Drop.Word ? string.IsNullOrEmpty(raw.Mac) ? NoWordThere : NoWordHere : ""
        : c.IsOpen && !c.Heard && !c.Encrypted ? MuteText : "";

    // ------------------------------------------------------------------ principale
    string? RefuseText(string station, PeerProtocol.HelloBody hello, PeerConnection conn)
    {
        if (Same(station, Station)) return $"il nome {station} è già usato dalla postazione principale: {ChangeName}";
        if (Options.ContestId.Length > 0 && hello.Contest.Length > 0 && !Same(Options.ContestId, hello.Contest))
            return $"Contest diverso: il master è su {Options.ContestId}, {station} su {hello.Contest}";
        if (hello.Proto != PeerProtocol.Version) return $"Versione del protocollo diversa ({hello.Proto} invece di {PeerProtocol.Version})";
        lock (_lock) return _clients.TryGetValue(station, out var same) && OtherPc(same, conn) ? $"il nome {station} è già usato da un altro PC collegato: {ChangeName}" : null;
    }

    async Task RefuseAsync(PeerConnection conn, string station, string code, string text, bool join = false)
    {
        await conn.SendAsync(PeerProtocol.Error, new PeerProtocol.ErrorBody { Text = text, Code = code, Join = join, Station = Station }).ConfigureAwait(false);
        if (join) return;
        SetState($"Rifiutata la connessione di {station}: {text}");
        await conn.FinishAsync().ConfigureAwait(false);
    }

    readonly Dictionary<string, DateTime> _refusedUntil = new();   // per indirizzo, sotto _lock
    const int MaxAsking = 4;

    /// <summary>Chiede all'operatore, e intanto dice all'altro PC di aspettare.</summary>
    async Task<bool> AskOperatorAsync(PeerConnection conn, PeerJoinRequest r, CancellationToken ct)
    {
        string? no = null;
        lock (_lock)
        {
            if (_refusedUntil.TryGetValue(r.Address, out var until) && until > DateTime.UtcNow) no = "sulla postazione principale hanno appena detto di no: riprova fra un paio di minuti";
            else if (_asking.Count >= MaxAsking) no = "ci sono già altri PC che aspettano di entrare: riprova fra poco";
            else _asking.Add(r);
        }
        if (no != null) { await RefuseAsync(conn, r.Station, "no", no).ConfigureAwait(false); return false; }
        Raise(QuestionChanged, this);
        try
        {
            var end = DateTime.UtcNow + Options.JoinTimeout;
            while (!r.Answer.Task.IsCompleted && DateTime.UtcNow < end && !ct.IsCancellationRequested)
            {
                if (!await conn.SendAsync(PeerProtocol.JoinWait, new PeerProtocol.Empty()).ConfigureAwait(false)) return false;   // ha rinunciato
                await Task.WhenAny(r.Answer.Task, Task.Delay(Options.PingInterval, ct)).ConfigureAwait(false);
            }
            if (!r.Answer.Task.IsCompleted) { await RefuseAsync(conn, r.Station, "", "sulla postazione principale nessuno ha risposto alla richiesta di entrare").ConfigureAwait(false); return false; }
            if (r.Answer.Task.Result) return true;
            lock (_lock) _refusedUntil[r.Address] = DateTime.UtcNow + Options.RefusedPause;
            await RefuseAsync(conn, r.Station, "no", "sulla postazione principale hanno detto di no").ConfigureAwait(false);
            return false;
        }
        finally { lock (_lock) _asking.Remove(r); Raise(QuestionChanged, this); }
    }

    /// <summary>La parola è giusta: il PC è quello di sempre? Chi non si è mai visto e sa la parola entra e si ricorda; chi ha il nome di un
    /// altro ma non la sua chiave aspetta l'operatore. La firma è quella da mettere nel benvenuto.</summary>
    async Task<(bool Ok, byte[]? Sig)> CheckKeyAsync(PeerConnection conn, string station, PeerProtocol.HelloBody hello, Action<PeerProtocol.Envelope> others, CancellationToken ct)
    {
        if (Options is not { Identity: { } me, Trust: { } trust }) return (true, null);
        byte[]? sig = null;
        if (conn.Key == null && hello is { Key: { } key, Nonce: { } theirs })   // cifrato: le chiavi si sono già dimostrate aprendo la linea
        {
            var mine = RandomNumberGenerator.GetBytes(16);
            await conn.SendAsync(PeerProtocol.Chal, new PeerProtocol.KeyBody { Nonce = mine, Key = me.PublicKey }).ConfigureAwait(false);
            var p = (await conn.WaitForAsync(PeerProtocol.Proof, StepTimeout, ct, others).ConfigureAwait(false))?.Body<PeerProtocol.KeyBody>();
            if (p?.Sig == null || !PeerIdentity.Verify(key, PeerPairing.Proof(false, mine, me.PublicKey, theirs, key), p.Sig))
            { await RefuseAsync(conn, station, "", "la chiave di questo PC non è stata dimostrata").ConfigureAwait(false); return (false, null); }
            sig = me.Sign(PeerPairing.Proof(true, mine, me.PublicKey, theirs, key));
        }
        bool other = trust.Check(station, hello.Key) == TrustCheck.Different, plain = !other && !conn.Encrypted && CanCipher && trust.WasEncrypted(station);
        if (other || plain)
        {
            if (!await AskOperatorAsync(conn, new PeerJoinRequest { Station = station, Call = hello.Log?.Call ?? "", Address = conn.Address, KeyChanged = other, PlainAgain = plain, Internet = conn.Far }, ct).ConfigureAwait(false)) return (false, null);
            trust.Forget(station);
        }
        if (hello.Key != null) trust.Add(station, hello.Key, hello.Log?.Call ?? "", conn.Encrypted);
        return (true, sig);
    }

    /// <summary>Un PC senza la parola giusta: se ha una chiave può chiedere di entrare. Uno di fiducia la riceve da solo, per uno nuovo decide l'operatore.</summary>
    async Task WithoutWordAsync(PeerConnection conn, string station, PeerProtocol.HelloBody hello, CancellationToken ct)
    {
        bool can = Options is { Identity: not null, Trust: not null } && hello.Key != null;
        await RefuseAsync(conn, station, "word", WordText, can).ConfigureAwait(false);
        if (!can) return;
        var word = conn.Secret; conn.Secret = "";   // da qui fino alla parola niente è firmato con lei: parlano le chiavi
        var j1 = (await conn.WaitForAsync(PeerProtocol.Join1, StepTimeout, ct).ConfigureAwait(false))?.Body<PeerProtocol.KeyBody>();
        if (j1?.Commit == null) return;
        using var me = new PeerPairing(Options.Identity!);
        await conn.SendAsync(PeerProtocol.Join2, new PeerProtocol.KeyBody { Eph = me.Eph, Nonce = me.Nonce, Key = me.PublicKey }).ConfigureAwait(false);
        var j3 = (await conn.WaitForAsync(PeerProtocol.Join3, StepTimeout, ct).ConfigureAwait(false))?.Body<PeerProtocol.KeyBody>();
        if (j3 is not { Eph: { } eph, Nonce: { } nonce, Key: { } key, Sig: { } sig } || !key.AsSpan().SequenceEqual(hello.Key)) return;
        var call = hello.Log?.Call ?? "";
        var t = PeerPairing.Transcript(hello.Station, call, hello.Contest, me.Eph, me.Nonce, me.PublicKey, eph, nonce, key);
        if (!CryptographicOperations.FixedTimeEquals(j1.Commit, PeerPairing.CommitOf(eph, nonce, key)) || !PeerPairing.Verify(false, key, t, sig))
        { await RefuseAsync(conn, station, "", "la chiave di questo PC non è stata dimostrata").ConfigureAwait(false); return; }
        var known = Options.Trust!.Check(station, key);
        if ((known != TrustCheck.Known || hello.NewHere) && !await AskOperatorAsync(conn, new PeerJoinRequest { Station = station, Call = call, Address = conn.Address, Code = PeerPairing.Code(t), KeyChanged = known == TrustCheck.Different, Internet = conn.Far }, ct).ConfigureAwait(false)) return;
        byte[] box;
        try { box = me.Seal(word, eph, t); } catch (CryptographicException) { return; }   // chiave usa e getta non valida
        if (known == TrustCheck.Different) Options.Trust.Forget(station);
        Options.Trust.Add(station, key, call, conn.Encrypted);
        if (conn.Far) LetNewIn(TimeSpan.Zero);   // era lui quello che si aspettava
        await conn.SendAsync(PeerProtocol.JoinOk, new PeerProtocol.KeyBody { Sig = me.Sign(true, t), Word = box }).ConfigureAwait(false);
        SetState($"{station} ha ricevuto la parola della rete");
    }

    // ------------------------------------------------------------------ secondaria
    /// <summary>La principale è quella di sempre? Falso = ci si ferma, col motivo in _refused.</summary>
    bool MasterKeyOk(PeerConnection conn, PeerProtocol.WelcomeBody w, PeerProtocol.KeyBody? chal, byte[] nonce)
    {
        if (Options is not { Identity: { } me, Trust: { } trust }) return true;
        var key = conn.Key ?? chal?.Key;
        if (conn.Key == null && key != null && (w.Sig == null || !PeerIdentity.Verify(key, PeerPairing.Proof(true, chal!.Nonce!, key, nonce, me.PublicKey), w.Sig))) { _refused = "la postazione principale non ha dimostrato la sua chiave"; return false; }
        if (MasterIsOther(trust, w.Station, key)) return false;
        if (!conn.Encrypted && CanCipher && trust.WasEncrypted(w.Station)) { StopForKey(w.Station, $"prima {w.Station} si collegava cifrata e adesso no: se ha una versione più vecchia, confermalo"); return false; }
        if (key != null) trust.Add(w.Station, key, w.Log?.Call ?? "", conn.Encrypted, conn.Far ? Options.MasterHost : "");
        return true;
    }

    bool MasterIsOther(PeerTrust trust, string station, byte[]? key)
    {
        if (trust.Check(station, key) != TrustCheck.Different) { _keyAlarm = ""; return false; }
        StopForKey(station, $"{station} ha una chiave diversa da quella di prima: se è stato reinstallato, o ha una versione più vecchia, confermalo");
        return true;
    }

    /// <summary>Ci si ferma finché l'operatore non dice che va bene (<see cref="AcceptMasterKey"/>).</summary>
    void StopForKey(string station, string why) { _keyAlarm = station; _waitForMe = true; _refused = why; Raise(QuestionChanged, this); }

    /// <summary>Chiede alla principale la parola della rete. Se arriva, ci si ricollega subito con quella.</summary>
    async Task AskToJoinAsync(PeerConnection conn, string master, CancellationToken ct)
    {
        conn.Secret = "";
        using var me = new PeerPairing(Options.Identity!);
        await conn.SendAsync(PeerProtocol.Join1, new PeerProtocol.KeyBody { Commit = me.Commit }).ConfigureAwait(false);
        var j2 = (await conn.WaitForAsync(PeerProtocol.Join2, StepTimeout, ct).ConfigureAwait(false))?.Body<PeerProtocol.KeyBody>();
        if (j2 is not { Eph: { } eph, Nonce: { } nonce, Key: { } key }) return;
        if (conn.Key is { } proven && !key.AsSpan().SequenceEqual(proven)) { _refused = "la postazione principale non ha dimostrato la sua chiave"; return; }
        if (Options.Trust is { } trust && MasterIsOther(trust, master, key)) return;
        // in un'altra casa chi risponde può essere chiunque: il codice lo deve confermare anche chi entra, prima di prendere la sua parola
        var mine = _codeAnswer = conn.Far && Options.Trust?.Knows(key) != true ? new(TaskCreationOptions.RunContinuationsAsynchronously) : null;
        var t = PeerPairing.Transcript(Station, Options.LogCall, Options.ContestId, eph, nonce, key, me.Eph, me.Nonce, me.PublicKey);
        await conn.SendAsync(PeerProtocol.Join3, new PeerProtocol.KeyBody { Eph = me.Eph, Nonce = me.Nonce, Key = me.PublicKey, Sig = me.Sign(false, t) }).ConfigureAwait(false);
        var e = await conn.WaitForAsync(PeerProtocol.JoinOk, Options.JoinTimeout + StepTimeout, ct, x =>
        {
            if (x.T != PeerProtocol.JoinWait || JoinCode.Length > 0) return;
            lock (_lock) { _downSince = null; _why = $"{master} deve accettare questo PC"; }
            JoinCode = PeerPairing.Code(t);
            SetState($"Chiesto di entrare nella rete di {master}: codice {JoinCode}");
            Raise(QuestionChanged, this);
        }).ConfigureAwait(false);
        if (mine is { Task: { IsCompleted: true, Result: false } }) { NoCode(); return; }
        if (mine == null || e?.T != PeerProtocol.JoinOk) JoinCode = "";
        if (e == null) { _refused = ""; return; }   // la rete è caduta mentre si aspettava
        if (e.T == PeerProtocol.Error) { var no = e.Body<PeerProtocol.ErrorBody>(); _refused = no?.Text ?? ""; _waitForMe = no?.Code == "no"; Raise(QuestionChanged, this); return; }
        string? word = null;
        try { if (e.Body<PeerProtocol.KeyBody>() is { Sig: { } sig, Word: { } box } && PeerPairing.Verify(true, key, t, sig)) word = me.Open(box, eph, t); } catch (CryptographicException) { }
        if (word == null) { JoinCode = ""; _refused = "la postazione principale non ha dimostrato la sua chiave"; return; }
        if (mine != null)
        {
            if (JoinCode.Length == 0) JoinCode = PeerPairing.Code(t);
            Raise(QuestionChanged, this);
            if (!await WaitAsync(mine.Task, Options.JoinTimeout, ct, false).ConfigureAwait(false)) { NoCode(); return; }
            JoinCode = "";
        }
        Options.Secret = word; Options.Trust?.Add(master, key, "", conn.Encrypted, conn.Far ? Options.MasterHost : "");
        _refused = ""; _wordJustCame = true;
        Raise(SecretReceived, word);
    }

    void NoCode()
    {
        JoinCode = ""; _waitForMe = true;
        _refused = "il codice non è stato confermato qui: se era diverso da quello della principale, non riprovare e controlla l'indirizzo";
        Raise(QuestionChanged, this);
    }
}
