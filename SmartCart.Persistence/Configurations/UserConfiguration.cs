using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCart.Domain.Entities;

namespace SmartCart.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.PhoneNumberNormalized)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(x => new { x.StoreId, x.PhoneNumberNormalized })
            .IsUnique()
            .HasName("IX_User_StoreId_PhoneNumberNormalized");

        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.Store)
            .WithMany(s => s.Users)
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Sessions)
            .WithOne(us => us.User)
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Transactions)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.ReturnTokens)
            .WithOne(rt => rt.User)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.OtpRequests)
            .WithOne(or => or.User)
            .HasForeignKey(or => or.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
