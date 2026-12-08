using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.DatabaseTests;

public sealed class ProductDatabaseTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task Product_ReadById_ReturnsNullForMissingProduct()
    {
        Assert.Null(await Context.Products.FindAsync(99999));
    }

    [Fact]
    public async Task Product_Delete_RemovesExistingProduct()
    {
        var category = await AddCategoryAsync("Books");
        var product = await AddProductAsync(category.CategoryId, "BOOK-001", "BOOK-SKU-001");

        Context.Products.Remove(product);
        await Context.SaveChangesAsync();

        Assert.Null(await Context.Products.FindAsync(product.ProductId));
        Assert.NotNull(await Context.Categories.FindAsync(category.CategoryId));
    }

    [Fact]
    public async Task CategoryProducts_LoadsOneToManyRelationshipAndCategoryName()
    {
        var category = await AddCategoryAsync("Books");
        await AddProductAsync(category.CategoryId, "BOOK-001", "BOOK-SKU-001");
        await AddProductAsync(category.CategoryId, "BOOK-002", "BOOK-SKU-002");

        var loadedCategory = await Context.Categories
            .Include(item => item.Products)
            .SingleAsync(item => item.CategoryId == category.CategoryId);

        Assert.Equal(2, loadedCategory.Products.Count);
        Assert.All(loadedCategory.Products, product => Assert.Equal(category.CategoryId, product.CategoryId));

        var loadedProducts = await Context.Products
            .Include(item => item.Category)
            .Where(item => item.CategoryId == category.CategoryId)
            .ToListAsync();
        Assert.Equal(2, loadedProducts.Count);
        Assert.All(loadedProducts, product => Assert.Equal("Books", product.Category.CategoryName));
    }

    [Fact]
    public async Task Product_Update_CanChangeCategoryRelationship()
    {
        var firstCategory = await AddCategoryAsync("Books");
        var secondCategory = await AddCategoryAsync("Games");
        var product = await AddProductAsync(firstCategory.CategoryId, "ITEM-001", "ITEM-SKU-001");

        product.CategoryId = secondCategory.CategoryId;
        product.ProductName = "Updated item";
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var updated = await Context.Products
            .Include(item => item.Category)
            .SingleAsync(item => item.ProductId == product.ProductId);

        Assert.Equal(secondCategory.CategoryId, updated.CategoryId);
        Assert.Equal("Games", updated.Category.CategoryName);
        Assert.Equal("Updated item", updated.ProductName);
    }

    private async Task<Category> AddCategoryAsync(string name)
    {
        var category = new Category
        {
            CategoryName = name,
            Description = $"{name} description",
            CreatedAt = DateTime.UtcNow
        };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        return category;
    }

    private async Task<Product> AddProductAsync(int categoryId, string code, string sku)
    {
        var product = new Product
        {
            ProductCode = code,
            CategoryId = categoryId,
            ProductName = code,
            SKU = sku,
            Description = "Product description",
            Price = 10m,
            CreatedAt = DateTime.UtcNow
        };
        Context.Products.Add(product);
        await Context.SaveChangesAsync();
        return product;
    }
}
