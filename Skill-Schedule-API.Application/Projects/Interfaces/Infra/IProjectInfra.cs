using SkillScheduleAPI.Application.Projects.Models;
using SkillScheduleAPI.Contracts;
using SkillScheduleAPI.Domain;

namespace SkillScheduleAPI.Application.Projects.Interfaces.Infra;

public interface IProjectInfra
{
    Task<ProjectModel> CreateProjectAsync(Project project, CancellationToken cancellationToken = default);
    Task<ProjectModel?> GetProjectByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> DeleteProjectByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProjectModel?> UpdateProjectByIdAsync(Project project, CancellationToken cancellationToken = default);
    Task<PagedResult<ProjectModel?>> GetProjectsByPaginationAsync(PaginationQuery paginationQuery, CancellationToken cancellationToken = default);

}
