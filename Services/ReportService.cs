using Microsoft.EntityFrameworkCore;
using System.Text;
using মতলব_এন্টারপ্রাইজ.Data;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class ReportService(ApplicationDbContext db) : IReportService
{
    public async Task<object> GetDashboardChartDataAsync()
    {
        var last30 = DateTime.UtcNow.Date.AddDays(-29);
        // SQLite can't SUM decimal in SQL — fetch to client then aggregate
        var salesInRange = await db.Sales
            .Where(x => x.SaleDate >= last30)
            .Select(x => new { x.SaleDate.Date, x.TotalAmount })
            .ToListAsync();

        var trend = salesInRange
            .GroupBy(x => x.Date)
            .Select(g => new { Date = g.Key.ToString("yyyy-MM-dd"), Revenue = g.Sum(x => x.TotalAmount) })
            .OrderBy(x => x.Date)
            .ToList();

        var topProducts = await db.SaleItems
            .GroupBy(x => x.ProductName)
            .Select(g => new { Name = g.Key, Qty = g.Sum(x => x.Quantity) })
            .OrderByDescending(x => x.Qty)
            .Take(5)
            .ToListAsync();

        return new { trend, topProducts };
    }

    public async Task<string> ExportDailyCsvAsync(DateTime date)
    {
        var start = date.Date;
        var end = date.Date.AddDays(1);
        var sales = await db.Sales.Where(x => x.SaleDate >= start && x.SaleDate < end).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("InvoiceNumber,Date,TotalAmount,PaymentMethod,Status");
        foreach (var sale in sales)
        {
            sb.AppendLine($"{sale.InvoiceNumber},{sale.SaleDate:yyyy-MM-dd HH:mm},{sale.TotalAmount},{sale.PaymentMethod},{sale.Status}");
        }
        return sb.ToString();
    }
}
