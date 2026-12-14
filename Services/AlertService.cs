using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class AlertService(ApplicationDbContext db) : IAlertService
{
    public async Task CreateAsync(AlertType type, string message, int? productId = null)
    {
        db.Alerts.Add(new Alert { Type = type, Message = message, ProductId = productId });
        await db.SaveChangesAsync();
    }

    public Task<List<Alert>> GetRecentAsync(int count = 10) =>
        db.Alerts.OrderByDescending(x => x.CreatedAt).Take(count).ToListAsync();

    public Task<int> GetUnreadCountAsync() => db.Alerts.CountAsync(x => !x.IsRead);

    public async Task MarkReadAsync(int id)
    {
        var alert = await db.Alerts.FindAsync(id);
        if (alert is null) return;
        alert.IsRead = true;
        alert.ReadAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task MarkAllReadAsync()
    {
        var alerts = await db.Alerts.Where(x => !x.IsRead).ToListAsync();
        foreach (var alert in alerts)
        {
            alert.IsRead = true;
            alert.ReadAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync();
    }
}
