using Egypt_Gems.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin")]
public class DashboardController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Admin/Dashboard.cshtml");
}
