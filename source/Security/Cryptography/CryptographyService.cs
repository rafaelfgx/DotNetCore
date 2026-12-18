using System.Security.Cryptography;
using System.Text;

namespace DotNetCore.Security;

public sealed class CryptographyService(string password) : ICryptographyService
{
    private const int KeySize = 32;
    private const int Iterations = 500_000;
    private const int NonceSize = 12;
    private const int TagSize = 16;

    private readonly byte[] _password = Encoding.UTF8.GetBytes(password);

    public string Encrypt(string value, string salt)
    {
        var valueBytes = Encoding.UTF8.GetBytes(value);

        var encrypted = new byte[NonceSize + valueBytes.Length + TagSize];

        var span = encrypted.AsSpan();

        var nonce = span[..NonceSize];

        RandomNumberGenerator.Fill(nonce);

        using var aesGcm = new AesGcm(DeriveKey(salt), TagSize);

        aesGcm.Encrypt(nonce, valueBytes, span.Slice(NonceSize, valueBytes.Length), span[^TagSize..]);

        return Convert.ToBase64String(encrypted);
    }

    public string Decrypt(string value, string salt)
    {
        ReadOnlySpan<byte> valueBytes = Convert.FromBase64String(value);

        var cipherText = valueBytes[NonceSize..^TagSize];

        var decrypted = new byte[cipherText.Length];

        using var aesGcm = new AesGcm(DeriveKey(salt), TagSize);

        aesGcm.Decrypt(valueBytes[..NonceSize], cipherText, valueBytes[^TagSize..], decrypted);

        return Encoding.UTF8.GetString(decrypted);
    }

    private byte[] DeriveKey(string salt) => Rfc2898DeriveBytes.Pbkdf2(_password, Encoding.UTF8.GetBytes(salt), Iterations, HashAlgorithmName.SHA3_512, KeySize);
}
