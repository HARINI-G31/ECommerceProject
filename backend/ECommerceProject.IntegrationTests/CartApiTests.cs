using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerceProject.Configurations;
using ECommerceProject.Data;
using ECommerceProject.DTOs.Cart;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ECommerceProject.IntegrationTests;

public sealed class CartApiTests : ApiTestBase
{
    public CartApiTests(TestApplicationFactory factory)
        : base(factory)
    {
    }

    [Fact]
    public async Task CartEndpoints_WithoutAuthentication_ReturnUnauthorized()
    {
        var response = await Client.GetAsync("/api/Cart");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanAddViewUpdateAndRemoveCartItem()
    {
        var user = await CreateCustomerAsync("cart-api@example.com");
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId, "CART-API-001", "CART-API-SKU-001");
        await SeedInventoryAsync(product.ProductId, 10);
        using var addRequest = await CreateAuthorizedRequestAsync(HttpMethod.Post, "/api/Cart/items", user.Id);
        addRequest.Content = JsonContent.Create(new AddCartItemRequest { ProductId = product.ProductId, Quantity = 2 });

        var addResponse = await Client.SendAsync(addRequest);

        Assert.Equal(HttpStatusCode.OK, addResponse.StatusCode);
        var added = await ReadJsonAsync<CartResponse>(addResponse);
        Assert.NotNull(added);
        Assert.Equal(20m, added!.CartTotal);
        Assert.Equal(2, added.Items.Single().Quantity);

        using var viewRequest = await CreateAuthorizedRequestAsync(HttpMethod.Get, "/api/Cart", user.Id);
        var viewResponse = await Client.SendAsync(viewRequest);
        var viewed = await ReadJsonAsync<CartResponse>(viewResponse);
        Assert.Equal(HttpStatusCode.OK, viewResponse.StatusCode);
        Assert.Equal(20m, viewed!.CartSubtotal);

        using var updateRequest = await CreateAuthorizedRequestAsync(
            HttpMethod.Put,
            $"/api/Cart/items/{added.Items.Single().CartItemId}",
            user.Id);
        updateRequest.Content = JsonContent.Create(new UpdateCartItemRequest { Quantity = 3 });
        var updateResponse = await Client.SendAsync(updateRequest);
        var updated = await ReadJsonAsync<CartResponse>(updateResponse);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        Assert.Equal(30m, updated!.CartTotal);

        using var deleteRequest = await CreateAuthorizedRequestAsync(
            HttpMethod.Delete,
            $"/api/Cart/items/{added.Items.Single().CartItemId}",
            user.Id);
        var deleteResponse = await Client.SendAsync(deleteRequest);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task AddingSameProductUpdatesExistingCartItem()
    {
        var user = await CreateCustomerAsync("cart-duplicate-api@example.com");
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId, "CART-API-002", "CART-API-SKU-002");
        await SeedInventoryAsync(product.ProductId, 10);

        await AddItemAsync(user.Id, product.ProductId, 2);
        var response = await AddItemAsync(user.Id, product.ProductId, 3);
        var cart = await ReadJsonAsync<CartResponse>(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Single(cart!.Items);
        Assert.Equal(5, cart.Items[0].Quantity);
    }

    [Fact]
    public async Task CustomerCannotUpdateAnotherCustomersCartItem()
    {
        var owner = await CreateCustomerAsync("cart-owner@example.com");
        var other = await CreateCustomerAsync("cart-other@example.com");
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId, "CART-API-003", "CART-API-SKU-003");
        await SeedInventoryAsync(product.ProductId, 10);
        var addResponse = await AddItemAsync(owner.Id, product.ProductId, 1);
        var cart = await ReadJsonAsync<CartResponse>(addResponse);
        var cartItemId = cart!.Items.Single().CartItemId;

        using var request = await CreateAuthorizedRequestAsync(
            HttpMethod.Put,
            $"/api/Cart/items/{cartItemId}",
            other.Id);
        request.Content = JsonContent.Create(new UpdateCartItemRequest { Quantity = 2 });
        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddItemWithInsufficientStockReturnsConflict()
    {
        var user = await CreateCustomerAsync("cart-stock-api@example.com");
        var category = await SeedCategoryAsync();
        var product = await SeedProductAsync(category.CategoryId, "CART-API-004", "CART-API-SKU-004");
        await SeedInventoryAsync(product.ProductId, 1);

        var response = await AddItemAsync(user.Id, product.ProductId, 2);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task<HttpResponseMessage> AddItemAsync(string userId, int productId, int quantity)
    {
        using var request = await CreateAuthorizedRequestAsync(HttpMethod.Post, "/api/Cart/items", userId);
        request.Content = JsonContent.Create(new AddCartItemRequest { ProductId = productId, Quantity = quantity });
        return await Client.SendAsync(request);
    }

    private async Task<ApplicationUser> CreateCustomerAsync(string email)
    {
        using var scope = Factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = new ApplicationUser { UserName = email, Email = email, UserCode = email.Split('@')[0] };
        var result = await userManager.CreateAsync(user, "Password123!");
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
        await userManager.AddToRoleAsync(user, "Customer");
        return user;
    }

    private async Task SeedInventoryAsync(int productId, int quantity)
    {
        using var scope = Factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var updatedAt = DateTime.UtcNow;
        var rowVersion = new byte[] { 1 };

        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO Inventories (ProductId, QuantityAvailable, UpdatedAt, RowVersion) VALUES ({productId}, {quantity}, {updatedAt}, {rowVersion})");
    }

    private async Task<HttpRequestMessage> CreateAuthorizedRequestAsync(
        HttpMethod method,
        string url,
        string userId)
    {
        using var scope = Factory.Services.CreateScope();
        var settings = scope.ServiceProvider.GetRequiredService<IOptions<JwtSettings>>().Value;
        var tokenService = new JwtTokenService(Options.Create(settings));
        var (token, _) = tokenService.GenerateToken(
            new ApplicationUser { Id = userId, Email = "integration@example.com", UserCode = "U999" },
            ["Customer"]);
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }
}
