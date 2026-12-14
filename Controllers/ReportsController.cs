using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class ReportsController(IReportService reportService) : Controller
{
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Export(string type, DateTime? date)
    {
        if (!string.Equals(type, "daily", StringComparison.OrdinalIgnoreCase))
            return BadRequest("Only daily export is implemented.");
        var csv = await reportService.ExportDailyCsvAsync(date ?? DateTime.UtcNow.Date);
        return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"report-{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
