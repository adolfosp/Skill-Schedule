using Microsoft.EntityFrameworkCore;
using SkillScheduleAPI.Application.Projects.Interfaces.Infra;
using SkillScheduleAPI.Application.Projects.Models;
using SkillScheduleAPI.Domain;
using SkillScheduleAPI.Infra.Contexts;

namespace SkillScheduleAPI.Infra.Projects;

internal sealed class ProjectInfra(DatabaseContext databaseContext) : IProjectInfra
{
    private readonly DatabaseContext _databaseContext = databaseContext;

    public async Task CreateProjectAsync(Project project, CancellationToken cancellationToken = default)
    {
        ProjectModel projectModel = new(
            project.IdProject,
            project.Technologies,
            project.Priority,
            project.Status,
            project.Description,
            project.InitialDate,
            project.Deadline,
            project.Tags,
            project.MinutesByWeek,
            project.Name);

        _ = await _databaseContext.Projects.AddAsync(projectModel, cancellationToken);
        _ = await _databaseContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
    {
        int resultado = await _databaseContext.Projects.Where(p => p.IdProject == id)
                                            .ExecuteDeleteAsync(cancellationToken);
        return resultado > 0;
    }

    public async Task<ProjectModel?> GetProjectByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Projects.TagWith("GetProjectByNameAsync")
                                              .Where(p => p.Name == name).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ProjectModel> UpdateProjectAsync(Project project, CancellationToken cancellationToken = default)
    {
        ProjectModel projectModel = new(
            project.IdProject,
            project.Technologies,
            project.Priority,
            project.Status,
            project.Description,
            project.InitialDate,
            project.Deadline,
            project.Tags,
            project.MinutesByWeek,
            project.Name);

        _ = await _databaseContext.Projects.Where(p => p.IdProject == project.IdProject)
                                           .ExecuteUpdateAsync(s => s.SetProperty(p => p.Technologies, projectModel.Technologies)
                                                                     .SetProperty(p => p.Priority, projectModel.Priority)
                                                                     .SetProperty(p => p.Status, projectModel.Status)
                                                                     .SetProperty(p => p.Description, projectModel.Description)
                                                                     .SetProperty(p => p.InitialDate, projectModel.InitialDate)
                                                                     .SetProperty(p => p.Deadline, projectModel.Deadline)
                                                                     .SetProperty(p => p.Tags, projectModel.Tags)
                                                                     .SetProperty(p => p.MinutesByWeek, projectModel.MinutesByWeek)
                                                                     .SetProperty(p => p.Name, projectModel.Name),
                                                 cancellationToken);
        return projectModel;
    }
}
