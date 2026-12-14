using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using মতলব_এন্টারপ্রাইজ.Services;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

[Authorize(Roles = "Admin")]
public class SettingsController(ISettingsService settingsService) : Controller
{
    public async Task<IActionResult> Index() => View(await settingsService.GetAllAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string storeName, string storeAddress, string storePhone, string taxRate, string currencySymbol)
    {
        await settingsService.SetAsync("StoreName", storeName);
        await settingsService.SetAsync("StoreAddress", storeAddress);
        await settingsService.SetAsync("StorePhone", storePhone);
        await settingsService.SetAsync("TaxRate", taxRate);
        await settingsService.SetAsync("CurrencySymbol", currencySymbol);
        TempData["Toast"] = "Settings updated.";
        return RedirectToAction(nameof(Index));
    }
}
