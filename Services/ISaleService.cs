using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;

namespace মতলব_এন্টারপ্রাইজ.Services;

public interface ISaleService
{
    Task<Sale> CheckoutAsync(string cashierId, CheckoutViewModel input, decimal taxRate);
    Task<List<Sale>> GetSalesAsync(DateTime? from, DateTime? to, string? cashierId, PaymentMethod? paymentMethod, SaleStatus? status);
    Task<Sale?> GetSaleAsync(int id);
    Task VoidOrRefundAsync(int id, SaleStatus status);
    Task<List<Sale>> GetOnlineOrdersAsync(SaleStatus? status);
    Task UpdateOrderStatusAsync(int id, SaleStatus status);
}
