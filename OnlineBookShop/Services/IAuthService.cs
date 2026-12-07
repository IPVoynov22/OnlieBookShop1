using OnlineBookShop.Models;

namespace OnlineBookShop.Services
{
    public record AuthResult(bool Success, string? Error = null, Customer? Customer = null);

    public interface IAuthService
    {
        /// <summary>Регистрира нов потребител с хеширана парола и роля "User".</summary>
        Task<AuthResult> RegisterAsync(RegisterViewModel model);

        /// <summary>Проверява имейл и парола. Връща клиента или null при грешни данни.</summary>
        Task<Customer?> AuthenticateAsync(string email, string password);

        /// <summary>Генерира JWT токен за клиента.</summary>
        string GenerateJwtToken(Customer customer);
    }
}
