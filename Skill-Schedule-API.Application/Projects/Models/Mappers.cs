using SkillScheduleAPI.Contracts;
using SkillScheduleAPI.Domain;

namespace SkillScheduleAPI.Application.Projects.Models;

internal static class Mappers
{
    public static Project ToDomain(this ProjectDto projectDto)
    {
        return new Project(
            0,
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
