namespace SkillScheduleAPI.Domain;

public class Project(
    int idProject,
    string[] technologies,
    int priority,
    string[] status,
    string description,
    DateTime initialDate,
    DateTime deadline,
    string[] tags,
    int minutesByWeek,
    string name)
{
    public int IdProject { get; init; } = idProject;
    public string[] Technologies { get; init; } = technologies;
    public int Priority { get; init; } = priority;
    public string[] Status { get; init; } = status;
    public string Description { get; init; } = description;
    public DateTime InitialDate { get; init; } = initialDate;
    public DateTime Deadline { get; init; } = deadline;
    public string[] Tags { get; init; } = tags;
    public int MinutesByWeek { get; init; } = minutesByWeek;
    public string Name { get; init; } = name;
}

