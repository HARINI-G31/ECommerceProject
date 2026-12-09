using Microsoft.Extensions.Configuration;
using ECommerceProject.Data;
using ECommerceProject.Configurations;
using Microsoft.AspNetCore.Identity;
using ECommerceProject.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace ECommerceProject.IntegrationTests;

public sealed class TestApplicationFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? _connection;

    // -------------------- TEST DATABASE CONFIGURATION --------------------

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:Issuer"] = "ECommerceProject.Tests",
                ["JwtSettings:Audience"] = "ECommerceProject.Tests.Client",
                ["JwtSettings:SecretKey"] = "test-secret-key-for-ecommerce-project-jwt-2026",
                ["JwtSettings:ExpiryMinutes"] = "60"
            });
        });

        builder.ConfigureServices(services =>
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            // Remove the original SQL Server DbContext registrations.
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            // Register SQLite for integration tests only.
            services.AddSingleton(_connection);

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlite(_connection);
            });
        });
    }

    // -------------------- DATABASE INITIALIZATION --------------------

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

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

        return host;
    }

    // -------------------- RESOURCE CLEANUP --------------------

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection?.Dispose();
        }
    }
}
