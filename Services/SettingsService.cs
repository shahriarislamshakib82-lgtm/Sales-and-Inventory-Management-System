using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class SettingsService(IServiceScopeFactory scopeFactory) : ISettingsService
{
    public async Task<string> GetAsync(string key, string fallback = "")
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Settings.Where(x => x.Key == key).Select(x => x.Value).FirstOrDefaultAsync() ?? fallback;
    }

    public async Task SetAsync(string key, string value)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var setting = await db.Settings.FirstOrDefaultAsync(x => x.Key == key);
        if (setting is null)
        {
            db.Settings.Add(new Setting { Key = key, Value = value });
        }
        else
        {
            setting.Value = value;
        }
        await db.SaveChangesAsync();
    }

    public async Task<Dictionary<string, string>> GetAllAsync()
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await db.Settings.ToDictionaryAsync(x => x.Key, x => x.Value);
    }
}
