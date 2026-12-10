using ECommerceProject.DTOs.Product;
using ECommerceProject.Models;
using ECommerceProject.Repositories;

namespace ECommerceProject.DatabaseTests;

public sealed class ProductSearchDatabaseTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task SearchAsync_AppliesTextCategoryPriceAndStockFilters()
    {
        var activeCategory = await AddCategoryAsync("Active", true);
        var inactiveCategory = await AddCategoryAsync("Inactive", false);
        await AddProductAsync(activeCategory.CategoryId, "LAPTOP-001", "LAPTOP-SKU", "Laptop Pro", 1200m, 5);
        await AddProductAsync(activeCategory.CategoryId, "PHONE-001", "PHONE-SKU", "Phone", 700m, 0);
        await AddProductAsync(inactiveCategory.CategoryId, "LAPTOP-002", "OTHER-SKU", "Laptop Hidden", 1500m, 5);

        var repository = new ProductRepository(Context);
        var (products, totalRecords) = await repository.SearchAsync(new ProductSearchRequest
        {
            SearchTerm = " laptop ",
            CategoryId = activeCategory.CategoryId,
            MinPrice = 1000m,
            MaxPrice = 1300m,
            InStock = true,
            SortBy = "price",
            SortOrder = "asc",
            PageNumber = 1,
            PageSize = 10
        });

        var product = Assert.Single(products);
        Assert.Equal("LAPTOP-001", product.ProductCode);
        Assert.Equal(1, totalRecords);
    }

    [Fact]
    public async Task SearchAsync_ExcludesInactiveProductsAndCategories()
    {
        var activeCategory = await AddCategoryAsync("Active", true);
        var inactiveCategory = await AddCategoryAsync("Inactive", false);
        await AddProductAsync(activeCategory.CategoryId, "ACTIVE", "ACTIVE-SKU", "Active", 10m, 1, true);
        await AddProductAsync(activeCategory.CategoryId, "INACTIVE", "INACTIVE-SKU", "Inactive product", 10m, 1, false);
        await AddProductAsync(inactiveCategory.CategoryId, "CATEGORY", "CATEGORY-SKU", "Inactive category", 10m, 1, true);

        var repository = new ProductRepository(Context);
        var result = await repository.SearchAsync(new ProductSearchRequest());

        var product = Assert.Single(result.Products);
        Assert.Equal("ACTIVE", product.ProductCode);
        Assert.Equal(1, result.TotalRecords);
    }

    [Fact]
    public async Task SearchAsync_SortsAndPaginatesWithStableTotalCount()
    {
        var category = await AddCategoryAsync("Books", true);
        await AddProductAsync(category.CategoryId, "A", "SKU-A", "Alpha", 30m, 1);
        await AddProductAsync(category.CategoryId, "B", "SKU-B", "Beta", 10m, 1);
        await AddProductAsync(category.CategoryId, "C", "SKU-C", "Gamma", 20m, 1);

        var repository = new ProductRepository(Context);
        var result = await repository.SearchAsync(new ProductSearchRequest
        {
            SortBy = "price",
            SortOrder = "asc",
            PageNumber = 2,
            PageSize = 2
        });

        var product = Assert.Single(result.Products);
        Assert.Equal("A", product.ProductCode);
        Assert.Equal(3, result.TotalRecords);
    }

    [Fact]
    public async Task SearchAsync_InStockFalseReturnsZeroQuantityProducts()
    {
        var category = await AddCategoryAsync("Books", true);
        await AddProductAsync(category.CategoryId, "IN", "SKU-IN", "In stock", 10m, 2);
        await AddProductAsync(category.CategoryId, "OUT", "SKU-OUT", "Out of stock", 10m, 0);

        var repository = new ProductRepository(Context);
        var result = await repository.SearchAsync(new ProductSearchRequest
        {
            InStock = false
        });

        var product = Assert.Single(result.Products);
        Assert.Equal("OUT", product.ProductCode);
    }

    private async Task<Category> AddCategoryAsync(string name, bool isActive)
    {
        var category = new Category
        {
            CategoryName = name,
            Description = name,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow
        };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        return category;
    }

    private async Task<Product> AddProductAsync(
        int categoryId,
        string code,
        string sku,
        string name,
        decimal price,
        int quantity,
        bool isActive = true)
    {
        var product = new Product
        {
            ProductCode = code,
            SKU = sku,
            ProductName = name,
            Description = name,
            CategoryId = categoryId,
            Price = price,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow
        };
        Context.Products.Add(product);
        await Context.SaveChangesAsync();

        Context.Inventories.Add(new Inventory
        {
            ProductId = product.ProductId,
            QuantityAvailable = quantity,
            UpdatedAt = DateTime.UtcNow,
            RowVersion = []
        });
        await Context.SaveChangesAsync();
        return product;
    }
}
