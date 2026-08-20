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

    public async Task<ProjectModel?> GetProjectByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Projects.TagWith("GetProjectByNameAsync")
                                              .Where(p => p.Name == name).FirstOrDefaultAsync(cancellationToken);
    }
}
