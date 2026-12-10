using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerceProject.Configurations;
using ECommerceProject.Data;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ECommerceProject.IntegrationTests;

public abstract class ApiTestBase : IClassFixture<TestApplicationFactory>, IDisposable
{
    private readonly TestApplicationFactory _factory;

    protected ApiTestBase(TestApplicationFactory factory)
    {
        _factory = factory;
        ResetDatabase();
        Client = factory.CreateClient();
    }

    protected HttpClient Client { get; }

    protected TestApplicationFactory Factory => _factory;

    protected void AuthenticateAs(string role, string userId = "integration-user")
    {
        using var scope = _factory.Services.CreateScope();
        var settings = scope.ServiceProvider
            .GetRequiredService<IOptions<JwtSettings>>().Value;
        var tokenService = new JwtTokenService(Options.Create(settings));
        var (token, _) = tokenService.GenerateToken(
            new ApplicationUser
            {
                Id = userId,
                Email = $"{role.ToLowerInvariant()}@integration.example.com",
                UserCode = $"{role.ToUpperInvariant()}001"
            },
            [role]);

        Client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    protected async Task<Category> SeedCategoryAsync(string name = "Books")
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var category = new Category
        {
            CategoryName = name,
            Description = $"{name} description",
            CreatedAt = DateTime.UtcNow
        };
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }

    protected async Task<Product> SeedProductAsync(int categoryId, string code = "BOOK-001", string sku = "BOOK-SKU-001")
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var product = new Product
        {
            ProductCode = code,
            CategoryId = categoryId,
            ProductName = "Test product",
            SKU = sku,
            Description = "Test product description",
            Price = 10m,
            CreatedAt = DateTime.UtcNow
        };
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return product;
    }

    protected async Task<Product?> FindProductAsync(int productId)
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await context.Products.AsNoTracking().SingleOrDefaultAsync(product => product.ProductId == productId);
    }

    protected static async Task<T?> ReadJsonAsync<T>(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public void Dispose()
    {
        Client.Dispose();
    }

    private void ResetDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
        context.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in new[] { "Customer", "Admin" })
        {
            if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
            {
                roleManager.CreateAsync(new IdentityRole(role))
                    .GetAwaiter()
                    .GetResult();
            }
        }
    }
}
