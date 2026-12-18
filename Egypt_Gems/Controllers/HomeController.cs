using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Diagnostics;

namespace Egypt_Gems.Controllers;

public class HomeController(PublicPlaceService places, UserManager<ApplicationUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(Roles.Admin))
        {
            var admin = await users.GetUserAsync(User);
            return View("AdminHome", admin?.FullName ?? User.Identity?.Name ?? "Admin");
        }

        return View(await places.FeaturedAsync());
    }

    public IActionResult About() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
