using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class OrdersController(ISaleService saleService) : Controller
{
    public async Task<IActionResult> Index(SaleStatus? status)
    {
        ViewBag.CurrentStatus = status;
        return View(await saleService.GetOnlineOrdersAsync(status));
    }

    public async Task<IActionResult> Details(int id)
    {
        var sale = await saleService.GetSaleAsync(id);
        if (sale is null || !sale.IsOnlineOrder) return NotFound();
        return View(sale);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, SaleStatus status)
    {
        await saleService.UpdateOrderStatusAsync(id, status);
        TempData["Toast"] = $"Order status updated to {status}.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
