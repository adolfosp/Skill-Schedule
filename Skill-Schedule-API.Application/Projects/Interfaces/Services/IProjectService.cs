using Skill_Schedule_API.Application.Common;
using Skill_Schedule_API.Domain;

namespace Skill_Schedule_API.Application.Projects.Interfaces.Services;

public interface IProjectService
{
    Task<Result> CreateProjectAsync(Project project, CancellationToken cancellationToken = default);
}
