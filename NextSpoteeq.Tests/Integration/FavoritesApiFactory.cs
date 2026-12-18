using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NextSpoteeq.Data;
using NextSpoteeq.Server;

namespace NextSpoteeq.Tests.Integration;

internal sealed class FavoritesApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        _connection.CreateFunction<string, string>("btrim", value => value.Trim());
        _connection.CreateFunction("now", () => DateTimeOffset.UtcNow.ToString("O"));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<NextSpoteeqDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<NextSpoteeqDbContext>>();
            services.RemoveAll<NextSpoteeqDbContext>();
            services.AddSingleton(_connection);
            services.AddDbContext<NextSpoteeqDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    public async Task InitializeDatabaseAsync(
        Func<NextSpoteeqDbContext, CancellationToken, Task> seed,
        CancellationToken cancellationToken = default)
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<NextSpoteeqDbContext>();
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        await seed(dbContext, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
