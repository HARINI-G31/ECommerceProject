using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.DatabaseTests;

public sealed class CartDatabaseTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task CartRelationships_PersistCustomerCartItemProductAndInventory()
    {
        var user = await AddUserAsync("cart-relations@example.com");
        var category = await AddCategoryAsync();
        var product = await AddProductAsync(category.CategoryId);
        await AddInventoryAsync(product.ProductId, 8);
        var cart = new Cart { UserId = user.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        Context.Carts.Add(cart);
        await Context.SaveChangesAsync();
        Context.CartItems.Add(new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 2, AddedAt = DateTime.UtcNow });
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var loaded = await Context.Carts
            .Include(value => value.User)
            .Include(value => value.CartItems)
                .ThenInclude(item => item.Product)
                    .ThenInclude(value => value.Inventory)
            .SingleAsync(value => value.CartId == cart.CartId);

        Assert.Equal(user.Id, loaded.UserId);
        Assert.Equal(user.Id, loaded.User.Id);
        Assert.Equal(product.ProductId, loaded.CartItems.Single().ProductId);
        Assert.Equal(8, loaded.CartItems.Single().Product.Inventory.QuantityAvailable);
    }

    [Fact]
    public async Task CartItemQuantity_CanBeUpdatedAndRemoved()
    {
        var user = await AddUserAsync("cart-update@example.com");
        var category = await AddCategoryAsync();
        var product = await AddProductAsync(category.CategoryId);
        var cart = new Cart { UserId = user.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        Context.Carts.Add(cart);
        await Context.SaveChangesAsync();
        var item = new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 1, AddedAt = DateTime.UtcNow };
        Context.CartItems.Add(item);
        await Context.SaveChangesAsync();

        item.Quantity = 4;
        await Context.SaveChangesAsync();
        Context.CartItems.Remove(item);
        await Context.SaveChangesAsync();

        Assert.False(await Context.CartItems.AnyAsync(value => value.CartItemId == item.CartItemId));
        Assert.True(await Context.Carts.AnyAsync(value => value.CartId == cart.CartId));
    }

    [Fact]
    public async Task CartItems_PreventDuplicateProductWithinCart()
    {
        var user = await AddUserAsync("cart-duplicate@example.com");
        var category = await AddCategoryAsync();
        var product = await AddProductAsync(category.CategoryId);
        var cart = new Cart { UserId = user.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        Context.Carts.Add(cart);
        await Context.SaveChangesAsync();
        Context.CartItems.Add(new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 1, AddedAt = DateTime.UtcNow });
        await Context.SaveChangesAsync();
        Context.CartItems.Add(new CartItem { CartId = cart.CartId, ProductId = product.ProductId, Quantity = 2, AddedAt = DateTime.UtcNow });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    private async Task<ApplicationUser> AddUserAsync(string email)
    {
        var user = new ApplicationUser { UserName = email, Email = email, UserCode = email.Split('@')[0] };
        Context.Users.Add(user);
        await Context.SaveChangesAsync();
        return user;
    }

    private async Task<Category> AddCategoryAsync()
    {
        var category = new Category { CategoryName = "Cart category", Description = "Cart category", CreatedAt = DateTime.UtcNow };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        return category;
    }

    private async Task<Product> AddProductAsync(int categoryId)
    {
        var product = new Product
        {
            ProductCode = $"CART-{Guid.NewGuid():N}",
            ProductName = "Cart product",
            SKU = $"SKU-{Guid.NewGuid():N}",
            Description = "Cart product",
            Price = 10m,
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
            RowVersion = [1]
        };
        Context.Inventories.Add(inventory);
        await Context.SaveChangesAsync();
        return inventory;
    }
}
