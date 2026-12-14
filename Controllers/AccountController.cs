using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using মতলব_এন্টারপ্রাইজ.Models;
using মতলব_এন্টারপ্রাইজ.Models.Enums;
using মতলব_এন্টারপ্রাইজ.Models.ViewModels;

namespace মতলব_এন্টারপ্রাইজ.Controllers;

public class AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager) : Controller
{
    [AllowAnonymous]
    public IActionResult Login() => View(new LoginViewModel());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = await userManager.FindByEmailAsync(vm.Email);
        if (user is null || !user.IsActive)
        {
            ModelState.AddModelError("", "Invalid email or password.");
            return View(vm);
        }

        // Try Identity's built-in password check first (handles both Identity and BCrypt hashes)
        var result = await signInManager.PasswordSignInAsync(user, vm.Password, vm.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            // Fallback: BCrypt hash stored directly (legacy Register path)
            if (!VerifyPassword(vm.Password, user.PasswordHash, user))
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(vm);
            }
            await signInManager.SignInAsync(user, vm.RememberMe);
        }

        HttpContext.Session.SetString(SessionKeys.UserId, user.Id);
        HttpContext.Session.SetString(SessionKeys.UserRole, user.Role.ToString());
        HttpContext.Session.SetString(SessionKeys.UserName, user.FullName);

        if (user.Role == UserRole.Customer)
            return RedirectToAction("Shop", "Home");

        return RedirectToAction("Index", "Dashboard");
    }

    private static bool VerifyPassword(string password, string? passwordHash, ApplicationUser user)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        try
        {
            if (passwordHash.StartsWith("$2", StringComparison.Ordinal))
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }

        var passwordHasher = new PasswordHasher<ApplicationUser>();
        return passwordHasher.VerifyHashedPassword(user, passwordHash, password) != PasswordVerificationResult.Failed;
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Register() => View(new RegisterUserViewModel());

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterUserViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var user = new ApplicationUser
        {
            UserName = vm.Email,
            Email = vm.Email,
            FullName = vm.FullName,
            Role = vm.Role,
            IsActive = true,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(vm.Password),
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(vm);
        }
        await userManager.AddToRoleAsync(user, vm.Role.ToString());
        return RedirectToAction(nameof(Users));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Users() => View(userManager.Users.OrderBy(x => x.FullName).ToList());

    [Authorize(Roles = "Admin"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is not null)
        {
            user.IsActive = !user.IsActive;
            await userManager.UpdateAsync(user);
        }
        return RedirectToAction(nameof(Users));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();
}
