using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkillScheduleAPI.Application.Projects.Interfaces.Infra;
using SkillScheduleAPI.Infra.Contexts;
using SkillScheduleAPI.Infra.Projects;

namespace SkillScheduleAPI.Infra.DI;

public static class InfraDependencyInjection
{
    public static void AddInfraDependencyInjection(
        this IServiceCollection services)
    {
        string? connectionString = Environment.GetEnvironmentVariable("POSTGRES_URI");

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

        _ = services.AddScoped<IProjectInfra, ProjectInfra>();
    }

}
