namespace Skill_Schedule_API.Domain;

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

    public (bool HasError, List<string> ErrorMessages) IsValid()
    {
        List<string> list = [];

        if (InitialDate <= Deadline)
            list.Add($"{nameof(InitialDate)} doesn't be less or equal than {nameof(Deadline)}");

        return (list.Count > 1, list);
    }
}

