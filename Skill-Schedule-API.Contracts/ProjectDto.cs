using System.ComponentModel.DataAnnotations;

namespace Skill_Schedule_API.Contracts;

public record struct ProjectDto(
    [property: Required]
    [property: MinLength(1)]
    string[] Technologies,

    [property: Range(1, int.MaxValue)]
    int Priority,

    [property: Required]
    [property: MinLength(1)]
    string[] Status,

    [property: Required]
    [property: MaxLength(255)]
    string Description,

    DateTime InitialDate,

    DateTime Deadline,

    [property: Required]
    [property: MinLength(1)]
    string[] Tags,

    [property: Range(1, int.MaxValue)]
    int MinutesByWeek,

    [property: Required]
    [property: MaxLength(255)]
    string Name);

