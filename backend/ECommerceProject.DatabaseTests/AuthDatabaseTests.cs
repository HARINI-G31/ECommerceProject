using ECommerceProject.Data;
using ECommerceProject.DTOs.Auth;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceProject.DatabaseTests;

public sealed class AuthDatabaseTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _services;

    public AuthDatabaseTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(_connection));
        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        _services = services.BuildServiceProvider();

        using var scope = _services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        roleManager.CreateAsync(new IdentityRole("Customer")).GetAwaiter().GetResult();
    }

    [Fact]
    public async Task RegisterAsync_StoresRegisteredUserInDatabase()
    {
        var response = await RegisterAsync("database@example.com");

        using var scope = _services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(response.Email);

        Assert.NotNull(user);
        Assert.Equal(response.UserCode, user!.UserCode);
        Assert.Equal(response.Email, user.Email);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmailIsRejected()
    {
        await RegisterAsync("duplicate@example.com");

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            RegisterAsync("duplicate@example.com"));

        Assert.Contains("already exists", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RegisterAsync_AssignsCustomerRole()
    {
        var response = await RegisterAsync("role@example.com");

        using var scope = _services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(response.Email);

        Assert.NotNull(user);
        Assert.Contains("Customer", await userManager.GetRolesAsync(user!));
        Assert.Equal("Customer", response.Role);
    }

    [Fact]
    public async Task RegisterAsync_StoresPasswordAsHash()
    {
        const string password = "Password123!";
        var response = await RegisterAsync("hash@example.com", password);

        using var scope = _services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByEmailAsync(response.Email);

        Assert.NotNull(user);
        Assert.NotEqual(password, user!.PasswordHash);
        Assert.NotNull(user.PasswordHash);
        Assert.True(await userManager.CheckPasswordAsync(user, password));
    }

    [Fact]
    public async Task RegisterAsync_GeneratesExpectedCustomerUserCode()
    {
        var response = await RegisterAsync("code@example.com");

        Assert.Equal("U101", response.UserCode);
    }

    public void Dispose()
    {
        _services.Dispose();
        _connection.Dispose();
    }

    private async Task<RegisterResponse> RegisterAsync(
        string email,
        string password = "Password123!")
    {
        using var scope = _services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var service = new AuthService(
            userManager,
            context,
            new NoOpJwtTokenService());

        return await service.RegisterAsync(new RegisterRequest
        {
            Email = email,
            Password = password,
            ConfirmPassword = password
        });
    }

    private sealed class NoOpJwtTokenService : IJwtTokenService
    {
        public (string Token, DateTime ExpiresAt) GenerateToken(
            ApplicationUser user,
            IList<string> roles)
        {
            return (string.Empty, DateTime.UtcNow);
        }
    }
}
