using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Skill_Schedule_API.Infra.Contexts;

namespace Skill_Schedule_API.Infra.DI;

public static class InfraDependencyInjection
{
    public static void AddInfraDependencyInjection(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        ArgumentNullException.ThrowIfNullOrEmpty(connectionString);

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
    }

}
