namespace Skill_Schedule_API.Infra.Models;

internal record ProjectModel(int IdProject,
                            string[] Technologies,
                            int Priority,
                            string[] Status,
                            string Description,
                            DateTime InitialDate,
                            DateTime Deadline,
                            string[] Tags,
                            int MinutesByWeek,
                            string Name);
