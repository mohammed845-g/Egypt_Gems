using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Egypt_Gems.Controllers;

public class HomeController(PublicPlaceService places) : Controller
{
    public async Task<IActionResult> Index() => View(await places.FeaturedAsync());

    public IActionResult About() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
