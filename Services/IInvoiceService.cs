namespace মতলব_এন্টারপ্রাইজ.Services;

public interface IInvoiceService
{
    Task<byte[]> GenerateInvoicePdfAsync(int saleId);
}
