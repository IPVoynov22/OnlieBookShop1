using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OnlineBookShop.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "First name is required.")]
    [RegularExpression(@"^[a-zA-Zа-яА-Я]+$", ErrorMessage = "First name must contain only letters.")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Last name is required.")]
    [RegularExpression(@"^[a-zA-Zа-яА-Я]+$", ErrorMessage = "Last name must contain only letters.")]
    public string LastName { get; set; } = null!;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = null!;


    [RegularExpression(@"^\d+$", ErrorMessage = "Phone number must contain only digits.")]
    [StringLength(15, MinimumLength = 6, ErrorMessage = "Phone number must be between 6 and 15 digits.")]
    public string? Phone { get; set; }
    
    // Тук се пази САМО хешът на паролата (PBKDF2), никога чистата парола.
    // Валидацията на паролата е в RegisterViewModel / NewPassword.
    [JsonIgnore]
    public string? PasswordHash { get; set; }

    // Нова парола от админ формите (Create/Edit). НЕ се записва в базата –
    // сервизът я хешира и записва резултата в PasswordHash.
    [NotMapped]
    [JsonIgnore]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, and one number.")]
    public string? NewPassword { get; set; }

    public string? Role { get; set; } = "User";

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}