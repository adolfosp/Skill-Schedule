using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SkillScheduleAPI.Contracts.Validations;

namespace SkillScheduleAPI.Contracts.DI;

public static class ContractDependencyInjection
{
    public static void AddContractDependencyInjection(
        this IServiceCollection services)
    {
        //Validate automatically the PagedResult class when it is used as a parameter in the controller methods or anywhere else in the application.
        _ = services.AddScoped<IValidator<PaginationQuery>, PagedResultValidation>();
    }
}
