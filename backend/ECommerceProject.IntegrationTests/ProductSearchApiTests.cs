using System.Net;
using System.Net.Http.Headers;
using ECommerceProject.DTOs.Product;
using ECommerceProject.Configurations;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ECommerceProject.IntegrationTests;

public sealed class ProductSearchApiTests : ApiTestBase
{
    public ProductSearchApiTests(TestApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task SearchProducts_WithoutAuthentication_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("/api/Product/search");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task SearchProducts_WithInvalidPageSize_ReturnsBadRequest()
    {
        using var request = await CreateAuthorizedRequestAsync(
            "/api/Product/search?pageSize=101");
        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SearchProducts_ReturnsMatchingProducts()
    {
        var category = await SeedCategoryAsync("Phones");
        await SeedProductAsync(category.CategoryId, "PHONE-001", "PHONE-SKU-001");
        using var request = await CreateAuthorizedRequestAsync(
            "/api/Product/search?searchTerm=phone");
        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await ReadJsonAsync<ProductSearchResponse>(response);
        Assert.NotNull(result);
        Assert.Single(result!.Products);
        Assert.Equal("PHONE-001", result.Products[0].ProductCode);
    }

    [Fact]
    public async Task SearchProducts_ReturnsPaginationMetadata()
    {
        var category = await SeedCategoryAsync("Books");
        await SeedProductAsync(category.CategoryId, "BOOK-001", "BOOK-SKU-001");
        using var request = await CreateAuthorizedRequestAsync(
            "/api/Product/search?pageNumber=2&pageSize=10");
        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await ReadJsonAsync<ProductSearchResponse>(response);
        Assert.NotNull(result);
        Assert.Equal(2, result!.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(1, result.TotalRecords);
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(string url)
    {
        using var scope = Factory.Services.CreateScope();
        var settings = scope.ServiceProvider
            .GetRequiredService<IOptions<JwtSettings>>().Value;
        var tokenService = new JwtTokenService(Options.Create(settings));
        var (token, _) = tokenService.GenerateToken(
            new ApplicationUser
            {
                Id = "integration-user",
                Email = "integration@example.com",
                UserCode = "U999"
            },
            new List<string> { "Customer" });

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
