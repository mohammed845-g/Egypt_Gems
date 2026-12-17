using System.Security.Cryptography;
using System.Text;
using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public class AdminInvitationService(ApplicationDbContext db)
{
    public async Task<(string Code, DateTime ExpiresAtUtc)> CreateAsync(string adminId, TimeSpan lifetime)
    {
        var code = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        var invitation = new AdminInvitation
        {
            CodeHash = Hash(code),
            CreatedByAdminId = adminId,
            ExpiresAtUtc = DateTime.UtcNow.Add(lifetime)
        };

        db.AdminInvitations.Add(invitation);
        await db.SaveChangesAsync();
        return (code, invitation.ExpiresAtUtc);
    }

    public async Task<bool> RedeemAsync(string code)
    {
        var hash = Hash(code.Trim());
        var invitation = await db.AdminInvitations.SingleOrDefaultAsync(item => item.CodeHash == hash);
        if (invitation is null || invitation.RedeemedAtUtc is not null || invitation.ExpiresAtUtc <= DateTime.UtcNow)
        {
            return false;
        }

        invitation.RedeemedAtUtc = DateTime.UtcNow;
        try
        {
            await db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    private static string Hash(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
