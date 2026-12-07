using ECommerceProject.Enums;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ECommerceProject.DatabaseTests;

public sealed class DatabaseConstraintTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task ProductCodeAndSku_MustBeUnique()
    {
        var category = await AddCategoryAsync("Unique Products");
        await AddProductAsync(category.CategoryId, "CODE-001", "SKU-001");

        Context.Products.Add(new Product
        {
            ProductCode = "CODE-001",
            ProductName = "Duplicate Code",
            SKU = "SKU-002",
            Description = "Duplicate product code",
            Price = 1m,
            CategoryId = category.CategoryId,
            CreatedAt = DateTime.UtcNow
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
        DetachAddedEntries();

        Context.Products.Add(new Product
        {
            ProductCode = "CODE-002",
            ProductName = "Duplicate SKU",
            SKU = "SKU-001",
            Description = "Duplicate SKU",
            Price = 1m,
            CategoryId = category.CategoryId,
            CreatedAt = DateTime.UtcNow
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Fact]
    public async Task OrderNumber_MustBeUnique()
    {
        var user = await AddUserAsync("orders@example.com");
        await AddOrderAsync(user.Id, "ORDER-001");

        Context.Orders.Add(CreateOrder(user.Id, "ORDER-001"));

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Fact]
    public async Task CartProductCombination_MustBeUnique()
    {
        var user = await AddUserAsync("cart@example.com");
        var category = await AddCategoryAsync("Cart Category");
        var product = await AddProductAsync(category.CategoryId, "CART-001", "CART-SKU-001");
        var cart = new Cart
        {
            UserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        Context.Carts.Add(cart);
        await Context.SaveChangesAsync();

        Context.CartItems.Add(new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 1, AddedAt = DateTime.UtcNow });
        await Context.SaveChangesAsync();
        Context.CartItems.Add(new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 2, AddedAt = DateTime.UtcNow });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Fact]
    public async Task InventoryProductId_MustBeUnique()
    {
        var category = await AddCategoryAsync("Inventory Category");
        var product = await AddProductAsync(category.CategoryId, "INV-001", "INV-SKU-001");
        await AddInventoryAsync(product.ProductId, 5);
        Assert.Equal(1, await Context.Inventories.CountAsync());
        Context.ChangeTracker.Clear();

        Context.Inventories.Add(new Inventory
        {
            ProductId = product.ProductId,
            QuantityAvailable = 10,
            UpdatedAt = DateTime.UtcNow,
            RowVersion = new byte[] { 2 }
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Theory]
    [InlineData("price")]
    [InlineData("inventory")]
    [InlineData("cart quantity")]
    [InlineData("order quantity")]
    public async Task ConfiguredCheckConstraints_RejectInvalidValues(string constraint)
    {
        switch (constraint)
        {
            case "price":
            {
                var productEntity = Context.Model.FindEntityType(typeof(Product))!;
                Assert.Contains(
                    Context.GetService<IDesignTimeModel>().Model
                        .FindEntityType(productEntity.Name)!
                        .GetCheckConstraints(),
                    check => check.Name == "CK_Product_Price_Positive");
                return;
            }
            case "inventory":
            {
                var category = await AddCategoryAsync("Inventory Check Category");
                var product = await AddProductAsync(category.CategoryId, "BAD-INV", "BAD-INV-SKU");
                Context.Inventories.Add(new Inventory { ProductId = product.ProductId, QuantityAvailable = -1, UpdatedAt = DateTime.UtcNow });
                break;
            }
            case "cart quantity":
            {
                var user = await AddUserAsync("badcart@example.com");
                var category = await AddCategoryAsync("Cart Check Category");
                var product = await AddProductAsync(category.CategoryId, "BAD-CART", "BAD-CART-SKU");
                var cart = new Cart { UserId = user.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
                Context.Carts.Add(cart);
                await Context.SaveChangesAsync();
                Context.CartItems.Add(new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 0, AddedAt = DateTime.UtcNow });
                break;
            }
            case "order quantity":
            {
                var user = await AddUserAsync("badorder@example.com");
                var category = await AddCategoryAsync("Order Check Category");
                var product = await AddProductAsync(category.CategoryId, "BAD-ORDER", "BAD-ORDER-SKU");
                var order = await AddOrderAsync(user.Id, "BAD-ORDER-NUMBER");
                Context.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    SKU = product.SKU,
                    UnitPrice = product.Price,
                    Quantity = 0,
                    LineTotal = 0m
                });
                break;
            }
        }

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Fact]
    public async Task ForeignKeys_RejectUnknownReferences()
    {
        Context.Products.Add(new Product
        {
            ProductCode = "BAD-FK",
            ProductName = "Invalid Category",
            SKU = "BAD-FK-SKU",
            Description = "Invalid foreign key",
            Price = 1m,
            CategoryId = 99999,
            CreatedAt = DateTime.UtcNow
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    private async Task<ApplicationUser> AddUserAsync(string email)
    {
        var user = new ApplicationUser { UserName = email, Email = email, UserCode = email.Split('@')[0] };
        Context.Users.Add(user);
        await Context.SaveChangesAsync();
        return user;
    }

    private async Task<Category> AddCategoryAsync(string name)
    {
        var category = new Category { CategoryName = name, Description = name, CreatedAt = DateTime.UtcNow };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        return category;
    }

    private async Task<Product> AddProductAsync(int categoryId, string code, string sku)
    {
        var product = new Product
        {
            ProductCode = code,
            ProductName = code,
            SKU = sku,
            Description = code,
            Price = 1m,
            CategoryId = categoryId,
            CreatedAt = DateTime.UtcNow
        };
        Context.Products.Add(product);
        await Context.SaveChangesAsync();
        return product;
    }

    private async Task<Inventory> AddInventoryAsync(int productId, int quantity)
    {
        var inventory = new Inventory
        {
            ProductId = productId,
            QuantityAvailable = quantity,
            UpdatedAt = DateTime.UtcNow,
            RowVersion = new byte[] { 1 }
        };
        Context.Inventories.Add(inventory);
        await Context.SaveChangesAsync();
        return inventory;
    }

    private async Task<Order> AddOrderAsync(string userId, string orderNumber)
    {
        var order = CreateOrder(userId, orderNumber);
        Context.Orders.Add(order);
        await Context.SaveChangesAsync();
        return order;
    }

    private static Order CreateOrder(string userId, string orderNumber) => new()
    {
        UserId = userId,
        OrderNumber = orderNumber,
        OrderDate = DateTime.UtcNow,
        SubTotal = 1m,
        ShippingCharge = 0m,
        DiscountAmount = 0m,
        TotalAmount = 1m,
        OrderStatus = OrderStatus.Pending,
        ShippingFullName = "Test User",
        ShippingPhone = "555-0100",
        ShippingAddressLine1 = "1 Test Street",
        ShippingCity = "Test City",
        ShippingState = "TS",
        ShippingPostalCode = "12345",
        ShippingCountry = "US"
    };

    private void DetachAddedEntries()
    {
        foreach (var entry in Context.ChangeTracker.Entries().Where(entry => entry.State == EntityState.Added))
        {
            entry.State = EntityState.Detached;
        }
    }
}
