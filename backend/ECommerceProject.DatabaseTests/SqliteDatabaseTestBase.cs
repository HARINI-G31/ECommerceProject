using ECommerceProject.Data;
using ECommerceProject.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ECommerceProject.DatabaseTests;

public abstract class SqliteDatabaseTestBase : IDisposable
{
    private readonly SqliteConnection _connection;

    protected SqliteDatabaseTestBase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new SqliteTestDbContext(options);
        Context.Database.EnsureCreated();
        Context.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");
    }

    protected ApplicationDbContext Context { get; }

    protected SqliteConnection Connection => _connection;

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }

    private sealed class SqliteTestDbContext : ApplicationDbContext
    {
        public SqliteTestDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Inventory>()
                .Property(inventory => inventory.RowVersion)
                .ValueGeneratedNever();
        }
    }
}
