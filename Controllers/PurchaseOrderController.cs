using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class PurchaseOrderController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(PurchaseOrderStatus? status)
    {
        var q = db.PurchaseOrders.Include(x => x.Supplier).AsQueryable();
        if (status.HasValue) q = q.Where(x => x.Status == status.Value);
        return View(await q.OrderByDescending(x => x.OrderDate).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Suppliers = await db.Suppliers.Where(x => x.IsActive).ToListAsync();
        ViewBag.Products = await db.Products.Where(x => x.IsActive).ToListAsync();
        return View(new PurchaseOrder { OrderNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PurchaseOrder po)
    {
        po.TotalAmount = po.Items.Sum(x => x.TotalCost);
        db.PurchaseOrders.Add(po);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var po = await db.PurchaseOrders.Include(x => x.Supplier).Include(x => x.Items).ThenInclude(x => x.Product).FirstOrDefaultAsync(x => x.Id == id);
        return po is null ? NotFound() : View(po);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Receive(int id)
    {
        var po = await db.PurchaseOrders.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);
        if (po is null) return NotFound();
        foreach (var item in po.Items)
        {
            var product = await db.Products.FindAsync(item.ProductId);
            if (product is null) continue;
            product.StockQuantity += item.Quantity;
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                MovementType = StockMovementType.Purchase,
                ReferenceId = po.OrderNumber,
                CreatedById = User.Claims.First(x => x.Type.EndsWith("nameidentifier")).Value
            });
        }
        po.Status = PurchaseOrderStatus.Received;
        po.ActualDeliveryDate = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
}
