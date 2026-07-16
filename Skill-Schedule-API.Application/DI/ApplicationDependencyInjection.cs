using Microsoft.Extensions.DependencyInjection;
using Skill_Schedule_API.Application.Projects.Interfaces.Services;
using Skill_Schedule_API.Application.Projects.Services;

namespace Skill_Schedule_API.Application.DI;

public static class ApplicationDependencyInjection
{
    public static void AddApplicationDependencyInjection(
        this IServiceCollection services)
    {
        _ = services.AddScoped<IProjectService, ProjectService>();
    }
}

