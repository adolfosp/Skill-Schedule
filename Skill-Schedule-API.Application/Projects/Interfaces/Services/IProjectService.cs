using SkillScheduleAPI.Application.Common;
using SkillScheduleAPI.Contracts;

namespace SkillScheduleAPI.Application.Projects.Interfaces.Services;

public interface IProjectService
{
    Task<Result> CreateProjectAsync(ProjectDto projectDto, CancellationToken cancellationToken = default);
    Task<Result> DeleteProjectAsync(int id, CancellationToken cancellationToken = default);
    Task<Result> ListProjectByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<Result> UpdateProjectAsync(ProjectDto projectDto, CancellationToken cancellationToken = default);
    Task<Result> ListProjectsAsync(PaginationQuery pagedResult, CancellationToken cancellationToken = default);
}
