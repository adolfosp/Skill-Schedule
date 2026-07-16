namespace Skill_Schedule_API.Domain;

public record Project(int IdProject,
                      string[] Technologies,
                      int Priority,
                      string[] Status,
                      string Description,
                      DateTime InitialDate,
                      DateTime Deadline,
                      string[] Tags,
                      int MinutesByWeek,
                      string Name);


