using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCart.Domain.Entities;
using SmartCart.Domain.Enums;

namespace SmartCart.Persistence.Configurations;

public class ReturnTokenConfiguration : IEntityTypeConfiguration<ReturnToken>
{
    public void Configure(EntityTypeBuilder<ReturnToken> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TokenHash)
            .IsRequired();

        builder.Property(x => x.Jti)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .HasDefaultValue(ReturnTokenStatus.Active);

        builder.HasIndex(x => new { x.Jti, x.Status }).IsUnique();
        builder.HasIndex(x => x.ExpiresAt);
        builder.HasIndex(x => x.Status);

        builder.HasOne(x => x.Transaction)
            .WithMany(t => t.ReturnTokens)
            .HasForeignKey(x => x.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(u => u.ReturnTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
