using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using OnlineBookShop.Models;
using OnlineBookShop.Services.Security;

namespace OnlineBookShop.Services
{
    public class AuthService : IAuthService
    {
        private readonly ICustomerService _customerService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly BookWorldDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(
            ICustomerService customerService,
            IPasswordHasher passwordHasher,
            BookWorldDbContext context,
            IConfiguration configuration)
        {
            _customerService = customerService;
            _passwordHasher = passwordHasher;
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
        {
            var existing = await _customerService.GetByEmailAsync(model.Email);
            if (existing != null)
            {
                // Клиент, създаден автоматично при поръчка като гост (без парола),
                // може да "довърши" регистрацията си със същия имейл.
                if (string.IsNullOrEmpty(existing.PasswordHash))
                {
                    existing.FirstName = model.FirstName;
                    existing.LastName = model.LastName;
                    existing.Phone = model.Phone;
                    existing.PasswordHash = _passwordHasher.HashPassword(model.Password);
                    existing.Role ??= "User";
                    await _context.SaveChangesAsync();
                    return new AuthResult(true, Customer: existing);
                }

                return new AuthResult(false, "A user with this email already exists.");
            }

            var customer = new Customer
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                Role = "User" // при регистрация потребителят НИКОГА не може сам да стане Admin
            };

            bool created = await _customerService.CreateAsync(customer, model.Password);
            return created
                ? new AuthResult(true, Customer: customer)
                : new AuthResult(false, "A user with this email already exists.");
        }

        public async Task<Customer?> AuthenticateAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
                return null;

            var customer = await _customerService.GetByEmailAsync(email);
            if (customer == null || string.IsNullOrEmpty(customer.PasswordHash))
                return null;

            if (_passwordHasher.IsHashed(customer.PasswordHash))
            {
                return _passwordHasher.VerifyPassword(password, customer.PasswordHash) ? customer : null;
            }

            // Стари акаунти, създадени преди хеширането, имат паролата в чист вид.
            // При успешен вход паролата веднага се хешира и се презаписва.
            if (SlowEquals(customer.PasswordHash, password))
            {
                customer.PasswordHash = _passwordHasher.HashPassword(password);
                await _context.SaveChangesAsync();
                return customer;
            }

            return null;
        }

        public string GenerateJwtToken(Customer customer)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, customer.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, customer.Email),
                new Claim(ClaimTypes.Role, customer.Role ?? "User"),
                new Claim("CustomerId", customer.CustomerId.ToString()),
                new Claim("FullName", $"{customer.FirstName} {customer.LastName}")
            };

            var jwtKey = _configuration["Jwt:Key"]
                         ?? throw new InvalidOperationException("Jwt:Key is not configured.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static bool SlowEquals(string a, string b)
        {
            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
        }
    }
}
