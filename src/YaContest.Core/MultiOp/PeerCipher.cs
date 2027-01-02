// YA-CONTEST — GPL-3.0-or-later
// Collegamento cifrato fra due postazioni, con la tecnica di IP-DESK-CTRL (Net/SecureLink.cs, di IC8TEM, GPL-3): chiave fissa di ogni PC,
// chiavi usa e getta a ogni collegamento, tutto firmato, AES-256-GCM con un contatore per verso. Qui cambia che il messaggio ha misure fisse,
// che il contatore non viaggia (un pezzo ripetuto, tolto o spostato non si apre) e che chi ascolta decide chi far parlare prima di rispondere.
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace YaContest.Core.MultiOp;

/// <summary>Il collegamento cifrato non si è aperto, o quello che è arrivato non è di chi dovrebbe.</summary>
public sealed class PeerCipherException : IOException
{
    /// <summary>L'altro ha chiuso senza mandare nemmeno un byte: una versione vecchia, o una porta che non ci vuole.</summary>
    public bool NoReply { get; }
    public PeerCipherException(string text, bool noReply = false) : base(text) => NoReply = noReply;
}

/// <summary>
/// Un flusso cifrato sopra un altro. Apertura: chi chiama manda la riga <see cref="Preface"/>, la sua chiave fissa, quella usa e getta e 32 byte a
/// caso; chi risponde manda lo stesso e la sua firma; chi chiama manda la sua firma. Si firma l'impronta di tutti e due i messaggi, quindi
/// nessuno può cambiarne un pezzo o riusare un'apertura vecchia. Poi ogni pezzo è: lunghezza (4 byte) | etichetta (16) | testo cifrato.
/// </summary>
public sealed class PeerCipherStream : Stream
{
    /// <summary>La prima riga: una versione vecchia la prende per un messaggio sbagliato e chiude.</summary>
    public static readonly byte[] Preface = Encoding.ASCII.GetBytes("YA-CONTEST-CIFRATO 1\n");
    const int KeySize = 91, PointAt = 27, RandomSize = 32, HelloSize = 2 * KeySize + RandomSize, SigSize = 64, TagSize = 16, Head = 4 + TagSize;
    /// <summary>Testo per pezzo: pochi KB, così la memoria prima di aver controllato l'etichetta è poca e su una linea lenta si vede che l'altro è vivo.</summary>
    public const int Chunk = 4096;

    readonly Stream _s;
    readonly AesGcm _out, _in;
    ulong _nOut, _nIn;
    readonly byte[] _head = new byte[Head], _ct = new byte[Chunk], _plain = new byte[Chunk], _send = new byte[Head + Chunk];
    int _pos, _len;

    /// <summary>La chiave fissa dell'altro PC, dimostrata.</summary>
    public byte[] PeerKey { get; }

    PeerCipherStream(Stream s, byte[] peer, byte[] keyOut, byte[] keyIn) { _s = s; PeerKey = peer; _out = Gcm(keyOut); _in = Gcm(keyIn); }

    static AesGcm Gcm(byte[] key) =>
#if NET8_0_OR_GREATER
        new(key, TagSize);
#else
        new(key);
#endif

    // ------------------------------------------------------------------ apertura
    /// <summary>Chi chiama.</summary>
    public static async Task<PeerCipherStream> CallAsync(Stream s, PeerIdentity me, CancellationToken ct)
    {
        using var eph = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        var mine = HelloOf(me, eph);
        var theirs = new byte[HelloSize]; var sig = new byte[SigSize];
        int got = 0;
        try
        {
            await s.WriteAsync(Preface.Concat(mine).ToArray(), ct).ConfigureAwait(false);
            got = await FillAsync(s, theirs, HelloSize, ct).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException && !ct.IsCancellationRequested) { }   // chiuso mentre si scriveva: è come non aver risposto
        if (got == 0) throw new PeerCipherException("la postazione principale ha chiuso senza rispondere", true);
        if (got < HelloSize || await FillAsync(s, sig, SigSize, ct).ConfigureAwait(false) < SigSize) throw new PeerCipherException("collegamento cifrato interrotto");
        var key = theirs.AsSpan(0, KeySize).ToArray();
        var t = PeerPairing.Hash("cifrato", mine, theirs);
        if (!GoodKeys(theirs, me.PublicKey) || !PeerIdentity.Verify(key, PeerPairing.Hash("cifrato, chi risponde", t), sig)) throw new PeerCipherException("la postazione principale non ha dimostrato la sua chiave");
        await s.WriteAsync(me.Sign(PeerPairing.Hash("cifrato, chi chiama", t)), ct).ConfigureAwait(false);
        return Make(s, eph, theirs, key, t, caller: true);
    }

    /// <summary>Chi risponde; la riga <see cref="Preface"/> è già stata letta.</summary>
    /// <param name="admit">La chiave di chi chiama (non ancora dimostrata) può parlare? Se no si chiude senza rispondere niente.</param>
    public static async Task<PeerCipherStream> AnswerAsync(Stream s, PeerIdentity me, Func<byte[], bool> admit, CancellationToken ct)
    {
        var theirs = new byte[HelloSize]; var sig = new byte[SigSize];
        if (await FillAsync(s, theirs, HelloSize, ct).ConfigureAwait(false) < HelloSize || !GoodKeys(theirs, me.PublicKey)) throw new PeerCipherException("apertura non valida");
        var key = theirs.AsSpan(0, KeySize).ToArray();
        if (!admit(key)) throw new PeerCipherException("PC non conosciuto");
        using var eph = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        var mine = HelloOf(me, eph);
        var t = PeerPairing.Hash("cifrato", theirs, mine);
        await s.WriteAsync(mine.Concat(me.Sign(PeerPairing.Hash("cifrato, chi risponde", t))).ToArray(), ct).ConfigureAwait(false);
        if (await FillAsync(s, sig, SigSize, ct).ConfigureAwait(false) < SigSize || !PeerIdentity.Verify(key, PeerPairing.Hash("cifrato, chi chiama", t), sig)) throw new PeerCipherException("chiave non dimostrata");
        return Make(s, eph, theirs, key, t, caller: false);
    }

    static byte[] HelloOf(PeerIdentity me, ECDiffieHellman eph) => me.PublicKey.Concat(eph.ExportSubjectPublicKeyInfo()).Concat(RandomNumberGenerator.GetBytes(RandomSize)).ToArray();

    /// <summary>Le due chiavi sono P-256 scritte come la nostra: nessun altro tipo di chiave arriva alle librerie.</summary>
    static bool GoodKeys(byte[] hello, byte[] like) => hello.AsSpan(0, PointAt).SequenceEqual(like.AsSpan(0, PointAt)) && hello.AsSpan(KeySize, PointAt).SequenceEqual(like.AsSpan(0, PointAt));

    static PeerCipherStream Make(Stream s, ECDiffieHellman eph, byte[] theirs, byte[] key, byte[] transcript, bool caller)
    {
        byte[]? secret = null, all = null;
        try
        {
            using var o = ECDiffieHellman.Create();
            o.ImportSubjectPublicKeyInfo(theirs.AsSpan(KeySize, KeySize), out _);
            secret = eph.DeriveKeyFromHash(o.PublicKey, HashAlgorithmName.SHA256);
            all = HKDF.DeriveKey(HashAlgorithmName.SHA256, secret, 64, transcript, Encoding.UTF8.GetBytes("YA-CONTEST cifrato"));
            byte[] a = all[..32], b = all[32..];   // da chi chiama, da chi risponde
            try { return new PeerCipherStream(s, key, caller ? a : b, caller ? b : a); }
            finally { CryptographicOperations.ZeroMemory(a); CryptographicOperations.ZeroMemory(b); }
        }
        catch (CryptographicException) { throw new PeerCipherException("chiave usa e getta non valida"); }
        finally { if (secret != null) CryptographicOperations.ZeroMemory(secret); if (all != null) CryptographicOperations.ZeroMemory(all); }
    }

    /// <summary>Riempie i primi <paramref name="n"/> byte; restituisce quanti ne sono arrivati prima della chiusura.</summary>
    static async Task<int> FillAsync(Stream s, byte[] b, int n, CancellationToken ct)
    {
        int got = 0;
        while (got < n)
        {
            int r = await s.ReadAsync(b.AsMemory(got, n - got), ct).ConfigureAwait(false);
            if (r <= 0) break;
            got += r;
        }
        return got;
    }

    // ------------------------------------------------------------------ dati
    /// <summary>Il contatore del pezzo: non si ripete mai con la stessa chiave.</summary>
    static byte[] NonceOf(ulong n) { var b = new byte[12]; BinaryPrimitives.WriteUInt64BigEndian(b.AsSpan(4), n); return b; }

    /// <summary>Uno solo per volta (lo garantisce <see cref="PeerConnection"/>).</summary>
    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken ct)
    {
        for (int i = 0; i < count; i += Chunk)
        {
            int n = Math.Min(Chunk, count - i);
            BinaryPrimitives.WriteInt32BigEndian(_send, n);
            _out.Encrypt(NonceOf(_nOut++), buffer.AsSpan(offset + i, n), _send.AsSpan(Head, n), _send.AsSpan(4, TagSize), _send.AsSpan(0, 4));
            await _s.WriteAsync(_send.AsMemory(0, Head + n), ct).ConfigureAwait(false);
        }
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct)
    {
        if (count == 0) return 0;
        if (_pos >= _len)
        {
            if (await FillAsync(_s, _head, Head, ct).ConfigureAwait(false) < Head) return 0;   // chiuso
            int n = BinaryPrimitives.ReadInt32BigEndian(_head);
            if (n is < 1 or > Chunk) throw new PeerCipherException("dati cifrati non validi");
            if (await FillAsync(_s, _ct, n, ct).ConfigureAwait(false) < n) return 0;
            try { _in.Decrypt(NonceOf(_nIn++), _ct.AsSpan(0, n), _head.AsSpan(4, TagSize), _plain.AsSpan(0, n), _head.AsSpan(0, 4)); }
            catch (CryptographicException) { throw new PeerCipherException("dati cambiati, ripetuti o mancanti sulla linea: collegamento chiuso"); }
            _pos = 0; _len = n;
        }
        int k = Math.Min(count, _len - _pos);
        Array.Copy(_plain, _pos, buffer, offset, k); _pos += k;
        return k;
    }

    public override bool CanRead => true;
    public override bool CanWrite => true;
    public override bool CanSeek => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override int Read(byte[] buffer, int offset, int count) => ReadAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();
    public override void Write(byte[] buffer, int offset, int count) => WriteAsync(buffer, offset, count, CancellationToken.None).GetAwaiter().GetResult();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    protected override void Dispose(bool disposing) { if (disposing) { _out.Dispose(); _in.Dispose(); _s.Dispose(); } base.Dispose(disposing); }
}
