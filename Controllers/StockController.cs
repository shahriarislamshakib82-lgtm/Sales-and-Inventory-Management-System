using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class StockController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Movements() => View(await db.StockMovements.Include(x => x.Product).OrderByDescending(x => x.CreatedAt).ToListAsync());
    public async Task<IActionResult> LowStock() => View(await db.Products.Where(x => x.StockQuantity <= x.LowStockThreshold).ToListAsync());
    public async Task<IActionResult> ExpiryAlerts() => View(await db.Products.Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value <= DateTime.UtcNow.AddDays(30)).ToListAsync());
}
