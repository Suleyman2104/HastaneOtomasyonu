using System.Security.Cryptography;

namespace HospitalAutomation.Business.Security;

/// <summary>
/// Parolayı PBKDF2 ile geri çevrilemeyen bir özete dönüştürür. Her parolaya rastgele bir tuz eklenir;
/// bu nedenle aynı parolayı seçen iki kullanıcının özetleri farklıdır.
/// </summary>
internal static class PasswordHasher
{
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    /// <returns>"tekrar sayısı.tuz.özet" biçiminde metin; tekrar sayısı ileride artırılsa da eski parolalar geçerli kalır.</returns>
    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
        return string.Join('.', Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(key));
    }

    public static bool Verify(string password, string passwordHash)
    {
        string[] parts = passwordHash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations))
        {
            return false;
        }

        byte[] expected = Convert.FromBase64String(parts[2]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
            password, Convert.FromBase64String(parts[1]), iterations, Algorithm, expected.Length);

        // Karşılaştırma süresi, kaç karakterin doğru olduğunu ele vermez.
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
