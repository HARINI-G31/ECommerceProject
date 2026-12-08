using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.DatabaseTests;

public sealed class CategoryDatabaseTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task Category_CanBeCreatedAndReadWithAllValues()
    {
        var createdAt = DateTime.UtcNow;
        var category = new Category
        {
            CategoryName = "Books",
            Description = "Reading materials",
            IsActive = true,
            CreatedAt = createdAt
        };

        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        Assert.True(category.CategoryId > 0);
        var saved = await Context.Categories.SingleAsync(item => item.CategoryId == category.CategoryId);

        Assert.Equal("Books", saved.CategoryName);
        Assert.Equal("Reading materials", saved.Description);
        Assert.True(saved.IsActive);
        Assert.Equal(createdAt, saved.CreatedAt);
    }

    [Fact]
    public async Task Category_CanBeReadByIdAndAllCategories()
    {
        var first = await AddCategoryAsync("Books");
        var second = await AddCategoryAsync("Games");

        var all = await Context.Categories
            .AsNoTracking()
            .OrderBy(category => category.CategoryId)
            .ToListAsync();
        var byId = await Context.Categories.FindAsync(first.CategoryId);
        var missing = await Context.Categories.FindAsync(99999);

        Assert.Equal(2, all.Count);
        Assert.Equal(first.CategoryId, byId!.CategoryId);
        Assert.Null(missing);
        Assert.Equal("Games", all.Single(category => category.CategoryId == second.CategoryId).CategoryName);
    }

    [Fact]
    public async Task Category_Update_PersistsValuesAndLeavesOtherCategoriesUnchanged()
    {
        var first = await AddCategoryAsync("Books");
        var second = await AddCategoryAsync("Games");

        first.CategoryName = "Updated Books";
        first.Description = "Updated description";
        first.IsActive = false;
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var updated = await Context.Categories.SingleAsync(category => category.CategoryId == first.CategoryId);
        var unchanged = await Context.Categories.SingleAsync(category => category.CategoryId == second.CategoryId);

        Assert.Equal("Updated Books", updated.CategoryName);
        Assert.Equal("Updated description", updated.Description);
        Assert.False(updated.IsActive);
        Assert.Equal("Games", unchanged.CategoryName);
        Assert.Equal("Games description", unchanged.Description);
    }

    [Fact]
    public async Task Category_DeleteWithoutProducts_RemovesCategory()
    {
        var category = await AddCategoryAsync("Books");

        Context.Categories.Remove(category);
        await Context.SaveChangesAsync();

        Assert.Null(await Context.Categories.FindAsync(category.CategoryId));
    }

    [Fact]
    public async Task Category_DeleteWithProducts_IsRejectedByNoActionForeignKey()
    {
        var category = await AddCategoryAsync("Books");
        var categoryId = category.CategoryId;

        Context.Products.Add(new Product
        {
            ProductCode = "BOOK-001",
            CategoryId = categoryId,
            ProductName = "Test book",
            SKU = "BOOK-SKU-001",
            Description = "Test product",
            Price = 10m,
            CreatedAt = DateTime.UtcNow
        });

        await Context.SaveChangesAsync();

        // Detach tracked entities to avoid EF Core relationship tracking issues.
        Context.ChangeTracker.Clear();

        // Load only the category into the fresh tracking state.
        var categoryToDelete = await Context.Categories
            .SingleAsync(c => c.CategoryId == categoryId);

        Context.Categories.Remove(categoryToDelete);

        // SQL Server NO ACTION foreign key should reject the deletion.
        await Assert.ThrowsAsync<DbUpdateException>(
            () => Context.SaveChangesAsync());

        // Verify that both records still exist.
        Context.ChangeTracker.Clear();

        Assert.NotNull(await Context.Categories.FindAsync(categoryId));
        Assert.Single(await Context.Products.ToListAsync());
    }


    [Fact]
    public async Task CategoryName_MustBeUnique()
    {
        await AddCategoryAsync("Books");
        Context.Categories.Add(new Category
        {
            CategoryName = "Books",
            Description = "Duplicate",
            CreatedAt = DateTime.UtcNow
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    [Fact]
    public async Task Category_RequiredFieldsAreEnforced()
    {
        Context.Categories.Add(new Category
        {
            CategoryName = null!,
            Description = "Description",
            CreatedAt = DateTime.UtcNow
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => Context.SaveChangesAsync());
    }

    private async Task<Category> AddCategoryAsync(string name)
    {
        var category = new Category
        {
            CategoryName = name,
            Description = $"{name} description",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        return category;
    }
}
