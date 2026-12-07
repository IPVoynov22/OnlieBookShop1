using System.ComponentModel.DataAnnotations;

namespace OnlineBookShop.Models.Dtos
{
    // =====================================================================
    // DTO (Data Transfer Objects) за REST API-то.
    // API-то НЕ връща директно EF моделите – така не изтичат вътрешни данни
    // (напр. PasswordHash) и няма проблеми с циклични референции.
    // =====================================================================

    // ---------- Книги ----------
    public record BookDto(
        int BookId,
        string Title,
        string Author,
        decimal Price,
        int StockQuantity,
        int CategoryId,
        string? CategoryName,
        string? ImageUrl);

    public class BookRequestDto
    {
        [Required, StringLength(150, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Zа-яА-ЯёЁъѝўў\s\.\-]+$", ErrorMessage = "The Author field can only contain letters, spaces, dots, and hyphens.")]
        public string Author { get; set; } = string.Empty;

        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int StockQuantity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A valid CategoryId is required.")]
        public int CategoryId { get; set; }
    }

    public record PagedResultDto<T>(IEnumerable<T> Items, int PageNumber, int PageSize, int TotalPages);

    // ---------- Категории ----------
    public record CategoryDto(int CategoryId, string CategoryName);

    public class CategoryRequestDto
    {
        [Required, StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Zа-яА-ЯёЁъѝўў\s\.\-]+$", ErrorMessage = "The Category Name can only contain letters, spaces, dots, and hyphens.")]
        public string CategoryName { get; set; } = string.Empty;
    }

    // ---------- Поръчки ----------
    public record OrderItemDto(int BookId, string? Title, int Quantity, decimal UnitPrice);

    public record OrderDto(
        int OrderId,
        DateTime? OrderDate,
        string? OrderStatus,
        decimal TotalAmount,
        string? CustomerName,
        string? CustomerEmail,
        IEnumerable<OrderItemDto> Items);

    public class OrderItemRequestDto
    {
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; }
    }

    public class CreateOrderRequestDto
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\+?[0-9\s\-\(\)]{7,15}$", ErrorMessage = "Invalid phone number format.")]
        public string Phone { get; set; } = string.Empty;

        [Required, MinLength(1, ErrorMessage = "The order must contain at least one item.")]
        public List<OrderItemRequestDto> Items { get; set; } = new();
    }

    // ---------- Автентикация ----------
    public class LoginRequestDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

    public record AuthResponseDto(string Token, string Email, string Role, string FullName);

    // ---------- Мапване от модели към DTO ----------
    public static class DtoMapper
    {
        public static BookDto ToDto(this Book b) =>
            new(b.BookId, b.Title, b.Author, b.Price, b.StockQuantity, b.CategoryId, b.Category?.CategoryName, b.ImageUrl);

        public static CategoryDto ToDto(this Category c) =>
            new(c.CategoryId, c.CategoryName);

        public static OrderDto ToDto(this Order o) =>
            new(o.OrderId,
                o.OrderDate,
                o.OrderStatus,
                o.TotalAmount,
                o.Customer == null ? null : $"{o.Customer.FirstName} {o.Customer.LastName}",
                o.Customer?.Email,
                o.OrderItems.Select(i => new OrderItemDto(i.BookId, i.Book?.Title, i.Quantity, i.UnitPrice)).ToList());
    }
}
