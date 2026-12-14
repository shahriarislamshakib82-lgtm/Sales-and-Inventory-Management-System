using System.Text;

namespace মতলব_এন্টারপ্রাইজ.Services;

public class BarcodeService : IBarcodeService
{
    public string EnsureBarcode(string? existing)
    {
        if (!string.IsNullOrWhiteSpace(existing))
        {
            return existing.Trim();
        }

        var random = Random.Shared.Next(100000000, 999999999).ToString();
        var base12 = $"200{DateTime.UtcNow:ddMM}{random[..5]}";
        var check = CalculateEan13CheckDigit(base12);
        return $"{base12}{check}";
    }

    public string GeneratePngBase64(string barcode)
    {
        var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="320" height="100">
              <rect width="100%" height="100%" fill="white"/>
              <text x="10" y="55" font-size="24" font-family="monospace" fill="black">{barcode}</text>
            </svg>
            """;
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));
    }

    private static int CalculateEan13CheckDigit(string base12)
    {
        var sum = 0;
        for (var i = 0; i < base12.Length; i++)
        {
            var digit = base12[i] - '0';
            sum += i % 2 == 0 ? digit : digit * 3;
        }
        return (10 - (sum % 10)) % 10;
    }
}
