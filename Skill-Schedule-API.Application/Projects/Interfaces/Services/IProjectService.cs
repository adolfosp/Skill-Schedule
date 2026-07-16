using Skill_Schedule_API.Domain;

namespace Skill_Schedule_API.Application.Projects.Interfaces.Services;

public interface IProjectService
{
    Task CreateProjectAsync(Project project, CancellationToken cancellationToken = default);
}
