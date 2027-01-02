// YA-CONTEST — GPL-3.0-or-later
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core.Update;

/// <summary>L'aggiornamento non si installa perché un controllo non torna; il messaggio dice quale.</summary>
public sealed class UpdateRefusedException : Exception
{
    public UpdateRefusedException(string message) : base(message) { }
}

/// <summary>
/// Firma degli aggiornamenti: ECDSA P-256 con SHA-256 su SHA256SUMS.txt; SHA256SUMS.txt.sig è il base64 della firma DER.
/// Le chiavi pubbliche (PEM) sono dentro il programma: packaging/chiave-aggiornamenti.pub, d'uso, e chiave-aggiornamenti-riserva.pub, di
/// riserva; vale la firma di una delle due. Quelle private le ha solo l'autore.
/// Senza la chiave d'uso la firma non si controlla; con la chiave è obbligatoria.
/// </summary>
public static class UpdateSignature
{
    public const string SumsName = "SHA256SUMS.txt";
    public const string SigName = "SHA256SUMS.txt.sig";

    /// <summary>Prima versione pubblicata con la firma: solo sotto questa, e solo tornando indietro a mano, si accetta un file non firmato.</summary>
    public static readonly Version FirstSigned = new(1, 0, 0);

    /// <summary>Firma da mettere in SHA256SUMS.txt.sig (strumento dell'autore e prove).</summary>
    public static string Sign(byte[] sums, ECDsa privateKey) =>
        Convert.ToBase64String(privateKey.SignData(sums, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence));

    /// <summary>Chiave pubblica da un PEM «PUBLIC KEY». Lancia CryptographicException se non è una P-256.</summary>
    public static ECDsa ImportPublic(string pem)
    {
        var der = Spki(pem);
        if (OperatingSystem.IsWindows())
        {
            // dal blob «ECS1» di CNG: è la forma che capisce anche Windows 7
            var blob = new byte[8 + 64];
            BitConverter.GetBytes(0x31534345).CopyTo(blob, 0);   // "ECS1"
            BitConverter.GetBytes(32).CopyTo(blob, 4);
            Array.Copy(der, Prefix.Length, blob, 8, 64);
            return new ECDsaCng(CngKey.Import(blob, CngKeyBlobFormat.EccPublicBlob));
        }
        var k = ECDsa.Create();
        k.ImportSubjectPublicKeyInfo(der, out _);
        return k;
    }

    // SubjectPublicKeyInfo di una P-256: 27 byte sempre uguali, poi X e Y
    static readonly byte[] Prefix = Convert.FromHexString("3059301306072A8648CE3D020106082A8648CE3D03010703420004");

    static byte[] Spki(string pem)
    {
        byte[] der;
        try
        {
            var f = PemEncoding.Find(pem);
            if (pem[f.Label] != "PUBLIC KEY") throw new CryptographicException("non è una chiave pubblica");
            der = Convert.FromBase64String(pem[f.Base64Data]);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException) { throw new CryptographicException("chiave pubblica illeggibile"); }
        if (der.Length != Prefix.Length + 64 || !der.AsSpan(0, Prefix.Length).SequenceEqual(Prefix)) throw new CryptographicException("la chiave pubblica non è ECDSA P-256");
        return der;
    }

    /// <summary>Le due chiavi in un testo solo, per <see cref="Verify"/>. Null se manca quella d'uso: la riserva da sola non accende il controllo.</summary>
    public static string? Join(string? use, string? spare) =>
        string.IsNullOrWhiteSpace(use) ? null : string.IsNullOrWhiteSpace(spare) ? use : use.TrimEnd() + "\n" + spare;

    /// <summary>La firma è di una delle chiavi pubbliche in <paramref name="publicPem"/> (una o più, una sotto l'altra). Una chiave illeggibile non conta.</summary>
    public static bool Verify(byte[] sums, string signature, string publicPem)
    {
        foreach (Match pem in Regex.Matches(publicPem, "-----BEGIN .+?-----END [^-\r\n]*-----", RegexOptions.Singleline))
            try
            {
                using var k = ImportPublic(pem.Value);
                if (k.VerifyData(sums, Convert.FromBase64String(signature), HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence)) return true;
            }
            catch (Exception ex) when (ex is CryptographicException or FormatException) { }
        return false;
    }

    /// <summary>Impronta del file nell'elenco (formato di sha256sum), col nome esatto; null se non c'è o se compare due volte con valori diversi.</summary>
    public static string? HashOf(string sums, string fileName)
    {
        string? found = null;
        foreach (Match m in Regex.Matches(sums, @"^([0-9a-fA-F]{64}) [ *]([^\r\n]+?)\r?$", RegexOptions.Multiline))
        {
            if (m.Groups[2].Value != fileName) continue;
            var h = m.Groups[1].Value.ToLowerInvariant();
            if (found != null && found != h) return null;
            found = h;
        }
        return found;
    }

    /// <summary>Versione scritta nel nome del pacchetto (YA-CONTEST-1.0.0-win-x64.zip, ya-contest_1.0.0_amd64.deb…); null se non c'è.</summary>
    public static Version? VersionIn(string fileName)
    {
        var m = Regex.Match(fileName, @"(?<![\d.])\d+\.\d+\.\d+(?!\.?\d)");
        return m.Success ? Version.Parse(m.Value) : null;
    }

    /// <summary>
    /// Controlla firma, riga col nome esatto del file e versione nel nome (una release vecchia, firmata davvero, non si può ripresentare come
    /// nuova). Restituisce lo SHA-256 che il file deve avere; altrimenti lancia <see cref="UpdateRefusedException"/> col motivo.
    /// </summary>
    public static string Check(byte[]? sums, string? signature, string publicPem, string fileName, Version version)
    {
        if (sums == null) throw new UpdateRefusedException("nella release manca " + SumsName);
        if (string.IsNullOrWhiteSpace(signature)) throw new UpdateRefusedException("manca la firma dell'autore (" + SigName + ")");
        if (!Verify(sums, signature, publicPem)) throw new UpdateRefusedException("la firma dell'autore non è valida");
        if (VersionIn(fileName) is not { } v || v.ToString(3) != version.ToString(3)) throw new UpdateRefusedException($"il file {fileName} non è della versione {version.ToString(3)}");
        return HashOf(Encoding.UTF8.GetString(sums), fileName) ?? throw new UpdateRefusedException($"{fileName} non è nell'elenco firmato");
    }
}
