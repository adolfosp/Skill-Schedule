using FluentValidation;

namespace SkillScheduleAPI.Contracts.Validations;

public class PagedResultValidation : AbstractValidator<PaginationQuery>
{
    public PagedResultValidation()
    {
        _ = RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("PageNumber deve ser maior que 0.");
        _ = RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("PageSize deve ser maior que 0.");
    }
}
