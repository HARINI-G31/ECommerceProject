using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerceProject.Data.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(address => address.AddressId);

        builder.Property(address => address.UserId).HasMaxLength(450).IsRequired();
        builder.Property(address => address.FullName).HasMaxLength(200).IsRequired();
        builder.Property(address => address.PhoneNumber).HasMaxLength(30).IsRequired();
        builder.Property(address => address.AddressLine1).HasMaxLength(250).IsRequired();
        builder.Property(address => address.AddressLine2).HasMaxLength(250);
        builder.Property(address => address.City).HasMaxLength(100).IsRequired();
        builder.Property(address => address.State).HasMaxLength(100).IsRequired();
        builder.Property(address => address.PostalCode).HasMaxLength(20).IsRequired();
        builder.Property(address => address.Country).HasMaxLength(100).IsRequired();

        builder.HasIndex(address => address.UserId);

        builder.HasOne(address => address.User)
            .WithMany()
            .HasForeignKey(address => address.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
