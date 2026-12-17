using Egypt_Gems.Data;
using Egypt_Gems.Models;
using Egypt_Gems.ViewModels.Suggestions;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Egypt_Gems.Services;

public enum SuggestionDecisionResult { Processed, NotFound, AlreadyProcessed }

public class PlaceSuggestionService(ApplicationDbContext db)
{
    public async Task FillFormListsAsync(PlaceSuggestionFormViewModel model)
    {
        model.Categories = await db.Categories.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.CategoryId.ToString(), c.CategoryId == model.CategoryId)).ToListAsync();
        model.Governorates = await db.Governorates.AsNoTracking().OrderBy(g => g.Name)
            .Select(g => new SelectListItem(g.Name, g.GovernorateId.ToString(), g.GovernorateId == model.GovernorateId)).ToListAsync();
    }

    public async Task<bool> SubmitAsync(string userId, PlaceSuggestionFormViewModel input)
    {
        if (!await db.Categories.AnyAsync(c => c.CategoryId == input.CategoryId)
            || !await db.Governorates.AnyAsync(g => g.GovernorateId == input.GovernorateId))
            return false;

        db.PlaceSuggestions.Add(new PlaceSuggestion
        {
            UserId = userId,
            Name = input.Name.Trim(),
            Description = input.Description.Trim(),
            CategoryId = input.CategoryId!.Value,
            GovernorateId = input.GovernorateId!.Value,
            City = input.City.Trim(),
            Address = Clean(input.Address),
            EntryPrice = input.EntryPrice,
            LocationUrl = Clean(input.LocationUrl),
            ImageUrl = null
        });
        await db.SaveChangesAsync();
        return true;
    }

    public Task<List<PlaceSuggestionListItemViewModel>> ListForUserAsync(string userId) =>
        db.PlaceSuggestions.AsNoTracking().Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new PlaceSuggestionListItemViewModel
            {
                SuggestionId = s.SuggestionId,
                Name = s.Name,
                City = s.City,
                Category = s.Category.Name,
                Governorate = s.Governorate.Name,
                Status = s.Status,
                CreatedAt = s.CreatedAt,
                AdminNotes = s.Status == SuggestionStatus.Rejected ? s.AdminNotes : null
            }).ToListAsync();

    public Task<List<PlaceSuggestionListItemViewModel>> ListAllAsync() =>
        db.PlaceSuggestions.AsNoTracking().OrderBy(s => s.Status).ThenByDescending(s => s.CreatedAt)
            .Select(s => new PlaceSuggestionListItemViewModel
            {
                SuggestionId = s.SuggestionId,
                Name = s.Name,
                City = s.City,
                Category = s.Category.Name,
                Governorate = s.Governorate.Name,
                Submitter = s.User.FullName,
                Status = s.Status,
                CreatedAt = s.CreatedAt
            }).ToListAsync();

    public Task<PlaceSuggestionDetailsViewModel?> FindAsync(int id) =>
        db.PlaceSuggestions.AsNoTracking().Where(s => s.SuggestionId == id)
            .Select(s => new PlaceSuggestionDetailsViewModel
            {
                SuggestionId = s.SuggestionId,
                Name = s.Name,
                Description = s.Description,
                City = s.City,
                Address = s.Address,
                EntryPrice = s.EntryPrice,
                LocationUrl = s.LocationUrl,
                Category = s.Category.Name,
                Governorate = s.Governorate.Name,
                Submitter = s.User.FullName,
                Status = s.Status,
                CreatedAt = s.CreatedAt,
                AdminNotes = s.AdminNotes,
                Reviewer = s.ReviewedByAdmin == null ? null : s.ReviewedByAdmin.FullName,
                ReviewedAt = s.ReviewedAt
            }).FirstOrDefaultAsync();

    public async Task<SuggestionDecisionResult> ApproveAsync(int id, string adminId, string? adminNotes)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var suggestion = await db.PlaceSuggestions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.SuggestionId == id);
        if (suggestion is null) return SuggestionDecisionResult.NotFound;
        if (suggestion.Status != SuggestionStatus.Pending) return SuggestionDecisionResult.AlreadyProcessed;

        var reviewedAt = DateTime.UtcNow;
        var claimed = await db.PlaceSuggestions.Where(s => s.SuggestionId == id && s.Status == SuggestionStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.Status, SuggestionStatus.Approved)
                .SetProperty(s => s.ReviewedByAdminId, adminId)
                .SetProperty(s => s.ReviewedAt, reviewedAt)
                .SetProperty(s => s.AdminNotes, Clean(adminNotes)));
        if (claimed == 0)
        {
            await transaction.RollbackAsync();
            return SuggestionDecisionResult.AlreadyProcessed;
        }

        db.Places.Add(new Place
        {
            Name = suggestion.Name,
            Description = suggestion.Description,
            CategoryId = suggestion.CategoryId,
            GovernorateId = suggestion.GovernorateId,
            City = suggestion.City,
            Address = suggestion.Address,
            EntryPrice = suggestion.EntryPrice,
            LocationUrl = suggestion.LocationUrl,
            ImageUrl = null,
            IsActive = true
        });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return SuggestionDecisionResult.Processed;
    }

    public async Task<SuggestionDecisionResult> RejectAsync(int id, string adminId, string? adminNotes)
    {
        var reviewedAt = DateTime.UtcNow;
        var changed = await db.PlaceSuggestions.Where(s => s.SuggestionId == id && s.Status == SuggestionStatus.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.Status, SuggestionStatus.Rejected)
                .SetProperty(s => s.ReviewedByAdminId, adminId)
                .SetProperty(s => s.ReviewedAt, reviewedAt)
                .SetProperty(s => s.AdminNotes, Clean(adminNotes)));
        if (changed > 0) return SuggestionDecisionResult.Processed;
        return await db.PlaceSuggestions.AnyAsync(s => s.SuggestionId == id)
            ? SuggestionDecisionResult.AlreadyProcessed
            : SuggestionDecisionResult.NotFound;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
