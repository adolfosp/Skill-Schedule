using Skill_Schedule_API.Application.Projects.Interfaces.Infra;
using Skill_Schedule_API.Domain;
using Skill_Schedule_API.Infra.Contexts;
using Skill_Schedule_API.Infra.Models;

namespace Skill_Schedule_API.Infra.Projects;

internal sealed class ProjectInfra : IProjectInfra
{
    private readonly DatabaseContext _databaseContext;

    public ProjectInfra(DatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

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
}
