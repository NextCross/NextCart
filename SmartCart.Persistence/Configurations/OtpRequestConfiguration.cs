using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Persistence.Configurations;

public class OtpRequestConfiguration : IEntityTypeConfiguration<OtpRequest>
{
    public void Configure(EntityTypeBuilder<OtpRequest> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumberNormalized)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.CodeHash)
            .IsRequired();

        builder.Property(x => x.Purpose)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("login");

        builder.Property(x => x.Status)
            .HasDefaultValue(OtpStatus.Pending);

        builder.HasIndex(x => new { x.PhoneNumberNormalized, x.Status });
        builder.HasIndex(x => x.ExpiresAt);

        builder.HasOne(x => x.User)
            .WithMany(u => u.OtpRequests)
            .HasForeignKey(x => x.UserId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
