namespace মতলব_এন্টারপ্রাইজ.Services;

public interface IBarcodeService
{
    string EnsureBarcode(string? existing);
    string GeneratePngBase64(string barcode);
}
