using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Egypt_Gems.Controllers;

public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IConfiguration configuration) : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        ViewBag.AdminRegistrationEnabled = !string.IsNullOrWhiteSpace(configuration["Admin:RegistrationCode"]);
        return View(new RegisterViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        ViewBag.AdminRegistrationEnabled = !string.IsNullOrWhiteSpace(configuration["Admin:RegistrationCode"]);
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var role = model.AccountType == "Admin" ? Roles.Admin : Roles.User;
        if (role == Roles.Admin && !HasValidAdminRegistrationCode(model.AdminRegistrationCode))
        {
            ModelState.AddModelError(nameof(model.AdminRegistrationCode),
                "Admin registration is unavailable or the invitation code is incorrect.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName.Trim()
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            result = await userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                await userManager.DeleteAsync(user);
            }
        }

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByEmailAsync(model.Email);
        var result = user is null
            ? Microsoft.AspNetCore.Identity.SignInResult.Failed
            : await signInManager.CheckPasswordSignInAsync(user, model.Password, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            var role = model.AccountType == "Admin" ? Roles.Admin : Roles.User;
            if (!await userManager.IsInRoleAsync(user!, role))
            {
                ModelState.AddModelError(string.Empty, $"This account is not registered as a {model.AccountType.ToLowerInvariant()}.");
                return View(model);
            }

            await signInManager.SignInAsync(user!, model.RememberMe);
            return Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, result.IsLockedOut
            ? "Too many failed attempts. Try again later."
            : "Invalid email or password.");
        return View(model);
    }

    private bool HasValidAdminRegistrationCode(string? providedCode)
    {
        var configuredCode = configuration["Admin:RegistrationCode"];
        if (string.IsNullOrWhiteSpace(configuredCode) || string.IsNullOrEmpty(providedCode))
        {
            return false;
        }

        var expectedBytes = Encoding.UTF8.GetBytes(configuredCode);
        var providedBytes = Encoding.UTF8.GetBytes(providedCode);
        return expectedBytes.Length == providedBytes.Length &&
               CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
