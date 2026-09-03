using Microsoft.AspNetCore.Mvc;

namespace SkillScheduleAPI.Extensions;

internal static class ServiceCollectionExtension
{
    extension(IServiceCollection collection)
    {
        public void AddConfigurationAboutControllers()
        {
            _ = collection.AddControllers();
            _ = collection.AddOpenApi();
            _ = collection.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .SelectMany(x => x.Value!.Errors.Select(error => new
                        {
                            field = x.Key.Replace("$.", ""),
                            error = !string.IsNullOrWhiteSpace(error.ErrorMessage)
                                ? error.ErrorMessage
                                : "Valor inválido."
                        }))
                        .ToArray();
                    return new BadRequestObjectResult(new
                    {
                        message = "A requisição possui dados inválidos.",
                        errors
                    });
                };
            });
        }
    }
}
