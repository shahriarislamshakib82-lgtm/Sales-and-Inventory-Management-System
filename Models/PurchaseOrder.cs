using System.ComponentModel.DataAnnotations;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class PurchaseOrder
{
    public int Id { get; set; }
    [Required, MaxLength(40)] public string OrderNumber { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpectedDeliveryDate { get; set; }
    public DateTime? ActualDeliveryDate { get; set; }
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    [MaxLength(600)] public string? Notes { get; set; }
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
}
