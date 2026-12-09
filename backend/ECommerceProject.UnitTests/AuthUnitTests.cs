
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ECommerceProject.Configurations;
using ECommerceProject.Data;
using ECommerceProject.DTOs.Auth;
using ECommerceProject.Interfaces.Services;
using ECommerceProject.Models;
using ECommerceProject.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Data.Sqlite;
using Moq;

namespace ECommerceProject.UnitTests;

public sealed class AuthUnitTests
{
    private const string Password = "Password123!";

    [Fact]
    public async Task RegisterAsync_WithValidDetails_CreatesCustomerAndReturnsResponse()
    {
        var userManager = CreateUserManager();
        using var context = CreateContext(Array.Empty<ApplicationUser>());
        var jwtService = new Mock<IJwtTokenService>();
        ApplicationUser? createdUser = null;

        userManager
            .Setup(manager => manager.FindByEmailAsync("new@example.com"))
            .ReturnsAsync((ApplicationUser?)null);

        userManager
            .Setup(manager => manager.CreateAsync(
                It.IsAny<ApplicationUser>(), Password))
            .Callback<ApplicationUser, string>((user, _) =>
            {
                user.Id = "user-1";
                createdUser = user;
            })
            .ReturnsAsync(IdentityResult.Success);

        userManager
            .Setup(manager => manager.AddToRoleAsync(
                It.IsAny<ApplicationUser>(), "Customer"))
            .ReturnsAsync(IdentityResult.Success);

        var service = new AuthService(
            userManager.Object,
            context.Context,
            jwtService.Object);

        var result = await service.RegisterAsync(new RegisterRequest
        {
            Email = "new@example.com",
            Password = Password,
            ConfirmPassword = Password
        });

        Assert.NotNull(createdUser);
        Assert.Equal(createdUser!.UserCode, result.UserCode);
        Assert.Equal("new@example.com", result.Email);
        Assert.Equal("Customer", result.Role);

        userManager.Verify(manager => manager.CreateAsync(
            It.Is<ApplicationUser>(user =>
                user.Email == "new@example.com" &&
                user.UserName == "new@example.com"),
            Password), Times.Once);

        userManager.Verify(manager => manager.AddToRoleAsync(
            createdUser, "Customer"), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailExists_ThrowsInvalidOperationException()
    {
        var userManager = CreateUserManager();
        using var context = CreateContext(Array.Empty<ApplicationUser>());

        var existingUser = new ApplicationUser
        {
            Id = "existing",
            Email = "existing@example.com"
        };

        userManager
            .Setup(manager => manager.FindByEmailAsync(existingUser.Email))
            .ReturnsAsync(existingUser);

        var service = new AuthService(
            userManager.Object,
            context.Context,
            Mock.Of<IJwtTokenService>());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(new RegisterRequest
            {
                Email = existingUser.Email!,
                Password = Password,
                ConfirmPassword = Password
            }));

        Assert.Contains(
            "already exists",
            exception.Message,
            StringComparison.OrdinalIgnoreCase);

        userManager.Verify(manager => manager.CreateAsync(
            It.IsAny<ApplicationUser>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenUserCreationFails_ThrowsIdentityError()
    {
        var userManager = CreateUserManager();
        using var context = CreateContext(Array.Empty<ApplicationUser>());

        userManager
            .Setup(manager => manager.FindByEmailAsync("invalid@example.com"))
            .ReturnsAsync((ApplicationUser?)null);

        userManager
            .Setup(manager => manager.CreateAsync(
                It.IsAny<ApplicationUser>(),
                It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordTooShort",
                Description = "Password is too short."
            }));

        var service = new AuthService(
            userManager.Object,
            context.Context,
            Mock.Of<IJwtTokenService>());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(new RegisterRequest
            {
                Email = "invalid@example.com",
                Password = Password,
                ConfirmPassword = Password
            }));

        Assert.Contains("Password is too short", exception.Message);

        userManager.Verify(manager => manager.AddToRoleAsync(
            It.IsAny<ApplicationUser>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsResponseAndGeneratesToken()
    {
        var user = new ApplicationUser
        {
            Id = "user-1",
            Email = "login@example.com",
            UserName = "login@example.com",
            UserCode = "U250"
        };

        var userManager = CreateUserManager();
        var jwtService = new Mock<IJwtTokenService>();

        using var context = CreateContext(Array.Empty<ApplicationUser>());

        userManager
            .Setup(manager => manager.FindByEmailAsync(user.Email))
            .ReturnsAsync(user);

        userManager
            .Setup(manager => manager.CheckPasswordAsync(user, Password))
            .ReturnsAsync(true);

        userManager
            .Setup(manager => manager.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Customer" });

        jwtService
            .Setup(service => service.GenerateToken(
                user,
                It.Is<IList<string>>(roles =>
                    roles.Count == 1 && roles[0] == "Customer")))
            .Returns(("token-value", DateTime.UtcNow.AddMinutes(30)));

        var service = new AuthService(
            userManager.Object,
            context.Context,
            jwtService.Object);

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = user.Email!,
            Password = Password
        });

        Assert.NotNull(result);
        Assert.Equal("token-value", result!.Token);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal("Customer", result.Role);

        jwtService.Verify(tokenService => tokenService.GenerateToken(
            user,
            It.Is<IList<string>>(roles => roles.Contains("Customer"))),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithIncorrectPassword_ReturnsNullAndDoesNotGenerateToken()
    {
        var user = new ApplicationUser
        {
            Email = "login@example.com"
        };

        var userManager = CreateUserManager();
        var jwtService = new Mock<IJwtTokenService>();

        using var context = CreateContext(Array.Empty<ApplicationUser>());

        userManager
            .Setup(manager => manager.FindByEmailAsync(user.Email))
            .ReturnsAsync(user);

        userManager
            .Setup(manager => manager.CheckPasswordAsync(
                user, "wrong-password"))
            .ReturnsAsync(false);

        var service = new AuthService(
            userManager.Object,
            context.Context,
            jwtService.Object);

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = user.Email!,
            Password = "wrong-password"
        });

        Assert.Null(result);

        userManager.Verify(manager => manager.GetRolesAsync(
            It.IsAny<ApplicationUser>()), Times.Never);

        jwtService.Verify(tokenService => tokenService.GenerateToken(
            It.IsAny<ApplicationUser>(),
            It.IsAny<IList<string>>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenUserDoesNotExist_ReturnsNull()
    {
        var userManager = CreateUserManager();
        var jwtService = new Mock<IJwtTokenService>();

        using var context = CreateContext(Array.Empty<ApplicationUser>());

        userManager
            .Setup(manager => manager.FindByEmailAsync("missing@example.com"))
            .ReturnsAsync((ApplicationUser?)null);

        var service = new AuthService(
            userManager.Object,
            context.Context,
            jwtService.Object);

        var result = await service.LoginAsync(new LoginRequest
        {
            Email = "missing@example.com",
            Password = Password
        });

        Assert.Null(result);

        userManager.Verify(manager => manager.CheckPasswordAsync(
            It.IsAny<ApplicationUser>(),
            It.IsAny<string>()), Times.Never);

        jwtService.Verify(tokenService => tokenService.GenerateToken(
            It.IsAny<ApplicationUser>(),
            It.IsAny<IList<string>>()), Times.Never);
    }

    [Fact]
    public void JwtTokenService_GeneratesTokenWithExpectedClaimsAndSettings()
    {
        var settings = new JwtSettings
        {
            Issuer = "ECommerceProject.Tests",
            Audience = "ECommerceProject.Tests.Client",
            SecretKey = "test-only-secret-key-with-sufficient-length-2026",
            ExpiryMinutes = 45
        };

        var user = new ApplicationUser
        {
            Id = "user-42",
            Email = "jwt@example.com",
            UserCode = "U420"
        };

        var service = new JwtTokenService(Options.Create(settings));

        var before = DateTime.UtcNow;

        var result = service.GenerateToken(
            user,
            new List<string> { "Customer" });

        var after = DateTime.UtcNow;

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Equal(settings.Issuer, token.Issuer);
        Assert.Equal(settings.Audience, token.Audiences.Single());

        Assert.Equal(
            user.Id,
            token.Claims.Single(
                claim => claim.Type == ClaimTypes.NameIdentifier).Value);

        Assert.Equal(
            user.Email,
            token.Claims.Single(
                claim => claim.Type == ClaimTypes.Email).Value);

        Assert.Equal(
            user.UserCode,
            token.Claims.Single(
                claim => claim.Type == "UserCode").Value);

        Assert.Equal(
            "Customer",
            token.Claims.Single(
                claim => claim.Type == ClaimTypes.Role).Value);

        Assert.InRange(
            result.ExpiresAt,
            before.AddMinutes(settings.ExpiryMinutes),
            after.AddMinutes(settings.ExpiryMinutes));

        // JWT ValidTo has whole-second precision.
        Assert.InRange(
            token.ValidTo,
            before.AddMinutes(settings.ExpiryMinutes).AddSeconds(-1),
            after.AddMinutes(settings.ExpiryMinutes).AddSeconds(1));
    }

    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();

        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);
    }

    private static TestContext CreateContext(
        IEnumerable<ApplicationUser> users)
    {
        var connection = new SqliteConnection("Data Source=:memory:");

        connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new ApplicationDbContext(options);

        context.Database.EnsureCreated();

        context.Users.AddRange(users);
        context.SaveChanges();

        return new TestContext(context, connection);
    }

    private sealed class TestContext : IDisposable
    {
        public ApplicationDbContext Context { get; }

        private readonly SqliteConnection _connection;

        public TestContext(
            ApplicationDbContext context,
            SqliteConnection connection)
        {
            Context = context;
            _connection = connection;
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
