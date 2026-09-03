using FluentValidation;
using SkillScheduleAPI.Contracts;

namespace SkillScheduleAPI.Application.Projects.Validations;

internal class ProjectDtoValidator : AbstractValidator<ProjectDto>
{
    public ProjectDtoValidator()
    {
        _ = RuleFor(x => x.Technologies)
            .NotNull()
            .NotEmpty();

        _ = RuleFor(x => x.Priority)
            .GreaterThanOrEqualTo(1);

        _ = RuleFor(x => x.Status)
            .NotNull()
            .NotEmpty();

        _ = RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(255);

        _ = RuleFor(x => x.InitialDate)
            .Must(x => x.Kind == DateTimeKind.Utc)
            .WithMessage("InitialDate deve estar em UTC.");

        _ = RuleFor(x => x.Deadline)
            .Must(x => x.Kind == DateTimeKind.Utc)
            .WithMessage("Deadline deve estar em UTC.");

        _ = RuleFor(x => x.Deadline)
            .GreaterThan(x => x.InitialDate)
            .WithMessage("Deadline deve ser maior que InitialDate.");

        _ = RuleFor(x => x.Tags)
            .NotNull()
            .NotEmpty();

        _ = RuleFor(x => x.MinutesByWeek)
            .GreaterThanOrEqualTo(1);

        _ = RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(255);
    }
}
