using SkillScheduleAPI.Contracts;
using SkillScheduleAPI.Domain;

namespace SkillScheduleAPI.Application.Projects.Models;

internal static class Mappers
{
    public static Project ToDomain(this ProjectDto projectDto, int idProject = 0)
    {
        return new Project(
            idProject,
            projectDto.Technologies,
            projectDto.Priority,
            projectDto.Status,
            projectDto.Description,
            projectDto.InitialDate,
            projectDto.Deadline,
            projectDto.Tags,
            projectDto.MinutesByWeek,
            projectDto.Name
        );
    }
}
