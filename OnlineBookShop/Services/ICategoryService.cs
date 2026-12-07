using OnlineBookShop.Models;

namespace OnlineBookShop.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> NameExistsAsync(string categoryName, int? excludeId = null);

        /// <summary>Връща false, ако вече има категория със същото име.</summary>
        Task<bool> CreateAsync(Category category);

        /// <summary>Връща false, ако категорията не съществува или името е заето.</summary>
        Task<bool> UpdateAsync(Category category);

        /// <summary>Връща false, ако категорията не съществува или има книги в нея.</summary>
        Task<bool> DeleteAsync(int id);
    }
}
