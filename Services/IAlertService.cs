using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Services;

public interface IAlertService
{
    Task CreateAsync(AlertType type, string message, int? productId = null);
    Task<List<Alert>> GetRecentAsync(int count = 10);
    Task<int> GetUnreadCountAsync();
    Task MarkReadAsync(int id);
    Task MarkAllReadAsync();
}
