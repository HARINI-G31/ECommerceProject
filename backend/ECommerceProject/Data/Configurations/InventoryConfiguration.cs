using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.HasKey(inventory => inventory.InventoryId);

        builder.Property(inventory => inventory.UpdatedAt).IsRequired();
        builder.Property(inventory => inventory.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasIndex(inventory => inventory.ProductId).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint("CK_Inventory_QuantityAvailable_NonNegative", "[QuantityAvailable] >= 0"));

        builder.HasOne(inventory => inventory.Product)
            .WithOne(product => product.Inventory)
            .HasForeignKey<Inventory>(inventory => inventory.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
