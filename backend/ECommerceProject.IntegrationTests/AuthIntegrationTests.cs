
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using ECommerceProject.Data;
using ECommerceProject.DTOs.Auth;
using ECommerceProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceProject.IntegrationTests;

public sealed class AuthIntegrationTests : ApiTestBase
{
    private const string Password = "Password123!";
    private const string AdminEmail = "admin@example.com";

    public AuthIntegrationTests(TestApplicationFactory factory)
        : base(factory)
    {
    }

    // 1. Registration with valid details
    [Fact]
    public async Task Register_WithValidRequest_ReturnsSuccessAndCustomerRole()
    {
        const string email = "registered@example.com";

        var response = await RegisterAsync(email);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Expected OK but received {response.StatusCode}: {responseBody}");

        var result = await ReadJsonAsync<RegisterResponse>(response);

        Assert.NotNull(result);
        Assert.Equal("Customer", result!.Role);

        using var scope = Factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        var roles = await userManager.GetRolesAsync(user!);

        Assert.Contains("Customer", roles);
    }

    // 2. Registration with duplicate email
    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsBadRequest()
    {
        const string email = "duplicate@example.com";

        await RegisterAsync(email);

        var response = await RegisterAsync(email);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // 3. Login with valid credentials
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsJwtToken()
    {
        const string email = "login@example.com";

        await RegisterAsync(email);

        var response = await Client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequest
            {
                Email = email,
                Password = Password
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await ReadJsonAsync<LoginResponse>(response);

        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result!.Token));
    }

    // 4. Login with invalid credentials
    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequest
            {
                Email = "missing@example.com",
                Password = Password
            });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // 5. JWT contains correct identity and role claims
    [Fact]
    public async Task LoginToken_ContainsExpectedClaims()
    {
        const string email = "claims@example.com";

        await RegisterAsync(email);

        var token = await LoginAndGetTokenAsync(email, Password);

        using var scope = Factory.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == ClaimTypes.NameIdentifier &&
            claim.Value == user!.Id);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == ClaimTypes.Email &&
            claim.Value == email);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == "UserCode" &&
            claim.Value == user!.UserCode);

        Assert.Contains(jwt.Claims, claim =>
            claim.Type == ClaimTypes.Role &&
            claim.Value == "Customer");
    }

    // 6. Customer cannot access Admin endpoints
    [Fact]
    public async Task CustomerToken_CannotAccessAdminEndpoint()
    {
        const string email = "customer-admin@example.com";

        await RegisterAsync(email);

        var token = await LoginAndGetTokenAsync(email, Password);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/Admin/Customers");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // 7. Admin can access Admin endpoints
    [Fact]
    public async Task AdminToken_CanAccessAdminEndpoint()
    {
        await CreateAdminAsync();

        var token = await LoginAndGetTokenAsync(AdminEmail, Password);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/Admin/Customers");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // Helper: Register customer
    private async Task<HttpResponseMessage> RegisterAsync(string email)
    {
        return await Client.PostAsJsonAsync(
            "/api/Auth/register",
            new RegisterRequest
            {
                Email = email,
                Password = Password,
                ConfirmPassword = Password
            });
    }

    // Helper: Login and retrieve JWT
    private async Task<string> LoginAndGetTokenAsync(
        string email,
        string password)
    {
        var response = await Client.PostAsJsonAsync(
            "/api/Auth/login",
            new LoginRequest
            {
                Email = email,
                Password = password
            });

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.OK,
            $"Login failed: {response.StatusCode}: {responseBody}");

        var result = await ReadJsonAsync<LoginResponse>(response);

        Assert.NotNull(result);

        return result!.Token;
    }

    // Helper: Create Admin account for authorization test
    private async Task CreateAdminAsync()
    {
        using var scope = Factory.Services.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole("Admin"));

            Assert.True(roleResult.Succeeded);
        }

        var existingAdmin = await userManager.FindByEmailAsync(AdminEmail);

        if (existingAdmin != null)
        {
            if (!await userManager.IsInRoleAsync(existingAdmin, "Admin"))
            {
                var assignment = await userManager.AddToRoleAsync(
                    existingAdmin, "Admin");

                Assert.True(assignment.Succeeded);
            }

            return;
        }

        var admin = new ApplicationUser
        {
            UserCode = "ADM001",
            Email = AdminEmail,
            UserName = AdminEmail,
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(admin, Password);

        Assert.True(
            createResult.Succeeded,
            string.Join(" ", createResult.Errors.Select(e => e.Description)));

        var roleAssignment = await userManager.AddToRoleAsync(admin, "Admin");

        Assert.True(roleAssignment.Succeeded);
    }
}
