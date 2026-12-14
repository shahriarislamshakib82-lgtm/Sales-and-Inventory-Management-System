using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;

namespace মতলব_এন্টারপ্রাইজ.Services;

public interface IProductService
{
    Task<ProductListViewModel> GetPagedAsync(string? search, int? categoryId, int? supplierId, int page = 1, int pageSize = 20);
    Task<Product?> GetByIdAsync(int id);
    Task CreateAsync(Product product, IFormFile? image);
    Task UpdateAsync(Product product, IFormFile? image);
    Task DeleteAsync(int id);
    Task AdjustStockAsync(int productId, int quantity, string note, string userId);
}
