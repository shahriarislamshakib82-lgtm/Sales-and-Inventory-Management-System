using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class SupplierController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Suppliers.Include(x => x.PurchaseOrders).ToListAsync());
    public IActionResult Create() => View(new Supplier());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Supplier model) { if (!ModelState.IsValid) return View(model); db.Suppliers.Add(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var item = await db.Suppliers.FindAsync(id); return item is null ? NotFound() : View(item); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Supplier model) { if (!ModelState.IsValid) return View(model); db.Suppliers.Update(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) { var item = await db.Suppliers.FindAsync(id); if (item is not null) { db.Suppliers.Remove(item); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
