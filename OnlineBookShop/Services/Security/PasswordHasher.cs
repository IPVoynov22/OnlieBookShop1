using System.Security.Cryptography;

namespace OnlineBookShop.Services.Security
{
    /// <summary>
    /// Хеширане на пароли с PBKDF2 (HMAC-SHA256) + случайна сол.
    /// - Солта е уникална за всяка парола, затова две еднакви пароли дават различни хешове.
    /// - Голям брой итерации прави brute-force атаките бавни.
    /// - Сравнението е в константно време (FixedTimeEquals), за да няма timing атаки.
    /// Формат на записа: PBKDF2$100000${сол Base64}${хеш Base64}
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int SaltSize = 16;      // 128 бита
        private const int KeySize = 32;       // 256 бита
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        public string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);

            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public bool VerifyPassword(string password, string? storedHash)
        {
            if (string.IsNullOrEmpty(password) || !IsHashed(storedHash))
                return false;

            var parts = storedHash!.Split('$');
            if (!int.TryParse(parts[1], out int iterations) || iterations <= 0)
                return false;

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expectedHash.Length);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

        public bool IsHashed(string? value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            var parts = value.Split('$');
            return parts.Length == 4 && parts[0] == Prefix;
        }
    }
}
