using Skill_Schedule_API.Application.Projects.Interfaces.Infra;
using Skill_Schedule_API.Application.Projects.Interfaces.Services;
using Skill_Schedule_API.Domain;

namespace Skill_Schedule_API.Application.Projects.Services;

public sealed class ProjectService(IProjectInfra projectInfra) : IProjectService
{
    public Task CreateProjectAsync(Project project, CancellationToken cancellationToken = default)
    {
        return projectInfra.CreateProjectAsync(project, cancellationToken);
    }
}
