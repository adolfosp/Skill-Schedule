namespace Skill_Schedule_API.Infra.Models;

internal class ProjectModel
{
    public int IdProject { get; set; }
    public string[] Technologies { get; set; }
    public int Priority { get; set; }
    public string[] Status { get; set; }
    public string Description { get; set; }
    public DateTime InitialDate { get; set; }
    public DateTime Deadline { get; set; }
    public string[] Tags { get; set; }
    public int MinutesByWeek { get; set; }
    public string Name { get; set; }
}
