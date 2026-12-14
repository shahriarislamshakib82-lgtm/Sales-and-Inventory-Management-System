using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class CategoryController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Categories.Include(x => x.Products).ToListAsync());
    public IActionResult Create() => View(new Category());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category model) { if (!ModelState.IsValid) return View(model); db.Categories.Add(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Edit(int id) { var c = await db.Categories.FindAsync(id); return c is null ? NotFound() : View(c); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Category model) { if (!ModelState.IsValid) return View(model); db.Categories.Update(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) { var c = await db.Categories.FindAsync(id); if (c is not null) { db.Categories.Remove(c); await db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
