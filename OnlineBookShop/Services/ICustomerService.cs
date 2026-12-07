using OnlineBookShop.Models;

namespace OnlineBookShop.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<bool> ExistsAsync(int id);

        /// <summary>Създава клиент и хешира паролата. Връща false, ако имейлът е зает.</summary>
        Task<bool> CreateAsync(Customer customer, string password);

        /// <summary>
        /// Обновява данните на клиента. Ако newPassword е празна, старата парола се запазва.
        /// Връща false, ако клиентът не съществува или имейлът е зает от друг.
        /// </summary>
        Task<bool> UpdateAsync(Customer customer, string? newPassword);

        /// <summary>Връща false, ако клиентът не съществува или има поръчки.</summary>
        Task<bool> DeleteAsync(int id);
    }
}
