using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.DatabaseTests;

public sealed class DatabaseConnectivityTests : SqliteDatabaseTestBase
{
    [Fact]
    public async Task SQLite_CanOpenQueryAndPersistEntity()
    {
        Assert.True(await Context.Database.CanConnectAsync());
        Assert.Equal(1, await Context.Database.SqlQueryRaw<int>("SELECT 1 AS Value").SingleAsync());

        var category = new Category
        {
            CategoryName = "Connectivity Category",
            Description = "Connectivity test",
            CreatedAt = DateTime.UtcNow
        };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();

        Assert.Equal(category.CategoryId, (await Context.Categories.SingleAsync()).CategoryId);
    }

    [Fact(Skip = "Opt-in only: set ECOMMERCE_SQLSERVER_TEST_CONNECTION and remove this skip before running against a non-production SQL Server.")]
    public async Task SQLServer_Connectivity_IsOptInAndNonDestructive()
    {
        var connectionString = Environment.GetEnvironmentVariable("ECOMMERCE_SQLSERVER_TEST_CONNECTION") ?? string.Empty;

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;
        await using var context = new ApplicationDbContext(options);

        Assert.True(await context.Database.CanConnectAsync());
        Assert.Equal(1, await context.Database.SqlQueryRaw<int>("SELECT 1 AS Value").SingleAsync());
    }
}
