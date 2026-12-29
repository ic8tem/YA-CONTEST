// YA-CONTEST — GPL-3.0-or-later
// Flusso di controllo (porta 50001) e flusso CI-V (porta 50002) del protocollo di rete Icom.
// Porting in C# di icomUdpHandler e icomUdpCivData di wfview (https://gitlab.com/eliggett/wfview, GPL-3,
// src/radio/icomudphandler.cpp e src/radio/icomudpcivdata.cpp), limitato a ciò che serve per il CAT.
//
// Sequenza del controllo: are-you-there (0x03) → I-am-here (0x04) → are-you-ready (0x06) → I-am-ready (0x06) →
// login (0x80, utente e password codificati) → risposta (0x60: errore 0xFEFFFFFF = utente/password errati, altrimenti
// token) → token 0x02 → capacità (0x42 + n*0x66, una voce per radio) e conninfo (0x90, "busy" e computer collegato) →
// richiesta del flusso (conninfo 0x90 con le nostre porte locali) → status (0x50, porte CI-V e audio della radio).
// Il token si rinnova ogni 60 s (0x05). Alla chiusura: token 0x01 (rimozione) e disconnect 0x05.
//
// Flusso audio (50003): in IcomAudioStream.cs, solo con IcomLanSettings.EnableAudio. Senza, la richiesta del flusso
// resta quella di prima: rx audio dichiarato (LPCM 16 bit 8 kHz) verso una porta audio locale riservata e mai letta,
// come fa wfview, perché è l'unica configurazione provata con le radio vere. Con l'audio: LPCM 16 bit mono alla
// frequenza scelta (se la radio la offre) e, se la radio offre il TX (txsample >= 2, come controlla wfview), TX
// LPCM 16 bit alla stessa frequenza.
using System.Net;

namespace YaContest.Radio.Icom;

/// <summary>Una radio annunciata dal server nel pacchetto delle capacità.</summary>
internal sealed record IcomRadioCap(byte[] GuidBlock, ushort CommonCap, string Name, string Audio, byte Civ, ushort RxSample, ushort TxSample, uint Baud)
{
    public bool UsesMac => CommonCap == 0x8010;

    public bool Matches(byte[] block16)
    {
        if (UsesMac)
        {
            if (IcomPkt.U16(block16, 7) != 0x8010) return false;
            for (int i = 0; i < 6; i++) if (block16[10 + i] != GuidBlock[10 + i]) return false;
            return true;
        }
        for (int i = 0; i < 16; i++) if (block16[i] != GuidBlock[i]) return false;
        return true;
    }
}

internal sealed class IcomControlStream : IcomUdpStream
{
    readonly IcomLanSettings _s;
    readonly string _compName;
    readonly Func<(int Civ, int Audio)> _localPorts;
    ushort _authSeq = 0x30;
    ushort _tokRequest;
    uint _token;
    volatile bool _loginSent, _authenticated, _streamRequested, _streamOpened;
    long _nextToken = long.MaxValue;
    readonly List<IcomRadioCap> _radios = new();
    IcomRadioCap? _radio;
    byte[]? _pendingConnInfo;
    readonly ManualResetEventSlim _tokenRemoved = new(false);

    public IcomControlStream(IcomLanSettings s, Func<(int Civ, int Audio)> localPorts) : base("controllo")
    {
        _s = s;
        var name = new string((s.ClientName ?? "").Where(c => c is >= ' ' and <= '~').ToArray());
        _compName = name.Length > 15 ? name[..15] : name;
        _localPorts = localPorts;
        _tokRequest = (ushort)Random.Shared.Next(1, 0x10000);
    }

    /// <summary>Fase raggiunta, per i messaggi di errore.</summary>
    public string Phase { get; private set; } = "in attesa di risposta";
    public bool Authenticated => _authenticated;
    public IcomRadioCap? Radio => _radio;
    public string ConnectionType { get; private set; } = "";
    /// <summary>Frequenza audio RX chiesta nell'ultima richiesta del flusso (0 = audio non chiesto).</summary>
    public int AudioRxRate { get; private set; }
    /// <summary>Frequenza audio TX chiesta (0 = niente TX).</summary>
    public int AudioTxRate { get; private set; }

    /// <summary>Errore definitivo (utente/password errati, radio non trovata): non ha senso ritentare.</summary>
    public Action<string>? FatalError;
    /// <summary>Errore che può risolversi da solo (radio occupata, flusso rifiutato, radio che chiude il flusso).</summary>
    public Action<string>? TransientError;
    /// <summary>Lo status con le porte della radio: (porta CI-V, porta audio).</summary>
    public Action<int, int>? StreamReady;

    protected override void OnStarted()
    {
        AreYouThereActive = true;
    }

    protected override void OnPacket(byte[] r, bool duplicate)
    {
        var type = IcomPkt.Type(r);
        int len = r.Length;
        if (len == IcomPkt.ControlSize)
        {
            if (type == IcomPkt.TypeIAmHere)
            {
                KeepAliveActive = true;
                Phase = "in attesa di I-am-ready";
            }
            else if (type == IcomPkt.TypeAreYouReady && !_loginSent)
            {
                _loginSent = true;
                SendLogin();
            }
            return;
        }
        if (type != IcomPkt.TypeData || duplicate) return;

        switch (len)
        {
            case IcomPkt.LoginResponseSize: OnLoginResponse(r); break;
            case IcomPkt.TokenSize: OnToken(r); break;
            case IcomPkt.StatusSize: OnStatus(r); break;
            case IcomPkt.ConnInfoSize: OnConnInfo(r); break;
            default:
                if (len >= IcomPkt.CapabilitiesSize && (len - IcomPkt.CapabilitiesSize) % IcomPkt.RadioCapSize == 0) OnCapabilities(r);
                break;
        }
    }

    void SendLogin()
    {
        Phase = "login inviato, in attesa di risposta";
        var p = IcomPkt.NewAuth(IcomPkt.LoginSize, MyId, RemoteId, 0x01, 0x00, _authSeq++, _tokRequest, 0);
        var u = IcomPkt.Passcode(_s.User ?? ""); Buffer.BlockCopy(u, 0, p, 0x40, u.Length);
        var w = IcomPkt.Passcode(_s.Password ?? ""); Buffer.BlockCopy(w, 0, p, 0x50, w.Length);
        IcomPkt.PutStr(p, 0x60, 16, _compName);
        SendTracked(p);
    }

    void SendToken(byte magic)
    {
        var p = IcomPkt.NewAuth(IcomPkt.TokenSize, MyId, RemoteId, 0x01, magic, _authSeq++, _tokRequest, _token);
        IcomPkt.W16BE(p, 0x24, 0x0798);   // resetcap
        SendTracked(p);
    }

    void OnLoginResponse(byte[] r)
    {
        ConnectionType = IcomPkt.CStr(r, 0x40, 16);
        if (IcomPkt.U32(r, 0x30) == IcomPkt.LoginErrorBadPassword)
        {
            Phase = "utente o password rifiutati";
            FatalError?.Invoke("utente o password errati (controlla Network User sulla radio)");
            return;
        }
        if (_authenticated) return;
        if (IcomPkt.U16(r, 0x1a) != _tokRequest)
        {
            Trace?.Invoke($"controllo: risposta al login con token diverso ({IcomPkt.U16(r, 0x1a):X4} invece di {_tokRequest:X4})");
            return;
        }
        _token = IcomPkt.U32(r, 0x1c);
        _authenticated = true;
        Phase = "login riuscito, in attesa delle radio disponibili";
        Trace?.Invoke($"controllo: login riuscito (collegamento {ConnectionType})");
        SendToken(IcomPkt.TokenNew);
        _nextToken = NowMs + IcomPkt.TokenRenewalMs;
    }

    void OnToken(byte[] r)
    {
        byte reqType = r[0x15], reply = r[0x14];
        if (reply != 0x02) return;
        if (reqType == IcomPkt.TokenRenew)
        {
            var resp = IcomPkt.U32(r, 0x30);
            if (resp == 0)
            {
                _nextToken = NowMs + IcomPkt.TokenRenewalMs;
                if (!_streamOpened && _radio != null && !_streamRequested) RequestStream();
            }
            else if (resp == 0xFFFFFFFF)
            {
                // la radio non riconosce più il token: si riprende quello che manda e si richiede il flusso (come wfview)
                Trace?.Invoke("controllo: rinnovo del token rifiutato, nuova richiesta del flusso");
                RemoteId = IcomPkt.SentId(r);
                _tokRequest = IcomPkt.U16(r, 0x1a);
                _token = IcomPkt.U32(r, 0x1c);
                _streamOpened = false;
                if (_radio != null) RequestStream();
            }
        }
        else if (reqType == IcomPkt.TokenRemove)
        {
            _tokenRemoved.Set();
        }
    }

    void OnCapabilities(byte[] r)
    {
        lock (_radios)
        {
            _radios.Clear();
            for (int o = IcomPkt.CapabilitiesSize; o + IcomPkt.RadioCapSize <= r.Length; o += IcomPkt.RadioCapSize)
            {
                var g = new byte[16];
                Buffer.BlockCopy(r, o, g, 0, 16);
                var cap = new IcomRadioCap(g, IcomPkt.U16(r, o + 7), IcomPkt.CStr(r, o + 0x10, 32), IcomPkt.CStr(r, o + 0x30, 32),
                    r[o + 0x52], IcomPkt.U16(r, o + 0x53), IcomPkt.U16(r, o + 0x55), IcomPkt.U32BE(r, o + 0x5a));
                _radios.Add(cap);
                Trace?.Invoke($"controllo: radio {cap.Name} CI-V {cap.Civ:X2} audio {cap.Audio}");
            }
            if (_radios.Count == 0)
            {
                FatalError?.Invoke("il server non offre nessuna radio");
                return;
            }
            if (_s.CivAddress is byte want)
            {
                _radio = _radios.FirstOrDefault(x => x.Civ == want);
                if (_radio == null)
                {
                    FatalError?.Invoke($"nessuna radio con indirizzo CI-V {want:X2}h (disponibili: {string.Join(", ", _radios.Select(x => $"{x.Name} {x.Civ:X2}h"))})");
                    return;
                }
            }
            else _radio = _radios[0];
        }
        Phase = $"{_radio.Name}: in attesa dello stato della radio";
        // conninfo arrivato prima delle capacità (capacità perse e ritrasmesse)
        var pending = Interlocked.Exchange(ref _pendingConnInfo, null);
        if (pending != null) OnConnInfo(pending);
    }

    void OnConnInfo(byte[] r)
    {
        var block = new byte[16];
        Buffer.BlockCopy(r, 0x20, block, 0, 16);
        var name = IcomPkt.CStr(r, 0x40, 32);
        var busy = IcomPkt.U32(r, 0x60);
        var computer = IcomPkt.CStr(r, 0x64, 16);
        var ip = new IPAddress(new[] { r[0x84], r[0x85], r[0x86], r[0x87] });
        Trace?.Invoke($"controllo: conninfo {name} busy={busy} computer='{computer}' ip={ip}");
        var radio = _radio;
        if (radio == null) { _pendingConnInfo = r; return; }
        if (!radio.Matches(block) && _radios.Count > 1) return;
        if (_streamOpened || _streamRequested) return;
        if (busy != 0)
        {
            var ours = computer.Length > 0 && string.Equals(computer, _compName, StringComparison.Ordinal);
            if (!ours && (computer.Length > 0 || IcomPkt.U32(r, 0x84) != 0))
            {
                Phase = "radio occupata";
                SendControl(IcomPkt.TypeData, IcomPkt.Seq(r));   // come wfview: un idle e si aspetta
                var who = computer.Length > 0 ? computer : "un altro programma";
                TransientError?.Invoke($"{radio.Name} è già in uso da {who} ({ip}): chiudi RS-BA1/wfview/l'altro programma o scollegalo dalla radio");
                return;
            }
            if (!ours)
            {
                Phase = "radio non disponibile";
                return;   // occupata senza nome né IP: si aspetta un nuovo conninfo
            }
            // occupata da noi stessi (sessione precedente non chiusa): la si riprende
        }
        RequestStream();
    }

    void RequestStream()
    {
        var radio = _radio;
        if (radio == null) return;
        _streamRequested = true;
        Phase = $"{radio.Name}: richiesta del flusso CI-V";
        var (civLocal, audioLocal) = _localPorts();
        var p = IcomPkt.NewAuth(IcomPkt.ConnInfoSize, MyId, RemoteId, 0x01, IcomPkt.TokenStream, _authSeq++, _tokRequest, _token);
        // identificativo della radio: sempre tutti i 16 byte annunciati (come IP-TRX-CTRL 0.5.x di IC8TEM, MSHV-IC8TEM e lo
        // splitter dell'IC-7300MK2). Per le radio con 0x8010 i 16 byte contengono già 0x8010 e il MAC nei posti di wfview;
        // la sola variante di wfview (0x8010 a 0x27 e MAC a 0x2a, il resto a zero) con l'IC-7300MK2 non funziona.
        Buffer.BlockCopy(radio.GuidBlock, 0, p, 0x20, 16);
        IcomPkt.PutStr(p, 0x40, 32, radio.Name);
        var u = IcomPkt.Passcode(_s.User ?? ""); Buffer.BlockCopy(u, 0, p, 0x60, u.Length);
        int rxRate = 8000, txRate = 0, txBuffer = 150;
        if (_s.EnableAudio)
        {
            rxRate = IcomAudioStream.ChooseRate(radio.RxSample, _s.AudioSampleRate);
            // come wfview: TX solo se la radio annuncia frequenze TX (txsample >= 2); stessa frequenza dell'RX
            if (_s.AudioTx && radio.TxSample >= 2) txRate = IcomAudioStream.ChooseRate(radio.TxSample, rxRate);
            txBuffer = Math.Clamp(_s.AudioTxBufferMs, 20, 1000);
        }
        AudioRxRate = _s.EnableAudio ? rxRate : 0;
        AudioTxRate = txRate;
        p[0x70] = 0x01;          // rxenable
        p[0x71] = txRate > 0 ? (byte)0x01 : (byte)0x00;   // txenable (senza audio: niente TX)
        p[0x72] = IcomAudioStream.CodecLpcm16Mono;        // rxcodec: LPCM 16 bit mono
        p[0x73] = txRate > 0 ? IcomAudioStream.CodecLpcm16Mono : (byte)0x00;   // txcodec
        IcomPkt.W32BE(p, 0x74, (uint)rxRate);   // rxsample
        IcomPkt.W32BE(p, 0x78, (uint)txRate);   // txsample
        IcomPkt.W32BE(p, 0x7c, (uint)civLocal);
        IcomPkt.W32BE(p, 0x80, (uint)audioLocal);
        IcomPkt.W32BE(p, 0x84, (uint)txBuffer); // txbuffer (ms)
        p[0x88] = 0x01;          // convert
        SendTracked(p);
    }

    void OnStatus(byte[] r)
    {
        var err = IcomPkt.U32(r, 0x30);
        var disc = r[0x40];
        if (err == IcomPkt.StatusErrorRefused && !_streamOpened)
        {
            _streamRequested = false;
            TransientError?.Invoke("la radio ha rifiutato il collegamento: aspetta qualche minuto o riavvia la radio");
            return;
        }
        if (err == 0 && disc == 0x01)
        {
            _streamOpened = false; _streamRequested = false;
            TransientError?.Invoke("la radio ha chiuso il collegamento (un altro programma ha preso la radio?)");
            return;
        }
        int civPort = IcomPkt.U16BE(r, 0x42), audioPort = IcomPkt.U16BE(r, 0x46);
        if (_streamOpened) return;
        _streamOpened = true;
        Phase = $"apertura del flusso CI-V sulla porta {civPort}";
        Trace?.Invoke($"controllo: flusso concesso, CI-V {civPort}, audio {audioPort}");
        StreamReady?.Invoke(civPort, audioPort);
    }

    protected override void OnTick(long now)
    {
        if (_authenticated && now >= Interlocked.Read(ref _nextToken))
        {
            Interlocked.Exchange(ref _nextToken, now + IcomPkt.TokenRenewalMs);
            SendToken(IcomPkt.TokenRenew);
        }
    }

    /// <summary>Chiusura ordinata: rimozione del token (si aspetta la conferma fino a waitMs) e disconnect.</summary>
    public void Disconnect(int waitMs)
    {
        Interlocked.Exchange(ref _nextToken, long.MaxValue);
        if (_authenticated)
        {
            _tokenRemoved.Reset();
            SendToken(IcomPkt.TokenRemove);
            if (waitMs > 0) _tokenRemoved.Wait(waitMs);
        }
        SendDisconnect();
    }

    public override void Dispose()
    {
        base.Dispose();
        _tokenRemoved.Dispose();
    }
}

internal sealed class IcomCivStream : IcomUdpStream
{
    ushort _sendSeqB;
    readonly object _seqBLock = new();
    volatile bool _opened;
    long _lastCivData;
    bool _gotData;
    int _openRetries;
    long _nextOpen;
    bool _alerted;

    public IcomCivStream() : base("CI-V") { }

    /// <summary>Il flusso è aperto (I-am-ready ricevuto e richiesta di apertura inviata).</summary>
    public Action? Ready;
    /// <summary>Byte CI-V dalla radio (uno o più frame interi).</summary>
    public Action<byte[]>? Data;
    public bool IsOpenStream => _opened;

    protected override void OnStarted()
    {
        // come wfview: are-you-there, ping e idle partono insieme
        AreYouThereActive = true;
        KeepAliveActive = true;
    }

    protected override void OnPacket(byte[] r, bool duplicate)
    {
        var type = IcomPkt.Type(r);
        if (r.Length == IcomPkt.ControlSize)
        {
            if (type == IcomPkt.TypeAreYouReady)
            {
                RemoteId = IcomPkt.SentId(r);
                SendOpenClose(false);
                _nextOpen = NowMs + 200;
                _lastCivData = NowMs;
                var first = !_opened;
                _opened = true;
                if (first) Ready?.Invoke();
            }
            return;
        }
        if (r.Length <= IcomPkt.CivHeaderSize || type == IcomPkt.TypeRetransmit) return;
        int datalen = IcomPkt.U16(r, 0x11);
        if (datalen + IcomPkt.CivHeaderSize != r.Length) return;
        // un apri/chiudi rimandato indietro ha la stessa forma di un dato di 1 byte: lo si scarta
        if (r.Length == IcomPkt.OpenCloseSize && r[0x10] == 0xc0 && r[0x11] == 0x01) return;
        Volatile.Write(ref _lastCivData, NowMs);
        _gotData = true;
        _alerted = false;
        if (duplicate) return;
        var d = new byte[datalen];
        Buffer.BlockCopy(r, IcomPkt.CivHeaderSize, d, 0, datalen);
        Data?.Invoke(d);
    }

    protected override void OnTick(long now)
    {
        if (!_opened) return;
        // finché non arriva il primo dato si ripete la richiesta di apertura (al massimo 5 volte)
        if (!_gotData && _openRetries < 5 && now >= _nextOpen)
        {
            _openRetries++;
            _nextOpen = now + 200;
            SendOpenClose(false);
        }
        // come il watchdog di wfview: 2 s senza dati CI-V → una nuova richiesta di apertura
        if (now - Volatile.Read(ref _lastCivData) > 2000 && !_alerted)
        {
            _alerted = true;
            SendOpenClose(false);
        }
    }

    public void SendCiv(byte[] d, int offset, int count)
    {
        var p = IcomPkt.New(IcomPkt.CivHeaderSize + count, IcomPkt.TypeData, 0, MyId, RemoteId);
        p[0x10] = 0xc1;
        IcomPkt.W16(p, 0x11, (ushort)count);
        lock (_seqBLock) { IcomPkt.W16BE(p, 0x13, _sendSeqB); _sendSeqB++; }
        Buffer.BlockCopy(d, offset, p, IcomPkt.CivHeaderSize, count);
        SendTracked(p);
    }

    void SendOpenClose(bool close)
    {
        var p = IcomPkt.New(IcomPkt.OpenCloseSize, IcomPkt.TypeData, 0, MyId, RemoteId);
        IcomPkt.W16(p, 0x10, 0x01c0);
        lock (_seqBLock) { IcomPkt.W16BE(p, 0x13, _sendSeqB); _sendSeqB++; }
        p[0x15] = close ? (byte)0x00 : (byte)0x04;
        SendTracked(p);
    }

    /// <summary>Chiusura ordinata: chiusura del flusso CI-V e disconnect.</summary>
    public void Close()
    {
        if (_opened) SendOpenClose(true);
        _opened = false;
        SendDisconnect();
    }
}
