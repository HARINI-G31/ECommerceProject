using ECommerceProject.DTOs.Product;
using ECommerceProject.Interfaces.Repositories;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Moq;

namespace ECommerceProject.UnitTests;

public sealed class ProductSearchTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductService _service;

    public ProductSearchTests()
    {
        _service = new ProductService(_repository.Object);
    }

    [Fact]
    public async Task SearchAsync_NormalizesSearchAndSortValues_ReturnsPaginationMetadata()
    {
        _repository
            .Setup(repository => repository.SearchAsync(It.IsAny<ProductSearchRequest>()))
            .ReturnsAsync((new List<Product>
            {
                CreateProduct(1, "Laptop", 1200m)
            }, 21));

        var result = await _service.SearchAsync(new ProductSearchRequest
        {
            SearchTerm = "  laptop ",
            SortBy = " PRICE ",
            SortOrder = " DESC ",
            PageNumber = 2,
            PageSize = 10
        });

        Assert.Single(result.Products);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(21, result.TotalRecords);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
        _repository.Verify(repository => repository.SearchAsync(It.Is<ProductSearchRequest>(request =>
            request.SearchTerm == "laptop" &&
            request.SortBy == "price" &&
            request.SortOrder == "desc")), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_WithEmptyResult_ReturnsNoPages()
    {
        _repository
            .Setup(repository => repository.SearchAsync(It.IsAny<ProductSearchRequest>()))
            .ReturnsAsync((new List<Product>(), 0));

        var result = await _service.SearchAsync(new ProductSearchRequest());

        Assert.Empty(result.Products);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task SearchAsync_WithInvalidPagination_ThrowsArgumentException(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SearchAsync(new ProductSearchRequest
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        }));

        _repository.Verify(repository => repository.SearchAsync(It.IsAny<ProductSearchRequest>()), Times.Never);
    }

    [Theory]
    [InlineData("-1", null)]
    [InlineData(null, "-1")]
    public async Task SearchAsync_WithNegativePrice_ThrowsArgumentException(
        string? minPrice,
        string? maxPrice)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SearchAsync(new ProductSearchRequest
        {
            MinPrice = minPrice is null ? null : decimal.Parse(minPrice),
            MaxPrice = maxPrice is null ? null : decimal.Parse(maxPrice)
        }));
    }

    [Fact]
    public async Task SearchAsync_WithReversedPriceRange_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SearchAsync(new ProductSearchRequest
        {
            MinPrice = 100,
            MaxPrice = 50
        }));
    }

    [Theory]
    [InlineData("rating", "asc")]
    [InlineData("price", "sideways")]
    public async Task SearchAsync_WithUnsupportedSorting_ThrowsArgumentException(
        string sortBy,
        string sortOrder)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SearchAsync(new ProductSearchRequest
        {
            SortBy = sortBy,
            SortOrder = sortOrder
        }));
    }

    [Fact]
    public async Task SearchAsync_WithInvalidCategoryId_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SearchAsync(new ProductSearchRequest
        {
            CategoryId = 0
        }));
    }

    private static Product CreateProduct(int id, string name, decimal price)
    {
        return new Product
        {
            ProductId = id,
            ProductCode = $"CODE-{id}",
            SKU = $"SKU-{id}",
            ProductName = name,
            Description = "Description",
            Price = price,
            CategoryId = 1,
            Category = new Category { CategoryId = 1, CategoryName = "Books", IsActive = true },
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
