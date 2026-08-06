namespace SkillScheduleAPI.Application.Projects.Models;

public record ProjectModel(int IdProject,
                            string[] Technologies,
                            int Priority,
                            string[] Status,
                            string Description,
                            DateTime InitialDate,
                            DateTime Deadline,
                            string[] Tags,
                            int MinutesByWeek,
                            string Name);
