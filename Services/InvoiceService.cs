using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using মতলব_এন্টারপ্রাইজ.Data;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class InvoiceService(ApplicationDbContext db, ISettingsService settingsService) : IInvoiceService
{
    public async Task<byte[]> GenerateInvoicePdfAsync(int saleId)
    {
        var sale = await db.Sales.Include(x => x.Items).Include(x => x.Cashier).FirstAsync(x => x.Id == saleId);
        var storeName = await settingsService.GetAsync("StoreName", "My Grocery Store");
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(20);
                page.Header().Text(storeName).FontSize(18).Bold();
                page.Content().Column(col =>
                {
                    col.Item().Text($"Invoice: {sale.InvoiceNumber}");
                    col.Item().Text($"Date: {sale.SaleDate:yyyy-MM-dd HH:mm}");
                    col.Item().Text($"Cashier: {sale.Cashier?.FullName}");
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(3);
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });
                        t.Header(h =>
                        {
                            h.Cell().Text("Item").Bold();
                            h.Cell().Text("Qty").Bold();
                            h.Cell().Text("Total").Bold();
                        });
                        foreach (var item in sale.Items)
                        {
                            t.Cell().Text(item.ProductName);
                            t.Cell().Text(item.Quantity.ToString());
                            t.Cell().Text(item.TotalPrice.ToString("0.00"));
                        }
                    });
                    col.Item().Text($"Grand Total: {sale.TotalAmount:0.00}").Bold();
                });
            });
        }).GeneratePdf();
    }
}
