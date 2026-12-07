using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OnlineBookShop.Models;
using OnlineBookShop.Services;
using OnlineBookShop.Services.Security;

var builder = WebApplication.CreateBuilder(args);

// 1. Добавяне на връзката с базата данни (DbContext)
builder.Services.AddDbContext<BookWorldDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Регистрация на Service Layer (Бизнес логиката)
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Хеширане на пароли (PBKDF2) – няма състояние, затова е Singleton
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();

// 3. Добавяне на Session (Необходимо за пазаруването и количката)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Сесията пази количката 30 минути
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. Настройка на JWT Bearer Authentication с поддръжка на Cookie за MVC
var jwtKey = builder.Configuration["Jwt:Key"]
             ?? throw new InvalidOperationException("Jwt:Key is missing in appsettings.json");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };

    options.Events = new JwtBearerEvents
    {
        // MVC: токенът идва от бисквитката "JwtToken".
        // API: токенът идва от хедъра "Authorization: Bearer ..." (обработва се автоматично).
        // Бисквитката се ползва само ако няма Authorization хедър.
        OnMessageReceived = context =>
        {
            if (string.IsNullOrEmpty(context.Request.Headers.Authorization))
            {
                context.Token = context.Request.Cookies["JwtToken"];
            }
            return Task.CompletedTask;
        },
        // Няма токен или е изтекъл:
        //  - за API (/api/...) връщаме 401 JSON
        //  - за MVC страниците пренасочваме към Login
        OnChallenge = async context =>
        {
            context.HandleResponse();
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { error = "Unauthorized. Please provide a valid JWT token." });
                return;
            }
            context.Response.Redirect("/Account/Login");
        },
        // Логнат, но без нужната роля (напр. User опитва Admin действие)
        OnForbidden = async context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { error = "Forbidden. You do not have permission for this action." });
            }
            // За MVC остава стандартният отговор 403
        }
    };
});

builder.Services.AddAuthorization();

// MVC контролери (с изгледи) + API контролери (Controllers/Api, [ApiController], JSON)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// ВАЖНО: Session middleware трябва да бъде след UseRouting и преди UseAuthentication!
app.UseSession();

// Включване на JWT Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// API контролерите използват attribute routing ([Route("api/...")])
app.MapControllers();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();