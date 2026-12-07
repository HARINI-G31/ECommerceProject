using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(category => category.CategoryId);

        builder.Property(category => category.CategoryName).HasMaxLength(150).IsRequired();
        builder.Property(category => category.Description).HasMaxLength(1000).IsRequired();
        builder.Property(category => category.CreatedAt).IsRequired();

        builder.HasIndex(category => category.CategoryName).IsUnique();
    }
}
