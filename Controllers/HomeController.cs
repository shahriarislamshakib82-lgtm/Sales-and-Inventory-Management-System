using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

public class HomeController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    // Landing page — guests see login/register + products, logged-in users redirect
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole(UserRole.Customer.ToString()))
                return RedirectToAction("Shop", "Home");
            return RedirectToAction("Index", "Dashboard");
        }

        var vm = await BuildHomeViewModel(search, categoryId);
        return View(vm);
    }

    // Public self-registration
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register([Bind(Prefix = "Register")] PublicRegisterViewModel reg, string? search, int? categoryId)
    {
        if (!ModelState.IsValid)
        {
            var vm = await BuildHomeViewModel(search, categoryId);
            vm.Register = reg;
            ViewBag.ActiveTab = "register";
            return View("Index", vm);
        }

        var existing = await userManager.FindByEmailAsync(reg.Email);
        if (existing is not null)
        {
            ModelState.AddModelError("Register.Email", "An account with this email already exists.");
            var vm = await BuildHomeViewModel(search, categoryId);
            vm.Register = reg;
            ViewBag.ActiveTab = "register";
            return View("Index", vm);
        }

        var user = new ApplicationUser
        {
            UserName = reg.Email,
            Email = reg.Email,
            FullName = reg.FullName,
            Role = UserRole.Customer,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, reg.Password);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors)
                ModelState.AddModelError("Register.Password", e.Description);
            var vm = await BuildHomeViewModel(search, categoryId);
            vm.Register = reg;
            ViewBag.ActiveTab = "register";
            return View("Index", vm);
        }

        await userManager.AddToRoleAsync(user, UserRole.Customer.ToString());
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Shop");
    }

    // Customer shop — browse products and place orders
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Shop(string? search, int? categoryId)
    {
        var query = db.Products
            .Include(x => x.Category)
            .Where(x => x.IsActive && x.StockQuantity > 0);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.Description!.Contains(search));
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        var vm = new HomeViewModel
        {
            Products = await query.OrderBy(x => x.Name).ToListAsync(),
            Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(),
            Search = search,
            CategoryId = categoryId
        };
        return View(vm);
    }

    // Place order from shop
    [Authorize(Roles = "Customer"), HttpPost, IgnoreAntiforgeryToken]
    public async Task<IActionResult> PlaceOrder([FromBody] CustomerOrderViewModel input)
    {
        if (input.Items.Count == 0)
            return BadRequest(new { error = "Cart is empty." });

        var userId = userManager.GetUserId(User)!;
        var ids = input.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = await db.Products.Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id);

        foreach (var item in input.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var p) || p.StockQuantity < item.Quantity)
                return BadRequest(new { error = $"Insufficient stock for '{products.GetValueOrDefault(item.ProductId)?.Name ?? "product"}'." });
        }
        var sale = new Sale
        {
            InvoiceNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            CashierId = userId,
            PaymentMethod = input.PaymentMethod,
            SaleDate = DateTime.UtcNow,
            Status = SaleStatus.Pending,
            IsOnlineOrder = true
        };

        foreach (var item in input.Items)
        {
            var product = products[item.ProductId];
            var lineTotal = product.SalePrice * item.Quantity;
            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Barcode = product.Barcode,
                Quantity = item.Quantity,
                UnitPrice = product.SalePrice,
                Discount = 0,
                TotalPrice = lineTotal
            });
            product.StockQuantity -= item.Quantity;
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = -item.Quantity,
                MovementType = StockMovementType.Sale,
                ReferenceId = sale.InvoiceNumber,
                CreatedById = userId,
                Notes = "Customer Order"
            });
        }

        sale.SubTotal = sale.Items.Sum(x => x.UnitPrice * x.Quantity);
        sale.DiscountAmount = 0;
        sale.TaxAmount = 0;
        sale.TotalAmount = sale.SubTotal;
        sale.AmountPaid = sale.TotalAmount;
        sale.ChangeAmount = 0;

        db.Sales.Add(sale);
        await db.SaveChangesAsync();

        return Ok(new { orderId = sale.Id, invoiceNumber = sale.InvoiceNumber, total = sale.TotalAmount });
    }

    // Order confirmation page
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> OrderConfirm(int orderId)
    {
        var sale = await db.Sales
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == orderId && x.CashierId == userManager.GetUserId(User));
        return sale is null ? NotFound() : View(sale);
    }

    // My Orders history
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> MyOrders()
    {
        var userId = userManager.GetUserId(User)!;
        var orders = await db.Sales
            .Include(x => x.Items)
            .Where(x => x.CashierId == userId)
            .OrderByDescending(x => x.SaleDate)
            .ToListAsync();
        return View(orders);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });

    private async Task<HomeViewModel> BuildHomeViewModel(string? search, int? categoryId)
    {
        var query = db.Products
            .Include(x => x.Category)
            .Where(x => x.IsActive && x.StockQuantity > 0);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || (x.Description != null && x.Description.Contains(search)));
        if (categoryId.HasValue)
            query = query.Where(x => x.CategoryId == categoryId.Value);

        return new HomeViewModel
        {
            Products = await query.OrderBy(x => x.Name).ToListAsync(),
            Categories = await db.Categories.Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(),
            Search = search,
            CategoryId = categoryId
        };
    }
}
