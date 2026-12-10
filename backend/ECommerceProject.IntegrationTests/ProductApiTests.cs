
using System.Net;
using System.Net.Http.Json;
using ECommerceProject.DTOs.Product;

namespace ECommerceProject.IntegrationTests;

public sealed class ProductApiTests : ApiTestBase
{
    public ProductApiTests(TestApplicationFactory factory)
        : base(factory)
    {
        AuthenticateAs("Admin");
    }

    // -------------------- GET PRODUCT TESTS --------------------

    [Fact]
    public async Task GetProducts_WhenEmpty_ReturnsOkAndEmptyCollection()
    {
        var response = await Client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await ReadJsonAsync<List<ProductResponse>>(response);

        Assert.NotNull(products);
        Assert.Empty(products!);
    }

    [Fact]
    public async Task GetProducts_ReturnsProductsWithCategoryInformation()
    {
        var category = await SeedCategoryAsync("Books");
        await SeedProductAsync(category.CategoryId);

        var response = await Client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await ReadJsonAsync<List<ProductResponse>>(response);

        Assert.NotNull(products);

        var product = Assert.Single(products!);

        Assert.Equal("BOOK-001", product.ProductCode);
        Assert.Equal(category.CategoryId, product.CategoryId);
        Assert.Equal("Books", product.CategoryName);
    }

    [Fact]
    public async Task GetProduct_WithExistingId_ReturnsOkAndDetails()
    {
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId);

        var response = await Client.GetAsync($"/api/Product/{product.ProductId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await ReadJsonAsync<ProductResponse>(response);

        Assert.NotNull(result);
        Assert.Equal(product.ProductId, result!.ProductId);
        Assert.Equal("BOOK-001", result.ProductCode);
        Assert.Equal("Books", result.CategoryName);
    }

    [Fact]
    public async Task GetProduct_WithMissingId_ReturnsNotFound()
    {
        var response = await Client.GetAsync("/api/Product/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // -------------------- POST PRODUCT TESTS --------------------

    [Fact]
    public async Task PostProduct_WithValidRequest_ReturnsCreatedAndCategoryInformation()
    {
        var category = await SeedCategoryAsync("Books");

        var response = await Client.PostAsJsonAsync(
            "/api/Product",
            new CreateProductRequest
            {
                ProductCode = " BOOK-001 ",
                CategoryId = category.CategoryId,
                ProductName = " Test book ",
                SKU = " BOOK-SKU-001 ",
                Description = " Test description ",
                Price = 19.99m
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var result = await ReadJsonAsync<ProductResponse>(response);

        Assert.NotNull(result);
        Assert.True(result!.ProductId > 0);
        Assert.Equal("BOOK-001", result.ProductCode);
        Assert.Equal("Books", result.CategoryName);
        Assert.Equal(19.99m, result.Price);
    }

    [Fact]
    public async Task PostProduct_WithNonExistingCategory_ReturnsNotFound()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/Product",
            CreateProductRequest(99999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostProduct_WithDuplicateProductCode_ReturnsConflict()
    {
        var category = await SeedCategoryAsync();
        await SeedProductAsync(category.CategoryId);

        var response = await Client.PostAsJsonAsync(
            "/api/Product",
            CreateProductRequest(category.CategoryId));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PostProduct_WithDuplicateSku_ReturnsConflict()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(
            category.CategoryId,
            "BOOK-001",
            "BOOK-SKU-001");

        var request = CreateProductRequest(category.CategoryId);
        request.ProductCode = "BOOK-002";

        var response = await Client.PostAsJsonAsync("/api/Product", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PostProduct_WithNonPositivePrice_ReturnsBadRequest()
    {
        var category = await SeedCategoryAsync();

        var request = CreateProductRequest(category.CategoryId);
        request.Price = 0m;

        var response = await Client.PostAsJsonAsync("/api/Product", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostProduct_WithInvalidModel_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/Product",
            new CreateProductRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // -------------------- PUT PRODUCT TESTS --------------------

    [Fact]
    public async Task PutProduct_WithValidRequest_ReturnsUpdatedProduct()
    {
        var firstCategory = await SeedCategoryAsync("Books");
        var secondCategory = await SeedCategoryAsync("Games");
        var product = await SeedProductAsync(firstCategory.CategoryId);

        var response = await Client.PutAsJsonAsync(
            $"/api/Product/{product.ProductId}",
            new UpdateProductRequest
            {
                ProductCode = "UPDATED-001",
                CategoryId = secondCategory.CategoryId,
                ProductName = "Updated product",
                SKU = "UPDATED-SKU-001",
                Description = "Updated description",
                Price = 25m,
                IsActive = false
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await ReadJsonAsync<ProductResponse>(response);

        Assert.NotNull(result);
        Assert.Equal("UPDATED-001", result!.ProductCode);
        Assert.Equal(secondCategory.CategoryId, result.CategoryId);
        Assert.Equal("Updated product", result.ProductName);
        Assert.Equal("Games", result.CategoryName);
        Assert.False(result.IsActive);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task PutProduct_WithMissingId_ReturnsNotFound()
    {
        var response = await Client.PutAsJsonAsync(
            "/api/Product/99999",
            CreateUpdateRequest(1));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutProduct_WithInvalidCategory_ReturnsNotFound()
    {
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId);

        var response = await Client.PutAsJsonAsync(
            $"/api/Product/{product.ProductId}",
            CreateUpdateRequest(99999));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutProduct_WithDuplicateProductCode_ReturnsConflict()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(
            category.CategoryId,
            "BOOK-001",
            "BOOK-SKU-001");

        var product = await SeedProductAsync(
            category.CategoryId,
            "BOOK-002",
            "BOOK-SKU-002");

        var request = CreateUpdateRequest(category.CategoryId);
        request.ProductCode = "BOOK-001";

        var response = await Client.PutAsJsonAsync(
            $"/api/Product/{product.ProductId}",
            request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PutProduct_WithDuplicateSku_ReturnsConflict()
    {
        var category = await SeedCategoryAsync();

        await SeedProductAsync(
            category.CategoryId,
            "BOOK-001",
            "BOOK-SKU-001");

        var product = await SeedProductAsync(
            category.CategoryId,
            "BOOK-002",
            "BOOK-SKU-002");

        var request = CreateUpdateRequest(category.CategoryId);
        request.ProductCode = "BOOK-003";
        request.SKU = "BOOK-SKU-001";

        var response = await Client.PutAsJsonAsync(
            $"/api/Product/{product.ProductId}",
            request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PutProduct_WithNonPositivePrice_ReturnsBadRequest()
    {
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId);

        var request = CreateUpdateRequest(category.CategoryId);
        request.Price = 0m;

        var response = await Client.PutAsJsonAsync(
            $"/api/Product/{product.ProductId}",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PutProduct_WithInvalidModel_ReturnsBadRequest()
    {
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId);

        var response = await Client.PutAsJsonAsync(
            $"/api/Product/{product.ProductId}",
            new UpdateProductRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // -------------------- DELETE PRODUCT TESTS --------------------

    [Fact]
    public async Task DeleteProduct_WithExistingProduct_ReturnsNoContentAndRemovesProduct()
    {
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId);

        var response = await Client.DeleteAsync(
            $"/api/Product/{product.ProductId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(await FindProductAsync(product.ProductId));
    }

    [Fact]
    public async Task DeleteProduct_WithMissingId_ReturnsNotFound()
    {
        var response = await Client.DeleteAsync("/api/Product/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // -------------------- REQUEST HELPERS --------------------

    private static CreateProductRequest CreateProductRequest(int categoryId) => new()
    {
        ProductCode = "BOOK-001",
        CategoryId = categoryId,
        ProductName = "Test product",
        SKU = "BOOK-SKU-001",
        Description = "Test product description",
        Price = 10m
    };

    private static UpdateProductRequest CreateUpdateRequest(int categoryId) => new()
    {
        ProductCode = "UPDATED-001",
        CategoryId = categoryId,
        ProductName = "Updated product",
        SKU = "UPDATED-SKU-001",
        Description = "Updated description",
        Price = 20m,
        IsActive = true
    };
}
