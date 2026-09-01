namespace SkillScheduleAPI.Contracts;

public record struct ProjectDto(
    string[] Technologies,
    int Priority,
    string[] Status,
    string Description,
    DateTime InitialDate,
    DateTime Deadline,
    string[] Tags,
    int MinutesByWeek,
    string Name
);
