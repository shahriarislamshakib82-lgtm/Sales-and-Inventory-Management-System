using System.ComponentModel.DataAnnotations;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class Alert
{
    public int Id { get; set; }
    public AlertType Type { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [Required, MaxLength(250)] public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
