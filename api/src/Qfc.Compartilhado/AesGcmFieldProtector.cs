using System.Security.Cryptography;
using System.Text;

namespace Qfc.Compartilhado;

public sealed class AesGcmFieldProtector : IFieldProtector
{
    private readonly byte[] _encryptionKey;
    private readonly byte[] _blindIndexKey;

    private AesGcmFieldProtector(byte[] encryptionKey, byte[] blindIndexKey)
    {
        _encryptionKey = encryptionKey;
        _blindIndexKey = blindIndexKey;
    }

    public static AesGcmFieldProtector FromBase64(string base64EncryptionKey, string base64BlindIndexKey)
    {
        var encryptionKey = Convert.FromBase64String(base64EncryptionKey);
        var blindIndexKey = Convert.FromBase64String(base64BlindIndexKey);
        if (encryptionKey.Length != 32) throw new InvalidOperationException("A chave AES deve ter 32 bytes em Base64.");
        if (blindIndexKey.Length != 32) throw new InvalidOperationException("A chave HMAC deve ter 32 bytes em Base64.");
        return new AesGcmFieldProtector(encryptionKey, blindIndexKey);
    }

    public string Protect(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var plaintext = Encoding.UTF8.GetBytes(value);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(_encryptionKey, tagSizeInBytes: 16);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);
        var result = new byte[nonce.Length + tag.Length + ciphertext.Length];
        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
        Buffer.BlockCopy(ciphertext, 0, result, nonce.Length + tag.Length, ciphertext.Length);
        return Convert.ToBase64String(result);
    }

    public string Unprotect(string value)
    {
        var encoded = Convert.FromBase64String(value);
        if (encoded.Length < 28) throw new InvalidOperationException("Valor protegido inválido.");
        var nonce = encoded[..12];
        var tag = encoded[12..28];
        var ciphertext = encoded[28..];
        var plaintext = new byte[ciphertext.Length];
        using var aes = new AesGcm(_encryptionKey, tagSizeInBytes: 16);
        aes.Decrypt(nonce, ciphertext, tag, plaintext);
        return Encoding.UTF8.GetString(plaintext);
    }

    public string BlindIndex(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        using var hmac = new HMACSHA256(_blindIndexKey);
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(value.Trim().ToUpperInvariant())));
    }
}
