using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using OnlineBookShop.Models;

namespace OnlineBookShop.Tests
{
    /// <summary>Общи помощни методи за тестовете.</summary>
    public static class TestHelpers
    {
        /// <summary>
        /// Нова, празна InMemory база за всеки тест.
        /// InMemory не поддържа транзакции, затова игнорираме предупреждението –
        /// така OrderService може да се тества без промени в production кода.
        /// </summary>
        public static BookWorldDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<BookWorldDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var context = new BookWorldDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        public static IConfiguration CreateJwtConfiguration()
        {
            return new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = "TestSecretKeyForUnitTests_1234567890!!",
                    ["Jwt:Issuer"] = "OnlineBookShop",
                    ["Jwt:Audience"] = "OnlineBookShopUsers"
                })
                .Build();
        }

        /// <summary>Добавя категория и книга в базата и връща книгата.</summary>
        public static async Task<Book> SeedBookAsync(BookWorldDbContext context, int stock = 10, decimal price = 20m, string title = "Test Book")
        {
            var category = await context.Categories.FirstOrDefaultAsync()
                           ?? new Category { CategoryName = "Fiction" };

            var book = new Book
            {
                Title = title,
                Author = "Test Author",
                Price = price,
                StockQuantity = stock,
                Category = category
            };

            context.Books.Add(book);
            await context.SaveChangesAsync();
            return book;
        }

        public static async Task<Customer> SeedCustomerAsync(BookWorldDbContext context, string email = "ivan@test.com")
        {
            var customer = new Customer
            {
                FirstName = "Ivan",
                LastName = "Petrov",
                Email = email,
                Phone = "0888123456",
                Role = "User"
            };

            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            return customer;
        }
    }
}
