using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize]
public class SalesController(ISaleService saleService) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, string? cashierId, PaymentMethod? paymentMethod, SaleStatus? status)
        => View(await saleService.GetSalesAsync(from, to, cashierId, paymentMethod, status));

    public async Task<IActionResult> Details(int id)
    {
        var sale = await saleService.GetSaleAsync(id);
        return sale is null ? NotFound() : View(sale);
    }

    [Authorize(Roles = "Admin,Manager"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, SaleStatus status)
    {
        await saleService.VoidOrRefundAsync(id, status);
        return RedirectToAction(nameof(Details), new { id });
    }
}
