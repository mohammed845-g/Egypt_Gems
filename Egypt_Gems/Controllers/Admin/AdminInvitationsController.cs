using System.Security.Claims;
using Egypt_Gems.Models;
using Egypt_Gems.Services;
using Egypt_Gems.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Egypt_Gems.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Invitations")]
[Route("AdminInvitations")]
public class AdminInvitationsController(AdminInvitationService invitations) : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View(new AdminInvitationViewModel());

    [HttpPost("Generate")]
    public async Task<IActionResult> Generate(AdminInvitationViewModel model)
    {
        if (!ModelState.IsValid) return View("Index", model);
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (adminId is null) return Challenge();

        var created = await invitations.CreateAsync(adminId, TimeSpan.FromHours(model.ValidForHours));
        model.GeneratedCode = created.Code;
        model.ExpiresAtUtc = created.ExpiresAtUtc;
        return View("Index", model);
    }
}
