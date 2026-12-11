using System.Security.Cryptography;
using System.Text;

namespace Qfc.Compartilhado;

public sealed class AesGcmFieldProtector : IFieldProtector
{
    private readonly byte[] _key;

    private AesGcmFieldProtector(byte[] key) => _key = key;

    public static AesGcmFieldProtector FromBase64(string base64Key)
    {
        var key = Convert.FromBase64String(base64Key);
        if (key.Length != 32) throw new InvalidOperationException("A chave de criptografia deve ter 32 bytes em Base64.");
        return new AesGcmFieldProtector(key);
    }

    public string Protect(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var nonce = RandomNumberGenerator.GetBytes(12);
        var plaintext = Encoding.UTF8.GetBytes(value);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(_key, tagSizeInBytes: 16);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);
        var result = new byte[nonce.Length + tag.Length + ciphertext.Length];
        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length, tag.Length);
        Buffer.BlockCopy(ciphertext, 0, result, nonce.Length + tag.Length, ciphertext.Length);
        return Convert.ToBase64String(result);
    }

    public string BlindIndex(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        using var hmac = new HMACSHA256(_key);
        return Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(value.Trim().ToUpperInvariant())));
    }
}
