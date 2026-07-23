using Microsoft.AspNetCore.Mvc;
using Skill_Schedule_API.Application.Common;
using Skill_Schedule_API.Application.Projects.Interfaces.Services;
using Skill_Schedule_API.Contracts;
using Skill_Schedule_API.Domain;

namespace Skill_Schedule_API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProjectController(IProjectService projectService) : ControllerBase
{
    private readonly IProjectService _projectService = projectService;

    [HttpPost]
    public async Task<IActionResult> CreateProjectAsync(
        [FromBody] ProjectDto dto,
        CancellationToken cancellationToken)
    {
        Project project = new(
            0,
            dto.Technologies,
            dto.Priority,
            dto.Status,
            dto.Description,
            dto.InitialDate,
            dto.Deadline,
            dto.Tags,
            dto.MinutesByWeek,
            dto.Name);

        Result result = await _projectService.CreateProjectAsync(project, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { result.Message });
        }

        return Created();
    }
}
