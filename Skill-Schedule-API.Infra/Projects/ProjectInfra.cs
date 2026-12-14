using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using SkillScheduleAPI.Application.Projects.Interfaces.Infra;
using SkillScheduleAPI.Application.Projects.Models;
using SkillScheduleAPI.Contracts;
using SkillScheduleAPI.Domain;
using SkillScheduleAPI.Infra.Contexts;

namespace SkillScheduleAPI.Infra.Projects;

internal sealed class ProjectInfra(DatabaseContext databaseContext) : IProjectInfra
{
    private readonly DatabaseContext _databaseContext = databaseContext;

    public async Task<ProjectModel> CreateProjectAsync(Project project, CancellationToken cancellationToken = default)
    {
        DateTime now = DateTime.UtcNow;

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
            project.Name,
            CreatedAt: now,
            UpdatedAt: now,
            Active: true);

        _ = await _databaseContext.Projects.AddAsync(projectModel, cancellationToken);
        _ = await _databaseContext.SaveChangesAsync(cancellationToken);

        return projectModel;
    }

    public async Task<bool> DeleteProjectByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        int resultado = await _databaseContext.Projects.TagWith("DeleteProjectByIdAsync")
                                                       .Where(p => p.IdProject == id)
                                                       .ExecuteUpdateAsync(s => s.SetProperty(p => p.Active, false)
                                                                                 .SetProperty(p => p.UpdatedAt, DateTime.UtcNow),
                                                                           cancellationToken);
        return resultado > 0;
    }

    public async Task<ProjectModel?> GetProjectByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _databaseContext.Projects.TagWith("GetProjectByNameAsync")
                                              .Where(p => p.Name == name).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResult<ProjectModel?>> GetProjectsByPaginationAsync(PaginationQuery paginationQuery, CancellationToken cancellationToken = default)
    {
        int totalRecords = await _databaseContext.Projects.CountAsync(cancellationToken);
        int totalPages = (int)Math.Ceiling((decimal)totalRecords / paginationQuery.PageSize);

        ReadOnlyCollection<ProjectModel?> results = await _databaseContext.Projects.TagWith("GetProjectsByPaginationAsync")
                                     .Skip((paginationQuery.PageNumber) * paginationQuery.PageSize)
                                     .Take(paginationQuery.PageSize)
                                     .ToListAsync(cancellationToken)
                                     .ContinueWith(t => new ReadOnlyCollection<ProjectModel?>(t.Result), cancellationToken);

        return new PagedResult<ProjectModel?>(Items: results, PageNumber: paginationQuery.PageNumber, PageSize: paginationQuery.PageSize, TotalRecords: totalRecords);
    }

    public async Task<ProjectModel?> UpdateProjectByIdAsync(Project project, CancellationToken cancellationToken = default)
    {
        _ = await _databaseContext.Projects.TagWith("UpdateProjectByIdAsync").Where(p => p.IdProject == project.IdProject)
                                           .ExecuteUpdateAsync(s => s.SetProperty(p => p.Technologies, project.Technologies)
                                                                     .SetProperty(p => p.Priority, project.Priority)
                                                                     .SetProperty(p => p.Status, project.Status)
                                                                     .SetProperty(p => p.Description, project.Description)
                                                                     .SetProperty(p => p.InitialDate, project.InitialDate)
                                                                     .SetProperty(p => p.Deadline, project.Deadline)
                                                                     .SetProperty(p => p.Tags, project.Tags)
                                                                     .SetProperty(p => p.MinutesByWeek, project.MinutesByWeek)
                                                                     .SetProperty(p => p.Name, project.Name)
                                                                     .SetProperty(p => p.UpdatedAt, DateTime.UtcNow),
                                                 cancellationToken);

        return await _databaseContext.Projects.TagWith("UpdateProjectByIdAsync")
                                              .AsNoTracking()
                                              .FirstOrDefaultAsync(p => p.IdProject == project.IdProject, cancellationToken);
    }
}
