using Egypt_Gems.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Egypt_Gems.Data.Configurations;

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.City).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Address).HasMaxLength(300);
        builder.Property(p => p.EntryPrice).HasPrecision(10, 2);
        builder.Property(p => p.OpeningHours).HasMaxLength(200);
        builder.Property(p => p.LocationUrl).HasMaxLength(500);
        builder.Property(p => p.ImageUrl).HasMaxLength(500);
        builder.Property(p => p.IsActive).HasDefaultValue(true);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Places_EntryPrice", "[EntryPrice] >= 0"));

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Places)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Governorate)
            .WithMany(g => g.Places)
            .HasForeignKey(p => p.GovernorateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
