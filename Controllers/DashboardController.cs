using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize]
public class DashboardController(ApplicationDbContext db, IReportService reportService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;
        var week = today.AddDays(-7);
        var month = today.AddDays(-30);
        // SQLite can't SUM decimal columns in SQL — fetch amounts client-side then aggregate
        var todaySales    = await db.Sales.Where(x => x.SaleDate >= today).Select(x => x.TotalAmount).ToListAsync();
        var weekSales     = await db.Sales.Where(x => x.SaleDate >= week).Select(x => x.TotalAmount).ToListAsync();
        var monthSales    = await db.Sales.Where(x => x.SaleDate >= month).Select(x => x.TotalAmount).ToListAsync();

        var vm = new DashboardViewModel
        {
            TodayRevenue   = todaySales.Sum(),
            WeekRevenue    = weekSales.Sum(),
            MonthRevenue   = monthSales.Sum(),
            TodaySalesCount = todaySales.Count,
            LowStockCount  = await db.Products.CountAsync(x => x.StockQuantity <= x.LowStockThreshold),
            ExpiryAlertCount = await db.Products.CountAsync(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value <= DateTime.UtcNow.AddDays(30)),
            RecentSales    = await db.Sales.Include(x => x.Cashier).OrderByDescending(x => x.SaleDate).Take(10).ToListAsync()
        };
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> GetChartData()
    {
        var data = await reportService.GetDashboardChartDataAsync();
        return Json(data);
    }
}
