using Skill_Schedule_API.Domain;

namespace Skill_Schedule_API.Application.Projects.Interfaces.Infra;

public interface IProjectInfra
{
    Task CreateProjectAsync(Project project, CancellationToken cancellationToken = default);
}
