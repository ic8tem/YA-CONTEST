// Da IP-TRX-CTRL di IC8TEM (AGPL-3.0), riusato dall'autore in YA-CONTEST (GPL-3.0)
// Origine: src/IpTrxCtrl/Core/Crypto.cs (IP-TRX-CTRL 0.5.4). Tenute solo le parti che servono al client:
// HKDF/HMAC, AES-256-GCM, identificativo e impronta dell'abbinamento, segreto dal numero di 10 cifre
// e dal codice fisso di 12 cifre (stessi parametri PBKDF2, altrimenti il server non riconosce il client).
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Security.Cryptography;
using System.Text;

namespace YaContest.Radio.IpTrx;

public static class IpTrxCrypto
{
    public const int KeySize = 32;      // AES-256
    public const int NonceSize = 12;
    public const int TagSize = 16;

    public static byte[] Hkdf(byte[] ikm, byte[] salt, string info, int length = KeySize)
        => HKDF.DeriveKey(HashAlgorithmName.SHA256, ikm, length, salt, Encoding.UTF8.GetBytes(info));

    public static byte[] Hmac(byte[] key, params byte[][] parts)
    {
        using var h = new HMACSHA256(key);
        foreach (var p in parts) h.TransformBlock(p, 0, p.Length, null, 0);
        h.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
        return h.Hash!;
    }

    public static bool Equal(byte[] a, byte[] b) => CryptographicOperations.FixedTimeEquals(a, b);

    public static byte[] Concat(params byte[][] parts)
    {
        byte[] r = new byte[parts.Sum(p => p.Length)];
        int o = 0;
        foreach (var p in parts) { p.CopyTo(r, o); o += p.Length; }
        return r;
    }

    /// <summary>AES-GCM con etichetta da 16 byte (.NET 6, per Windows 7/8, non ha il costruttore con la lunghezza).</summary>
    public static AesGcm NewGcm(byte[] key)
    {
#if NET8_0_OR_GREATER
        return new AesGcm(key, TagSize);
#else
        return new AesGcm(key);
#endif
    }

    /// <summary>Formato: nonce(12) | tag(16) | testo cifrato.</summary>
    public static byte[] Seal(byte[] key, byte[] plain)
    {
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] ct = new byte[plain.Length];
        byte[] tag = new byte[TagSize];
        using (var g = NewGcm(key)) g.Encrypt(nonce, plain, ct, tag);
        return Concat(nonce, tag, ct);
    }

    public static byte[] Open(byte[] key, byte[] sealedData)
    {
        if (sealedData.Length < NonceSize + TagSize) throw new CryptographicException("Pacchetto troppo corto");
        var nonce = sealedData.AsSpan(0, NonceSize);
        var tag = sealedData.AsSpan(NonceSize, TagSize);
        var ct = sealedData.AsSpan(NonceSize + TagSize);
        byte[] plain = new byte[ct.Length];
        using (var g = NewGcm(key)) g.Decrypt(nonce, ct, tag, plain);
        return plain;
    }

    // ---------- Numero di abbinamento (10 cifre, valido 10 minuti) e codice fisso del server (12 cifre)
    public const int PairingDigits = 10;
    public const int PairingWindowMinutes = 10;
    const int PairingIterations = 200_000;
    public const int FixedCodeDigits = 12;
    const int FixedIterations = 600_000;

    /// <summary>Solo le cifre: 10 = numero temporaneo, 12 = codice fisso del server.</summary>
    public static bool TryNormalizeAnyCode(string? input, out string digits)
    {
        digits = new string((input ?? "").Where(c => c is >= '0' and <= '9').ToArray());
        return digits.Length == PairingDigits || digits.Length == FixedCodeDigits;
    }

    /// <summary>Finestra di 10 minuti (UTC) in cui cade un istante.</summary>
    public static long PairingWindow(DateTime utc) => new DateTimeOffset(utc).ToUnixTimeSeconds() / (PairingWindowMinutes * 60);

    public static byte[] PairingSecretFromNumber(string digits, long window) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.ASCII.GetBytes(digits),
            Encoding.ASCII.GetBytes("IP-TRX-CTRL abbinamento v3 | finestra " + window.ToString(System.Globalization.CultureInfo.InvariantCulture)),
            PairingIterations, HashAlgorithmName.SHA256, KeySize);

    public static byte[] PairingSecretFromFixedCode(string digits) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.ASCII.GetBytes(digits), Encoding.ASCII.GetBytes("IP-TRX-CTRL codice fisso del server v3"),
            FixedIterations, HashAlgorithmName.SHA256, KeySize);

    /// <summary>
    /// Segreti da provare per un codice: il codice fisso ne ha uno; il numero temporaneo quello della finestra attuale,
    /// delle due precedenti e della successiva (attesa fino a 10 minuti e orologi un po' diversi), come il client di IP-TRX-CTRL.
    /// </summary>
    public static byte[][] PairingSecrets(string digits, DateTime utcNow)
    {
        if (digits.Length == FixedCodeDigits) return new[] { PairingSecretFromFixedCode(digits) };
        long now = PairingWindow(utcNow);
        long[] windows = { now, now - 1, now - 2, now + 1 };
        return windows.AsParallel().AsOrdered().Select(w => PairingSecretFromNumber(digits, w)).ToArray();
    }

    /// <summary>Identificativo pubblico dell'abbinamento (non rivela la chiave).</summary>
    public static byte[] PairId(byte[] master) => Hkdf(master, Array.Empty<byte>(), "aal-pairid", 8);

    /// <summary>Impronta dell'abbinamento («A1B2 C3D4 …»), la stessa che mostra IP-TRX-CTRL.</summary>
    public static string Fingerprint(byte[] master)
    {
        byte[] f = Hkdf(master, Array.Empty<byte>(), "aal-fingerprint", 8);
        return string.Join(" ", Enumerable.Range(0, 4).Select(i => Convert.ToHexString(f, i * 2, 2)));
    }
}
