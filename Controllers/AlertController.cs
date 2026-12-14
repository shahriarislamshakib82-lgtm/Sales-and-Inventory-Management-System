using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize]
public class AlertController(ApplicationDbContext db, IAlertService alertService) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Alerts.OrderByDescending(x => x.CreatedAt).ToListAsync());
    [HttpGet] public async Task<IActionResult> UnreadCount() => Json(await alertService.GetUnreadCountAsync());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> MarkRead(int id) { await alertService.MarkReadAsync(id); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> MarkAllRead() { await alertService.MarkAllReadAsync(); return RedirectToAction(nameof(Index)); }
}
