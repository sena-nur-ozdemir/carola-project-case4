using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Carola.WebUI.Areas.Admin.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Carola.WebUI.Areas.Admin.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Area("Admin")]
public sealed class AccountController : Controller
{
    private readonly IConfiguration _configuration;
    public AccountController(IConfiguration configuration) => _configuration = configuration;

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        return View(new AdminLoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("admin-login")]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var name = _configuration["AdminAuth:Username"];
        var password = _configuration["AdminAuth:Password"];
        bool configured = !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(password) && password.Length >= 12;
        bool nameOk = Equal(model.Username, name ?? "");
        bool passwordOk = Equal(model.Password, password ?? "");
        if (!configured || !nameOk || !passwordOk)
        {
            ModelState.AddModelError("", "Giriş başarısız. Yönetici bilgilerinizi kontrol edin.");
            model.Password = "";
            ModelState.Remove(nameof(model.Password));
            return View(model);
        }
        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, name!), new Claim(ClaimTypes.Role, "Admin") },
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = false });
        if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl!);
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private static bool Equal(string a, string b) => CryptographicOperations.FixedTimeEquals(
        SHA256.HashData(Encoding.UTF8.GetBytes(a)), SHA256.HashData(Encoding.UTF8.GetBytes(b)));
}
