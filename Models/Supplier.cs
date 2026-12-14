using System.ComponentModel.DataAnnotations;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class Supplier
{
    public int Id { get; set; }
    [Required, MaxLength(160)] public string CompanyName { get; set; } = string.Empty;
    [MaxLength(120)] public string? ContactPerson { get; set; }
    [MaxLength(50)] public string? Phone { get; set; }
    [MaxLength(100)] public string? Email { get; set; }
    [MaxLength(500)] public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
