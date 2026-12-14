using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using মতলব_এন্টারপ্রাইজ.Data;
using মতলব_এন্টারপ্রাইজ.Hubs;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class SaleService(
    ApplicationDbContext db,
    IAlertService alertService,
    IHubContext<StockHub> stockHub) : ISaleService
{
    public async Task<Sale> CheckoutAsync(string cashierId, CheckoutViewModel input, decimal taxRate)
    {
        var ids = input.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = await db.Products.Where(x => ids.Contains(x.Id)).ToDictionaryAsync(x => x.Id);

        foreach (var item in input.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product) || product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product ID {item.ProductId}.");
        }

        var sale = new Sale
        {
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            CashierId = cashierId,
            PaymentMethod = input.PaymentMethod,
            SaleDate = DateTime.UtcNow,
            Status = SaleStatus.Completed
        };

        foreach (var item in input.Items)
        {
            var product = products[item.ProductId];
            var lineTotal = (product.SalePrice * item.Quantity) - item.Discount;
            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Barcode = product.Barcode,
                Quantity = item.Quantity,
                UnitPrice = product.SalePrice,
                Discount = item.Discount,
                TotalPrice = lineTotal
            });
            product.StockQuantity -= item.Quantity;
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.Id,
                Quantity = -item.Quantity,
                MovementType = StockMovementType.Sale,
                ReferenceId = sale.InvoiceNumber,
                CreatedById = cashierId,
                Notes = "POS Checkout"
            });
        }

        sale.SubTotal = sale.Items.Sum(x => x.UnitPrice * x.Quantity);
        sale.DiscountAmount = sale.Items.Sum(x => x.Discount);
        sale.TaxAmount = (sale.SubTotal - sale.DiscountAmount) * taxRate / 100m;
        sale.TotalAmount = sale.SubTotal - sale.DiscountAmount + sale.TaxAmount;
        sale.AmountPaid = input.AmountPaid;
        sale.ChangeAmount = input.AmountPaid - sale.TotalAmount;

        db.Sales.Add(sale);
        await db.SaveChangesAsync();

        var lowStockProducts = products.Values.Where(x => x.StockQuantity <= x.LowStockThreshold).ToList();
        foreach (var product in lowStockProducts)
        {
            var message = $"Low stock: {product.Name} ({product.StockQuantity} left)";
            await alertService.CreateAsync(AlertType.LowStock, message, product.Id);
            await stockHub.Clients.All.SendAsync("LowStockAlert", message);
        }

        return sale;
    }

    public Task<List<Sale>> GetSalesAsync(DateTime? from, DateTime? to, string? cashierId, PaymentMethod? paymentMethod, SaleStatus? status)
    {
        var query = db.Sales.Include(x => x.Cashier).AsQueryable();
        if (from.HasValue) query = query.Where(x => x.SaleDate >= from.Value.Date);
        if (to.HasValue) query = query.Where(x => x.SaleDate <= to.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(cashierId)) query = query.Where(x => x.CashierId == cashierId);
        if (paymentMethod.HasValue) query = query.Where(x => x.PaymentMethod == paymentMethod.Value);
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        return query.OrderByDescending(x => x.SaleDate).ToListAsync();
    }

    public Task<Sale?> GetSaleAsync(int id) =>
        db.Sales.Include(x => x.Cashier).Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id);

    public async Task VoidOrRefundAsync(int id, SaleStatus status)
    {
        var sale = await db.Sales.FindAsync(id);
        if (sale is null) return;
        sale.Status = status;
        await db.SaveChangesAsync();
    }

    public Task<List<Sale>> GetOnlineOrdersAsync(SaleStatus? status)
    {
        var query = db.Sales
            .Include(x => x.Cashier)
            .Include(x => x.Items)
            .Where(x => x.IsOnlineOrder)
            .AsQueryable();
        if (status.HasValue)
            query = query.Where(x => x.Status == status.Value);
        return query.OrderByDescending(x => x.SaleDate).ToListAsync();
    }

    public async Task UpdateOrderStatusAsync(int id, SaleStatus status)
    {
        var sale = await db.Sales.FindAsync(id);
        if (sale is null) return;
        sale.Status = status;
        await db.SaveChangesAsync();
    }
}
