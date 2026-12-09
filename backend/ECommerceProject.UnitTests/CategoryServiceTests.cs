using ECommerceProject.DTOs.Category;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Moq;

namespace ECommerceProject.UnitTests;

public sealed class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repository = new();
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _service = new CategoryService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithCategories_ReturnsMappedCategories()
    {
        var createdAt = DateTime.UtcNow.AddMinutes(-5);
        _repository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<Category>
            {
                new() { CategoryId = 1, CategoryName = "Books", Description = "Reading", IsActive = true, CreatedAt = createdAt },
                new() { CategoryId = 2, CategoryName = "Games", Description = "Play", IsActive = false, CreatedAt = createdAt }
            });

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Books", result[0].CategoryName);
        Assert.Equal("Games", result[1].CategoryName);
        Assert.Equal(createdAt, result[0].CreatedAt);
        _repository.Verify(repository => repository.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WithNoCategories_ReturnsEmptyList()
    {
        _repository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<Category>());

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
        _repository.Verify(repository => repository.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingCategory_ReturnsMappedCategory()
    {
        var category = CreateCategory(7);
        _repository
            .Setup(repository => repository.GetByIdAsync(7))
            .ReturnsAsync(category);

        var result = await _service.GetByIdAsync(7);

        Assert.NotNull(result);
        Assert.Equal(category.CategoryId, result!.CategoryId);
        Assert.Equal(category.CategoryName, result.CategoryName);
        Assert.Equal(category.Description, result.Description);
        _repository.Verify(repository => repository.GetByIdAsync(7), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
    {
        _repository
            .Setup(repository => repository.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
        _repository.Verify(repository => repository.GetByIdAsync(99), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesCategory()
    {
        var createdAt = DateTime.UtcNow;
        _repository
            .Setup(repository => repository.ExistsByNameAsync("Books", null))
            .ReturnsAsync(false);
        _repository
            .Setup(repository => repository.CreateAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category category) =>
            {
                category.CategoryId = 10;
                category.CreatedAt = createdAt;
                return category;
            });

        var result = await _service.CreateAsync(new CreateCategoryRequest
        {
            CategoryName = "  Books ",
            Description = "  Reading materials  "
        });

        Assert.Equal(10, result.CategoryId);
        Assert.Equal("Books", result.CategoryName);
        Assert.Equal("Reading materials", result.Description);
        Assert.Equal(createdAt, result.CreatedAt);
        _repository.Verify(repository => repository.ExistsByNameAsync("Books", null), Times.Once);
        _repository.Verify(repository => repository.CreateAsync(It.Is<Category>(category =>
            category.CategoryName == "Books" &&
            category.Description == "Reading materials" &&
            category.CreatedAt > DateTime.UtcNow.AddMinutes(-1))), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateName_ThrowsExpectedException()
    {
        _repository
            .Setup(repository => repository.ExistsByNameAsync("Books", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(new CreateCategoryRequest
        {
            CategoryName = " Books ",
            Description = "Reading materials"
        }));

        _repository.Verify(repository => repository.CreateAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_UpdatesCategory()
    {
        var category = CreateCategory(7);
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(category);
        _repository.Setup(repository => repository.ExistsByNameAsync("Updated", 7)).ReturnsAsync(false);
        _repository.Setup(repository => repository.UpdateAsync(category)).ReturnsAsync(category);

        var result = await _service.UpdateAsync(7, new UpdateCategoryRequest
        {
            CategoryName = " Updated ",
            Description = " Updated description ",
            IsActive = false
        });

        Assert.Equal("Updated", result.CategoryName);
        Assert.Equal("Updated description", result.Description);
        Assert.False(result.IsActive);
        _repository.Verify(repository => repository.ExistsByNameAsync("Updated", 7), Times.Once);
        _repository.Verify(repository => repository.UpdateAsync(It.Is<Category>(updated =>
            updated.CategoryId == 7 &&
            updated.CategoryName == "Updated" &&
            updated.Description == "Updated description" &&
            !updated.IsActive)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingCategory_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync((Category?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(7, new UpdateCategoryRequest
        {
            CategoryName = "Updated",
            Description = "Description"
        }));

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateName_ExcludesCurrentCategoryId()
    {
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(CreateCategory(7));
        _repository.Setup(repository => repository.ExistsByNameAsync("Books", 7)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(7, new UpdateCategoryRequest
        {
            CategoryName = "Books",
            Description = "Description"
        }));

        _repository.Verify(repository => repository.ExistsByNameAsync("Books", 7), Times.Once);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WithExistingCategoryWithoutProducts_DeletesCategory()
    {
        var category = CreateCategory(7);
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(category);
        _repository.Setup(repository => repository.HasProductsAsync(7)).ReturnsAsync(false);
        _repository.Setup(repository => repository.DeleteAsync(category)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(7);

        Assert.True(result);
        _repository.Verify(repository => repository.HasProductsAsync(7), Times.Once);
        _repository.Verify(repository => repository.DeleteAsync(category), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingCategory_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync((Category?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(7));

        _repository.Verify(repository => repository.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WithProducts_RejectsDeletion()
    {
        var category = CreateCategory(7);
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(category);
        _repository.Setup(repository => repository.HasProductsAsync(7)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.DeleteAsync(7));

        _repository.Verify(repository => repository.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }

    private static Category CreateCategory(int categoryId) => new()
    {
        CategoryId = categoryId,
        CategoryName = "Books",
        Description = "Reading materials",
        IsActive = true,
        CreatedAt = DateTime.UtcNow.AddDays(-1)
    };
}
