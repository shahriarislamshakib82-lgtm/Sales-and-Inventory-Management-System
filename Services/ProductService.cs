using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class ProductService(ApplicationDbContext db, IWebHostEnvironment env, IBarcodeService barcodeService) : IProductService
{
    public async Task<ProductListViewModel> GetPagedAsync(string? search, int? categoryId, int? supplierId, int page = 1, int pageSize = 20)
    {
        var query = db.Products.Include(x => x.Category).Include(x => x.Supplier).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search) || x.SKU.Contains(search) || x.Barcode.Contains(search));
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId);
        if (supplierId.HasValue) query = query.Where(x => x.SupplierId == supplierId);

        var total = await query.CountAsync();
        var products = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new ProductListViewModel
        {
            Products = products,
            Page = page,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize),
            Search = search ?? "",
            CategoryId = categoryId,
            SupplierId = supplierId
        };
    }

    public Task<Product?> GetByIdAsync(int id) =>
        db.Products.Include(x => x.Category).Include(x => x.Supplier).FirstOrDefaultAsync(x => x.Id == id);

    public async Task CreateAsync(Product product, IFormFile? image)
    {
        product.Barcode = barcodeService.EnsureBarcode(product.Barcode);
        product.ImageUrl = await SaveImageAsync(image);
        product.CreatedAt = DateTime.UtcNow;
        product.UpdatedAt = DateTime.UtcNow;
        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product, IFormFile? image)
    {
        var existing = await db.Products.FirstAsync(x => x.Id == product.Id);
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.SKU = product.SKU;
        existing.Barcode = barcodeService.EnsureBarcode(product.Barcode);
        existing.CategoryId = product.CategoryId;
        existing.SupplierId = product.SupplierId;
        existing.CostPrice = product.CostPrice;
        existing.SalePrice = product.SalePrice;
        existing.StockQuantity = product.StockQuantity;
        existing.LowStockThreshold = product.LowStockThreshold;
        existing.ExpiryDate = product.ExpiryDate;
        existing.IsActive = product.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        var imagePath = await SaveImageAsync(image);
        if (!string.IsNullOrWhiteSpace(imagePath))
            existing.ImageUrl = imagePath;

        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return;
        db.Products.Remove(p);
        await db.SaveChangesAsync();
    }

    public async Task AdjustStockAsync(int productId, int quantity, string note, string userId)
    {
        var p = await db.Products.FirstAsync(x => x.Id == productId);
        p.StockQuantity += quantity;
        p.UpdatedAt = DateTime.UtcNow;
        db.StockMovements.Add(new StockMovement
        {
            ProductId = productId,
            Quantity = quantity,
            MovementType = StockMovementType.Adjustment,
            ReferenceId = $"ADJ-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Notes = note,
            CreatedById = userId
        });
        await db.SaveChangesAsync();
    }

    private async Task<string?> SaveImageAsync(IFormFile? image)
    {
        if (image is null || image.Length == 0) return null;
        var uploads = Path.Combine(env.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploads);
        var ext = Path.GetExtension(image.FileName);
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(uploads, fileName);
        await using var stream = File.Create(path);
        await image.CopyToAsync(stream);
        return $"/uploads/products/{fileName}";
    }
}
