var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Skill_Schedule_API>("skill-schedule-api");

builder.Build().Run();
