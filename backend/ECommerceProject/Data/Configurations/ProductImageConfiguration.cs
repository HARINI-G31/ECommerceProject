using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.HasKey(image => image.ProductImageId);

        builder.Property(image => image.ImageUrl).HasMaxLength(2048).IsRequired();
        builder.HasIndex(image => image.ProductId);

        builder.HasOne(image => image.Product)
            .WithMany(product => product.ProductImages)
            .HasForeignKey(image => image.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
