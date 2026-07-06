using Fitko.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Fitko.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFitkoData(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var connectionString = configuration.GetConnectionString("FitkoDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'FitkoDatabase' is required.");
        }

        connectionString = ResolveSqlitePath(connectionString, contentRootPath);

        services.AddDbContext<FitkoDbContext>(options =>
            options.UseSqlite(connectionString));

        return services;
    }

    private static string ResolveSqlitePath(string connectionString, string contentRootPath)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString);

        if (!string.IsNullOrWhiteSpace(builder.DataSource) &&
            !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.GetFullPath(Path.Combine(contentRootPath, builder.DataSource));
        }

        return builder.ConnectionString;
    }
}
