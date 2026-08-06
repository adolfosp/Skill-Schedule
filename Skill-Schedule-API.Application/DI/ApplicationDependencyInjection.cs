using Microsoft.Extensions.DependencyInjection;
using SkillScheduleAPI.Application.Projects.Interfaces.Services;
using SkillScheduleAPI.Application.Projects.Services;

namespace SkillScheduleAPI.Application.DI;

public static class ApplicationDependencyInjection
{
    public static void AddApplicationDependencyInjection(
        this IServiceCollection services)
    {
        _ = services.AddScoped<IProjectService, ProjectService>();
    }
}

