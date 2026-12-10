
using System.Net;
using System.Net.Http.Json;
using ECommerceProject.DTOs.Category;

namespace ECommerceProject.IntegrationTests;

public sealed class CategoryApiTests : ApiTestBase
{
    public CategoryApiTests(TestApplicationFactory factory)
        : base(factory)
    {
        AuthenticateAs("Admin");
    }

    // -------------------- GET CATEGORY TESTS --------------------

    [Fact]
    public async Task GetCategories_WhenEmpty_ReturnsOkAndEmptyCollection()
    {
        var response = await Client.GetAsync("/api/Category");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var categories = await ReadJsonAsync<List<CategoryResponse>>(response);

        Assert.NotNull(categories);
        Assert.Empty(categories!);
    }

    [Fact]
    public async Task GetCategories_ReturnsPersistedCategories()
    {
        await SeedCategoryAsync("Books");
        await SeedCategoryAsync("Games");

        var response = await Client.GetAsync("/api/Category");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var categories = await ReadJsonAsync<List<CategoryResponse>>(response);

        Assert.NotNull(categories);
        Assert.Equal(2, categories!.Count);
        Assert.Contains(categories, category => category.CategoryName == "Books");
        Assert.Contains(categories, category => category.CategoryName == "Games");
    }

    [Fact]
    public async Task GetCategory_WithExistingId_ReturnsOkAndDetails()
    {
        var category = await SeedCategoryAsync();

        var response = await Client.GetAsync($"/api/Category/{category.CategoryId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await ReadJsonAsync<CategoryResponse>(response);

        Assert.NotNull(result);
        Assert.Equal(category.CategoryId, result!.CategoryId);
        Assert.Equal("Books", result.CategoryName);
    }

    [Fact]
    public async Task GetCategory_WithMissingId_ReturnsNotFound()
    {
        var response = await Client.GetAsync("/api/Category/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // -------------------- POST CATEGORY TESTS --------------------

    [Fact]
    public async Task PostCategory_WithValidRequest_ReturnsCreatedAndLocation()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/Category",
            new CreateCategoryRequest
            {
                CategoryName = "  Books ",
                Description = "  Reading materials  "
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var result = await ReadJsonAsync<CategoryResponse>(response);

        Assert.NotNull(result);
        Assert.True(result!.CategoryId > 0);
        Assert.Equal("Books", result.CategoryName);
        Assert.Equal("Reading materials", result.Description);
    }

    [Fact]
    public async Task PostCategory_WithDuplicateName_ReturnsConflict()
    {
        await SeedCategoryAsync("Books");

        var response = await Client.PostAsJsonAsync(
            "/api/Category",
            new CreateCategoryRequest
            {
                CategoryName = "Books",
                Description = "Duplicate"
            });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PostCategory_WithInvalidModel_ReturnsBadRequest()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/Category",
            new CreateCategoryRequest
            {
                CategoryName = string.Empty,
                Description = string.Empty
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // -------------------- PUT CATEGORY TESTS --------------------

    [Fact]
    public async Task PutCategory_WithValidRequest_ReturnsUpdatedCategory()
    {
        var category = await SeedCategoryAsync();

        var response = await Client.PutAsJsonAsync(
            $"/api/Category/{category.CategoryId}",
            new UpdateCategoryRequest
            {
                CategoryName = "Updated Books",
                Description = "Updated description",
                IsActive = false
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await ReadJsonAsync<CategoryResponse>(response);

        Assert.NotNull(result);
        Assert.Equal("Updated Books", result!.CategoryName);
        Assert.Equal("Updated description", result.Description);
        Assert.False(result.IsActive);
    }

    [Fact]
    public async Task PutCategory_WithMissingId_ReturnsNotFound()
    {
        var response = await Client.PutAsJsonAsync(
            "/api/Category/99999",
            new UpdateCategoryRequest
            {
                CategoryName = "Updated",
                Description = "Description"
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PutCategory_WithDuplicateName_ReturnsConflict()
    {
        await SeedCategoryAsync("Books");
        var category = await SeedCategoryAsync("Games");

        var response = await Client.PutAsJsonAsync(
            $"/api/Category/{category.CategoryId}",
            new UpdateCategoryRequest
            {
                CategoryName = "Books",
                Description = "Description"
            });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task PutCategory_WithInvalidModel_ReturnsBadRequest()
    {
        var category = await SeedCategoryAsync();

        var response = await Client.PutAsJsonAsync(
            $"/api/Category/{category.CategoryId}",
            new UpdateCategoryRequest
            {
                CategoryName = string.Empty,
                Description = string.Empty
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // -------------------- DELETE CATEGORY TESTS --------------------

    [Fact]
    public async Task DeleteCategory_WithNoProducts_ReturnsNoContent()
    {
        var category = await SeedCategoryAsync();

        var response = await Client.DeleteAsync(
            $"/api/Category/{category.CategoryId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await Client.GetAsync(
            $"/api/Category/{category.CategoryId}");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteCategory_WithMissingId_ReturnsNotFound()
    {
        var response = await Client.DeleteAsync("/api/Category/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteCategory_WithProducts_ReturnsConflict()
    {
        var category = await SeedCategoryAsync();
        await SeedProductAsync(category.CategoryId);

        var response = await Client.DeleteAsync(
            $"/api/Category/{category.CategoryId}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
