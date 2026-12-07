using Microsoft.EntityFrameworkCore;
using OnlineBookShop.Models;

namespace OnlineBookShop.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly BookWorldDbContext _context;

        public CategoryService(BookWorldDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Categories.AnyAsync(c => c.CategoryId == id);
        }

        public async Task<bool> NameExistsAsync(string categoryName, int? excludeId = null)
        {
            var name = categoryName.Trim().ToLower();
            return await _context.Categories.AnyAsync(c =>
                c.CategoryName.ToLower() == name &&
                (excludeId == null || c.CategoryId != excludeId));
        }

        public async Task<bool> CreateAsync(Category category)
        {
            category.CategoryName = category.CategoryName.Trim();
            if (await NameExistsAsync(category.CategoryName)) return false;

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            var existing = await _context.Categories.FindAsync(category.CategoryId);
            if (existing == null) return false;

            var newName = category.CategoryName.Trim();
            if (await NameExistsAsync(newName, category.CategoryId)) return false;

            existing.CategoryName = newName;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return false;

            // Не позволяваме изтриване на категория, в която има книги (FK грешка в базата)
            bool hasBooks = await _context.Books.AnyAsync(b => b.CategoryId == id);
            if (hasBooks) return false;

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
