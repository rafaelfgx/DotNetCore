using System.Security.Cryptography;
using System.Text;

namespace DotNetCore.Security;

public sealed class HashService : IHashService
{
    private const int SaltSize = 32;
    private const int KeySize = 64;
    private const int Iterations = 500_000;

    public static string Salt() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltSize));

    public string Create(string value, string salt) => Convert.ToBase64String(Hash(value, salt));

    public bool Validate(string value, string salt, string hash) => CryptographicOperations.FixedTimeEquals(Hash(value, salt), Convert.FromBase64String(hash));

    private static byte[] Hash(string value, string salt) => Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(value), Encoding.UTF8.GetBytes(salt), Iterations, HashAlgorithmName.SHA3_512, KeySize);
}
