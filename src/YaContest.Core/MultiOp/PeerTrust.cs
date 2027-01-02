// YA-CONTEST — GPL-3.0-or-later
// PC di fiducia nella rete fra postazioni, con gli stessi criteri di IP-DESK-CTRL (di IC8TEM, GPL-3): ogni PC ha una sua chiave
// fissa, un PC nuovo chiede di entrare e si accetta sulla postazione principale, che gli passa la parola segreta; da lì in poi lo si
// riconosce dalla chiave, e se un PC conosciuto si presenta con una chiave diversa ci si ferma.
using System.Security.Cryptography;
using System.Text;

namespace YaContest.Core.MultiOp;

/// <summary>La chiave di questo PC (ECDSA P-256), creata una volta sola.</summary>
public sealed class PeerIdentity
{
    readonly ECDsa _key;
    public byte[] PublicKey { get; }

    PeerIdentity(ECDsa key) { _key = key; PublicKey = key.ExportSubjectPublicKeyInfo(); }

    /// <summary>Una chiave nuova, da tenere nelle impostazioni (non deve mai finire in un registro).</summary>
    public static string NewKey() { using var k = ECDsa.Create(ECCurve.NamedCurves.nistP256); return Convert.ToBase64String(k.ExportPkcs8PrivateKey()); }

    /// <summary>Null se il testo non è una chiave.</summary>
    public static PeerIdentity? Load(string? key)
    {
        if (string.IsNullOrEmpty(key)) return null;
        var k = ECDsa.Create();
        try { k.ImportPkcs8PrivateKey(Convert.FromBase64String(key), out _); return new PeerIdentity(k); }
        catch (Exception ex) when (ex is FormatException or CryptographicException) { k.Dispose(); return null; }
    }

    public byte[] Sign(byte[] data) { lock (_key) return _key.SignData(data, HashAlgorithmName.SHA256); }

    public static bool Verify(byte[] publicKey, byte[] data, byte[] signature)
    {
        try { using var k = ECDsa.Create(); k.ImportSubjectPublicKeyInfo(publicKey, out _); return k.VerifyData(data, signature, HashAlgorithmName.SHA256); }
        catch (CryptographicException) { return false; }
    }
}

/// <summary>Un PC che è già entrato nella rete. La chiave è quella pubblica.</summary>
public sealed class TrustedPeer
{
    public string Station { get; set; } = "";
    public string Call { get; set; } = "";
    public string PublicKey { get; set; } = "";
    public DateTime SinceUtc { get; set; }
    /// <summary>Con questo PC ci si è già collegati cifrati: se torna in chiaro lo si dice.</summary>
    public bool Encrypted { get; set; }
    /// <summary>Indirizzo internet a cui lo si è trovato, se è la principale di un'altra casa: lì ci deve essere lui.</summary>
    public string RemoteHost { get; set; } = "";
    public TrustedPeer Copy() => (TrustedPeer)MemberwiseClone();
}

public enum TrustCheck
{
    /// <summary>La chiave è di un PC di fiducia (il nome della postazione può essere cambiato).</summary>
    Known,
    /// <summary>Né la chiave né il nome si sono mai visti.</summary>
    New,
    /// <summary>Il nome è di un PC di fiducia che ha un'altra chiave: ci si ferma.</summary>
    Different,
}

/// <summary>I PC di fiducia. Thread-safe.</summary>
public sealed class PeerTrust
{
    readonly List<TrustedPeer> _l;
    /// <summary>L'elenco è cambiato: va salvato. Arriva da un thread di rete.</summary>
    public event Action? Changed;

    public PeerTrust(IEnumerable<TrustedPeer>? known = null) => _l = (known ?? Enumerable.Empty<TrustedPeer>()).Where(p => p.PublicKey.Length > 0).Select(p => p.Copy()).ToList();

    public List<TrustedPeer> All { get { lock (_l) return _l.Select(p => p.Copy()).ToList(); } }

    static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <param name="key">Null = versione vecchia, che non ha una chiave.</param>
    public TrustCheck Check(string station, byte[]? key)
    {
        var k = key == null ? null : Convert.ToBase64String(key);
        lock (_l) return k != null && _l.Any(p => p.PublicKey == k) ? TrustCheck.Known : _l.Any(p => Same(p.Station, station)) ? TrustCheck.Different : TrustCheck.New;
    }

    /// <summary>Mette fra quelli di fiducia, o aggiorna il nome di chi c'è già.</summary>
    public void Add(string station, byte[] key, string call, bool encrypted = false, string host = "")
    {
        var k = Convert.ToBase64String(key);
        lock (_l)
        {
            var p = _l.FirstOrDefault(x => x.PublicKey == k);
            if (p == null) _l.Add(new TrustedPeer { Station = station, PublicKey = k, Call = call, SinceUtc = DateTime.UtcNow, Encrypted = encrypted, RemoteHost = host });
            else if (p.Station == station && (call.Length == 0 || p.Call == call) && (p.Encrypted || !encrypted) && (host.Length == 0 || p.RemoteHost == host)) return;
            else { p.Station = station; if (call.Length > 0) p.Call = call; p.Encrypted |= encrypted; if (host.Length > 0) p.RemoteHost = host; }
        }
        Changed?.Invoke();
    }

    public bool Knows(byte[]? key) { if (key == null) return false; var k = Convert.ToBase64String(key); lock (_l) return _l.Any(p => p.PublicKey == k); }

    /// <summary>Con questo nome ci si è già collegati cifrati?</summary>
    public bool WasEncrypted(string station) { lock (_l) return _l.Any(p => p.Encrypted && Same(p.Station, station)); }

    /// <summary>Il nome della principale conosciuta a questo indirizzo internet; null = mai stati lì.</summary>
    public string? AtHost(string host) { lock (_l) return host.Length == 0 ? null : _l.FirstOrDefault(p => Same(p.RemoteHost, host))?.Station; }

    /// <summary>Toglie le chiavi conosciute con questo nome.</summary>
    public void Forget(string station)
    {
        lock (_l) if (_l.RemoveAll(p => Same(p.Station, station)) == 0) return;
        Changed?.Invoke();
    }
}

/// <summary>Un PC che aspetta la risposta dell'operatore sulla postazione principale.</summary>
public sealed class PeerJoinRequest
{
    public string Station { get; init; } = "";
    /// <summary>Nominativo del suo log.</summary>
    public string Call { get; init; } = "";
    public string Address { get; init; } = "";
    /// <summary>Le sei cifre che si devono leggere anche sull'altro PC; vuoto se la parola la sa già (<see cref="KeyChanged"/>).</summary>
    public string Code { get; init; } = "";
    /// <summary>Il nome è di un PC conosciuto, ma la chiave non è la sua.</summary>
    public bool KeyChanged { get; init; }
    /// <summary>Conosciuto e prima cifrato, adesso arriva in chiaro: una versione più vecchia, o qualcuno che si spaccia per lui.</summary>
    public bool PlainAgain { get; init; }
    /// <summary>Viene da internet: il codice si confronta a voce.</summary>
    public bool Internet { get; init; }
    internal readonly TaskCompletionSource<bool> Answer = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public void Reply(bool accept) => Answer.TrySetResult(accept);
}

/// <summary>La parola segreta della rete.</summary>
public static class PeerWord
{
    const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";   // senza I, O, 0 e 1, che si confondono copiandola a mano

    /// <summary>Una parola a caso da 80 bit, leggibile: «K7QM-X2RA-9TBC-HW4E».</summary>
    public static string New() => string.Join("-", Enumerable.Range(0, 4).Select(_ => new string(Enumerable.Range(0, 4).Select(_ => Letters[RandomNumberGenerator.GetInt32(Letters.Length)]).ToArray())));

    /// <summary>Distingue una rete dall'altra negli annunci senza dire la parola; vuoto senza parola.</summary>
    public static string Group(string word) => word.Length == 0 ? "" : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("YA-CONTEST rete\n" + word)), 0, 8);
}

/// <summary>
/// L'ingresso di un PC nuovo, che non ha ancora la parola. Chiavi usa e getta (ECDH P-256) firmate con quelle fisse dei due PC; la parola
/// viaggia cifrata AES-256-GCM. Le stesse sei cifre compaiono sui due PC: chi si mettesse in mezzo le farebbe diverse. Chi chiede si
/// impegna prima (<see cref="Commit"/>) e scopre dopo i suoi dati, così nessuno può provare chiavi finché le cifre vengono uguali.
/// </summary>
public sealed class PeerPairing : IDisposable
{
    readonly ECDiffieHellman _eph = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
    readonly PeerIdentity _me;
    public byte[] Eph { get; }
    public byte[] Nonce { get; } = RandomNumberGenerator.GetBytes(16);
    public byte[] PublicKey => _me.PublicKey;
    public byte[] Commit => CommitOf(Eph, Nonce, PublicKey);

    public PeerPairing(PeerIdentity me) { _me = me; Eph = _eph.ExportSubjectPublicKeyInfo(); }

    public static byte[] CommitOf(byte[] eph, byte[] nonce, byte[] key) => Hash("impegno", eph, nonce, key);

    /// <summary>Quello che ognuno dei due firma per dimostrare che la chiave è sua, quando la parola è già giusta: i numeri a caso cambiano a ogni collegamento.</summary>
    public static byte[] Proof(bool master, byte[] nonceMaster, byte[] keyMaster, byte[] nonceOther, byte[] keyOther) => Hash(master ? "prova principale" : "prova", nonceMaster, keyMaster, nonceOther, keyOther);

    /// <summary>Impronta di tutti i dati passati, ognuno con la sua lunghezza.</summary>
    public static byte[] Hash(string what, params byte[][] parts)
    {
        using var h = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var p in parts.Prepend(Encoding.UTF8.GetBytes("YA-CONTEST " + what))) { h.AppendData(BitConverter.GetBytes(p.Length)); h.AppendData(p); }
        return h.GetHashAndReset();
    }

    public static byte[] Transcript(string asking, string call, string contest, byte[] ephMaster, byte[] nonceMaster, byte[] keyMaster, byte[] ephNew, byte[] nonceNew, byte[] keyNew) =>
        Hash("ingresso", Encoding.UTF8.GetBytes(asking), Encoding.UTF8.GetBytes(call), Encoding.UTF8.GetBytes(contest), ephMaster, nonceMaster, keyMaster, ephNew, nonceNew, keyNew);

    /// <summary>«482 913»: da confrontare a voce o a vista.</summary>
    public static string Code(byte[] transcript) { uint n = BitConverter.ToUInt32(Hash("codice", transcript), 0) % 1_000_000; return $"{n / 1000:000} {n % 1000:000}"; }

    public byte[] Sign(bool master, byte[] transcript) => _me.Sign(Hash(master ? "principale" : "nuovo", transcript));
    public static bool Verify(bool master, byte[] key, byte[] transcript, byte[] sig) => PeerIdentity.Verify(key, Hash(master ? "principale" : "nuovo", transcript), sig);

    byte[] KeyWith(byte[] otherEph, byte[] transcript)
    {
        using var o = ECDiffieHellman.Create();
        o.ImportSubjectPublicKeyInfo(otherEph, out _);
        return HKDF.DeriveKey(HashAlgorithmName.SHA256, _eph.DeriveKeyFromHash(o.PublicKey, HashAlgorithmName.SHA256), 32, transcript, Encoding.UTF8.GetBytes("YA-CONTEST parola"));
    }

    const int NonceSize = 12, TagSize = 16;
    static AesGcm Gcm(byte[] key) =>
#if NET8_0_OR_GREATER
        new(key, TagSize);
#else
        new(key);
#endif

    /// <summary>nonce | etichetta | testo cifrato.</summary>
    public byte[] Seal(string word, byte[] otherEph, byte[] transcript)
    {
        var plain = Encoding.UTF8.GetBytes(word); var r = new byte[NonceSize + TagSize + plain.Length];
        RandomNumberGenerator.Fill(r.AsSpan(0, NonceSize));
        using var g = Gcm(KeyWith(otherEph, transcript));
        g.Encrypt(r.AsSpan(0, NonceSize), plain, r.AsSpan(NonceSize + TagSize), r.AsSpan(NonceSize, TagSize));
        return r;
    }

    /// <summary>La parola, o null se i dati non sono quelli mandati dalla principale.</summary>
    public string? Open(byte[] box, byte[] otherEph, byte[] transcript)
    {
        if (box.Length < NonceSize + TagSize) return null;
        try
        {
            var plain = new byte[box.Length - NonceSize - TagSize];
            using var g = Gcm(KeyWith(otherEph, transcript));
            g.Decrypt(box.AsSpan(0, NonceSize), box.AsSpan(NonceSize + TagSize), box.AsSpan(NonceSize, TagSize), plain);
            return Encoding.UTF8.GetString(plain);
        }
        catch (CryptographicException) { return null; }
    }

    public void Dispose() => _eph.Dispose();
}
