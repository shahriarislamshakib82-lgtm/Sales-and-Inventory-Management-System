using System.ComponentModel.DataAnnotations;

namespace মতলব_এন্টারপ্রাইজ.Models;

public class Setting
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Key { get; set; } = string.Empty;
    [MaxLength(500)] public string Value { get; set; } = string.Empty;
}
