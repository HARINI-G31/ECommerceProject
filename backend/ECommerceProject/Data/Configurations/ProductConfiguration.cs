using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(product => product.ProductId);

        builder.Property(product => product.ProductCode).HasMaxLength(50).IsRequired();
        builder.Property(product => product.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(product => product.SKU).HasMaxLength(100).IsRequired();
        builder.Property(product => product.Description).HasMaxLength(2000).IsRequired();
        builder.Property(product => product.Price).HasPrecision(18, 2).IsRequired();
        builder.Property(product => product.CreatedAt).IsRequired();

        builder.HasIndex(product => product.ProductCode).IsUnique();
        builder.HasIndex(product => product.SKU).IsUnique();
        builder.HasIndex(product => product.CategoryId);
        builder.ToTable(table => table.HasCheckConstraint("CK_Product_Price_Positive", "[Price] > 0"));

        builder.HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
