using System.ComponentModel.DataAnnotations;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public StockMovementType MovementType { get; set; }
    public int Quantity { get; set; }
    [MaxLength(80)] public string? ReferenceId { get; set; }
    [MaxLength(500)] public string? Notes { get; set; }
    public string CreatedById { get; set; } = string.Empty;
    public ApplicationUser? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
