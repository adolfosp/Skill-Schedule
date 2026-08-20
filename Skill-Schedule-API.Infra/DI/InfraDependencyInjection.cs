using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkillScheduleAPI.Application.Projects.Interfaces.Infra;
using SkillScheduleAPI.Infra.Contexts;
using SkillScheduleAPI.Infra.Projects;

namespace SkillScheduleAPI.Infra.DI;

public static class InfraDependencyInjection
{
    public static void AddInfraDependencyInjection(
        this IServiceCollection services,
        string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string was not configured. " +
                "Set 'ConnectionStrings:skillschedule' or the 'POSTGRES_URI' environment variable.");
        }

        _ = services.AddDbContext<DatabaseContext>(options =>
        {
            _ = options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                _ = npgsqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorCodesToAdd: null);

                _ = npgsqlOptions.CommandTimeout(60);
            });
        });

        _ = services.AddScoped<IProjectInfra, ProjectInfra>();
    }

    public static async Task MigrateDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        DatabaseContext databaseContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

        await databaseContext.Database.MigrateAsync(cancellationToken);
    }
}
