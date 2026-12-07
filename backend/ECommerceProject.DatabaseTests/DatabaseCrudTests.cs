using ECommerceProject.Enums;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.DatabaseTests;

public sealed class DatabaseCrudTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task ApplicationUser_CanBeCreatedReadUpdatedAndDeleted()
    {
        var user = new ApplicationUser
        {
            UserName = "user@example.com",
            Email = "user@example.com",
            UserCode = "USER-001"
        };

        Context.Users.Add(user);
        await Context.SaveChangesAsync();

        var saved = await Context.Users.SingleAsync(item => item.Id == user.Id);
        Assert.Equal("user@example.com", saved.Email);
        Assert.Equal("USER-001", saved.UserCode);

        saved.UserCode = "USER-UPDATED";
        await Context.SaveChangesAsync();

        var updated = await Context.Users.SingleAsync(item => item.Id == user.Id);
        Assert.Equal("USER-UPDATED", updated.UserCode);

        Context.Users.Remove(updated);
        await Context.SaveChangesAsync();

        Assert.Null(await Context.Users.FindAsync(user.Id));
    }

    [Fact]
    public async Task Product_CanBeCreatedReadUpdatedAndQueriedByCategory()
    {
        var category = new Category
        {
            CategoryName = "Books",
            Description = "Books and publications",
            CreatedAt = DateTime.UtcNow
        };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();

        var product = new Product
        {
            ProductCode = "BOOK-001",
            ProductName = "Testing in .NET",
            SKU = "SKU-BOOK-001",
            Description = "A test product",
            Price = 49.99m,
            CategoryId = category.CategoryId,
            CreatedAt = DateTime.UtcNow
        };
        Context.Products.Add(product);
        await Context.SaveChangesAsync();

        var saved = await Context.Products
            .Include(item => item.Category)
            .SingleAsync(item => item.ProductId == product.ProductId);

        Assert.Equal("BOOK-001", saved.ProductCode);
        Assert.Equal("Testing in .NET", saved.ProductName);
        Assert.Equal("SKU-BOOK-001", saved.SKU);
        Assert.Equal(49.99m, saved.Price);
        Assert.Equal("Books", saved.Category.CategoryName);

        saved.ProductName = "Updated .NET Testing";
        await Context.SaveChangesAsync();

        var updated = await Context.Products.SingleAsync(item => item.ProductId == product.ProductId);
        Assert.Equal("Updated .NET Testing", updated.ProductName);

        var categoryProducts = await Context.Products
            .Where(item => item.CategoryId == category.CategoryId)
            .ToListAsync();
        Assert.Single(categoryProducts);
        Assert.Equal(product.ProductId, categoryProducts[0].ProductId);
    }

    [Fact]
    public async Task ConfiguredRelationships_CanPersistAndLoadEntityGraph()
    {
        var user = new ApplicationUser
        {
            UserName = "graph@example.com",
            Email = "graph@example.com",
            UserCode = "GRAPH-001"
        };
        var category = new Category
        {
            CategoryName = "Graph Category",
            Description = "Relationship test category",
            CreatedAt = DateTime.UtcNow
        };
        Context.AddRange(user, category);
        await Context.SaveChangesAsync();

        var product = new Product
        {
            ProductCode = "GRAPH-001",
            ProductName = "Graph Product",
            SKU = "GRAPH-SKU-001",
            Description = "Relationship test product",
            Price = 10m,
            CategoryId = category.CategoryId,
            CreatedAt = DateTime.UtcNow,
            ProductImages =
            {
                new ProductImage { ImageUrl = "https://example.test/image.jpg", IsPrimary = true }
            },
            Inventory = new Inventory
            {
                QuantityAvailable = 12,
                UpdatedAt = DateTime.UtcNow,
                RowVersion = new byte[] { 1 }
            }
        };
        Context.Products.Add(product);

        var address = new Address
        {
            UserId = user.Id,
            FullName = "Graph User",
            PhoneNumber = "555-0100",
            AddressLine1 = "1 Test Street",
            City = "Test City",
            State = "TS",
            PostalCode = "12345",
            Country = "US",
            User = user
        };
        var cart = new Cart
        {
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            User = user
        };
        var order = new Order
        {
            OrderNumber = "ORDER-GRAPH-001",
            UserId = user.Id,
            OrderDate = DateTime.UtcNow,
            SubTotal = 10m,
            ShippingCharge = 2m,
            DiscountAmount = 0m,
            TotalAmount = 12m,
            OrderStatus = OrderStatus.Pending,
            ShippingFullName = "Graph User",
            ShippingPhone = "555-0100",
            ShippingAddressLine1 = "1 Test Street",
            ShippingCity = "Test City",
            ShippingState = "TS",
            ShippingPostalCode = "12345",
            ShippingCountry = "US",
            User = user
        };
        Context.AddRange(address, cart, order);
        await Context.SaveChangesAsync();

        var cartItem = new CartItem
        {
            CartId = cart.CartId,
            ProductId = product.ProductId,
            Quantity = 2,
            AddedAt = DateTime.UtcNow
        };
        var orderItem = new OrderItem
        {
            OrderId = order.OrderId,
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            SKU = product.SKU,
            UnitPrice = product.Price,
            Quantity = 1,
            LineTotal = product.Price
        };
        Context.AddRange(cartItem, orderItem);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var loadedProduct = await Context.Products
            .Include(item => item.Category)
            .Include(item => item.ProductImages)
            .Include(item => item.Inventory)
            .Include(item => item.CartItems)
            .Include(item => item.OrderItems)
            .SingleAsync(item => item.ProductId == product.ProductId);
        var loadedCart = await Context.Carts
            .Include(item => item.CartItems)
            .SingleAsync(item => item.CartId == cart.CartId);
        var loadedOrder = await Context.Orders
            .Include(item => item.OrderItems)
            .Include(item => item.User)
            .SingleAsync(item => item.OrderId == order.OrderId);
        var loadedAddress = await Context.Addresses
            .Include(item => item.User)
            .SingleAsync(item => item.AddressId == address.AddressId);

        Assert.Equal(category.CategoryId, loadedProduct.Category.CategoryId);
        Assert.Single(loadedProduct.ProductImages);
        Assert.Equal(product.ProductId, loadedProduct.Inventory.ProductId);
        Assert.Single(loadedProduct.CartItems);
        Assert.Single(loadedProduct.OrderItems);
        Assert.Equal(product.ProductId, loadedCart.CartItems.Single().ProductId);
        Assert.Equal(user.Id, loadedOrder.User.Id);
        Assert.Single(loadedOrder.OrderItems);
        Assert.Equal(user.Id, loadedAddress.User.Id);
    }
}
