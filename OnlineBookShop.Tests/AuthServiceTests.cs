using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using OnlineBookShop.Models;
using OnlineBookShop.Services;
using OnlineBookShop.Services.Security;
using Xunit;

namespace OnlineBookShop.Tests
{
    public class AuthServiceTests
    {
        private static AuthService CreateService(BookWorldDbContext context)
        {
            var hasher = new PasswordHasher();
            var customerService = new CustomerService(context, hasher);
            return new AuthService(customerService, hasher, context, TestHelpers.CreateJwtConfiguration());
        }

        private static RegisterViewModel NewRegistration(string email = "maria@test.com") => new()
        {
            FirstName = "Maria",
            LastName = "Ivanova",
            Email = email,
            Phone = "0899123456",
            Password = "Password1",
            ConfirmPassword = "Password1"
        };

        [Fact]
        public async Task RegisterAsync_NewUser_StoresHashedPasswordAndUserRole()
        {
            using var context = TestHelpers.CreateContext();
            var service = CreateService(context);

            var result = await service.RegisterAsync(NewRegistration());

            Assert.True(result.Success);
            var saved = await context.Customers.SingleAsync();
            Assert.NotEqual("Password1", saved.PasswordHash);
            Assert.StartsWith("PBKDF2$", saved.PasswordHash);
            Assert.Equal("User", saved.Role);
        }

        [Fact]
        public async Task RegisterAsync_DuplicateEmail_ReturnsError()
        {
            using var context = TestHelpers.CreateContext();
            var service = CreateService(context);
            await service.RegisterAsync(NewRegistration("dup@test.com"));

            var result = await service.RegisterAsync(NewRegistration("DUP@test.com"));

            Assert.False(result.Success);
            Assert.NotNull(result.Error);
            Assert.Single(await context.Customers.ToListAsync());
        }

        [Fact]
        public async Task AuthenticateAsync_WithCorrectCredentials_ReturnsCustomer()
        {
            using var context = TestHelpers.CreateContext();
            var service = CreateService(context);
            await service.RegisterAsync(NewRegistration());

            var customer = await service.AuthenticateAsync("maria@test.com", "Password1");

            Assert.NotNull(customer);
            Assert.Equal("maria@test.com", customer.Email);
        }

        [Fact]
        public async Task AuthenticateAsync_WithWrongPassword_ReturnsNull()
        {
            using var context = TestHelpers.CreateContext();
            var service = CreateService(context);
            await service.RegisterAsync(NewRegistration());

            Assert.Null(await service.AuthenticateAsync("maria@test.com", "WrongPass1"));
            Assert.Null(await service.AuthenticateAsync("nobody@test.com", "Password1"));
        }

        [Fact]
        public async Task AuthenticateAsync_LegacyPlainTextPassword_LogsInAndUpgradesToHash()
        {
            using var context = TestHelpers.CreateContext();
            var customer = await TestHelpers.SeedCustomerAsync(context, "old@test.com");
            customer.PasswordHash = "OldPlain123"; // стар акаунт с парола в чист вид
            await context.SaveChangesAsync();
            var service = CreateService(context);

            var result = await service.AuthenticateAsync("old@test.com", "OldPlain123");

            Assert.NotNull(result);
            var updated = await context.Customers.SingleAsync();
            Assert.StartsWith("PBKDF2$", updated.PasswordHash);
            Assert.True(new PasswordHasher().VerifyPassword("OldPlain123", updated.PasswordHash));
        }

        [Fact]
        public void GenerateJwtToken_ContainsEmailRoleAndCustomerIdClaims()
        {
            using var context = TestHelpers.CreateContext();
            var service = CreateService(context);
            var customer = new Customer { CustomerId = 7, FirstName = "Admin", LastName = "Root", Email = "admin@test.com", Role = "Admin" };

            var token = service.GenerateJwtToken(customer);
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

            Assert.Equal("OnlineBookShop", jwt.Issuer);
            Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == "admin@test.com");
            Assert.Contains(jwt.Claims, c => (c.Type == "role" || c.Type == ClaimTypes.Role) && c.Value == "Admin");
            Assert.Contains(jwt.Claims, c => c.Type == "CustomerId" && c.Value == "7");
            Assert.True(jwt.ValidTo > DateTime.UtcNow);
        }
    }
}
