using Egypt_Gems.Models;
using Egypt_Gems.Data;
using Egypt_Gems.Services;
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
    ApplicationDbContext db,
    AdminInvitationService invitations) : Controller
{
    [HttpGet]
    public IActionResult Register()
    {
        ViewBag.AdminRegistrationEnabled = true;
        return View(new RegisterViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        ViewBag.AdminRegistrationEnabled = true;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var role = model.AccountType == "Admin" ? Roles.Admin : Roles.User;
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (role == Roles.Admin &&
            (string.IsNullOrWhiteSpace(model.AdminRegistrationCode) ||
             !await invitations.RedeemAsync(model.AdminRegistrationCode)))
        {
            ModelState.AddModelError(nameof(model.AdminRegistrationCode),
                "This invitation code is invalid, expired, or already used.");
            await transaction.RollbackAsync();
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
        }

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await transaction.CommitAsync();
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
