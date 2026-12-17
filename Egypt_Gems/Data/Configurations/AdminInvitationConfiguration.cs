using Egypt_Gems.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Egypt_Gems.Data.Configurations;

public class AdminInvitationConfiguration : IEntityTypeConfiguration<AdminInvitation>
{
    public void Configure(EntityTypeBuilder<AdminInvitation> builder)
    {
        builder.HasKey(invitation => invitation.AdminInvitationId);
        builder.Property(invitation => invitation.CodeHash).IsRequired().HasMaxLength(64);
        builder.HasIndex(invitation => invitation.CodeHash).IsUnique();
        builder.Property(invitation => invitation.RedeemedAtUtc).IsConcurrencyToken();
        builder.HasOne(invitation => invitation.CreatedByAdmin)
            .WithMany()
            .HasForeignKey(invitation => invitation.CreatedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
