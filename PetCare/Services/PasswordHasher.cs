using System.Security.Cryptography;

namespace PetCare.Services;

public static class PasswordHasher
{
    private const int Iterations = 600_000;

    public static (string Hash, string Salt) Hash(string password)
    {
        // Un sel différent et aléatoire pour chaque compte
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        return (Compute(password, salt), Convert.ToBase64String(salt));
    }

    public static bool Verify(string password, string hash, string salt)
    {
        string test = Compute(password, Convert.FromBase64String(salt));
        return CryptographicOperations.FixedTimeEquals(
            Convert.FromBase64String(test), Convert.FromBase64String(hash));
    }

    private static string Compute(string password, byte[] salt) =>
        Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, 32));
}