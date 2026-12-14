using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using SkillScheduleAPI.Application.Common;
using SkillScheduleAPI.Application.Projects.Interfaces.Infra;
using SkillScheduleAPI.Application.Projects.Interfaces.Services;
using SkillScheduleAPI.Application.Projects.Models;
using SkillScheduleAPI.Contracts;

namespace SkillScheduleAPI.Application.Projects.Services;

public sealed class ProjectService(IProjectInfra projectInfra, ILogger<ProjectService> logger, IValidator<ProjectDto> validator) : IProjectService
{
    public async Task<Result> CreateProjectAsync(
        ProjectDto projectDto,
        CancellationToken cancellationToken = default)
    {
        ValidationResult validation = await validator.ValidateAsync(projectDto, cancellationToken);

        if (!validation.IsValid)
            return Result.Failure(message: "Dados inválidos.", data: validation.Errors.Select(e => e.ErrorMessage).ToList());

        try
        {
            ProjectModel? existingProject = await projectInfra.GetProjectByNameAsync(projectDto.Name, cancellationToken);

            if (existingProject != null)
                return Result.Failure("Já existe um projeto com esse nome.");

            ProjectModel project = await projectInfra.CreateProjectAsync(projectDto.ToDomain(), cancellationToken);

            return Result.Success("Projeto criado com sucesso.", project);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Houve um erro ao criar o projeto. Mensagem: {Mensagem}", ex.Message);

            return Result.Failure("Houve um erro ao criar o projeto");
        }

    }

    public async Task<Result> DeleteProjectAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            bool deleted = await projectInfra.DeleteProjectByIdAsync(id, cancellationToken);
            if (!deleted)
            {
                return Result.Failure("Projeto não encontrado.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Houve um erro ao deletar o projeto. Mensagem: {Mensagem}", ex.Message);
            return Result.Failure("Houve um erro ao deletar o projeto");
        }
        return Result.Success("Projeto deletado com sucesso.");
    }

    public async Task<Result> ListProjectByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            ProjectModel? project = await projectInfra.GetProjectByNameAsync(name, cancellationToken);
            if (project == null)
            {
                return Result.Failure("Projeto não encontrado.");
            }
            return Result.Success("Projeto encontrado.", project);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Houve um erro ao listar o projeto. Mensagem: {Mensagem}", ex.Message);
            return Result.Failure("Houve um erro ao listar o projeto");
        }
    }



    public async Task<Result> ListProjectsAsync(PaginationQuery pagedResult, CancellationToken cancellationToken = default)
    {
        try
        {
            PagedResult<ProjectModel?> result = await projectInfra.GetProjectsByPaginationAsync(pagedResult, cancellationToken);
            return Result.Success("Projetos listados com sucesso.", result);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Houve um erro ao listar os projetos. Mensagem: {Mensagem}", ex.Message);
            return Result.Failure("Houve um erro ao listar os projetos");
        }
    }


    public async Task<Result> UpdateProjectAsync(
        ProjectDto projectDto,
        CancellationToken cancellationToken = default)
    {

        ValidationResult validation = await validator.ValidateAsync(projectDto, cancellationToken);

        if (!validation.IsValid)
            return Result.Failure(message: "Dados inválidos.", data: validation.Errors.Select(e => e.ErrorMessage).ToList());

        try
        {
            ProjectModel? project = await projectInfra.GetProjectByNameAsync(projectDto.Name, cancellationToken);

            if (project == null)
            {
                return Result.Failure("Projeto não encontrado.");
            }

            ProjectModel? updatedProject = await projectInfra.UpdateProjectByIdAsync(projectDto.ToDomain(project.IdProject), cancellationToken);
            if (updatedProject == null)
            {
                return Result.Failure("Não foi possível atualizar o projeto.");
            }

            return Result.Success("Projeto atualizado com sucesso.", updatedProject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Houve um erro ao atualizar o projeto. Mensagem: {Mensagem}", ex.Message);
            return Result.Failure("Houve um erro ao atualizar o projeto");
        }
    }
}
