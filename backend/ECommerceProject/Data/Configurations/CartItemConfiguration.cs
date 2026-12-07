using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.HasKey(item => item.CartItemId);

        builder.Property(item => item.AddedAt).IsRequired();
        builder.HasIndex(item => new { item.CartId, item.ProductId }).IsUnique();
        builder.HasIndex(item => item.ProductId);
        builder.ToTable(table => table.HasCheckConstraint("CK_CartItem_Quantity_Positive", "[Quantity] > 0"));

        builder.HasOne(item => item.Cart)
            .WithMany(cart => cart.CartItems)
            .HasForeignKey(item => item.CartId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(item => item.Product)
            .WithMany(product => product.CartItems)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
