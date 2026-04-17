using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCart.Domain.Entities;

namespace SmartCart.Persistence.Configurations;

public class CartTransactionConfiguration : IEntityTypeConfiguration<CartTransaction>
{
    public void Configure(EntityTypeBuilder<CartTransaction> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BorrowMethod)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("scan");

        builder.Property(x => x.ReturnMethod)
            .HasMaxLength(50);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.StoreId, x.Status });
        builder.HasIndex(x => new { x.CartId, x.Status });
        builder.HasIndex(x => new { x.UserId, x.Status });
        builder.HasIndex(x => x.BorrowedAt);
        builder.HasIndex(x => x.ReturnedAt);

        builder.HasOne(x => x.Store)
            .WithMany(s => s.Transactions)
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Cart)
            .WithMany(c => c.Transactions)
            .HasForeignKey(x => x.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(u => u.Transactions)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.ReturnTokens)
            .WithOne(rt => rt.Transaction)
            .HasForeignKey(rt => rt.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
