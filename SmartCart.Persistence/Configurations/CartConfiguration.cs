using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartCart.Domain.Entities;

namespace SmartCart.Persistence.Configurations;

public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.CartCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Label)
            .HasMaxLength(200);

        builder.HasIndex(x => x.CartCode)
            .IsUnique();

        builder.HasIndex(x => new { x.StoreId, x.Status });

        builder.HasOne(x => x.Store)
            .WithMany(s => s.Carts)
            .HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Transactions)
            .WithOne(t => t.Cart)
            .HasForeignKey(t => t.CartId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
