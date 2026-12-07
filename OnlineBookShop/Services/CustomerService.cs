using Microsoft.EntityFrameworkCore;
using OnlineBookShop.Models;
using OnlineBookShop.Services.Security;

namespace OnlineBookShop.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly BookWorldDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public CustomerService(BookWorldDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            var normalized = email.Trim().ToLower();
            return await _context.Customers.FirstOrDefaultAsync(c => c.Email.ToLower() == normalized);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Customers.AnyAsync(c => c.CustomerId == id);
        }

        public async Task<bool> CreateAsync(Customer customer, string password)
        {
            customer.Email = customer.Email.Trim();
            if (await GetByEmailAsync(customer.Email) != null) return false;

            customer.PasswordHash = _passwordHasher.HashPassword(password);
            customer.Role = string.IsNullOrWhiteSpace(customer.Role) ? "User" : customer.Role;

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Customer customer, string? newPassword)
        {
            var existing = await _context.Customers.FindAsync(customer.CustomerId);
            if (existing == null) return false;

            var emailOwner = await GetByEmailAsync(customer.Email);
            if (emailOwner != null && emailOwner.CustomerId != customer.CustomerId) return false;

            existing.FirstName = customer.FirstName;
            existing.LastName = customer.LastName;
            existing.Email = customer.Email.Trim();
            existing.Phone = customer.Phone;
            existing.Role = string.IsNullOrWhiteSpace(customer.Role) ? "User" : customer.Role;

            // Паролата се сменя само ако е въведена нова
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                existing.PasswordHash = _passwordHasher.HashPassword(newPassword);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return false;

            // Клиент с поръчки не може да бъде изтрит (историята на поръчките трябва да се пази)
            bool hasOrders = await _context.Orders.AnyAsync(o => o.CustomerId == id);
            if (hasOrders) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
