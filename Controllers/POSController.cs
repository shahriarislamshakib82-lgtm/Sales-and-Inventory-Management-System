using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager,Cashier")]
public class POSController(ApplicationDbContext db, ISaleService saleService, IInvoiceService invoiceService, ISettingsService settingsService) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Products = await db.Products.Include(x => x.Category).Where(x => x.IsActive).ToListAsync();
        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).ToListAsync();
        ViewBag.TaxRate = decimal.TryParse(await settingsService.GetAsync("TaxRate", "0"), out var t) ? t : 0m;
        return View(new CheckoutViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> FindByBarcode(string barcode)
    {
        var product = await db.Products.FirstOrDefaultAsync(x => x.Barcode == barcode && x.IsActive);
        return product is null ? NotFound() : Json(new { product.Id, product.Name, product.SalePrice, product.StockQuantity });
    }

    [HttpPost, IgnoreAntiforgeryToken]
    public async Task<IActionResult> Checkout([FromBody] CheckoutViewModel vm)
    {
        try
        {
            var userId = User.Claims.First(x => x.Type.EndsWith("nameidentifier")).Value;
            var taxRate = decimal.TryParse(await settingsService.GetAsync("TaxRate", "0"), out var t) ? t : 0m;
            var sale = await saleService.CheckoutAsync(userId, vm, taxRate);
            return Json(new { saleId = sale.Id, redirect = Url.Action(nameof(Invoice), new { saleId = sale.Id }) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    public async Task<IActionResult> Invoice(int saleId)
    {
        var sale = await saleService.GetSaleAsync(saleId);
        return sale is null ? NotFound() : View(sale);
    }

    public async Task<IActionResult> DownloadInvoice(int saleId)
    {
        var bytes = await invoiceService.GenerateInvoicePdfAsync(saleId);
        return File(bytes, "application/pdf", $"invoice-{saleId}.pdf");
    }
}
