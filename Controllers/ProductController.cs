using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize]
public class ProductController(ApplicationDbContext db, IProductService productService, IBarcodeService barcodeService) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, int? supplierId, int page = 1)
    {
        ViewBag.Categories = await db.Categories.Where(x => x.IsActive).ToListAsync();
        ViewBag.Suppliers = await db.Suppliers.Where(x => x.IsActive).ToListAsync();
        return View(await productService.GetPagedAsync(search, categoryId, supplierId, page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await productService.GetByIdAsync(id);
        if (product is null) return NotFound();
        ViewBag.StockMovements = await db.StockMovements.Where(x => x.ProductId == id).OrderByDescending(x => x.CreatedAt).Take(20).ToListAsync();
        ViewBag.BarcodeImage = barcodeService.GeneratePngBase64(product.Barcode);
        return View(product);
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = new SelectList(await db.Categories.Where(x => x.IsActive).ToListAsync(), "Id", "Name");
        ViewBag.Suppliers = new SelectList(await db.Suppliers.Where(x => x.IsActive).ToListAsync(), "Id", "CompanyName");
        return View(new Product());
    }

    [Authorize(Roles = "Admin,Manager"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(product);
        await productService.CreateAsync(product, imageFile);
        TempData["Toast"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await productService.GetByIdAsync(id);
        if (product is null) return NotFound();
        ViewBag.Categories = new SelectList(await db.Categories.Where(x => x.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
        ViewBag.Suppliers = new SelectList(await db.Suppliers.Where(x => x.IsActive).ToListAsync(), "Id", "CompanyName", product.SupplierId);
        return View(product);
    }

    [Authorize(Roles = "Admin,Manager"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Product product, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View(product);
        await productService.UpdateAsync(product, imageFile);
        TempData["Toast"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await productService.DeleteAsync(id);
        TempData["Toast"] = "Product deleted.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Manager"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AdjustStock(int productId, int quantity, string note)
    {
        var userId = User.Claims.First(x => x.Type.EndsWith("nameidentifier")).Value;
        await productService.AdjustStockAsync(productId, quantity, note, userId);
        return RedirectToAction(nameof(Details), new { id = productId });
    }
}
