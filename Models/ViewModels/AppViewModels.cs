using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Models.ViewModels;

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; }
}

public class RegisterUserViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string FullName { get; set; } = string.Empty;
    [Required] public UserRole Role { get; set; } = UserRole.Cashier;
    [Required, DataType(DataType.Password)] public string Password { get; set; } = string.Empty;
}

public class PublicRegisterViewModel
{
    [Required, MaxLength(120)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), MinLength(8)] public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class DashboardViewModel
{
    public decimal TodayRevenue { get; set; }
    public decimal WeekRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public int TodaySalesCount { get; set; }
    public int LowStockCount { get; set; }
    public int ExpiryAlertCount { get; set; }
    public List<Sale> RecentSales { get; set; } = new();
}

public class ProductListViewModel
{
    public List<Product> Products { get; set; } = new();
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public string Search { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public int? SupplierId { get; set; }
}

public class ProductEditViewModel
{
    public Product Product { get; set; } = new();
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
    public IEnumerable<SelectListItem> Suppliers { get; set; } = [];
}

public class PosItemInput
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }
}

public class CheckoutViewModel
{
    public List<PosItemInput> Items { get; set; } = [];
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
    public decimal AmountPaid { get; set; }
}

public class HomeViewModel
{
    public List<Product> Products { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public LoginViewModel Login { get; set; } = new();
    public PublicRegisterViewModel Register { get; set; } = new();
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
}

public class CustomerCartItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CustomerOrderViewModel
{
    public List<CustomerCartItem> Items { get; set; } = [];
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
}
