namespace মতলব_এন্টারপ্রাইজ.Services;

public interface IReportService
{
    Task<object> GetDashboardChartDataAsync();
    Task<string> ExportDailyCsvAsync(DateTime date);
}
