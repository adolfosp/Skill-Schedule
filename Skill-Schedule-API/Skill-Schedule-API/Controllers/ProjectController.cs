using Microsoft.AspNetCore.Mvc;
using SkillScheduleAPI.Application.Common;
using SkillScheduleAPI.Application.Projects.Interfaces.Services;
using SkillScheduleAPI.Contracts;

namespace SkillScheduleAPI.Controllers;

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
        Result result = await _projectService.CreateProjectAsync(dto, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { result.Message, result.Data });
        }

        return CreatedAtAction(actionName: nameof(ListProjectByNameAsync), routeValues: new { name = dto.Name }, new { result.Message, result.Data });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProjectAsync(int id, CancellationToken cancellationToken)
    {
        Result result = await _projectService.DeleteProjectAsync(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return BadRequest(new { result.Message });
        }

        return NoContent();
    }

    [HttpGet("{name}")]
    [ActionName(nameof(ListProjectByNameAsync))]

    public async Task<IActionResult> ListProjectByNameAsync([FromRoute] string name, CancellationToken cancellationToken)
    {
        Result result = await _projectService.ListProjectByNameAsync(name, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(new { result.Message });
        }
        return Ok(result.Data);
    }

    [HttpPatch]
    public async Task<IActionResult> UpdateProjectAsync([FromBody] ProjectDto projectDto, CancellationToken cancellationToken)
    {
        Result result = await _projectService.UpdateProjectAsync(projectDto, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(new { result.Message });
        }
        return Ok(result.Data);

    }

    [HttpGet("paged")]
    public async Task<IActionResult> ListProjectsAsync([FromQuery] PaginationQuery pagedResult)
    {

        Result result = await _projectService.ListProjectsAsync(pagedResult);

        if (!result.IsSuccess)
            return BadRequest(new { result.Message });

        return Ok(result.Data);
    }
}
