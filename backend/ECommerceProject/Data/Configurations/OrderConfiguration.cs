using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(order => order.OrderId);

        builder.Property(order => order.OrderNumber).HasMaxLength(50).IsRequired();
        builder.Property(order => order.UserId).HasMaxLength(450).IsRequired();
        builder.Property(order => order.OrderDate).IsRequired();
        builder.Property(order => order.SubTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(order => order.ShippingCharge).HasPrecision(18, 2).IsRequired();
        builder.Property(order => order.DiscountAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(order => order.TotalAmount).HasPrecision(18, 2).IsRequired();
        builder.Property(order => order.ShippingFullName).HasMaxLength(200).IsRequired();
        builder.Property(order => order.ShippingPhone).HasMaxLength(30).IsRequired();
        builder.Property(order => order.ShippingAddressLine1).HasMaxLength(250).IsRequired();
        builder.Property(order => order.ShippingAddressLine2).HasMaxLength(250);
        builder.Property(order => order.ShippingCity).HasMaxLength(100).IsRequired();
        builder.Property(order => order.ShippingState).HasMaxLength(100).IsRequired();
        builder.Property(order => order.ShippingPostalCode).HasMaxLength(20).IsRequired();
        builder.Property(order => order.ShippingCountry).HasMaxLength(100).IsRequired();

        builder.HasIndex(order => order.OrderNumber).IsUnique();
        builder.HasIndex(order => order.UserId);
        builder.HasIndex(order => order.OrderDate);

        builder.HasOne(order => order.User)
            .WithMany()
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
