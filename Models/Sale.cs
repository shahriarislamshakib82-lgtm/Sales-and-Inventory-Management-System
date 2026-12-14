using System.ComponentModel.DataAnnotations;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class Sale
{
    public int Id { get; set; }
    [Required, MaxLength(40)] public string InvoiceNumber { get; set; } = string.Empty;
    [Required] public string CashierId { get; set; } = string.Empty;
    public ApplicationUser? Cashier { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal ChangeAmount { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Completed;
    public bool IsOnlineOrder { get; set; } = false;
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
