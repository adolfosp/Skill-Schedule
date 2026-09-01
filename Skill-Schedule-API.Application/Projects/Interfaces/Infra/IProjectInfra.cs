using SkillScheduleAPI.Application.Projects.Models;
using SkillScheduleAPI.Domain;

namespace SkillScheduleAPI.Application.Projects.Interfaces.Infra;

public interface IProjectInfra
{
    Task CreateProjectAsync(Project project, CancellationToken cancellationToken = default);
    Task<ProjectModel?> GetProjectByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<bool> DeleteProjectAsync(int id, CancellationToken cancellationToken = default);
    Task<ProjectModel> UpdateProjectAsync(Project project, CancellationToken cancellationToken = default);
}
