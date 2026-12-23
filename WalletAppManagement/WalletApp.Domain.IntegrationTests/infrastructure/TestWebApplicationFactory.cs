using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using WalletApp.EFCore.Sqlite;
using Microsoft.Data.Sqlite;
using WalletApp.Domain.DataContracts;
using WalletApp.Domain.Entities;
using WalletApp.API;


namespace WalletApp.IntegrationTests.Infrastructure;

internal class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName;
    private readonly SqliteConnection _connection;

    public TestWebApplicationFactory()
    {
        _databaseName = $"TestDb_{Guid.NewGuid():N}";
        _connection = new SqliteConnection($"DataSource={_databaseName};Mode=Memory;Cache=Shared");
        _connection.Open(); // Keep connection open to maintain in-memory database
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the existing database context registration
            services.RemoveAll(typeof(DbContextOptions<WalletProjectDbContext>));
            services.RemoveAll(typeof(WalletProjectDbContext));

            // Add a test database context with shared in-memory SQLite database
            services.AddDbContext<WalletProjectDbContext>(options =>
            {
                options.UseSqlite(_connection)
                       .EnableSensitiveDataLogging(false)
                       .EnableServiceProviderCaching(false);
            });
        });

        // Configure test environment settings
        builder.UseEnvironment("Testing");
        
        // Override configuration for testing
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new[]
            {
                new KeyValuePair<string, string?>("Database:SkipMigrations", "true"),
                new KeyValuePair<string, string?>("Database:Provider", "InMemory"),
                new KeyValuePair<string, string?>("Jwt:Secret", "YourSuperSecretKeyThatIsAtLeast32CharactersLongForSecurity!"),
                new KeyValuePair<string, string?>("Jwt:Issuer", "WalletAuthApi"),
                new KeyValuePair<string, string?>("Jwt:Audience", "WalletAuthApi"),
                new KeyValuePair<string, string?>("https_port", "")
            });
        });
    }

    public WalletProjectDbContext GetDbContext()
    {
        var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<WalletProjectDbContext>();
        
        // Ensure the database is created for this instance
        try
        {
            dbContext.Database.EnsureCreated();
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<TestWebApplicationFactory>>();
            logger.LogError(ex, "Error creating test database");
        }
        
        return dbContext;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _connection?.Close();
            _connection?.Dispose();
        }
        base.Dispose(disposing);
    }
}