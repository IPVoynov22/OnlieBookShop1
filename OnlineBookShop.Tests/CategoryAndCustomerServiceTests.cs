using Microsoft.EntityFrameworkCore;
using OnlineBookShop.Models;
using OnlineBookShop.Services;
using OnlineBookShop.Services.Security;
using Xunit;

namespace OnlineBookShop.Tests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task CreateAsync_WithDuplicateName_ReturnsFalse()
        {
            using var context = TestHelpers.CreateContext();
            var service = new CategoryService(context);
            await service.CreateAsync(new Category { CategoryName = "Fantasy" });

            var result = await service.CreateAsync(new Category { CategoryName = " fantasy " });

            Assert.False(result);
            Assert.Single(await context.Categories.ToListAsync());
        }

        [Fact]
        public async Task UpdateAsync_WithNewName_UpdatesCategory()
        {
            using var context = TestHelpers.CreateContext();
            var category = new Category { CategoryName = "Histroy" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();
            var service = new CategoryService(context);

            var result = await service.UpdateAsync(new Category { CategoryId = category.CategoryId, CategoryName = "History" });

            Assert.True(result);
            Assert.Equal("History", (await context.Categories.FindAsync(category.CategoryId))!.CategoryName);
        }

        [Fact]
        public async Task DeleteAsync_CategoryWithBooks_ReturnsFalseAndKeepsCategory()
        {
            using var context = TestHelpers.CreateContext();
            var book = await TestHelpers.SeedBookAsync(context);
            var service = new CategoryService(context);

            var result = await service.DeleteAsync(book.CategoryId);

            Assert.False(result);
            Assert.True(await context.Categories.AnyAsync(c => c.CategoryId == book.CategoryId));
        }
    }

    public class CustomerServiceTests
    {
        [Fact]
        public async Task UpdateAsync_WithoutNewPassword_KeepsExistingHash()
        {
            using var context = TestHelpers.CreateContext();
            var hasher = new PasswordHasher();
            var service = new CustomerService(context, hasher);
            var customer = new Customer { FirstName = "Ivan", LastName = "Petrov", Email = "ivan@test.com" };
            await service.CreateAsync(customer, "Password1");
            var originalHash = customer.PasswordHash;

            var edited = new Customer
            {
                CustomerId = customer.CustomerId,
                FirstName = "Georgi",
                LastName = "Petrov",
                Email = "ivan@test.com",
                Role = "User"
            };
            var result = await service.UpdateAsync(edited, newPassword: null);

            Assert.True(result);
            var saved = await context.Customers.SingleAsync();
            Assert.Equal("Georgi", saved.FirstName);
            Assert.Equal(originalHash, saved.PasswordHash);
            Assert.True(hasher.VerifyPassword("Password1", saved.PasswordHash));
        }

        [Fact]
        public async Task DeleteAsync_CustomerWithOrders_ReturnsFalse()
        {
            using var context = TestHelpers.CreateContext();
            var customer = await TestHelpers.SeedCustomerAsync(context);
            context.Orders.Add(new Order { CustomerId = customer.CustomerId, OrderStatus = "Pending", TotalAmount = 10m });
            await context.SaveChangesAsync();
            var service = new CustomerService(context, new PasswordHasher());

            var result = await service.DeleteAsync(customer.CustomerId);

            Assert.False(result);
            Assert.Single(await context.Customers.ToListAsync());
        }
    }
}
