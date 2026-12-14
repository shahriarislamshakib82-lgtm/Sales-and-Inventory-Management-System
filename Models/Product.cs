using System.ComponentModel.DataAnnotations;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(64)]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(64)]
    public string Barcode { get; set; } = string.Empty;

    [MaxLength(800)]
    public string? Description { get; set; }

    [Required]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Range(0, 9999999)]
    public decimal CostPrice { get; set; }

    [Range(0, 9999999)]
    public decimal SalePrice { get; set; }

    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; } = 10;
    public DateTime? ExpiryDate { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}