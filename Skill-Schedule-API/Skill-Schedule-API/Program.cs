using Scalar.AspNetCore;
using SkillScheduleAPI.Application.DI;
using SkillScheduleAPI.Infra.DI;
using SkillScheduleAPI.ServiceDefaults;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();


builder.Services.AddControllers();
builder.Services.AddOpenApi();

#region Dependency Injection

builder.Services.AddApplicationDependencyInjection();
builder.Services.AddInfraDependencyInjection();

#endregion


WebApplication app = builder.Build();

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
