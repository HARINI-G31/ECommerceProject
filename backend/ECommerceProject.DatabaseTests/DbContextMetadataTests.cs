using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ECommerceProject.DatabaseTests;

public sealed class DbContextMetadataTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task SQLiteDatabase_ContainsIdentityAndECommerceTables()
    {
        var tableNames = await Context.Database.SqlQueryRaw<string>(
                "SELECT name AS Value FROM sqlite_master WHERE type = 'table'")
            .ToListAsync();

        var expectedTables = new[]
        {
            "AspNetRoles", "AspNetRoleClaims", "AspNetUserClaims", "AspNetUserLogins",
            "AspNetUserRoles", "AspNetUserTokens", "AspNetUsers", "Addresses", "Categories",
            "Products", "ProductImages", "Inventories", "Carts", "CartItems", "Orders", "OrderItems"
        };

        Assert.All(expectedTables, table => Assert.Contains(table, tableNames));
    }

    [Fact]
    public void ContextModel_ContainsExpectedEntitiesAndKeys()
    {
        var entityTypes = Context.Model.GetEntityTypes();

        Assert.Contains(entityTypes, type => type.ClrType == typeof(ApplicationUser));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(Address));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(Category));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(Product));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(ProductImage));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(Inventory));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(Cart));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(CartItem));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(Order));
        Assert.Contains(entityTypes, type => type.ClrType == typeof(OrderItem));

        Assert.Equal(nameof(Address.AddressId), Context.Model.FindEntityType(typeof(Address))!.FindPrimaryKey()!.Properties.Single().Name);
        Assert.Equal(nameof(Product.ProductId), Context.Model.FindEntityType(typeof(Product))!.FindPrimaryKey()!.Properties.Single().Name);
        Assert.Equal(nameof(Order.OrderId), Context.Model.FindEntityType(typeof(Order))!.FindPrimaryKey()!.Properties.Single().Name);
    }

    [Fact]
    public void ContextModel_ContainsExpectedRelationships()
    {
        AssertRelationship<Address>(nameof(Address.UserId), typeof(ApplicationUser), DeleteBehavior.Cascade);
        AssertRelationship<Cart>(nameof(Cart.UserId), typeof(ApplicationUser), DeleteBehavior.Cascade);
        AssertRelationship<Order>(nameof(Order.UserId), typeof(ApplicationUser), DeleteBehavior.Restrict);
        AssertRelationship<Product>(nameof(Product.CategoryId), typeof(Category), DeleteBehavior.Restrict);
        AssertRelationship<ProductImage>(nameof(ProductImage.ProductId), typeof(Product), DeleteBehavior.Cascade);
        AssertRelationship<Inventory>(nameof(Inventory.ProductId), typeof(Product), DeleteBehavior.Cascade);
        AssertRelationship<CartItem>(nameof(CartItem.CartId), typeof(Cart), DeleteBehavior.Cascade);
        AssertRelationship<CartItem>(nameof(CartItem.ProductId), typeof(Product), DeleteBehavior.Cascade);
        AssertRelationship<OrderItem>(nameof(OrderItem.OrderId), typeof(Order), DeleteBehavior.Restrict);
        AssertRelationship<OrderItem>(nameof(OrderItem.ProductId), typeof(Product), DeleteBehavior.Restrict);
    }

    [Fact]
    public void ContextModel_ContainsExpectedIndexesAndPropertyMetadata()
    {
        var product = Context.Model.FindEntityType(typeof(Product))!;
        var order = Context.Model.FindEntityType(typeof(Order))!;
        var inventory = Context.Model.FindEntityType(typeof(Inventory))!;
        var cartItem = Context.Model.FindEntityType(typeof(CartItem))!;

        Assert.True(product.GetIndexes().Single(index => index.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(Product.ProductCode) })).IsUnique);
        Assert.True(product.GetIndexes().Single(index => index.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(Product.SKU) })).IsUnique);
        Assert.True(order.GetIndexes().Single(index => index.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(Order.OrderNumber) })).IsUnique);
        Assert.True(inventory.GetIndexes().Single(index => index.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(Inventory.ProductId) })).IsUnique);
        Assert.True(cartItem.GetIndexes().Single(index => index.Properties.Select(property => property.Name).SequenceEqual(new[] { nameof(CartItem.CartId), nameof(CartItem.ProductId) })).IsUnique);

        AssertPrecision(product, nameof(Product.Price));
        AssertPrecision(order, nameof(Order.SubTotal));
        AssertPrecision(order, nameof(Order.ShippingCharge));
        AssertPrecision(order, nameof(Order.DiscountAmount));
        AssertPrecision(order, nameof(Order.TotalAmount));
        AssertPrecision(Context.Model.FindEntityType(typeof(OrderItem))!, nameof(OrderItem.UnitPrice));
        AssertPrecision(Context.Model.FindEntityType(typeof(OrderItem))!, nameof(OrderItem.LineTotal));

        Assert.False(product.FindProperty(nameof(Product.ProductName))!.IsNullable);
        Assert.False(product.FindProperty(nameof(Product.SKU))!.IsNullable);
        Assert.False(order.FindProperty(nameof(Order.OrderNumber))!.IsNullable);
        Assert.True(order.FindProperty(nameof(Order.ShippingAddressLine2))!.IsNullable);

        using var productionContext = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(Connection)
                .Options);
        var rowVersion = productionContext.Model
            .FindEntityType(typeof(Inventory))!
            .FindProperty(nameof(Inventory.RowVersion))!;
        Assert.True(rowVersion.IsConcurrencyToken);
        Assert.True(rowVersion.ValueGenerated == ValueGenerated.OnAddOrUpdate);
    }

    private void AssertRelationship<TEntity>(string foreignKeyProperty, Type principalType, DeleteBehavior deleteBehavior)
        where TEntity : class
    {
        var entityType = Context.Model.FindEntityType(typeof(TEntity))!;
        var foreignKey = entityType.GetForeignKeys()
            .Single(key => key.Properties.Any(property => property.Name == foreignKeyProperty));

        Assert.Equal(principalType, foreignKey.PrincipalEntityType.ClrType);
        Assert.Equal(deleteBehavior, foreignKey.DeleteBehavior);
    }

    private static void AssertPrecision(IReadOnlyTypeBase entityType, string propertyName)
    {
        var property = entityType.FindProperty(propertyName)!;
        Assert.Equal(18, property.GetPrecision());
        Assert.Equal(2, property.GetScale());
    }
}
