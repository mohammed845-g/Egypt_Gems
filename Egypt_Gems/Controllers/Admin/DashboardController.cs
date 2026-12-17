using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin")]
public class DashboardController(AdminDashboardService dashboard) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index() => View("~/Views/Admin/Dashboard.cshtml", await dashboard.GetSummaryAsync());
}
