using Microsoft.Extensions.Logging;
using Skill_Schedule_API.Application.Common;
using SkillScheduleAPI.Application.Common.Extensions.Lists;
using SkillScheduleAPI.Application.Projects.Interfaces.Infra;
using SkillScheduleAPI.Application.Projects.Interfaces.Services;
using SkillScheduleAPI.Application.Projects.Models;
using SkillScheduleAPI.Domain;

namespace SkillScheduleAPI.Application.Projects.Services;

public sealed class ProjectService(IProjectInfra projectInfra, ILogger<ProjectService> logger) : IProjectService
{
    public async Task<Result> CreateProjectAsync(
        Project project,
        CancellationToken cancellationToken = default)
    {
        (bool HasError, List<string> ErrorMessages) = project.IsValid();

        if (HasError)
            return Result.Failure(ErrorMessages.ReduceToOne());

        try
        {
            ProjectModel? existingProject = await projectInfra.GetProjectByNameAsync(project.Name, cancellationToken);

            if (existingProject != null)
                return Result.Failure("Já existe um projeto com esse nome.");

            await projectInfra.CreateProjectAsync(project, cancellationToken);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Houve um erro ao criar o projeto. Mensagem: {Mensagem}", ex.Message);

            return Result.Failure("Houve um erro ao criar o projeto");
        }

        return Result.Success("Projeto criado com sucesso.");
    }
}
