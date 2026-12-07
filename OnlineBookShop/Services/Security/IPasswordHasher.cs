namespace OnlineBookShop.Services.Security
{
    /// <summary>
    /// Хешира и проверява пароли. Паролите НИКОГА не се пазят в чист вид в базата.
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>Връща хеш във формат PBKDF2$итерации$сол$хеш (Base64).</summary>
        string HashPassword(string password);

        /// <summary>Проверява дали паролата съответства на записания хеш.</summary>
        bool VerifyPassword(string password, string? storedHash);

        /// <summary>Проверява дали стойността е хеш, генериран от този клас.</summary>
        bool IsHashed(string? value);
    }
}
