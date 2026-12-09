using ECommerceProject.DTOs.Product;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Moq;

namespace ECommerceProject.UnitTests;

public sealed class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithProducts_ReturnsMappedProducts()
    {
        _repository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<Product>
            {
                CreateProduct(1, "Books"),
                CreateProduct(2, "Games")
            });

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Product-1", result[0].ProductName);
        Assert.Equal("Books", result[0].CategoryName);
        Assert.Equal("Product-2", result[1].ProductName);
        Assert.Equal("Games", result[1].CategoryName);
        _repository.Verify(repository => repository.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WithNoProducts_ReturnsEmptyList()
    {
        _repository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<Product>());

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
        _repository.Verify(repository => repository.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingProduct_ReturnsMappedProduct()
    {
        var product = CreateProduct(4, "Books");
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);

        var result = await _service.GetByIdAsync(4);

        Assert.NotNull(result);
        Assert.Equal(4, result!.ProductId);
        Assert.Equal(product.ProductCode, result.ProductCode);
        Assert.Equal("Books", result.CategoryName);
        _repository.Verify(repository => repository.GetByIdAsync(4), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingProduct_ReturnsNull()
    {
        _repository.Setup(repository => repository.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
        _repository.Verify(repository => repository.GetByIdAsync(99), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesProduct()
    {
        _repository.Setup(repository => repository.CategoryExistsAsync(3)).ReturnsAsync(true);
        _repository.Setup(repository => repository.ExistsByProductCodeAsync("CODE-3", null)).ReturnsAsync(false);
        _repository.Setup(repository => repository.ExistsBySkuAsync("SKU-3", null)).ReturnsAsync(false);
        _repository.Setup(repository => repository.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product product) =>
            {
                product.ProductId = 12;
                product.Category = new Category { CategoryId = 3, CategoryName = "Books" };
                return product;
            });

        var result = await _service.CreateAsync(new CreateProductRequest
        {
            ProductCode = " CODE-3 ",
            CategoryId = 3,
            ProductName = " Product name ",
            SKU = " SKU-3 ",
            Description = " Description ",
            Price = 19.99m,
            IsActive = true
        });

        Assert.Equal(12, result.ProductId);
        Assert.Equal("CODE-3", result.ProductCode);
        Assert.Equal("Product name", result.ProductName);
        Assert.Equal("SKU-3", result.SKU);
        Assert.Equal("Description", result.Description);
        Assert.Equal(19.99m, result.Price);
        Assert.Equal(3, result.CategoryId);
        Assert.Equal("Books", result.CategoryName);
        _repository.Verify(repository => repository.CreateAsync(It.Is<Product>(product =>
            product.ProductCode == "CODE-3" &&
            product.ProductName == "Product name" &&
            product.SKU == "SKU-3" &&
            product.Description == "Description" &&
            product.Price == 19.99m &&
            product.CategoryId == 3 &&
            product.CreatedAt > DateTime.UtcNow.AddMinutes(-1))), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidCategoryId_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.CategoryExistsAsync(0)).ReturnsAsync(false);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(CreateRequest(categoryId: 0)));

        _repository.Verify(repository => repository.CreateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithNonExistingCategory_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.CategoryExistsAsync(12)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CreateAsync(CreateRequest(categoryId: 12)));

        _repository.Verify(repository => repository.CreateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateProductCode_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.CategoryExistsAsync(1)).ReturnsAsync(true);
        _repository.Setup(repository => repository.ExistsByProductCodeAsync("CODE-1", null)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(CreateRequest(categoryId: 1)));

        _repository.Verify(repository => repository.ExistsBySkuAsync(It.IsAny<string>(), It.IsAny<int?>()), Times.Never);
        _repository.Verify(repository => repository.CreateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateSku_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.CategoryExistsAsync(1)).ReturnsAsync(true);
        _repository.Setup(repository => repository.ExistsByProductCodeAsync("CODE-1", null)).ReturnsAsync(false);
        _repository.Setup(repository => repository.ExistsBySkuAsync("SKU-1", null)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(CreateRequest(categoryId: 1)));

        _repository.Verify(repository => repository.CreateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateAsync_WithNonPositivePrice_ThrowsExpectedException(decimal price)
    {
        var request = CreateRequest(categoryId: 1);
        request.Price = price;

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));

        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_UpdatesProduct()
    {
        var product = CreateProduct(4, "Old Category");
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        _repository.Setup(repository => repository.CategoryExistsAsync(8)).ReturnsAsync(true);
        _repository.Setup(repository => repository.ExistsByProductCodeAsync("CODE-UPDATED", 4)).ReturnsAsync(false);
        _repository.Setup(repository => repository.ExistsBySkuAsync("SKU-UPDATED", 4)).ReturnsAsync(false);
        _repository.Setup(repository => repository.UpdateAsync(product)).ReturnsAsync(product);

        var result = await _service.UpdateAsync(4, new UpdateProductRequest
        {
            ProductCode = " CODE-UPDATED ",
            CategoryId = 8,
            ProductName = " Updated product ",
            SKU = " SKU-UPDATED ",
            Description = " Updated description ",
            Price = 25m,
            IsActive = false
        });

        Assert.Equal("CODE-UPDATED", result.ProductCode);
        Assert.Equal(8, result.CategoryId);
        Assert.Equal("Updated product", result.ProductName);
        Assert.Equal("SKU-UPDATED", result.SKU);
        Assert.Equal(25m, result.Price);
        Assert.False(result.IsActive);
        Assert.NotNull(product.UpdatedAt);
        _repository.Verify(repository => repository.ExistsByProductCodeAsync("CODE-UPDATED", 4), Times.Once);
        _repository.Verify(repository => repository.ExistsBySkuAsync("SKU-UPDATED", 4), Times.Once);
        _repository.Verify(repository => repository.UpdateAsync(It.Is<Product>(updated =>
            updated.ProductId == 4 &&
            updated.CategoryId == 8 &&
            updated.ProductCode == "CODE-UPDATED" &&
            updated.SKU == "SKU-UPDATED")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNonExistingProduct_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateAsync(99, CreateUpdateRequest()));

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithInvalidCategoryId_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(CreateProduct(4, "Books"));

        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(4, CreateUpdateRequest(categoryId: 0)));

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateProductCode_ExcludesCurrentProductId()
    {
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(CreateProduct(4, "Books"));
        _repository.Setup(repository => repository.CategoryExistsAsync(1)).ReturnsAsync(true);
        _repository.Setup(repository => repository.ExistsByProductCodeAsync("CODE-1", 4)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(4, CreateUpdateRequest(categoryId: 1)));

        _repository.Verify(repository => repository.ExistsByProductCodeAsync("CODE-1", 4), Times.Once);
        _repository.Verify(repository => repository.ExistsBySkuAsync(It.IsAny<string>(), It.IsAny<int?>()), Times.Never);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithDuplicateSku_ExcludesCurrentProductId()
    {
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(CreateProduct(4, "Books"));
        _repository.Setup(repository => repository.CategoryExistsAsync(1)).ReturnsAsync(true);
        _repository.Setup(repository => repository.ExistsByProductCodeAsync("CODE-1", 4)).ReturnsAsync(false);
        _repository.Setup(repository => repository.ExistsBySkuAsync("SKU-1", 4)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateAsync(4, CreateUpdateRequest(categoryId: 1)));

        _repository.Verify(repository => repository.ExistsBySkuAsync("SKU-1", 4), Times.Once);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task UpdateAsync_WithNonPositivePrice_ThrowsExpectedException(decimal price)
    {
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(CreateProduct(4, "Books"));
        var request = CreateUpdateRequest();
        request.Price = price;

        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(4, request));

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WithExistingProduct_DeletesProduct()
    {
        var product = CreateProduct(4, "Books");
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(product);
        _repository.Setup(repository => repository.DeleteAsync(product)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(4);

        Assert.True(result);
        _repository.Verify(repository => repository.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingProduct_ThrowsExpectedException()
    {
        _repository.Setup(repository => repository.GetByIdAsync(99)).ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(99));

        _repository.Verify(repository => repository.DeleteAsync(It.IsAny<Product>()), Times.Never);
    }

    private static Product CreateProduct(int productId, string categoryName) => new()
    {
        ProductId = productId,
        ProductCode = $"CODE-{productId}",
        CategoryId = 1,
        ProductName = $"Product-{productId}",
        SKU = $"SKU-{productId}",
        Description = "Product description",
        Price = 10m,
        IsActive = true,
        CreatedAt = DateTime.UtcNow.AddDays(-1),
        Category = new Category { CategoryId = 1, CategoryName = categoryName }
    };

    private static CreateProductRequest CreateRequest(int categoryId) => new()
    {
        ProductCode = "CODE-1",
        CategoryId = categoryId,
        ProductName = "Product",
        SKU = "SKU-1",
        Description = "Description",
        Price = 10m,
        IsActive = true
    };

    private static UpdateProductRequest CreateUpdateRequest(int categoryId = 1) => new()
    {
        ProductCode = "CODE-1",
        CategoryId = categoryId,
        ProductName = "Updated product",
        SKU = "SKU-1",
        Description = "Updated description",
        Price = 10m,
        IsActive = true
    };
}
