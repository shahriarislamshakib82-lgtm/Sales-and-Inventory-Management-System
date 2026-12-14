namespace মতলব_এন্টারপ্রাইজ.Services;

public interface ISettingsService
{
    Task<string> GetAsync(string key, string fallback = "");
    Task SetAsync(string key, string value);
    Task<Dictionary<string, string>> GetAllAsync();
}
