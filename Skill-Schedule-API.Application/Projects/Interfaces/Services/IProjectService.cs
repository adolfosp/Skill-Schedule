using Skill_Schedule_API.Application.Common;
using SkillScheduleAPI.Domain;

namespace SkillScheduleAPI.Application.Projects.Interfaces.Services;

public interface IProjectService
{
    Task<Result> CreateProjectAsync(Project project, CancellationToken cancellationToken = default);
}
