using Skill_Schedule_API.Application.DI;
using Skill_Schedule_API.Infra.DI;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();


builder.Services.AddControllers();
builder.Services.AddOpenApi();

#region Dependency Injection

builder.Services.AddApplicationDependencyInjection();
builder.Services.AddInfraDependencyInjection(builder.Configuration);

#endregion


WebApplication app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
