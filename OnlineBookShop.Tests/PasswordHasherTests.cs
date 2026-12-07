using OnlineBookShop.Services.Security;
using Xunit;

namespace OnlineBookShop.Tests
{
    public class PasswordHasherTests
    {
        private readonly PasswordHasher _hasher = new();

        [Fact]
        public void HashPassword_ReturnsPbkdf2FormatAndNotPlainText()
        {
            var hash = _hasher.HashPassword("Secret123");

            Assert.StartsWith("PBKDF2$", hash);
            Assert.DoesNotContain("Secret123", hash);
            Assert.Equal(4, hash.Split('$').Length);
            Assert.True(_hasher.IsHashed(hash));
        }

        [Fact]
        public void HashPassword_SamePasswordTwice_ProducesDifferentHashes()
        {
            var hash1 = _hasher.HashPassword("Secret123");
            var hash2 = _hasher.HashPassword("Secret123");

            // Различна сол => различен хеш, дори паролата да е една и съща
            Assert.NotEqual(hash1, hash2);
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ReturnsTrue()
        {
            var hash = _hasher.HashPassword("Secret123");

            Assert.True(_hasher.VerifyPassword("Secret123", hash));
        }

        [Fact]
        public void VerifyPassword_WithWrongPassword_ReturnsFalse()
        {
            var hash = _hasher.HashPassword("Secret123");

            Assert.False(_hasher.VerifyPassword("secret123", hash));
            Assert.False(_hasher.VerifyPassword("WrongPass1", hash));
        }

        [Fact]
        public void VerifyPassword_WithInvalidOrMissingHash_ReturnsFalse()
        {
            Assert.False(_hasher.VerifyPassword("Secret123", null));
            Assert.False(_hasher.VerifyPassword("Secret123", ""));
            Assert.False(_hasher.VerifyPassword("Secret123", "Secret123"));            // чист текст
            Assert.False(_hasher.VerifyPassword("Secret123", "PBKDF2$abc$!!$??"));     // повреден хеш
            Assert.Throws<ArgumentException>(() => _hasher.HashPassword(""));
        }
    }
}
