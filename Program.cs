using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Hubs;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Services;
var builder = WebApplication.CreateBuilder(args);

static bool LooksLikePlaceholder(string? value)
    => string.IsNullOrWhiteSpace(value) || value.Contains("YOUR_PASSWORD", StringComparison.OrdinalIgnoreCase);

var configuredProvider = (builder.Configuration["DatabaseProvider"] ?? "Auto").Trim();
var defaultConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var sqliteConnectionString = builder.Configuration.GetConnectionString("SqliteConnection")
    ?? $"Data Source={Path.Combine(AppContext.BaseDirectory, "motlob-dev.db")}";

var provider = configuredProvider;
if (string.Equals(provider, "Auto", StringComparison.OrdinalIgnoreCase))
{
    provider = LooksLikePlaceholder(defaultConnectionString) ? "Sqlite" : "MySql";
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (string.Equals(provider, "MySql", StringComparison.OrdinalIgnoreCase))
    {
        if (LooksLikePlaceholder(defaultConnectionString))
            throw new InvalidOperationException("DatabaseProvider is MySql but ConnectionStrings:DefaultConnection is missing/placeholder.");

        options.UseMySql(defaultConnectionString!, ServerVersion.AutoDetect(defaultConnectionString));
    }
    else
    {
        options.UseSqlite(sqliteConnectionString);
    }
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(60);
});

builder.Services.AddSignalR();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IAlertService, AlertService>();
builder.Services.AddScoped<IBarcodeService, BarcodeService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddSingleton<ISettingsService, SettingsService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllersWithViews();

QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

try
{
    if (string.Equals(provider, "MySql", StringComparison.OrdinalIgnoreCase))
    {
        app.Logger.LogInformation("DatabaseProvider: MySql | ConnectionString: DefaultConnection");
    }
    else
    {
        var sqlite = new SqliteConnectionStringBuilder(sqliteConnectionString);
        var resolvedPath = string.IsNullOrWhiteSpace(sqlite.DataSource) ? "" : Path.GetFullPath(sqlite.DataSource);
        app.Logger.LogInformation("DatabaseProvider: Sqlite | DataSource: {DataSource} (resolved: {ResolvedPath}) | CWD: {Cwd} | BaseDir: {BaseDir}",
            sqlite.DataSource,
            resolvedPath,
            Directory.GetCurrentDirectory(),
            AppContext.BaseDirectory);
    }
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Could not log database provider/connection details.");
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();

    try
    {
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Database migrate failed; falling back to EnsureCreated (quick setup).");
        db.Database.EnsureCreated();
    }

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var roleName in Enum.GetNames<UserRole>())
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    var adminEmail = "admin@store.local";
    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin is null)
    {
        admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "System Admin",
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(admin, "Admin@123");
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, UserRole.Admin.ToString());
        }
    }

    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new Category { Name = "Beverages",  Description = "Cold and hot drinks",        IsActive = true },
            new Category { Name = "Snacks",     Description = "Chips, biscuits, and more",  IsActive = true },
            new Category { Name = "Dairy",      Description = "Milk and dairy products",    IsActive = true },
            new Category { Name = "Fruits",     Description = "Fresh fruits",               IsActive = true },
            new Category { Name = "Vegetables", Description = "Fresh vegetables",           IsActive = true }
        );
        await db.SaveChangesAsync();
    }

    if (!db.Suppliers.Any())
    {
        db.Suppliers.AddRange(
            new Supplier { CompanyName = "Local Distributor", ContactPerson = "Manager", Phone = "+8801000000001", Email = "supplier1@store.local", Address = "Dhaka", IsActive = true },
            new Supplier { CompanyName = "Fresh Farms", ContactPerson = "Sales", Phone = "+8801000000002", Email = "supplier2@store.local", Address = "Narayanganj", IsActive = true },
            new Supplier { CompanyName = "Dairy Partners", ContactPerson = "Accounts", Phone = "+8801000000003", Email = "supplier3@store.local", Address = "Gazipur", IsActive = true }
        );
        await db.SaveChangesAsync();
    }

    if (!db.Products.Any())
    {
        var beverages  = db.Categories.First(c => c.Name == "Beverages");
        var snacks     = db.Categories.First(c => c.Name == "Snacks");
        var dairy      = db.Categories.First(c => c.Name == "Dairy");
        var fruits     = db.Categories.First(c => c.Name == "Fruits");
        var vegetables = db.Categories.First(c => c.Name == "Vegetables");

        var supplier = db.Suppliers.FirstOrDefault();

        db.Products.AddRange(
            new Product { Name = "Fresh Whole Milk 1L",      SKU = "DAI-001", CostPrice = 55,  SalePrice = 70,  StockQuantity = 80,  LowStockThreshold = 15, CategoryId = dairy.Id,      SupplierId = supplier?.Id, IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1563636619-e9143da7973b?w=400&q=80" },
            new Product { Name = "Orange Juice 500ml",       SKU = "BEV-001", CostPrice = 40,  SalePrice = 55,  StockQuantity = 60,  LowStockThreshold = 10, CategoryId = beverages.Id,  IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1600271886742-f049cd451bba?w=400&q=80" },
            new Product { Name = "Mineral Water 1.5L",       SKU = "BEV-002", CostPrice = 18,  SalePrice = 25,  StockQuantity = 150, LowStockThreshold = 20, CategoryId = beverages.Id,  IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1548839140-29a749e1cf4d?w=400&q=80" },
            new Product { Name = "Greek Yogurt 200g",        SKU = "DAI-002", CostPrice = 45,  SalePrice = 60,  StockQuantity = 40,  LowStockThreshold = 10, CategoryId = dairy.Id,      IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1488477181946-6428a0291777?w=400&q=80" },
            new Product { Name = "Cheddar Cheese 250g",      SKU = "DAI-003", CostPrice = 120, SalePrice = 150, StockQuantity = 30,  LowStockThreshold = 8,  CategoryId = dairy.Id,      IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1486297678162-eb2a19b0a32d?w=400&q=80" },
            new Product { Name = "Potato Chips 150g",        SKU = "SNK-001", CostPrice = 30,  SalePrice = 45,  StockQuantity = 90,  LowStockThreshold = 15, CategoryId = snacks.Id,     IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1566478989037-eec170784d0b?w=400&q=80" },
            new Product { Name = "Chocolate Biscuits 200g",  SKU = "SNK-002", CostPrice = 35,  SalePrice = 50,  StockQuantity = 70,  LowStockThreshold = 12, CategoryId = snacks.Id,     IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1558961363-fa8fdf82db35?w=400&q=80" },
            new Product { Name = "Mixed Nuts 300g",          SKU = "SNK-003", CostPrice = 180, SalePrice = 220, StockQuantity = 25,  LowStockThreshold = 8,  CategoryId = snacks.Id,     IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1599599810769-bcde5a160d32?w=400&q=80" },
            new Product { Name = "Fresh Bananas 1kg",        SKU = "FRT-001", CostPrice = 40,  SalePrice = 55,  StockQuantity = 50,  LowStockThreshold = 10, CategoryId = fruits.Id,     IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1571771894821-ce9b6c11b08e?w=400&q=80" },
            new Product { Name = "Red Apples 1kg",           SKU = "FRT-002", CostPrice = 80,  SalePrice = 110, StockQuantity = 45,  LowStockThreshold = 10, CategoryId = fruits.Id,     IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1560806887-1e4cd0b6cbd6?w=400&q=80" },
            new Product { Name = "Strawberries 250g",        SKU = "FRT-003", CostPrice = 90,  SalePrice = 120, StockQuantity = 20,  LowStockThreshold = 5,  CategoryId = fruits.Id,     IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1464965911861-746a04b4bca6?w=400&q=80", ExpiryDate = DateTime.UtcNow.AddDays(5) },
            new Product { Name = "Tomatoes 500g",            SKU = "VEG-001", CostPrice = 25,  SalePrice = 35,  StockQuantity = 60,  LowStockThreshold = 12, CategoryId = vegetables.Id, IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1546094096-0df4bcaaa337?w=400&q=80" },
            new Product { Name = "Fresh Spinach 200g",       SKU = "VEG-002", CostPrice = 20,  SalePrice = 30,  StockQuantity = 35,  LowStockThreshold = 8,  CategoryId = vegetables.Id, IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1576045057995-568f588f82fb?w=400&q=80", ExpiryDate = DateTime.UtcNow.AddDays(4) },
            new Product { Name = "Carrots 500g",             SKU = "VEG-003", CostPrice = 22,  SalePrice = 32,  StockQuantity = 55,  LowStockThreshold = 10, CategoryId = vegetables.Id, IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1598170845058-32b9d6a5da37?w=400&q=80" },
            new Product { Name = "Green Tea 25 bags",        SKU = "BEV-003", CostPrice = 60,  SalePrice = 85,  StockQuantity = 8,   LowStockThreshold = 10, CategoryId = beverages.Id,  IsActive = true, ImageUrl = "https://images.unsplash.com/photo-1556679343-c7306c1976bc?w=400&q=80" }
        );
        await db.SaveChangesAsync();
    }

    // Seed some initial alerts so the Alerts table isn't empty on a fresh DB.
    // Real alerts are also generated during POS checkout (low stock) and other operations.
    if (!db.Alerts.Any())
    {
        var now = DateTime.UtcNow;
        var lowStock = db.Products.Where(x => x.StockQuantity <= x.LowStockThreshold).ToList();
        foreach (var p in lowStock)
        {
            db.Alerts.Add(new Alert
            {
                Type = AlertType.LowStock,
                ProductId = p.Id,
                Message = $"Low stock: {p.Name} ({p.StockQuantity} left)",
                CreatedAt = now
            });
        }

        var expiring = db.Products
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value <= now.AddDays(30))
            .ToList();
        foreach (var p in expiring)
        {
            db.Alerts.Add(new Alert
            {
                Type = AlertType.Expiry,
                ProductId = p.Id,
                Message = $"Expiry alert: {p.Name} expiring on {p.ExpiryDate:yyyy-MM-dd}",
                CreatedAt = now
            });
        }

        if (!lowStock.Any() && !expiring.Any())
        {
            db.Alerts.Add(new Alert
            {
                Type = AlertType.SystemAlert,
                Message = "System is ready. No low stock or expiry alerts at the moment.",
                CreatedAt = now
            });
        }

        await db.SaveChangesAsync();
    }

    if (!db.Settings.Any())
    {
        db.Settings.AddRange(
            new Setting { Key = "StoreName", Value = "My Grocery Store" },
            new Setting { Key = "StoreAddress", Value = "123 Main Street" },
            new Setting { Key = "StorePhone", Value = "+8801000000000" },
            new Setting { Key = "TaxRate", Value = "0" },
            new Setting { Key = "CurrencySymbol", Value = "৳" }
        );
    }

    await db.SaveChangesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<StockHub>("/hubs/stock");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();