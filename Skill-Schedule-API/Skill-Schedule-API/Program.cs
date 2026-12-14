using Scalar.AspNetCore;
using SkillScheduleAPI.Application.DI;
using SkillScheduleAPI.Contracts.DI;
using SkillScheduleAPI.Extensions;
using SkillScheduleAPI.Infra.DI;
using SkillScheduleAPI.ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();


builder.Services.AddConfigurationAboutControllers();

#region Dependency Injection

builder.Services.AddContractDependencyInjection();
builder.Services.AddApplicationDependencyInjection();
builder.Services.AddInfraDependencyInjection(
    builder.Configuration.GetConnectionString("skillschedule")
        ?? builder.Configuration["POSTGRES_URI"]);

#endregion


WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await app.Services.MigrateDatabaseAsync();
}

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
    _ = app.MapScalarApiReference("/docs");

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
