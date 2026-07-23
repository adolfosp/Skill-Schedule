using Microsoft.Extensions.Logging;
using Skill_Schedule_API.Application.Common;
using Skill_Schedule_API.Application.Common.Extensions.Lists;
using Skill_Schedule_API.Application.Projects.Interfaces.Infra;
using Skill_Schedule_API.Application.Projects.Interfaces.Services;
using Skill_Schedule_API.Domain;

namespace Skill_Schedule_API.Application.Projects.Services;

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
