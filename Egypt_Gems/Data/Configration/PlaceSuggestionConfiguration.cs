using Egypt_Gems.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Egypt_Gems.Data.Configurations;

public class PlaceSuggestionConfiguration : IEntityTypeConfiguration<PlaceSuggestion>
{
    public void Configure(EntityTypeBuilder<PlaceSuggestion> builder)
    {
        builder.HasKey(s => s.SuggestionId);

        builder.Property(s => s.Name).IsRequired().HasMaxLength(150);
        builder.Property(s => s.Description).IsRequired().HasMaxLength(2000);
        builder.Property(s => s.City).IsRequired().HasMaxLength(100);
        builder.Property(s => s.Address).HasMaxLength(300);
        builder.Property(s => s.EntryPrice).HasPrecision(10, 2);
        builder.Property(s => s.LocationUrl).HasMaxLength(500);
        builder.Property(s => s.ImageUrl).HasMaxLength(500);
        builder.Property(s => s.AdminNotes).HasMaxLength(500);

        // Stored as text ("Pending", "Approved", "Rejected").
        builder.Property(s => s.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(SuggestionStatus.Pending);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_PlaceSuggestions_EntryPrice", "[EntryPrice] >= 0");
            t.HasCheckConstraint(
                "CK_PlaceSuggestions_Status",
                "[Status] IN (N'Pending', N'Approved', N'Rejected')");
        });

        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.ReviewedByAdmin)
            .WithMany()
            .HasForeignKey(s => s.ReviewedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Category)
            .WithMany()
            .HasForeignKey(s => s.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Governorate)
            .WithMany()
            .HasForeignKey(s => s.GovernorateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
